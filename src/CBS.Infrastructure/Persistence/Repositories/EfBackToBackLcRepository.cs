using CBS.Application.TradeFinance;
using CBS.Domain.Enums;
using CBS.Domain.TradeFinance;
using Microsoft.EntityFrameworkCore;

namespace CBS.Infrastructure.Persistence.Repositories;

// ARCHITECTURAL INTENT:
// EF Core repository for Module 5.5 (Back-to-Back LC) and Standard Common Clause library.
public sealed class EfBackToBackLcRepository : IBackToBackLcRepository
{
    private readonly CbsDbContext _dbContext;

    public EfBackToBackLcRepository(CbsDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<BackToBackLc?> GetByNumberAsync(string b2bLcNumber, CancellationToken ct = default)
    {
        return await _dbContext.BackToBackLcs
            .FirstOrDefaultAsync(b => b.Id == b2bLcNumber.Trim().ToUpperInvariant(), ct);
    }

    public async Task<BackToBackLc?> GetByNumberWithDetailsAsync(string b2bLcNumber, CancellationToken ct = default)
    {
        return await _dbContext.BackToBackLcs
            .Include(b => b.DocumentReceipts)
            .Include(b => b.HistoryEntries)
            .FirstOrDefaultAsync(b => b.Id == b2bLcNumber.Trim().ToUpperInvariant(), ct);
    }

    public async Task<IReadOnlyList<BackToBackLc>> GetByMasterLcNumberAsync(string masterLcNumber, CancellationToken ct = default)
    {
        string normalized = masterLcNumber.Trim().ToUpperInvariant();
        return await _dbContext.BackToBackLcs
            .Include(b => b.DocumentReceipts)
            .Include(b => b.HistoryEntries)
            .Where(b => b.MasterLcNumber == normalized)
            .OrderByDescending(b => b.IssuedAtUtc)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<BackToBackLc>> GetOutstandingAsync(CancellationToken ct = default)
    {
        return await _dbContext.BackToBackLcs
            .Include(b => b.DocumentReceipts)
            .Include(b => b.HistoryEntries)
            .Where(b => b.Status != BackToBackLcStatus.Retired && b.Status != BackToBackLcStatus.Cancelled)
            .OrderByDescending(b => b.IssuedAtUtc)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<BackToBackLc>> GetAllWithDetailsAsync(CancellationToken ct = default)
    {
        return await _dbContext.BackToBackLcs
            .Include(b => b.DocumentReceipts)
            .Include(b => b.HistoryEntries)
            .OrderByDescending(b => b.IssuedAtUtc)
            .ToListAsync(ct);
    }

    public async Task AddAsync(BackToBackLc b2bLc, CancellationToken ct = default)
    {
        await _dbContext.BackToBackLcs.AddAsync(b2bLc, ct);
    }

    public Task UpdateAsync(BackToBackLc b2bLc, CancellationToken ct = default)
    {
        if (_dbContext.Entry(b2bLc).State == EntityState.Detached)
        {
            _dbContext.BackToBackLcs.Update(b2bLc);
        }
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<TradeCommonClause>> GetAllCommonClausesAsync(CancellationToken ct = default)
    {
        return await _dbContext.TradeCommonClauses
            .Where(c => c.IsActive)
            .OrderBy(c => c.ClauseCode)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<TradeCommonClause>> GetClausesByCodesAsync(IEnumerable<string> codes, CancellationToken ct = default)
    {
        var normalized = codes.Select(c => c.Trim().ToUpperInvariant()).ToHashSet();
        return await _dbContext.TradeCommonClauses
            .Where(c => c.IsActive && normalized.Contains(c.ClauseCode))
            .ToListAsync(ct);
    }

    public async Task AddCommonClauseAsync(TradeCommonClause clause, CancellationToken ct = default)
    {
        await _dbContext.TradeCommonClauses.AddAsync(clause, ct);
    }
}
