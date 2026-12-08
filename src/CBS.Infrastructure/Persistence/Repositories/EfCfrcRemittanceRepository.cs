using CBS.Application.ForeignRemittance;
using CBS.Domain.Enums;
using CBS.Domain.ForeignRemittance;
using Microsoft.EntityFrameworkCore;

namespace CBS.Infrastructure.Persistence.Repositories;

// ARCHITECTURAL INTENT:
// EF Core repository implementation for Module 5.3 (Foreign Remittance & CFRC Engine)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.3.1 through 5.3.5.
public sealed class EfCfrcRemittanceRepository : ICfrcRemittanceRepository
{
    private readonly CbsDbContext _dbContext;

    public EfCfrcRemittanceRepository(CbsDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<CfrcRemittanceTransaction?> GetByReferenceAsync(string referenceNumber, CancellationToken ct = default)
    {
        return await _dbContext.CfrcRemittanceTransactions
            .FirstOrDefaultAsync(r => r.Id == referenceNumber.Trim().ToUpperInvariant(), ct);
    }

    public async Task<IReadOnlyList<CfrcRemittanceTransaction>> GetPendingCfrcQueueAsync(string? branchCode = null, CancellationToken ct = default)
    {
        var query = _dbContext.CfrcRemittanceTransactions
            .Where(r => r.Status == CfrcRemittanceStatus.ReceivedAtCfrc || r.Status == CfrcRemittanceStatus.PendingApproval);

        if (!string.IsNullOrWhiteSpace(branchCode))
        {
            query = query.Where(r => r.BranchCode == branchCode.Trim());
        }

        return await query.OrderByDescending(r => r.Id).ToListAsync(ct);
    }

    public async Task AddRemittanceAsync(CfrcRemittanceTransaction remittance, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(remittance);
        await _dbContext.CfrcRemittanceTransactions.AddAsync(remittance, ct);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateRemittanceAsync(CfrcRemittanceTransaction remittance, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(remittance);
        _dbContext.CfrcRemittanceTransactions.Update(remittance);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<CfrcReconciliationBatch?> GetReconciliationBatchAsync(Guid batchId, CancellationToken ct = default)
    {
        return await _dbContext.CfrcReconciliationBatches
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.Id == batchId, ct);
    }

    public async Task<CfrcReconciliationBatch?> GetReconciliationBatchByDateAsync(DateOnly date, string nostroAccountCode, CancellationToken ct = default)
    {
        return await _dbContext.CfrcReconciliationBatches
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.BatchDate == date && b.NostroAccountCode == nostroAccountCode.Trim().ToUpperInvariant(), ct);
    }

    public async Task AddReconciliationBatchAsync(CfrcReconciliationBatch batch, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(batch);
        await _dbContext.CfrcReconciliationBatches.AddAsync(batch, ct);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateReconciliationBatchAsync(CfrcReconciliationBatch batch, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(batch);
        _dbContext.CfrcReconciliationBatches.Update(batch);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<CfrcRemittanceTransaction>> GetExecutedRemittancesForEodAsync(DateOnly date, string nostroAccountCode, CancellationToken ct = default)
    {
        string normalizedNostro = nostroAccountCode.Trim().ToUpperInvariant();

        // In-memory filter date to ensure provider compatibility (SQLite/SQL Server)
        var remittances = await _dbContext.CfrcRemittanceTransactions
            .Where(r => r.NostroAccountCode == normalizedNostro && r.SettledAtUtc != null)
            .ToListAsync(ct);

        return remittances
            .Where(r => DateOnly.FromDateTime(r.SettledAtUtc!.Value) == date)
            .OrderBy(r => r.Id)
            .ToList();
    }
}
