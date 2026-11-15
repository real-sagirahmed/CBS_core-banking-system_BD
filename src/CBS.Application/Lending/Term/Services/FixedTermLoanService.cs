// ARCHITECTURAL INTENT: Fixed Term Loan Application Service Implementation
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.2.
// Orchestrates term loan proposal creation, CAD documentation checklist vetting,
// multi-schedule amortization generation (EMI, Equated Principal, Bullet, Balloon),
// phased tranche disbursements, 5-tier repayment waterfall, part-settlement, repricing, and payoff.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CBS.Application.Common.Interfaces;
using CBS.Application.Lending.Term.DTOs;
using CBS.Domain.Enums;
using CBS.Domain.Lending.Term;
using CBS.Domain.ValueObjects;

namespace CBS.Application.Lending.Term.Services;

public class FixedTermLoanService : IFixedTermLoanService
{
    private readonly IFixedTermLoanRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public FixedTermLoanService(
        IFixedTermLoanRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<FixedTermLoanResponseDto> CreateProposalAsync(
        CreateTermLoanProposalRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!Enum.TryParse<MoratoriumInterestTreatment>(request.MoratoriumTreatment, true, out var moratoriumTreatment))
        {
            moratoriumTreatment = MoratoriumInterestTreatment.CapitalizeIntoPrincipal;
        }

        if (!Enum.TryParse<AmortizationScheduleType>(request.AmortizationType, true, out var amortizationType))
        {
            amortizationType = AmortizationScheduleType.EquatedMonthlyInstallment;
        }

        // Sanitize branch SOL to ensure exactly 4 numeric digits for AccountNumber.Generate
        var digitsOnly = new string(request.BranchCode.Where(char.IsDigit).ToArray());
        var branchSol = digitsOnly.Length switch
        {
            0 => "0101",
            < 4 => digitsOnly.PadLeft(4, '0'),
            _ => digitsOnly[..4]
        };

        var accNum = AccountNumber.Generate(branchSol, "301", Random.Shared.Next(10000, 99999));
        var cif = new CifNumber(request.CifNumber);

        DateOnly sanctionDate = DateOnly.TryParse(request.SanctionDate, out var sDate) ? sDate : DateOnly.FromDateTime(DateTime.UtcNow);
        DateOnly firstDueDate = DateOnly.TryParse(request.FirstInstallmentDueDate, out var fDate) ? fDate : sanctionDate.AddMonths(1);

        var facility = new FixedTermLoanFacility(
            accountNumber: accNum,
            cif: cif,
            branchCode: request.BranchCode,
            purposeCode: request.PurposeCode,
            sanctionLimit: Money.Bdt(request.SanctionLimit),
            annualInterestRate: request.AnnualInterestRate,
            minInterestRate: request.MinInterestRate,
            maxInterestRate: request.MaxInterestRate,
            penalInterestRate: request.PenalInterestRate,
            tenureMonths: request.TenureMonths,
            moratoriumMonths: request.MoratoriumMonths,
            moratoriumTreatment: moratoriumTreatment,
            amortizationType: amortizationType,
            balloonAmount: request.BalloonAmount,
            sanctionAdviceReference: request.SanctionAdviceReference,
            sanctionDate: sanctionDate,
            firstInstallmentDueDate: firstDueDate,
            repaymentCsaAccountNumber: request.RepaymentCsaAccountNumber,
            sanctionApprovedByUserId: request.SanctionApprovedByUserId);

        await _repository.AddAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(facility);
    }

    public async Task<FixedTermLoanResponseDto> SubmitCadChecklistAsync(
        string accountNumber,
        SubmitCadChecklistRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByIdWithDetailsAsync(acc, cancellationToken)
            ?? throw new KeyNotFoundException($"Fixed term loan facility '{accountNumber}' not found.");

        DateOnly? valuationDate = null;
        if (!string.IsNullOrWhiteSpace(request.ValuationDate) && DateOnly.TryParse(request.ValuationDate, out var vd))
        {
            valuationDate = vd;
        }

        var checklist = new CadDisbursementChecklist(
            Guid.NewGuid(),
            acc,
            hasValidTradeLicense: request.HasValidTradeLicense,
            hasAuditedBalanceSheet: request.HasAuditedBalanceSheet,
            hasTaxClearanceCertificate: request.HasTaxClearanceCertificate,
            hasLegalVettingReport: request.HasLegalVettingReport,
            hasStatementOfAffairsCashFlow: request.HasStatementOfAffairsCashFlow,
            hasCibClearance: request.HasCibClearance,
            authenticatedCollateralFsv: Money.Bdt(request.AuthenticatedCollateralFsv),
            valuationSurveyorCompany: request.ValuationSurveyorCompany,
            valuationDate: valuationDate);

        checklist.Approve(request.CadOfficerUserId, request.Remarks);
        facility.AttachAndApproveCadChecklist(checklist);

        await _repository.AddCadChecklistAsync(checklist, cancellationToken);
        await _repository.UpdateAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(facility);
    }

    public async Task<FixedTermLoanResponseDto> DisburseTrancheAsync(
        string accountNumber,
        DisburseTrancheRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByIdWithDetailsAsync(acc, cancellationToken)
            ?? throw new KeyNotFoundException($"Fixed term loan facility '{accountNumber}' not found.");

        DateOnly disbDate = DateOnly.TryParse(request.DisbursedDate, out var dDate) ? dDate : DateOnly.FromDateTime(DateTime.UtcNow);

        facility.DisburseTranche(
            Money.Bdt(request.Amount),
            request.BranchDisbursingUserId,
            disbDate,
            request.Remarks);

        var latestTranche = facility.Tranches.Last();
        await _repository.AddTranchesAsync(new[] { latestTranche }, cancellationToken);

        if (facility.Tranches.Count == 1)
        {
            await _repository.AddScheduleItemsAsync(facility.ScheduleItems, cancellationToken);
        }
        else
        {
            await _repository.DeletePendingScheduleItemsAsync(acc, cancellationToken);
            var pendingItems = facility.ScheduleItems.Where(s => s.Status == ScheduleItemStatus.Pending).ToList();
            await _repository.AddScheduleItemsAsync(pendingItems, cancellationToken);
        }

        await _repository.UpdateAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(facility);
    }

    public async Task<IReadOnlyList<RepaymentScheduleItemDto>> GetScheduleAsync(
        string accountNumber,
        CancellationToken cancellationToken = default)
    {
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByIdWithDetailsAsync(acc, cancellationToken)
            ?? throw new KeyNotFoundException($"Fixed term loan facility '{accountNumber}' not found.");

        return facility.ScheduleItems.OrderBy(s => s.InstallmentNumber).Select(MapScheduleItemToDto).ToList();
    }

    public async Task<RepaymentBreakdownDto> CollectInstallmentAsync(
        string accountNumber,
        CollectTermLoanInstallmentRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByIdWithDetailsAsync(acc, cancellationToken)
            ?? throw new KeyNotFoundException($"Fixed term loan facility '{accountNumber}' not found.");

        var breakdown = facility.ProcessRepaymentWaterfall(Money.Bdt(request.Amount), DateTime.UtcNow);

        await _repository.UpdateAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RepaymentBreakdownDto(
            AllocatedCharges: breakdown.AllocatedCharges.Amount,
            AllocatedPenalInterest: breakdown.AllocatedPenalInterest.Amount,
            AllocatedOverdueInterest: breakdown.AllocatedOverdueInterest.Amount,
            AllocatedRegularInterest: breakdown.AllocatedRegularInterest.Amount,
            AllocatedPrincipal: breakdown.AllocatedPrincipal.Amount,
            TotalPaymentAmount: breakdown.TotalPaid.Amount,
            UnallocatedSurplus: breakdown.UnallocatedSurplus.Amount);
    }

    public async Task<PartSettlementResponseDto> ProcessPartSettlementAsync(
        string accountNumber,
        PartSettlementRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByIdWithDetailsAsync(acc, cancellationToken)
            ?? throw new KeyNotFoundException($"Fixed term loan facility '{accountNumber}' not found.");

        if (!Enum.TryParse<PartSettlementStrategy>(request.Strategy, true, out var strategy))
        {
            strategy = PartSettlementStrategy.ReduceTenorKeepEmi;
        }

        DateOnly settlementDate = DateOnly.TryParse(request.SettlementDate, out var sDate) ? sDate : DateOnly.FromDateTime(DateTime.UtcNow);

        facility.ProcessPartSettlement(
            Money.Bdt(request.PrepaymentAmount),
            strategy,
            Money.Bdt(request.PrepaymentFee),
            request.ProcessedByUserId,
            settlementDate);

        var latestRecord = facility.PartSettlementRecords.Last();
        await _repository.AddPartSettlementRecordAsync(latestRecord, cancellationToken);
        await _repository.DeletePendingScheduleItemsAsync(acc, cancellationToken);
        var pendingItems = facility.ScheduleItems.Where(s => s.Status == ScheduleItemStatus.Pending).ToList();
        await _repository.AddScheduleItemsAsync(pendingItems, cancellationToken);

        await _repository.UpdateAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new PartSettlementResponseDto(
            Id: latestRecord.Id,
            SettlementDate: latestRecord.SettlementDate.ToString("yyyy-MM-dd"),
            PrepaymentAmount: latestRecord.PrepaymentAmount.Amount,
            PrepaymentFee: latestRecord.PrepaymentFee.Amount,
            Strategy: latestRecord.Strategy.ToString(),
            PreviousEmi: latestRecord.PreviousEmi.Amount,
            NewEmi: latestRecord.NewEmi.Amount,
            PreviousRemainingTenor: latestRecord.PreviousRemainingTenor,
            NewRemainingTenor: latestRecord.NewRemainingTenor,
            PreviousMaturityDate: latestRecord.PreviousMaturityDate.ToString("yyyy-MM-dd"),
            NewMaturityDate: latestRecord.NewMaturityDate.ToString("yyyy-MM-dd"),
            ProcessedByUserId: latestRecord.ProcessedByUserId);
    }

    public async Task<FixedTermLoanResponseDto> RepriceLoanAsync(
        string accountNumber,
        RepriceLoanRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByIdWithDetailsAsync(acc, cancellationToken)
            ?? throw new KeyNotFoundException($"Fixed term loan facility '{accountNumber}' not found.");

        DateOnly effectiveDate = DateOnly.TryParse(request.EffectiveDate, out var effDate) ? effDate : DateOnly.FromDateTime(DateTime.UtcNow);

        facility.RepriceInterestRate(
            request.NewInterestRate,
            request.BenchmarkSpreadReference,
            request.ApprovedByUserId,
            effectiveDate);

        var latestRecord = facility.RepricingRecords.Last();
        await _repository.AddRepricingRecordAsync(latestRecord, cancellationToken);
        await _repository.DeletePendingScheduleItemsAsync(acc, cancellationToken);
        var pendingItems = facility.ScheduleItems.Where(s => s.Status == ScheduleItemStatus.Pending).ToList();
        await _repository.AddScheduleItemsAsync(pendingItems, cancellationToken);

        await _repository.UpdateAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(facility);
    }

    public async Task<PayoffResponseDto> PayoffLoanAsync(
        string accountNumber,
        string payoffByUserId,
        CancellationToken cancellationToken = default)
    {
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByIdWithDetailsAsync(acc, cancellationToken)
            ?? throw new KeyNotFoundException($"Fixed term loan facility '{accountNumber}' not found.");

        decimal totalPayoffAmount = facility.OutstandingPrincipal.Amount +
                                   facility.RegularAccruedInterest.Amount +
                                   facility.OverdueInterest.Amount +
                                   facility.PenalInterest.Amount +
                                   facility.AccruedCharges.Amount;

        if (totalPayoffAmount > 0)
        {
            facility.ProcessRepaymentWaterfall(Money.Bdt(totalPayoffAmount), DateTime.UtcNow);
        }

        await _repository.UpdateAsync(facility, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        string payoffRef = $"PAYOFF-{accountNumber}-{DateTime.UtcNow:yyyyMMddHHmmss}";

        return new PayoffResponseDto(
            AccountNumber: accountNumber,
            TotalAmountPaid: totalPayoffAmount,
            PayoffConfirmationReference: payoffRef,
            Status: facility.Status.ToString(),
            ClosedAtUtc: DateTime.UtcNow);
    }

    public async Task<FixedTermLoanResponseDto> GetFacilityDetailsAsync(
        string accountNumber,
        CancellationToken cancellationToken = default)
    {
        var acc = AccountNumber.From(accountNumber);
        var facility = await _repository.GetByIdWithDetailsAsync(acc, cancellationToken)
            ?? throw new KeyNotFoundException($"Fixed term loan facility '{accountNumber}' not found.");

        return MapToDto(facility);
    }

    private static FixedTermLoanResponseDto MapToDto(FixedTermLoanFacility facility)
    {
        var scheduleDtos = facility.ScheduleItems.OrderBy(s => s.InstallmentNumber).Select(MapScheduleItemToDto).ToList();
        var trancheDtos = facility.Tranches.OrderBy(t => t.TrancheNumber).Select(t => new TermLoanTrancheDto(
            Id: t.Id,
            TrancheNumber: t.TrancheNumber,
            Amount: t.Amount.Amount,
            DisbursedDate: t.DisbursedDate.ToString("yyyy-MM-dd"),
            DisbursedByUserId: t.DisbursedByUserId,
            Remarks: t.Remarks,
            CreatedAtUtc: t.CreatedAtUtc)).ToList();

        return new FixedTermLoanResponseDto(
            AccountNumber: facility.Id.Value,
            CifNumber: facility.Cif.Value,
            BranchCode: facility.BranchCode,
            PurposeCode: facility.PurposeCode,
            SanctionLimit: facility.SanctionLimit.Amount,
            DisbursedAmount: facility.DisbursedAmount.Amount,
            OutstandingPrincipal: facility.OutstandingPrincipal.Amount,
            RegularAccruedInterest: facility.RegularAccruedInterest.Amount,
            OverdueInterest: facility.OverdueInterest.Amount,
            PenalInterest: facility.PenalInterest.Amount,
            AccruedCharges: facility.AccruedCharges.Amount,
            InterestSuspense: facility.InterestSuspense.Amount,
            AnnualInterestRate: facility.AnnualInterestRate,
            MinInterestRate: facility.MinInterestRate,
            MaxInterestRate: facility.MaxInterestRate,
            TenureMonths: facility.TenureMonths,
            MoratoriumMonths: facility.MoratoriumMonths,
            MoratoriumTreatment: facility.MoratoriumTreatment.ToString(),
            AmortizationType: facility.AmortizationType.ToString(),
            BalloonAmount: facility.BalloonAmount,
            SanctionAdviceReference: facility.SanctionAdviceReference,
            SanctionDate: facility.SanctionDate.ToString("yyyy-MM-dd"),
            FirstInstallmentDueDate: facility.FirstInstallmentDueDate.ToString("yyyy-MM-dd"),
            MaturityDate: facility.MaturityDate.ToString("yyyy-MM-dd"),
            RepaymentCsaAccountNumber: facility.RepaymentCsaAccountNumber,
            Status: facility.Status.ToString(),
            Classification: facility.Classification.ToString(),
            DaysPastDue: facility.DaysPastDue,
            EligibleCollateralFsv: facility.EligibleCollateralFsv.Amount,
            IsCadVetted: facility.CadChecklist != null && facility.CadChecklist.IsApproved,
            CadOfficerUserId: facility.CadChecklist?.CadOfficerUserId,
            TotalTranches: facility.Tranches.Count,
            TotalScheduleInstallments: facility.ScheduleItems.Count,
            Schedule: scheduleDtos,
            Tranches: trancheDtos);
    }

    private static RepaymentScheduleItemDto MapScheduleItemToDto(RepaymentScheduleItem item)
    {
        return new RepaymentScheduleItemDto(
            Id: item.Id,
            InstallmentNumber: item.InstallmentNumber,
            DueDate: item.DueDate.ToString("yyyy-MM-dd"),
            OpeningPrincipal: item.OpeningPrincipal.Amount,
            PrincipalDue: item.PrincipalDue.Amount,
            InterestDue: item.InterestDue.Amount,
            TotalInstallmentDue: item.TotalInstallmentDue.Amount,
            ClosingPrincipal: item.ClosingPrincipal.Amount,
            PaidPrincipal: item.PaidPrincipal.Amount,
            PaidInterest: item.PaidInterest.Amount,
            Status: item.Status.ToString(),
            PaidAtUtc: item.PaidAtUtc);
    }
}
