using CBS.Application.ForeignRemittance.DTOs;

namespace CBS.Application.ForeignRemittance.Services;

// ARCHITECTURAL INTENT:
// Service contract for Module 5.3 (Foreign Remittance & CFRC Engine)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.3.1 through 5.3.5.
public interface ICfrcRemittanceService
{
    Task<CfrcRemittanceResponse> ReceiveInwardSwiftMt103Async(ReceiveInwardSwiftMt103Request request, CancellationToken ct = default);
    Task<CfrcRemittanceResponse> ReceiveInwardExchangeHouseAsync(ReceiveInwardExchangeHouseRequest request, CancellationToken ct = default);
    Task<CfrcRemittanceResponse> CreateOutwardSwiftMt103Async(CreateOutwardSwiftMt103Request request, CancellationToken ct = default);
    Task<CfrcRemittanceResponse> IssueForeignDemandDraftAsync(IssueForeignDemandDraftRequest request, CancellationToken ct = default);
    Task<CfrcRemittanceResponse> IssueLcyPayOrderAsync(IssueLcyPayOrderRequest request, CancellationToken ct = default);

    Task<CfrcRemittanceResponse> PerformSanctionScreeningAsync(string referenceNumber, PerformSanctionScreeningRequest request, CancellationToken ct = default);
    Task<CfrcRemittanceResponse> AuthorizeCfrcRemittanceAsync(string referenceNumber, AuthorizeCfrcRemittanceRequest request, CancellationToken ct = default);
    Task<CfrcRemittanceResponse> RejectCfrcRemittanceAsync(string referenceNumber, RejectCfrcRemittanceRequest request, CancellationToken ct = default);

    Task<CfrcRemittanceResponse?> GetByReferenceAsync(string referenceNumber, CancellationToken ct = default);
    Task<IReadOnlyList<CfrcRemittanceResponse>> GetPendingCfrcQueueAsync(string? branchCode = null, CancellationToken ct = default);

    Task<CfrcReconciliationBatchResponse> ExecuteCfrcEodReconciliationAsync(ExecuteCfrcEodReconciliationRequest request, CancellationToken ct = default);
    Task<CfrcReconciliationBatchResponse?> GetReconciliationBatchAsync(Guid batchId, CancellationToken ct = default);
}
