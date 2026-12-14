using CBS.Application.Customers.DTOs;
using CBS.Domain.Enums;

namespace CBS.Application.Customers.Services;

public interface IModule8CrmService
{
    // Multi-Criteria Search
    Task<IReadOnlyList<CustomerSearchSummaryDto>> SearchCustomersAsync(
        string? name, string? nid, string? mobile, string? sectorCode,
        string? district, CustomerLifecycleStatus? status, string? groupId,
        int limit = 100, CancellationToken ct = default);

    Task<IReadOnlyList<CorporateGroupSearchSummaryDto>> SearchCorporateGroupsAsync(
        string? groupName, string? parentCif, CancellationToken ct = default);

    // Extended CDD Sub-Profiles
    Task<TaxAndDutyProfileDto> UpsertTaxProfileAsync(string cifNumber, UpsertTaxAndDutyProfileRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<TaxAndDutyProfileDto>> GetTaxProfilesAsync(string cifNumber, CancellationToken ct = default);

    Task<ProfessionProfileDto> UpsertProfessionProfileAsync(string cifNumber, UpsertProfessionProfileRequest request, CancellationToken ct = default);
    Task<ProfessionProfileDto?> GetProfessionProfileAsync(string cifNumber, CancellationToken ct = default);

    Task<SourceOfFundsDto> AddSourceOfFundsAsync(string cifNumber, AddSourceOfFundsRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<SourceOfFundsDto>> GetSourceOfFundsAsync(string cifNumber, CancellationToken ct = default);

    Task<EnterpriseFinancialProfileDto> UpsertEnterpriseProfileAsync(string corporateCif, UpsertEnterpriseFinancialProfileRequest request, CancellationToken ct = default);
    Task<EnterpriseFinancialProfileDto?> GetEnterpriseProfileAsync(string corporateCif, CancellationToken ct = default);

    // Relationships & Bearer
    Task<CustomerRelationshipLinkDto> LinkRelationshipAsync(LinkCustomerRelationshipRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerRelationshipLinkDto>> GetRelationshipsAsync(string cifNumber, CancellationToken ct = default);

    Task<TransactionBearerDto> RegisterBearerAsync(RegisterTransactionBearerRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<TransactionBearerDto>> GetBearersByAccountAsync(string accountNumber, CancellationToken ct = default);

    // Photos, Signature View Audit & Profile Change History
    Task<CustomerPhotoArtefactDto> RegisterPhotoArtefactAsync(RegisterCustomerPhotoRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerPhotoArtefactDto>> GetPhotosByAccountAsync(string accountNumber, CancellationToken ct = default);

    Task<SignatureViewAuditDto> RecordSignatureViewAsync(string accountNumber, RecordSignatureViewRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<SignatureViewAuditDto>> GetSignatureViewAuditsAsync(string accountNumber, CancellationToken ct = default);

    Task<IReadOnlyList<CustomerProfileChangeLogDto>> UpdateCustomerProfileAsync(string cifNumber, UpdateCustomerProfileRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerProfileChangeLogDto>> GetProfileChangeHistoryAsync(string cifNumber, CancellationToken ct = default);

    // CRM 8.1.18 Analytical & Regulatory Reports
    Task<CrmSegmentationReportDto> GetSegmentationReportAsync(CancellationToken ct = default);
    Task<AssetLiabilityProfitabilityReportDto> GetAssetLiabilityProfitabilityReportAsync(string cifOrGroupId, bool isGroup = false, CancellationToken ct = default);
    Task<CrmConsolidatedRiskReportDto> GetConsolidatedRiskReportAsync(string cifNumber, CancellationToken ct = default);
    Task<CustomerCorrelationReportDto> GetCorrelationReportAsync(string cifOrGroupId, CancellationToken ct = default);
}
