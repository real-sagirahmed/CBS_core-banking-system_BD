using CBS.Application.Treasury.DTOs;
using CBS.Domain.Treasury;

namespace CBS.Application.Common.Interfaces;

public interface ITreasuryDerivativeAndSsiRepository
{
    Task<TreasuryDerivativeAndRepoContract?> GetContractAsync(string contractReference, CancellationToken ct = default);
    Task AddContractAsync(TreasuryDerivativeAndRepoContract contract, CancellationToken ct = default);
    Task UpdateContractAsync(TreasuryDerivativeAndRepoContract contract, CancellationToken ct = default);
    Task<TreasuryCounterpartySsi?> GetSsiAsync(string counterpartyBankBic, string currency, CancellationToken ct = default);
    Task<IReadOnlyList<TreasuryCounterpartySsi>> GetSsisByBicAsync(string counterpartyBankBic, CancellationToken ct = default);
    Task AddSsiAsync(TreasuryCounterpartySsi ssi, CancellationToken ct = default);
    Task UpdateSsiAsync(TreasuryCounterpartySsi ssi, CancellationToken ct = default);
}

public interface ITreasuryDerivativeAndSsiService
{
    Task<TreasuryDerivativeAndRepoResponse> CreateRepoContractAsync(CreateRepoContractRequest request, CancellationToken ct = default);
    Task<TreasuryDerivativeAndRepoResponse> SettleRepoRepurchaseAsync(string contractReference, SettleRepoRequest request, CancellationToken ct = default);
    Task<TreasuryDerivativeAndRepoResponse> CreateDerivativeContractAsync(CreateDerivativeContractRequest request, CancellationToken ct = default);
    Task<TreasuryDerivativeAndRepoResponse> FixAndSettleDerivativeAsync(string contractReference, FixAndSettleDerivativeRequest request, CancellationToken ct = default);
    Task<TreasuryDerivativeAndRepoResponse?> GetContractAsync(string contractReference, CancellationToken ct = default);
    Task<CounterpartySsiDto> UpsertSsiAsync(UpsertCounterpartySsiRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CounterpartySsiDto>> GetSsisByBicAsync(string counterpartyBankBic, CancellationToken ct = default);
}
