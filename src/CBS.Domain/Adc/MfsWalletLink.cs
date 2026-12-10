using System.Text.RegularExpressions;
using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Adc;

/// <summary>
/// Entity representing a linked MFS (bKash/Nagad/Rocket/Upay), E-Wallet, or Binimoy (IDTP) profile (BRPD 7.1-c, h, m).
/// Validates Bangladesh mobile numbers or Binimoy Virtual IDs (VID) and enforces daily/monthly channel limits.
/// </summary>
public sealed class MfsWalletLink : Entity<string>
{
    public string LinkId => Id;
    public string CifNumber { get; private set; } = null!;
    public AccountNumber AccountNumber { get; private set; } = null!;
    public MfsProviderType Provider { get; private set; }
    public string WalletIdentifier { get; private set; } = null!;
    public string MaskedWalletIdentifier { get; private set; } = null!;
    public decimal DailyTransferLimit { get; private set; }
    public decimal DailyTransferUsed { get; private set; }
    public decimal MonthlyTransferLimit { get; private set; }
    public decimal MonthlyTransferUsed { get; private set; }
    public DateOnly LastResetDate { get; private set; }
    public bool IsVerified { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private MfsWalletLink() : base(string.Empty) { }

    public MfsWalletLink(
        string linkId,
        string cifNumber,
        AccountNumber accountNumber,
        MfsProviderType provider,
        string walletIdentifier,
        decimal dailyTransferLimit = 50000m,
        decimal monthlyTransferLimit = 300000m) : base(linkId.Trim().ToUpperInvariant())
    {
        if (string.IsNullOrWhiteSpace(linkId))
            throw new ArgumentException("Link ID is required.", nameof(linkId));
        if (string.IsNullOrWhiteSpace(cifNumber))
            throw new ArgumentException("CIF Number is required.", nameof(cifNumber));
        if (dailyTransferLimit <= 0 || monthlyTransferLimit < dailyTransferLimit)
            throw new ArgumentException("Daily and monthly transfer limits must be valid and monthly >= daily.");

        var normalized = walletIdentifier.Trim();
        ValidateWalletIdentifier(provider, normalized);

        CifNumber = cifNumber.Trim().ToUpperInvariant();
        AccountNumber = accountNumber;
        Provider = provider;
        WalletIdentifier = normalized;
        MaskedWalletIdentifier = MaskIdentifier(provider, normalized);
        DailyTransferLimit = dailyTransferLimit;
        DailyTransferUsed = 0m;
        MonthlyTransferLimit = monthlyTransferLimit;
        MonthlyTransferUsed = 0m;
        LastResetDate = DateOnly.FromDateTime(DateTime.UtcNow);
        IsVerified = true;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void ValidateAndConsumeLimit(decimal amount, DateOnly businessDate)
    {
        if (!IsActive || !IsVerified)
            throw new InvalidOperationException($"MFS/IDTP wallet link '{LinkId}' is inactive or unverified.");
        if (amount <= 0)
            throw new ArgumentException("Transfer amount must be positive.", nameof(amount));

        if (businessDate > LastResetDate)
        {
            if (businessDate.Year != LastResetDate.Year || businessDate.Month != LastResetDate.Month)
                MonthlyTransferUsed = 0m;

            DailyTransferUsed = 0m;
            LastResetDate = businessDate;
        }

        if (DailyTransferUsed + amount > DailyTransferLimit)
            throw new InvalidOperationException($"{Provider} daily transfer limit ({DailyTransferLimit:N2}) exceeded.");
        if (MonthlyTransferUsed + amount > MonthlyTransferLimit)
            throw new InvalidOperationException($"{Provider} monthly transfer limit ({MonthlyTransferLimit:N2}) exceeded.");

        DailyTransferUsed += amount;
        MonthlyTransferUsed += amount;
    }

    public void Deactivate() => IsActive = false;

    public static void ValidateWalletIdentifier(MfsProviderType provider, string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier))
            throw new ArgumentException("Wallet identifier is required.", nameof(identifier));

        if (provider == MfsProviderType.BinimoyIdtp)
        {
            if (!Regex.IsMatch(identifier, @"^[A-Za-z0-9._-]{3,40}@[A-Za-z0-9.-]{2,30}$"))
                throw new ArgumentException($"Invalid Binimoy IDTP Virtual ID '{identifier}'. Expected format like 'user@binimoy'.", nameof(identifier));
            return;
        }

        if (!Regex.IsMatch(identifier, @"^01[3-9]\d{8}$"))
            throw new ArgumentException($"Invalid Bangladesh MFS mobile wallet number '{identifier}'. Expected 11-digit '01XXXXXXXXX'.", nameof(identifier));
    }

    private static string MaskIdentifier(MfsProviderType provider, string identifier)
    {
        if (provider == MfsProviderType.BinimoyIdtp)
        {
            var atIndex = identifier.IndexOf('@');
            if (atIndex > 2)
                return $"{identifier[..2]}***{identifier[atIndex..]}";
            return $"***{identifier[atIndex..]}";
        }

        return identifier.Length == 11 ? $"{identifier[..3]}****{identifier[^4..]}" : "****";
    }
}
