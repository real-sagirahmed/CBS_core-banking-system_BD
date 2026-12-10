using CBS.Domain.Enums;

namespace CBS.Application.TradeFinance.DTOs;

public record RegisterMasterExportLcRequest(
    string MasterLcNumber,
    MasterContractType ContractType,
    string ExporterCif,
    string IssuingBankBic,
    string IssuingBankName,
    string BuyerName,
    string BuyerCountry,
    decimal TotalAmount,
    string Currency = "USD",
    decimal ValueAdditionPercentage = 25.00m,
    DateOnly IssueDate = default,
    DateOnly ExpiryDate = default,
    DateOnly LatestShipmentDate = default,
    string BranchCode = "0101",
    string MakerUserId = "MAKER01",
    string? ReplacedContractRef = null);

public record AuthorizeMasterExportLcRequest(
    string CheckerUserId = "CHECKER01");

public record MasterExportLcResponseDto(
    string MasterLcNumber,
    string ContractType,
    string ExporterCif,
    string IssuingBankBic,
    string IssuingBankName,
    string BuyerName,
    string BuyerCountry,
    decimal TotalAmount,
    string Currency,
    decimal ValueAdditionPercentage,
    decimal MaxPermissibleB2bAmount,
    decimal CumulativeB2bAllocatedAmount,
    decimal RemainingB2bCapacity,
    DateOnly IssueDate,
    DateOnly ExpiryDate,
    DateOnly LatestShipmentDate,
    string Status,
    string BranchCode,
    string MakerUserId,
    string? CheckerUserId,
    DateTime? AuthorizedAtUtc,
    string? ReplacedContractRef);

public record OpenB2bLcUnderMasterRequest(
    string B2bLcNumber,
    decimal Amount,
    string Currency = "USD",
    decimal CashMarginAmount = 0m,
    DateOnly ShipmentDate = default,
    DateOnly ExpiryDate = default,
    string SupplierBeneficiaryName = "",
    string SupplierBeneficiaryCountry = "",
    string AdvisingBankBic = "",
    string AdvisingBankName = "",
    string ProformaInvoiceNumber = "",
    DateOnly ProformaInvoiceDate = default,
    string LcafNumber = "",
    string ImpFormNumber = "",
    string GoodsDescription = "",
    string HsCode = "",
    string MakerUserId = "MAKER01",
    string BranchCode = "0101");

public record B2bLcIssuedResponseDto(
    string B2bLcNumber,
    string MasterLcNumber,
    decimal Amount,
    string Currency,
    decimal CashMarginAmount,
    DateOnly ShipmentDate,
    DateOnly ExpiryDate,
    string ProformaInvoiceNumber,
    string LcafNumber,
    string ImpFormNumber,
    decimal RemainingMasterCapacity,
    DateTime IssuedAtUtc);

public record AmendMasterLcRequest(
    decimal NewTotalAmount,
    string MakerUserId = "MAKER01",
    string CheckerUserId = "CHECKER01");

public record CloseMasterLcRequest(
    string MakerUserId = "MAKER01",
    string CheckerUserId = "CHECKER01");

public record MasterLcHistoryReportDto(
    string MasterLcNumber,
    string ExporterCif,
    string Status,
    decimal MasterAmount,
    string Currency,
    decimal StatutoryCeilingAmount,
    decimal CumulativeB2bAllocatedAmount,
    decimal RemainingCapacity,
    int TotalB2bCount,
    List<B2bLcIssuedResponseDto> ActiveB2bLcs,
    DateTime GeneratedAtUtc);

// =========================================================================
// PHASE 46: ENTERPRISE MODULE 5.5 (BACK-TO-BACK LC) & 5.6 (MASTER LC) DTOs
// =========================================================================

public record OpenEnterpriseB2bLcRequest(
    string B2bLcNumber,
    string MasterLcNumber,
    bool IsLocalBackToBack,
    decimal Amount,
    string Currency,
    decimal CashMarginAmount,
    decimal? CustomerFacilityLimit,
    B2bChargeTier ChargeTier,
    B2bTenorType TenorType,
    int UsanceDays,
    int DraftBillTenorDays,
    decimal TolerancePercentage,
    DateOnly ShipmentDate,
    DateOnly ExpiryDate,
    string SupplierBeneficiaryName,
    string SupplierBeneficiaryCountry,
    string AdvisingBankBic,
    string AdvisingBankName,
    string? AdviseThroughBankBic,
    string ProformaInvoiceNumber,
    DateOnly ProformaInvoiceDate,
    string? MerchantInvoiceNumber,
    string? BuyerSellerInfo,
    string LcafNumber,
    string ImpFormNumber,
    string? InsuranceCoverNoteNumber,
    string? InsuranceCompanyName,
    bool RequiresPsi,
    string? PsiCompanyName,
    string PortOfLoading,
    string PortOfDischarge,
    bool PartialShipmentAllowed,
    bool TransshipmentAllowed,
    Incoterm Incoterm,
    string ConfirmationInstruction,
    string PaymentInstruction,
    decimal ServiceBuyingCommissionAmount,
    string? DiscountClause,
    string? BbApprovalReference,
    string GoodsDescription,
    string HsCode,
    List<string>? StandardClauseCodes,
    string? SpecialInstructions,
    string? OperativeAccountNumber,
    string MakerUserId,
    string BranchCode = "0101");

public record B2bCheckFlagsDto(
    bool MasterLcActiveAndUnexpired,
    bool ShipmentDateValid,
    bool ExpiryDateValid,
    bool WithinDrawingPowerCeiling,
    bool WithinCustomerFacilityLimit,
    bool AmlAndHighRiskCountryCleared);

public record B2bDocumentReceiptDto(
    Guid Id,
    string DocumentRefNumber,
    DateOnly DocumentReceivedDate,
    DateOnly? AcceptanceDate,
    DateOnly MaturityDate,
    decimal BillAmount,
    B2bDocumentStatus Status,
    string? DiscrepancyDetails,
    string? Remarks,
    string RecordedByUserId,
    DateTime CreatedAtUtc);

public record B2bHistoryEntryDto(
    Guid Id,
    string EventType,
    string Remarks,
    string? SpecialInstruction,
    string? LinkedSgNumber,
    string ActorUserId,
    DateTime CreatedAtUtc);

public record EnterpriseB2bLcResponseDto(
    string B2bLcNumber,
    string MasterLcNumber,
    bool IsLocalBackToBack,
    BackToBackLcStatus Status,
    B2bTenorType TenorType,
    int UsanceDays,
    int DraftBillTenorDays,
    decimal Amount,
    string Currency,
    decimal CashMarginAmount,
    decimal? CustomerFacilityLimit,
    B2bChargeTier ChargeTier,
    decimal CommissionAmount,
    decimal VatAmount,
    DateOnly IssueDate,
    DateOnly ShipmentDate,
    DateOnly ExpiryDate,
    string ProformaInvoiceNumber,
    DateOnly ProformaInvoiceDate,
    string? MerchantInvoiceNumber,
    string SupplierBeneficiaryName,
    string SupplierBeneficiaryCountry,
    string AdvisingBankBic,
    string? AdviseThroughBankBic,
    string LcafNumber,
    string ImpFormNumber,
    string? InsuranceCoverNoteNumber,
    bool RequiresPsi,
    string? PsiCompanyName,
    string PortOfLoading,
    string PortOfDischarge,
    string GoodsDescription,
    string HsCode,
    string StandardClausesText,
    string? SpecialInstructions,
    string? SwiftMt700Text,
    string? IssuanceVoucherNumber,
    string? ClosureVoucherNumber,
    decimal RemainingMasterCapacity,
    B2bCheckFlagsDto CheckFlags,
    IReadOnlyList<B2bDocumentReceiptDto> DocumentReceipts,
    IReadOnlyList<B2bHistoryEntryDto> HistoryEntries);

public record RegisterB2bDocumentReceiptRequest(
    string DocumentRefNumber,
    DateOnly DocumentReceivedDate,
    DateOnly? AcceptanceDate,
    decimal BillAmount,
    bool IsDiscrepant,
    string? DiscrepancyDetails,
    string? Remarks,
    string OfficerUserId);

public record TagSgOnB2bRequest(
    string SgNumber,
    string Remarks,
    string OfficerUserId);

public record AddB2bRemarkRequest(
    string Remarks,
    string? SpecialInstruction,
    string OfficerUserId);

public record RetireOrCloseB2bRequest(
    bool IsCancellation,
    string Reason,
    string OfficerUserId);

public record ReplaceMasterLcWithRlcRequest(
    string ReplacedLcNumber,
    MasterContractType ReplacedContractType,
    string IssuingBankBic,
    string IssuingBankName,
    decimal NewTotalAmount,
    decimal ValueAdditionPercentage,
    DateOnly NewExpiryDate,
    DateOnly NewLatestShipmentDate,
    string MakerUserId,
    string CheckerUserId);

public record MasterLc360HistoryReportDto(
    string MasterLcNumber,
    string ExporterCif,
    string Status,
    string? ReplacedByContractRef,
    decimal MasterAmount,
    string Currency,
    decimal StatutoryB2bCeiling,
    decimal CumulativeB2bAllocatedAmount,
    decimal CumulativePackingCreditAllocatedAmount,
    decimal RemainingB2bCapacity,
    IReadOnlyList<EnterpriseB2bLcResponseDto> BackToBackLcs,
    IReadOnlyList<string> LinkedImportBillNumbers,
    IReadOnlyList<string> LinkedExportBillNumbers,
    IReadOnlyList<string> LinkedPackingCreditAccounts,
    decimal TotalExportBillsAmount,
    decimal TotalPackingCreditPrincipal,
    DateTime GeneratedAtUtc);

public record B2bExceptionReportItemDto(
    string B2bLcNumber,
    string MasterLcNumber,
    string ExceptionReason,
    BackToBackLcStatus Status,
    decimal Amount,
    DateOnly ExpiryDate);

public record TradeCommonClauseDto(
    Guid Id,
    string ClauseCode,
    string Title,
    string FullClauseText,
    bool IsActive);

public record CreateTradeCommonClauseRequest(
    string ClauseCode,
    string Title,
    string FullClauseText);
