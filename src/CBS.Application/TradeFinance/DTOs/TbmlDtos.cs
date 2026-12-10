using CBS.Domain.Enums;

namespace CBS.Application.TradeFinance.DTOs;

public record CreateOrUpdateTtpRequest(
    string CustomerCif,
    decimal ApprovedAnnualImportVolume,
    decimal ApprovedAnnualExportVolume,
    string Currency = "USD",
    string PermittedCountriesCsv = "",
    string PermittedHsPrefixesCsv = "",
    string RiskCategory = "Medium",
    DateOnly EffectiveFromDate = default,
    DateOnly ExpiryDate = default,
    string ApprovedByUserId = "COMPLIANCE_HEAD01",
    decimal? MaxSingleTransactionLimit = null);

public record TradeTransactionProfileDto(
    Guid Id,
    string CustomerCif,
    decimal ApprovedAnnualImportVolume,
    decimal ApprovedAnnualExportVolume,
    decimal CumulativeYearToDateImportVolume,
    decimal CumulativeYearToDateExportVolume,
    string Currency,
    string PermittedCountriesCsv,
    string PermittedHsPrefixesCsv,
    string RiskCategory,
    DateOnly EffectiveFromDate,
    DateOnly ExpiryDate,
    DateTime LastUpdatedAtUtc,
    string ApprovedByUserId,
    decimal? MaxSingleTransactionLimit = null,
    int CompositeRiskScore = 0);

public record VerifyPriceRequest(
    string HsCode,
    decimal DeclaredUnitPrice,
    string Currency = "USD",
    string UnitOfMeasure = "KG",
    bool IsExport = false);

public record PriceVerificationReportDto(
    string HsCode,
    decimal DeclaredUnitPrice,
    decimal BenchmarkMinPrice,
    decimal BenchmarkMaxPrice,
    decimal VariancePercentage,
    bool HasVarianceAnomaly,
    string? AnomalyType,
    string Narrative,
    DateTime VerifiedAtUtc);

public record UpsertPriceBenchmarkRequest(
    string HsCode,
    string ItemDescription,
    string UnitOfMeasure,
    decimal BenchmarkPriceMin,
    decimal BenchmarkPriceMax,
    string Currency = "USD",
    DateOnly EffectiveDate = default,
    string SourceReference = "NBR-CUSTOMS-VALUATION-DATABASE-2026",
    decimal TolerancePercentage = 20.00m);

public record PriceBenchmarkDto(
    Guid Id,
    string HsCode,
    string ItemDescription,
    string UnitOfMeasure,
    decimal BenchmarkPriceMin,
    decimal BenchmarkPriceMax,
    decimal TolerancePercentage,
    string Currency,
    DateOnly EffectiveDate,
    string SourceReference);

public record ScreenTbmlRequest(
    string ReferenceNumber,
    string CustomerCif,
    decimal Amount,
    string Currency = "USD",
    decimal DeclaredUnitPrice = 0m,
    string HsCode = "",
    string PortOfLoading = "",
    string PortOfDischarge = "",
    string CounterpartyCountry = "",
    string VesselName = "",
    string VesselImo = "",
    bool IsExport = false,
    string CounterpartyName = "",
    string OriginCountry = "",
    string FlagCountry = "",
    int AisGapHours = 0,
    bool HasShipToShipTransfer = false);

public record TbmlAlertDto(
    Guid AlertId,
    string ReferenceNumber,
    string CustomerCif,
    string AlertType,
    string Severity,
    string Details,
    bool IsEscalatedToCamlco,
    string? StrSarReference,
    string Status,
    DateTime CreatedAtUtc,
    string EscalationLevel = "Level1Analyst",
    string? InvestigatedByUserId = null,
    string? InvestigationNotes = null,
    string? ReviewedByUserId = null,
    string? ReviewRemarks = null);

public record TbmlScreeningReportDto(
    string ReferenceNumber,
    string CustomerCif,
    bool IsPassed,
    string RiskRating,
    List<string> Anomalies,
    List<TbmlAlertDto> GeneratedAlerts,
    bool RequiresCamlcoEscalation,
    DateTime ScreenedAtUtc);

public record InvestigateTbmlAlertRequest(
    string AnalystUserId = "TBML_ANALYST01",
    string InvestigationNotes = "Level-2 compliance review initiated");

public record ClearTbmlAlertRequest(
    string ReviewerUserId = "COMPLIANCE_OFFICER01",
    string ClearanceRemarks = "Cleared after supporting customs and invoice verification");

public record EscalateTbmlAlertRequest(
    string OfficerUserId = "CAMLCO_OFFICER01",
    string StrSarReference = "",
    string Remarks = "Suspicious transaction escalated for BFIU filing");

public record TrackVesselRequest(
    string VesselName,
    string ImoNumber,
    string FlagCountry,
    string LastReportedPort,
    string DestinationPort,
    string LoggedByUserId = "OPS_OFFICER01",
    string? ShipmentReference = null,
    int AisGapHours = 0,
    bool HasShipToShipTransfer = false,
    string ScreeningProvider = "INTERNAL-LLOYDS-MARITIME-GATEWAY");

public record VesselTrackingDto(
    Guid Id,
    string VesselName,
    string ImoNumber,
    string FlagCountry,
    string LastReportedPort,
    string DestinationPort,
    bool IsSanctionedOrBlacklisted,
    DateTime TrackedAtUtc,
    string LoggedByUserId,
    string? ShipmentReference = null,
    bool IsValidImoChecksum = true,
    bool HasAisDarkGap = false,
    int AisGapHours = 0,
    bool HasShipToShipTransfer = false,
    string ScreeningProvider = "INTERNAL-LLOYDS-MARITIME-GATEWAY",
    int MaritimeRiskScore = 0,
    string? ScreeningNotes = null);

public record RecalculateCustomerRiskRequest(
    bool HasHighRiskCountryExposure = false,
    bool HasDualUseCommodityExposure = false,
    string AssessedByUserId = "COMPLIANCE_HEAD01");

public record TradeCustomerRiskAssessmentDto(
    Guid Id,
    string CustomerCif,
    int JurisdictionScore,
    int CommodityScore,
    int VolumeUtilizationScore,
    int AlertHistoryScore,
    int TotalScore,
    string RiskRating,
    string AssessmentNarrative,
    string AssessedByUserId,
    DateTime AssessedAtUtc);
