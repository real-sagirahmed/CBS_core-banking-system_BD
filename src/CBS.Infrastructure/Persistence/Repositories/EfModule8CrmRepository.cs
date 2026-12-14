using CBS.Application.Common.Interfaces;
using CBS.Domain.Accounts;
using CBS.Domain.Customers;
using CBS.Domain.Enums;
using CBS.Domain.Lending;
using Microsoft.EntityFrameworkCore;

namespace CBS.Infrastructure.Persistence.Repositories;

public sealed class EfModule8CrmRepository : IModule8CrmRepository
{
    private readonly CbsDbContext _db;

    public EfModule8CrmRepository(CbsDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public async Task<CustomerTaxAndDutyProfile?> GetTaxProfileAsync(string cifNumber, GovtDutyRegistrationType dutyType, CancellationToken ct = default)
        => await _db.CustomerTaxAndDutyProfiles.FirstOrDefaultAsync(x => x.CifNumber == cifNumber && x.DutyType == dutyType, ct);

    public async Task<IReadOnlyList<CustomerTaxAndDutyProfile>> GetTaxProfilesByCifAsync(string cifNumber, CancellationToken ct = default)
        => await _db.CustomerTaxAndDutyProfiles.Where(x => x.CifNumber == cifNumber).OrderBy(x => x.DutyType).ToListAsync(ct);

    public async Task AddTaxProfileAsync(CustomerTaxAndDutyProfile profile, CancellationToken ct = default)
        => await _db.CustomerTaxAndDutyProfiles.AddAsync(profile, ct);

    public Task UpdateTaxProfileAsync(CustomerTaxAndDutyProfile profile, CancellationToken ct = default)
    {
        _db.CustomerTaxAndDutyProfiles.Update(profile);
        return Task.CompletedTask;
    }

    public async Task<CustomerProfessionProfile?> GetProfessionProfileByCifAsync(string cifNumber, CancellationToken ct = default)
        => await _db.CustomerProfessionProfiles.FirstOrDefaultAsync(x => x.CifNumber == cifNumber, ct);

    public async Task AddProfessionProfileAsync(CustomerProfessionProfile profile, CancellationToken ct = default)
        => await _db.CustomerProfessionProfiles.AddAsync(profile, ct);

    public Task UpdateProfessionProfileAsync(CustomerProfessionProfile profile, CancellationToken ct = default)
    {
        _db.CustomerProfessionProfiles.Update(profile);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<CustomerSourceOfFundsRecord>> GetSourceOfFundsByCifAsync(string cifNumber, CancellationToken ct = default)
        => await _db.CustomerSourceOfFundsRecords.Where(x => x.CifNumber == cifNumber).OrderBy(x => x.SerialNumber).ToListAsync(ct);

    public async Task AddSourceOfFundsAsync(CustomerSourceOfFundsRecord record, CancellationToken ct = default)
        => await _db.CustomerSourceOfFundsRecords.AddAsync(record, ct);

    public async Task<EnterpriseFinancialAndFactoryProfile?> GetEnterpriseProfileByCifAsync(string corporateCif, CancellationToken ct = default)
        => await _db.EnterpriseFinancialAndFactoryProfiles.FirstOrDefaultAsync(x => x.CorporateCifNumber == corporateCif, ct);

    public async Task AddEnterpriseProfileAsync(EnterpriseFinancialAndFactoryProfile profile, CancellationToken ct = default)
        => await _db.EnterpriseFinancialAndFactoryProfiles.AddAsync(profile, ct);

    public Task UpdateEnterpriseProfileAsync(EnterpriseFinancialAndFactoryProfile profile, CancellationToken ct = default)
    {
        _db.EnterpriseFinancialAndFactoryProfiles.Update(profile);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<CustomerRelationshipLink>> GetRelationshipsByPrimaryCifAsync(string primaryCif, CancellationToken ct = default)
        => await _db.CustomerRelationshipLinks.Where(x => x.PrimaryCifNumber == primaryCif).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);

    public async Task<IReadOnlyList<CustomerRelationshipLink>> GetRelationshipsByAccountAsync(string accountNumber, CustomerRelationshipType? type = null, CancellationToken ct = default)
    {
        var query = _db.CustomerRelationshipLinks.Where(x => x.AccountNumber == accountNumber);
        if (type.HasValue)
            query = query.Where(x => x.RelationshipType == type.Value);
        return await query.ToListAsync(ct);
    }

    public async Task AddRelationshipLinkAsync(CustomerRelationshipLink link, CancellationToken ct = default)
        => await _db.CustomerRelationshipLinks.AddAsync(link, ct);

    public Task UpdateRelationshipLinkAsync(CustomerRelationshipLink link, CancellationToken ct = default)
    {
        _db.CustomerRelationshipLinks.Update(link);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<TransactionBearerRecord>> GetBearersByAccountAsync(string accountNumber, CancellationToken ct = default)
        => await _db.TransactionBearerRecords.Where(x => x.AccountNumber == accountNumber).OrderByDescending(x => x.RecordedAtUtc).ToListAsync(ct);

    public async Task AddBearerRecordAsync(TransactionBearerRecord record, CancellationToken ct = default)
        => await _db.TransactionBearerRecords.AddAsync(record, ct);

    public async Task<IReadOnlyList<CustomerPhotoArtefact>> GetPhotosByAccountAsync(string accountNumber, CancellationToken ct = default)
        => await _db.CustomerPhotoArtefacts.Where(x => x.AccountNumber == accountNumber).OrderByDescending(x => x.CapturedAtUtc).ToListAsync(ct);

    public async Task<IReadOnlyList<CustomerPhotoArtefact>> GetPhotosByCifAsync(string cifNumber, CancellationToken ct = default)
        => await _db.CustomerPhotoArtefacts.Where(x => x.CifNumber == cifNumber).OrderByDescending(x => x.CapturedAtUtc).ToListAsync(ct);

    public async Task AddPhotoArtefactAsync(CustomerPhotoArtefact photo, CancellationToken ct = default)
        => await _db.CustomerPhotoArtefacts.AddAsync(photo, ct);

    public async Task<IReadOnlyList<SignatureViewAuditLog>> GetSignatureViewAuditsByAccountAsync(string accountNumber, CancellationToken ct = default)
        => await _db.SignatureViewAuditLogs.Where(x => x.AccountNumber == accountNumber).OrderByDescending(x => x.ViewedAtUtc).ToListAsync(ct);

    public async Task AddSignatureViewAuditAsync(SignatureViewAuditLog log, CancellationToken ct = default)
        => await _db.SignatureViewAuditLogs.AddAsync(log, ct);

    public async Task<IReadOnlyList<CustomerProfileChangeLog>> GetProfileChangeHistoryAsync(string cifNumber, CancellationToken ct = default)
        => await _db.CustomerProfileChangeLogs.Where(x => x.CifNumber == cifNumber).OrderByDescending(x => x.ChangedAtUtc).ToListAsync(ct);

    public async Task AddProfileChangeLogAsync(CustomerProfileChangeLog log, CancellationToken ct = default)
        => await _db.CustomerProfileChangeLogs.AddAsync(log, ct);

    public async Task<IReadOnlyList<Customer>> SearchCustomersAsync(
        string? name, string? nid, string? mobile, string? sectorCode,
        string? district, CustomerLifecycleStatus? status, string? groupId,
        int limit = 100, CancellationToken ct = default)
    {
        var all = await _db.Customers.ToListAsync(ct);
        IEnumerable<Customer> query = all;

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(c => c.FullName.Contains(name.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(nid))
            query = query.Where(c => c.NationalId != null && c.NationalId.Value == nid.Trim());
        if (!string.IsNullOrWhiteSpace(mobile))
            query = query.Where(c => c.MobileNumber.Contains(mobile.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(sectorCode))
            query = query.Where(c => c.SectorCode.Equals(sectorCode.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(district))
            query = query.Where(c => c.PresentAddress.District.Contains(district.Trim(), StringComparison.OrdinalIgnoreCase));
        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(groupId))
            query = query.Where(c => c.CorporateGroupId != null && c.CorporateGroupId.Equals(groupId.Trim(), StringComparison.OrdinalIgnoreCase));

        return query.Take(Math.Clamp(limit, 1, 500)).ToList();
    }

    public async Task<IReadOnlyList<CorporateGroup>> SearchCorporateGroupsAsync(string? groupName, string? parentCif, CancellationToken ct = default)
    {
        var all = await _db.CorporateGroups.ToListAsync(ct);
        IEnumerable<CorporateGroup> query = all;

        if (!string.IsNullOrWhiteSpace(groupName))
            query = query.Where(g => g.GroupName.Contains(groupName.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(parentCif))
            query = query.Where(g => g.ParentCifNumber.Equals(parentCif.Trim(), StringComparison.OrdinalIgnoreCase));

        return query.ToList();
    }

    public async Task<IReadOnlyList<Customer>> GetAllCustomersAsync(CancellationToken ct = default)
        => await _db.Customers.ToListAsync(ct);

    public async Task<IReadOnlyList<DepositAccount>> GetDepositAccountsByCifsAsync(IEnumerable<string> cifs, CancellationToken ct = default)
    {
        var set = cifs.Select(c => c.Trim().ToUpperInvariant()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var all = await _db.DepositAccounts.ToListAsync(ct);
        return all.Where(a => set.Contains(a.Cif.Value)).ToList();
    }

    public async Task<IReadOnlyList<LoanAccount>> GetLoanAccountsByCifsAsync(IEnumerable<string> cifs, CancellationToken ct = default)
    {
        var set = cifs.Select(c => c.Trim().ToUpperInvariant()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var all = await _db.LoanAccounts.ToListAsync(ct);
        return all.Where(l => set.Contains(l.Cif.Value)).ToList();
    }
}
