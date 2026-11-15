using CBS.Domain.Enums;

namespace CBS.Application.TradeFinance.DTOs;

// ARCHITECTURAL INTENT:
// DTO contracts for Module 5.2 (Export Operations Engine) conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024),
// Module 5 (Trade Service), Clauses 5.2.1 through 5.2.10.

public record AdviseExportLcRequest(
    string MasterLcNumber,
    MasterContractType ContractType,
    string ExporterCif,
    string IssuingBankBic,
    string IssuingBankName,
    string BuyerName,
    string BuyerCountry,
    decimal TotalAmount,
    string Currency,
    decimal ValueAdditionPercentage,
    DateOnly IssueDate,
    DateOnly ExpiryDate,
    DateOnly LatestShipmentDate,
    string BranchCode,
    string MakerUserId,
    string JobNumber,
    string ErcNumber,
    bool IsErcValid,
    DateOnly ErcExpiryDate,
    string TradeLicenseNumber,
    bool IsTradeLicenseValid,
    ExportConfirmationType ConfirmationType = ExportConfirmationType.None,
    string? ConfirmingBankBic = null,
    bool IsTransferable = false,
    string? BuyerCreditRating = null,
    string? BuyerRatingAgency = null);

public record ExportLcAdviceResponse(
    string MasterLcNumber,
    string JobNumber,
    string ExporterCif,
    string IssuingBankBic,
    string BuyerName,
    decimal TotalAmount,
    string Currency,
    decimal ValueAdditionPercentage,
    decimal MaxPermissibleB2bAmount,
    decimal CumulativeB2bAllocatedAmount,
    decimal CumulativePackingCreditAllocatedAmount,
    ExportLienStatus LienStatus,
    MasterLcStatus Status,
    string ErcNumber,
    bool IsErcValid,
    ExportConfirmationType ConfirmationType,
    bool IsTransferable);

public record MarkExportLcLienRequest(
    string MasterLcNumber,
    string JobNumber,
    string OfficerUserId);

public record IssueExpFormPhase1Request(
    string ExpNumber,
    string ExportLcOrContractNumber,
    Guid ExporterCustomerId,
    string DestinationCountry,
    string CommodityDescription,
    string PortOfShipment,
    string PortOfDestination,
    string UnitOfMeasurement,
    decimal Quantity,
    decimal InvoiceAmount,
    string Currency,
    string CertifierUserId,
    string BranchCode = "001");

public record EndorseExpCustomsPhase2Request(
    string ExpNumber,
    string CustomsShippingBillNumber,
    DateTime CustomsEndorsementDate,
    string BillOfLadingOrAirwayNumber,
    string CarrierVesselName,
    decimal ShippedGrossInvoiceValue,
    string Currency,
    string EndorserUserId);

public record ExpFormResponse(
    string ExpNumber,
    string ExportLcOrContractNumber,
    Guid ExporterCustomerId,
    string DestinationCountry,
    decimal InvoiceAmount,
    decimal RealizedAmount,
    string Currency,
    DateTime ShipmentDate,
    DateTime RealizationDeadlineDate,
    ExpPhase Phase,
    ExpTrackingStatus Status,
    bool ReportedToBangladeshBank,
    string? CommodityDescription,
    string? CustomsShippingBillNumber,
    string? BillOfLadingOrAirwayNumber,
    string? LinkedPrcNumber);

public record LodgeExportBillRequest(
    string BillNumber,
    ExportBillType BillType,
    string MasterLcNumber,
    string JobNumber,
    string ExpNumber,
    Guid ExporterCustomerId,
    string ExporterCif,
    decimal BillAmount,
    string Currency,
    DateTime ShippedOnBoardDate,
    string InvoiceNumber,
    DateTime InvoiceDate,
    string AirwayOrBlNumber,
    string CarrierName,
    string VesselName,
    int DocumentsCount,
    int TenorDays,
    DateTime MaturityDate,
    string DraweeBankBic,
    string DraweeBankName,
    string MakerUserId,
    string BranchCode = "001");

public record NegotiateFdbpBillRequest(
    string BillNumber,
    decimal PurchasePercentage,
    decimal MarginPercentage,
    string MakerUserId);

public record DraweeAcceptExportBillRequest(
    string BillNumber,
    DateTime AcceptanceDate,
    string OfficerUserId);

public record DiscountExportBillRequest(
    string BillNumber,
    decimal AnnualDiscountRate,
    DateTime DiscountDate,
    string OfficerUserId);

public record ExportBillResponse(
    string BillNumber,
    ExportBillType BillType,
    string MasterLcNumber,
    string JobNumber,
    string ExpNumber,
    string ExporterCif,
    decimal BillAmount,
    decimal PurchaseAmount,
    decimal MarginHeld,
    string Currency,
    DateTime ShippedOnBoardDate,
    string InvoiceNumber,
    string AirwayOrBlNumber,
    int DocumentsCount,
    int TenorDays,
    DateTime MaturityDate,
    string DraweeBankBic,
    ExportBillStatus Status,
    decimal RealizedAmount,
    DateTime? RealizedAtUtc,
    string? ForcedLoanAccountNumber);

public record BookPackingCreditRequest(
    string BranchCode,
    string MasterLcNumber,
    string JobNumber,
    string ExpNumber,
    string ExporterCif,
    Guid ExporterCustomerId,
    decimal SanctionLimit,
    string Currency,
    decimal InterestRate,
    decimal PenalRate,
    DateTime BookingDate,
    int TenorDays,
    string MakerUserId);

public record DisbursePackingCreditRequest(
    string AccountNumber,
    decimal DisbursementAmount,
    string Currency,
    string DisbursingUserId);

public record PackingCreditResponse(
    string AccountNumber,
    string MasterLcNumber,
    string JobNumber,
    string ExpNumber,
    string ExporterCif,
    decimal SanctionLimit,
    decimal DisbursedAmount,
    decimal OutstandingPrincipal,
    decimal AccruedInterest,
    string Currency,
    decimal InterestRate,
    DateTime BookingDate,
    int TenorDays,
    DateTime MaturityDate,
    PackingCreditStatus Status,
    string? ForcedLoanAccountNumber);

public record ExecuteProceedsRealizationWaterfallRequest(
    string BillNumber,
    string ExpNumber,
    string NostroReference,
    decimal GrossProceedsFc,
    string Currency,
    decimal ExchangeRate,
    decimal ForeignAgentCommissionFc,
    decimal LocalAgentCommissionBdt,
    decimal BtbSundryRetentionFc,
    string? PackingCreditAccountNumber,
    decimal AitTaxRatePercentage,
    decimal ErqPercentage,
    string ExporterCasaAccountNumber,
    string ExporterErqAccountNumber,
    string MakerUserId,
    string CheckerUserId,
    string BranchCode = "001");

public record ProceedsDistributionResponse(
    string RealizationReference,
    string PrcNumber,
    string BillNumber,
    string ExpNumber,
    decimal GrossProceedsFc,
    string Currency,
    decimal ExchangeRate,
    decimal GrossProceedsBdt,
    decimal Tier1_ForeignAgentCommissionBdt,
    decimal Tier2_LocalAgentCommissionBdt,
    decimal Tier3_BtbSundryRetentionBdt,
    decimal Tier4_LoanLiquidationBdt,
    decimal Tier5_AitTaxDeductedBdt,
    decimal Tier6_ErqRetentionFc,
    decimal Tier6_ErqRetentionBdt,
    decimal Tier7_NetCreditedCasaBdt,
    DateTime ExecutedAtUtc);

public record ProceedsRealizationCertificateResponse(
    string PrcNumber,
    DateTime IssueDate,
    string ExporterCif,
    string ExporterName,
    string ErcNumber,
    string MasterLcNumber,
    string JobNumber,
    string ExpNumber,
    string BillNumber,
    decimal RealizedForeignAmount,
    string Currency,
    decimal AppliedExchangeRate,
    decimal EquivalentBdtAmount,
    decimal ForeignAgentCommissionBdt,
    decimal LocalAgentCommissionBdt,
    decimal BtbSundryRetentionBdt,
    decimal LoanLiquidationBdt,
    decimal AitTaxDeductedBdt,
    decimal NetCreditedToErqFcAmount,
    decimal NetCreditedToCasaBdtAmount,
    DateTime CashSubsidyEligibilityDeadline,
    bool IsCashSubsidyClaimed,
    bool TriplicateReportedToBangladeshBank);

public record ClaimCashSubsidyRequest(
    string PrcNumber,
    decimal ClaimAmount,
    DateTime ClaimDate,
    string OfficerUserId);

public record EvaluateOverdueExportBillsResponse(
    int TotalEvaluated,
    int NewlyMarkedOverdue,
    IReadOnlyList<string> OverdueBillNumbers);
