using CBS.Domain.Common;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT: Vessel Tracking Audit Trail Aggregate Root
// recording vessel name, IMO number (with 7-digit check-digit validation), flag state, AIS dark gaps,
// ship-to-ship (STS) transfer flags, and port itineraries against trade shipments
// to detect sanctioned vessels or suspicious shipping patterns per Bangladesh Bank BRPD Circular 12 (Module 5.7.5).
public sealed class VesselTrackingRecord : AggregateRoot<Guid>
{
    private static readonly HashSet<string> HighRiskFlagStates = new(StringComparer.OrdinalIgnoreCase)
    {
        "IR", "KP", "SY", "RU", "MM"
    };

    private static readonly HashSet<string> SanctionedOrHighRiskPorts = new(StringComparer.OrdinalIgnoreCase)
    {
        "BANDAR ABBAS", "SEVASTOPOL", "TARTUS", "LATAKIA", "CRIMEA", "NAMPO"
    };

    private static readonly string[] SanctionedVesselNames =
    {
        "NEPTUNE STAR", "PACIFIC GLORY", "CRIMEA STAR"
    };

    public string VesselName { get; private set; } = null!;
    public string ImoNumber { get; private set; } = null!;
    public string FlagCountry { get; private set; } = null!;
    public string LastReportedPort { get; private set; } = null!;
    public string DestinationPort { get; private set; } = null!;
    public bool IsSanctionedOrBlacklisted { get; private set; }
    public string? ShipmentReference { get; private set; }
    public bool IsValidImoChecksum { get; private set; }
    public bool HasAisDarkGap { get; private set; }
    public int AisGapHours { get; private set; }
    public bool HasShipToShipTransfer { get; private set; }
    public string ScreeningProvider { get; private set; } = null!;
    public int MaritimeRiskScore { get; private set; }
    public string? ScreeningNotes { get; private set; }
    public DateTime TrackedAtUtc { get; private set; }
    public string LoggedByUserId { get; private set; } = null!;

    #pragma warning disable CS8618
    private VesselTrackingRecord() : base(Guid.Empty) { }
    #pragma warning restore CS8618

    public VesselTrackingRecord(
        Guid id,
        string vesselName,
        string imoNumber,
        string flagCountry,
        string lastReportedPort,
        string destinationPort,
        bool isSanctionedOrBlacklisted,
        string loggedByUserId,
        string? shipmentReference = null,
        int aisGapHours = 0,
        bool hasShipToShipTransfer = false,
        string screeningProvider = "INTERNAL-LLOYDS-MARITIME-GATEWAY")
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(vesselName))
            throw new ArgumentException("Vessel name is required.", nameof(vesselName));

        if (string.IsNullOrWhiteSpace(imoNumber))
            throw new ArgumentException("IMO number is required.", nameof(imoNumber));

        VesselName = vesselName.Trim().ToUpperInvariant();
        ImoNumber = imoNumber.Trim().ToUpperInvariant();
        FlagCountry = flagCountry.Trim().ToUpperInvariant();
        LastReportedPort = lastReportedPort.Trim().ToUpperInvariant();
        DestinationPort = destinationPort.Trim().ToUpperInvariant();
        ShipmentReference = string.IsNullOrWhiteSpace(shipmentReference) ? null : shipmentReference.Trim().ToUpperInvariant();
        AisGapHours = Math.Max(0, aisGapHours);
        HasAisDarkGap = AisGapHours >= 24;
        HasShipToShipTransfer = hasShipToShipTransfer;
        ScreeningProvider = string.IsNullOrWhiteSpace(screeningProvider)
            ? "INTERNAL-LLOYDS-MARITIME-GATEWAY"
            : screeningProvider.Trim().ToUpperInvariant();

        IsValidImoChecksum = ValidateImoNumber(ImoNumber);

        var notes = new List<string>();
        int riskScore = 0;

        bool nameHit = SanctionedVesselNames.Any(v => VesselName.Contains(v, StringComparison.OrdinalIgnoreCase)) ||
                       VesselName.Contains("CRIMEA", StringComparison.OrdinalIgnoreCase);
        bool flagHit = HighRiskFlagStates.Contains(FlagCountry);
        bool portHit = SanctionedOrHighRiskPorts.Any(p =>
            LastReportedPort.Contains(p, StringComparison.OrdinalIgnoreCase) ||
            DestinationPort.Contains(p, StringComparison.OrdinalIgnoreCase));

        if (nameHit)
        {
            riskScore += 50;
            notes.Add("Sanctioned vessel name match");
        }
        if (flagHit)
        {
            riskScore += 30;
            notes.Add($"High-risk flag state ({FlagCountry})");
        }
        if (portHit)
        {
            riskScore += 40;
            notes.Add("Sanctioned/high-risk port call");
        }
        if (!IsValidImoChecksum)
        {
            riskScore += 25;
            notes.Add("Invalid IMO 7-digit check-digit");
        }
        if (HasAisDarkGap)
        {
            riskScore += 25;
            notes.Add($"AIS transponder dark gap ({AisGapHours}h >= 24h)");
        }
        if (HasShipToShipTransfer)
        {
            riskScore += 25;
            notes.Add("Mid-sea Ship-to-Ship (STS) transfer detected");
        }

        MaritimeRiskScore = Math.Min(100, riskScore);
        IsSanctionedOrBlacklisted = isSanctionedOrBlacklisted || nameHit || flagHit || portHit;
        ScreeningNotes = notes.Count == 0 ? "Clear maritime screening" : string.Join("; ", notes);
        TrackedAtUtc = DateTime.UtcNow;
        LoggedByUserId = string.IsNullOrWhiteSpace(loggedByUserId) ? "OPS_OFFICER01" : loggedByUserId.Trim();
    }

    public static bool ValidateImoNumber(string imoNumber)
    {
        if (string.IsNullOrWhiteSpace(imoNumber))
            return false;

        string digits = imoNumber.Trim().ToUpperInvariant();
        if (digits.StartsWith("IMO", StringComparison.Ordinal))
        {
            digits = digits[3..].Trim();
        }

        if (digits.Length != 7 || !digits.All(char.IsDigit))
            return false;

        int sum = 0;
        for (int i = 0; i < 6; i++)
        {
            int weight = 7 - i;
            sum += (digits[i] - '0') * weight;
        }

        int expectedCheckDigit = sum % 10;
        int actualCheckDigit = digits[6] - '0';
        return expectedCheckDigit == actualCheckDigit;
    }
}
