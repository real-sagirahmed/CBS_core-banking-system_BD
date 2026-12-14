using CBS.Domain.Common;
using CBS.Domain.Enums;

namespace CBS.Domain.Customers;

/// <summary>
/// Formal Customer &amp; Related-Party Co-relation Link (BRPD Circular 12/2024 Module 8 Intro, 8.1.1-c, 8.1.18-i).
/// Links Nominee, Introducer, Guarantor, Grantor, LegalGuardian, PowerOfAttorney, Director, and BeneficialOwner.
/// </summary>
public sealed class CustomerRelationshipLink : Entity<string>
{
    public string LinkId => Id;
    public string PrimaryCifNumber { get; private set; } = null!;
    public string RelatedCifOrPersonId { get; private set; } = null!;
    public string RelatedPartyName { get; private set; } = null!;
    public string? RelatedPartyNid { get; private set; }
    public CustomerRelationshipType RelationshipType { get; private set; }
    public string? AccountNumber { get; private set; }
    public decimal? ShareOrAllocationPercent { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private CustomerRelationshipLink() : base(string.Empty) { }

    public CustomerRelationshipLink(
        string linkId,
        string primaryCifNumber,
        string relatedCifOrPersonId,
        string relatedPartyName,
        string? relatedPartyNid,
        CustomerRelationshipType relationshipType,
        string? accountNumber = null,
        decimal? shareOrAllocationPercent = null)
        : base(linkId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(primaryCifNumber))
            throw new ArgumentException("Primary CIF Number is required.", nameof(primaryCifNumber));
        if (string.IsNullOrWhiteSpace(relatedCifOrPersonId))
            throw new ArgumentException("Related CIF or Person ID is required.", nameof(relatedCifOrPersonId));
        if (string.IsNullOrWhiteSpace(relatedPartyName))
            throw new ArgumentException("Related party name is required.", nameof(relatedPartyName));

        var normPrimary = primaryCifNumber.Trim().ToUpperInvariant();
        var normRelated = relatedCifOrPersonId.Trim().ToUpperInvariant();
        if (normPrimary.Equals(normRelated, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"Customer '{normPrimary}' cannot be linked to self as '{relationshipType}'.");

        if (shareOrAllocationPercent.HasValue && (shareOrAllocationPercent.Value < 0m || shareOrAllocationPercent.Value > 100m))
            throw new ArgumentException("Share or Nominee allocation percentage must be between 0 and 100.", nameof(shareOrAllocationPercent));

        PrimaryCifNumber = normPrimary;
        RelatedCifOrPersonId = normRelated;
        RelatedPartyName = relatedPartyName.Trim();
        RelatedPartyNid = relatedPartyNid?.Trim();
        RelationshipType = relationshipType;
        AccountNumber = accountNumber?.Trim();
        ShareOrAllocationPercent = shareOrAllocationPercent;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate() => IsActive = false;
}

/// <summary>
/// Over-the-Counter Third-Party Bearer Information &amp; Document Record (BRPD Circular 12/2024 Module 8.1.11).
/// </summary>
public sealed class TransactionBearerRecord : Entity<string>
{
    public string BearerId => Id;
    public string AccountNumber { get; private set; } = null!;
    public string CustomerCif { get; private set; } = null!;
    public string BearerName { get; private set; } = null!;
    public IdentificationDocumentType PhotoIdType { get; private set; }
    public string PhotoIdNumber { get; private set; } = null!;
    public string BearerAddress { get; private set; } = null!;
    public string MobileNumber { get; private set; } = null!;
    public BearerRelationshipType Relationship { get; private set; }
    public string? DocumentStorageUri { get; private set; }
    public string? TransactionReference { get; private set; }
    public string RecordedByUserId { get; private set; } = null!;
    public DateTime RecordedAtUtc { get; private set; }

    private TransactionBearerRecord() : base(string.Empty) { }

    public TransactionBearerRecord(
        string bearerId,
        string accountNumber,
        string customerCif,
        string bearerName,
        IdentificationDocumentType photoIdType,
        string photoIdNumber,
        string bearerAddress,
        string mobileNumber,
        BearerRelationshipType relationship,
        string recordedByUserId,
        string? documentStorageUri = null,
        string? transactionReference = null)
        : base(bearerId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account Number is required.", nameof(accountNumber));
        if (string.IsNullOrWhiteSpace(customerCif))
            throw new ArgumentException("Customer CIF is required.", nameof(customerCif));
        if (string.IsNullOrWhiteSpace(bearerName))
            throw new ArgumentException("Bearer name is required (BRPD 8.1.11-b).", nameof(bearerName));
        if (string.IsNullOrWhiteSpace(photoIdNumber))
            throw new ArgumentException("Bearer Photo ID number is required (BRPD 8.1.11-a).", nameof(photoIdNumber));
        if (string.IsNullOrWhiteSpace(mobileNumber))
            throw new ArgumentException("Bearer mobile number is required (BRPD 8.1.11-e).", nameof(mobileNumber));
        if (string.IsNullOrWhiteSpace(recordedByUserId))
            throw new ArgumentException("RecordedByUserId is required.", nameof(recordedByUserId));

        AccountNumber = accountNumber.Trim();
        CustomerCif = customerCif.Trim().ToUpperInvariant();
        BearerName = bearerName.Trim();
        PhotoIdType = photoIdType;
        PhotoIdNumber = photoIdNumber.Trim().ToUpperInvariant();
        BearerAddress = bearerAddress?.Trim() ?? string.Empty;
        MobileNumber = mobileNumber.Trim();
        Relationship = relationship;
        DocumentStorageUri = documentStorageUri?.Trim();
        TransactionReference = transactionReference?.Trim();
        RecordedByUserId = recordedByUserId.Trim();
        RecordedAtUtc = DateTime.UtcNow;
    }
}
