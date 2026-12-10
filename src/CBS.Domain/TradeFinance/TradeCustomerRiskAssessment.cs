using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

// ARCHITECTURAL INTENT: Quantitative Trade Customer Risk Scoring Model Aggregate Root
// per Bangladesh Bank BRPD Circular No. 12 (Module 5.7.2) & BFIU TBML Guidelines.
public sealed class TradeCustomerRiskAssessment : AggregateRoot<Guid>
{
    public CifNumber CustomerCif { get; private set; } = null!;
    public int JurisdictionScore { get; private set; }
    public int CommodityScore { get; private set; }
    public int VolumeUtilizationScore { get; private set; }
    public int AlertHistoryScore { get; private set; }
    public int TotalScore { get; private set; }
    public TbmlRiskRating RiskRating { get; private set; }
    public string AssessmentNarrative { get; private set; } = null!;
    public string AssessedByUserId { get; private set; } = null!;
    public DateTime AssessedAtUtc { get; private set; }

    #pragma warning disable CS8618
    private TradeCustomerRiskAssessment() : base(Guid.Empty) { }
    #pragma warning restore CS8618

    private TradeCustomerRiskAssessment(
        Guid id,
        CifNumber customerCif,
        int jurisdictionScore,
        int commodityScore,
        int volumeUtilizationScore,
        int alertHistoryScore,
        string assessmentNarrative,
        string assessedByUserId)
        : base(id)
    {
        ArgumentNullException.ThrowIfNull(customerCif, nameof(customerCif));

        CustomerCif = customerCif;
        JurisdictionScore = Math.Clamp(jurisdictionScore, 0, 30);
        CommodityScore = Math.Clamp(commodityScore, 0, 25);
        VolumeUtilizationScore = Math.Clamp(volumeUtilizationScore, 0, 20);
        AlertHistoryScore = Math.Clamp(alertHistoryScore, 0, 25);
        TotalScore = JurisdictionScore + CommodityScore + VolumeUtilizationScore + AlertHistoryScore;
        RiskRating = TotalScore switch
        {
            >= 80 => TbmlRiskRating.ExtremeHit,
            >= 56 => TbmlRiskRating.High,
            >= 26 => TbmlRiskRating.Medium,
            _ => TbmlRiskRating.Low
        };
        AssessmentNarrative = assessmentNarrative.Trim();
        AssessedByUserId = string.IsNullOrWhiteSpace(assessedByUserId) ? "SYSTEM" : assessedByUserId.Trim();
        AssessedAtUtc = DateTime.UtcNow;
    }

    public static TradeCustomerRiskAssessment Calculate(
        CifNumber customerCif,
        bool hasHighRiskCountryExposure,
        bool hasDualUseCommodityExposure,
        decimal ttpUtilizationPercent,
        int activeAlertCount,
        int escalatedAlertCount,
        string assessedByUserId)
    {
        int jurisdictionScore = hasHighRiskCountryExposure ? 30 : 8;
        int commodityScore = hasDualUseCommodityExposure ? 25 : 6;
        int volumeScore = ttpUtilizationPercent switch
        {
            >= 100m => 20,
            >= 80m => 14,
            >= 50m => 8,
            _ => 3
        };
        int alertScore = Math.Min(25, (activeAlertCount * 6) + (escalatedAlertCount * 12));

        string narrative =
            $"Jurisdiction={jurisdictionScore}/30, Commodity={commodityScore}/25, VolumeUtil={volumeScore}/20 ({ttpUtilizationPercent:N1}%), Alerts={alertScore}/25 (Active={activeAlertCount}, Escalated={escalatedAlertCount}).";

        return new TradeCustomerRiskAssessment(
            Guid.NewGuid(),
            customerCif,
            jurisdictionScore,
            commodityScore,
            volumeScore,
            alertScore,
            narrative,
            assessedByUserId);
    }
}
