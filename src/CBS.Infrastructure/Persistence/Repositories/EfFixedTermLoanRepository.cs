// ARCHITECTURAL INTENT: EF Core Repository implementation for FixedTermLoanFacility aggregate
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.2.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CBS.Application.Common.Interfaces;
using CBS.Domain.Enums;
using CBS.Domain.Lending.Term;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CBS.Infrastructure.Persistence.Repositories;

public class EfFixedTermLoanRepository : IFixedTermLoanRepository
{
    private readonly CbsDbContext _dbContext;

    public EfFixedTermLoanRepository(CbsDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<FixedTermLoanFacility?> GetByIdAsync(
        AccountNumber accountNumber,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.FixedTermLoanFacilities
            .FirstOrDefaultAsync(f => f.Id == accountNumber, cancellationToken);
    }

    public async Task<FixedTermLoanFacility?> GetByIdWithDetailsAsync(
        AccountNumber accountNumber,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.FixedTermLoanFacilities
            .Include(f => f.CadChecklist)
            .Include(f => f.ScheduleItems)
            .Include(f => f.Tranches)
            .Include(f => f.PartSettlementRecords)
            .Include(f => f.RepricingRecords)
            .FirstOrDefaultAsync(f => f.Id == accountNumber, cancellationToken);
    }

    public async Task AddAsync(
        FixedTermLoanFacility facility,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.FixedTermLoanFacilities.AddAsync(facility, cancellationToken);
    }

    public Task UpdateAsync(
        FixedTermLoanFacility facility,
        CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(facility).State == EntityState.Detached)
        {
            _dbContext.FixedTermLoanFacilities.Update(facility);
        }
        return Task.CompletedTask;
    }

    public async Task AddCadChecklistAsync(
        CadDisbursementChecklist checklist,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.CadDisbursementChecklists.AddAsync(checklist, cancellationToken);
    }

    public async Task AddTranchesAsync(
        IEnumerable<TermLoanTranche> tranches,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.TermLoanTranches.AddRangeAsync(tranches, cancellationToken);
    }

    public async Task AddScheduleItemsAsync(
        IEnumerable<RepaymentScheduleItem> items,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.TermLoanRepaymentSchedules.AddRangeAsync(items, cancellationToken);
    }

    public async Task DeletePendingScheduleItemsAsync(
        AccountNumber accountNumber,
        CancellationToken cancellationToken = default)
    {
        var pending = await _dbContext.TermLoanRepaymentSchedules
            .Where(s => s.LoanAccountNumber == accountNumber && s.Status == ScheduleItemStatus.Pending)
            .ToListAsync(cancellationToken);
        _dbContext.TermLoanRepaymentSchedules.RemoveRange(pending);
    }

    public async Task AddPartSettlementRecordAsync(
        TermLoanPartSettlementRecord record,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.TermLoanPartSettlementRecords.AddAsync(record, cancellationToken);
    }

    public async Task AddRepricingRecordAsync(
        TermLoanRepricingRecord record,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.TermLoanRepricingRecords.AddAsync(record, cancellationToken);
    }

    public async Task<IReadOnlyList<FixedTermLoanFacility>> GetActiveFacilitiesByBranchAsync(
        string branchCode,
        CancellationToken cancellationToken = default)
    {
        var branch = branchCode.Trim();
        return await _dbContext.FixedTermLoanFacilities
            .Where(f => f.BranchCode == branch && f.Status != FixedTermLoanStatus.ClosedPayoff)
            .OrderBy(f => f.MaturityDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RepaymentScheduleItem>> GetDueScheduleItemsByDateAsync(
        DateOnly asOfDate,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.TermLoanRepaymentSchedules
            .Where(s => s.DueDate <= asOfDate && s.Status != ScheduleItemStatus.Paid)
            .OrderBy(s => s.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FixedTermLoanFacility>> GetFacilitiesPendingCadVettingAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.FixedTermLoanFacilities
            .Where(f => f.Status == FixedTermLoanStatus.PendingCadVetting)
            .OrderBy(f => f.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }
}
