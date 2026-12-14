using CBS.Application.Common.Interfaces;
using CBS.Application.Customers.DTOs;
using CBS.Domain.Customers;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Application.Customers.Services;

public sealed class Module8CrmService : IModule8CrmService
{
    private readonly IModule8CrmRepository _repo;
    private readonly ICustomerRepository _customerRepo;
    private readonly ICrmRepository _crmRepo;
    private readonly IAccountRepository _accountRepo;
    private readonly ICustomerRiskAssessmentRepository _riskRepo;
    private readonly IBorrowerIcrrRepository _icrrRepo;
    private readonly IFatcaComplianceRepository _fatcaRepo;
    private readonly ICustomerTransactionProfileRepository _tpRepo;
    private readonly IUnitOfWork _unitOfWork;

    public Module8CrmService(
        IModule8CrmRepository repo,
        ICustomerRepository customerRepo,
        ICrmRepository crmRepo,
        IAccountRepository accountRepo,
        ICustomerRiskAssessmentRepository riskRepo,
        IBorrowerIcrrRepository icrrRepo,
        IFatcaComplianceRepository fatcaRepo,
        ICustomerTransactionProfileRepository tpRepo,
        IUnitOfWork unitOfWork)
    {
        _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        _customerRepo = customerRepo ?? throw new ArgumentNullException(nameof(customerRepo));
        _crmRepo = crmRepo ?? throw new ArgumentNullException(nameof(crmRepo));
        _accountRepo = accountRepo ?? throw new ArgumentNullException(nameof(accountRepo));
        _riskRepo = riskRepo ?? throw new ArgumentNullException(nameof(riskRepo));
        _icrrRepo = icrrRepo ?? throw new ArgumentNullException(nameof(icrrRepo));
        _fatcaRepo = fatcaRepo ?? throw new ArgumentNullException(nameof(fatcaRepo));
        _tpRepo = tpRepo ?? throw new ArgumentNullException(nameof(tpRepo));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    // =========================================================================
    // 1. Multi-Criteria Search (BRPD 8.1.1-d)
    // =========================================================================

    public async Task<IReadOnlyList<CustomerSearchSummaryDto>> SearchCustomersAsync(
        string? name, string? nid, string? mobile, string? sectorCode,
        string? district, CustomerLifecycleStatus? status, string? groupId,
        int limit = 100, CancellationToken ct = default)
    {
        var matches = await _repo.SearchCustomersAsync(name, nid, mobile, sectorCode, district, status, groupId, limit, ct);
        return matches.Select(c => new CustomerSearchSummaryDto(
            c.Id.Value, c.FullName, c.Type, c.Status, c.NationalId?.Value,
            c.MobileNumber, c.SectorCode, c.PresentAddress.District, c.CorporateGroupId, c.RiskLevel)).ToList();
    }

    public async Task<IReadOnlyList<CorporateGroupSearchSummaryDto>> SearchCorporateGroupsAsync(
        string? groupName, string? parentCif, CancellationToken ct = default)
    {
        var groups = await _repo.SearchCorporateGroupsAsync(groupName, parentCif, ct);
        return groups.Select(g => new CorporateGroupSearchSummaryDto(
            g.Id, g.GroupName, g.ParentCifNumber, g.MemberCifNumbers.Count, g.StatutoryGroupLimitBdt)).ToList();
    }

    // =========================================================================
    // 2. Extended CDD Sub-Profiles (BRPD 8.1.4 - 8.1.10)
    // =========================================================================

    public async Task<TaxAndDutyProfileDto> UpsertTaxProfileAsync(string cifNumber, UpsertTaxAndDutyProfileRequest request, CancellationToken ct = default)
    {
        var normCif = cifNumber.Trim().ToUpperInvariant();
        var existing = await _repo.GetTaxProfileAsync(normCif, request.DutyType, ct);
        if (existing is null)
        {
            var id = $"TAX-{normCif}-{request.DutyType.ToString().ToUpperInvariant()}";
            existing = new CustomerTaxAndDutyProfile(
                id, normCif, request.DutyType, request.RegistrationNumber, request.IssueDate,
                request.TaxCircle, request.TaxZone, request.LastAssessmentYear,
                request.LastReturnSubmissionDate, request.DocumentStorageUri, request.StorageMediaType);
            await _repo.AddTaxProfileAsync(existing, ct);
        }
        else
        {
            existing.Update(
                request.RegistrationNumber, request.IssueDate, request.TaxCircle, request.TaxZone,
                request.LastAssessmentYear, request.LastReturnSubmissionDate,
                request.DocumentStorageUri, request.StorageMediaType);
            await _repo.UpdateTaxProfileAsync(existing, ct);
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return MapTax(existing);
    }

    public async Task<IReadOnlyList<TaxAndDutyProfileDto>> GetTaxProfilesAsync(string cifNumber, CancellationToken ct = default)
    {
        var list = await _repo.GetTaxProfilesByCifAsync(cifNumber.Trim().ToUpperInvariant(), ct);
        return list.Select(MapTax).ToList();
    }

    public async Task<ProfessionProfileDto> UpsertProfessionProfileAsync(string cifNumber, UpsertProfessionProfileRequest request, CancellationToken ct = default)
    {
        var normCif = cifNumber.Trim().ToUpperInvariant();
        var existing = await _repo.GetProfessionProfileByCifAsync(normCif, ct);
        if (existing is null)
        {
            existing = new CustomerProfessionProfile(
                $"PROF-{normCif}", normCif, request.ProfessionName, request.BbSectorCode,
                request.EmployerOrBusinessName, request.AddressLine, request.PostalCode,
                request.District, request.CountryCode, request.DocumentStorageUri, request.LastVerifiedDate);
            await _repo.AddProfessionProfileAsync(existing, ct);
        }
        else
        {
            existing.Update(
                request.ProfessionName, request.BbSectorCode, request.EmployerOrBusinessName,
                request.AddressLine, request.PostalCode, request.District, request.CountryCode,
                request.DocumentStorageUri, request.LastVerifiedDate ?? DateOnly.FromDateTime(DateTime.UtcNow));
            await _repo.UpdateProfessionProfileAsync(existing, ct);
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return MapProfession(existing);
    }

    public async Task<ProfessionProfileDto?> GetProfessionProfileAsync(string cifNumber, CancellationToken ct = default)
    {
        var profile = await _repo.GetProfessionProfileByCifAsync(cifNumber.Trim().ToUpperInvariant(), ct);
        return profile is null ? null : MapProfession(profile);
    }

    public async Task<SourceOfFundsDto> AddSourceOfFundsAsync(string cifNumber, AddSourceOfFundsRequest request, CancellationToken ct = default)
    {
        var normCif = cifNumber.Trim().ToUpperInvariant();
        var id = $"SOF-{normCif}-{request.SerialNumber}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var record = new CustomerSourceOfFundsRecord(
            id, normCif, request.SerialNumber, request.SourceType,
            request.MonthlyInflowBdt, request.MonthlyOutflowBdt,
            request.DeclaredAssetsValueBdt, request.DeclaredLiabilitiesValueBdt,
            request.DocumentStorageUri, request.LastVerificationDate);

        await _repo.AddSourceOfFundsAsync(record, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapSof(record);
    }

    public async Task<IReadOnlyList<SourceOfFundsDto>> GetSourceOfFundsAsync(string cifNumber, CancellationToken ct = default)
    {
        var list = await _repo.GetSourceOfFundsByCifAsync(cifNumber.Trim().ToUpperInvariant(), ct);
        return list.Select(MapSof).ToList();
    }

    public async Task<EnterpriseFinancialProfileDto> UpsertEnterpriseProfileAsync(string corporateCif, UpsertEnterpriseFinancialProfileRequest request, CancellationToken ct = default)
    {
        var normCif = corporateCif.Trim().ToUpperInvariant();
        var existing = await _repo.GetEnterpriseProfileByCifAsync(normCif, ct);
        if (existing is null)
        {
            existing = new EnterpriseFinancialAndFactoryProfile(
                $"ENT-{normCif}", normCif, request.EnterpriseScale, request.BusinessSectorCategory,
                request.FactoryAddressLine, request.FactoryThanaUpazila, request.FactoryDistrict,
                request.FactoryPostalCode, request.FactoryCountryCode, request.LandlineOrIptspNumber,
                request.BusinessOtpMobile, request.BusinessOtpEmail,
                request.FixedAssetsLandBuildingBdt, request.FixedAssetsOtherBdt,
                request.OperatingProfitBdt, request.NetProfitBdt, request.FinancialYear,
                request.CrgScore, request.ExternalCreditRating, request.DocumentStorageUri);
            await _repo.AddEnterpriseProfileAsync(existing, ct);
        }
        else
        {
            existing.Update(
                request.EnterpriseScale, request.BusinessSectorCategory,
                request.FactoryAddressLine, request.FactoryThanaUpazila, request.FactoryDistrict,
                request.FactoryPostalCode, request.FactoryCountryCode, request.LandlineOrIptspNumber,
                request.BusinessOtpMobile, request.BusinessOtpEmail,
                request.FixedAssetsLandBuildingBdt, request.FixedAssetsOtherBdt,
                request.OperatingProfitBdt, request.NetProfitBdt, request.FinancialYear,
                request.CrgScore, request.ExternalCreditRating, request.DocumentStorageUri);
            await _repo.UpdateEnterpriseProfileAsync(existing, ct);
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return MapEnterprise(existing);
    }

    public async Task<EnterpriseFinancialProfileDto?> GetEnterpriseProfileAsync(string corporateCif, CancellationToken ct = default)
    {
        var profile = await _repo.GetEnterpriseProfileByCifAsync(corporateCif.Trim().ToUpperInvariant(), ct);
        return profile is null ? null : MapEnterprise(profile);
    }

    // =========================================================================
    // 3. Relationships & Bearer Management (BRPD 8.1.11, 8.1.18-i)
    // =========================================================================

    public async Task<CustomerRelationshipLinkDto> LinkRelationshipAsync(LinkCustomerRelationshipRequest request, CancellationToken ct = default)
    {
        if (request.RelationshipType == CustomerRelationshipType.Nominee &&
            !string.IsNullOrWhiteSpace(request.AccountNumber) &&
            request.ShareOrAllocationPercent.HasValue)
        {
            var existingNominees = await _repo.GetRelationshipsByAccountAsync(
                request.AccountNumber.Trim(), CustomerRelationshipType.Nominee, ct);
            decimal currentTotal = existingNominees.Where(x => x.IsActive).Sum(x => x.ShareOrAllocationPercent ?? 0m);
            if (currentTotal + request.ShareOrAllocationPercent.Value > 100m)
            {
                throw new InvalidOperationException(
                    $"Total Nominee share allocation for account '{request.AccountNumber}' cannot exceed 100% (existing: {currentTotal}%, attempted: {request.ShareOrAllocationPercent}%).");
            }
        }

        var id = $"REL-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}";
        var link = new CustomerRelationshipLink(
            id, request.PrimaryCifNumber, request.RelatedCifOrPersonId,
            request.RelatedPartyName, request.RelatedPartyNid,
            request.RelationshipType, request.AccountNumber, request.ShareOrAllocationPercent);

        await _repo.AddRelationshipLinkAsync(link, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapRelationship(link);
    }

    public async Task<IReadOnlyList<CustomerRelationshipLinkDto>> GetRelationshipsAsync(string cifNumber, CancellationToken ct = default)
    {
        var links = await _repo.GetRelationshipsByPrimaryCifAsync(cifNumber.Trim().ToUpperInvariant(), ct);
        return links.Select(MapRelationship).ToList();
    }

    public async Task<TransactionBearerDto> RegisterBearerAsync(RegisterTransactionBearerRequest request, CancellationToken ct = default)
    {
        var bearerId = $"BRR-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}";
        var bearer = new TransactionBearerRecord(
            bearerId, request.AccountNumber, request.CustomerCif, request.BearerName,
            request.PhotoIdType, request.PhotoIdNumber, request.BearerAddress,
            request.MobileNumber, request.Relationship, request.RecordedByUserId,
            request.DocumentStorageUri, request.TransactionReference);

        await _repo.AddBearerRecordAsync(bearer, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapBearer(bearer);
    }

    public async Task<IReadOnlyList<TransactionBearerDto>> GetBearersByAccountAsync(string accountNumber, CancellationToken ct = default)
    {
        var bearers = await _repo.GetBearersByAccountAsync(accountNumber.Trim(), ct);
        return bearers.Select(MapBearer).ToList();
    }

    // =========================================================================
    // 4. Photos, Signature View Audit & Profile Change History (8.1.12, 8.1.17)
    // =========================================================================

    public async Task<CustomerPhotoArtefactDto> RegisterPhotoArtefactAsync(RegisterCustomerPhotoRequest request, CancellationToken ct = default)
    {
        var artefactId = $"PHO-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}";
        var photo = new CustomerPhotoArtefact(
            artefactId, request.CifNumber, request.AccountNumber, request.SignatoryName,
            request.StorageMediaType, request.StorageUri, request.CompressedSizeBytes,
            request.ChecksumSha256, request.CapturedByUserId);

        await _repo.AddPhotoArtefactAsync(photo, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapPhoto(photo);
    }

    public async Task<IReadOnlyList<CustomerPhotoArtefactDto>> GetPhotosByAccountAsync(string accountNumber, CancellationToken ct = default)
    {
        var photos = await _repo.GetPhotosByAccountAsync(accountNumber.Trim(), ct);
        return photos.Select(MapPhoto).ToList();
    }

    public async Task<SignatureViewAuditDto> RecordSignatureViewAsync(string accountNumber, RecordSignatureViewRequest request, CancellationToken ct = default)
    {
        var accNo = AccountNumber.From(accountNumber);
        var account = await _accountRepo.GetByAccountNumberAsync(accNo, ct)
            ?? throw new KeyNotFoundException($"Deposit account '{accountNumber}' not found.");

        var logId = $"SIGV-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}";
        var log = new SignatureViewAuditLog(
            logId, account.Id.Value, account.Cif.Value, request.SignatureId,
            request.ViewedByUserId, request.BranchCode, request.SourceWorkstationIp, request.WorkstationId);

        await _repo.AddSignatureViewAuditAsync(log, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapSignatureView(log);
    }

    public async Task<IReadOnlyList<SignatureViewAuditDto>> GetSignatureViewAuditsAsync(string accountNumber, CancellationToken ct = default)
    {
        var logs = await _repo.GetSignatureViewAuditsByAccountAsync(accountNumber.Trim(), ct);
        return logs.Select(MapSignatureView).ToList();
    }

    public async Task<IReadOnlyList<CustomerProfileChangeLogDto>> UpdateCustomerProfileAsync(
        string cifNumber, UpdateCustomerProfileRequest request, CancellationToken ct = default)
    {
        var customer = await _customerRepo.GetByCifAsync(new CifNumber(cifNumber), ct)
            ?? throw new KeyNotFoundException($"Customer CIF '{cifNumber}' not found.");

        var prevMobile = customer.MobileNumber;
        var prevEmail = customer.EmailAddress;
        var prevAddress = customer.PresentAddress.ToString();
        var prevStatus = customer.Status;

        Address? newAddr = null;
        if (!string.IsNullOrWhiteSpace(request.NewStreetAddress) && !string.IsNullOrWhiteSpace(request.NewDistrict))
        {
            newAddr = new Address(
                request.NewStreetAddress,
                request.NewThanaOrUpazila ?? customer.PresentAddress.ThanaOrUpazila,
                request.NewDistrict,
                request.NewPostalCode ?? customer.PresentAddress.PostalCode,
                customer.PresentAddress.CountryCode);
        }

        customer.UpdateContactAndStatus(request.NewMobileNumber, request.NewEmailAddress, newAddr, request.NewStatus);

        var logs = new List<CustomerProfileChangeLog>();
        if (!string.IsNullOrWhiteSpace(request.NewMobileNumber) && !string.Equals(prevMobile, customer.MobileNumber, StringComparison.Ordinal))
        {
            logs.Add(CreateChangeLog(customer.Id.Value, CustomerChangeCategory.ContactInfo, "MobileNumber", prevMobile, customer.MobileNumber, request));
        }
        if (request.NewEmailAddress is not null && !string.Equals(prevEmail, customer.EmailAddress, StringComparison.Ordinal))
        {
            logs.Add(CreateChangeLog(customer.Id.Value, CustomerChangeCategory.ContactInfo, "EmailAddress", prevEmail, customer.EmailAddress, request));
        }
        if (newAddr is not null && !string.Equals(prevAddress, customer.PresentAddress.ToString(), StringComparison.Ordinal))
        {
            logs.Add(CreateChangeLog(customer.Id.Value, CustomerChangeCategory.Address, "PresentAddress", prevAddress, customer.PresentAddress.ToString(), request));
        }
        if (request.NewStatus.HasValue && prevStatus != customer.Status)
        {
            logs.Add(CreateChangeLog(customer.Id.Value, CustomerChangeCategory.LifecycleStatus, "Status", prevStatus.ToString(), customer.Status.ToString(), request));
        }

        foreach (var log in logs)
            await _repo.AddProfileChangeLogAsync(log, ct);

        await _customerRepo.UpdateAsync(customer, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return logs.Select(MapChangeLog).ToList();
    }

    public async Task<IReadOnlyList<CustomerProfileChangeLogDto>> GetProfileChangeHistoryAsync(string cifNumber, CancellationToken ct = default)
    {
        var logs = await _repo.GetProfileChangeHistoryAsync(cifNumber.Trim().ToUpperInvariant(), ct);
        return logs.Select(MapChangeLog).ToList();
    }

    // =========================================================================
    // 5. CRM 8.1.18 Analytical & Regulatory Reports
    // =========================================================================

    public async Task<CrmSegmentationReportDto> GetSegmentationReportAsync(CancellationToken ct = default)
    {
        var customers = await _repo.GetAllCustomersAsync(ct);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        static string GetAgeBracket(DateOnly dob, DateOnly asOf)
        {
            int age = asOf.Year - dob.Year;
            if (dob > asOf.AddYears(-age)) age--;
            return age switch
            {
                < 18 => "Under18",
                <= 30 => "18To30",
                <= 50 => "31To50",
                <= 65 => "51To65",
                _ => "Over65"
            };
        }

        return new CrmSegmentationReportDto(
            TotalCustomers: customers.Count,
            ByStatus: customers.GroupBy(c => c.Status.ToString()).ToDictionary(g => g.Key, g => g.Count()),
            ByGender: customers.GroupBy(c => c.Gender).ToDictionary(g => g.Key, g => g.Count()),
            BySector: customers.GroupBy(c => c.SectorCode).ToDictionary(g => g.Key, g => g.Count()),
            ByDistrict: customers.GroupBy(c => c.PresentAddress.District).ToDictionary(g => g.Key, g => g.Count()),
            ByAgeBracket: customers.GroupBy(c => GetAgeBracket(c.DateOfBirth, today)).ToDictionary(g => g.Key, g => g.Count()));
    }

    public async Task<AssetLiabilityProfitabilityReportDto> GetAssetLiabilityProfitabilityReportAsync(
        string cifOrGroupId, bool isGroup = false, CancellationToken ct = default)
    {
        var targetCifs = new List<string>();
        if (isGroup)
        {
            var group = await _crmRepo.GetCorporateGroupByIdAsync(cifOrGroupId.Trim().ToUpperInvariant(), ct)
                ?? throw new KeyNotFoundException($"Corporate Group '{cifOrGroupId}' not found.");
            targetCifs.AddRange(group.MemberCifNumbers);
        }
        else
        {
            targetCifs.Add(cifOrGroupId.Trim().ToUpperInvariant());
        }

        var deposits = await _repo.GetDepositAccountsByCifsAsync(targetCifs, ct);
        var loans = await _repo.GetLoanAccountsByCifsAsync(targetCifs, ct);

        decimal totalDeposits = deposits.Sum(d => d.Balance.Amount);
        decimal totalLoans = loans.Sum(l => l.OutstandingPrincipal.Amount);
        decimal accruedDepInterest = deposits.Sum(d => d.AccruedInterestProvision.Amount);
        decimal accruedLoanInterest = loans.Sum(l => l.RegularAccruedInterest.Amount + l.OverdueInterest.Amount + l.PenalInterest.Amount);
        decimal totalCharges = deposits.Sum(d => d.HoveringCharges.Amount) + loans.Sum(l => l.AccruedCharges.Amount);

        return new AssetLiabilityProfitabilityReportDto(
            TargetId: cifOrGroupId.Trim().ToUpperInvariant(),
            IsCorporateGroup: isGroup,
            MemberCifCount: targetCifs.Count,
            TotalDepositsBdt: totalDeposits,
            TotalLoansOutstandingBdt: totalLoans,
            NetAssetPositionBdt: totalDeposits - totalLoans,
            TotalAccruedDepositInterestBdt: accruedDepInterest,
            TotalAccruedLoanInterestBdt: accruedLoanInterest,
            TotalHoveringAndLoanChargesBdt: totalCharges);
    }

    public async Task<CrmConsolidatedRiskReportDto> GetConsolidatedRiskReportAsync(string cifNumber, CancellationToken ct = default)
    {
        var cif = new CifNumber(cifNumber);
        var customer = await _customerRepo.GetByCifAsync(cif, ct)
            ?? throw new KeyNotFoundException($"Customer CIF '{cifNumber}' not found.");

        var risk = await _riskRepo.GetByCifAsync(cif, ct);
        var icrr = await _icrrRepo.GetLatestByCifAsync(cif, ct);
        var fatca = await _fatcaRepo.GetByCifAsync(cif, ct);
        var tp = await _tpRepo.GetByCifAsync(cif.Value, ct);
        var docs = await _crmRepo.GetDocumentsByCifAsync(cif, ct);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        int expiredDocs = docs.Count(d => d.CheckExpiryStatus(today) == DocumentExpiryStatus.Expired);

        return new CrmConsolidatedRiskReportDto(
            customer.Id.Value,
            customer.FullName,
            customer.Status,
            customer.RiskLevel,
            customer.PepStatus,
            customer.SanctionStatus,
            fatca?.Classification ?? customer.FatcaStatus,
            risk?.RiskGrade.ToString(),
            icrr?.RatingGrade.ToString(),
            tp?.IsTpBreached ?? false,
            expiredDocs);
    }

    public async Task<CustomerCorrelationReportDto> GetCorrelationReportAsync(string cifOrGroupId, CancellationToken ct = default)
    {
        var key = cifOrGroupId.Trim().ToUpperInvariant();
        var group = await _crmRepo.GetCorporateGroupByIdAsync(key, ct);
        if (group is not null)
        {
            var rels = new List<CustomerRelationshipLinkDto>();
            foreach (var member in group.MemberCifNumbers)
            {
                var memberRels = await _repo.GetRelationshipsByPrimaryCifAsync(member, ct);
                rels.AddRange(memberRels.Select(MapRelationship));
            }

            return new CustomerCorrelationReportDto(
                group.Id,
                rels,
                group.MemberCifNumbers.ToList(),
                group.BeneficialOwners.Select(b => $"{b.FullName} ({b.ShareholdingPercentage}%)").ToList());
        }

        var directRels = await _repo.GetRelationshipsByPrimaryCifAsync(key, ct);
        var corpEntity = await _crmRepo.GetCorporateEntityByCifAsync(new CifNumber(key), ct);
        var ubos = corpEntity?.Stakeholders
            .Where(s => s.IsSignificantBeneficialOwner)
            .Select(s => $"{s.FullName} ({s.Role}, {s.ShareholdingPercentage}%)")
            .ToList() ?? [];

        return new CustomerCorrelationReportDto(
            key,
            directRels.Select(MapRelationship).ToList(),
            corpEntity?.CorporateGroupId is not null ? [corpEntity.CorporateGroupId] : [],
            ubos);
    }

    // =========================================================================
    // Helpers & Mappers
    // =========================================================================

    private static CustomerProfileChangeLog CreateChangeLog(
        string cif, CustomerChangeCategory cat, string field, string? prev, string? next, UpdateCustomerProfileRequest req)
        => new(
            $"CHG-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}",
            cif, cat, field, prev, next, req.Reason,
            req.ModifiedByUserId, req.ApprovedByCheckerId, req.WorkstationIp);

    private static TaxAndDutyProfileDto MapTax(CustomerTaxAndDutyProfile x) => new(
        x.ProfileId, x.CifNumber, x.DutyType, x.RegistrationNumber, x.IssueDate,
        x.TaxCircle, x.TaxZone, x.LastAssessmentYear, x.LastReturnSubmissionDate,
        x.DocumentStorageUri, x.StorageMediaType, x.LastVerifiedAtUtc);

    private static ProfessionProfileDto MapProfession(CustomerProfessionProfile x) => new(
        x.ProfileId, x.CifNumber, x.ProfessionName, x.BbSectorCode, x.EmployerOrBusinessName,
        x.AddressLine, x.PostalCode, x.District, x.CountryCode, x.DocumentStorageUri, x.LastVerifiedDate);

    private static SourceOfFundsDto MapSof(CustomerSourceOfFundsRecord x) => new(
        x.RecordId, x.CifNumber, x.SerialNumber, x.SourceType, x.MonthlyInflowBdt,
        x.MonthlyOutflowBdt, x.DeclaredAssetsValueBdt, x.DeclaredLiabilitiesValueBdt,
        x.DocumentStorageUri, x.LastVerificationDate);

    private static EnterpriseFinancialProfileDto MapEnterprise(EnterpriseFinancialAndFactoryProfile x) => new(
        x.ProfileId, x.CorporateCifNumber, x.EnterpriseScale, x.BusinessSectorCategory,
        x.FactoryAddressLine, x.FactoryThanaUpazila, x.FactoryDistrict, x.FactoryPostalCode,
        x.FactoryCountryCode, x.LandlineOrIptspNumber, x.BusinessOtpMobile, x.BusinessOtpEmail,
        x.FixedAssetsLandBuildingBdt, x.FixedAssetsOtherBdt, x.OperatingProfitBdt, x.NetProfitBdt,
        x.FinancialYear, x.CrgScore, x.ExternalCreditRating, x.DocumentStorageUri, x.LastUpdatedDate);

    private static CustomerRelationshipLinkDto MapRelationship(CustomerRelationshipLink x) => new(
        x.LinkId, x.PrimaryCifNumber, x.RelatedCifOrPersonId, x.RelatedPartyName,
        x.RelatedPartyNid, x.RelationshipType, x.AccountNumber, x.ShareOrAllocationPercent,
        x.IsActive, x.CreatedAtUtc);

    private static TransactionBearerDto MapBearer(TransactionBearerRecord x) => new(
        x.BearerId, x.AccountNumber, x.CustomerCif, x.BearerName, x.PhotoIdType,
        x.PhotoIdNumber, x.BearerAddress, x.MobileNumber, x.Relationship,
        x.DocumentStorageUri, x.TransactionReference, x.RecordedByUserId, x.RecordedAtUtc);

    private static CustomerPhotoArtefactDto MapPhoto(CustomerPhotoArtefact x) => new(
        x.ArtefactId, x.CifNumber, x.AccountNumber, x.SignatoryName,
        x.StorageMediaType, x.StorageUri, x.CompressedSizeBytes, x.ChecksumSha256,
        x.CapturedByUserId, x.CapturedAtUtc);

    private static SignatureViewAuditDto MapSignatureView(SignatureViewAuditLog x) => new(
        x.LogId, x.AccountNumber, x.CustomerCif, x.SignatureId, x.ViewedByUserId,
        x.BranchCode, x.SourceWorkstationIp, x.WorkstationId, x.ViewedAtUtc);

    private static CustomerProfileChangeLogDto MapChangeLog(CustomerProfileChangeLog x) => new(
        x.ChangeLogId, x.CifNumber, x.Category, x.FieldName, x.PreviousValue, x.NewValue,
        x.Reason, x.ModifiedByUserId, x.ApprovedByCheckerId, x.WorkstationIp, x.ChangedAtUtc);
}
