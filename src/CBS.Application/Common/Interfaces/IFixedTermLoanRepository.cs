// ARCHITECTURAL INTENT: Fixed Term Loan Repository Interface
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.2.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CBS.Domain.Lending.Term;
using CBS.Domain.ValueObjects;

namespace CBS.Application.Common.Interfaces;

public interface IFixedTermLoanRepository
{
    Task<FixedTermLoanFacility?> GetByIdAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default);
    Task<FixedTermLoanFacility?> GetByIdWithDetailsAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default);
    Task AddAsync(FixedTermLoanFacility facility, CancellationToken cancellationToken = default);
    Task UpdateAsync(FixedTermLoanFacility facility, CancellationToken cancellationToken = default);
    Task AddCadChecklistAsync(CadDisbursementChecklist checklist, CancellationToken cancellationToken = default);
    Task AddTranchesAsync(IEnumerable<TermLoanTranche> tranches, CancellationToken cancellationToken = default);
    Task AddScheduleItemsAsync(IEnumerable<RepaymentScheduleItem> items, CancellationToken cancellationToken = default);
    Task DeletePendingScheduleItemsAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default);
    Task AddPartSettlementRecordAsync(TermLoanPartSettlementRecord record, CancellationToken cancellationToken = default);
    Task AddRepricingRecordAsync(TermLoanRepricingRecord record, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FixedTermLoanFacility>> GetActiveFacilitiesByBranchAsync(string branchCode, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RepaymentScheduleItem>> GetDueScheduleItemsByDateAsync(DateOnly asOfDate, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FixedTermLoanFacility>> GetFacilitiesPendingCadVettingAsync(CancellationToken cancellationToken = default);
}
