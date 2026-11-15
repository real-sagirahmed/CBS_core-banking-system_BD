// ARCHITECTURAL INTENT: Quard Financing Repository Contract
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.3 (Clauses 4.3.1 - 4.3.13).

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CBS.Domain.Lending.Quard;
using CBS.Domain.ValueObjects;

namespace CBS.Application.Lending.Quard;

public interface IQuardLoanRepository
{
    Task<QuardLoanFacility?> GetByAccountNumberAsync(AccountNumber accountNumber, CancellationToken ct = default);
    Task<IReadOnlyList<QuardLoanFacility>> GetByCifAsync(CifNumber cif, CancellationToken ct = default);
    Task AddAsync(QuardLoanFacility facility, CancellationToken ct = default);
    Task UpdateAsync(QuardLoanFacility facility, CancellationToken ct = default);

    Task AddTrancheAsync(QuardTranche tranche, CancellationToken ct = default);
    Task AddScheduleItemsAsync(IEnumerable<QuardRepaymentScheduleItem> items, CancellationToken ct = default);
    Task DeletePendingScheduleItemsAsync(AccountNumber accountNumber, CancellationToken ct = default);
    Task AddPartSettlementRecordAsync(QuardPartSettlementRecord record, CancellationToken ct = default);

    Task<int> GetNextSequenceForBranchAsync(string branchCode, CancellationToken ct = default);
}
