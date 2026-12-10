using CBS.Application.Common.Interfaces;
using CBS.Application.GeneralLedger.Services;
using CBS.Application.Treasury.DTOs;
using CBS.Domain.Treasury;
using CBS.Domain.ValueObjects;

namespace CBS.Application.Treasury.Services;

public sealed class TreasuryDerivativeAndSsiService : ITreasuryDerivativeAndSsiService
{
    private readonly ITreasuryDerivativeAndSsiRepository _repo;
    private readonly IGeneralLedgerService _glService;
    private readonly IUnitOfWork _unitOfWork;

    public TreasuryDerivativeAndSsiService(
        ITreasuryDerivativeAndSsiRepository repo,
        IGeneralLedgerService glService,
        IUnitOfWork unitOfWork)
    {
        _repo = repo;
        _glService = glService;
        _unitOfWork = unitOfWork;
    }

    public async Task<TreasuryDerivativeAndRepoResponse> CreateRepoContractAsync(CreateRepoContractRequest request, CancellationToken ct = default)
    {
        var principal = new Money(request.PrincipalAmount, Currency.FromCode(request.Currency));
        var contract = TreasuryDerivativeAndRepoContract.CreateRepo(
            request.ContractReference,
            request.IsReverseRepo,
            request.CounterpartyBankBic,
            request.CounterpartyName,
            principal,
            request.RepoRate,
            request.StartDate,
            request.RepurchaseDate,
            request.CollateralIsin,
            request.CollateralFaceValue,
            request.HaircutPercentage,
            request.CreatedByUserId,
            request.BranchCode);

        await _repo.AddContractAsync(contract, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapContract(contract);
    }

    public async Task<TreasuryDerivativeAndRepoResponse> SettleRepoRepurchaseAsync(string contractReference, SettleRepoRequest request, CancellationToken ct = default)
    {
        var contract = await _repo.GetContractAsync(contractReference, ct)
            ?? throw new KeyNotFoundException($"Repo contract '{contractReference}' not found.");

        contract.SettleRepurchase(request.SettledByUserId);
        var voucher = await _glService.PostTreasuryRepoOrDerivativeSettlementAsync(
            contract.BranchCode,
            contract.ContractReference,
            contract.ContractType,
            contract.NetSettlementAmount!.Amount,
            contract.NetSettlementAmount.Currency.Code,
            request.SettledByUserId,
            ct);

        await _repo.UpdateContractAsync(contract, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapContract(contract, voucher.VoucherNumber);
    }

    public async Task<TreasuryDerivativeAndRepoResponse> CreateDerivativeContractAsync(CreateDerivativeContractRequest request, CancellationToken ct = default)
    {
        var notional = new Money(request.NotionalPrincipal, Currency.FromCode(request.Currency));
        var contract = TreasuryDerivativeAndRepoContract.CreateDerivative(
            request.ContractReference,
            request.ContractType,
            request.Direction,
            request.CounterpartyBankBic,
            request.CounterpartyName,
            notional,
            request.FixedRate,
            request.FloatingBenchmark,
            request.DayCountBase,
            request.StartDate,
            request.MaturityDate,
            request.CreatedByUserId,
            request.BranchCode);

        await _repo.AddContractAsync(contract, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapContract(contract);
    }

    public async Task<TreasuryDerivativeAndRepoResponse> FixAndSettleDerivativeAsync(string contractReference, FixAndSettleDerivativeRequest request, CancellationToken ct = default)
    {
        var contract = await _repo.GetContractAsync(contractReference, ct)
            ?? throw new KeyNotFoundException($"Derivative contract '{contractReference}' not found.");

        contract.FixRateAndSettleDifferential(request.FixingRate, request.PeriodDays, request.SettledByUserId);
        string? voucherNumber = null;

        if (contract.NetSettlementAmount!.Amount > 0m)
        {
            var voucher = await _glService.PostTreasuryRepoOrDerivativeSettlementAsync(
                contract.BranchCode,
                contract.ContractReference,
                contract.ContractType,
                contract.NetSettlementAmount.Amount,
                contract.NetSettlementAmount.Currency.Code,
                request.SettledByUserId,
                ct);
            voucherNumber = voucher.VoucherNumber;
        }

        await _repo.UpdateContractAsync(contract, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapContract(contract, voucherNumber);
    }

    public async Task<TreasuryDerivativeAndRepoResponse?> GetContractAsync(string contractReference, CancellationToken ct = default)
    {
        var contract = await _repo.GetContractAsync(contractReference, ct);
        return contract is null ? null : MapContract(contract);
    }

    public async Task<CounterpartySsiDto> UpsertSsiAsync(UpsertCounterpartySsiRequest request, CancellationToken ct = default)
    {
        var existing = await _repo.GetSsiAsync(request.CounterpartyBankBic, request.Currency, ct);
        TreasuryCounterpartySsi ssi;
        if (existing is null)
        {
            ssi = new TreasuryCounterpartySsi(
                Guid.NewGuid(),
                request.CounterpartyBankBic,
                request.Currency,
                request.CorrespondentBic,
                request.NostroAccountNumber,
                request.RoutingInfo,
                request.IsDefault,
                request.ApprovedByUserId);
            await _repo.AddSsiAsync(ssi, ct);
        }
        else
        {
            existing.UpdateInstruction(
                request.CorrespondentBic,
                request.NostroAccountNumber,
                request.RoutingInfo,
                request.IsDefault,
                request.ApprovedByUserId);
            ssi = existing;
            await _repo.UpdateSsiAsync(ssi, ct);
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return MapSsi(ssi);
    }

    public async Task<IReadOnlyList<CounterpartySsiDto>> GetSsisByBicAsync(string counterpartyBankBic, CancellationToken ct = default)
    {
        var list = await _repo.GetSsisByBicAsync(counterpartyBankBic, ct);
        return list.Select(MapSsi).ToList();
    }

    private static TreasuryDerivativeAndRepoResponse MapContract(TreasuryDerivativeAndRepoContract c, string? voucherNumber = null) => new(
        c.ContractReference,
        c.ContractType.ToString(),
        c.Direction.ToString(),
        c.CounterpartyBankBic,
        c.CounterpartyName,
        c.NotionalOrPrincipal.Amount,
        c.NotionalOrPrincipal.Currency.Code,
        c.FixedOrRepoRate,
        c.FloatingBenchmark,
        c.FixedBenchmarkRate,
        c.DayCountBase,
        c.StartDate,
        c.MaturityDate,
        c.CollateralIsin,
        c.CollateralFaceValue,
        c.HaircutPercentage,
        c.RepurchaseAmount?.Amount,
        c.NetSettlementAmount?.Amount,
        c.SettlementDirection,
        c.Status.ToString(),
        voucherNumber);

    private static CounterpartySsiDto MapSsi(TreasuryCounterpartySsi s) => new(
        s.Id,
        s.CounterpartyBankBic,
        s.Currency,
        s.CorrespondentBic,
        s.NostroAccountNumber,
        s.RoutingInfo,
        s.IsDefault,
        s.IsActive,
        s.ApprovedByUserId,
        s.UpdatedAtUtc);
}
