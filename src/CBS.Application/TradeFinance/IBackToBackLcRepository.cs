using CBS.Domain.TradeFinance;

namespace CBS.Application.TradeFinance;

// ARCHITECTURAL INTENT:
// Persistence contract for Module 5.5 (Back-to-Back LC) and Standard Common Clause library
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clause 5.5.1.
public interface IBackToBackLcRepository
{
    Task<BackToBackLc?> GetByNumberAsync(string b2bLcNumber, CancellationToken ct = default);
    Task<BackToBackLc?> GetByNumberWithDetailsAsync(string b2bLcNumber, CancellationToken ct = default);
    Task<IReadOnlyList<BackToBackLc>> GetByMasterLcNumberAsync(string masterLcNumber, CancellationToken ct = default);
    Task<IReadOnlyList<BackToBackLc>> GetOutstandingAsync(CancellationToken ct = default);
    Task<IReadOnlyList<BackToBackLc>> GetAllWithDetailsAsync(CancellationToken ct = default);
    Task AddAsync(BackToBackLc b2bLc, CancellationToken ct = default);
    Task UpdateAsync(BackToBackLc b2bLc, CancellationToken ct = default);

    Task<IReadOnlyList<TradeCommonClause>> GetAllCommonClausesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<TradeCommonClause>> GetClausesByCodesAsync(IEnumerable<string> codes, CancellationToken ct = default);
    Task AddCommonClauseAsync(TradeCommonClause clause, CancellationToken ct = default);
}
