using CBS.Application.Common.Interfaces;
using CBS.Domain.Treasury;
using Microsoft.EntityFrameworkCore;

namespace CBS.Infrastructure.Persistence.Repositories;

public class EfTreasuryDerivativeAndSsiRepository : ITreasuryDerivativeAndSsiRepository
{
    private readonly CbsDbContext _dbContext;

    public EfTreasuryDerivativeAndSsiRepository(CbsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TreasuryDerivativeAndRepoContract?> GetContractAsync(string contractReference, CancellationToken ct = default)
    {
        string normalized = contractReference.Trim().ToUpperInvariant();
        return await _dbContext.TreasuryDerivativeAndRepoContracts
            .FirstOrDefaultAsync(c => c.Id == normalized, ct);
    }

    public async Task AddContractAsync(TreasuryDerivativeAndRepoContract contract, CancellationToken ct = default)
    {
        await _dbContext.TreasuryDerivativeAndRepoContracts.AddAsync(contract, ct);
    }

    public Task UpdateContractAsync(TreasuryDerivativeAndRepoContract contract, CancellationToken ct = default)
    {
        _dbContext.TreasuryDerivativeAndRepoContracts.Update(contract);
        return Task.CompletedTask;
    }

    public async Task<TreasuryCounterpartySsi?> GetSsiAsync(string counterpartyBankBic, string currency, CancellationToken ct = default)
    {
        string bic = counterpartyBankBic.Trim().ToUpperInvariant();
        string curr = currency.Trim().ToUpperInvariant();
        return await _dbContext.TreasuryCounterpartySsis
            .FirstOrDefaultAsync(s => s.CounterpartyBankBic == bic && s.Currency == curr, ct);
    }

    public async Task<IReadOnlyList<TreasuryCounterpartySsi>> GetSsisByBicAsync(string counterpartyBankBic, CancellationToken ct = default)
    {
        string bic = counterpartyBankBic.Trim().ToUpperInvariant();
        return await _dbContext.TreasuryCounterpartySsis
            .Where(s => s.CounterpartyBankBic == bic)
            .OrderBy(s => s.Currency)
            .ToListAsync(ct);
    }

    public async Task AddSsiAsync(TreasuryCounterpartySsi ssi, CancellationToken ct = default)
    {
        await _dbContext.TreasuryCounterpartySsis.AddAsync(ssi, ct);
    }

    public Task UpdateSsiAsync(TreasuryCounterpartySsi ssi, CancellationToken ct = default)
    {
        _dbContext.TreasuryCounterpartySsis.Update(ssi);
        return Task.CompletedTask;
    }
}
