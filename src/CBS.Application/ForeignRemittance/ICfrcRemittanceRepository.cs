using CBS.Domain.ForeignRemittance;

namespace CBS.Application.ForeignRemittance;

// ARCHITECTURAL INTENT:
// Repository interface for Module 5.3 (Foreign Remittance & CFRC Engine)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.3.1 through 5.3.5.
public interface ICfrcRemittanceRepository
{
    Task<CfrcRemittanceTransaction?> GetByReferenceAsync(string referenceNumber, CancellationToken ct = default);
    Task<IReadOnlyList<CfrcRemittanceTransaction>> GetPendingCfrcQueueAsync(string? branchCode = null, CancellationToken ct = default);
    Task AddRemittanceAsync(CfrcRemittanceTransaction remittance, CancellationToken ct = default);
    Task UpdateRemittanceAsync(CfrcRemittanceTransaction remittance, CancellationToken ct = default);

    Task<CfrcReconciliationBatch?> GetReconciliationBatchAsync(Guid batchId, CancellationToken ct = default);
    Task<CfrcReconciliationBatch?> GetReconciliationBatchByDateAsync(DateOnly date, string nostroAccountCode, CancellationToken ct = default);
    Task AddReconciliationBatchAsync(CfrcReconciliationBatch batch, CancellationToken ct = default);
    Task UpdateReconciliationBatchAsync(CfrcReconciliationBatch batch, CancellationToken ct = default);

    Task<IReadOnlyList<CfrcRemittanceTransaction>> GetExecutedRemittancesForEodAsync(DateOnly date, string nostroAccountCode, CancellationToken ct = default);
}
