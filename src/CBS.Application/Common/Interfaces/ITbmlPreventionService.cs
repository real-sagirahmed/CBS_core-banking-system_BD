using CBS.Application.TradeFinance.DTOs;
using CBS.Domain.Enums;

namespace CBS.Application.Common.Interfaces;

public interface ITbmlPreventionService
{
    Task<TradeTransactionProfileDto> CreateOrUpdateTtpAsync(CreateOrUpdateTtpRequest request, CancellationToken cancellationToken = default);
    Task<TradeTransactionProfileDto?> GetTtpByCifAsync(string customerCif, CancellationToken cancellationToken = default);
    Task<PriceVerificationReportDto> VerifyPriceAsync(VerifyPriceRequest request, CancellationToken cancellationToken = default);
    Task<PriceBenchmarkDto> UpsertPriceBenchmarkAsync(UpsertPriceBenchmarkRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PriceBenchmarkDto>> GetPriceBenchmarksAsync(CancellationToken cancellationToken = default);
    Task<TbmlScreeningReportDto> ScreenTradeTransactionAsync(ScreenTbmlRequest request, CancellationToken cancellationToken = default);
    Task<VesselTrackingDto> TrackVesselAsync(TrackVesselRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VesselTrackingDto>> GetVesselAuditTrailAsync(string? query = null, int limit = 50, CancellationToken cancellationToken = default);
    Task<TbmlAlertDto> InvestigateAlertAsync(Guid alertId, InvestigateTbmlAlertRequest request, CancellationToken cancellationToken = default);
    Task<TbmlAlertDto> ClearAlertAsync(Guid alertId, ClearTbmlAlertRequest request, CancellationToken cancellationToken = default);
    Task<TbmlAlertDto> EscalateAlertToCamlcoAsync(Guid alertId, EscalateTbmlAlertRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TbmlAlertDto>> GetActiveAlertsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TbmlAlertDto>> QueryAlertsAsync(string? customerCif = null, TbmlAlertStatus? status = null, TbmlSeverity? severity = null, CancellationToken cancellationToken = default);
    Task<TradeCustomerRiskAssessmentDto> CalculateCustomerRiskAsync(string customerCif, RecalculateCustomerRiskRequest request, CancellationToken cancellationToken = default);
}
