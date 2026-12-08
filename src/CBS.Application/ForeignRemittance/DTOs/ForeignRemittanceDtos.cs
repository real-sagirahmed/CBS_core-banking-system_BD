using CBS.Domain.Enums;

namespace CBS.Application.ForeignRemittance.DTOs;

// ARCHITECTURAL INTENT:
// DTOs for Module 5.3 (Foreign Remittance & Centralized Foreign Remittance Centre - CFRC)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.3.1 through 5.3.5.

public sealed record ReceiveInwardSwiftMt103Request(
    string ReferenceNumber,
    string CurrencyCode,
    decimal Amount,
    decimal ExchangeRate,
    string SenderName,
    string SenderCountry,
    string SenderBic,
    string BeneficiaryName,
    string BeneficiaryAccountNumber,
    string? BeneficiaryRoutingNumber,
    string? BeneficiaryBankName,
    RemittancePurposeType PurposeType,
    string? LinkedLcOrExpNumber,
    string SwiftMt103Text,
    string NostroAccountCode,
    string MakerUserId,
    string BranchCode = "001");

public sealed record ReceiveInwardExchangeHouseRequest(
    string ReferenceNumber,
    string CurrencyCode,
    decimal Amount,
    decimal ExchangeRate,
    string ExchangeHouseCode,
    string SenderName,
    string SenderCountry,
    string BeneficiaryName,
    string BeneficiaryAccountNumber,
    string? BeneficiaryRoutingNumber,
    string? BeneficiaryBankName,
    RemittancePurposeType PurposeType,
    string TestKeyUsed,
    string NostroAccountCode,
    string MakerUserId,
    string BranchCode = "001");

public sealed record CreateOutwardSwiftMt103Request(
    string ReferenceNumber,
    string CurrencyCode,
    decimal Amount,
    decimal ExchangeRate,
    string SenderName,
    string SenderAccountNumber,
    string BeneficiaryName,
    string BeneficiaryCountry,
    string BeneficiaryBic,
    string BeneficiaryAccountNumber,
    RemittancePurposeType PurposeType,
    string NostroAccountCode,
    string? LinkedLcNumber,
    string MakerUserId,
    string BranchCode = "001");

public sealed record IssueForeignDemandDraftRequest(
    string ReferenceNumber,
    string LinkedLcNumber,
    string CurrencyCode,
    decimal FddAmount,
    decimal ExchangeRate,
    string ApplicantName,
    string BeneficiaryName,
    string DraweeNostroBankBic,
    string NostroAccountCode,
    string MakerUserId,
    string BranchCode = "001");

public sealed record IssueLcyPayOrderRequest(
    string ReferenceNumber,
    string LinkedLcNumber,
    decimal PayOrderAmountBdt,
    string ApplicantName,
    string BeneficiaryName,
    string MakerUserId,
    string BranchCode = "001");

public sealed record PerformSanctionScreeningRequest(
    string OfficerUserId,
    bool Passed,
    string? ReasonOrRemarks = null);

public sealed record AuthorizeCfrcRemittanceRequest(
    string CheckerUserId);

public sealed record RejectCfrcRemittanceRequest(
    string CheckerUserId,
    string Reason);

public sealed record ExecuteCfrcEodReconciliationRequest(
    DateOnly BatchDate,
    string NostroAccountCode,
    string CurrencyCode,
    string OfficerUserId,
    List<CfrcReconciliationStatementLineItemDto> StatementEntries);

public sealed record CfrcReconciliationStatementLineItemDto(
    string ReferenceNumber,
    RemittanceDirection Direction,
    decimal StatementAmount,
    string? DiscrepancyNotes = null);

public sealed record CfrcRemittanceResponse(
    string ReferenceNumber,
    RemittanceDirection Direction,
    RemittanceChannel Channel,
    CfrcRemittanceStatus Status,
    string CurrencyCode,
    decimal RemittanceAmount,
    decimal ExchangeRate,
    decimal EquivalentBdtAmount,
    decimal GovernmentIncentiveAmount,
    string SenderName,
    string SenderCountry,
    string BeneficiaryName,
    string BeneficiaryAccountNumber,
    RemittancePurposeType PurposeType,
    string? LinkedLcNumber,
    string? LinkedExpNumber,
    bool IsTestKeyVerified,
    bool SanctionScreeningPassed,
    string? SanctionRemarks,
    string CfrcMakerUserId,
    string? CfrcCheckerUserId,
    DateTime? ApprovedAtUtc,
    string NostroAccountCode,
    string? DisbursedVoucherNumber,
    DateTime? SettledAtUtc,
    string BranchCode,
    string? SwiftMt103Text);

public sealed record CfrcReconciliationBatchResponse(
    Guid BatchId,
    string BatchNumber,
    DateOnly BatchDate,
    string NostroAccountCode,
    string CurrencyCode,
    decimal TotalInwardAmount,
    decimal TotalOutwardAmount,
    int TotalExecutedCount,
    int TotalMatchedCount,
    decimal TotalDiscrepancyAmount,
    CfrcReconciliationStatus Status,
    string ReconciliationOfficerId,
    DateTime? ClosedAtUtc,
    List<CfrcReconciliationItemDto> Items);

public sealed record CfrcReconciliationItemDto(
    Guid Id,
    string ReferenceNumber,
    RemittanceDirection Direction,
    decimal LedgerAmount,
    decimal StatementAmount,
    decimal DiscrepancyAmount,
    bool IsMatched,
    string? DiscrepancyNotes);
