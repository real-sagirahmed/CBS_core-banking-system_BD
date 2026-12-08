using System.Text.Json;
using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT: Module 5.4 Enterprise Bank Guarantee & Contingent Liability Lifecycle Engine
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.0 and 5.4.1-i through 5.4.1-xiv.
// 1. Regulatory Lock [BRPD 5.0]: Sanction screening must pass before BG authorization.
// 2. Regulatory Lock [BRPD 5.4.1-i]: EffectiveDate >= IssueDate; Maker != Checker (SoD).
// 3. Regulatory Lock [BRPD 5.4.1-ii, iii]: Value decrease or pre-expiry cancellation without original BG requires ByMemo beneficiary discharge.
// 4. Regulatory Lock [BRPD 5.4.1-vi, viii]: Foreign applicant requires Counter-Guarantee bank BIC & ref; CounterGuaranteeExpiryDate >= ExpiryDate + ClaimPeriodDays + 15 days.
// 5. Regulatory Lock [BRPD 5.4.1-ix, xiii]: Linked FDR/DPS collateral cannot be already encumbered and must auto-lien on issuance & auto-release on closure.
// 6. Regulatory Lock [BRPD 5.4.1-iv]: Claim encashment appropriates held cash margin first and converts uncovered shortfall into Operative debit or Forced Loan while reversing Contingent Contra GL.
public class BankGuarantee : AggregateRoot<Guid>
{
    private readonly List<BankGuaranteeAmendmentRecord> _amendments = [];
    private readonly List<BankGuaranteeCommissionAccrualItem> _commissionAccrualSchedule = [];
    private readonly List<BankGuaranteeMarginLedgerEntry> _marginLedgerEntries = [];

    public string BgNumber { get; private set; }
    public GuaranteeType Type { get; private set; }
    public CifNumber ApplicantCif { get; private set; }
    public string ApplicantName { get; private set; }
    public GuaranteePartyDomicile ApplicantDomicile { get; private set; }
    public string ApplicantCountry { get; private set; }
    public string? CounterGuaranteeReference { get; private set; }
    public string? CounterGuaranteeIssuingBankBic { get; private set; }
    public DateOnly? CounterGuaranteeExpiryDate { get; private set; }

    public string BeneficiaryName { get; private set; }
    public string BeneficiaryAddress { get; private set; }
    public GuaranteePartyDomicile BeneficiaryDomicile { get; private set; }
    public string BeneficiaryCountry { get; private set; }
    public string? AdvisingBankBic { get; private set; }
    public string? SwiftMt760Text { get; private set; }
    public string IssuingBranchCode { get; private set; }

    public string CurrencyCode { get; private set; }
    public decimal ExchangeRate { get; private set; }
    public Money GuaranteeAmount { get; private set; }
    public Money EquivalentBdtAmount { get; private set; }
    public Money OutstandingGuaranteeAmount { get; private set; }
    public Money EncashedAmount { get; private set; }
    public Money CashMarginAmount { get; private set; }
    public string? OperativeAccountNumber { get; private set; }
    public string? CollateralDepositAccountNumber { get; private set; } // Linked FDR/DPS Account for Lien
    public string? CollateralDepositType { get; private set; } // "FDR" or "DPS"
    public Money CollateralLienAmount { get; private set; }
    public string? ActiveDepositLienId { get; private set; }
    public decimal MarginPercentage { get; private set; }

    public CommissionSettlementSource CommissionSettlementSource { get; private set; }
    public string? CommissionNostroAccountCode { get; private set; }
    public CommissionRealizationMode CommissionRealizationMode { get; private set; }
    public decimal CommissionRatePerQuarter { get; private set; }
    public Money CommissionAmount { get; private set; }
    public Money VatAmount { get; private set; }
    public Money TotalFeePayable { get; private set; }
    public Money RecognizedCommissionAmount { get; private set; }
    public Money DeferredCommissionAmount { get; private set; }

    public DateOnly IssueDate { get; private set; }
    public DateOnly EffectiveDate { get; private set; }
    public DateOnly ExpiryDate { get; private set; }
    public int ClaimPeriodDays { get; private set; }
    public GuaranteeExpiryType ExpiryType { get; private set; }
    public BankGuaranteeStatus Status { get; private set; }

    public bool SanctionScreeningPassed { get; private set; }
    public string? SanctionScreenedBy { get; private set; }
    public DateTime? SanctionScreenedAtUtc { get; private set; }
    public string? SanctionRemarks { get; private set; }

    public string MakerUserId { get; private set; }
    public string? CheckerUserId { get; private set; }
    public DateTime? AuthorizedAtUtc { get; private set; }
    public string MisSectorCode { get; private set; }
    public string MisPurposeCode { get; private set; }
    public string UserDefinedFieldsJson { get; private set; }

    public GuaranteeDocumentMode? LastAmendmentMode { get; private set; }
    public string? AmendmentReference { get; private set; }
    public string? ClaimLetterReference { get; private set; }
    public DateOnly? ClaimDate { get; private set; }
    public string? ForcedLoanReference { get; private set; }
    public GuaranteeDocumentMode? CancellationMode { get; private set; }
    public string? ReleaseLetterReference { get; private set; }
    public bool OriginalReturned { get; private set; }
    public DateOnly? CancelledDate { get; private set; }
    public string? IssuanceVoucherNumber { get; private set; }
    public string? LastLifecycleVoucherNumber { get; private set; }

    public IReadOnlyCollection<BankGuaranteeAmendmentRecord> Amendments => _amendments.AsReadOnly();
    public IReadOnlyCollection<BankGuaranteeCommissionAccrualItem> CommissionAccrualSchedule => _commissionAccrualSchedule.AsReadOnly();
    public IReadOnlyCollection<BankGuaranteeMarginLedgerEntry> MarginLedgerEntries => _marginLedgerEntries.AsReadOnly();

    #pragma warning disable CS8618
    private BankGuarantee() : base(Guid.Empty) { }
    #pragma warning restore CS8618

    /// <summary>
    /// Backward-compatible constructor preserved for legacy /api/v1/trade/guarantees endpoints and unit tests.
    /// </summary>
    public BankGuarantee(
        Guid id,
        string bgNumber,
        GuaranteeType type,
        CifNumber applicantCif,
        string beneficiaryName,
        string beneficiaryAddress,
        string issuingBranchCode,
        Money guaranteeAmount,
        decimal marginPercentage,
        string? collateralDepositAccount,
        decimal commissionRatePerQuarter,
        DateOnly issueDate,
        DateOnly expiryDate,
        int claimPeriodDays,
        GuaranteeExpiryType expiryType,
        string makerUserId,
        string checkerUserId,
        string misSectorCode = "SEC-TRADE-BG") : base(id)
    {
        if (string.IsNullOrWhiteSpace(bgNumber)) throw new ArgumentException("BG number is required.", nameof(bgNumber));
        if (string.IsNullOrWhiteSpace(beneficiaryName)) throw new ArgumentException("Beneficiary name is required.", nameof(beneficiaryName));
        if (string.IsNullOrWhiteSpace(beneficiaryAddress)) throw new ArgumentException("Beneficiary address is required.", nameof(beneficiaryAddress));
        if (string.IsNullOrWhiteSpace(issuingBranchCode)) throw new ArgumentException("Issuing branch code is required.", nameof(issuingBranchCode));
        if (string.IsNullOrWhiteSpace(makerUserId)) throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));
        if (string.IsNullOrWhiteSpace(checkerUserId)) throw new ArgumentException("Checker User ID is required.", nameof(checkerUserId));
        ArgumentNullException.ThrowIfNull(applicantCif, nameof(applicantCif));
        ArgumentNullException.ThrowIfNull(guaranteeAmount, nameof(guaranteeAmount));

        if (guaranteeAmount.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidGuaranteeAmountInvariant",
                "BRPD Circular 12/2024 (5.4.1)",
                $"Guarantee amount must be strictly positive (provided: {guaranteeAmount.Amount}).");
        }

        if (expiryDate <= issueDate)
        {
            throw new InvariantViolationException(
                "InvalidGuaranteeExpiryDateInvariant",
                "BRPD Circular 12/2024 (5.4.1-i)",
                $"Guarantee expiry date ({expiryDate}) must be strictly after issue date ({issueDate}).");
        }

        // Maker-Checker Separation Invariant (BRPD 1.3.18, 10.3.5-x)
        if (makerUserId.Equals(checkerUserId, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvariantViolationException(
                "MakerCheckerSeparationInvariant",
                "BRPD Circular 12/2024 (1.3.18, 10.3.5-x)",
                $"Maker '{makerUserId}' cannot authorize their own Bank Guarantee issuance.");
        }

        if (marginPercentage < 0 || marginPercentage > 100)
        {
            throw new InvariantViolationException(
                "InvalidMarginPercentageInvariant",
                "BRPD Circular 12/2024 (5.4.1-ix)",
                $"Margin percentage must be between 0% and 100% (provided: {marginPercentage}%).");
        }

        decimal marginAmount = Math.Round(guaranteeAmount.Amount * (marginPercentage / 100m), 2, MidpointRounding.AwayFromZero);
        var cashMargin = Money.Bdt(marginAmount);

        int totalDays = (expiryDate.DayNumber - issueDate.DayNumber) + claimPeriodDays;
        int quarters = Math.Max(1, (int)Math.Ceiling(totalDays / 90.0));
        decimal baseCommission = Math.Round(guaranteeAmount.Amount * (commissionRatePerQuarter / 100m) * quarters, 2, MidpointRounding.AwayFromZero);
        decimal commissionAmt = Math.Max(1000m, baseCommission);
        var commission = Money.Bdt(commissionAmt);

        decimal vatAmt = Math.Round(commissionAmt * 0.15m, 2, MidpointRounding.AwayFromZero);
        var vat = Money.Bdt(vatAmt);

        BgNumber = bgNumber.Trim().ToUpperInvariant();
        Type = type;
        ApplicantCif = applicantCif;
        ApplicantName = applicantCif.Value;
        ApplicantDomicile = GuaranteePartyDomicile.Local;
        ApplicantCountry = "BANGLADESH";
        BeneficiaryName = beneficiaryName.Trim();
        BeneficiaryAddress = beneficiaryAddress.Trim();
        BeneficiaryDomicile = GuaranteePartyDomicile.Local;
        BeneficiaryCountry = "BANGLADESH";
        IssuingBranchCode = issuingBranchCode.Trim();
        CurrencyCode = "BDT";
        ExchangeRate = 1.0m;
        GuaranteeAmount = guaranteeAmount;
        EquivalentBdtAmount = guaranteeAmount;
        OutstandingGuaranteeAmount = guaranteeAmount;
        EncashedAmount = Money.Bdt(0m);
        CashMarginAmount = cashMargin;
        CollateralDepositAccountNumber = collateralDepositAccount?.Trim();
        CollateralLienAmount = Money.Bdt(0m);
        MarginPercentage = marginPercentage;
        CommissionSettlementSource = CommissionSettlementSource.OperativeAccount;
        CommissionRealizationMode = CommissionRealizationMode.OneTimeUpfront;
        CommissionRatePerQuarter = commissionRatePerQuarter;
        CommissionAmount = commission;
        VatAmount = vat;
        TotalFeePayable = commission + vat;
        RecognizedCommissionAmount = commission;
        DeferredCommissionAmount = Money.Bdt(0m);
        IssueDate = issueDate;
        EffectiveDate = issueDate;
        ExpiryDate = expiryDate;
        ClaimPeriodDays = claimPeriodDays;
        ExpiryType = expiryType;
        Status = BankGuaranteeStatus.Issued;
        SanctionScreeningPassed = true;
        MakerUserId = makerUserId.Trim();
        CheckerUserId = checkerUserId.Trim();
        AuthorizedAtUtc = DateTime.UtcNow;
        MisSectorCode = misSectorCode.Trim();
        MisPurposeCode = "GENERAL-BG";
        UserDefinedFieldsJson = "{}";
    }

    private BankGuarantee(
        Guid id,
        string bgNumber,
        GuaranteeType type,
        CifNumber applicantCif,
        string applicantName,
        GuaranteePartyDomicile applicantDomicile,
        string applicantCountry,
        string? counterGuaranteeReference,
        string? counterGuaranteeIssuingBankBic,
        DateOnly? counterGuaranteeExpiryDate,
        string beneficiaryName,
        string beneficiaryAddress,
        GuaranteePartyDomicile beneficiaryDomicile,
        string beneficiaryCountry,
        string? advisingBankBic,
        string issuingBranchCode,
        Money guaranteeAmount,
        decimal exchangeRate,
        Money equivalentBdtAmount,
        Money cashMarginAmount,
        decimal marginPercentage,
        string? operativeAccountNumber,
        string? collateralDepositAccountNumber,
        string? collateralDepositType,
        CommissionSettlementSource commissionSettlementSource,
        string? commissionNostroAccountCode,
        CommissionRealizationMode commissionRealizationMode,
        decimal commissionRatePerQuarter,
        Money commissionAmount,
        Money vatAmount,
        Money recognizedCommissionAmount,
        Money deferredCommissionAmount,
        DateOnly issueDate,
        DateOnly effectiveDate,
        DateOnly expiryDate,
        int claimPeriodDays,
        GuaranteeExpiryType expiryType,
        string makerUserId,
        string misSectorCode,
        string misPurposeCode,
        string userDefinedFieldsJson) : base(id)
    {
        BgNumber = bgNumber;
        Type = type;
        ApplicantCif = applicantCif;
        ApplicantName = applicantName;
        ApplicantDomicile = applicantDomicile;
        ApplicantCountry = applicantCountry;
        CounterGuaranteeReference = counterGuaranteeReference;
        CounterGuaranteeIssuingBankBic = counterGuaranteeIssuingBankBic;
        CounterGuaranteeExpiryDate = counterGuaranteeExpiryDate;
        BeneficiaryName = beneficiaryName;
        BeneficiaryAddress = beneficiaryAddress;
        BeneficiaryDomicile = beneficiaryDomicile;
        BeneficiaryCountry = beneficiaryCountry;
        AdvisingBankBic = advisingBankBic;
        IssuingBranchCode = issuingBranchCode;
        CurrencyCode = guaranteeAmount.Currency.Code;
        ExchangeRate = exchangeRate;
        GuaranteeAmount = guaranteeAmount;
        EquivalentBdtAmount = equivalentBdtAmount;
        OutstandingGuaranteeAmount = equivalentBdtAmount;
        EncashedAmount = Money.Bdt(0m);
        CashMarginAmount = cashMarginAmount;
        OperativeAccountNumber = operativeAccountNumber;
        CollateralDepositAccountNumber = collateralDepositAccountNumber;
        CollateralDepositType = collateralDepositType;
        CollateralLienAmount = Money.Bdt(0m);
        MarginPercentage = marginPercentage;
        CommissionSettlementSource = commissionSettlementSource;
        CommissionNostroAccountCode = commissionNostroAccountCode;
        CommissionRealizationMode = commissionRealizationMode;
        CommissionRatePerQuarter = commissionRatePerQuarter;
        CommissionAmount = commissionAmount;
        VatAmount = vatAmount;
        TotalFeePayable = commissionAmount + vatAmount;
        RecognizedCommissionAmount = recognizedCommissionAmount;
        DeferredCommissionAmount = deferredCommissionAmount;
        IssueDate = issueDate;
        EffectiveDate = effectiveDate;
        ExpiryDate = expiryDate;
        ClaimPeriodDays = claimPeriodDays;
        ExpiryType = expiryType;
        Status = BankGuaranteeStatus.Draft;
        SanctionScreeningPassed = false;
        MakerUserId = makerUserId;
        CheckerUserId = null;
        MisSectorCode = misSectorCode;
        MisPurposeCode = misPurposeCode;
        UserDefinedFieldsJson = userDefinedFieldsJson;
    }

    /// <summary>
    /// Enterprise factory creating a Draft Bank Guarantee enforcing BRPD Circular 12 Module 5.4 invariants.
    /// </summary>
    public static BankGuarantee CreateDraft(
        Guid id,
        string bgNumber,
        GuaranteeType type,
        CifNumber applicantCif,
        string applicantName,
        GuaranteePartyDomicile applicantDomicile,
        string applicantCountry,
        string? counterGuaranteeReference,
        string? counterGuaranteeIssuingBankBic,
        DateOnly? counterGuaranteeExpiryDate,
        string beneficiaryName,
        string beneficiaryAddress,
        GuaranteePartyDomicile beneficiaryDomicile,
        string beneficiaryCountry,
        string? advisingBankBic,
        string issuingBranchCode,
        Money guaranteeAmount,
        decimal exchangeRate,
        decimal marginPercentage,
        string? operativeAccountNumber,
        string? collateralDepositAccountNumber,
        string? collateralDepositType,
        CommissionSettlementSource commissionSettlementSource,
        string? commissionNostroAccountCode,
        CommissionRealizationMode commissionRealizationMode,
        decimal commissionRatePerQuarter,
        DateOnly issueDate,
        DateOnly effectiveDate,
        DateOnly expiryDate,
        int claimPeriodDays,
        GuaranteeExpiryType expiryType,
        string makerUserId,
        string misSectorCode = "SEC-TRADE-BG",
        string misPurposeCode = "GENERAL-BG",
        Dictionary<string, string>? userDefinedFields = null)
    {
        if (string.IsNullOrWhiteSpace(bgNumber)) throw new ArgumentException("BG number is required.", nameof(bgNumber));
        if (string.IsNullOrWhiteSpace(applicantName)) throw new ArgumentException("Applicant name is required.", nameof(applicantName));
        if (string.IsNullOrWhiteSpace(applicantCountry)) throw new ArgumentException("Applicant country is required.", nameof(applicantCountry));
        if (string.IsNullOrWhiteSpace(beneficiaryName)) throw new ArgumentException("Beneficiary name is required.", nameof(beneficiaryName));
        if (string.IsNullOrWhiteSpace(beneficiaryAddress)) throw new ArgumentException("Beneficiary address is required.", nameof(beneficiaryAddress));
        if (string.IsNullOrWhiteSpace(beneficiaryCountry)) throw new ArgumentException("Beneficiary country is required.", nameof(beneficiaryCountry));
        if (string.IsNullOrWhiteSpace(issuingBranchCode)) throw new ArgumentException("Issuing branch code is required.", nameof(issuingBranchCode));
        if (string.IsNullOrWhiteSpace(makerUserId)) throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));
        ArgumentNullException.ThrowIfNull(applicantCif, nameof(applicantCif));
        ArgumentNullException.ThrowIfNull(guaranteeAmount, nameof(guaranteeAmount));

        if (guaranteeAmount.Amount <= 0m)
        {
            throw new InvariantViolationException(
                "InvalidGuaranteeAmountInvariant",
                "BRPD Circular 12/2024 (5.4.1)",
                $"Guarantee amount must be strictly positive (provided: {guaranteeAmount.Amount}).");
        }

        if (exchangeRate <= 0m)
        {
            throw new InvariantViolationException(
                "InvalidExchangeRateInvariant",
                "BRPD Circular 12/2024 (5.4.1)",
                $"Exchange rate must be strictly positive (provided: {exchangeRate}).");
        }

        if (effectiveDate < issueDate)
        {
            throw new InvariantViolationException(
                "InvalidEffectiveDateInvariant",
                "BRPD Circular 12/2024 (5.4.1-i)",
                $"Effective date ({effectiveDate}) cannot precede date of issuance ({issueDate}).");
        }

        if (expiryDate <= effectiveDate)
        {
            throw new InvariantViolationException(
                "InvalidGuaranteeExpiryDateInvariant",
                "BRPD Circular 12/2024 (5.4.1-i)",
                $"Guarantee expiry date ({expiryDate}) must be strictly after effective date ({effectiveDate}).");
        }

        if (claimPeriodDays < 0)
        {
            throw new InvariantViolationException(
                "InvalidClaimPeriodInvariant",
                "BRPD Circular 12/2024 (5.4.1-viii)",
                "Claim period days cannot be negative.");
        }

        if (marginPercentage < 0m || marginPercentage > 100m)
        {
            throw new InvariantViolationException(
                "InvalidMarginPercentageInvariant",
                "BRPD Circular 12/2024 (5.4.1-ix)",
                $"Margin percentage must be between 0% and 100% (provided: {marginPercentage}%).");
        }

        if (applicantDomicile == GuaranteePartyDomicile.Foreign &&
            (string.IsNullOrWhiteSpace(counterGuaranteeReference) || string.IsNullOrWhiteSpace(counterGuaranteeIssuingBankBic)))
        {
            throw new InvariantViolationException(
                "MissingCounterGuaranteeDetailsInvariant",
                "BRPD Circular 12/2024 (5.4.1-vi)",
                "Foreign applicant guarantees require Counter-Guarantee Reference and Counter-Guarantee Issuing Bank BIC.");
        }

        if (beneficiaryDomicile == GuaranteePartyDomicile.Foreign && string.IsNullOrWhiteSpace(advisingBankBic))
        {
            throw new InvariantViolationException(
                "MissingOverseasAdvisingBankInvariant",
                "BRPD Circular 12/2024 (5.4.1-vii)",
                "Overseas beneficiary guarantees require an Advising Bank BIC for SWIFT MT760 routing.");
        }

        if (expiryType == GuaranteeExpiryType.CounterGuaranteeExpiry || type == GuaranteeType.CounterGuaranteeBacked)
        {
            if (!counterGuaranteeExpiryDate.HasValue)
            {
                throw new InvariantViolationException(
                    "CounterGuaranteeExpiryCushionInvariant",
                    "BRPD Circular 12/2024 (5.4.1-viii)",
                    "Counter-guarantee backed BGs require a CounterGuaranteeExpiryDate.");
            }

            var minimumRequiredCounterExpiry = expiryDate.AddDays(claimPeriodDays + 15);
            if (counterGuaranteeExpiryDate.Value < minimumRequiredCounterExpiry)
            {
                throw new InvariantViolationException(
                    "CounterGuaranteeExpiryCushionInvariant",
                    "BRPD Circular 12/2024 (5.4.1-viii)",
                    $"Counter-guarantee expiry date ({counterGuaranteeExpiryDate.Value}) must be at least 15 days after local BG expiry + claim period ({minimumRequiredCounterExpiry}).");
            }
        }

        if (commissionSettlementSource == CommissionSettlementSource.NostroAccount && string.IsNullOrWhiteSpace(commissionNostroAccountCode))
        {
            throw new InvariantViolationException(
                "InvalidCommissionSettlementSourceInvariant",
                "BRPD Circular 12/2024 (5.4.1-x)",
                "Nostro commission settlement requires a valid Nostro Account Code.");
        }

        if (commissionSettlementSource == CommissionSettlementSource.OperativeAccount && string.IsNullOrWhiteSpace(operativeAccountNumber))
        {
            throw new InvariantViolationException(
                "InvalidCommissionSettlementSourceInvariant",
                "BRPD Circular 12/2024 (5.4.1-x)",
                "Operative Account commission settlement requires an Operative Account Number.");
        }

        decimal bdtAmt = Math.Round(guaranteeAmount.Amount * exchangeRate, 2, MidpointRounding.AwayFromZero);
        var equivalentBdt = Money.Bdt(bdtAmt);
        decimal cashMarginBdt = Math.Round(bdtAmt * (marginPercentage / 100m), 2, MidpointRounding.AwayFromZero);
        var cashMargin = Money.Bdt(cashMarginBdt);

        int totalDays = (expiryDate.DayNumber - effectiveDate.DayNumber) + claimPeriodDays;
        int quarters = Math.Max(1, (int)Math.Ceiling(totalDays / 90.0));
        decimal baseCommission = Math.Round(bdtAmt * (commissionRatePerQuarter / 100m) * quarters, 2, MidpointRounding.AwayFromZero);
        decimal commissionAmt = Math.Max(1000m, baseCommission);
        var commission = Money.Bdt(commissionAmt);
        var vat = Money.Bdt(Math.Round(commissionAmt * 0.15m, 2, MidpointRounding.AwayFromZero));

        Money recognizedComm;
        Money deferredComm;
        if (commissionRealizationMode == CommissionRealizationMode.OneTimeUpfront)
        {
            recognizedComm = commission;
            deferredComm = Money.Bdt(0m);
        }
        else
        {
            recognizedComm = Money.Bdt(0m);
            deferredComm = commission;
        }

        string? normalizedCollateralType = string.IsNullOrWhiteSpace(collateralDepositAccountNumber)
            ? null
            : string.IsNullOrWhiteSpace(collateralDepositType) ? "FDR" : collateralDepositType.Trim().ToUpperInvariant();

        if (normalizedCollateralType is not null && normalizedCollateralType != "FDR" && normalizedCollateralType != "DPS")
        {
            throw new InvariantViolationException(
                "InvalidCollateralDepositTypeInvariant",
                "BRPD Circular 12/2024 (5.4.1-ix, xiii)",
                $"Collateral deposit type must be 'FDR' or 'DPS' (provided: '{normalizedCollateralType}').");
        }

        string udfJson = userDefinedFields is { Count: > 0 }
            ? JsonSerializer.Serialize(userDefinedFields)
            : "{}";

        var bgId = id == Guid.Empty ? Guid.NewGuid() : id;
        var bg = new BankGuarantee(
            id: bgId,
            bgNumber: bgNumber.Trim().ToUpperInvariant(),
            type: type,
            applicantCif: applicantCif,
            applicantName: applicantName.Trim(),
            applicantDomicile: applicantDomicile,
            applicantCountry: applicantCountry.Trim().ToUpperInvariant(),
            counterGuaranteeReference: counterGuaranteeReference?.Trim().ToUpperInvariant(),
            counterGuaranteeIssuingBankBic: counterGuaranteeIssuingBankBic?.Trim().ToUpperInvariant(),
            counterGuaranteeExpiryDate: counterGuaranteeExpiryDate,
            beneficiaryName: beneficiaryName.Trim(),
            beneficiaryAddress: beneficiaryAddress.Trim(),
            beneficiaryDomicile: beneficiaryDomicile,
            beneficiaryCountry: beneficiaryCountry.Trim().ToUpperInvariant(),
            advisingBankBic: advisingBankBic?.Trim().ToUpperInvariant(),
            issuingBranchCode: issuingBranchCode.Trim(),
            guaranteeAmount: guaranteeAmount,
            exchangeRate: exchangeRate,
            equivalentBdtAmount: equivalentBdt,
            cashMarginAmount: cashMargin,
            marginPercentage: marginPercentage,
            operativeAccountNumber: operativeAccountNumber?.Trim(),
            collateralDepositAccountNumber: collateralDepositAccountNumber?.Trim(),
            collateralDepositType: normalizedCollateralType,
            commissionSettlementSource: commissionSettlementSource,
            commissionNostroAccountCode: commissionNostroAccountCode?.Trim().ToUpperInvariant(),
            commissionRealizationMode: commissionRealizationMode,
            commissionRatePerQuarter: commissionRatePerQuarter,
            commissionAmount: commission,
            vatAmount: vat,
            recognizedCommissionAmount: recognizedComm,
            deferredCommissionAmount: deferredComm,
            issueDate: issueDate,
            effectiveDate: effectiveDate,
            expiryDate: expiryDate,
            claimPeriodDays: claimPeriodDays,
            expiryType: expiryType,
            makerUserId: makerUserId.Trim(),
            misSectorCode: misSectorCode.Trim().ToUpperInvariant(),
            misPurposeCode: misPurposeCode.Trim().ToUpperInvariant(),
            userDefinedFieldsJson: udfJson);

        if (commissionRealizationMode != CommissionRealizationMode.OneTimeUpfront)
        {
            int stepMonths = commissionRealizationMode == CommissionRealizationMode.MonthlyAccrual ? 1 : 3;
            int totalMonths = Math.Max(1, (int)Math.Ceiling(totalDays / 30.0));
            int numPeriods = Math.Max(1, (int)Math.Ceiling(totalMonths / (double)stepMonths));
            decimal perPeriod = Math.Round(commissionAmt / numPeriods, 2, MidpointRounding.AwayFromZero);
            decimal allocated = 0m;

            for (int p = 1; p <= numPeriods; p++)
            {
                decimal amt = p == numPeriods
                    ? commissionAmt - allocated
                    : perPeriod;
                allocated += amt;

                bg._commissionAccrualSchedule.Add(new BankGuaranteeCommissionAccrualItem(
                    id: Guid.NewGuid(),
                    bankGuaranteeId: bgId,
                    periodNumber: p,
                    accrualDueDate: effectiveDate.AddMonths((p - 1) * stepMonths),
                    accrualAmountBdt: amt));
            }
        }

        return bg;
    }

    /// <summary>
    /// Clears mandatory UNSCR & local Bangladesh Bank sanction screening (BRPD 5.0).
    /// </summary>
    public void PassSanctionScreening(string officerUserId, string? remarks = null)
    {
        if (string.IsNullOrWhiteSpace(officerUserId))
            throw new ArgumentException("Sanction officer user ID is required.", nameof(officerUserId));
        if (Status != BankGuaranteeStatus.Draft && Status != BankGuaranteeStatus.SanctionBlocked)
            throw new InvariantViolationException(
                "InvalidStatusForSanctionScreeningInvariant",
                "BRPD Circular 12/2024 (5.0)",
                $"Cannot perform sanction screening in status '{Status}'.");

        SanctionScreeningPassed = true;
        SanctionScreenedBy = officerUserId.Trim();
        SanctionScreenedAtUtc = DateTime.UtcNow;
        SanctionRemarks = string.IsNullOrWhiteSpace(remarks)
            ? "Cleared against UNSCR and Bangladesh Bank sanction lists."
            : remarks.Trim();
        Status = BankGuaranteeStatus.PendingApproval;
    }

    /// <summary>
    /// Flags a UNSCR / local sanction hit blocking BG issuance (BRPD 5.0).
    /// </summary>
    public void FlagSanctionHit(string officerUserId, string reason)
    {
        if (string.IsNullOrWhiteSpace(officerUserId))
            throw new ArgumentException("Sanction officer user ID is required.", nameof(officerUserId));
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Sanction hit reason is required.", nameof(reason));

        SanctionScreeningPassed = false;
        SanctionScreenedBy = officerUserId.Trim();
        SanctionScreenedAtUtc = DateTime.UtcNow;
        SanctionRemarks = $"BLOCKED [BRPD 5.0]: {reason.Trim()}";
        Status = BankGuaranteeStatus.SanctionBlocked;
    }

    /// <summary>
    /// Attaches an active FDR/DPS DepositLienFacility reference to this Bank Guarantee (BRPD 5.4.1-xiii).
    /// </summary>
    public void AttachDepositLien(string lienId, Money encumberedAmount)
    {
        if (string.IsNullOrWhiteSpace(lienId))
            throw new ArgumentException("Deposit lien ID is required.", nameof(lienId));
        ArgumentNullException.ThrowIfNull(encumberedAmount);

        ActiveDepositLienId = lienId.Trim();
        CollateralLienAmount = encumberedAmount;
    }

    /// <summary>
    /// Clears the active FDR/DPS lien marker once released upon BG cancellation/closure (BRPD 5.4.1-xiii).
    /// </summary>
    public void MarkDepositLienReleased()
    {
        ActiveDepositLienId = null;
        CollateralLienAmount = Money.Bdt(0m);
    }

    /// <summary>
    /// Dual-control Checker authorization issuing the Bank Guarantee, generating SWIFT MT760 if overseas,
    /// and logging initial cash margin hold (BRPD 5.0, 5.4.1-i, vii, xii).
    /// </summary>
    public void AuthorizeIssuance(string checkerUserId, string issuanceVoucherNumber)
    {
        if (string.IsNullOrWhiteSpace(checkerUserId))
            throw new ArgumentException("Checker User ID is required.", nameof(checkerUserId));
        if (string.IsNullOrWhiteSpace(issuanceVoucherNumber))
            throw new ArgumentException("Issuance voucher number is required.", nameof(issuanceVoucherNumber));

        if (!SanctionScreeningPassed)
        {
            throw new InvariantViolationException(
                "SanctionScreeningRequiredInvariant",
                "BRPD Circular 12/2024 (5.0)",
                $"UNSCR and local sanction screening must pass before authorizing Bank Guarantee '{BgNumber}'.");
        }

        if (Status != BankGuaranteeStatus.PendingApproval)
        {
            throw new InvariantViolationException(
                "InvalidStatusForAuthorizationInvariant",
                "BRPD Circular 12/2024 (5.4.1-i)",
                $"Bank Guarantee '{BgNumber}' must be in 'PendingApproval' status before authorization (current: '{Status}').");
        }

        if (MakerUserId.Equals(checkerUserId.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvariantViolationException(
                "MakerCheckerSeparationInvariant",
                "BRPD Circular 12/2024 (1.3.18, 10.3.5-x)",
                $"Maker '{MakerUserId}' cannot authorize their own Bank Guarantee issuance.");
        }

        CheckerUserId = checkerUserId.Trim();
        AuthorizedAtUtc = DateTime.UtcNow;
        IssuanceVoucherNumber = issuanceVoucherNumber.Trim().ToUpperInvariant();
        LastLifecycleVoucherNumber = IssuanceVoucherNumber;
        Status = BankGuaranteeStatus.Issued;

        if (BeneficiaryDomicile == GuaranteePartyDomicile.Foreign && !string.IsNullOrWhiteSpace(AdvisingBankBic))
        {
            SwiftMt760Text = BuildSwiftMt760Payload();
        }

        if (CashMarginAmount.Amount > 0m)
        {
            _marginLedgerEntries.Add(new BankGuaranteeMarginLedgerEntry(
                id: Guid.NewGuid(),
                bankGuaranteeId: Id,
                actionType: GuaranteeMarginActionType.InitialHold,
                amountDeltaBdt: CashMarginAmount.Amount,
                resultingMarginBalanceBdt: CashMarginAmount.Amount,
                voucherNumber: IssuanceVoucherNumber,
                officerUserId: CheckerUserId,
                remarks: $"Initial {MarginPercentage:F2}% Cash Margin held on issuance."));
        }
    }

    /// <summary>
    /// Enterprise amendment supporting value increase/decrease, expiry extension, and documentary mode validation (BRPD 5.4.1-ii).
    /// </summary>
    public (decimal AdditionalCommissionBdt, decimal AdditionalVatBdt) AmendEnterprise(
        GuaranteeDocumentMode mode,
        decimal amountDeltaBdt,
        DateOnly? newExpiryDate,
        string approvalReference,
        string? dischargeMemoRef,
        string makerUserId,
        string checkerUserId,
        string? voucherNumber)
    {
        if (string.IsNullOrWhiteSpace(approvalReference)) throw new ArgumentException("Approval reference is required.", nameof(approvalReference));
        if (string.IsNullOrWhiteSpace(makerUserId)) throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));
        if (string.IsNullOrWhiteSpace(checkerUserId)) throw new ArgumentException("Checker User ID is required.", nameof(checkerUserId));

        if (makerUserId.Trim().Equals(checkerUserId.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvariantViolationException(
                "MakerCheckerSeparationInvariant",
                "BRPD Circular 12/2024 (1.3.18)",
                $"Maker '{makerUserId}' cannot self-authorize amendment on Bank Guarantee '{BgNumber}'.");
        }

        if (Status != BankGuaranteeStatus.Issued && Status != BankGuaranteeStatus.Amended)
        {
            throw new InvariantViolationException(
                "InvalidBgStatusForAmendmentInvariant",
                "BRPD Circular 12/2024 (5.4.1-ii)",
                $"Cannot amend Bank Guarantee '{BgNumber}' in status '{Status}'.");
        }

        if (amountDeltaBdt < 0m)
        {
            if (mode == GuaranteeDocumentMode.WithoutOriginalReturn)
            {
                throw new InvariantViolationException(
                    "InvalidAmendmentDocumentModeInvariant",
                    "BRPD Circular 12/2024 (5.4.1-ii)",
                    $"Value reduction amendment on '{BgNumber}' cannot use 'WithoutOriginalReturn'; requires 'WithOriginalReturn' or beneficiary discharge 'ByMemo'.");
            }

            if (mode == GuaranteeDocumentMode.ByMemo && string.IsNullOrWhiteSpace(dischargeMemoRef))
            {
                throw new InvariantViolationException(
                    "MissingDischargeMemoInvariant",
                    "BRPD Circular 12/2024 (5.4.1-ii)",
                    "Value reduction 'ByMemo' requires a verified beneficiary discharge memo reference.");
            }
        }

        decimal previousAmountBdt = EquivalentBdtAmount.Amount;
        DateOnly previousExpiry = ExpiryDate;

        decimal resultingBdt = previousAmountBdt + amountDeltaBdt;
        if (resultingBdt <= 0m || resultingBdt < EncashedAmount.Amount)
        {
            throw new InvariantViolationException(
                "InvalidAmendmentAmountInvariant",
                "BRPD Circular 12/2024 (5.4.1-ii)",
                $"Amended guarantee value ({resultingBdt}) must remain positive and >= encashed amount ({EncashedAmount.Amount}).");
        }

        DateOnly resultingExpiry = newExpiryDate ?? ExpiryDate;
        if (newExpiryDate.HasValue && newExpiryDate.Value < ExpiryDate)
        {
            throw new InvariantViolationException(
                "InvalidExtendedExpiryDateInvariant",
                "BRPD Circular 12/2024 (5.4.1-ii)",
                $"New expiry date ({newExpiryDate.Value}) cannot precede current expiry date ({ExpiryDate}).");
        }

        if (ExpiryType == GuaranteeExpiryType.CounterGuaranteeExpiry &&
            CounterGuaranteeExpiryDate.HasValue &&
            CounterGuaranteeExpiryDate.Value < resultingExpiry.AddDays(ClaimPeriodDays + 15))
        {
            throw new InvariantViolationException(
                "CounterGuaranteeExpiryCushionInvariant",
                "BRPD Circular 12/2024 (5.4.1-viii)",
                $"Counter-guarantee expiry ({CounterGuaranteeExpiryDate.Value}) cannot support extended BG expiry ({resultingExpiry}) with 15-day cushion.");
        }

        decimal addCommBdt = 0m;
        if (amountDeltaBdt > 0m)
        {
            int remainingDays = Math.Max(1, (resultingExpiry.DayNumber - EffectiveDate.DayNumber) + ClaimPeriodDays);
            int quarters = Math.Max(1, (int)Math.Ceiling(remainingDays / 90.0));
            addCommBdt += Math.Round(amountDeltaBdt * (CommissionRatePerQuarter / 100m) * quarters, 2, MidpointRounding.AwayFromZero);
        }

        if (resultingExpiry > previousExpiry)
        {
            int extendedDays = resultingExpiry.DayNumber - previousExpiry.DayNumber;
            int extraQuarters = Math.Max(1, (int)Math.Ceiling(extendedDays / 90.0));
            addCommBdt += Math.Round(previousAmountBdt * (CommissionRatePerQuarter / 100m) * extraQuarters, 2, MidpointRounding.AwayFromZero);
        }

        decimal addVatBdt = Math.Round(addCommBdt * 0.15m, 2, MidpointRounding.AwayFromZero);

        EquivalentBdtAmount = Money.Bdt(resultingBdt);
        OutstandingGuaranteeAmount = Money.Bdt(resultingBdt - EncashedAmount.Amount);
        if (CurrencyCode == "BDT")
        {
            GuaranteeAmount = EquivalentBdtAmount;
        }
        ExpiryDate = resultingExpiry;

        if (addCommBdt > 0m)
        {
            CommissionAmount += Money.Bdt(addCommBdt);
            VatAmount += Money.Bdt(addVatBdt);
            TotalFeePayable = CommissionAmount + VatAmount;

            if (CommissionRealizationMode == CommissionRealizationMode.OneTimeUpfront)
            {
                RecognizedCommissionAmount += Money.Bdt(addCommBdt);
            }
            else
            {
                DeferredCommissionAmount += Money.Bdt(addCommBdt);
                int nextPeriod = _commissionAccrualSchedule.Count + 1;
                _commissionAccrualSchedule.Add(new BankGuaranteeCommissionAccrualItem(
                    id: Guid.NewGuid(),
                    bankGuaranteeId: Id,
                    periodNumber: nextPeriod,
                    accrualDueDate: resultingExpiry > previousExpiry ? previousExpiry : DateOnly.FromDateTime(DateTime.UtcNow),
                    accrualAmountBdt: addCommBdt));
            }
        }

        LastAmendmentMode = mode;
        AmendmentReference = approvalReference.Trim();
        if (!string.IsNullOrWhiteSpace(voucherNumber))
        {
            LastLifecycleVoucherNumber = voucherNumber.Trim().ToUpperInvariant();
        }
        Status = BankGuaranteeStatus.Amended;

        _amendments.Add(new BankGuaranteeAmendmentRecord(
            id: Guid.NewGuid(),
            bankGuaranteeId: Id,
            amendmentSequence: _amendments.Count + 1,
            documentMode: mode,
            previousAmountBdt: previousAmountBdt,
            newAmountBdt: resultingBdt,
            previousExpiryDate: previousExpiry,
            newExpiryDate: resultingExpiry,
            additionalCommissionBdt: addCommBdt,
            additionalVatBdt: addVatBdt,
            approvalReference: approvalReference.Trim(),
            dischargeMemoReference: dischargeMemoRef?.Trim(),
            makerUserId: makerUserId.Trim(),
            checkerUserId: checkerUserId.Trim(),
            voucherNumber: voucherNumber?.Trim().ToUpperInvariant()));

        return (addCommBdt, addVatBdt);
    }

    /// <summary>
    /// Increases or decreases held Cash Margin dynamically with audit trail (BRPD 5.4.1-xii).
    /// </summary>
    public void AdjustCashMargin(
        GuaranteeMarginActionType actionType,
        decimal adjustmentAmountBdt,
        string officerUserId,
        string remarks,
        string voucherNumber)
    {
        if (actionType != GuaranteeMarginActionType.Increase && actionType != GuaranteeMarginActionType.Decrease)
            throw new InvariantViolationException(
                "InvalidMarginActionTypeInvariant",
                "BRPD Circular 12/2024 (5.4.1-xii)",
                $"Manual margin adjustment only supports Increase or Decrease (provided: '{actionType}').");

        if (Status != BankGuaranteeStatus.Issued && Status != BankGuaranteeStatus.Amended)
            throw new InvariantViolationException(
                "InvalidStatusForMarginAdjustmentInvariant",
                "BRPD Circular 12/2024 (5.4.1-xii)",
                $"Cannot adjust Cash Margin on Bank Guarantee '{BgNumber}' in status '{Status}'.");

        if (adjustmentAmountBdt <= 0m)
            throw new ArgumentOutOfRangeException(nameof(adjustmentAmountBdt), "Adjustment amount must be strictly positive.");
        if (string.IsNullOrWhiteSpace(officerUserId))
            throw new ArgumentException("Officer User ID is required.", nameof(officerUserId));
        if (string.IsNullOrWhiteSpace(voucherNumber))
            throw new ArgumentException("Voucher number is required.", nameof(voucherNumber));

        decimal currentMargin = CashMarginAmount.Amount;
        decimal updatedMargin = actionType == GuaranteeMarginActionType.Increase
            ? currentMargin + adjustmentAmountBdt
            : currentMargin - adjustmentAmountBdt;

        if (updatedMargin < 0m)
        {
            throw new InvariantViolationException(
                "NegativeCashMarginInvariant",
                "BRPD Circular 12/2024 (5.4.1-xii)",
                $"Cannot decrease Cash Margin by {adjustmentAmountBdt} when held margin is only {currentMargin}.");
        }

        if (updatedMargin > OutstandingGuaranteeAmount.Amount)
        {
            throw new InvariantViolationException(
                "ExcessCashMarginInvariant",
                "BRPD Circular 12/2024 (5.4.1-xii)",
                $"Cash Margin ({updatedMargin}) cannot exceed outstanding guarantee liability ({OutstandingGuaranteeAmount.Amount}).");
        }

        CashMarginAmount = Money.Bdt(updatedMargin);
        MarginPercentage = OutstandingGuaranteeAmount.Amount > 0m
            ? Math.Round((updatedMargin / OutstandingGuaranteeAmount.Amount) * 100m, 2, MidpointRounding.AwayFromZero)
            : 0m;
        LastLifecycleVoucherNumber = voucherNumber.Trim().ToUpperInvariant();

        _marginLedgerEntries.Add(new BankGuaranteeMarginLedgerEntry(
            id: Guid.NewGuid(),
            bankGuaranteeId: Id,
            actionType: actionType,
            amountDeltaBdt: actionType == GuaranteeMarginActionType.Increase ? adjustmentAmountBdt : -adjustmentAmountBdt,
            resultingMarginBalanceBdt: updatedMargin,
            voucherNumber: LastLifecycleVoucherNumber,
            officerUserId: officerUserId.Trim(),
            remarks: string.IsNullOrWhiteSpace(remarks) ? $"Cash Margin {actionType}" : remarks.Trim()));
    }

    /// <summary>
    /// Passes next due Monthly/Quarterly deferred commission accrual entry into income (BRPD 5.4.1-xi).
    /// </summary>
    public decimal RealizeNextCommissionAccrual(DateOnly asOfDate, string officerUserId, string voucherNumber)
    {
        if (CommissionRealizationMode == CommissionRealizationMode.OneTimeUpfront)
        {
            throw new InvariantViolationException(
                "NotAccrualBasedCommissionInvariant",
                "BRPD Circular 12/2024 (5.4.1-xi)",
                $"Bank Guarantee '{BgNumber}' uses OneTimeUpfront commission realization and has no deferred accrual schedule.");
        }

        if (Status == BankGuaranteeStatus.CancelledReleased || Status == BankGuaranteeStatus.LiquidatedClaimPaid || Status == BankGuaranteeStatus.Expired)
        {
            throw new InvariantViolationException(
                "InvalidStatusForCommissionAccrualInvariant",
                "BRPD Circular 12/2024 (5.4.1-xi)",
                $"Cannot pass commission accrual for Bank Guarantee '{BgNumber}' in status '{Status}'.");
        }

        var nextDue = _commissionAccrualSchedule
            .Where(i => !i.IsRealized && i.AccrualDueDate <= asOfDate)
            .OrderBy(i => i.PeriodNumber)
            .FirstOrDefault();

        if (nextDue is null)
        {
            throw new InvariantViolationException(
                "NoCommissionAccrualDueInvariant",
                "BRPD Circular 12/2024 (5.4.1-xi)",
                $"No pending commission accrual items are due on or before '{asOfDate:yyyy-MM-dd}' for Bank Guarantee '{BgNumber}'.");
        }

        nextDue.MarkRealized(officerUserId, voucherNumber);
        RecognizedCommissionAmount += Money.Bdt(nextDue.AccrualAmountBdt);
        decimal newDeferred = Math.Max(0m, DeferredCommissionAmount.Amount - nextDue.AccrualAmountBdt);
        DeferredCommissionAmount = Money.Bdt(newDeferred);
        LastLifecycleVoucherNumber = voucherNumber.Trim().ToUpperInvariant();

        return nextDue.AccrualAmountBdt;
    }

    /// <summary>
    /// Executes Claim Encashment Waterfall: appropriates Cash Margin first and converts uncovered shortfall into Operative debit or Forced Loan (BRPD 5.4.1-iv).
    /// </summary>
    public (decimal MarginAppropriatedBdt, decimal ShortfallBdt) EncashClaim(
        decimal claimAmountBdt,
        bool convertShortfallToForcedLoan,
        string? forcedLoanReference,
        string supervisorUserId,
        string voucherNumber)
    {
        if (string.IsNullOrWhiteSpace(supervisorUserId)) throw new ArgumentException("Supervisor User ID is required.", nameof(supervisorUserId));
        if (string.IsNullOrWhiteSpace(voucherNumber)) throw new ArgumentException("Voucher number is required.", nameof(voucherNumber));

        if (Status != BankGuaranteeStatus.ClaimInvoked && Status != BankGuaranteeStatus.PartiallyEncashed)
        {
            throw new InvariantViolationException(
                "InvalidBgStatusForLiquidationInvariant",
                "BRPD Circular 12/2024 (5.4.1-iv)",
                $"Cannot encash claim on Bank Guarantee '{BgNumber}' with status '{Status}'. Claim must be invoked first.");
        }

        if (claimAmountBdt <= 0m || claimAmountBdt > OutstandingGuaranteeAmount.Amount)
        {
            throw new InvariantViolationException(
                "InvalidClaimEncashmentAmountInvariant",
                "BRPD Circular 12/2024 (5.4.1-iv)",
                $"Claim encashment amount ({claimAmountBdt}) must be > 0 and <= outstanding guarantee liability ({OutstandingGuaranteeAmount.Amount}).");
        }

        decimal marginAppropriated = Math.Min(CashMarginAmount.Amount, claimAmountBdt);
        decimal shortfall = claimAmountBdt - marginAppropriated;

        if (marginAppropriated > 0m)
        {
            decimal remainingMargin = CashMarginAmount.Amount - marginAppropriated;
            CashMarginAmount = Money.Bdt(remainingMargin);
            _marginLedgerEntries.Add(new BankGuaranteeMarginLedgerEntry(
                id: Guid.NewGuid(),
                bankGuaranteeId: Id,
                actionType: GuaranteeMarginActionType.AppropriatedOnClaim,
                amountDeltaBdt: -marginAppropriated,
                resultingMarginBalanceBdt: remainingMargin,
                voucherNumber: voucherNumber.Trim().ToUpperInvariant(),
                officerUserId: supervisorUserId.Trim(),
                remarks: $"Cash Margin appropriated toward claim settlement Ref {ClaimLetterReference ?? BgNumber}."));
        }

        if (shortfall > 0m && convertShortfallToForcedLoan)
        {
            if (string.IsNullOrWhiteSpace(forcedLoanReference))
                throw new ArgumentException("Forced loan reference is required when converting shortfall to Forced Loan.", nameof(forcedLoanReference));
            ForcedLoanReference = forcedLoanReference.Trim().ToUpperInvariant();
        }

        EncashedAmount += Money.Bdt(claimAmountBdt);
        decimal remainingOutstanding = Math.Max(0m, OutstandingGuaranteeAmount.Amount - claimAmountBdt);
        OutstandingGuaranteeAmount = Money.Bdt(remainingOutstanding);
        LastLifecycleVoucherNumber = voucherNumber.Trim().ToUpperInvariant();

        Status = remainingOutstanding == 0m
            ? BankGuaranteeStatus.LiquidatedClaimPaid
            : BankGuaranteeStatus.PartiallyEncashed;

        return (marginAppropriated, shortfall);
    }

    /// <summary>
    /// Enterprise cancellation enforcing documentary mode rules before claim expiry, refunding Cash Margin and extinguishing Contra GL (BRPD 5.4.1-iii, xii, xiii).
    /// </summary>
    public (decimal RemainingLiabilityReversedBdt, decimal RemainingCashMarginRefundedBdt) CancelEnterprise(
        GuaranteeDocumentMode mode,
        string releaseReference,
        DateOnly cancelDate,
        string supervisorUserId,
        string? voucherNumber)
    {
        if (string.IsNullOrWhiteSpace(releaseReference)) throw new ArgumentException("Release reference is required.", nameof(releaseReference));
        if (string.IsNullOrWhiteSpace(supervisorUserId)) throw new ArgumentException("Supervisor User ID is required.", nameof(supervisorUserId));

        if (Status != BankGuaranteeStatus.Issued && Status != BankGuaranteeStatus.Amended && Status != BankGuaranteeStatus.PartiallyEncashed)
        {
            throw new InvariantViolationException(
                "InvalidBgStatusForCancellationInvariant",
                "BRPD Circular 12/2024 (5.4.1-iii)",
                $"Cannot cancel Bank Guarantee '{BgNumber}' in status '{Status}'.");
        }

        var maxClaimBoundary = ExpiryDate.AddDays(ClaimPeriodDays);
        if ((ExpiryType == GuaranteeExpiryType.OpenEndedWithClaimPeriod || cancelDate <= maxClaimBoundary) &&
            mode == GuaranteeDocumentMode.WithoutOriginalReturn)
        {
            throw new InvariantViolationException(
                "PrematureCancellationWithoutOriginalInvariant",
                "BRPD Circular 12/2024 (5.4.1-iii)",
                $"Premature or open-ended BG cancellation on or before claim expiry ({maxClaimBoundary}) cannot use 'WithoutOriginalReturn'; requires 'WithOriginalReturn' or beneficiary discharge 'ByMemo'.");
        }

        decimal remainingLiability = OutstandingGuaranteeAmount.Amount;
        decimal remainingMargin = CashMarginAmount.Amount;

        if (remainingMargin > 0m)
        {
            CashMarginAmount = Money.Bdt(0m);
            _marginLedgerEntries.Add(new BankGuaranteeMarginLedgerEntry(
                id: Guid.NewGuid(),
                bankGuaranteeId: Id,
                actionType: GuaranteeMarginActionType.ReleasedOnClosure,
                amountDeltaBdt: -remainingMargin,
                resultingMarginBalanceBdt: 0m,
                voucherNumber: voucherNumber?.Trim().ToUpperInvariant(),
                officerUserId: supervisorUserId.Trim(),
                remarks: $"Cash Margin refunded on BG closure ({mode})."));
        }

        OutstandingGuaranteeAmount = Money.Bdt(0m);
        CancellationMode = mode;
        OriginalReturned = mode == GuaranteeDocumentMode.WithOriginalReturn;
        ReleaseLetterReference = releaseReference.Trim();
        CancelledDate = cancelDate;
        if (!string.IsNullOrWhiteSpace(voucherNumber))
        {
            LastLifecycleVoucherNumber = voucherNumber.Trim().ToUpperInvariant();
        }
        Status = BankGuaranteeStatus.CancelledReleased;

        return (remainingLiability, remainingMargin);
    }

    /// <summary>
    /// Attaches the posted FinancialVoucher number after domain transition and GL posting succeed atomically.
    /// </summary>
    public void AttachLifecycleVoucher(string voucherNumber, bool isIssuance = false, int? realizedPeriodNumber = null)
    {
        if (string.IsNullOrWhiteSpace(voucherNumber))
            throw new ArgumentException("Voucher number is required.", nameof(voucherNumber));

        string normalized = voucherNumber.Trim().ToUpperInvariant();
        if (isIssuance)
        {
            IssuanceVoucherNumber = normalized;
        }
        LastLifecycleVoucherNumber = normalized;

        if (realizedPeriodNumber.HasValue)
        {
            var accrual = _commissionAccrualSchedule.FirstOrDefault(a => a.PeriodNumber == realizedPeriodNumber.Value);
            accrual?.SetVoucherNumber(normalized);
        }

        if (_amendments.Count > 0 && string.IsNullOrWhiteSpace(_amendments[^1].VoucherNumber))
        {
            _amendments[^1].SetVoucherNumber(normalized);
        }

        if (_marginLedgerEntries.Count > 0 &&
            (string.IsNullOrWhiteSpace(_marginLedgerEntries[^1].VoucherNumber) || _marginLedgerEntries[^1].VoucherNumber == "PENDING"))
        {
            _marginLedgerEntries[^1].SetVoucherNumber(normalized);
        }
    }

    public Dictionary<string, string> GetUserDefinedFields()
    {
        if (string.IsNullOrWhiteSpace(UserDefinedFieldsJson))
            return [];

        return JsonSerializer.Deserialize<Dictionary<string, string>>(UserDefinedFieldsJson) ?? [];
    }

    /// <summary>
    /// Legacy amendment method preserved for backward compatibility (BRPD 5.4.1-ii).
    /// </summary>
    public void AmendGuarantee(
        Money? additionalAmount,
        DateOnly? extendedExpiryDate,
        string approvalReference,
        string checkerUserId)
    {
        if (string.IsNullOrWhiteSpace(approvalReference)) throw new ArgumentException("Approval reference is required.", nameof(approvalReference));
        if (string.IsNullOrWhiteSpace(checkerUserId)) throw new ArgumentException("Checker User ID is required.", nameof(checkerUserId));

        if (Status != BankGuaranteeStatus.Issued && Status != BankGuaranteeStatus.Amended)
        {
            throw new InvariantViolationException(
                "InvalidBgStatusForAmendmentInvariant",
                "BRPD Circular 12/2024 (5.4.1-ii)",
                $"Cannot amend Bank Guarantee '{BgNumber}' with status '{Status}'.");
        }

        if (additionalAmount != null && additionalAmount.Amount > 0)
        {
            GuaranteeAmount += additionalAmount;
            EquivalentBdtAmount += additionalAmount;
            OutstandingGuaranteeAmount += additionalAmount;
            decimal additionalMargin = Math.Round(additionalAmount.Amount * (MarginPercentage / 100m), 2, MidpointRounding.AwayFromZero);
            CashMarginAmount += Money.Bdt(additionalMargin);

            int remainingDays = (ExpiryDate.DayNumber - IssueDate.DayNumber) + ClaimPeriodDays;
            int quarters = Math.Max(1, (int)Math.Ceiling(remainingDays / 90.0));
            decimal addCommission = Math.Round(additionalAmount.Amount * (CommissionRatePerQuarter / 100m) * quarters, 2, MidpointRounding.AwayFromZero);
            var addComm = Money.Bdt(addCommission);
            decimal addVat = Math.Round(addCommission * 0.15m, 2, MidpointRounding.AwayFromZero);
            CommissionAmount += addComm;
            VatAmount += Money.Bdt(addVat);
            TotalFeePayable = CommissionAmount + VatAmount;
            RecognizedCommissionAmount += addComm;
        }

        if (extendedExpiryDate != null)
        {
            if (extendedExpiryDate.Value <= ExpiryDate)
            {
                throw new InvariantViolationException(
                    "InvalidExtendedExpiryDateInvariant",
                    "BRPD Circular 12/2024 (5.4.1-ii)",
                    $"Extended expiry date ({extendedExpiryDate.Value}) must be after current expiry date ({ExpiryDate}).");
            }

            int extendedDays = extendedExpiryDate.Value.DayNumber - ExpiryDate.DayNumber;
            int extraQuarters = Math.Max(1, (int)Math.Ceiling(extendedDays / 90.0));
            decimal extraCommission = Math.Round(GuaranteeAmount.Amount * (CommissionRatePerQuarter / 100m) * extraQuarters, 2, MidpointRounding.AwayFromZero);
            var extraComm = Money.Bdt(extraCommission);
            decimal extraVat = Math.Round(extraCommission * 0.15m, 2, MidpointRounding.AwayFromZero);

            CommissionAmount += extraComm;
            VatAmount += Money.Bdt(extraVat);
            TotalFeePayable = CommissionAmount + VatAmount;
            RecognizedCommissionAmount += extraComm;

            ExpiryDate = extendedExpiryDate.Value;
        }

        Status = BankGuaranteeStatus.Amended;
        AmendmentReference = approvalReference.Trim();
    }

    /// <summary>
    /// Beneficiary invokes claim against the Bank Guarantee (BRPD 5.4.1-iv).
    /// </summary>
    public void InvokeClaim(string claimLetterReference, DateOnly claimDate, string supervisorUserId)
    {
        if (string.IsNullOrWhiteSpace(claimLetterReference)) throw new ArgumentException("Claim letter reference is required.", nameof(claimLetterReference));
        if (string.IsNullOrWhiteSpace(supervisorUserId)) throw new ArgumentException("Supervisor User ID is required.", nameof(supervisorUserId));

        if (Status != BankGuaranteeStatus.Issued && Status != BankGuaranteeStatus.Amended && Status != BankGuaranteeStatus.PartiallyEncashed)
        {
            throw new InvariantViolationException(
                "InvalidBgStatusForClaimInvariant",
                "BRPD Circular 12/2024 (5.4.1-iv)",
                $"Cannot invoke claim on Bank Guarantee '{BgNumber}' with status '{Status}'.");
        }

        var maxClaimDate = ExpiryDate.AddDays(ClaimPeriodDays);
        if (claimDate > maxClaimDate)
        {
            throw new InvariantViolationException(
                "GuaranteeClaimPeriodExpiredInvariant",
                "BRPD Circular 12/2024 (5.4.1-iv)",
                $"Claim date ({claimDate}) exceeds maximum claim period boundary ({maxClaimDate}). Guarantee has lapsed.");
        }

        Status = BankGuaranteeStatus.ClaimInvoked;
        ClaimLetterReference = claimLetterReference.Trim();
        ClaimDate = claimDate;
    }

    /// <summary>
    /// Legacy guarantee liquidation method preserved for backward compatibility (BRPD 5.4.1-iv).
    /// </summary>
    public Money LiquidateClaim(string supervisorUserId)
    {
        if (string.IsNullOrWhiteSpace(supervisorUserId)) throw new ArgumentException("Supervisor User ID is required.", nameof(supervisorUserId));

        if (Status != BankGuaranteeStatus.ClaimInvoked)
        {
            throw new InvariantViolationException(
                "InvalidBgStatusForLiquidationInvariant",
                "BRPD Circular 12/2024 (5.4.1-iv)",
                $"Cannot liquidate claim on Bank Guarantee '{BgNumber}' with status '{Status}'. Claim must be invoked first.");
        }

        EncashedAmount = GuaranteeAmount;
        OutstandingGuaranteeAmount = Money.Bdt(0m);
        Status = BankGuaranteeStatus.LiquidatedClaimPaid;
        return GuaranteeAmount;
    }

    /// <summary>
    /// Legacy cancellation method preserved for backward compatibility (BRPD 5.4.1-iii, xii, xiii).
    /// </summary>
    public void CancelAndRelease(string releaseLetterRef, bool originalReturned, DateOnly cancelDate, string supervisorUserId)
    {
        if (string.IsNullOrWhiteSpace(releaseLetterRef)) throw new ArgumentException("Release letter reference is required.", nameof(releaseLetterRef));
        if (string.IsNullOrWhiteSpace(supervisorUserId)) throw new ArgumentException("Supervisor User ID is required.", nameof(supervisorUserId));

        if (Status != BankGuaranteeStatus.Issued && Status != BankGuaranteeStatus.Amended && Status != BankGuaranteeStatus.ClaimInvoked)
        {
            throw new InvariantViolationException(
                "InvalidBgStatusForCancellationInvariant",
                "BRPD Circular 12/2024 (5.4.1-iii)",
                $"Cannot cancel Bank Guarantee '{BgNumber}' with status '{Status}'.");
        }

        Status = BankGuaranteeStatus.CancelledReleased;
        OutstandingGuaranteeAmount = Money.Bdt(0m);
        ReleaseLetterReference = releaseLetterRef.Trim();
        OriginalReturned = originalReturned;
        CancelledDate = cancelDate;
    }

    private string BuildSwiftMt760Payload()
    {
        return
$@"{{1:F01S7BDBD2XAXXX0000000000}}{{2:I760{AdvisingBankBic}XXXXN}}{{4:
:20:{BgNumber}
:23:ISSU
:30:{IssueDate:yyMMdd}
:31E:{ExpiryDate:yyMMdd}
:32B:{CurrencyCode}{GuaranteeAmount.Amount:F2}
:50:{ApplicantName} ({ApplicantCountry})
:59:{BeneficiaryName} ({BeneficiaryCountry})
:77C:UNCONDITIONAL {Type} VALID FROM {EffectiveDate:yyyy-MM-dd} UNTIL {ExpiryDate:yyyy-MM-dd} CLAIM PERIOD {ClaimPeriodDays} DAYS
-}}";
    }
}
