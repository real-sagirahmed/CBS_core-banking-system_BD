using CBS.Application.Common.Interfaces;
using CBS.Application.GeneralLedger.Services;
using CBS.Application.TradeFinance.DTOs;
using CBS.Domain.Accounts;
using CBS.Domain.Enums;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;

namespace CBS.Application.TradeFinance.Services;

// ARCHITECTURAL INTENT:
// Service orchestrating Module 5.1 (Import Trade Finance) in compliance with Bangladesh Bank
// BRPD Circular No. 12 (13 May 2024), Module 5, ICC UCP 600, and SWIFT Category 7 & 2 standards.
// Invariants enforced:
// 1. Dual-control segregation of duties (Maker != Checker).
// 2. Automated General Ledger financial & contingent liability vouchers.
// 3. UCP 600 5-banking-day discrepancy refusal window enforcement.
// 4. UnitOfWork mutation boundary commit on every state transition.
public class ImportTradeFinanceService : IImportTradeFinanceService
{
    private readonly IImportTradeFinanceRepository _repository;
    private readonly IGeneralLedgerService _glService;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ImportTradeFinanceService(
        IImportTradeFinanceRepository repository,
        IGeneralLedgerService glService,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _glService = glService ?? throw new ArgumentNullException(nameof(glService));
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task SetTradeDetailsAsync(SetLcTradeDetailsRequest request, CancellationToken ct = default)
    {
        var lc = await _repository.GetLcByNumberForUpdateAsync(request.LcNumber, ct)
            ?? throw new KeyNotFoundException($"Documentary Credit '{request.LcNumber}' not found.");

        Money? premium = request.InsurancePremiumAmount.HasValue && !string.IsNullOrWhiteSpace(request.Currency)
            ? new Money(request.InsurancePremiumAmount.Value, Currency.Create(request.Currency, request.Currency, request.Currency))
            : null;

        lc.SetTradeDetails(
            request.LcaNumber,
            request.ImpFormNumber,
            request.ProformaInvoiceNumber,
            request.ProformaInvoiceDate,
            request.InsuranceCoverNoteNumber,
            request.InsuranceCompanyName,
            request.InsuranceDate,
            premium,
            request.RequiresPsi,
            request.PsiCompanyName);

        await _repository.UpdateLcAsync(lc, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<LcAmendmentResponse> DraftAmendmentAsync(DraftLcAmendmentRequest request, CancellationToken ct = default)
    {
        var lc = await _repository.GetLcByNumberForUpdateAsync(request.LcNumber, ct)
            ?? throw new KeyNotFoundException($"Documentary Credit '{request.LcNumber}' not found.");

        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var delta = new Money(request.AmountDelta, currency);

        var amendment = lc.DraftAmendment(
            request.AmendmentNumber,
            delta,
            request.NewExpiryDate,
            request.NewShipmentDate,
            request.Narrative,
            request.MakerUserId);

        await _repository.AddAmendmentAsync(amendment, ct);
        await _repository.UpdateLcAsync(lc, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToAmendmentDto(amendment);
    }

    public async Task<LcAmendmentResponse> AuthorizeAmendmentAsync(AuthorizeLcAmendmentRequest request, CancellationToken ct = default)
    {
        var lc = await _repository.GetLcByNumberForUpdateAsync(request.LcNumber, ct)
            ?? throw new KeyNotFoundException($"Documentary Credit '{request.LcNumber}' not found.");

        var amendment = lc.AuthorizeAmendment(request.AmendmentNumber, request.CheckerUserId, request.IssuingBankBic);

        // If amendment increases or decreases LC amount, adjust General Ledger contingent liability (BRPD 5.1.1-xi, xlv)
        if (amendment.AmountDelta.Amount != 0)
        {
            if (amendment.AmountDelta.Amount > 0)
            {
                await _glService.PostDocumentaryCreditIssuanceAsync(
                    branchSol: lc.BranchCode,
                    lcNumber: lc.LcNumber,
                    lcAmount: amendment.AmountDelta.Amount,
                    cashMarginAmount: 0m,
                    customerAccountNumber: lc.CustomerDepositAccountNumber,
                    makerUserId: request.CheckerUserId,
                    checkerUserId: "SYSTEM_AMENDMENT_AUTOPOST",
                    ct: ct);
            }
            else
            {
                await _glService.PostDocumentaryCreditSettlementAsync(
                    branchSol: lc.BranchCode,
                    lcNumber: lc.LcNumber,
                    billAmount: Math.Abs(amendment.AmountDelta.Amount),
                    cashMarginAmount: 0m,
                    customerAccountNumber: lc.CustomerDepositAccountNumber ?? "201010001",
                    makerUserId: request.CheckerUserId,
                    checkerUserId: "SYSTEM_AMENDMENT_AUTOPOST",
                    ct: ct);
            }
        }

        await _repository.UpdateLcAsync(lc, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToAmendmentDto(amendment);
    }

    public async Task<ImportBillResponse> LodgeBillAsync(LodgeImportBillRequest request, CancellationToken ct = default)
    {
        var lc = await _repository.GetLcByNumberForUpdateAsync(request.LcNumber, ct)
            ?? throw new KeyNotFoundException($"Documentary Credit '{request.LcNumber}' not found.");

        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var billAmount = new Money(request.BillAmount, currency);

        // Record bill utilization against LC to enforce ceiling & status transition
        lc.RecordBillUtilization(billAmount);

        var bill = ImportBill.Lodge(
            billNumber: request.BillNumber,
            lcNumber: request.LcNumber,
            documentReceivedSerial: request.DocumentReceivedSerial,
            airwayBillOrBlNumber: request.AirwayBillOrBlNumber,
            carrierName: request.CarrierName,
            vesselName: request.VesselName,
            shippedOnBoardDate: request.ShippedOnBoardDate,
            invoiceNumber: request.InvoiceNumber,
            billAmount: billAmount,
            billDate: request.BillDate,
            maturityDate: request.MaturityDate,
            paymentTerm: request.PaymentTerm,
            presentingBankBic: request.PresentingBankBic,
            makerUserId: request.MakerUserId,
            branchCode: request.BranchCode,
            discrepancies: request.Discrepancies);

        await _repository.AddBillAsync(bill, ct);
        await _repository.UpdateLcAsync(lc, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToBillDto(bill);
    }

    public async Task<ImportBillResponse> RefuseDiscrepancyAsync(DiscrepancyRefusalRequest request, CancellationToken ct = default)
    {
        var bill = await _repository.GetBillByNumberForUpdateAsync(request.BillNumber, ct)
            ?? throw new KeyNotFoundException($"Import Bill '{request.BillNumber}' not found.");

        bill.NotifyDiscrepancyAndRefuse(
            request.Discrepancies,
            request.RefusalNoticeDateUtc,
            request.CheckerUserId,
            request.IssuingBankBic);

        await _repository.UpdateBillAsync(bill, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToBillDto(bill);
    }

    public async Task<ImportBillResponse> AcceptBillAsync(AcceptImportBillRequest request, CancellationToken ct = default)
    {
        var bill = await _repository.GetBillByNumberForUpdateAsync(request.BillNumber, ct)
            ?? throw new KeyNotFoundException($"Import Bill '{request.BillNumber}' not found.");

        Money? marginReleased = request.MarginReleasedAmount.HasValue
            ? new Money(request.MarginReleasedAmount.Value, bill.BillAmount.Currency)
            : null;

        if (!string.IsNullOrWhiteSpace(request.ApplicantWaiverReference))
        {
            bill.AcceptDiscrepancyWithApplicantWaiver(request.ApplicantWaiverReference, request.CheckerUserId, marginReleased);
        }
        else
        {
            bill.AcceptCleanBill(request.CheckerUserId, marginReleased);
        }

        await _repository.UpdateBillAsync(bill, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToBillDto(bill);
    }

    public async Task<ImportBillResponse> RetireBillDirectDebitAsync(RetireImportBillDirectDebitRequest request, CancellationToken ct = default)
    {
        var bill = await _repository.GetBillByNumberForUpdateAsync(request.BillNumber, ct)
            ?? throw new KeyNotFoundException($"Import Bill '{request.BillNumber}' not found.");

        var lc = await _repository.GetLcByNumberForUpdateAsync(bill.LcNumber, ct)
            ?? throw new KeyNotFoundException($"Underlying LC '{bill.LcNumber}' not found.");

        // Debit customer deposit account
        var accNo = AccountNumber.From(request.CustomerDepositAccountNumber);
        var account = await _accountRepository.GetByAccountNumberForUpdateAsync(accNo, ct)
            ?? throw new KeyNotFoundException($"Customer account '{request.CustomerDepositAccountNumber}' not found.");

        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var debitMoney = new Money(request.DebitAmount, currency);
        account.Debit(debitMoney, $"Retirement of Import Bill {bill.BillNumber} under LC {lc.LcNumber}");
        await _accountRepository.UpdateAsync(account, ct);

        // Retire bill in domain aggregate
        bill.RetireDirectDebit(request.CustomerDepositAccountNumber, request.MakerUserId);

        // Post Settlement to General Ledger (BRPD 5.1.4-iii, 5.1.9-ii)
        decimal marginToRelease = bill.ProportionateMarginReleased?.Amount ?? 0m;
        await _glService.PostDocumentaryCreditSettlementAsync(
            branchSol: bill.BranchCode,
            lcNumber: lc.LcNumber,
            billAmount: bill.BillAmount.Amount,
            cashMarginAmount: marginToRelease,
            customerAccountNumber: request.CustomerDepositAccountNumber,
            makerUserId: request.MakerUserId,
            checkerUserId: request.CheckerUserId,
            ct: ct);

        // If all bills retired, retire LC aggregate
        if (lc.TotalUtilizedAmount.Amount >= lc.Amount.Amount)
        {
            lc.Retire();
            await _repository.UpdateLcAsync(lc, ct);
        }

        await _repository.UpdateBillAsync(bill, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToBillDto(bill);
    }

    public async Task<ImportBillResponse> RetireBillByLoanAsync(RetireImportBillByLoanRequest request, CancellationToken ct = default)
    {
        var bill = await _repository.GetBillByNumberForUpdateAsync(request.BillNumber, ct)
            ?? throw new KeyNotFoundException($"Import Bill '{request.BillNumber}' not found.");

        var lc = await _repository.GetLcByNumberForUpdateAsync(bill.LcNumber, ct)
            ?? throw new KeyNotFoundException($"Underlying LC '{bill.LcNumber}' not found.");

        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var loanMoney = new Money(request.LoanAmount, currency);

        // Create Post-Import Loan Facility (PAD / LTR / EDF / UPAS)
        var loan = PostImportLoanFacility.Create(
            loanAccountNumber: request.LoanAccountNumber,
            customerCif: request.CustomerCif,
            lcNumber: bill.LcNumber,
            billNumber: bill.BillNumber,
            loanType: request.LoanType,
            sanctionedAmount: loanMoney,
            interestRate: request.InterestRate,
            disbursementDate: DateTime.UtcNow,
            tenorDays: request.TenorDays,
            disbursedByUserId: request.DisbursedByUserId,
            branchCode: request.BranchCode);

        await _repository.AddPostImportLoanAsync(loan, ct);

        // Retire bill by linking the loan
        bill.RetireByPostImportLoan(request.LoanAccountNumber, request.LoanType, request.DisbursedByUserId);

        // Post Loan Disbursement & LC Settlement Vouchers to GL (BRPD 5.1.4-i, 5.1.5)
        await _glService.PostLoanDisbursementAsync(
            branchSol: bill.BranchCode,
            loanAccountNumber: loan.LoanAccountNumber,
            amount: loan.SanctionedAmount.Amount,
            isMurabahaVendor: false,
            vendorBeneficiary: null,
            makerUserId: request.DisbursedByUserId,
            checkerUserId: request.CheckerUserId,
            ct: ct);

        decimal marginToRelease = bill.ProportionateMarginReleased?.Amount ?? 0m;
        await _glService.PostDocumentaryCreditSettlementAsync(
            branchSol: bill.BranchCode,
            lcNumber: lc.LcNumber,
            billAmount: bill.BillAmount.Amount,
            cashMarginAmount: marginToRelease,
            customerAccountNumber: lc.CustomerDepositAccountNumber ?? "201010001",
            makerUserId: request.DisbursedByUserId,
            checkerUserId: request.CheckerUserId,
            ct: ct);

        if (lc.TotalUtilizedAmount.Amount >= lc.Amount.Amount)
        {
            lc.Retire();
            await _repository.UpdateLcAsync(lc, ct);
        }

        await _repository.UpdateBillAsync(bill, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToBillDto(bill);
    }

    public async Task<ImportBillOfEntryResponse> VerifyCustomsBoeAsync(VerifyCustomsBillOfEntryRequest request, CancellationToken ct = default)
    {
        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var hsCode = HsCode.Create(request.HsCode);
        var declaredVal = new Money(request.DeclaredValue, currency);
        var crfVal = new Money(request.CrfValue, currency);
        var invoiceVal = new Money(request.CommercialInvoiceValue, currency);

        var boe = ImportBillOfEntry.VerifyAndMatch(
            billOfEntryNumber: request.BillOfEntryNumber,
            customsOfficeCode: request.CustomsOfficeCode,
            customsOfficeName: request.CustomsOfficeName,
            billOfEntryDate: request.BillOfEntryDate,
            lcNumber: request.LcNumber,
            billNumber: request.BillNumber,
            hsCode: hsCode,
            itemDescription: request.ItemDescription,
            declaredQuantity: request.DeclaredQuantity,
            declaredValue: declaredVal,
            crfValue: crfVal,
            commercialInvoiceValue: invoiceVal,
            verifiedByUserId: request.VerifiedByUserId,
            branchCode: request.BranchCode);

        await _repository.AddBillOfEntryAsync(boe, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToBoeDto(boe);
    }

    public async Task<AdvanceImportPaymentResponse> RegisterAdvancePaymentAsync(RegisterAdvanceImportPaymentRequest request, CancellationToken ct = default)
    {
        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var amount = new Money(request.RemittanceAmount, currency);

        var payment = AdvanceImportPayment.Register(
            advanceReference: request.AdvanceReference,
            applicantId: request.ApplicantId,
            beneficiaryName: request.BeneficiaryName,
            beneficiaryAddress: request.BeneficiaryAddress,
            beneficiaryCountry: request.BeneficiaryCountry,
            beneficiaryBankBic: request.BeneficiaryBankBic,
            proformaInvoiceNumber: request.ProformaInvoiceNumber,
            remittanceAmount: amount,
            remittanceDate: request.RemittanceDate,
            makerUserId: request.MakerUserId,
            branchCode: request.BranchCode,
            bbApprovalReference: request.BbApprovalReference);

        await _repository.AddAdvancePaymentAsync(payment, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToAdvanceDto(payment);
    }

    public async Task<AdvanceImportPaymentResponse> AuthorizeAdvancePaymentAsync(AuthorizeAdvanceImportPaymentRequest request, CancellationToken ct = default)
    {
        var payment = await _repository.GetAdvancePaymentByReferenceForUpdateAsync(request.AdvanceReference, ct)
            ?? throw new KeyNotFoundException($"Advance Import Payment '{request.AdvanceReference}' not found.");

        payment.Authorize(request.CheckerUserId);
        await _repository.UpdateAdvancePaymentAsync(payment, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToAdvanceDto(payment);
    }

    public async Task<AdvanceImportPaymentResponse> TagAdvanceBoeAsync(TagAdvanceBoeRequest request, CancellationToken ct = default)
    {
        var payment = await _repository.GetAdvancePaymentByReferenceForUpdateAsync(request.AdvanceReference, ct)
            ?? throw new KeyNotFoundException($"Advance Import Payment '{request.AdvanceReference}' not found.");

        payment.TagBillOfEntry(request.BillOfEntryNumber);
        await _repository.UpdateAdvancePaymentAsync(payment, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToAdvanceDto(payment);
    }

    public async Task<InwardCollectionResponse> RegisterInwardCollectionAsync(RegisterInwardCollectionRequest request, CancellationToken ct = default)
    {
        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var amount = new Money(request.BillAmount, currency);

        var collection = InwardDocumentaryCollection.Register(
            collectionNumber: request.CollectionNumber,
            remittingBankBic: request.RemittingBankBic,
            remittingBankReference: request.RemittingBankReference,
            draweeCif: request.DraweeCif,
            draweeName: request.DraweeName,
            drawerName: request.DrawerName,
            drawerCountry: request.DrawerCountry,
            collectionType: request.CollectionType,
            billAmount: amount,
            lodgedDate: request.LodgedDate,
            tenorDays: request.TenorDays,
            makerUserId: request.MakerUserId,
            branchCode: request.BranchCode);

        await _repository.AddInwardCollectionAsync(collection, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToCollectionDto(collection);
    }

    public async Task<InwardCollectionResponse> AcceptInwardCollectionAsync(string collectionNumber, string checkerUserId, CancellationToken ct = default)
    {
        var col = await _repository.GetInwardCollectionByNumberForUpdateAsync(collectionNumber, ct)
            ?? throw new KeyNotFoundException($"Inward Documentary Collection '{collectionNumber}' not found.");

        col.AcceptByDrawee(checkerUserId);
        await _repository.UpdateInwardCollectionAsync(col, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToCollectionDto(col);
    }

    public async Task<InwardCollectionResponse> SettleInwardCollectionAsync(string collectionNumber, string paymentReference, string settledByUserId, CancellationToken ct = default)
    {
        var col = await _repository.GetInwardCollectionByNumberForUpdateAsync(collectionNumber, ct)
            ?? throw new KeyNotFoundException($"Inward Documentary Collection '{collectionNumber}' not found.");

        col.SettlePayment(paymentReference, settledByUserId);
        await _repository.UpdateInwardCollectionAsync(col, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToCollectionDto(col);
    }

    public async Task<ImportLcDossierResponse> GetLcDossierAsync(string lcNumber, CancellationToken ct = default)
    {
        var lc = await _repository.GetLcByNumberAsync(lcNumber, ct)
            ?? throw new KeyNotFoundException($"Documentary Credit '{lcNumber}' not found.");

        var bills = await _repository.GetBillsByLcNumberAsync(lcNumber, ct);

        decimal available = Math.Max(0m, lc.Amount.Amount - lc.TotalUtilizedAmount.Amount);

        return new ImportLcDossierResponse(
            lc.LcNumber,
            lc.BranchCode,
            lc.Status.ToString(),
            lc.Amount.Amount,
            lc.TotalUtilizedAmount.Amount,
            available,
            lc.Amount.Currency.Code,
            lc.CashMarginAmount.Amount,
            lc.IssueDate,
            lc.ExpiryDate,
            lc.LatestShipmentDate,
            lc.LcaNumber,
            lc.ImpFormNumber,
            lc.InsuranceCoverNoteNumber,
            lc.RequiresPsi,
            lc.Amendments.Select(MapToAmendmentDto).ToList(),
            bills.Select(MapToBillDto).ToList());
    }

    public async Task<ImportBillResponse> GetBillAsync(string billNumber, CancellationToken ct = default)
    {
        var bill = await _repository.GetBillByNumberAsync(billNumber, ct)
            ?? throw new KeyNotFoundException($"Import Bill '{billNumber}' not found.");

        return MapToBillDto(bill);
    }

    private static LcAmendmentResponse MapToAmendmentDto(ImportLcAmendment a) =>
        new(
            a.LcNumber,
            a.AmendmentNumber,
            a.AmendmentDate,
            a.AmountDelta.Amount,
            a.AmountDelta.Currency.Code,
            a.NewExpiryDate,
            a.NewShipmentDate,
            a.Narrative,
            a.MakerUserId,
            a.CheckerUserId,
            a.IsAuthorized,
            a.AuthorizedAtUtc,
            a.Mt707Message?.RawMessageText);

    private static ImportBillResponse MapToBillDto(ImportBill b) =>
        new(
            b.BillNumber,
            b.LcNumber,
            b.DocumentReceivedSerial,
            b.AirwayBillOrBlNumber,
            b.CarrierName,
            b.VesselName,
            b.ShippedOnBoardDate,
            b.InvoiceNumber,
            b.BillAmount.Amount,
            b.BillAmount.Currency.Code,
            b.BillDate,
            b.MaturityDate,
            b.PaymentTerm.ToString(),
            b.PresentingBankBic,
            b.Status.ToString(),
            b.LodgedAtUtc,
            b.Discrepancies,
            b.RefusalNoticeSentAtUtc,
            b.RefusalMt734Message?.RawMessageText,
            b.ApplicantWaiverReference,
            b.AcceptedAtUtc,
            b.AcceptedByUserId,
            b.ProportionateMarginReleased?.Amount,
            b.RetiredAtUtc,
            b.RetiredByPaymentMethod,
            b.TaggedPostImportLoanAccountNumber,
            b.MakerUserId,
            b.CheckerUserId,
            b.BranchCode);

    private static ImportBillOfEntryResponse MapToBoeDto(ImportBillOfEntry e) =>
        new(
            e.BillOfEntryNumber,
            e.CustomsOfficeCode,
            e.CustomsOfficeName,
            e.BillOfEntryDate,
            e.LcNumber,
            e.BillNumber,
            e.HsCode.Code,
            e.ItemDescription,
            e.DeclaredQuantity,
            e.DeclaredValue.Amount,
            e.CrfValue.Amount,
            e.CommercialInvoiceValue.Amount,
            e.DeclaredValue.Currency.Code,
            e.DeviationPercentage,
            e.IsReportedToCentralBank,
            e.Status.ToString(),
            e.VerifiedByUserId,
            e.VerifiedAtUtc,
            e.BranchCode);

    private static AdvanceImportPaymentResponse MapToAdvanceDto(AdvanceImportPayment p) =>
        new(
            p.AdvanceReference,
            p.ApplicantId,
            p.BeneficiaryName,
            p.BeneficiaryCountry,
            p.BeneficiaryBankBic,
            p.ProformaInvoiceNumber,
            p.RemittanceAmount.Amount,
            p.RemittanceAmount.Currency.Code,
            p.RemittanceDate,
            p.BangladeshBankApprovalReference,
            p.Status.ToString(),
            p.TaggedBillOfEntryNumber,
            p.MakerUserId,
            p.CheckerUserId,
            p.BranchCode);

    private static InwardCollectionResponse MapToCollectionDto(InwardDocumentaryCollection c) =>
        new(
            c.CollectionNumber,
            c.RemittingBankBic,
            c.RemittingBankReference,
            c.DraweeCif,
            c.DraweeName,
            c.DrawerName,
            c.DrawerCountry,
            c.CollectionType.ToString(),
            c.BillAmount.Amount,
            c.BillAmount.Currency.Code,
            c.LodgedDate,
            c.TenorDays,
            c.MaturityDate,
            c.Status.ToString(),
            c.AcceptedAtUtc,
            c.PaidAtUtc,
            c.PaymentReference,
            c.ProtestReason,
            c.MakerUserId,
            c.CheckerUserId,
            c.BranchCode);
}
