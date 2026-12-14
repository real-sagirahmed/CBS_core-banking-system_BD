using CBS.Domain.Common;
using CBS.Domain.Enums;

namespace CBS.Domain.Customers;

/// <summary>
/// Customer or Signatory Photograph Artefact with defined storage media tier (BRPD 8.1.1-f, 8.1.12-a, d).
/// </summary>
public sealed class CustomerPhotoArtefact : Entity<string>
{
    public string ArtefactId => Id;
    public string CifNumber { get; private set; } = null!;
    public string? AccountNumber { get; private set; }
    public string SignatoryName { get; private set; } = null!;
    public ArtefactStorageMediaType StorageMediaType { get; private set; }
    public string StorageUri { get; private set; } = null!;
    public long CompressedSizeBytes { get; private set; }
    public string ChecksumSha256 { get; private set; } = null!;
    public string CapturedByUserId { get; private set; } = null!;
    public DateTime CapturedAtUtc { get; private set; }

    private CustomerPhotoArtefact() : base(string.Empty) { }

    public CustomerPhotoArtefact(
        string artefactId,
        string cifNumber,
        string? accountNumber,
        string signatoryName,
        ArtefactStorageMediaType storageMediaType,
        string storageUri,
        long compressedSizeBytes,
        string checksumSha256,
        string capturedByUserId)
        : base(artefactId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(cifNumber))
            throw new ArgumentException("CIF Number is required.", nameof(cifNumber));
        if (string.IsNullOrWhiteSpace(signatoryName))
            throw new ArgumentException("Signatory name is required.", nameof(signatoryName));
        if (string.IsNullOrWhiteSpace(storageUri))
            throw new ArgumentException("Storage URI is required (BRPD 8.1.1-f).", nameof(storageUri));
        if (compressedSizeBytes <= 0)
            throw new ArgumentException("Compressed size bytes must be positive.", nameof(compressedSizeBytes));
        if (string.IsNullOrWhiteSpace(checksumSha256))
            throw new ArgumentException("SHA-256 checksum is required.", nameof(checksumSha256));

        CifNumber = cifNumber.Trim().ToUpperInvariant();
        AccountNumber = accountNumber?.Trim();
        SignatoryName = signatoryName.Trim();
        StorageMediaType = storageMediaType;
        StorageUri = storageUri.Trim();
        CompressedSizeBytes = compressedSizeBytes;
        ChecksumSha256 = checksumSha256.Trim().ToUpperInvariant();
        CapturedByUserId = string.IsNullOrWhiteSpace(capturedByUserId) ? "KYC-OFFICER" : capturedByUserId.Trim();
        CapturedAtUtc = DateTime.UtcNow;
    }
}

/// <summary>
/// Immutable Signature View Audit Trail tracking User ID, Timestamp, Workstation IP &amp; Workstation ID (BRPD 8.1.12-e, g, h).
/// </summary>
public sealed class SignatureViewAuditLog : Entity<string>
{
    public string LogId => Id;
    public string AccountNumber { get; private set; } = null!;
    public string CustomerCif { get; private set; } = null!;
    public Guid? SignatureId { get; private set; }
    public string ViewedByUserId { get; private set; } = null!;
    public string BranchCode { get; private set; } = null!;
    public string SourceWorkstationIp { get; private set; } = null!;
    public string WorkstationId { get; private set; } = null!;
    public DateTime ViewedAtUtc { get; private set; }

    private SignatureViewAuditLog() : base(string.Empty) { }

    public SignatureViewAuditLog(
        string logId,
        string accountNumber,
        string customerCif,
        Guid? signatureId,
        string viewedByUserId,
        string branchCode,
        string sourceWorkstationIp,
        string workstationId)
        : base(logId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account Number is required for account-wise signature audit (BRPD 8.1.12-e).", nameof(accountNumber));
        if (string.IsNullOrWhiteSpace(viewedByUserId))
            throw new ArgumentException("ViewedByUserId is required (BRPD 8.1.12-h).", nameof(viewedByUserId));
        if (string.IsNullOrWhiteSpace(sourceWorkstationIp))
            throw new ArgumentException("Source workstation IP is required (BRPD 8.1.12-h).", nameof(sourceWorkstationIp));
        if (string.IsNullOrWhiteSpace(workstationId))
            throw new ArgumentException("Workstation ID is required (BRPD 8.1.12-h).", nameof(workstationId));

        AccountNumber = accountNumber.Trim();
        CustomerCif = customerCif.Trim().ToUpperInvariant();
        SignatureId = signatureId;
        ViewedByUserId = viewedByUserId.Trim();
        BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim();
        SourceWorkstationIp = sourceWorkstationIp.Trim();
        WorkstationId = workstationId.Trim();
        ViewedAtUtc = DateTime.UtcNow;
    }
}

/// <summary>
/// Immutable Customer Profile Change History Log preserving previous and new field states (BRPD 8.1.2-x, 8.1.17-ii).
/// </summary>
public sealed class CustomerProfileChangeLog : Entity<string>
{
    public string ChangeLogId => Id;
    public string CifNumber { get; private set; } = null!;
    public CustomerChangeCategory Category { get; private set; }
    public string FieldName { get; private set; } = null!;
    public string? PreviousValue { get; private set; }
    public string? NewValue { get; private set; }
    public string Reason { get; private set; } = null!;
    public string ModifiedByUserId { get; private set; } = null!;
    public string? ApprovedByCheckerId { get; private set; }
    public string WorkstationIp { get; private set; } = null!;
    public DateTime ChangedAtUtc { get; private set; }

    private CustomerProfileChangeLog() : base(string.Empty) { }

    public CustomerProfileChangeLog(
        string changeLogId,
        string cifNumber,
        CustomerChangeCategory category,
        string fieldName,
        string? previousValue,
        string? newValue,
        string reason,
        string modifiedByUserId,
        string? approvedByCheckerId = null,
        string workstationIp = "127.0.0.1")
        : base(changeLogId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(cifNumber))
            throw new ArgumentException("CIF Number is required.", nameof(cifNumber));
        if (string.IsNullOrWhiteSpace(fieldName))
            throw new ArgumentException("Field name is required.", nameof(fieldName));
        if (string.IsNullOrWhiteSpace(modifiedByUserId))
            throw new ArgumentException("ModifiedByUserId is required.", nameof(modifiedByUserId));

        CifNumber = cifNumber.Trim().ToUpperInvariant();
        Category = category;
        FieldName = fieldName.Trim();
        PreviousValue = previousValue;
        NewValue = newValue;
        Reason = string.IsNullOrWhiteSpace(reason) ? "Customer Request" : reason.Trim();
        ModifiedByUserId = modifiedByUserId.Trim();
        ApprovedByCheckerId = approvedByCheckerId?.Trim();
        WorkstationIp = string.IsNullOrWhiteSpace(workstationIp) ? "127.0.0.1" : workstationIp.Trim();
        ChangedAtUtc = DateTime.UtcNow;
    }
}
