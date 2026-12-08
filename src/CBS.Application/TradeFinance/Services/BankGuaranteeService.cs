using CBS.Application.Common.Interfaces;
using CBS.Application.GeneralLedger.Services;
using CBS.Application.TradeFinance.DTOs;
using CBS.Domain.Deposits;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;

namespace CBS.Application.TradeFinance.Services;

// ARCHITECTURAL INTENT:
// Enterprise Bank Guarantee Service orchestrating Module 5.4 full lifecycle
// (Draft -> UNSCR Sanction Screening -> Maker-Checker Issuance + Contra GL + FDR/DPS Auto-Lien
//  -> Documentary Amendments -> Margin Increase/Decrease -> Monthly/Quarterly Commission Accrual
//  -> Claim Encashment Waterfall w/ Forced Loan -> Cancellation w/ Margin Refund & Lien Auto-Release)
// per Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.0 and 5.4.1-i through 5.4.1-xiv.
public sealed class BankGuaranteeService : IBankGuaranteeService
{
    private readonly IBankGuaranteeRepository _bgRepository;
    private readonly IDepositLienRepository _depositLienRepository;
    private readonly ITermDepositRepository _termDepositRepository;
    private readonly IDpsRepository _dpsRepository;
    private readonly IGeneralLedgerService _glService;
    private readonly IUnitOfWork _unitOfWork;

    public BankGuaranteeService(
        IBankGuaranteeRepository bgRepository,
        IDepositLienRepository depositLienRepository,
        ITermDepositRepository termDepositRepository,
        IDpsRepository dpsRepository,
        IGeneralLedgerService glService,
        IUnitOfWork unitOfWork)
    {
        _bgRepository = bgRepository ?? throw new ArgumentNullException(nameof(bgRepository));
        _depositLienRepository = depositLienRepository ?? throw new ArgumentNullException(nameof(depositLienRepository));
        _termDepositRepository = termDepositRepository ?? throw new ArgumentNullException(nameof(termDepositRepository));
        _dpsRepository = dpsRepository ?? throw new ArgumentNullException(nameof(dpsRepository));
        _glService = glService ?? throw new ArgumentNullException(nameof(glService));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<EnterpriseBankGuaranteeResponse> CreateDraftAsync(
        CreateBankGuaranteeDraftRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var existing = await _bgRepository.GetByBgNumberAsync(request.BgNumber, ct);
        if (existing is not null)
            throw new InvalidOperationException($"Bank Guarantee '{request.BgNumber}' already exists.");

        var currency = Currency.FromCode(request.CurrencyCode);
        var amount = new Money(request.GuaranteeAmount, currency);
        var cif = new CifNumber(request.ApplicantCif);

        var bg = BankGuarantee.CreateDraft(
            id: Guid.NewGuid(),
            bgNumber: request.BgNumber,
            type: request.Type,
            applicantCif: cif,
            applicantName: request.ApplicantName,
            applicantDomicile: request.ApplicantDomicile,
            applicantCountry: request.ApplicantCountry,
            counterGuaranteeReference: request.CounterGuaranteeReference,
            counterGuaranteeIssuingBankBic: request.CounterGuaranteeIssuingBankBic,
            counterGuaranteeExpiryDate: request.CounterGuaranteeExpiryDate,
            beneficiaryName: request.BeneficiaryName,
            beneficiaryAddress: request.BeneficiaryAddress,
            beneficiaryDomicile: request.BeneficiaryDomicile,
            beneficiaryCountry: request.BeneficiaryCountry,
            advisingBankBic: request.AdvisingBankBic,
            issuingBranchCode: request.IssuingBranchCode,
            guaranteeAmount: amount,
            exchangeRate: request.ExchangeRate,
            marginPercentage: request.MarginPercentage,
            operativeAccountNumber: request.OperativeAccountNumber,
            collateralDepositAccountNumber: request.CollateralDepositAccountNumber,
            collateralDepositType: request.CollateralDepositType,
            commissionSettlementSource: request.CommissionSettlementSource,
            commissionNostroAccountCode: request.CommissionNostroAccountCode,
            commissionRealizationMode: request.CommissionRealizationMode,
            commissionRatePerQuarter: request.CommissionRatePerQuarter,
            issueDate: request.IssueDate,
            effectiveDate: request.EffectiveDate,
            expiryDate: request.ExpiryDate,
            claimPeriodDays: request.ClaimPeriodDays,
            expiryType: request.ExpiryType,
            makerUserId: request.MakerUserId,
            misSectorCode: request.MisSectorCode,
            misPurposeCode: request.MisPurposeCode,
            userDefinedFields: request.UserDefinedFields);

        // Pre-validate collateral deposit balance & unencumbered state on Draft (BRPD 5.4.1-ix)
        if (!string.IsNullOrWhiteSpace(bg.CollateralDepositAccountNumber))
        {
            await ValidateCollateralDepositAvailabilityAsync(bg, ct);
        }

        await _bgRepository.AddAsync(bg, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(bg);
    }

    public async Task<EnterpriseBankGuaranteeResponse> PerformSanctionScreeningAsync(
        string bgNumber,
        ScreenBankGuaranteeSanctionRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var bg = await _bgRepository.GetByBgNumberWithDetailsAsync(bgNumber, ct)
            ?? throw new KeyNotFoundException($"Bank Guarantee '{bgNumber}' was not found.");

        if (request.Passed)
            bg.PassSanctionScreening(request.OfficerUserId, request.Remarks);
        else
            bg.FlagSanctionHit(request.OfficerUserId, request.Remarks ?? "UNSCR / Bangladesh Bank sanction match.");

        await _bgRepository.UpdateAsync(bg, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(bg);
    }

    public async Task<EnterpriseBankGuaranteeResponse> AuthorizeIssuanceAsync(
        string bgNumber,
        AuthorizeBankGuaranteeRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var bg = await _bgRepository.GetByBgNumberWithDetailsAsync(bgNumber, ct)
            ?? throw new KeyNotFoundException($"Bank Guarantee '{bgNumber}' was not found.");

        // 1. Validate domain invariants before posting GL or placing collateral lien
        bg.AuthorizeIssuance(request.CheckerUserId, "PENDING");

        // 2. Place FDR / DPS Auto-Lien if Collateral Deposit Account linked (BRPD 5.4.1-ix, xiii)
        if (!string.IsNullOrWhiteSpace(bg.CollateralDepositAccountNumber))
        {
            decimal requiredLienBdt = await ValidateCollateralDepositAvailabilityAsync(bg, ct);
            string lienId = $"BG-LIEN-{bg.BgNumber}";
            string depositType = bg.CollateralDepositType ?? "FDR";

            var lienFacility = new DepositLienFacility(
                id: lienId,
                depositAccountId: bg.CollateralDepositAccountNumber,
                depositType: depositType,
                loanAccountId: bg.BgNumber,
                sanctionedLoanLimit: bg.EquivalentBdtAmount,
                encumberedAmount: Money.Bdt(requiredLienBdt),
                maximumLtvPercentage: 100m,
                placedByOfficerId: request.CheckerUserId,
                referenceDocument: $"BG-MARGIN-LIEN-{bg.BgNumber}");

            if (depositType == "FDR")
            {
                var fdr = await _termDepositRepository.GetByFdrAccountNumberAsync(bg.CollateralDepositAccountNumber, ct)
                    ?? await _termDepositRepository.GetContractByIdAsync(bg.CollateralDepositAccountNumber, ct)
                    ?? throw new KeyNotFoundException($"Collateral FDR '{bg.CollateralDepositAccountNumber}' not found.");
                fdr.MarkLien(Money.Bdt(requiredLienBdt), bg.BgNumber);
                await _termDepositRepository.UpdateAsync(fdr, ct);
            }
            else
            {
                var dps = await _dpsRepository.GetByDpsAccountNumberAsync(bg.CollateralDepositAccountNumber, ct)
                    ?? await _dpsRepository.GetByIdAsync(bg.CollateralDepositAccountNumber, ct)
                    ?? throw new KeyNotFoundException($"Collateral DPS '{bg.CollateralDepositAccountNumber}' not found.");
                dps.MarkLien(lienId, $"Auto-Lien against Bank Guarantee {bg.BgNumber}");
                await _dpsRepository.UpdateAsync(dps, ct);
            }

            await _depositLienRepository.AddAsync(lienFacility, ct);
            bg.AttachDepositLien(lienId, Money.Bdt(requiredLienBdt));
        }

        // 3. Post balanced Contingent Contra, Cash Margin Hold, and Commission/VAT GL voucher
        var voucher = await _glService.PostBankGuaranteeIssuanceAsync(
            branchSol: bg.IssuingBranchCode,
            bgNumber: bg.BgNumber,
            guaranteeAmountBdt: bg.EquivalentBdtAmount.Amount,
            cashMarginBdt: bg.CashMarginAmount.Amount,
            commissionBdt: bg.CommissionAmount.Amount,
            vatBdt: bg.VatAmount.Amount,
            commissionSource: bg.CommissionSettlementSource,
            realizationMode: bg.CommissionRealizationMode,
            operativeAccountNumber: bg.OperativeAccountNumber,
            commissionNostroAccountCode: bg.CommissionNostroAccountCode,
            makerUserId: bg.MakerUserId,
            checkerUserId: request.CheckerUserId,
            ct: ct);

        bg.AttachLifecycleVoucher(voucher.VoucherNumber, isIssuance: true);

        await _bgRepository.UpdateAsync(bg, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(bg);
    }

    public async Task<EnterpriseBankGuaranteeResponse> AmendGuaranteeAsync(
        string bgNumber,
        EnterpriseAmendBankGuaranteeRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var bg = await _bgRepository.GetByBgNumberWithDetailsAsync(bgNumber, ct)
            ?? throw new KeyNotFoundException($"Bank Guarantee '{bgNumber}' was not found.");

        var (addCommBdt, addVatBdt) = bg.AmendEnterprise(
            mode: request.DocumentMode,
            amountDeltaBdt: request.AmountDeltaBdt,
            newExpiryDate: request.NewExpiryDate,
            approvalReference: request.ApprovalReference,
            dischargeMemoRef: request.DischargeMemoReference,
            makerUserId: request.MakerUserId,
            checkerUserId: request.CheckerUserId,
            voucherNumber: null);

        if (request.AmountDeltaBdt != 0m || addCommBdt > 0m)
        {
            var voucher = await _glService.PostBankGuaranteeAmendmentAsync(
                branchSol: bg.IssuingBranchCode,
                bgNumber: bg.BgNumber,
                amountDeltaBdt: request.AmountDeltaBdt,
                additionalCommissionBdt: addCommBdt,
                additionalVatBdt: addVatBdt,
                commissionSource: bg.CommissionSettlementSource,
                realizationMode: bg.CommissionRealizationMode,
                operativeAccountNumber: bg.OperativeAccountNumber,
                commissionNostroAccountCode: bg.CommissionNostroAccountCode,
                makerUserId: request.MakerUserId,
                checkerUserId: request.CheckerUserId,
                ct: ct);

            bg.AttachLifecycleVoucher(voucher.VoucherNumber);
        }

        await _bgRepository.UpdateAsync(bg, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(bg);
    }

    public async Task<EnterpriseBankGuaranteeResponse> AdjustCashMarginAsync(
        string bgNumber,
        AdjustBankGuaranteeMarginRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var bg = await _bgRepository.GetByBgNumberWithDetailsAsync(bgNumber, ct)
            ?? throw new KeyNotFoundException($"Bank Guarantee '{bgNumber}' was not found.");

        string operativeAccount = bg.OperativeAccountNumber ?? bg.ApplicantCif.Value;

        bg.AdjustCashMargin(
            actionType: request.ActionType,
            adjustmentAmountBdt: request.AdjustmentAmountBdt,
            officerUserId: request.OfficerUserId,
            remarks: request.Remarks,
            voucherNumber: "PENDING");

        var voucher = await _glService.PostBankGuaranteeMarginAdjustmentAsync(
            branchSol: bg.IssuingBranchCode,
            bgNumber: bg.BgNumber,
            actionType: request.ActionType,
            adjustmentAmountBdt: request.AdjustmentAmountBdt,
            operativeAccountNumber: operativeAccount,
            makerUserId: request.OfficerUserId,
            checkerUserId: bg.CheckerUserId,
            ct: ct);

        bg.AttachLifecycleVoucher(voucher.VoucherNumber);

        await _bgRepository.UpdateAsync(bg, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(bg);
    }

    public async Task<EnterpriseBankGuaranteeResponse> RealizeNextCommissionAccrualAsync(
        string bgNumber,
        RealizeBgCommissionAccrualRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var bg = await _bgRepository.GetByBgNumberWithDetailsAsync(bgNumber, ct)
            ?? throw new KeyNotFoundException($"Bank Guarantee '{bgNumber}' was not found.");

        var nextDueItem = bg.CommissionAccrualSchedule
            .Where(i => !i.IsRealized && i.AccrualDueDate <= request.AsOfDate)
            .OrderBy(i => i.PeriodNumber)
            .FirstOrDefault();

        decimal realizedAmt = bg.RealizeNextCommissionAccrual(request.AsOfDate, request.OfficerUserId, "PENDING");

        var voucher = await _glService.PostBankGuaranteeCommissionAccrualAsync(
            branchSol: bg.IssuingBranchCode,
            bgNumber: bg.BgNumber,
            periodNumber: nextDueItem!.PeriodNumber,
            accrualAmountBdt: realizedAmt,
            officerUserId: request.OfficerUserId,
            checkerUserId: bg.CheckerUserId,
            ct: ct);

        bg.AttachLifecycleVoucher(voucher.VoucherNumber, realizedPeriodNumber: nextDueItem.PeriodNumber);

        await _bgRepository.UpdateAsync(bg, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(bg);
    }

    public async Task<EnterpriseBankGuaranteeResponse> InvokeClaimAsync(
        string bgNumber,
        InvokeGuaranteeClaimRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var bg = await _bgRepository.GetByBgNumberWithDetailsAsync(bgNumber, ct)
            ?? throw new KeyNotFoundException($"Bank Guarantee '{bgNumber}' was not found.");

        bg.InvokeClaim(request.ClaimLetterReference, request.ClaimDate, request.SupervisorUserId);

        await _bgRepository.UpdateAsync(bg, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(bg);
    }

    public async Task<EnterpriseBankGuaranteeResponse> EncashClaimAsync(
        string bgNumber,
        EncashBankGuaranteeClaimRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var bg = await _bgRepository.GetByBgNumberWithDetailsAsync(bgNumber, ct)
            ?? throw new KeyNotFoundException($"Bank Guarantee '{bgNumber}' was not found.");

        string? generatedForcedLoanRef = request.ConvertShortfallToForcedLoan
            ? (string.IsNullOrWhiteSpace(request.ForcedLoanReference) ? $"FL-BG-{bg.BgNumber}-{DateTime.UtcNow:yyyyMMdd}" : request.ForcedLoanReference)
            : null;

        var (marginAppropriated, shortfall) = bg.EncashClaim(
            claimAmountBdt: request.ClaimAmountBdt,
            convertShortfallToForcedLoan: request.ConvertShortfallToForcedLoan,
            forcedLoanReference: generatedForcedLoanRef,
            supervisorUserId: request.SupervisorUserId,
            voucherNumber: "PENDING");

        var voucher = await _glService.PostBankGuaranteeClaimEncashmentAsync(
            branchSol: bg.IssuingBranchCode,
            bgNumber: bg.BgNumber,
            claimAmountBdt: request.ClaimAmountBdt,
            marginAppropriatedBdt: marginAppropriated,
            shortfallBdt: shortfall,
            convertShortfallToForcedLoan: request.ConvertShortfallToForcedLoan,
            isOverseasBeneficiary: bg.BeneficiaryDomicile == GuaranteePartyDomicile.Foreign,
            operativeAccountNumber: bg.OperativeAccountNumber,
            nostroAccountCode: bg.CommissionNostroAccountCode ?? "NOSTRO-USD-CITI",
            forcedLoanReference: bg.ForcedLoanReference,
            supervisorUserId: request.SupervisorUserId,
            checkerUserId: bg.CheckerUserId,
            ct: ct);

        bg.AttachLifecycleVoucher(voucher.VoucherNumber);

        await _bgRepository.UpdateAsync(bg, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(bg);
    }

    public async Task<EnterpriseBankGuaranteeResponse> CancelGuaranteeAsync(
        string bgNumber,
        EnterpriseCancelBankGuaranteeRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var bg = await _bgRepository.GetByBgNumberWithDetailsAsync(bgNumber, ct)
            ?? throw new KeyNotFoundException($"Bank Guarantee '{bgNumber}' was not found.");

        var (remainingLiability, remainingMargin) = bg.CancelEnterprise(
            mode: request.DocumentMode,
            releaseReference: request.ReleaseReference,
            cancelDate: request.CancelDate,
            supervisorUserId: request.SupervisorUserId,
            voucherNumber: null);

        // Auto-release linked FDR / DPS DepositLienFacility upon BG closure (BRPD 5.4.1-xiii)
        if (!string.IsNullOrWhiteSpace(bg.ActiveDepositLienId))
        {
            string lienId = bg.ActiveDepositLienId;
            var lien = await _depositLienRepository.GetByIdAsync(lienId, ct);
            if (lien is not null && lien.Status == DepositLienStatus.Active)
            {
                lien.Release(request.SupervisorUserId, $"Released upon Bank Guarantee {bg.BgNumber} closure ({request.DocumentMode}).");
                await _depositLienRepository.UpdateAsync(lien, ct);
            }

            if (bg.CollateralDepositType == "FDR" && !string.IsNullOrWhiteSpace(bg.CollateralDepositAccountNumber))
            {
                var fdr = await _termDepositRepository.GetByFdrAccountNumberAsync(bg.CollateralDepositAccountNumber, ct)
                    ?? await _termDepositRepository.GetContractByIdAsync(bg.CollateralDepositAccountNumber, ct);
                if (fdr is not null && fdr.IsLienMarked)
                {
                    fdr.ReleaseLien(request.ReleaseReference);
                    await _termDepositRepository.UpdateAsync(fdr, ct);
                }
            }
            else if (bg.CollateralDepositType == "DPS" && !string.IsNullOrWhiteSpace(bg.CollateralDepositAccountNumber))
            {
                var dps = await _dpsRepository.GetByDpsAccountNumberAsync(bg.CollateralDepositAccountNumber, ct)
                    ?? await _dpsRepository.GetByIdAsync(bg.CollateralDepositAccountNumber, ct);
                if (dps is not null && dps.IsLienMarked)
                {
                    dps.ReleaseLien(lienId);
                    await _dpsRepository.UpdateAsync(dps, ct);
                }
            }

            bg.MarkDepositLienReleased();
        }

        if (remainingLiability > 0m || remainingMargin > 0m)
        {
            var voucher = await _glService.PostBankGuaranteeCancellationAsync(
                branchSol: bg.IssuingBranchCode,
                bgNumber: bg.BgNumber,
                remainingLiabilityBdt: remainingLiability,
                remainingCashMarginBdt: remainingMargin,
                operativeAccountNumber: bg.OperativeAccountNumber,
                supervisorUserId: request.SupervisorUserId,
                checkerUserId: bg.CheckerUserId,
                ct: ct);

            bg.AttachLifecycleVoucher(voucher.VoucherNumber);
        }

        await _bgRepository.UpdateAsync(bg, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToResponse(bg);
    }

    public async Task<EnterpriseBankGuaranteeResponse?> GetByBgNumberAsync(
        string bgNumber,
        CancellationToken ct = default)
    {
        var bg = await _bgRepository.GetByBgNumberWithDetailsAsync(bgNumber, ct);
        return bg is null ? null : MapToResponse(bg);
    }

    private async Task<decimal> ValidateCollateralDepositAvailabilityAsync(BankGuarantee bg, CancellationToken ct)
    {
        string collateralAcc = bg.CollateralDepositAccountNumber!;
        string depositType = bg.CollateralDepositType ?? "FDR";
        decimal requiredLienBdt = bg.CashMarginAmount.Amount > 0m
            ? bg.CashMarginAmount.Amount
            : bg.EquivalentBdtAmount.Amount;

        var existingLien = await _depositLienRepository.GetActiveLienByDepositAccountAsync(collateralAcc, ct);
        if (existingLien is not null)
        {
            throw new InvariantViolationException(
                "CollateralAlreadyEncumberedInvariant",
                "BRPD Circular 12/2024 (5.4.1-ix, xiii)",
                $"Collateral {depositType} '{collateralAcc}' already has an active lien '{existingLien.Id}' for facility '{existingLien.LoanAccountId}'.");
        }

        if (depositType == "FDR")
        {
            var fdr = await _termDepositRepository.GetByFdrAccountNumberAsync(collateralAcc, ct)
                ?? await _termDepositRepository.GetContractByIdAsync(collateralAcc, ct)
                ?? throw new KeyNotFoundException($"Collateral FDR '{collateralAcc}' was not found.");

            if (fdr.Status != TermDepositStatus.Active || fdr.IsLienMarked)
            {
                throw new InvariantViolationException(
                    "InvalidCollateralStatusInvariant",
                    "BRPD Circular 12/2024 (5.4.1-ix, xiii)",
                    $"Collateral FDR '{collateralAcc}' is in status '{fdr.Status}' (IsLienMarked={fdr.IsLienMarked}) and cannot secure BG '{bg.BgNumber}'.");
            }

            if (fdr.PrincipalAmount.Amount < requiredLienBdt)
            {
                throw new InvariantViolationException(
                    "InsufficientCollateralCoverageInvariant",
                    "BRPD Circular 12/2024 (5.4.1-ix)",
                    $"Collateral FDR principal ({fdr.PrincipalAmount.Amount}) is less than required coverage ({requiredLienBdt}).");
            }
        }
        else
        {
            var dps = await _dpsRepository.GetByDpsAccountNumberAsync(collateralAcc, ct)
                ?? await _dpsRepository.GetByIdAsync(collateralAcc, ct)
                ?? throw new KeyNotFoundException($"Collateral DPS '{collateralAcc}' was not found.");

            if (dps.Status != DpsStatus.Active || dps.IsLienMarked)
            {
                throw new InvariantViolationException(
                    "InvalidCollateralStatusInvariant",
                    "BRPD Circular 12/2024 (5.4.1-ix, xiii)",
                    $"Collateral DPS '{collateralAcc}' is in status '{dps.Status}' (IsLienMarked={dps.IsLienMarked}) and cannot secure BG '{bg.BgNumber}'.");
            }

            decimal dpsBalance = dps.TotalPrincipalPaid.Amount + dps.TotalInterestAccrued.Amount;
            if (dpsBalance < requiredLienBdt)
            {
                throw new InvariantViolationException(
                    "InsufficientCollateralCoverageInvariant",
                    "BRPD Circular 12/2024 (5.4.1-ix)",
                    $"Collateral DPS balance ({dpsBalance}) is less than required coverage ({requiredLienBdt}).");
            }
        }

        return requiredLienBdt;
    }

    private static EnterpriseBankGuaranteeResponse MapToResponse(BankGuarantee bg)
    {
        return new EnterpriseBankGuaranteeResponse(
            Id: bg.Id,
            BgNumber: bg.BgNumber,
            Type: bg.Type,
            Status: bg.Status,
            ApplicantCif: bg.ApplicantCif.Value,
            ApplicantName: bg.ApplicantName,
            ApplicantDomicile: bg.ApplicantDomicile,
            ApplicantCountry: bg.ApplicantCountry,
            CounterGuaranteeReference: bg.CounterGuaranteeReference,
            CounterGuaranteeIssuingBankBic: bg.CounterGuaranteeIssuingBankBic,
            CounterGuaranteeExpiryDate: bg.CounterGuaranteeExpiryDate,
            BeneficiaryName: bg.BeneficiaryName,
            BeneficiaryAddress: bg.BeneficiaryAddress,
            BeneficiaryDomicile: bg.BeneficiaryDomicile,
            BeneficiaryCountry: bg.BeneficiaryCountry,
            AdvisingBankBic: bg.AdvisingBankBic,
            SwiftMt760Text: bg.SwiftMt760Text,
            IssuingBranchCode: bg.IssuingBranchCode,
            CurrencyCode: bg.CurrencyCode,
            GuaranteeAmount: bg.GuaranteeAmount.Amount,
            ExchangeRate: bg.ExchangeRate,
            EquivalentBdtAmount: bg.EquivalentBdtAmount.Amount,
            OutstandingGuaranteeAmount: bg.OutstandingGuaranteeAmount.Amount,
            EncashedAmount: bg.EncashedAmount.Amount,
            CashMarginAmount: bg.CashMarginAmount.Amount,
            MarginPercentage: bg.MarginPercentage,
            OperativeAccountNumber: bg.OperativeAccountNumber,
            CollateralDepositAccountNumber: bg.CollateralDepositAccountNumber,
            CollateralDepositType: bg.CollateralDepositType,
            CollateralLienAmount: bg.CollateralLienAmount.Amount,
            ActiveDepositLienId: bg.ActiveDepositLienId,
            CommissionSettlementSource: bg.CommissionSettlementSource,
            CommissionNostroAccountCode: bg.CommissionNostroAccountCode,
            CommissionRealizationMode: bg.CommissionRealizationMode,
            CommissionRatePerQuarter: bg.CommissionRatePerQuarter,
            CommissionAmount: bg.CommissionAmount.Amount,
            VatAmount: bg.VatAmount.Amount,
            TotalFeePayable: bg.TotalFeePayable.Amount,
            RecognizedCommissionAmount: bg.RecognizedCommissionAmount.Amount,
            DeferredCommissionAmount: bg.DeferredCommissionAmount.Amount,
            IssueDate: bg.IssueDate,
            EffectiveDate: bg.EffectiveDate,
            ExpiryDate: bg.ExpiryDate,
            ClaimPeriodDays: bg.ClaimPeriodDays,
            ExpiryType: bg.ExpiryType,
            SanctionScreeningPassed: bg.SanctionScreeningPassed,
            SanctionRemarks: bg.SanctionRemarks,
            MakerUserId: bg.MakerUserId,
            CheckerUserId: bg.CheckerUserId,
            AuthorizedAtUtc: bg.AuthorizedAtUtc,
            MisSectorCode: bg.MisSectorCode,
            MisPurposeCode: bg.MisPurposeCode,
            UserDefinedFields: bg.GetUserDefinedFields(),
            ForcedLoanReference: bg.ForcedLoanReference,
            LastAmendmentMode: bg.LastAmendmentMode,
            CancellationMode: bg.CancellationMode,
            ReleaseLetterReference: bg.ReleaseLetterReference,
            OriginalReturned: bg.OriginalReturned,
            CancelledDate: bg.CancelledDate,
            IssuanceVoucherNumber: bg.IssuanceVoucherNumber,
            LastLifecycleVoucherNumber: bg.LastLifecycleVoucherNumber,
            Amendments: bg.Amendments
                .OrderBy(a => a.AmendmentSequence)
                .Select(a => new BgAmendmentRecordDto(
                    a.Id,
                    a.AmendmentSequence,
                    a.DocumentMode,
                    a.PreviousAmountBdt,
                    a.NewAmountBdt,
                    a.PreviousExpiryDate,
                    a.NewExpiryDate,
                    a.AdditionalCommissionBdt,
                    a.AdditionalVatBdt,
                    a.ApprovalReference,
                    a.DischargeMemoReference,
                    a.MakerUserId,
                    a.CheckerUserId,
                    a.VoucherNumber,
                    a.AmendedAtUtc))
                .ToList(),
            CommissionAccrualSchedule: bg.CommissionAccrualSchedule
                .OrderBy(c => c.PeriodNumber)
                .Select(c => new BgCommissionAccrualItemDto(
                    c.Id,
                    c.PeriodNumber,
                    c.AccrualDueDate,
                    c.AccrualAmountBdt,
                    c.IsRealized,
                    c.RealizedAtUtc,
                    c.RealizedByUserId,
                    c.VoucherNumber))
                .ToList(),
            MarginLedgerEntries: bg.MarginLedgerEntries
                .OrderBy(m => m.CreatedAtUtc)
                .Select(m => new BgMarginLedgerEntryDto(
                    m.Id,
                    m.ActionType,
                    m.AmountDeltaBdt,
                    m.ResultingMarginBalanceBdt,
                    m.VoucherNumber,
                    m.OfficerUserId,
                    m.Remarks,
                    m.CreatedAtUtc))
                .ToList());
    }
}
