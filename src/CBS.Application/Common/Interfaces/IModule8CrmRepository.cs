using CBS.Domain.Accounts;
using CBS.Domain.Customers;
using CBS.Domain.Enums;
using CBS.Domain.Lending;

namespace CBS.Application.Common.Interfaces;

public interface IModule8CrmRepository
{
    // Tax & Govt Duties
    Task<CustomerTaxAndDutyProfile?> GetTaxProfileAsync(string cifNumber, GovtDutyRegistrationType dutyType, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerTaxAndDutyProfile>> GetTaxProfilesByCifAsync(string cifNumber, CancellationToken ct = default);
    Task AddTaxProfileAsync(CustomerTaxAndDutyProfile profile, CancellationToken ct = default);
    Task UpdateTaxProfileAsync(CustomerTaxAndDutyProfile profile, CancellationToken ct = default);

    // Profession Profile
    Task<CustomerProfessionProfile?> GetProfessionProfileByCifAsync(string cifNumber, CancellationToken ct = default);
    Task AddProfessionProfileAsync(CustomerProfessionProfile profile, CancellationToken ct = default);
    Task UpdateProfessionProfileAsync(CustomerProfessionProfile profile, CancellationToken ct = default);

    // Source of Funds
    Task<IReadOnlyList<CustomerSourceOfFundsRecord>> GetSourceOfFundsByCifAsync(string cifNumber, CancellationToken ct = default);
    Task AddSourceOfFundsAsync(CustomerSourceOfFundsRecord record, CancellationToken ct = default);

    // Enterprise Financial & Factory Profile
    Task<EnterpriseFinancialAndFactoryProfile?> GetEnterpriseProfileByCifAsync(string corporateCif, CancellationToken ct = default);
    Task AddEnterpriseProfileAsync(EnterpriseFinancialAndFactoryProfile profile, CancellationToken ct = default);
    Task UpdateEnterpriseProfileAsync(EnterpriseFinancialAndFactoryProfile profile, CancellationToken ct = default);

    // Relationships & Co-relations
    Task<IReadOnlyList<CustomerRelationshipLink>> GetRelationshipsByPrimaryCifAsync(string primaryCif, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerRelationshipLink>> GetRelationshipsByAccountAsync(string accountNumber, CustomerRelationshipType? type = null, CancellationToken ct = default);
    Task AddRelationshipLinkAsync(CustomerRelationshipLink link, CancellationToken ct = default);
    Task UpdateRelationshipLinkAsync(CustomerRelationshipLink link, CancellationToken ct = default);

    // Bearer Records
    Task<IReadOnlyList<TransactionBearerRecord>> GetBearersByAccountAsync(string accountNumber, CancellationToken ct = default);
    Task AddBearerRecordAsync(TransactionBearerRecord record, CancellationToken ct = default);

    // Photos, Signature View Audit & Profile Change History
    Task<IReadOnlyList<CustomerPhotoArtefact>> GetPhotosByAccountAsync(string accountNumber, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerPhotoArtefact>> GetPhotosByCifAsync(string cifNumber, CancellationToken ct = default);
    Task AddPhotoArtefactAsync(CustomerPhotoArtefact photo, CancellationToken ct = default);

    Task<IReadOnlyList<SignatureViewAuditLog>> GetSignatureViewAuditsByAccountAsync(string accountNumber, CancellationToken ct = default);
    Task AddSignatureViewAuditAsync(SignatureViewAuditLog log, CancellationToken ct = default);

    Task<IReadOnlyList<CustomerProfileChangeLog>> GetProfileChangeHistoryAsync(string cifNumber, CancellationToken ct = default);
    Task AddProfileChangeLogAsync(CustomerProfileChangeLog log, CancellationToken ct = default);

    // Multi-Criteria Search & Reporting Queries
    Task<IReadOnlyList<Customer>> SearchCustomersAsync(
        string? name,
        string? nid,
        string? mobile,
        string? sectorCode,
        string? district,
        CustomerLifecycleStatus? status,
        string? groupId,
        int limit = 100,
        CancellationToken ct = default);

    Task<IReadOnlyList<CorporateGroup>> SearchCorporateGroupsAsync(string? groupName, string? parentCif, CancellationToken ct = default);
    Task<IReadOnlyList<Customer>> GetAllCustomersAsync(CancellationToken ct = default);
    Task<IReadOnlyList<DepositAccount>> GetDepositAccountsByCifsAsync(IEnumerable<string> cifs, CancellationToken ct = default);
    Task<IReadOnlyList<LoanAccount>> GetLoanAccountsByCifsAsync(IEnumerable<string> cifs, CancellationToken ct = default);
}
