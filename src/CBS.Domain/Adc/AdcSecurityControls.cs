using System.Security.Cryptography;
using System.Text;
using CBS.Domain.Common;
using CBS.Domain.Enums;

namespace CBS.Domain.Adc;

/// <summary>
/// Dynamic non-replicable MFA/OTP challenge (BRPD 7.2.1-xi, xv) with failed-attempt lockout (BRPD 7.2.1-xii).
/// </summary>
public sealed class AdcMfaChallenge : Entity<string>
{
    public string ChallengeId => Id;
    public string CifNumber { get; private set; } = null!;
    public AdcChannelType ChannelType { get; private set; }
    public MfaDeliveryChannel DeliveryChannel { get; private set; }
    public string MaskedDestination { get; private set; } = null!;
    public string OtpHash { get; private set; } = null!;
    public int FailedAttempts { get; private set; }
    public int MaxAttempts { get; private set; }
    public bool IsVerified { get; private set; }
    public bool IsLocked { get; private set; }
    public DateTime IssuedAtUtc { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }

    private AdcMfaChallenge() : base(string.Empty) { }

    public AdcMfaChallenge(
        string challengeId,
        string cifNumber,
        AdcChannelType channelType,
        MfaDeliveryChannel deliveryChannel,
        string maskedDestination,
        string plainOtp,
        int expiryMinutes = 3,
        int maxAttempts = 3) : base(challengeId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(plainOtp) || plainOtp.Length < 4)
            throw new ArgumentException("OTP must be at least 4 characters.", nameof(plainOtp));

        CifNumber = cifNumber.Trim().ToUpperInvariant();
        ChannelType = channelType;
        DeliveryChannel = deliveryChannel;
        MaskedDestination = maskedDestination.Trim();
        OtpHash = HashOtp(plainOtp);
        FailedAttempts = 0;
        MaxAttempts = Math.Max(1, maxAttempts);
        IsVerified = false;
        IsLocked = false;
        IssuedAtUtc = DateTime.UtcNow;
        ExpiresAtUtc = IssuedAtUtc.AddMinutes(Math.Max(1, expiryMinutes));
    }

    public bool Verify(string providedOtp, DateTime utcNow)
    {
        if (IsLocked)
            throw new InvalidOperationException("Security Invariant Violation [BRPD 7.2.1-xii]: MFA challenge is locked due to maximum failed attempts.");
        if (IsVerified)
            throw new InvalidOperationException("MFA challenge has already been consumed.");
        if (utcNow > ExpiresAtUtc)
            throw new InvalidOperationException("MFA OTP challenge has expired.");

        if (HashOtp(providedOtp) == OtpHash)
        {
            IsVerified = true;
            return true;
        }

        FailedAttempts++;
        if (FailedAttempts >= MaxAttempts)
            IsLocked = true;

        return false;
    }

    private static string HashOtp(string otp)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(otp.Trim()));
        return Convert.ToHexString(bytes);
    }
}

/// <summary>
/// ADC online session tracking for Bangladesh Bank ICT Security Guideline inactivity timeout &amp; lockout (BRPD 7.2.1-xii, xiv).
/// </summary>
public sealed class AdcSecuritySession : Entity<string>
{
    public string SessionId => Id;
    public string CifNumber { get; private set; } = null!;
    public AdcChannelType ChannelType { get; private set; }
    public int InactivityTimeoutMinutes { get; private set; }
    public int FailedLoginCount { get; private set; }
    public int MaxFailedLogins { get; private set; }
    public AdcSecuritySessionStatus Status { get; private set; }
    public DateTime StartedAtUtc { get; private set; }
    public DateTime LastActivityAtUtc { get; private set; }
    public DateTime? TerminatedAtUtc { get; private set; }

    private AdcSecuritySession() : base(string.Empty) { }

    public AdcSecuritySession(
        string sessionId,
        string cifNumber,
        AdcChannelType channelType,
        int inactivityTimeoutMinutes = 10,
        int maxFailedLogins = 3) : base(sessionId.Trim().ToUpperInvariant())
    {
        CifNumber = cifNumber.Trim().ToUpperInvariant();
        ChannelType = channelType;
        InactivityTimeoutMinutes = Math.Clamp(inactivityTimeoutMinutes, 1, 60);
        MaxFailedLogins = Math.Clamp(maxFailedLogins, 1, 10);
        Status = AdcSecuritySessionStatus.Active;
        StartedAtUtc = DateTime.UtcNow;
        LastActivityAtUtc = StartedAtUtc;
    }

    public bool RecordActivityOrTimeout(DateTime utcNow)
    {
        if (Status != AdcSecuritySessionStatus.Active)
            return false;

        if ((utcNow - LastActivityAtUtc).TotalMinutes > InactivityTimeoutMinutes)
        {
            Status = AdcSecuritySessionStatus.TimedOut;
            TerminatedAtUtc = utcNow;
            return false;
        }

        LastActivityAtUtc = utcNow;
        return true;
    }

    public void RecordFailedLogin(DateTime utcNow)
    {
        FailedLoginCount++;
        if (FailedLoginCount >= MaxFailedLogins)
        {
            Status = AdcSecuritySessionStatus.LockedOut;
            TerminatedAtUtc = utcNow;
        }
    }
}

/// <summary>
/// Call Center Customer Service Desk Ticket / Dispute entity (BRPD 7.1-i, 7.2.1-xix).
/// </summary>
public sealed class CallCenterServiceTicket : Entity<string>
{
    public string TicketId => Id;
    public string CifNumber { get; private set; } = null!;
    public string? AccountNumber { get; private set; }
    public CallCenterTicketCategory Category { get; private set; }
    public string Description { get; private set; } = null!;
    public string? RelatedRrn { get; private set; }
    public CallCenterTicketStatus Status { get; private set; }
    public string? ResolutionNotes { get; private set; }
    public string AssignedAgentId { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? ResolvedAtUtc { get; private set; }

    private CallCenterServiceTicket() : base(string.Empty) { }

    public CallCenterServiceTicket(
        string ticketId,
        string cifNumber,
        string? accountNumber,
        CallCenterTicketCategory category,
        string description,
        string? relatedRrn,
        string assignedAgentId) : base(ticketId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(cifNumber))
            throw new ArgumentException("CIF Number is required.", nameof(cifNumber));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Ticket description is required.", nameof(description));

        CifNumber = cifNumber.Trim().ToUpperInvariant();
        AccountNumber = accountNumber?.Trim();
        Category = category;
        Description = description.Trim();
        RelatedRrn = relatedRrn?.Trim();
        AssignedAgentId = string.IsNullOrWhiteSpace(assignedAgentId) ? "CALLCENTER-AGENT-01" : assignedAgentId.Trim();
        Status = CallCenterTicketStatus.Open;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Resolve(string resolutionNotes, bool escalate = false)
    {
        if (string.IsNullOrWhiteSpace(resolutionNotes))
            throw new ArgumentException("Resolution notes are required.", nameof(resolutionNotes));

        ResolutionNotes = resolutionNotes.Trim();
        Status = escalate ? CallCenterTicketStatus.Escalated : CallCenterTicketStatus.Resolved;
        ResolvedAtUtc = DateTime.UtcNow;
    }
}
