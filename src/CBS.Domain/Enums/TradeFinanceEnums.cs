namespace CBS.Domain.Enums;

public enum LcType
{
    ImportSight = 1,
    ImportUsance = 2,
    BackToBack = 3,
    ExportMaster = 4
}

public enum LcStatus
{
    Draft = 1,
    SanctionChecked = 2,
    Issued = 3,
    BillLodged = 4,
    Retired = 5,
    Cancelled = 6
}

public enum ShippingGuaranteeStatus
{
    Active = 1,
    ReleasedUponBlSurrender = 2,
    Cancelled = 3
}

public enum ExpTrackingStatus
{
    InTransit = 1,
    Realized = 2,
    OverdueReportedToBangladeshBank = 3
}

public enum Incoterm
{
    FOB = 1,
    CFR = 2,
    CIF = 3,
    EXW = 4,
    FCA = 5,
    CPT = 6,
    CIP = 7,
    DAP = 8,
    DPU = 9,
    DDP = 10
}

public enum TbmlRiskRating
{
    Low = 1,
    Medium = 2,
    High = 3,
    ExtremeHit = 4
}

public enum MasterContractType
{
    ExportLetterOfCredit = 1,
    SalesContract = 2
}

public enum MasterLcStatus
{
    Draft = 1,
    Active = 2,
    Suspended = 3,
    Closed = 4,
    Replaced = 5
}

public enum TbmlAlertType
{
    PriceVarianceOverInvoicing = 1,
    PriceVarianceUnderInvoicing = 2,
    TaxHavenOrHighRiskJurisdiction = 3,
    LandLockedUnusualRoute = 4,
    RoundFigureHighValueAnomaly = 5,
    DualUseGoodsAnomaly = 6,
    UnscrSanctionHit = 7,
    TtpVolumeBreach = 8,
    ThirdPartyPaymentOrRouteMismatch = 9,
    VesselMaritimeAnomaly = 10,
    ExpiredTtpProfile = 11
}

public enum TbmlSeverity
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum TbmlAlertStatus
{
    Active = 1,
    UnderInvestigation = 2,
    EscalatedToCamlco = 3,
    ClearedWithJustification = 4
}

public enum TbmlEscalationLevel
{
    Level1Analyst = 1,
    Level2Compliance = 2,
    Level3Camlco = 3
}

// =========================================================================
// MODULE 5.5 BACK-TO-BACK LC ENUMS (BRPD Circular 12, Clause 5.5.1)
// =========================================================================

public enum B2bTenorType
{
    Sight = 1,
    Usance = 2
}

public enum BackToBackLcStatus
{
    Draft = 1,
    Issued = 2,
    DocumentsReceived = 3,
    Accepted = 4,
    Retired = 5,
    Cancelled = 6
}

public enum B2bDocumentStatus
{
    ReceivedClean = 1,
    Discrepant = 2,
    AcceptedForPayment = 3,
    Retired = 4
}

public enum B2bChargeTier
{
    Standard = 1,
    Preferential = 2
}
