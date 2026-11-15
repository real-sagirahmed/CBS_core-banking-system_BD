using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.TradeFinance;

/// <summary>
/// Export Regulatory (EXP) Form Tracking Aggregate Root conforming to Bangladesh Bank Foreign Exchange Guidelines
/// and BRPD Circular 12, Clauses 5.2.1, 5.2.2, 5.2.7, 5.2.10.
/// Enforces:
/// 1. 3-Phase EXP Lifecycle (Phase 1: Issued/Certified -> Phase 2: Customs Endorsed -> Phase 3: Proceeds Realized) [BRPD 5.2.7].
/// 2. Mandatory 120-day (4 months) regulatory realization deadline from date of shipment [BRPD 5.2.10].
/// 3. In-code architectural decision lock: An EXP cannot skip Phase 2 to ensure shipping document verification.
/// </summary>
public sealed class ExpRegulatoryTracking : AggregateRoot<string>
{
    public string ExpNumber => Id;
    public string BranchCode { get; private set; } = null!;
    public string ExportLcOrContractNumber { get; private set; } = null!;
    public Guid ExporterCustomerId { get; private set; }
    public string DestinationCountry { get; private set; } = null!;
    public Money InvoiceAmount { get; private set; } = null!;
    public Money RealizedAmount { get; private set; } = null!;
    public DateTime ShipmentDate { get; private set; }
    public DateTime RealizationDeadlineDate { get; private set; }
    public DateTime? FullyRealizedAtUtc { get; private set; }
    public ExpTrackingStatus Status { get; private set; }
    public ExpPhase Phase { get; private set; }
    public bool ReportedToBangladeshBank { get; private set; }
    public string MakerUserId { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }

    // Phase 1 (Certification) Details (BRPD 5.2.2-iii, 5.2.7)
    public string? CommodityDescription { get; private set; }
    public string? PortOfShipment { get; private set; }
    public string? PortOfDestination { get; private set; }
    public string? UnitOfMeasurement { get; private set; }
    public decimal Quantity { get; private set; }
    public DateTime? CertifiedAtUtc { get; private set; }
    public string? CertifierUserId { get; private set; }

    // Phase 2 (Customs Shipping Endorsement) Details (BRPD 5.2.2, 5.2.7)
    public string? CustomsShippingBillNumber { get; private set; }
    public DateTime? CustomsEndorsementDate { get; private set; }
    public string? BillOfLadingOrAirwayNumber { get; private set; }
    public string? CarrierVesselName { get; private set; }
    public Money? ShippedGrossInvoiceValue { get; private set; }
    public DateTime? EndorsedAtUtc { get; private set; }
    public string? EndorserUserId { get; private set; }

    // Phase 3 (Proceeds Realization & PRC Link) Details (BRPD 5.2.7, 5.2.9)
    public string? LinkedPrcNumber { get; private set; }

    #pragma warning disable CS8618
    private ExpRegulatoryTracking() : base(string.Empty) { }
    #pragma warning restore CS8618

    private ExpRegulatoryTracking(string expNumber) : base(expNumber) { }

    /// <summary>
    /// Phase 1: Certifies and issues EXP form by the bank prior to shipment (BRPD 5.2.2-iii, 5.2.7).
    /// </summary>
    public static ExpRegulatoryTracking IssuePhase1Certify(
        string expNumber,
        string exportLcOrContractNumber,
        Guid exporterCustomerId,
        string destinationCountry,
        string commodityDescription,
        string portOfShipment,
        string portOfDestination,
        string unitOfMeasurement,
        decimal quantity,
        Money invoiceAmount,
        string certifierUserId,
        string branchCode = "001")
    {
        if (string.IsNullOrWhiteSpace(expNumber))
            throw new ArgumentException("EXP Number is required.", nameof(expNumber));
        if (string.IsNullOrWhiteSpace(exportLcOrContractNumber))
            throw new ArgumentException("Export LC or Contract Number is required.", nameof(exportLcOrContractNumber));
        if (string.IsNullOrWhiteSpace(destinationCountry))
            throw new ArgumentException("Destination country is required.", nameof(destinationCountry));
        if (string.IsNullOrWhiteSpace(certifierUserId))
            throw new ArgumentException("Certifier user ID is required.", nameof(certifierUserId));
        if (invoiceAmount.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(invoiceAmount), "Invoice amount must be positive.");

        return new ExpRegulatoryTracking(expNumber.Trim())
        {
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim(),
            ExportLcOrContractNumber = exportLcOrContractNumber.Trim(),
            ExporterCustomerId = exporterCustomerId,
            DestinationCountry = destinationCountry.Trim().ToUpperInvariant(),
            InvoiceAmount = invoiceAmount,
            RealizedAmount = Money.Zero(invoiceAmount.Currency),
            ShipmentDate = DateTime.UtcNow.Date,
            RealizationDeadlineDate = DateTime.UtcNow.Date.AddDays(120),
            Status = ExpTrackingStatus.InTransit,
            Phase = ExpPhase.Phase1_Certified,
            ReportedToBangladeshBank = false,
            MakerUserId = certifierUserId.Trim(),
            CommodityDescription = commodityDescription?.Trim(),
            PortOfShipment = portOfShipment?.Trim(),
            PortOfDestination = portOfDestination?.Trim(),
            UnitOfMeasurement = unitOfMeasurement?.Trim(),
            Quantity = quantity,
            CertifiedAtUtc = DateTime.UtcNow,
            CertifierUserId = certifierUserId.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Backward-compatible registration factory method.
    /// </summary>
    public static ExpRegulatoryTracking Register(
        string expNumber,
        string exportLcOrContractNumber,
        Guid exporterCustomerId,
        string destinationCountry,
        Money invoiceAmount,
        DateTime shipmentDate,
        string makerUserId,
        string branchCode = "001")
    {
        if (string.IsNullOrWhiteSpace(expNumber))
            throw new ArgumentException("EXP Number is required.", nameof(expNumber));
        if (string.IsNullOrWhiteSpace(exportLcOrContractNumber))
            throw new ArgumentException("Export LC or Contract Number is required.", nameof(exportLcOrContractNumber));
        if (string.IsNullOrWhiteSpace(destinationCountry))
            throw new ArgumentException("Destination country is required.", nameof(destinationCountry));
        if (string.IsNullOrWhiteSpace(makerUserId))
            throw new ArgumentException("Maker user ID is required.", nameof(makerUserId));

        var deadline = shipmentDate.Date.AddDays(120);

        return new ExpRegulatoryTracking(expNumber.Trim())
        {
            ExportLcOrContractNumber = exportLcOrContractNumber.Trim(),
            ExporterCustomerId = exporterCustomerId,
            DestinationCountry = destinationCountry.Trim().ToUpperInvariant(),
            InvoiceAmount = invoiceAmount,
            RealizedAmount = Money.Zero(invoiceAmount.Currency),
            ShipmentDate = shipmentDate.Date,
            RealizationDeadlineDate = deadline,
            Status = ExpTrackingStatus.InTransit,
            Phase = ExpPhase.Phase2_CustomsEndorsed,
            ReportedToBangladeshBank = false,
            MakerUserId = makerUserId.Trim(),
            BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "001" : branchCode.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Phase 2: Endorses customs shipment upon exporter submission of original shipping documents (BRPD 5.2.2, 5.2.7).
    /// </summary>
    public void EndorseCustomsShippingPhase2(
        string customsShippingBillNumber,
        DateTime customsEndorsementDate,
        string billOfLadingOrAirwayNumber,
        string carrierVesselName,
        Money shippedGrossInvoiceValue,
        string endorserUserId)
    {
        if (Phase != ExpPhase.Phase1_Certified)
        {
            throw new InvalidOperationException($"Regulatory Invariant Violation [BRPD 5.2.7]: Cannot endorse customs shipping for EXP in phase '{Phase}'. Expected Phase1_Certified.");
        }

        if (string.IsNullOrWhiteSpace(customsShippingBillNumber))
            throw new ArgumentException("Customs Shipping Bill Number is required.", nameof(customsShippingBillNumber));
        if (string.IsNullOrWhiteSpace(billOfLadingOrAirwayNumber))
            throw new ArgumentException("Bill of Lading or Airway Bill Number is required.", nameof(billOfLadingOrAirwayNumber));
        if (string.IsNullOrWhiteSpace(endorserUserId))
            throw new ArgumentException("Endorser User ID is required.", nameof(endorserUserId));

        CustomsShippingBillNumber = customsShippingBillNumber.Trim().ToUpperInvariant();
        CustomsEndorsementDate = customsEndorsementDate.Date;
        BillOfLadingOrAirwayNumber = billOfLadingOrAirwayNumber.Trim().ToUpperInvariant();
        CarrierVesselName = carrierVesselName?.Trim();
        ShippedGrossInvoiceValue = shippedGrossInvoiceValue;
        ShipmentDate = customsEndorsementDate.Date;
        RealizationDeadlineDate = customsEndorsementDate.Date.AddDays(120);
        EndorsedAtUtc = DateTime.UtcNow;
        EndorserUserId = endorserUserId.Trim();
        Phase = ExpPhase.Phase2_CustomsEndorsed;
    }

    /// <summary>
    /// Phase 3: Records realization of export proceeds received through Nostro settlement and links PRC (BRPD 5.2.7, 5.2.9).
    /// </summary>
    public void RecordProceedsRealizationPhase3(Money receivedAmount, string prcNumber)
    {
        if (Phase != ExpPhase.Phase2_CustomsEndorsed)
        {
            throw new InvalidOperationException($"Regulatory Invariant Violation [BRPD 5.2.7]: Cannot record proceeds realization for EXP in phase '{Phase}'. Expected Phase2_CustomsEndorsed.");
        }

        RecordRealization(receivedAmount);
        LinkedPrcNumber = prcNumber.Trim().ToUpperInvariant();

        if (RealizedAmount.Amount >= InvoiceAmount.Amount)
        {
            Phase = ExpPhase.Phase3_ProceedsRealized;
        }
    }

    /// <summary>
    /// Records realization of export proceeds received through Nostro settlement.
    /// </summary>
    public void RecordRealization(Money receivedAmount)
    {
        if (Status == ExpTrackingStatus.Realized)
            throw new InvalidOperationException("Export proceeds for this EXP are already fully realized.");

        if (receivedAmount.Currency != InvoiceAmount.Currency)
            throw new InvalidOperationException("Realization currency must match EXP invoice currency.");

        var newTotal = RealizedAmount.Amount + receivedAmount.Amount;
        if (newTotal > InvoiceAmount.Amount)
            throw new InvalidOperationException($"Realization amount ({newTotal}) cannot exceed total invoice value ({InvoiceAmount.Amount}).");

        RealizedAmount = new Money(newTotal, InvoiceAmount.Currency);

        if (RealizedAmount.Amount >= InvoiceAmount.Amount)
        {
            Status = ExpTrackingStatus.Realized;
            Phase = ExpPhase.Phase3_ProceedsRealized;
            FullyRealizedAtUtc = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Evaluates whether the EXP is overdue as per statutory 120-day rule (BRPD 5.2.10).
    /// </summary>
    public bool EvaluateOverdueStatus(DateTime evaluationDate)
    {
        if (Status == ExpTrackingStatus.Realized)
            return false;

        if (evaluationDate.Date > RealizationDeadlineDate)
        {
            Status = ExpTrackingStatus.OverdueReportedToBangladeshBank;
            ReportedToBangladeshBank = true;
            return true;
        }

        return false;
    }
}
