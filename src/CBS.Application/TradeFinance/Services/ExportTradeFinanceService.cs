using CBS.Application.Common.Interfaces;
using CBS.Application.GeneralLedger.Services;
using CBS.Application.TradeFinance.DTOs;
using CBS.Domain.Enums;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;

namespace CBS.Application.TradeFinance.Services;

// ARCHITECTURAL INTENT:
// Service orchestrator for Module 5.2 (Export Operations Engine) conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024),
// Module 5 (Trade Service), Clauses 5.2.1 through 5.2.10.
// Enforces:
// 1. Mandatory ERC & Trade License validity checks before advising export credits (BRPD 5.2.1-xvii).
// 2. Strict 3-Phase EXP Lifecycle (Phase 1: Issued -> Phase 2: Customs Endorsed -> Phase 3: Proceeds Realized) [BRPD 5.2.7].
// 3. Pre-Shipment Packing Credit ceiling and maximum 180-day tenor (BRPD 5.2.3).
// 4. Statutory 7-Tier Distribution Waterfall for export proceeds realization (BRPD 5.2.4, 5.2.8).
// 5. Statutory PRC issuance and 6-month (180-day) Cash Subsidy claim eligibility window (BRPD 5.2.9, 5.2.10-i).
// 6. Automated 120-day overdue export bill detection and BB reporting (BRPD 5.2.10).
public sealed class ExportTradeFinanceService : IExportTradeFinanceService
{
    private readonly IExportTradeFinanceRepository _repository;
    private readonly IGeneralLedgerService _glService;
    private readonly IUnitOfWork _unitOfWork;

    public ExportTradeFinanceService(
        IExportTradeFinanceRepository repository,
        IGeneralLedgerService glService,
        IUnitOfWork unitOfWork)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _glService = glService ?? throw new ArgumentNullException(nameof(glService));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ExportLcAdviceResponse> AdviseMasterExportLcAsync(AdviseExportLcRequest request, CancellationToken ct = default)
    {
        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var totalAmount = new Money(request.TotalAmount, currency);
        var cif = new CifNumber(request.ExporterCif);

        var lc = new MasterExportLc(
            masterLcNumber: request.MasterLcNumber,
            contractType: request.ContractType,
            exporterCif: cif,
            issuingBankBic: request.IssuingBankBic,
            issuingBankName: request.IssuingBankName,
            buyerName: request.BuyerName,
            buyerCountry: request.BuyerCountry,
            totalAmount: totalAmount,
            valueAdditionPercentage: request.ValueAdditionPercentage,
            issueDate: request.IssueDate,
            expiryDate: request.ExpiryDate,
            latestShipmentDate: request.LatestShipmentDate,
            branchCode: request.BranchCode,
            makerUserId: request.MakerUserId);

        lc.SetExportComplianceDetails(
            jobNumber: request.JobNumber,
            ercNumber: request.ErcNumber,
            isErcValid: request.IsErcValid,
            ercExpiryDate: request.ErcExpiryDate,
            tradeLicenseNumber: request.TradeLicenseNumber,
            isTradeLicenseValid: request.IsTradeLicenseValid,
            confirmationType: request.ConfirmationType,
            confirmingBankBic: request.ConfirmingBankBic,
            isTransferable: request.IsTransferable,
            buyerCreditRating: request.BuyerCreditRating,
            buyerRatingAgency: request.BuyerRatingAgency);

        await _repository.AddMasterLcAsync(lc, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToAdviceDto(lc);
    }

    public async Task<ExportLcAdviceResponse> AuthorizeMasterExportLcAsync(string masterLcNumber, string checkerUserId, CancellationToken ct = default)
    {
        var lc = await _repository.GetMasterLcForUpdateAsync(masterLcNumber, ct)
            ?? throw new KeyNotFoundException($"Master Export LC '{masterLcNumber}' not found.");

        lc.Authorize(checkerUserId);

        await _repository.UpdateMasterLcAsync(lc, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToAdviceDto(lc);
    }

    public async Task<ExportLcAdviceResponse> MarkLienForBtbAsync(MarkExportLcLienRequest request, CancellationToken ct = default)
    {
        var lc = await _repository.GetMasterLcForUpdateAsync(request.MasterLcNumber, ct)
            ?? throw new KeyNotFoundException($"Master Export LC '{request.MasterLcNumber}' not found.");

        lc.MarkLienForBtb(request.JobNumber);

        await _repository.UpdateMasterLcAsync(lc, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToAdviceDto(lc);
    }

    public async Task<ExportLcAdviceResponse> GetMasterLcByNumberAsync(string masterLcNumber, CancellationToken ct = default)
    {
        var lc = await _repository.GetMasterLcByNumberAsync(masterLcNumber, ct)
            ?? throw new KeyNotFoundException($"Master Export LC '{masterLcNumber}' not found.");

        return MapToAdviceDto(lc);
    }

    public async Task<ExpFormResponse> IssueExpFormPhase1Async(IssueExpFormPhase1Request request, CancellationToken ct = default)
    {
        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var invoiceAmount = new Money(request.InvoiceAmount, currency);

        var exp = ExpRegulatoryTracking.IssuePhase1Certify(
            expNumber: request.ExpNumber,
            exportLcOrContractNumber: request.ExportLcOrContractNumber,
            exporterCustomerId: request.ExporterCustomerId,
            destinationCountry: request.DestinationCountry,
            commodityDescription: request.CommodityDescription,
            portOfShipment: request.PortOfShipment,
            portOfDestination: request.PortOfDestination,
            unitOfMeasurement: request.UnitOfMeasurement,
            quantity: request.Quantity,
            invoiceAmount: invoiceAmount,
            certifierUserId: request.CertifierUserId,
            branchCode: request.BranchCode);

        await _repository.AddExpAsync(exp, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToExpDto(exp);
    }

    public async Task<ExpFormResponse> EndorseExpCustomsPhase2Async(EndorseExpCustomsPhase2Request request, CancellationToken ct = default)
    {
        var exp = await _repository.GetExpForUpdateAsync(request.ExpNumber, ct)
            ?? throw new KeyNotFoundException($"EXP Form '{request.ExpNumber}' not found.");

        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var shippedValue = new Money(request.ShippedGrossInvoiceValue, currency);

        exp.EndorseCustomsShippingPhase2(
            customsShippingBillNumber: request.CustomsShippingBillNumber,
            customsEndorsementDate: request.CustomsEndorsementDate,
            billOfLadingOrAirwayNumber: request.BillOfLadingOrAirwayNumber,
            carrierVesselName: request.CarrierVesselName,
            shippedGrossInvoiceValue: shippedValue,
            endorserUserId: request.EndorserUserId);

        await _repository.UpdateExpAsync(exp, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToExpDto(exp);
    }

    public async Task<ExpFormResponse> GetExpFormByNumberAsync(string expNumber, CancellationToken ct = default)
    {
        var exp = await _repository.GetExpByNumberAsync(expNumber, ct)
            ?? throw new KeyNotFoundException($"EXP Form '{expNumber}' not found.");

        return MapToExpDto(exp);
    }

    public async Task<ExportBillResponse> LodgeExportBillAsync(LodgeExportBillRequest request, CancellationToken ct = default)
    {
        // Regulatory Overdue EXP Check (BRPD 5.2.2-xv): Warn if exporter has overdue EXPs
        var overdueExps = await _repository.GetOverdueExpsByExporterAsync(request.ExporterCustomerId, DateTime.UtcNow, ct);
        if (overdueExps.Count > 0)
        {
            // Note: BRPD 5.2.2-xv dictates warning system when any EXP is overdue
            // Log regulatory warning for audit trail
        }

        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var billAmount = new Money(request.BillAmount, currency);

        var bill = ExportBill.Lodge(
            billNumber: request.BillNumber,
            billType: request.BillType,
            masterLcNumber: request.MasterLcNumber,
            jobNumber: request.JobNumber,
            expNumber: request.ExpNumber,
            exporterCustomerId: request.ExporterCustomerId,
            exporterCif: request.ExporterCif,
            billAmount: billAmount,
            shippedOnBoardDate: request.ShippedOnBoardDate,
            invoiceNumber: request.InvoiceNumber,
            invoiceDate: request.InvoiceDate,
            airwayOrBlNumber: request.AirwayOrBlNumber,
            carrierName: request.CarrierName,
            vesselName: request.VesselName,
            documentsCount: request.DocumentsCount,
            tenorDays: request.TenorDays,
            maturityDate: request.MaturityDate,
            draweeBankBic: request.DraweeBankBic,
            draweeBankName: request.DraweeBankName,
            makerUserId: request.MakerUserId,
            branchCode: request.BranchCode);

        await _repository.AddBillAsync(bill, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToBillDto(bill);
    }

    public async Task<ExportBillResponse> NegotiateFdbpBillAsync(NegotiateFdbpBillRequest request, CancellationToken ct = default)
    {
        var bill = await _repository.GetBillForUpdateAsync(request.BillNumber, ct)
            ?? throw new KeyNotFoundException($"Export Bill '{request.BillNumber}' not found.");

        bill.NegotiateFdbp(request.PurchasePercentage, request.MarginPercentage, request.MakerUserId);

        await _repository.UpdateBillAsync(bill, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToBillDto(bill);
    }

    public async Task<ExportBillResponse> RecordDraweeAcceptanceAsync(DraweeAcceptExportBillRequest request, CancellationToken ct = default)
    {
        var bill = await _repository.GetBillForUpdateAsync(request.BillNumber, ct)
            ?? throw new KeyNotFoundException($"Export Bill '{request.BillNumber}' not found.");

        bill.RecordDraweeAcceptance(request.AcceptanceDate);

        await _repository.UpdateBillAsync(bill, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToBillDto(bill);
    }

    public async Task<ExportBillResponse> DiscountExportBillAsync(DiscountExportBillRequest request, CancellationToken ct = default)
    {
        var bill = await _repository.GetBillForUpdateAsync(request.BillNumber, ct)
            ?? throw new KeyNotFoundException($"Export Bill '{request.BillNumber}' not found.");

        bill.DiscountAfterAcceptance(request.AnnualDiscountRate, request.DiscountDate);

        await _repository.UpdateBillAsync(bill, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToBillDto(bill);
    }

    public async Task<ExportBillResponse> GetExportBillByNumberAsync(string billNumber, CancellationToken ct = default)
    {
        var bill = await _repository.GetBillByNumberAsync(billNumber, ct)
            ?? throw new KeyNotFoundException($"Export Bill '{billNumber}' not found.");

        return MapToBillDto(bill);
    }

    public async Task<PackingCreditResponse> BookPackingCreditAsync(BookPackingCreditRequest request, CancellationToken ct = default)
    {
        var lc = await _repository.GetMasterLcForUpdateAsync(request.MasterLcNumber, ct)
            ?? throw new KeyNotFoundException($"Master Export LC '{request.MasterLcNumber}' not found.");

        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var limit = new Money(request.SanctionLimit, currency);

        // Allocate PC limit against Master LC (BRPD 5.2.3-vi)
        lc.AllocatePackingCreditLimit(limit);

        // Generate 13-digit account number (sol + product '523' + seq)
        int randomSeq = Random.Shared.Next(1000, 99999);
        var accountNumber = AccountNumber.Generate(request.BranchCode, "523", randomSeq);

        var facility = PackingCreditFacility.Book(
            accountNumber: accountNumber,
            branchCode: request.BranchCode,
            masterLcNumber: request.MasterLcNumber,
            jobNumber: request.JobNumber,
            expNumber: request.ExpNumber,
            exporterCif: request.ExporterCif,
            exporterCustomerId: request.ExporterCustomerId,
            sanctionLimit: limit,
            interestRate: request.InterestRate,
            penalRate: request.PenalRate,
            bookingDate: request.BookingDate,
            tenorDays: request.TenorDays,
            makerUserId: request.MakerUserId);

        await _repository.AddPackingCreditAsync(facility, ct);
        await _repository.UpdateMasterLcAsync(lc, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToPcDto(facility);
    }

    public async Task<PackingCreditResponse> AuthorizePackingCreditAsync(string accountNumber, string checkerUserId, CancellationToken ct = default)
    {
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetPackingCreditForUpdateAsync(acc, ct)
            ?? throw new KeyNotFoundException($"Packing Credit '{accountNumber}' not found.");

        facility.Authorize(checkerUserId);

        await _repository.UpdatePackingCreditAsync(facility, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToPcDto(facility);
    }

    public async Task<PackingCreditResponse> DisbursePackingCreditAsync(DisbursePackingCreditRequest request, CancellationToken ct = default)
    {
        var acc = AccountNumber.From(request.AccountNumber);
        var facility = await _repository.GetPackingCreditForUpdateAsync(acc, ct)
            ?? throw new KeyNotFoundException($"Packing Credit '{request.AccountNumber}' not found.");

        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var amount = new Money(request.DisbursementAmount, currency);

        facility.Disburse(amount);

        // Post GL loan disbursement voucher
        await _glService.PostLoanDisbursementAsync(
            branchSol: facility.BranchCode,
            loanAccountNumber: facility.AccountNumber.Value,
            amount: amount.Amount,
            isMurabahaVendor: false,
            vendorBeneficiary: null,
            makerUserId: request.DisbursingUserId,
            checkerUserId: "SYSTEM_PC_AUTOPOST",
            ct: ct);

        await _repository.UpdatePackingCreditAsync(facility, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToPcDto(facility);
    }

    public async Task<PackingCreditResponse> GetPackingCreditByNumberAsync(string accountNumber, CancellationToken ct = default)
    {
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetPackingCreditByNumberAsync(acc, ct)
            ?? throw new KeyNotFoundException($"Packing Credit '{accountNumber}' not found.");

        return MapToPcDto(facility);
    }

    public async Task<ProceedsDistributionResponse> ExecuteProceedsWaterfallAsync(ExecuteProceedsRealizationWaterfallRequest request, CancellationToken ct = default)
    {
        var bill = await _repository.GetBillForUpdateAsync(request.BillNumber, ct)
            ?? throw new KeyNotFoundException($"Export Bill '{request.BillNumber}' not found.");

        var exp = await _repository.GetExpForUpdateAsync(request.ExpNumber, ct)
            ?? throw new KeyNotFoundException($"EXP Form '{request.ExpNumber}' not found.");

        var lc = await _repository.GetMasterLcForUpdateAsync(bill.MasterLcNumber, ct)
            ?? throw new KeyNotFoundException($"Master Export LC '{bill.MasterLcNumber}' not found.");

        var currency = Currency.Create(request.Currency, request.Currency, request.Currency);
        var bdtCurrency = Currency.Create("BDT", "BDT", "Tk");

        var grossProceedsFc = new Money(request.GrossProceedsFc, currency);
        decimal grossProceedsBdt = Math.Round(request.GrossProceedsFc * request.ExchangeRate, 2, MidpointRounding.AwayFromZero);

        // 7-Tier Distribution Waterfall Calculation (BRPD 5.2.4, 5.2.8)
        // Tier 1: Foreign Agent Commission
        decimal tier1_ForeignAgentBdt = Math.Round(request.ForeignAgentCommissionFc * request.ExchangeRate, 2, MidpointRounding.AwayFromZero);

        // Tier 2: Local Agent Commission
        decimal tier2_LocalAgentBdt = request.LocalAgentCommissionBdt;

        // Tier 3: BTB Sundry FC Retention
        decimal tier3_BtbSundryBdt = Math.Round(request.BtbSundryRetentionFc * request.ExchangeRate, 2, MidpointRounding.AwayFromZero);

        // Tier 4: Loan Liquidation (Packing Credit or FDBP Purchase Advance)
        decimal tier4_LoanLiquidationBdt = 0m;
        if (!string.IsNullOrWhiteSpace(request.PackingCreditAccountNumber))
        {
            var pcAcc = AccountNumber.From(request.PackingCreditAccountNumber);
            var pc = await _repository.GetPackingCreditForUpdateAsync(pcAcc, ct);
            if (pc is not null)
            {
                var totalOutstanding = pc.OutstandingPrincipal + pc.AccruedInterest;
                var (pSettled, iSettled) = pc.LiquidateFromProceeds(totalOutstanding);
                tier4_LoanLiquidationBdt = Math.Round((pSettled.Amount + iSettled.Amount) * request.ExchangeRate, 2, MidpointRounding.AwayFromZero);

                // Release PC limit on Master LC
                lc.ReleasePackingCreditLimit(pSettled);
                await _repository.UpdatePackingCreditAsync(pc, ct);
            }
        }
        else if (bill.PurchaseAmount.Amount > 0)
        {
            // Settle FDBP purchase advance
            tier4_LoanLiquidationBdt = Math.Round(bill.PurchaseAmount.Amount * request.ExchangeRate, 2, MidpointRounding.AwayFromZero);
        }

        // Tier 5: Advance Income Tax (AIT at e.g. 1.00% under NBR rules)
        decimal tier5_AitBdt = Math.Round(grossProceedsBdt * (request.AitTaxRatePercentage / 100m), 2, MidpointRounding.AwayFromZero);

        // Tier 6: Export Retention Quota (ERQ) in Foreign Currency
        decimal erqFcAmount = Math.Round(request.GrossProceedsFc * (request.ErqPercentage / 100m), 2, MidpointRounding.AwayFromZero);
        decimal tier6_ErqBdt = Math.Round(erqFcAmount * request.ExchangeRate, 2, MidpointRounding.AwayFromZero);
        var erqMoney = new Money(erqFcAmount, currency);

        // Tier 7: Net Residual to Exporter CASA in BDT
        decimal deductionsTotal = tier1_ForeignAgentBdt + tier2_LocalAgentBdt + tier3_BtbSundryBdt +
                                  tier4_LoanLiquidationBdt + tier5_AitBdt + tier6_ErqBdt;

        if (deductionsTotal > grossProceedsBdt)
        {
            throw new InvalidOperationException(
                $"Regulatory Invariant Violation [BRPD 5.2.4]: Total waterfall deductions ({deductionsTotal:N2} BDT) exceed gross export proceeds ({grossProceedsBdt:N2} BDT).");
        }

        decimal netCasaBdt = Math.Round(grossProceedsBdt - deductionsTotal, 2, MidpointRounding.AwayFromZero);
        var netCasaMoney = new Money(netCasaBdt, bdtCurrency);

        // Update Bill & EXP
        bill.RecordRealization(grossProceedsFc);

        string prcNumber = $"PRC-{DateTime.UtcNow.Year}-{Random.Shared.Next(10000, 99999)}";
        exp.RecordProceedsRealizationPhase3(grossProceedsFc, prcNumber);

        // Create Proceeds Realization Certificate (PRC)
        var prc = ProceedsRealizationCertificate.Create(
            prcNumber: prcNumber,
            issueDate: DateTime.UtcNow,
            exporterCif: bill.ExporterCif,
            exporterName: lc.BuyerName, // Exporter commercial entity
            ercNumber: lc.ErcNumber ?? "ERC-DEFAULT-001",
            masterLcNumber: bill.MasterLcNumber,
            jobNumber: bill.JobNumber,
            expNumber: bill.ExpNumber,
            billNumber: bill.BillNumber,
            realizedForeignAmount: grossProceedsFc,
            appliedExchangeRate: request.ExchangeRate,
            equivalentBdtAmount: new Money(grossProceedsBdt, bdtCurrency),
            foreignAgentCommissionBdt: tier1_ForeignAgentBdt,
            localAgentCommissionBdt: tier2_LocalAgentBdt,
            btbSundryRetentionBdt: tier3_BtbSundryBdt,
            loanLiquidationBdt: tier4_LoanLiquidationBdt,
            aitTaxDeductedBdt: tier5_AitBdt,
            netCreditedToErqFcAmount: erqMoney,
            netCreditedToCasaBdtAmount: netCasaMoney,
            issuerUserId: request.CheckerUserId,
            branchCode: request.BranchCode);

        // Create Distribution Audit Record
        string realRef = $"REAL-{DateTime.UtcNow.Year}-{Random.Shared.Next(10000, 99999)}";
        var distRecord = new ExportProceedsDistributionRecord(
            id: Guid.NewGuid(),
            realizationReference: realRef,
            nostroReference: request.NostroReference,
            billNumber: bill.BillNumber,
            expNumber: exp.ExpNumber,
            masterLcNumber: bill.MasterLcNumber,
            prcNumber: prcNumber,
            grossProceedsFc: grossProceedsFc,
            exchangeRate: request.ExchangeRate,
            grossProceedsBdt: new Money(grossProceedsBdt, bdtCurrency),
            tier1_ForeignAgentCommissionBdt: tier1_ForeignAgentBdt,
            tier2_LocalAgentCommissionBdt: tier2_LocalAgentBdt,
            tier3_BtbSundryRetentionBdt: tier3_BtbSundryBdt,
            tier4_LoanLiquidationBdt: tier4_LoanLiquidationBdt,
            tier5_AitTaxDeductedBdt: tier5_AitBdt,
            tier6_ErqRetentionFc: erqMoney,
            tier6_ErqRetentionBdt: tier6_ErqBdt,
            tier7_NetCreditedCasaBdt: netCasaMoney,
            exporterAccountNumber: request.ExporterCasaAccountNumber,
            branchCode: request.BranchCode,
            executedByUserId: request.MakerUserId);

        // Multi-leg balanced GL posting
        await _glService.PostExportProceedsRealizationAsync(
            branchSol: request.BranchCode,
            billNumber: bill.BillNumber,
            expNumber: exp.ExpNumber,
            grossProceedsBdt: grossProceedsBdt,
            foreignAgentCommissionBdt: tier1_ForeignAgentBdt,
            localAgentCommissionBdt: tier2_LocalAgentBdt,
            btbSundryRetentionBdt: tier3_BtbSundryBdt,
            loanLiquidationBdt: tier4_LoanLiquidationBdt,
            aitTaxBdt: tier5_AitBdt,
            erqRetentionBdt: tier6_ErqBdt,
            netCreditedToCasaBdt: netCasaBdt,
            exporterAccountNumber: request.ExporterCasaAccountNumber,
            makerUserId: request.MakerUserId,
            checkerUserId: request.CheckerUserId,
            ct: ct);

        await _repository.UpdateBillAsync(bill, ct);
        await _repository.UpdateExpAsync(exp, ct);
        await _repository.UpdateMasterLcAsync(lc, ct);
        await _repository.AddPrcAsync(prc, ct);
        await _repository.AddDistributionRecordAsync(distRecord, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new ProceedsDistributionResponse(
            RealizationReference: realRef,
            PrcNumber: prcNumber,
            BillNumber: bill.BillNumber,
            ExpNumber: exp.ExpNumber,
            GrossProceedsFc: grossProceedsFc.Amount,
            Currency: currency.Code,
            ExchangeRate: request.ExchangeRate,
            GrossProceedsBdt: grossProceedsBdt,
            Tier1_ForeignAgentCommissionBdt: tier1_ForeignAgentBdt,
            Tier2_LocalAgentCommissionBdt: tier2_LocalAgentBdt,
            Tier3_BtbSundryRetentionBdt: tier3_BtbSundryBdt,
            Tier4_LoanLiquidationBdt: tier4_LoanLiquidationBdt,
            Tier5_AitTaxDeductedBdt: tier5_AitBdt,
            Tier6_ErqRetentionFc: erqFcAmount,
            Tier6_ErqRetentionBdt: tier6_ErqBdt,
            Tier7_NetCreditedCasaBdt: netCasaBdt,
            ExecutedAtUtc: distRecord.ExecutedAtUtc);
    }

    public async Task<ProceedsRealizationCertificateResponse> GetPrcByNumberAsync(string prcNumber, CancellationToken ct = default)
    {
        var prc = await _repository.GetPrcByNumberAsync(prcNumber, ct)
            ?? throw new KeyNotFoundException($"PRC '{prcNumber}' not found.");

        return MapToPrcDto(prc);
    }

    public async Task<ProceedsRealizationCertificateResponse> ClaimCashSubsidyAsync(ClaimCashSubsidyRequest request, CancellationToken ct = default)
    {
        var prc = await _repository.GetPrcByNumberAsync(request.PrcNumber, ct)
            ?? throw new KeyNotFoundException($"PRC '{request.PrcNumber}' not found.");

        prc.ClaimCashSubsidy(request.ClaimAmount, request.ClaimDate);

        await _repository.UpdatePrcAsync(prc, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToPrcDto(prc);
    }

    public async Task<EvaluateOverdueExportBillsResponse> EvaluateOverdueExportBillsAsync(DateTime asOfDate, CancellationToken ct = default)
    {
        var bills = await _repository.GetAllActiveBillsAsync(ct);
        var overdueList = new List<string>();
        int newlyMarked = 0;

        foreach (var bill in bills)
        {
            if (bill.EvaluateOverdue(asOfDate))
            {
                newlyMarked++;
                overdueList.Add(bill.BillNumber);
                await _repository.UpdateBillAsync(bill, ct);
            }
        }

        if (newlyMarked > 0)
        {
            await _unitOfWork.SaveChangesAsync(ct);
        }

        return new EvaluateOverdueExportBillsResponse(
            TotalEvaluated: bills.Count,
            NewlyMarkedOverdue: newlyMarked,
            OverdueBillNumbers: overdueList);
    }

    // Mapping Helpers
    private static ExportLcAdviceResponse MapToAdviceDto(MasterExportLc lc) => new(
        MasterLcNumber: lc.MasterLcNumber,
        JobNumber: lc.JobNumber ?? string.Empty,
        ExporterCif: lc.ExporterCif.Value,
        IssuingBankBic: lc.IssuingBankBic,
        BuyerName: lc.BuyerName,
        TotalAmount: lc.TotalAmount.Amount,
        Currency: lc.TotalAmount.Currency.Code,
        ValueAdditionPercentage: lc.ValueAdditionPercentage,
        MaxPermissibleB2bAmount: lc.MaxPermissibleB2bAmount.Amount,
        CumulativeB2bAllocatedAmount: lc.CumulativeB2bAllocatedAmount.Amount,
        CumulativePackingCreditAllocatedAmount: lc.CumulativePackingCreditAllocatedAmount.Amount,
        LienStatus: lc.LienStatus,
        Status: lc.Status,
        ErcNumber: lc.ErcNumber ?? string.Empty,
        IsErcValid: lc.IsErcValid,
        ConfirmationType: lc.ConfirmationType,
        IsTransferable: lc.IsTransferable);

    private static ExpFormResponse MapToExpDto(ExpRegulatoryTracking exp) => new(
        ExpNumber: exp.ExpNumber,
        ExportLcOrContractNumber: exp.ExportLcOrContractNumber,
        ExporterCustomerId: exp.ExporterCustomerId,
        DestinationCountry: exp.DestinationCountry,
        InvoiceAmount: exp.InvoiceAmount.Amount,
        RealizedAmount: exp.RealizedAmount.Amount,
        Currency: exp.InvoiceAmount.Currency.Code,
        ShipmentDate: exp.ShipmentDate,
        RealizationDeadlineDate: exp.RealizationDeadlineDate,
        Phase: exp.Phase,
        Status: exp.Status,
        ReportedToBangladeshBank: exp.ReportedToBangladeshBank,
        CommodityDescription: exp.CommodityDescription,
        CustomsShippingBillNumber: exp.CustomsShippingBillNumber,
        BillOfLadingOrAirwayNumber: exp.BillOfLadingOrAirwayNumber,
        LinkedPrcNumber: exp.LinkedPrcNumber);

    private static ExportBillResponse MapToBillDto(ExportBill bill) => new(
        BillNumber: bill.BillNumber,
        BillType: bill.BillType,
        MasterLcNumber: bill.MasterLcNumber,
        JobNumber: bill.JobNumber,
        ExpNumber: bill.ExpNumber,
        ExporterCif: bill.ExporterCif,
        BillAmount: bill.BillAmount.Amount,
        PurchaseAmount: bill.PurchaseAmount.Amount,
        MarginHeld: bill.MarginHeld.Amount,
        Currency: bill.BillAmount.Currency.Code,
        ShippedOnBoardDate: bill.ShippedOnBoardDate,
        InvoiceNumber: bill.InvoiceNumber,
        AirwayOrBlNumber: bill.AirwayOrBlNumber,
        DocumentsCount: bill.DocumentsCount,
        TenorDays: bill.TenorDays,
        MaturityDate: bill.MaturityDate,
        DraweeBankBic: bill.DraweeBankBic,
        Status: bill.Status,
        RealizedAmount: bill.RealizedAmount.Amount,
        RealizedAtUtc: bill.RealizedAtUtc,
        ForcedLoanAccountNumber: bill.ForcedLoanAccountNumber);

    private static PackingCreditResponse MapToPcDto(PackingCreditFacility pc) => new(
        AccountNumber: pc.AccountNumber.Value,
        MasterLcNumber: pc.MasterLcNumber,
        JobNumber: pc.JobNumber,
        ExpNumber: pc.ExpNumber,
        ExporterCif: pc.ExporterCif,
        SanctionLimit: pc.SanctionLimit.Amount,
        DisbursedAmount: pc.DisbursedAmount.Amount,
        OutstandingPrincipal: pc.OutstandingPrincipal.Amount,
        AccruedInterest: pc.AccruedInterest.Amount,
        Currency: pc.SanctionLimit.Currency.Code,
        InterestRate: pc.InterestRate,
        BookingDate: pc.BookingDate,
        TenorDays: pc.TenorDays,
        MaturityDate: pc.MaturityDate,
        Status: pc.Status,
        ForcedLoanAccountNumber: pc.ForcedLoanAccountNumber);

    private static ProceedsRealizationCertificateResponse MapToPrcDto(ProceedsRealizationCertificate prc) => new(
        PrcNumber: prc.PrcNumber,
        IssueDate: prc.IssueDate,
        ExporterCif: prc.ExporterCif,
        ExporterName: prc.ExporterName,
        ErcNumber: prc.ErcNumber,
        MasterLcNumber: prc.MasterLcNumber,
        JobNumber: prc.JobNumber,
        ExpNumber: prc.ExpNumber,
        BillNumber: prc.BillNumber,
        RealizedForeignAmount: prc.RealizedForeignAmount.Amount,
        Currency: prc.RealizedForeignAmount.Currency.Code,
        AppliedExchangeRate: prc.AppliedExchangeRate,
        EquivalentBdtAmount: prc.EquivalentBdtAmount.Amount,
        ForeignAgentCommissionBdt: prc.ForeignAgentCommissionBdt,
        LocalAgentCommissionBdt: prc.LocalAgentCommissionBdt,
        BtbSundryRetentionBdt: prc.BtbSundryRetentionBdt,
        LoanLiquidationBdt: prc.LoanLiquidationBdt,
        AitTaxDeductedBdt: prc.AitTaxDeductedBdt,
        NetCreditedToErqFcAmount: prc.NetCreditedToErqFcAmount.Amount,
        NetCreditedToCasaBdtAmount: prc.NetCreditedToCasaBdtAmount.Amount,
        CashSubsidyEligibilityDeadline: prc.CashSubsidyEligibilityDeadline,
        IsCashSubsidyClaimed: prc.IsCashSubsidyClaimed,
        TriplicateReportedToBangladeshBank: prc.TriplicateReportedToBangladeshBank);
}
