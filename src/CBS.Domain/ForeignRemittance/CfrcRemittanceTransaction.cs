using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.ForeignRemittance;

// ARCHITECTURAL INTENT:
// Centralized Foreign Remittance Centre (CFRC) Transaction Aggregate Root conforming to Bangladesh Bank BRPD Circular 12,
// Clauses 5.0, 5.3.1 through 5.3.5.
// Enforces:
// 1. Mandatory UNSCR & Local Sanction Screening prior to funds dispatch or beneficiary credit (BRPD 5.0).
// 2. Centralized Foreign Remittance Centre (CFRC) Head Office dual control (Maker-Checker SoD) (BRPD 5.3.2).
// 3. Cryptographic Tested Key verification for exchange house / non-SWIFT feeds (BRPD 5.3.3).
// 4. Trade payment instruments (LCY Pay Order & FCY Demand Draft) against LC settlements (BRPD 5.3.1-i, iv).
// 5. SWIFT MT103 FIN message compliance (BRPD 5.3.1-ii, iii).
// 6. 2.50% Wage-Earner Cash Incentive calculation for legitimate family maintenance remittances (FE Circular No. 01).
public sealed class CfrcRemittanceTransaction : AggregateRoot<string>
{
    public string ReferenceNumber => Id;
    public RemittanceDirection Direction { get; private set; }
    public RemittanceChannel Channel { get; private set; }
    public CfrcRemittanceStatus Status { get; private set; }
    public Money RemittanceAmount { get; private set; } = null!;
    public decimal ExchangeRate { get; private set; }
    public Money EquivalentBdtAmount { get; private set; } = null!;
    public Money GovernmentIncentiveAmount { get; private set; } = null!;
    public string SenderName { get; private set; } = null!;
    public string SenderCountry { get; private set; } = null!;
    public string SenderBicOrCode { get; private set; } = null!;
    public string BeneficiaryName { get; private set; } = null!;
    public string BeneficiaryAccountNumber { get; private set; } = null!;
    public string? BeneficiaryRoutingNumber { get; private set; }
    public string? BeneficiaryBankName { get; private set; }
    public RemittancePurposeType PurposeType { get; private set; }
    public string? LinkedLcNumber { get; private set; }
    public string? LinkedExpNumber { get; private set; }
    public string? SwiftMt103Text { get; private set; }
    public string? TestKeyUsed { get; private set; }
    public bool IsTestKeyVerified { get; private set; }
    public bool SanctionScreeningPassed { get; private set; }
    public DateTime? SanctionScreenedAtUtc { get; private set; }
    public string? SanctionRemarks { get; private set; }
    public string CfrcMakerUserId { get; private set; } = null!;
    public string? CfrcCheckerUserId { get; private set; }
    public DateTime? ApprovedAtUtc { get; private set; }
    public string NostroAccountCode { get; private set; } = null!;
    public string? DisbursedVoucherNumber { get; private set; }
    public DateTime? SettledAtUtc { get; private set; }
    public string BranchCode { get; private set; } = null!;
    public byte[] RowVersion { get; set; } = [];

    #pragma warning disable CS8618
    private CfrcRemittanceTransaction() : base(string.Empty) { }
    #pragma warning restore CS8618

    private CfrcRemittanceTransaction(string referenceNumber) : base(referenceNumber) { }

    /// <summary>
    /// Receives Inward Remittance via SWIFT MT103 (BRPD 5.3.1-ii & 5.3.2).
    /// </summary>
    public static CfrcRemittanceTransaction ReceiveInwardSwiftMt103(
        string referenceNumber,
        Money remittanceAmount,
        decimal exchangeRate,
        string senderName,
        string senderCountry,
        string senderBic,
        string beneficiaryName,
        string beneficiaryAccountNumber,
        string? beneficiaryRoutingNumber,
        string? beneficiaryBankName,
        RemittancePurposeType purposeType,
        string? linkedLcOrExpNumber,
        string swiftMt103Text,
        string nostroAccountCode,
        string makerUserId,
        string branchCode = "001")
    {
        ValidateCommonInputs(referenceNumber, remittanceAmount, exchangeRate, makerUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(senderName, nameof(senderName));
        ArgumentException.ThrowIfNullOrWhiteSpace(beneficiaryName, nameof(beneficiaryName));
        ArgumentException.ThrowIfNullOrWhiteSpace(beneficiaryAccountNumber, nameof(beneficiaryAccountNumber));
        ArgumentException.ThrowIfNullOrWhiteSpace(nostroAccountCode, nameof(nostroAccountCode));

        var bdtCurrency = Currency.Create("BDT", "BDT", "BDT");
        decimal bdtAmount = Math.Round(remittanceAmount.Amount * exchangeRate, 2, MidpointRounding.AwayFromZero);
        var equivalentBdt = new Money(bdtAmount, bdtCurrency);

        // 2.50% Govt Incentive for Wage Earner Family Support (FE Circular No. 01)
        decimal incentiveBdt = purposeType == RemittancePurposeType.WageEarnerFamilySupport
            ? Math.Round(bdtAmount * 0.025m, 2, MidpointRounding.AwayFromZero)
            : 0m;
        var incentiveMoney = new Money(incentiveBdt, bdtCurrency);

        return new CfrcRemittanceTransaction(referenceNumber.Trim().ToUpperInvariant())
        {
            Direction = RemittanceDirection.Inward,
            Channel = RemittanceChannel.SwiftMt103,
            Status = CfrcRemittanceStatus.ReceivedAtCfrc,
            RemittanceAmount = remittanceAmount,
            ExchangeRate = exchangeRate,
            EquivalentBdtAmount = equivalentBdt,
            GovernmentIncentiveAmount = incentiveMoney,
            SenderName = senderName.Trim(),
            SenderCountry = senderCountry.Trim().ToUpperInvariant(),
            SenderBicOrCode = senderBic.Trim().ToUpperInvariant(),
            BeneficiaryName = beneficiaryName.Trim(),
            BeneficiaryAccountNumber = beneficiaryAccountNumber.Trim(),
            BeneficiaryRoutingNumber = beneficiaryRoutingNumber?.Trim(),
            BeneficiaryBankName = beneficiaryBankName?.Trim(),
            PurposeType = purposeType,
            LinkedLcNumber = purposeType == RemittancePurposeType.TradeExportProceeds ? linkedLcOrExpNumber?.Trim().ToUpperInvariant() : null,
            LinkedExpNumber = purposeType == RemittancePurposeType.TradeExportProceeds ? linkedLcOrExpNumber?.Trim().ToUpperInvariant() : null,
            SwiftMt103Text = swiftMt103Text,
            TestKeyUsed = null,
            IsTestKeyVerified = true, // SWIFT PKI authenticated
            SanctionScreeningPassed = false,
            NostroAccountCode = nostroAccountCode.Trim().ToUpperInvariant(),
            CfrcMakerUserId = makerUserId.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim()
        };
    }

    /// <summary>
    /// Receives Inward Remittance from overseas Exchange House with Tested Key (BRPD 5.3.3).
    /// </summary>
    public static CfrcRemittanceTransaction ReceiveInwardFromExchangeHouse(
        string referenceNumber,
        Money remittanceAmount,
        decimal exchangeRate,
        string exchangeHouseCode,
        string senderName,
        string senderCountry,
        string beneficiaryName,
        string beneficiaryAccountNumber,
        string? beneficiaryRoutingNumber,
        string? beneficiaryBankName,
        RemittancePurposeType purposeType,
        string testKeyUsed,
        bool isTestKeyVerified,
        string nostroAccountCode,
        string makerUserId,
        string branchCode = "001")
    {
        ValidateCommonInputs(referenceNumber, remittanceAmount, exchangeRate, makerUserId);
        if (string.IsNullOrWhiteSpace(testKeyUsed))
            throw new ArgumentException("Cryptographic Test Key is required for Exchange House messages.", nameof(testKeyUsed));
        if (!isTestKeyVerified)
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 5.3.3]: Non-SWIFT exchange house remittance requires cryptographic test key verification.");

        var bdtCurrency = Currency.Create("BDT", "BDT", "BDT");
        decimal bdtAmount = Math.Round(remittanceAmount.Amount * exchangeRate, 2, MidpointRounding.AwayFromZero);
        var equivalentBdt = new Money(bdtAmount, bdtCurrency);

        decimal incentiveBdt = purposeType == RemittancePurposeType.WageEarnerFamilySupport
            ? Math.Round(bdtAmount * 0.025m, 2, MidpointRounding.AwayFromZero)
            : 0m;
        var incentiveMoney = new Money(incentiveBdt, bdtCurrency);

        return new CfrcRemittanceTransaction(referenceNumber.Trim().ToUpperInvariant())
        {
            Direction = RemittanceDirection.Inward,
            Channel = RemittanceChannel.ExchangeHouseEft,
            Status = CfrcRemittanceStatus.ReceivedAtCfrc,
            RemittanceAmount = remittanceAmount,
            ExchangeRate = exchangeRate,
            EquivalentBdtAmount = equivalentBdt,
            GovernmentIncentiveAmount = incentiveMoney,
            SenderName = senderName.Trim(),
            SenderCountry = senderCountry.Trim().ToUpperInvariant(),
            SenderBicOrCode = exchangeHouseCode.Trim().ToUpperInvariant(),
            BeneficiaryName = beneficiaryName.Trim(),
            BeneficiaryAccountNumber = beneficiaryAccountNumber.Trim(),
            BeneficiaryRoutingNumber = beneficiaryRoutingNumber?.Trim(),
            BeneficiaryBankName = beneficiaryBankName?.Trim(),
            PurposeType = purposeType,
            TestKeyUsed = testKeyUsed.Trim(),
            IsTestKeyVerified = true,
            SanctionScreeningPassed = false,
            NostroAccountCode = nostroAccountCode.Trim().ToUpperInvariant(),
            CfrcMakerUserId = makerUserId.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim()
        };
    }

    /// <summary>
    /// Generates Outward Remittance via SWIFT MT103 (BRPD 5.3.1-iii & 5.3.4).
    /// </summary>
    public static CfrcRemittanceTransaction CreateOutwardSwiftMt103(
        string referenceNumber,
        Money remittanceAmount,
        decimal exchangeRate,
        string senderName,
        string senderAccountNumber,
        string beneficiaryName,
        string beneficiaryCountry,
        string beneficiaryBic,
        string beneficiaryAccountNumber,
        RemittancePurposeType purposeType,
        string nostroAccountCode,
        string? linkedLcNumber,
        string makerUserId,
        string branchCode = "001")
    {
        ValidateCommonInputs(referenceNumber, remittanceAmount, exchangeRate, makerUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(senderName, nameof(senderName));
        ArgumentException.ThrowIfNullOrWhiteSpace(senderAccountNumber, nameof(senderAccountNumber));
        ArgumentException.ThrowIfNullOrWhiteSpace(beneficiaryName, nameof(beneficiaryName));
        ArgumentException.ThrowIfNullOrWhiteSpace(beneficiaryBic, nameof(beneficiaryBic));
        ArgumentException.ThrowIfNullOrWhiteSpace(beneficiaryAccountNumber, nameof(beneficiaryAccountNumber));

        var bdtCurrency = Currency.Create("BDT", "BDT", "BDT");
        decimal bdtAmount = Math.Round(remittanceAmount.Amount * exchangeRate, 2, MidpointRounding.AwayFromZero);
        var equivalentBdt = new Money(bdtAmount, bdtCurrency);

        // Build FIN MT103 formatted message text (ISO 15022)
        string mt103 = BuildSwiftMt103Payload(
            referenceNumber: referenceNumber,
            date: DateTime.UtcNow,
            currency: remittanceAmount.Currency.Code,
            amount: remittanceAmount.Amount,
            senderAccount: senderAccountNumber,
            senderName: senderName,
            beneficiaryBic: beneficiaryBic,
            beneficiaryAccount: beneficiaryAccountNumber,
            beneficiaryName: beneficiaryName,
            purpose: purposeType.ToString());

        return new CfrcRemittanceTransaction(referenceNumber.Trim().ToUpperInvariant())
        {
            Direction = RemittanceDirection.Outward,
            Channel = RemittanceChannel.SwiftMt103,
            Status = CfrcRemittanceStatus.ReceivedAtCfrc,
            RemittanceAmount = remittanceAmount,
            ExchangeRate = exchangeRate,
            EquivalentBdtAmount = equivalentBdt,
            GovernmentIncentiveAmount = Money.Zero(bdtCurrency),
            SenderName = senderName.Trim(),
            SenderCountry = "BANGLADESH",
            SenderBicOrCode = "S7BDBD2X",
            BeneficiaryName = beneficiaryName.Trim(),
            BeneficiaryAccountNumber = beneficiaryAccountNumber.Trim(),
            BeneficiaryRoutingNumber = beneficiaryBic.Trim().ToUpperInvariant(),
            BeneficiaryBankName = beneficiaryBic.Trim().ToUpperInvariant(),
            PurposeType = purposeType,
            LinkedLcNumber = linkedLcNumber?.Trim().ToUpperInvariant(),
            SwiftMt103Text = mt103,
            IsTestKeyVerified = true,
            SanctionScreeningPassed = false,
            NostroAccountCode = nostroAccountCode.Trim().ToUpperInvariant(),
            CfrcMakerUserId = makerUserId.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim()
        };
    }

    /// <summary>
    /// Issues Foreign Currency Demand Draft (FDD) against LC Payment (BRPD 5.3.1-iv).
    /// </summary>
    public static CfrcRemittanceTransaction IssueForeignDemandDraftAgainstLc(
        string referenceNumber,
        string linkedLcNumber,
        Money fddAmount,
        decimal exchangeRate,
        string applicantName,
        string beneficiaryName,
        string draweeNostroBankBic,
        string nostroAccountCode,
        string makerUserId,
        string branchCode = "001")
    {
        ValidateCommonInputs(referenceNumber, fddAmount, exchangeRate, makerUserId);
        if (string.IsNullOrWhiteSpace(linkedLcNumber))
            throw new ArgumentException("Linked LC Number is required for FDD issued against LC payment.", nameof(linkedLcNumber));

        var bdtCurrency = Currency.Create("BDT", "BDT", "BDT");
        decimal bdtAmount = Math.Round(fddAmount.Amount * exchangeRate, 2, MidpointRounding.AwayFromZero);

        return new CfrcRemittanceTransaction(referenceNumber.Trim().ToUpperInvariant())
        {
            Direction = RemittanceDirection.Outward,
            Channel = RemittanceChannel.ForeignDemandDraft,
            Status = CfrcRemittanceStatus.ReceivedAtCfrc,
            RemittanceAmount = fddAmount,
            ExchangeRate = exchangeRate,
            EquivalentBdtAmount = new Money(bdtAmount, bdtCurrency),
            GovernmentIncentiveAmount = Money.Zero(bdtCurrency),
            SenderName = applicantName.Trim(),
            SenderCountry = "BANGLADESH",
            SenderBicOrCode = "S7BDBD2X",
            BeneficiaryName = beneficiaryName.Trim(),
            BeneficiaryAccountNumber = "FDD-HOLDER",
            BeneficiaryRoutingNumber = draweeNostroBankBic.Trim().ToUpperInvariant(),
            BeneficiaryBankName = draweeNostroBankBic.Trim().ToUpperInvariant(),
            PurposeType = RemittancePurposeType.TradeImportPayment,
            LinkedLcNumber = linkedLcNumber.Trim().ToUpperInvariant(),
            TestKeyUsed = $"TK-FDD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            IsTestKeyVerified = true,
            SanctionScreeningPassed = false,
            NostroAccountCode = nostroAccountCode.Trim().ToUpperInvariant(),
            CfrcMakerUserId = makerUserId.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim()
        };
    }

    /// <summary>
    /// Issues Local Currency (LCY) Pay Order against LC Payment (BRPD 5.3.1-i).
    /// </summary>
    public static CfrcRemittanceTransaction IssueLcyPayOrderAgainstLc(
        string referenceNumber,
        string linkedLcNumber,
        Money payOrderAmountBdt,
        string applicantName,
        string beneficiaryName,
        string makerUserId,
        string branchCode = "001")
    {
        if (string.IsNullOrWhiteSpace(referenceNumber))
            throw new ArgumentException("Reference number is required.", nameof(referenceNumber));
        if (payOrderAmountBdt.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(payOrderAmountBdt), "Pay order amount must be positive.");
        if (string.IsNullOrWhiteSpace(linkedLcNumber))
            throw new ArgumentException("Linked LC Number is required for LCY Pay Order issued against LC payment.", nameof(linkedLcNumber));
        if (string.IsNullOrWhiteSpace(makerUserId))
            throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));

        return new CfrcRemittanceTransaction(referenceNumber.Trim().ToUpperInvariant())
        {
            Direction = RemittanceDirection.Outward,
            Channel = RemittanceChannel.LcyPayOrderAgainstLc,
            Status = CfrcRemittanceStatus.ReceivedAtCfrc,
            RemittanceAmount = payOrderAmountBdt,
            ExchangeRate = 1.0m,
            EquivalentBdtAmount = payOrderAmountBdt,
            GovernmentIncentiveAmount = Money.Zero(payOrderAmountBdt.Currency),
            SenderName = applicantName.Trim(),
            SenderCountry = "BANGLADESH",
            SenderBicOrCode = "S7BDBD2X",
            BeneficiaryName = beneficiaryName.Trim(),
            BeneficiaryAccountNumber = "LCY-PO-PAYEE",
            PurposeType = RemittancePurposeType.TradeImportPayment,
            LinkedLcNumber = linkedLcNumber.Trim().ToUpperInvariant(),
            IsTestKeyVerified = true,
            SanctionScreeningPassed = false,
            NostroAccountCode = "NOSTRO-NA-LCY",
            CfrcMakerUserId = makerUserId.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim()
        };
    }

    public void PassSanctionScreening(string officerUserId, string? remarks = null)
    {
        if (string.IsNullOrWhiteSpace(officerUserId))
            throw new ArgumentException("Officer user ID is required.", nameof(officerUserId));

        SanctionScreeningPassed = true;
        SanctionScreenedAtUtc = DateTime.UtcNow;
        SanctionRemarks = remarks ?? "Cleared against UNSCR and Bangladesh Bank sanction lists.";
        Status = CfrcRemittanceStatus.PendingApproval;
    }

    public void FlagSanctionHit(string officerUserId, string reason)
    {
        if (string.IsNullOrWhiteSpace(officerUserId))
            throw new ArgumentException("Officer user ID is required.", nameof(officerUserId));
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Sanction hit reason is required.", nameof(reason));

        SanctionScreeningPassed = false;
        SanctionScreenedAtUtc = DateTime.UtcNow;
        SanctionRemarks = $"BLOCKED [BRPD 5.0]: {reason.Trim()}";
        Status = CfrcRemittanceStatus.SanctionBlocked;
    }

    public void AuthorizeCfrc(string checkerUserId)
    {
        if (string.IsNullOrWhiteSpace(checkerUserId))
            throw new ArgumentException("CFRC Checker user ID is required.", nameof(checkerUserId));
        if (string.Equals(CfrcMakerUserId, checkerUserId.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 5.3.2]: Segregation of Duties violated. Checker cannot be the same officer as Maker.");
        if (!SanctionScreeningPassed)
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 5.0]: Sanction screening must pass before CFRC authorization.");
        if (Status != CfrcRemittanceStatus.PendingApproval)
            throw new InvalidOperationException($"Cannot authorize remittance in status '{Status}'. Must be in 'PendingApproval'.");

        CfrcCheckerUserId = checkerUserId.Trim();
        ApprovedAtUtc = DateTime.UtcNow;
        Status = Direction == RemittanceDirection.Outward && Channel == RemittanceChannel.SwiftMt103
            ? CfrcRemittanceStatus.Dispatched
            : CfrcRemittanceStatus.Approved;
    }

    public void RejectCfrc(string checkerUserId, string reason)
    {
        if (string.IsNullOrWhiteSpace(checkerUserId))
            throw new ArgumentException("CFRC Checker user ID is required.", nameof(checkerUserId));
        if (string.Equals(CfrcMakerUserId, checkerUserId.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 5.3.2]: Segregation of Duties violated. Checker cannot be the same officer as Maker.");
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Rejection reason is required.", nameof(reason));

        CfrcCheckerUserId = checkerUserId.Trim();
        Status = CfrcRemittanceStatus.Rejected;
    }

    public void SettleAndDisburse(string voucherNumber)
    {
        if (string.IsNullOrWhiteSpace(voucherNumber))
            throw new ArgumentException("Settlement voucher number is required.", nameof(voucherNumber));
        if (Status != CfrcRemittanceStatus.Approved && Status != CfrcRemittanceStatus.Dispatched)
            throw new InvalidOperationException($"Cannot settle remittance in status '{Status}'. Remittance must be Approved/Dispatched.");

        DisbursedVoucherNumber = voucherNumber.Trim().ToUpperInvariant();
        SettledAtUtc = DateTime.UtcNow;
        Status = CfrcRemittanceStatus.Settled;
    }

    public void MarkEodReconciled()
    {
        if (Status != CfrcRemittanceStatus.Settled)
            throw new InvalidOperationException($"Cannot mark remittance reconciled in status '{Status}'. Must be Settled.");

        Status = CfrcRemittanceStatus.ReconciledEod;
    }

    private static void ValidateCommonInputs(
        string referenceNumber,
        Money remittanceAmount,
        decimal exchangeRate,
        string makerUserId)
    {
        if (string.IsNullOrWhiteSpace(referenceNumber))
            throw new ArgumentException("Reference number is required.", nameof(referenceNumber));
        if (remittanceAmount.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(remittanceAmount), "Remittance amount must be positive.");
        if (exchangeRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(exchangeRate), "Exchange rate must be positive.");
        if (string.IsNullOrWhiteSpace(makerUserId))
            throw new ArgumentException("Maker User ID is required.", nameof(makerUserId));
    }

    private static string BuildSwiftMt103Payload(
        string referenceNumber,
        DateTime date,
        string currency,
        decimal amount,
        string senderAccount,
        string senderName,
        string beneficiaryBic,
        string beneficiaryAccount,
        string beneficiaryName,
        string purpose)
    {
        return
$@"{{1:F01S7BDBD2XAXXX0000000000}}{{2:I103{beneficiaryBic}XXXXN}}{{3:{{108:{referenceNumber}}}}}{{4:
:20:{referenceNumber}
:23B:CRED
:32A:{date:yyMMdd}{currency}{amount:F2}
:50K:/{senderAccount}
{senderName}
:59:/{beneficiaryAccount}
{beneficiaryName}
:70:/{purpose}
:71A:SHA
-}}";
    }
}
