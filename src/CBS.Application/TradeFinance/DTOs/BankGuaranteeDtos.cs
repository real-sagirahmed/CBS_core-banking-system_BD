using CBS.Domain.Enums;

namespace CBS.Application.TradeFinance.DTOs;

public record IssueBankGuaranteeRequest(
    string BgNumber,
    GuaranteeType Type,
    string ApplicantCif,
    string BeneficiaryName,
    string BeneficiaryAddress,
    string IssuingBranchCode,
    decimal GuaranteeAmount,
    decimal MarginPercentage,
    string? CollateralDepositAccount,
    decimal CommissionRatePerQuarter,
    DateOnly IssueDate,
    DateOnly ExpiryDate,
    int ClaimPeriodDays,
    GuaranteeExpiryType ExpiryType,
    string MakerUserId,
    string CheckerUserId,
    string MisSectorCode = "SEC-TRADE-BG");

public record AmendBankGuaranteeRequest(
    string BgNumber,
    decimal? AdditionalAmount,
    DateOnly? ExtendedExpiryDate,
    string ApprovalReference,
    string CheckerUserId);

public record InvokeGuaranteeClaimRequest(
    string BgNumber,
    string ClaimLetterReference,
    DateOnly ClaimDate,
    string SupervisorUserId);

public record LiquidateGuaranteeClaimRequest(
    string BgNumber,
    string SupervisorUserId);

public record CancelBankGuaranteeRequest(
    string BgNumber,
    string ReleaseLetterReference,
    bool OriginalReturned,
    DateOnly CancelDate,
    string SupervisorUserId);

public record BankGuaranteeResponse(
    Guid Id,
    string BgNumber,
    string Type,
    string ApplicantCif,
    string BeneficiaryName,
    string BeneficiaryAddress,
    string IssuingBranchCode,
    decimal GuaranteeAmount,
    decimal CashMarginAmount,
    string? CollateralDepositAccountNumber,
    decimal MarginPercentage,
    decimal CommissionRatePerQuarter,
    decimal CommissionAmount,
    decimal VatAmount,
    decimal TotalFeePayable,
    DateOnly IssueDate,
    DateOnly ExpiryDate,
    int ClaimPeriodDays,
    string ExpiryType,
    string Status,
    string MakerUserId,
    string CheckerUserId,
    string MisSectorCode,
    string? AmendmentReference,
    string? ClaimLetterReference,
    DateOnly? ClaimDate,
    string? ReleaseLetterReference,
    bool OriginalReturned,
    DateOnly? CancelledDate);

// =========================================================================
// MODULE 5.4 ENTERPRISE BANK GUARANTEE ENGINE DTOs (BRPD Circular 12, 5.0 & 5.4.1-i..xiv)
// =========================================================================

public record CreateBankGuaranteeDraftRequest(
    string BgNumber,
    GuaranteeType Type,
    string ApplicantCif,
    string ApplicantName,
    GuaranteePartyDomicile ApplicantDomicile,
    string ApplicantCountry,
    string? CounterGuaranteeReference,
    string? CounterGuaranteeIssuingBankBic,
    DateOnly? CounterGuaranteeExpiryDate,
    string BeneficiaryName,
    string BeneficiaryAddress,
    GuaranteePartyDomicile BeneficiaryDomicile,
    string BeneficiaryCountry,
    string? AdvisingBankBic,
    string IssuingBranchCode,
    string CurrencyCode,
    decimal GuaranteeAmount,
    decimal ExchangeRate,
    decimal MarginPercentage,
    string? OperativeAccountNumber,
    string? CollateralDepositAccountNumber,
    string? CollateralDepositType,
    CommissionSettlementSource CommissionSettlementSource,
    string? CommissionNostroAccountCode,
    CommissionRealizationMode CommissionRealizationMode,
    decimal CommissionRatePerQuarter,
    DateOnly IssueDate,
    DateOnly EffectiveDate,
    DateOnly ExpiryDate,
    int ClaimPeriodDays,
    GuaranteeExpiryType ExpiryType,
    string MakerUserId,
    string MisSectorCode = "SEC-TRADE-BG",
    string MisPurposeCode = "GENERAL-BG",
    Dictionary<string, string>? UserDefinedFields = null);

public record ScreenBankGuaranteeSanctionRequest(
    string OfficerUserId,
    bool Passed,
    string? Remarks = null);

public record AuthorizeBankGuaranteeRequest(
    string CheckerUserId);

public record EnterpriseAmendBankGuaranteeRequest(
    GuaranteeDocumentMode DocumentMode,
    decimal AmountDeltaBdt,
    DateOnly? NewExpiryDate,
    string ApprovalReference,
    string? DischargeMemoReference,
    string MakerUserId,
    string CheckerUserId);

public record AdjustBankGuaranteeMarginRequest(
    GuaranteeMarginActionType ActionType,
    decimal AdjustmentAmountBdt,
    string OfficerUserId,
    string Remarks);

public record RealizeBgCommissionAccrualRequest(
    DateOnly AsOfDate,
    string OfficerUserId);

public record EncashBankGuaranteeClaimRequest(
    decimal ClaimAmountBdt,
    bool ConvertShortfallToForcedLoan,
    string? ForcedLoanReference,
    string SupervisorUserId);

public record EnterpriseCancelBankGuaranteeRequest(
    GuaranteeDocumentMode DocumentMode,
    string ReleaseReference,
    DateOnly CancelDate,
    string SupervisorUserId);

public record BgAmendmentRecordDto(
    Guid Id,
    int AmendmentSequence,
    GuaranteeDocumentMode DocumentMode,
    decimal PreviousAmountBdt,
    decimal NewAmountBdt,
    DateOnly PreviousExpiryDate,
    DateOnly NewExpiryDate,
    decimal AdditionalCommissionBdt,
    decimal AdditionalVatBdt,
    string ApprovalReference,
    string? DischargeMemoReference,
    string MakerUserId,
    string CheckerUserId,
    string? VoucherNumber,
    DateTime AmendedAtUtc);

public record BgCommissionAccrualItemDto(
    Guid Id,
    int PeriodNumber,
    DateOnly AccrualDueDate,
    decimal AccrualAmountBdt,
    bool IsRealized,
    DateTime? RealizedAtUtc,
    string? RealizedByUserId,
    string? VoucherNumber);

public record BgMarginLedgerEntryDto(
    Guid Id,
    GuaranteeMarginActionType ActionType,
    decimal AmountDeltaBdt,
    decimal ResultingMarginBalanceBdt,
    string? VoucherNumber,
    string OfficerUserId,
    string Remarks,
    DateTime CreatedAtUtc);

public record EnterpriseBankGuaranteeResponse(
    Guid Id,
    string BgNumber,
    GuaranteeType Type,
    BankGuaranteeStatus Status,
    string ApplicantCif,
    string ApplicantName,
    GuaranteePartyDomicile ApplicantDomicile,
    string ApplicantCountry,
    string? CounterGuaranteeReference,
    string? CounterGuaranteeIssuingBankBic,
    DateOnly? CounterGuaranteeExpiryDate,
    string BeneficiaryName,
    string BeneficiaryAddress,
    GuaranteePartyDomicile BeneficiaryDomicile,
    string BeneficiaryCountry,
    string? AdvisingBankBic,
    string? SwiftMt760Text,
    string IssuingBranchCode,
    string CurrencyCode,
    decimal GuaranteeAmount,
    decimal ExchangeRate,
    decimal EquivalentBdtAmount,
    decimal OutstandingGuaranteeAmount,
    decimal EncashedAmount,
    decimal CashMarginAmount,
    decimal MarginPercentage,
    string? OperativeAccountNumber,
    string? CollateralDepositAccountNumber,
    string? CollateralDepositType,
    decimal CollateralLienAmount,
    string? ActiveDepositLienId,
    CommissionSettlementSource CommissionSettlementSource,
    string? CommissionNostroAccountCode,
    CommissionRealizationMode CommissionRealizationMode,
    decimal CommissionRatePerQuarter,
    decimal CommissionAmount,
    decimal VatAmount,
    decimal TotalFeePayable,
    decimal RecognizedCommissionAmount,
    decimal DeferredCommissionAmount,
    DateOnly IssueDate,
    DateOnly EffectiveDate,
    DateOnly ExpiryDate,
    int ClaimPeriodDays,
    GuaranteeExpiryType ExpiryType,
    bool SanctionScreeningPassed,
    string? SanctionRemarks,
    string MakerUserId,
    string? CheckerUserId,
    DateTime? AuthorizedAtUtc,
    string MisSectorCode,
    string MisPurposeCode,
    Dictionary<string, string> UserDefinedFields,
    string? ForcedLoanReference,
    GuaranteeDocumentMode? LastAmendmentMode,
    GuaranteeDocumentMode? CancellationMode,
    string? ReleaseLetterReference,
    bool OriginalReturned,
    DateOnly? CancelledDate,
    string? IssuanceVoucherNumber,
    string? LastLifecycleVoucherNumber,
    IReadOnlyList<BgAmendmentRecordDto> Amendments,
    IReadOnlyList<BgCommissionAccrualItemDto> CommissionAccrualSchedule,
    IReadOnlyList<BgMarginLedgerEntryDto> MarginLedgerEntries);
