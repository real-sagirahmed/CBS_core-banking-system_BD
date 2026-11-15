// ARCHITECTURAL INTENT: EF Core Repository implementation for QuardLoanFacility aggregate
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.3 (Clauses 4.3.1 - 4.3.13)
// and Central Bank Guidelines for Islamic Banking.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CBS.Application.Lending.Quard;
using CBS.Domain.Enums;
using CBS.Domain.Lending.Quard;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CBS.Infrastructure.Persistence.Repositories;

public class EfQuardLoanRepository : IQuardLoanRepository
{
    private readonly CbsDbContext _dbContext;

    public EfQuardLoanRepository(CbsDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<QuardLoanFacility?> GetByAccountNumberAsync(
        AccountNumber accountNumber,
        CancellationToken ct = default)
    {
        return await _dbContext.QuardLoanFacilities
            .Include(f => f.Tranches)
            .Include(f => f.ScheduleItems)
            .Include(f => f.PartSettlementRecords)
            .FirstOrDefaultAsync(f => f.Id == accountNumber, ct);
    }

    public async Task<IReadOnlyList<QuardLoanFacility>> GetByCifAsync(
        CifNumber cif,
        CancellationToken ct = default)
    {
        return await _dbContext.QuardLoanFacilities
            .Include(f => f.Tranches)
            .Include(f => f.ScheduleItems)
            .Include(f => f.PartSettlementRecords)
            .Where(f => f.Cif == cif)
            .OrderByDescending(f => f.CreatedAtUtc)
            .ToListAsync(ct);
    }

    public async Task AddAsync(
        QuardLoanFacility facility,
        CancellationToken ct = default)
    {
        await _dbContext.QuardLoanFacilities.AddAsync(facility, ct);
    }

    public Task UpdateAsync(
        QuardLoanFacility facility,
        CancellationToken ct = default)
    {
        if (_dbContext.Entry(facility).State == EntityState.Detached)
        {
            _dbContext.QuardLoanFacilities.Update(facility);
        }
        return Task.CompletedTask;
    }

    public async Task AddTrancheAsync(
        QuardTranche tranche,
        CancellationToken ct = default)
    {
        await _dbContext.QuardTranches.AddAsync(tranche, ct);
    }

    public async Task AddScheduleItemsAsync(
        IEnumerable<QuardRepaymentScheduleItem> items,
        CancellationToken ct = default)
    {
        await _dbContext.QuardRepaymentSchedules.AddRangeAsync(items, ct);
    }

    public async Task DeletePendingScheduleItemsAsync(
        AccountNumber accountNumber,
        CancellationToken ct = default)
    {
        var pending = await _dbContext.QuardRepaymentSchedules
            .Where(s => s.LoanAccountNumber == accountNumber && s.Status == QuardScheduleItemStatus.Pending)
            .ToListAsync(ct);

        _dbContext.QuardRepaymentSchedules.RemoveRange(pending);
    }

    public async Task AddPartSettlementRecordAsync(
        QuardPartSettlementRecord record,
        CancellationToken ct = default)
    {
        await _dbContext.QuardPartSettlementRecords.AddAsync(record, ct);
    }

    public async Task<int> GetNextSequenceForBranchAsync(
        string branchCode,
        CancellationToken ct = default)
    {
        var count = await _dbContext.QuardLoanFacilities
            .CountAsync(f => f.BranchCode == branchCode, ct);
        return count + 1;
    }
}
