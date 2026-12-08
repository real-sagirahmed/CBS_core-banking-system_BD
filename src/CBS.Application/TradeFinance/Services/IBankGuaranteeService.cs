using CBS.Application.TradeFinance.DTOs;

namespace CBS.Application.TradeFinance.Services;

// ARCHITECTURAL INTENT:
// Service contract for Module 5.4 Enterprise Bank Guarantee & Contingent Liability Lifecycle Engine
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.0 and 5.4.1-i through 5.4.1-xiv.
public interface IBankGuaranteeService
{
    Task<EnterpriseBankGuaranteeResponse> CreateDraftAsync(CreateBankGuaranteeDraftRequest request, CancellationToken ct = default);
    Task<EnterpriseBankGuaranteeResponse> PerformSanctionScreeningAsync(string bgNumber, ScreenBankGuaranteeSanctionRequest request, CancellationToken ct = default);
    Task<EnterpriseBankGuaranteeResponse> AuthorizeIssuanceAsync(string bgNumber, AuthorizeBankGuaranteeRequest request, CancellationToken ct = default);
    Task<EnterpriseBankGuaranteeResponse> AmendGuaranteeAsync(string bgNumber, EnterpriseAmendBankGuaranteeRequest request, CancellationToken ct = default);
    Task<EnterpriseBankGuaranteeResponse> AdjustCashMarginAsync(string bgNumber, AdjustBankGuaranteeMarginRequest request, CancellationToken ct = default);
    Task<EnterpriseBankGuaranteeResponse> RealizeNextCommissionAccrualAsync(string bgNumber, RealizeBgCommissionAccrualRequest request, CancellationToken ct = default);
    Task<EnterpriseBankGuaranteeResponse> InvokeClaimAsync(string bgNumber, InvokeGuaranteeClaimRequest request, CancellationToken ct = default);
    Task<EnterpriseBankGuaranteeResponse> EncashClaimAsync(string bgNumber, EncashBankGuaranteeClaimRequest request, CancellationToken ct = default);
    Task<EnterpriseBankGuaranteeResponse> CancelGuaranteeAsync(string bgNumber, EnterpriseCancelBankGuaranteeRequest request, CancellationToken ct = default);
    Task<EnterpriseBankGuaranteeResponse?> GetByBgNumberAsync(string bgNumber, CancellationToken ct = default);
}
