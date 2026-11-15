// ARCHITECTURAL INTENT: Quard Financing Application Service Contract
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.3 (Clauses 4.3.1 - 4.3.13).

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CBS.Application.Lending.Quard.DTOs;

namespace CBS.Application.Lending.Quard.Services;

public interface IQuardLoanService
{
    Task<QuardFacilityDto> BookFacilityAsync(BookQuardFacilityRequest request, CancellationToken ct = default);
    Task<QuardTrancheDto> DisburseTrancheAsync(string accountNumber, DisburseQuardTrancheRequest request, CancellationToken ct = default);
    Task<QuardRepaymentResultDto> ExecuteStandingInstructionRepaymentAsync(string accountNumber, ExecuteQuardStandingInstructionRepaymentRequest request, CancellationToken ct = default);
    Task<QuardPartSettlementResultDto> ProcessPartSettlementAsync(string accountNumber, ProcessQuardPartSettlementRequest request, CancellationToken ct = default);
    Task<QuardEarlyRedemptionResultDto> EarlyRedemptionPayoffAsync(string accountNumber, EarlyRedemptionQuardPayoffRequest request, CancellationToken ct = default);
    Task<QuardArrearsEvaluationResultDto> EvaluateArrearsAndProvisioningAsync(string accountNumber, EvaluateQuardArrearsAndProvisioningRequest request, CancellationToken ct = default);
    Task<QuardFacilityDto> UpdateStaticDataAsync(string accountNumber, UpdateQuardStaticDataRequest request, CancellationToken ct = default);
    Task<QuardFacilityDto?> GetFacilityAsync(string accountNumber, CancellationToken ct = default);
    Task<IReadOnlyList<QuardScheduleItemDto>> GetScheduleAsync(string accountNumber, CancellationToken ct = default);
}
