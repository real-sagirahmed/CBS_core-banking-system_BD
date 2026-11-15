// ARCHITECTURAL INTENT: Fixed Term Loan Application Service Contract
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.2.

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CBS.Application.Lending.Term.DTOs;

namespace CBS.Application.Common.Interfaces;

public interface IFixedTermLoanService
{
    Task<FixedTermLoanResponseDto> CreateProposalAsync(CreateTermLoanProposalRequest request, CancellationToken cancellationToken = default);
    Task<FixedTermLoanResponseDto> SubmitCadChecklistAsync(string accountNumber, SubmitCadChecklistRequest request, CancellationToken cancellationToken = default);
    Task<FixedTermLoanResponseDto> DisburseTrancheAsync(string accountNumber, DisburseTrancheRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RepaymentScheduleItemDto>> GetScheduleAsync(string accountNumber, CancellationToken cancellationToken = default);
    Task<RepaymentBreakdownDto> CollectInstallmentAsync(string accountNumber, CollectTermLoanInstallmentRequest request, CancellationToken cancellationToken = default);
    Task<PartSettlementResponseDto> ProcessPartSettlementAsync(string accountNumber, PartSettlementRequest request, CancellationToken cancellationToken = default);
    Task<FixedTermLoanResponseDto> RepriceLoanAsync(string accountNumber, RepriceLoanRequest request, CancellationToken cancellationToken = default);
    Task<PayoffResponseDto> PayoffLoanAsync(string accountNumber, string payoffByUserId, CancellationToken cancellationToken = default);
    Task<FixedTermLoanResponseDto> GetFacilityDetailsAsync(string accountNumber, CancellationToken cancellationToken = default);
}
