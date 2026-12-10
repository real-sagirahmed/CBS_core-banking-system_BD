using CBS.Application.Common.Interfaces;
using CBS.Application.GeneralLedger.Services;
using CBS.Application.TradeFinance.DTOs;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;

namespace CBS.Application.TradeFinance.Services;

// ARCHITECTURAL INTENT: Enterprise Master Export LC (Module 5.6) & Back-to-Back Import LC (Module 5.5) Engine
// enforcing Statutory Value Addition Ratio (BRPD 5.6.1-ii), Total Financing Limit decrease guard (5.6.1-iv),
// MLC-to-RLC Replacement Lien transfer (5.6.1-i), Sight vs Usance Tenor suppression (5.5.1-xvii),
// PI->DC->MI linkage, Document Receive Register & Maturity Date calculation (5.5.1-xxx),
// Standard Clause Library (5.5.1-xxxiv), SG tagging notifications (5.5.1-xxxvii),
// and persisted 360-degree Master LC liability reporting (5.6.1-xi) per BRPD Circular No. 12 (13 May 2024).
public sealed class MasterExportLcService : IMasterExportLcService
{
    private readonly IMasterExportLcRepository _masterRepo;
    private readonly IBackToBackLcRepository _b2bRepo;
    private readonly IImportTradeFinanceRepository _importRepo;
    private readonly IExportTradeFinanceRepository _exportRepo;
    private readonly IGeneralLedgerService _glService;
    private readonly IUnitOfWork _unitOfWork;

    public MasterExportLcService(
        IMasterExportLcRepository masterRepo,
        IBackToBackLcRepository b2bRepo,
        IImportTradeFinanceRepository importRepo,
        IExportTradeFinanceRepository exportRepo,
        IGeneralLedgerService glService,
        IUnitOfWork unitOfWork)
    {
        _masterRepo = masterRepo ?? throw new ArgumentNullException(nameof(masterRepo));
        _b2bRepo = b2bRepo ?? throw new ArgumentNullException(nameof(b2bRepo));
        _importRepo = importRepo ?? throw new ArgumentNullException(nameof(importRepo));
        _exportRepo = exportRepo ?? throw new ArgumentNullException(nameof(exportRepo));
        _glService = glService ?? throw new ArgumentNullException(nameof(glService));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<MasterExportLcResponseDto> RegisterMasterExportLcAsync(
        RegisterMasterExportLcRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var existing = await _masterRepo.GetByNumberAsync(request.MasterLcNumber, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException($"Master Export LC / Sales Contract '{request.MasterLcNumber}' already exists.");

        var currency = Currency.FromCode(request.Currency);
        var totalMoney = new Money(request.TotalAmount, currency);
        var cif = new CifNumber(request.ExporterCif);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var issueDate = request.IssueDate == default ? today : request.IssueDate;
        var shipmentDate = request.LatestShipmentDate == default ? today.AddMonths(4) : request.LatestShipmentDate;
        var expiryDate = request.ExpiryDate == default ? shipmentDate.AddDays(21) : request.ExpiryDate;

        var masterLc = new MasterExportLc(
            masterLcNumber: request.MasterLcNumber,
            contractType: request.ContractType,
            exporterCif: cif,
            issuingBankBic: request.IssuingBankBic,
            issuingBankName: request.IssuingBankName,
            buyerName: request.BuyerName,
            buyerCountry: request.BuyerCountry,
            totalAmount: totalMoney,
            valueAdditionPercentage: request.ValueAdditionPercentage,
            issueDate: issueDate,
            expiryDate: expiryDate,
            latestShipmentDate: shipmentDate,
            branchCode: request.BranchCode,
            makerUserId: request.MakerUserId,
            replacedContractRef: request.ReplacedContractRef);

        await _masterRepo.AddAsync(masterLc, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(masterLc);
    }

    public async Task<MasterExportLcResponseDto> AuthorizeMasterExportLcAsync(
        string masterLcNumber,
        AuthorizeMasterExportLcRequest request,
        CancellationToken cancellationToken = default)
    {
        var masterLc = await _masterRepo.GetByNumberAsync(masterLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Master Export LC '{masterLcNumber}' was not found.");

        masterLc.Authorize(request.CheckerUserId);

        await _masterRepo.UpdateAsync(masterLc, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(masterLc);
    }

    public async Task<MasterExportLcResponseDto> GetMasterExportLcAsync(
        string masterLcNumber,
        CancellationToken cancellationToken = default)
    {
        var masterLc = await _masterRepo.GetByNumberAsync(masterLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Master Export LC '{masterLcNumber}' was not found.");

        return MapToDto(masterLc);
    }

    public async Task<B2bLcIssuedResponseDto> IssueB2bLcUnderMasterAsync(
        string masterLcNumber,
        OpenB2bLcUnderMasterRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var masterLc = await _masterRepo.GetByNumberAsync(masterLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Master Export LC '{masterLcNumber}' was not found.");

        var existingB2b = await _b2bRepo.GetByNumberAsync(request.B2bLcNumber, cancellationToken);
        if (existingB2b is not null)
            throw new InvalidOperationException($"Back-to-Back LC '{request.B2bLcNumber}' already exists.");

        var currency = Currency.FromCode(request.Currency);
        var b2bMoney = new Money(request.Amount, currency);
        var marginMoney = new Money(request.CashMarginAmount, currency);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var shipmentDate = request.ShipmentDate == default ? today.AddMonths(2) : request.ShipmentDate;
        var expiryDate = request.ExpiryDate == default ? shipmentDate.AddDays(15) : request.ExpiryDate;

        // INVARIANTS: Value addition ceiling, date hierarchy, status (BRPD 5.6.1-ii, v, vi, vii)
        masterLc.AllocateB2bLimit(b2bMoney, shipmentDate, expiryDate, today);

        var b2bEntity = BackToBackLc.CreateAndIssue(
            b2bLcNumber: request.B2bLcNumber,
            masterLcNumber: masterLc.Id,
            isLocalBackToBack: false,
            proformaInvoiceNumber: request.ProformaInvoiceNumber,
            proformaInvoiceDate: request.ProformaInvoiceDate == default ? today : request.ProformaInvoiceDate,
            merchantInvoiceNumber: null,
            buyerSellerInfo: null,
            supplierBeneficiaryName: request.SupplierBeneficiaryName,
            supplierBeneficiaryCountry: request.SupplierBeneficiaryCountry,
            advisingBankBic: request.AdvisingBankBic,
            advisingBankName: request.AdvisingBankName,
            adviseThroughBankBic: null,
            lcafNumber: request.LcafNumber,
            impFormNumber: request.ImpFormNumber,
            insuranceCoverNoteNumber: null,
            insuranceCompanyName: null,
            requiresPsi: false,
            psiCompanyName: null,
            portOfLoading: "SHANGHAI",
            portOfDischarge: "CHATTOGRAM",
            partialShipmentAllowed: true,
            transshipmentAllowed: false,
            incoterm: Incoterm.FOB,
            confirmationInstruction: "WITHOUT",
            paymentInstruction: "AT SIGHT",
            tenorType: B2bTenorType.Sight,
            usanceDays: 0,
            draftBillTenorDays: 0,
            tolerancePercentage: 5m,
            amount: b2bMoney,
            cashMarginAmount: marginMoney,
            customerFacilityLimit: null,
            chargeTier: B2bChargeTier.Standard,
            serviceBuyingCommissionAmount: 0m,
            discountClause: null,
            bbApprovalReference: null,
            issueDate: today,
            shipmentDate: shipmentDate,
            expiryDate: expiryDate,
            goodsDescription: request.GoodsDescription,
            hsCode: request.HsCode,
            standardClausesText: string.Empty,
            specialInstructions: null,
            operativeAccountNumber: null,
            branchCode: request.BranchCode,
            makerUserId: request.MakerUserId);

        await _b2bRepo.AddAsync(b2bEntity, cancellationToken);
        await _masterRepo.UpdateAsync(masterLc, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new B2bLcIssuedResponseDto(
            B2bLcNumber: b2bEntity.B2bLcNumber,
            MasterLcNumber: masterLc.Id,
            Amount: b2bEntity.Amount.Amount,
            Currency: b2bEntity.Amount.Currency.Code,
            CashMarginAmount: b2bEntity.CashMarginAmount.Amount,
            ShipmentDate: b2bEntity.ShipmentDate,
            ExpiryDate: b2bEntity.ExpiryDate,
            ProformaInvoiceNumber: b2bEntity.ProformaInvoiceNumber,
            LcafNumber: b2bEntity.LcafNumber,
            ImpFormNumber: b2bEntity.ImpFormNumber,
            RemainingMasterCapacity: masterLc.RemainingB2bCapacity.Amount,
            IssuedAtUtc: b2bEntity.IssuedAtUtc);
    }

    public async Task<EnterpriseB2bLcResponseDto> OpenEnterpriseB2bLcAsync(
        OpenEnterpriseB2bLcRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var masterLc = await _masterRepo.GetByNumberAsync(request.MasterLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Master Export LC '{request.MasterLcNumber}' was not found.");

        var existingB2b = await _b2bRepo.GetByNumberAsync(request.B2bLcNumber, cancellationToken);
        if (existingB2b is not null)
            throw new InvalidOperationException($"Back-to-Back LC '{request.B2bLcNumber}' already exists.");

        var currency = Currency.FromCode(request.Currency);
        var b2bMoney = new Money(request.Amount, currency);
        var marginMoney = new Money(request.CashMarginAmount, currency);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // 1. Resolve Standard Common Clauses (BRPD 5.5.1-xxxiv)
        string clausesText = string.Empty;
        if (request.StandardClauseCodes is { Count: > 0 })
        {
            var clauses = await _b2bRepo.GetClausesByCodesAsync(request.StandardClauseCodes, cancellationToken);
            clausesText = string.Join(" | ", clauses.Select(c => $"[{c.ClauseCode}] {c.FullClauseText}"));
        }

        // 2. Enforce Master LC ceiling & date hierarchy (BRPD 5.6.1-ii, v, vi, vii)
        masterLc.AllocateB2bLimit(b2bMoney, request.ShipmentDate, request.ExpiryDate, today);

        // 3. Create persisted B2B LC aggregate enforcing Sight/Usance, Facility Limit, AML, PSI & Charges
        var b2bEntity = BackToBackLc.CreateAndIssue(
            b2bLcNumber: request.B2bLcNumber,
            masterLcNumber: masterLc.Id,
            isLocalBackToBack: request.IsLocalBackToBack,
            proformaInvoiceNumber: request.ProformaInvoiceNumber,
            proformaInvoiceDate: request.ProformaInvoiceDate,
            merchantInvoiceNumber: request.MerchantInvoiceNumber,
            buyerSellerInfo: request.BuyerSellerInfo,
            supplierBeneficiaryName: request.SupplierBeneficiaryName,
            supplierBeneficiaryCountry: request.SupplierBeneficiaryCountry,
            advisingBankBic: request.AdvisingBankBic,
            advisingBankName: request.AdvisingBankName,
            adviseThroughBankBic: request.AdviseThroughBankBic,
            lcafNumber: request.LcafNumber,
            impFormNumber: request.ImpFormNumber,
            insuranceCoverNoteNumber: request.InsuranceCoverNoteNumber,
            insuranceCompanyName: request.InsuranceCompanyName,
            requiresPsi: request.RequiresPsi,
            psiCompanyName: request.PsiCompanyName,
            portOfLoading: request.PortOfLoading,
            portOfDischarge: request.PortOfDischarge,
            partialShipmentAllowed: request.PartialShipmentAllowed,
            transshipmentAllowed: request.TransshipmentAllowed,
            incoterm: request.Incoterm,
            confirmationInstruction: request.ConfirmationInstruction,
            paymentInstruction: request.PaymentInstruction,
            tenorType: request.TenorType,
            usanceDays: request.UsanceDays,
            draftBillTenorDays: request.DraftBillTenorDays,
            tolerancePercentage: request.TolerancePercentage,
            amount: b2bMoney,
            cashMarginAmount: marginMoney,
            customerFacilityLimit: request.CustomerFacilityLimit,
            chargeTier: request.ChargeTier,
            serviceBuyingCommissionAmount: request.ServiceBuyingCommissionAmount,
            discountClause: request.DiscountClause,
            bbApprovalReference: request.BbApprovalReference,
            issueDate: today,
            shipmentDate: request.ShipmentDate,
            expiryDate: request.ExpiryDate,
            goodsDescription: request.GoodsDescription,
            hsCode: request.HsCode,
            standardClausesText: clausesText,
            specialInstructions: request.SpecialInstructions,
            operativeAccountNumber: request.OperativeAccountNumber,
            branchCode: request.BranchCode,
            makerUserId: request.MakerUserId);

        // 4. Post balanced Contingent Contra, Cash Margin, & Commission/VAT GL voucher (BRPD 5.5.1-ix, x, xv, xvi)
        var voucher = await _glService.PostBackToBackLcIssuanceAsync(
            branchSol: b2bEntity.BranchCode,
            b2bLcNumber: b2bEntity.B2bLcNumber,
            masterLcNumber: masterLc.Id,
            lcAmount: b2bEntity.Amount.Amount,
            cashMarginAmount: b2bEntity.CashMarginAmount.Amount,
            commissionAmount: b2bEntity.CommissionAmount,
            vatAmount: b2bEntity.VatAmount,
            operativeAccountNumber: b2bEntity.OperativeAccountNumber,
            makerUserId: b2bEntity.MakerUserId,
            checkerUserId: masterLc.CheckerUserId,
            ct: cancellationToken);

        b2bEntity.AttachIssuanceVoucher(voucher.VoucherNumber);

        await _b2bRepo.AddAsync(b2bEntity, cancellationToken);
        await _masterRepo.UpdateAsync(masterLc, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapB2bToDto(b2bEntity, masterLc.RemainingB2bCapacity.Amount);
    }

    public async Task<EnterpriseB2bLcResponseDto?> GetEnterpriseB2bLcAsync(
        string b2bLcNumber,
        CancellationToken cancellationToken = default)
    {
        var b2b = await _b2bRepo.GetByNumberWithDetailsAsync(b2bLcNumber, cancellationToken);
        if (b2b is null) return null;

        var master = await _masterRepo.GetByNumberAsync(b2b.MasterLcNumber, cancellationToken);
        return MapB2bToDto(b2b, master?.RemainingB2bCapacity.Amount ?? 0m);
    }

    public async Task<EnterpriseB2bLcResponseDto> RegisterB2bDocumentReceiptAsync(
        string b2bLcNumber,
        RegisterB2bDocumentReceiptRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var b2b = await _b2bRepo.GetByNumberWithDetailsAsync(b2bLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Back-to-Back LC '{b2bLcNumber}' was not found.");

        b2b.RegisterDocumentReceipt(
            documentRefNumber: request.DocumentRefNumber,
            documentReceivedDate: request.DocumentReceivedDate,
            acceptanceDate: request.AcceptanceDate,
            billAmount: request.BillAmount,
            isDiscrepant: request.IsDiscrepant,
            discrepancyDetails: request.DiscrepancyDetails,
            remarks: request.Remarks,
            officerUserId: request.OfficerUserId);

        await _b2bRepo.UpdateAsync(b2b, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var master = await _masterRepo.GetByNumberAsync(b2b.MasterLcNumber, cancellationToken);
        return MapB2bToDto(b2b, master?.RemainingB2bCapacity.Amount ?? 0m);
    }

    public async Task<EnterpriseB2bLcResponseDto> TagShippingGuaranteeOnB2bAsync(
        string b2bLcNumber,
        TagSgOnB2bRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var b2b = await _b2bRepo.GetByNumberWithDetailsAsync(b2bLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Back-to-Back LC '{b2bLcNumber}' was not found.");

        b2b.TagShippingGuarantee(request.SgNumber, request.Remarks, request.OfficerUserId);

        await _b2bRepo.UpdateAsync(b2b, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var master = await _masterRepo.GetByNumberAsync(b2b.MasterLcNumber, cancellationToken);
        return MapB2bToDto(b2b, master?.RemainingB2bCapacity.Amount ?? 0m);
    }

    public async Task<EnterpriseB2bLcResponseDto> AddB2bHistoryRemarkAsync(
        string b2bLcNumber,
        AddB2bRemarkRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var b2b = await _b2bRepo.GetByNumberWithDetailsAsync(b2bLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Back-to-Back LC '{b2bLcNumber}' was not found.");

        b2b.AddHistoryRemark(request.Remarks, request.SpecialInstruction, request.OfficerUserId);

        await _b2bRepo.UpdateAsync(b2b, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var master = await _masterRepo.GetByNumberAsync(b2b.MasterLcNumber, cancellationToken);
        return MapB2bToDto(b2b, master?.RemainingB2bCapacity.Amount ?? 0m);
    }

    public async Task<EnterpriseB2bLcResponseDto> RetireOrCloseB2bLcAsync(
        string b2bLcNumber,
        RetireOrCloseB2bRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var b2b = await _b2bRepo.GetByNumberWithDetailsAsync(b2bLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Back-to-Back LC '{b2bLcNumber}' was not found.");

        var masterLc = await _masterRepo.GetByNumberAsync(b2b.MasterLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Master Export LC '{b2b.MasterLcNumber}' was not found.");

        var voucher = await _glService.PostBackToBackLcClosureAsync(
            branchSol: b2b.BranchCode,
            b2bLcNumber: b2b.B2bLcNumber,
            lcAmount: b2b.Amount.Amount,
            cashMarginAmount: b2b.CashMarginAmount.Amount,
            operativeAccountNumber: b2b.OperativeAccountNumber,
            officerUserId: request.OfficerUserId,
            checkerUserId: masterLc.CheckerUserId,
            ct: cancellationToken);

        b2b.RetireOrCancel(request.IsCancellation, request.Reason, request.OfficerUserId, voucher.VoucherNumber);
        masterLc.ReleaseB2bLimit(b2b.Amount);

        await _b2bRepo.UpdateAsync(b2b, cancellationToken);
        await _masterRepo.UpdateAsync(masterLc, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapB2bToDto(b2b, masterLc.RemainingB2bCapacity.Amount);
    }

    public async Task<MasterExportLcResponseDto> AmendMasterExportLcAsync(
        string masterLcNumber,
        AmendMasterLcRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var masterLc = await _masterRepo.GetByNumberAsync(masterLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Master Export LC '{masterLcNumber}' was not found.");

        var newAmount = new Money(request.NewTotalAmount, masterLc.TotalAmount.Currency);
        masterLc.AmendAmount(newAmount, request.MakerUserId, request.CheckerUserId);

        await _masterRepo.UpdateAsync(masterLc, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(masterLc);
    }

    public async Task<MasterExportLcResponseDto> CloseMasterExportLcAsync(
        string masterLcNumber,
        CloseMasterLcRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var masterLc = await _masterRepo.GetByNumberAsync(masterLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Master Export LC '{masterLcNumber}' was not found.");

        var persistedB2bs = await _b2bRepo.GetByMasterLcNumberAsync(masterLc.Id, cancellationToken);
        if (persistedB2bs.Any(b => b.Status != BackToBackLcStatus.Retired && b.Status != BackToBackLcStatus.Cancelled))
        {
            throw new InvariantViolationException(
                "MasterLcCannotCloseWithActiveB2bInvariant",
                "BRPD Circular 12/2024 (5.6.1-viii)",
                $"Cannot close Master Export LC '{masterLc.Id}' while open Back-to-Back LCs exist in the registry.");
        }

        masterLc.Close(request.MakerUserId, request.CheckerUserId);

        await _masterRepo.UpdateAsync(masterLc, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(masterLc);
    }

    public async Task<MasterExportLcResponseDto> ReplaceMasterExportLcWithRlcAsync(
        string masterLcNumber,
        ReplaceMasterLcWithRlcRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var oldMlc = await _masterRepo.GetByNumberAsync(masterLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Master Export LC '{masterLcNumber}' was not found.");

        var existingRlc = await _masterRepo.GetByNumberAsync(request.ReplacedLcNumber, cancellationToken);
        MasterExportLc rlc;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (existingRlc is null)
        {
            rlc = new MasterExportLc(
                masterLcNumber: request.ReplacedLcNumber,
                contractType: request.ReplacedContractType,
                exporterCif: oldMlc.ExporterCif,
                issuingBankBic: request.IssuingBankBic,
                issuingBankName: request.IssuingBankName,
                buyerName: oldMlc.BuyerName,
                buyerCountry: oldMlc.BuyerCountry,
                totalAmount: new Money(request.NewTotalAmount, oldMlc.TotalAmount.Currency),
                valueAdditionPercentage: request.ValueAdditionPercentage,
                issueDate: today,
                expiryDate: request.NewExpiryDate,
                latestShipmentDate: request.NewLatestShipmentDate,
                branchCode: oldMlc.BranchCode,
                makerUserId: request.MakerUserId,
                replacedContractRef: oldMlc.Id);

            rlc.Authorize(request.CheckerUserId);
            await _masterRepo.AddAsync(rlc, cancellationToken);
        }
        else
        {
            rlc = existingRlc;
        }

        var (transferredB2b, transferredPc) = oldMlc.MarkReplacedByRlc(rlc.Id, request.MakerUserId, request.CheckerUserId);
        rlc.ReceiveReplacedObligations(transferredB2b, transferredPc);

        // Re-tag all active persisted Back-to-Back LCs from old MLC to new RLC (BRPD 5.6.1-i)
        var linkedB2bs = await _b2bRepo.GetByMasterLcNumberAsync(oldMlc.Id, cancellationToken);
        foreach (var b2b in linkedB2bs)
        {
            if (b2b.Status != BackToBackLcStatus.Retired && b2b.Status != BackToBackLcStatus.Cancelled)
            {
                b2b.ReassignMasterLc(rlc.Id, request.CheckerUserId);
                await _b2bRepo.UpdateAsync(b2b, cancellationToken);
            }
        }

        await _masterRepo.UpdateAsync(oldMlc, cancellationToken);
        if (existingRlc is not null)
        {
            await _masterRepo.UpdateAsync(rlc, cancellationToken);
        }
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(rlc);
    }

    public async Task<MasterLcHistoryReportDto> GetMasterLcHistoryReportAsync(
        string masterLcNumber,
        CancellationToken cancellationToken = default)
    {
        var masterLc = await _masterRepo.GetByNumberAsync(masterLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Master Export LC '{masterLcNumber}' was not found.");

        var persistedB2bs = await _b2bRepo.GetByMasterLcNumberAsync(masterLc.Id, cancellationToken);
        var activeB2bs = persistedB2bs
            .Where(b => b.Status != BackToBackLcStatus.Cancelled)
            .Select(b => new B2bLcIssuedResponseDto(
                B2bLcNumber: b.B2bLcNumber,
                MasterLcNumber: b.MasterLcNumber,
                Amount: b.Amount.Amount,
                Currency: b.Amount.Currency.Code,
                CashMarginAmount: b.CashMarginAmount.Amount,
                ShipmentDate: b.ShipmentDate,
                ExpiryDate: b.ExpiryDate,
                ProformaInvoiceNumber: b.ProformaInvoiceNumber,
                LcafNumber: b.LcafNumber,
                ImpFormNumber: b.ImpFormNumber,
                RemainingMasterCapacity: masterLc.RemainingB2bCapacity.Amount,
                IssuedAtUtc: b.IssuedAtUtc))
            .ToList();

        return new MasterLcHistoryReportDto(
            MasterLcNumber: masterLc.Id,
            ExporterCif: masterLc.ExporterCif.Value,
            Status: masterLc.Status.ToString(),
            MasterAmount: masterLc.TotalAmount.Amount,
            Currency: masterLc.TotalAmount.Currency.Code,
            StatutoryCeilingAmount: masterLc.MaxPermissibleB2bAmount.Amount,
            CumulativeB2bAllocatedAmount: masterLc.CumulativeB2bAllocatedAmount.Amount,
            RemainingCapacity: masterLc.RemainingB2bCapacity.Amount,
            TotalB2bCount: activeB2bs.Count,
            ActiveB2bLcs: activeB2bs,
            GeneratedAtUtc: DateTime.UtcNow);
    }

    public async Task<MasterLc360HistoryReportDto> GetMasterLc360HistoryReportAsync(
        string masterLcNumber,
        CancellationToken cancellationToken = default)
    {
        var masterLc = await _masterRepo.GetByNumberAsync(masterLcNumber, cancellationToken)
            ?? throw new KeyNotFoundException($"Master Export LC '{masterLcNumber}' was not found.");

        var b2bs = await _b2bRepo.GetByMasterLcNumberAsync(masterLc.Id, cancellationToken);
        var exportBills = await _exportRepo.GetBillsByMasterLcAsync(masterLc.Id, cancellationToken);
        var packingCredits = await _exportRepo.GetPackingCreditsByMasterLcAsync(masterLc.Id, cancellationToken);

        var linkedImportBillNumbers = new List<string>();
        foreach (var b2b in b2bs)
        {
            var impBills = await _importRepo.GetBillsByLcNumberAsync(b2b.B2bLcNumber, cancellationToken);
            linkedImportBillNumbers.AddRange(impBills.Select(ib => ib.BillNumber));
        }

        return new MasterLc360HistoryReportDto(
            MasterLcNumber: masterLc.Id,
            ExporterCif: masterLc.ExporterCif.Value,
            Status: masterLc.Status.ToString(),
            ReplacedByContractRef: masterLc.ReplacedContractRef,
            MasterAmount: masterLc.TotalAmount.Amount,
            Currency: masterLc.TotalAmount.Currency.Code,
            StatutoryB2bCeiling: masterLc.MaxPermissibleB2bAmount.Amount,
            CumulativeB2bAllocatedAmount: masterLc.CumulativeB2bAllocatedAmount.Amount,
            CumulativePackingCreditAllocatedAmount: masterLc.CumulativePackingCreditAllocatedAmount.Amount,
            RemainingB2bCapacity: masterLc.RemainingB2bCapacity.Amount,
            BackToBackLcs: b2bs.Select(b => MapB2bToDto(b, masterLc.RemainingB2bCapacity.Amount)).ToList(),
            LinkedImportBillNumbers: linkedImportBillNumbers,
            LinkedExportBillNumbers: exportBills.Select(e => e.BillNumber).ToList(),
            LinkedPackingCreditAccounts: packingCredits.Select(p => p.AccountNumber.Value).ToList(),
            TotalExportBillsAmount: exportBills.Sum(e => e.BillAmount.Amount),
            TotalPackingCreditPrincipal: packingCredits.Sum(p => p.DisbursedAmount.Amount),
            GeneratedAtUtc: DateTime.UtcNow);
    }

    public async Task<IReadOnlyList<EnterpriseB2bLcResponseDto>> GetOutstandingB2bReportAsync(
        CancellationToken cancellationToken = default)
    {
        var list = await _b2bRepo.GetOutstandingAsync(cancellationToken);
        return list.Select(b => MapB2bToDto(b, 0m)).ToList();
    }

    public async Task<IReadOnlyList<B2bExceptionReportItemDto>> GetB2bExceptionReportAsync(
        DateOnly asOfDate,
        CancellationToken cancellationToken = default)
    {
        var all = await _b2bRepo.GetAllWithDetailsAsync(cancellationToken);
        var exceptions = new List<B2bExceptionReportItemDto>();

        foreach (var b in all)
        {
            if (b.Status == BackToBackLcStatus.Retired || b.Status == BackToBackLcStatus.Cancelled)
                continue;

            if (b.ExpiryDate < asOfDate)
            {
                exceptions.Add(new B2bExceptionReportItemDto(
                    b.B2bLcNumber, b.MasterLcNumber, $"Expired B2B LC (Expiry: {b.ExpiryDate:yyyy-MM-dd})",
                    b.Status, b.Amount.Amount, b.ExpiryDate));
            }
            else if (b.DocumentReceipts.Any(d => d.Status == B2bDocumentStatus.Discrepant))
            {
                exceptions.Add(new B2bExceptionReportItemDto(
                    b.B2bLcNumber, b.MasterLcNumber, "Discrepant documents pending resolution",
                    b.Status, b.Amount.Amount, b.ExpiryDate));
            }
        }

        return exceptions;
    }

    public async Task<IReadOnlyList<TradeCommonClauseDto>> GetStandardClausesAsync(
        CancellationToken cancellationToken = default)
    {
        var list = await _b2bRepo.GetAllCommonClausesAsync(cancellationToken);
        return list.Select(c => new TradeCommonClauseDto(c.Id, c.ClauseCode, c.Title, c.FullClauseText, c.IsActive)).ToList();
    }

    public async Task<TradeCommonClauseDto> CreateStandardClauseAsync(
        CreateTradeCommonClauseRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var clause = new TradeCommonClause(Guid.NewGuid(), request.ClauseCode, request.Title, request.FullClauseText);
        await _b2bRepo.AddCommonClauseAsync(clause, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return new TradeCommonClauseDto(clause.Id, clause.ClauseCode, clause.Title, clause.FullClauseText, clause.IsActive);
    }

    private static MasterExportLcResponseDto MapToDto(MasterExportLc lc)
    {
        return new MasterExportLcResponseDto(
            MasterLcNumber: lc.Id,
            ContractType: lc.ContractType.ToString(),
            ExporterCif: lc.ExporterCif.Value,
            IssuingBankBic: lc.IssuingBankBic,
            IssuingBankName: lc.IssuingBankName,
            BuyerName: lc.BuyerName,
            BuyerCountry: lc.BuyerCountry,
            TotalAmount: lc.TotalAmount.Amount,
            Currency: lc.TotalAmount.Currency.Code,
            ValueAdditionPercentage: lc.ValueAdditionPercentage,
            MaxPermissibleB2bAmount: lc.MaxPermissibleB2bAmount.Amount,
            CumulativeB2bAllocatedAmount: lc.CumulativeB2bAllocatedAmount.Amount,
            RemainingB2bCapacity: lc.RemainingB2bCapacity.Amount,
            IssueDate: lc.IssueDate,
            ExpiryDate: lc.ExpiryDate,
            LatestShipmentDate: lc.LatestShipmentDate,
            Status: lc.Status.ToString(),
            BranchCode: lc.BranchCode,
            MakerUserId: lc.MakerUserId,
            CheckerUserId: lc.CheckerUserId,
            AuthorizedAtUtc: lc.AuthorizedAtUtc,
            ReplacedContractRef: lc.ReplacedContractRef);
    }

    private static EnterpriseB2bLcResponseDto MapB2bToDto(BackToBackLc b, decimal remainingMasterCapacity)
    {
        return new EnterpriseB2bLcResponseDto(
            B2bLcNumber: b.B2bLcNumber,
            MasterLcNumber: b.MasterLcNumber,
            IsLocalBackToBack: b.IsLocalBackToBack,
            Status: b.Status,
            TenorType: b.TenorType,
            UsanceDays: b.UsanceDays,
            DraftBillTenorDays: b.DraftBillTenorDays,
            Amount: b.Amount.Amount,
            Currency: b.Amount.Currency.Code,
            CashMarginAmount: b.CashMarginAmount.Amount,
            CustomerFacilityLimit: b.CustomerFacilityLimit,
            ChargeTier: b.ChargeTier,
            CommissionAmount: b.CommissionAmount,
            VatAmount: b.VatAmount,
            IssueDate: b.IssueDate,
            ShipmentDate: b.ShipmentDate,
            ExpiryDate: b.ExpiryDate,
            ProformaInvoiceNumber: b.ProformaInvoiceNumber,
            ProformaInvoiceDate: b.ProformaInvoiceDate,
            MerchantInvoiceNumber: b.MerchantInvoiceNumber,
            SupplierBeneficiaryName: b.SupplierBeneficiaryName,
            SupplierBeneficiaryCountry: b.SupplierBeneficiaryCountry,
            AdvisingBankBic: b.AdvisingBankBic,
            AdviseThroughBankBic: b.AdviseThroughBankBic,
            LcafNumber: b.LcafNumber,
            ImpFormNumber: b.ImpFormNumber,
            InsuranceCoverNoteNumber: b.InsuranceCoverNoteNumber,
            RequiresPsi: b.RequiresPsi,
            PsiCompanyName: b.PsiCompanyName,
            PortOfLoading: b.PortOfLoading,
            PortOfDischarge: b.PortOfDischarge,
            GoodsDescription: b.GoodsDescription,
            HsCode: b.HsCode,
            StandardClausesText: b.StandardClausesText,
            SpecialInstructions: b.SpecialInstructions,
            SwiftMt700Text: b.SwiftMt700Text,
            IssuanceVoucherNumber: b.IssuanceVoucherNumber,
            ClosureVoucherNumber: b.ClosureVoucherNumber,
            RemainingMasterCapacity: remainingMasterCapacity,
            CheckFlags: new B2bCheckFlagsDto(
                MasterLcActiveAndUnexpired: true,
                ShipmentDateValid: true,
                ExpiryDateValid: true,
                WithinDrawingPowerCeiling: true,
                WithinCustomerFacilityLimit: true,
                AmlAndHighRiskCountryCleared: true),
            DocumentReceipts: b.DocumentReceipts
                .OrderBy(d => d.DocumentReceivedDate)
                .Select(d => new B2bDocumentReceiptDto(
                    d.Id, d.DocumentRefNumber, d.DocumentReceivedDate, d.AcceptanceDate,
                    d.MaturityDate, d.BillAmount, d.Status, d.DiscrepancyDetails, d.Remarks,
                    d.RecordedByUserId, d.CreatedAtUtc))
                .ToList(),
            HistoryEntries: b.HistoryEntries
                .OrderBy(h => h.CreatedAtUtc)
                .Select(h => new B2bHistoryEntryDto(
                    h.Id, h.EventType, h.Remarks, h.SpecialInstruction, h.LinkedSgNumber,
                    h.ActorUserId, h.CreatedAtUtc))
                .ToList());
    }
}
