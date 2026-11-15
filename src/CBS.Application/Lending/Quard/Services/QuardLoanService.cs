// ARCHITECTURAL INTENT: Quard Financing Application Service Implementation
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.3 (Clauses 4.3.1 - 4.3.13)
// and Central Bank Guidelines for Islamic Banking.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CBS.Application.Common.Interfaces;
using CBS.Application.Lending.Quard.DTOs;
using CBS.Application.Shariah;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.Lending.Quard;
using CBS.Domain.Shariah;
using CBS.Domain.ValueObjects;

namespace CBS.Application.Lending.Quard.Services;

public class QuardLoanService : IQuardLoanService
{
    private readonly IQuardLoanRepository _repository;
    private readonly IShariahComplianceRepository _shariahComplianceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public QuardLoanService(
        IQuardLoanRepository repository,
        IShariahComplianceRepository shariahComplianceRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _shariahComplianceRepository = shariahComplianceRepository ?? throw new ArgumentNullException(nameof(shariahComplianceRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<QuardFacilityDto> BookFacilityAsync(BookQuardFacilityRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        QuardCollateralSecurity collateral = request.QuardType switch
        {
            QuardLoanType.QTDR => QuardCollateralSecurity.CreateTdrLien(
                request.LienDepositAccountNumber ?? "",
                request.LienDepositAmount ?? 0m,
                request.LienDepositMaturityDate ?? DateTime.UtcNow.AddYears(1),
                request.LienMarginPercentage ?? 90m),

            QuardLoanType.QHG => QuardCollateralSecurity.CreateRealEstateMortgage(
                request.PropertyAddress ?? "",
                request.MarketValue ?? 0m,
                request.ForcedSaleValue ?? 0m,
                request.ValuationDate ?? DateTime.UtcNow,
                request.SurveyorFirmName ?? "Govt Registered Valuer",
                request.DeedNumber ?? "DEED-001",
                request.KhatianNumber ?? "KH-001"),

            QuardLoanType.QPF => QuardCollateralSecurity.CreateProvidentFundLien(
                request.EmployerOrganizationName ?? "",
                request.ProvidentFundMembershipNumber ?? "",
                request.VestedPfBalance ?? 0m,
                request.PfLienConfirmationRef ?? "PF-CONF-001"),

            QuardLoanType.QBF => QuardCollateralSecurity.CreateBenevolentFundLien(
                request.BenevolentFundName ?? "",
                request.BenevolentMembershipNumber ?? "",
                request.EntitledBenefitAmount ?? 0m),

            QuardLoanType.QACA => QuardCollateralSecurity.CreateAlWadiahOverdraft(
                request.LinkedAlWadiahAccountNumber ?? "",
                request.OverdraftLimit ?? request.SanctionLimit),

            _ => throw new InvariantViolationException("UnsupportedQuardType", "BRPD 4.3.1", $"Unsupported Quard sub-type '{request.QuardType}'.")
        };

        var sequence = await _repository.GetNextSequenceForBranchAsync(request.BranchCode, ct);
        var productCode = request.QuardType switch
        {
            QuardLoanType.QTDR => "431",
            QuardLoanType.QHG => "432",
            QuardLoanType.QPF => "433",
            QuardLoanType.QBF => "434",
            QuardLoanType.QACA => "435",
            _ => "430"
        };

        var accountNumber = AccountNumber.Generate(request.BranchCode, productCode, sequence);

        var facility = new QuardLoanFacility(
            accountNumber,
            new CifNumber(request.Cif),
            request.BranchCode,
            request.QuardType,
            Money.Bdt(request.SanctionLimit),
            Money.Bdt(request.ActualAdministrativeFee),
            request.TenureMonths,
            request.SanctionDate,
            request.FirstInstallmentDate,
            request.RepaymentSourceAccountNumber,
            collateral,
            request.PurposeCode ?? "QUARD_GEN",
            request.MisSectorCode ?? "ISLAMIC_RETAIL");

        await _repository.AddAsync(facility, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapToDto(facility);
    }

    public async Task<QuardTrancheDto> DisburseTrancheAsync(string accountNumber, DisburseQuardTrancheRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByAccountNumberAsync(acc, ct)
            ?? throw new KeyNotFoundException($"Quard loan facility '{accountNumber}' not found.");

        var tranche = facility.DisburseTranche(
            Money.Bdt(request.Amount),
            request.DisbursementDate,
            request.DisbursedByUserId,
            request.DisbursedToAccountNumber,
            request.Remarks);

        await _repository.AddTrancheAsync(tranche, ct);
        await _repository.DeletePendingScheduleItemsAsync(acc, ct);
        await _repository.AddScheduleItemsAsync(facility.ScheduleItems, ct);
        await _repository.UpdateAsync(facility, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new QuardTrancheDto(
            tranche.Id,
            tranche.LoanAccountNumber.Value,
            tranche.TrancheNumber,
            tranche.Amount.Amount,
            tranche.DisbursedDate,
            tranche.DisbursedByUserId,
            tranche.DisbursedToAccountNumber,
            tranche.Remarks,
            tranche.CreatedAtUtc);
    }

    public async Task<QuardRepaymentResultDto> ExecuteStandingInstructionRepaymentAsync(
        string accountNumber,
        ExecuteQuardStandingInstructionRepaymentRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByAccountNumberAsync(acc, ct)
            ?? throw new KeyNotFoundException($"Quard loan facility '{accountNumber}' not found.");

        var (feePaid, taWidhPaid, principalPaid) = facility.ProcessStandingInstructionRepayment(
            Money.Bdt(request.Amount),
            request.PaymentDate);

        // If Ta'widh late payment compensation was collected, strictly credit to Shariah Charity Suspense
        if (taWidhPaid.Amount > 0)
        {
            var charityRecord = new ShariahTaWidhCharityFund(
                facility.Id.Value,
                facility.Cif.Value,
                taWidhPaid.Amount);
            await _shariahComplianceRepository.SaveTaWidhRecordAsync(charityRecord, ct);
        }

        await _repository.UpdateAsync(facility, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new QuardRepaymentResultDto(
            facility.Id.Value,
            request.Amount,
            feePaid.Amount,
            taWidhPaid.Amount,
            principalPaid.Amount,
            facility.OutstandingPrincipal.Amount,
            facility.Status.ToString());
    }

    public async Task<QuardPartSettlementResultDto> ProcessPartSettlementAsync(
        string accountNumber,
        ProcessQuardPartSettlementRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByAccountNumberAsync(acc, ct)
            ?? throw new KeyNotFoundException($"Quard loan facility '{accountNumber}' not found.");

        var record = facility.ProcessPartSettlement(
            Money.Bdt(request.Amount),
            request.Option,
            request.SettlementDate,
            request.ProcessedByUserId);

        await _repository.AddPartSettlementRecordAsync(record, ct);
        await _repository.DeletePendingScheduleItemsAsync(acc, ct);
        await _repository.AddScheduleItemsAsync(facility.ScheduleItems, ct);
        await _repository.UpdateAsync(facility, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new QuardPartSettlementResultDto(
            facility.Id.Value,
            request.Amount,
            request.Option.ToString(),
            facility.OutstandingPrincipal.Amount,
            facility.RemainingTenorMonths,
            facility.MonthlyInstallmentAmount.Amount);
    }

    public async Task<QuardEarlyRedemptionResultDto> EarlyRedemptionPayoffAsync(
        string accountNumber,
        EarlyRedemptionQuardPayoffRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByAccountNumberAsync(acc, ct)
            ?? throw new KeyNotFoundException($"Quard loan facility '{accountNumber}' not found.");

        var (principalPayoff, feePayoff, taWidhPayoff, penalty) = facility.EarlyRedemptionPayoff(
            request.PayoffDate,
            request.ProcessedByUserId);

        if (taWidhPayoff.Amount > 0)
        {
            var charityRecord = new ShariahTaWidhCharityFund(
                facility.Id.Value,
                facility.Cif.Value,
                taWidhPayoff.Amount);
            await _shariahComplianceRepository.SaveTaWidhRecordAsync(charityRecord, ct);
        }

        await _repository.UpdateAsync(facility, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new QuardEarlyRedemptionResultDto(
            facility.Id.Value,
            principalPayoff.Amount,
            feePayoff.Amount,
            taWidhPayoff.Amount,
            penalty.Amount,
            facility.Status.ToString());
    }

    public async Task<QuardArrearsEvaluationResultDto> EvaluateArrearsAndProvisioningAsync(
        string accountNumber,
        EvaluateQuardArrearsAndProvisioningRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByAccountNumberAsync(acc, ct)
            ?? throw new KeyNotFoundException($"Quard loan facility '{accountNumber}' not found.");

        facility.EvaluateArrearsAndProvisioning(request.EvaluationDate);
        await _repository.UpdateAsync(facility, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new QuardArrearsEvaluationResultDto(
            facility.Id.Value,
            facility.DaysPastDue,
            facility.ClassificationStatus.ToString(),
            facility.RequiredProvisionAmount.Amount,
            facility.AccruedTaWidhCharity.Amount,
            facility.Status.ToString());
    }

    public async Task<QuardFacilityDto> UpdateStaticDataAsync(
        string accountNumber,
        UpdateQuardStaticDataRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByAccountNumberAsync(acc, ct)
            ?? throw new KeyNotFoundException($"Quard loan facility '{accountNumber}' not found.");

        facility.AmendStaticData(request.PurposeCode, request.MisSectorCode);
        await _repository.UpdateAsync(facility, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return MapToDto(facility);
    }

    public async Task<QuardFacilityDto?> GetFacilityAsync(string accountNumber, CancellationToken ct = default)
    {
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByAccountNumberAsync(acc, ct);
        return facility is null ? null : MapToDto(facility);
    }

    public async Task<IReadOnlyList<QuardScheduleItemDto>> GetScheduleAsync(string accountNumber, CancellationToken ct = default)
    {
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByAccountNumberAsync(acc, ct)
            ?? throw new KeyNotFoundException($"Quard loan facility '{accountNumber}' not found.");

        return facility.ScheduleItems
            .OrderBy(s => s.InstallmentNumber)
            .Select(s => new QuardScheduleItemDto(
                s.Id,
                s.LoanAccountNumber.Value,
                s.InstallmentNumber,
                s.DueDate,
                s.OpeningPrincipal.Amount,
                s.PrincipalDue.Amount,
                s.FeeDue.Amount,
                s.TotalDue.Amount,
                s.PrincipalPaid.Amount,
                s.FeePaid.Amount,
                s.TotalPaid.Amount,
                s.ClosingPrincipal.Amount,
                s.Status.ToString(),
                s.PaidDate))
            .ToList();
    }

    private static QuardFacilityDto MapToDto(QuardLoanFacility facility)
    {
        var collateral = new QuardCollateralDto(
            facility.QuardType.ToString(),
            facility.CollateralSecurity.LienDepositAccountNumber,
            facility.CollateralSecurity.LienDepositAmount,
            facility.CollateralSecurity.LienDepositMaturityDate,
            facility.CollateralSecurity.LienMarginPercentage,
            facility.CollateralSecurity.PropertyAddress,
            facility.CollateralSecurity.MarketValue,
            facility.CollateralSecurity.ForcedSaleValue,
            facility.CollateralSecurity.ValuationDate,
            facility.CollateralSecurity.SurveyorFirmName,
            facility.CollateralSecurity.DeedNumber,
            facility.CollateralSecurity.KhatianNumber,
            facility.CollateralSecurity.EmployerOrganizationName,
            facility.CollateralSecurity.ProvidentFundMembershipNumber,
            facility.CollateralSecurity.VestedPfBalance,
            facility.CollateralSecurity.PfLienConfirmationRef,
            facility.CollateralSecurity.BenevolentFundName,
            facility.CollateralSecurity.BenevolentMembershipNumber,
            facility.CollateralSecurity.EntitledBenefitAmount,
            facility.CollateralSecurity.LinkedAlWadiahAccountNumber,
            facility.CollateralSecurity.OverdraftLimit);

        var tranches = facility.Tranches
            .OrderBy(t => t.TrancheNumber)
            .Select(t => new QuardTrancheDto(
                t.Id,
                t.LoanAccountNumber.Value,
                t.TrancheNumber,
                t.Amount.Amount,
                t.DisbursedDate,
                t.DisbursedByUserId,
                t.DisbursedToAccountNumber,
                t.Remarks,
                t.CreatedAtUtc))
            .ToList();

        var schedule = facility.ScheduleItems
            .OrderBy(s => s.InstallmentNumber)
            .Select(s => new QuardScheduleItemDto(
                s.Id,
                s.LoanAccountNumber.Value,
                s.InstallmentNumber,
                s.DueDate,
                s.OpeningPrincipal.Amount,
                s.PrincipalDue.Amount,
                s.FeeDue.Amount,
                s.TotalDue.Amount,
                s.PrincipalPaid.Amount,
                s.FeePaid.Amount,
                s.TotalPaid.Amount,
                s.ClosingPrincipal.Amount,
                s.Status.ToString(),
                s.PaidDate))
            .ToList();

        var partSettlements = facility.PartSettlementRecords
            .OrderBy(p => p.SettlementDate)
            .Select(p => new QuardPartSettlementRecordDto(
                p.Id,
                p.LoanAccountNumber.Value,
                p.SettlementAmount.Amount,
                p.Option.ToString(),
                p.SettlementDate,
                p.PreSettlementPrincipal.Amount,
                p.PostSettlementPrincipal.Amount,
                p.PreSettlementTenorMonths,
                p.PostSettlementTenorMonths,
                p.PreSettlementInstallment.Amount,
                p.PostSettlementInstallment.Amount,
                p.ProcessedByUserId,
                p.CreatedAtUtc))
            .ToList();

        return new QuardFacilityDto(
            facility.Id.Value,
            facility.Cif.Value,
            facility.BranchCode,
            facility.QuardType.ToString(),
            facility.Status.ToString(),
            facility.SanctionLimit.Amount,
            facility.DisbursedAmount.Amount,
            facility.OutstandingPrincipal.Amount,
            facility.InterestRate,
            facility.ProfitRate,
            facility.ActualAdministrativeFee.Amount,
            facility.PaidAdministrativeFee.Amount,
            facility.AccruedTaWidhCharity.Amount,
            facility.PaidTaWidhCharity.Amount,
            facility.TenureMonths,
            facility.RemainingTenorMonths,
            facility.MonthlyInstallmentAmount.Amount,
            facility.SanctionDate,
            facility.MaturityDate,
            facility.FirstInstallmentDate,
            facility.RepaymentSourceAccountNumber,
            facility.PurposeCode,
            facility.MisSectorCode,
            facility.DaysPastDue,
            facility.ClassificationStatus.ToString(),
            facility.RequiredProvisionAmount.Amount,
            collateral,
            tranches,
            schedule,
            partSettlements,
            facility.CreatedAtUtc,
            facility.ClosedAtUtc);
    }
}
