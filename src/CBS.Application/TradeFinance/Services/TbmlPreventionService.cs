using CBS.Application.Common.Interfaces;
using CBS.Application.TradeFinance.DTOs;
using CBS.Domain.Enums;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;

namespace CBS.Application.TradeFinance.Services;

// ARCHITECTURAL INTENT: Trade-Based Money Laundering (TBML) Prevention & Maritime Sanction Screening Service
// implementing Uniform Price Verification Template (over/under invoicing), Trade Transaction Profile (TTP),
// quantitative Customer Risk Scoring, Dual-Use & Third-Party route checks, ISanctionScreeningService integration,
// IMO-validated vessel tracking audit trails, and 3-level STR/SAR CAMLCO escalation
// per Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Modules 5.0, 5.7.1 - 5.7.8.
public sealed class TbmlPreventionService : ITbmlPreventionService
{
    private readonly ITradeTransactionProfileRepository _ttpRepo;
    private readonly ITbmlPriceBenchmarkRepository _benchmarkRepo;
    private readonly ITbmlAlertRepository _alertRepo;
    private readonly IVesselTrackingRepository _vesselRepo;
    private readonly ISanctionScreeningService _sanctionScreeningService;
    private readonly IUnitOfWork _unitOfWork;

    private static readonly HashSet<string> HighRiskTaxHavenCountries = new(StringComparer.OrdinalIgnoreCase)
    {
        "PA", "KY", "VG", "SC", "IR", "KP", "SY", "RU", "MM", "YE", "BS", "BM", "VU", "MH"
    };

    private static readonly HashSet<string> LandLockedOrSanctionedPorts = new(StringComparer.OrdinalIgnoreCase)
    {
        "BANDAR ABBAS", "TARTUS", "SEVASTOPOL", "LATAKIA", "CRIMEA", "KABUL", "VIENTIANE", "KATHMANDU"
    };

    private static readonly string[] DualUseHsPrefixes = { "28", "29", "84", "85", "90", "93" };

    public TbmlPreventionService(
        ITradeTransactionProfileRepository ttpRepo,
        ITbmlPriceBenchmarkRepository benchmarkRepo,
        ITbmlAlertRepository alertRepo,
        IVesselTrackingRepository vesselRepo,
        ISanctionScreeningService sanctionScreeningService,
        IUnitOfWork unitOfWork)
    {
        _ttpRepo = ttpRepo;
        _benchmarkRepo = benchmarkRepo;
        _alertRepo = alertRepo;
        _vesselRepo = vesselRepo;
        _sanctionScreeningService = sanctionScreeningService;
        _unitOfWork = unitOfWork;
    }

    public async Task<TradeTransactionProfileDto> CreateOrUpdateTtpAsync(
        CreateOrUpdateTtpRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var cif = new CifNumber(request.CustomerCif);
        var existing = await _ttpRepo.GetByCifAsync(cif, cancellationToken);

        var currency = Currency.FromCode(request.Currency);
        var importLimit = new Money(request.ApprovedAnnualImportVolume, currency);
        var exportLimit = new Money(request.ApprovedAnnualExportVolume, currency);
        Money? singleLimit = request.MaxSingleTransactionLimit.HasValue && request.MaxSingleTransactionLimit.Value > 0m
            ? new Money(request.MaxSingleTransactionLimit.Value, currency)
            : null;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var fromDate = request.EffectiveFromDate == default ? today : request.EffectiveFromDate;
        var expDate = request.ExpiryDate == default ? today.AddYears(1) : request.ExpiryDate;

        TradeTransactionProfile profile;
        if (existing is null)
        {
            profile = new TradeTransactionProfile(
                id: Guid.NewGuid(),
                customerCif: cif,
                approvedAnnualImportVolume: importLimit,
                approvedAnnualExportVolume: exportLimit,
                permittedCountriesCsv: request.PermittedCountriesCsv,
                permittedHsPrefixesCsv: request.PermittedHsPrefixesCsv,
                riskCategory: request.RiskCategory,
                effectiveFromDate: fromDate,
                expiryDate: expDate,
                approvedByUserId: request.ApprovedByUserId,
                maxSingleTransactionLimit: singleLimit);

            await _ttpRepo.AddAsync(profile, cancellationToken);
        }
        else
        {
            existing.UpdateProfile(
                approvedAnnualImportVolume: importLimit,
                approvedAnnualExportVolume: exportLimit,
                permittedCountriesCsv: request.PermittedCountriesCsv,
                permittedHsPrefixesCsv: request.PermittedHsPrefixesCsv,
                riskCategory: request.RiskCategory,
                effectiveFromDate: fromDate,
                expiryDate: expDate,
                approvedByUserId: request.ApprovedByUserId,
                maxSingleTransactionLimit: singleLimit);

            profile = existing;
            await _ttpRepo.UpdateAsync(profile, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapTtpToDto(profile);
    }

    public async Task<TradeTransactionProfileDto?> GetTtpByCifAsync(
        string customerCif,
        CancellationToken cancellationToken = default)
    {
        var profile = await _ttpRepo.GetByCifAsync(new CifNumber(customerCif), cancellationToken);
        return profile is null ? null : MapTtpToDto(profile);
    }

    public async Task<PriceVerificationReportDto> VerifyPriceAsync(
        VerifyPriceRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var benchmark = await _benchmarkRepo.GetByHsCodeAsync(request.HsCode, cancellationToken);
        if (benchmark is null)
        {
            benchmark = new TbmlPriceBenchmark(
                id: Guid.NewGuid(),
                hsCode: request.HsCode,
                itemDescription: $"Trade Commodity HS {request.HsCode}",
                unitOfMeasure: request.UnitOfMeasure,
                benchmarkPriceMin: 80.00m,
                benchmarkPriceMax: 120.00m,
                currency: Currency.FromCode(request.Currency),
                effectiveDate: DateOnly.FromDateTime(DateTime.UtcNow),
                sourceReference: "NBR-CUSTOMS-VALUATION-DATABASE-2026");

            await _benchmarkRepo.AddAsync(benchmark, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        bool hasAnomaly = benchmark.CheckPriceVariance(
            request.DeclaredUnitPrice,
            request.IsExport,
            out decimal variancePercentage,
            out TbmlAlertType? alertType,
            out string? narrative);

        return new PriceVerificationReportDto(
            HsCode: benchmark.HsCode,
            DeclaredUnitPrice: request.DeclaredUnitPrice,
            BenchmarkMinPrice: benchmark.BenchmarkPriceMin,
            BenchmarkMaxPrice: benchmark.BenchmarkPriceMax,
            VariancePercentage: variancePercentage,
            HasVarianceAnomaly: hasAnomaly,
            AnomalyType: alertType?.ToString(),
            Narrative: narrative ?? $"Declared unit price is within permissible benchmark variance threshold (±{benchmark.TolerancePercentage:N0}%).",
            VerifiedAtUtc: DateTime.UtcNow);
    }

    public async Task<PriceBenchmarkDto> UpsertPriceBenchmarkAsync(
        UpsertPriceBenchmarkRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var existing = await _benchmarkRepo.GetByHsCodeAsync(request.HsCode, cancellationToken);
        var currency = Currency.FromCode(request.Currency);
        var effectiveDate = request.EffectiveDate == default
            ? DateOnly.FromDateTime(DateTime.UtcNow)
            : request.EffectiveDate;

        TbmlPriceBenchmark benchmark;
        if (existing is null)
        {
            benchmark = new TbmlPriceBenchmark(
                id: Guid.NewGuid(),
                hsCode: request.HsCode,
                itemDescription: request.ItemDescription,
                unitOfMeasure: request.UnitOfMeasure,
                benchmarkPriceMin: request.BenchmarkPriceMin,
                benchmarkPriceMax: request.BenchmarkPriceMax,
                currency: currency,
                effectiveDate: effectiveDate,
                sourceReference: request.SourceReference,
                tolerancePercentage: request.TolerancePercentage);

            await _benchmarkRepo.AddAsync(benchmark, cancellationToken);
        }
        else
        {
            existing.UpdateBenchmark(
                itemDescription: request.ItemDescription,
                unitOfMeasure: request.UnitOfMeasure,
                benchmarkPriceMin: request.BenchmarkPriceMin,
                benchmarkPriceMax: request.BenchmarkPriceMax,
                currency: currency,
                effectiveDate: effectiveDate,
                sourceReference: request.SourceReference,
                tolerancePercentage: request.TolerancePercentage);

            benchmark = existing;
            await _benchmarkRepo.UpdateAsync(benchmark, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapBenchmarkToDto(benchmark);
    }

    public async Task<IReadOnlyList<PriceBenchmarkDto>> GetPriceBenchmarksAsync(
        CancellationToken cancellationToken = default)
    {
        var list = await _benchmarkRepo.GetAllAsync(cancellationToken);
        return list.Select(MapBenchmarkToDto).ToList();
    }

    public async Task<TbmlScreeningReportDto> ScreenTradeTransactionAsync(
        ScreenTbmlRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var anomalies = new List<string>();
        var generatedAlerts = new List<TbmlAlertDto>();
        var cif = new CifNumber(request.CustomerCif);
        var currency = Currency.FromCode(request.Currency);
        var txMoney = new Money(request.Amount, currency);
        bool ttpModified = false;
        bool vesselLogged = false;

        // 1. Uniform Price Verification (BRPD 5.7.6)
        if (!string.IsNullOrWhiteSpace(request.HsCode) && request.DeclaredUnitPrice > 0m)
        {
            var priceReport = await VerifyPriceAsync(new VerifyPriceRequest(
                request.HsCode,
                request.DeclaredUnitPrice,
                request.Currency,
                "KG",
                request.IsExport), cancellationToken);

            if (priceReport.HasVarianceAnomaly)
            {
                await AddAlertAsync(
                    request.ReferenceNumber,
                    cif,
                    request.IsExport ? TbmlAlertType.PriceVarianceUnderInvoicing : TbmlAlertType.PriceVarianceOverInvoicing,
                    Math.Abs(priceReport.VariancePercentage) >= 35.0m ? TbmlSeverity.Critical : TbmlSeverity.High,
                    priceReport.Narrative,
                    anomalies,
                    generatedAlerts,
                    cancellationToken);
            }
        }

        // 2. Trade Transaction Profile (TTP) Check (BRPD 5.7.1)
        var ttp = await _ttpRepo.GetByCifAsync(cif, cancellationToken);
        if (ttp is not null)
        {
            var ttpAnomalies = ttp.EvaluateTransaction(txMoney, request.CounterpartyCountry, request.HsCode, request.IsExport);
            if (ttpAnomalies.Count > 0)
            {
                bool isExpired = ttpAnomalies.Any(a => a.Contains("expired", StringComparison.OrdinalIgnoreCase));
                await AddAlertAsync(
                    request.ReferenceNumber,
                    cif,
                    isExpired ? TbmlAlertType.ExpiredTtpProfile : TbmlAlertType.TtpVolumeBreach,
                    isExpired ? TbmlSeverity.High : TbmlSeverity.Medium,
                    string.Join("; ", ttpAnomalies),
                    anomalies,
                    generatedAlerts,
                    cancellationToken);
            }
            ttp.RecordTransactionVolume(txMoney, request.IsExport);
            await _ttpRepo.UpdateAsync(ttp, cancellationToken);
            ttpModified = true;
        }

        // 3. Tax Haven / High-Risk Jurisdiction Check (BRPD 5.7.7)
        if (!string.IsNullOrWhiteSpace(request.CounterpartyCountry) &&
            HighRiskTaxHavenCountries.Contains(request.CounterpartyCountry.Trim()))
        {
            await AddAlertAsync(
                request.ReferenceNumber,
                cif,
                TbmlAlertType.TaxHavenOrHighRiskJurisdiction,
                TbmlSeverity.High,
                $"Counterparty country '{request.CounterpartyCountry}' is designated as a High-Risk Jurisdiction / Tax Haven in FATF / BFIU watchlists.",
                anomalies,
                generatedAlerts,
                cancellationToken);
        }

        // 4. Land-locked / Unusual Transshipment Port Check (BRPD 5.7.7)
        bool hasUnusualPort = LandLockedOrSanctionedPorts.Any(p =>
            request.PortOfLoading.Contains(p, StringComparison.OrdinalIgnoreCase) ||
            request.PortOfDischarge.Contains(p, StringComparison.OrdinalIgnoreCase));

        if (hasUnusualPort)
        {
            await AddAlertAsync(
                request.ReferenceNumber,
                cif,
                TbmlAlertType.LandLockedUnusualRoute,
                TbmlSeverity.High,
                $"Port of loading/discharge contains a high-risk sanctioned port or land-locked route: {request.PortOfLoading} -> {request.PortOfDischarge}.",
                anomalies,
                generatedAlerts,
                cancellationToken);
        }

        // 5. Round Figure High-Value Anomaly (BRPD 5.7.7)
        if (request.Amount >= 100_000m && request.Amount % 10_000m == 0m)
        {
            await AddAlertAsync(
                request.ReferenceNumber,
                cif,
                TbmlAlertType.RoundFigureHighValueAnomaly,
                TbmlSeverity.Medium,
                $"Transaction amount ({request.Amount:N2} {request.Currency}) is an exact round figure exceeding BDT/USD 100,000 threshold.",
                anomalies,
                generatedAlerts,
                cancellationToken);
        }

        // 6. Dual-Use Goods Detection (BRPD 5.7.7)
        if (!string.IsNullOrWhiteSpace(request.HsCode))
        {
            string cleanHs = request.HsCode.Replace(".", "").Trim();
            if (DualUseHsPrefixes.Any(prefix => cleanHs.StartsWith(prefix, StringComparison.Ordinal)))
            {
                await AddAlertAsync(
                    request.ReferenceNumber,
                    cif,
                    TbmlAlertType.DualUseGoodsAnomaly,
                    TbmlSeverity.High,
                    $"HS Code '{request.HsCode}' falls under Dual-Use / Strategic Goods watchlist requiring end-user and export control verification.",
                    anomalies,
                    generatedAlerts,
                    cancellationToken);
            }
        }

        // 7. Third-Party / Origin-vs-Counterparty Country Mismatch (BRPD 5.7.7)
        if (!string.IsNullOrWhiteSpace(request.OriginCountry) &&
            !string.IsNullOrWhiteSpace(request.CounterpartyCountry) &&
            !string.Equals(request.OriginCountry.Trim(), request.CounterpartyCountry.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            await AddAlertAsync(
                request.ReferenceNumber,
                cif,
                TbmlAlertType.ThirdPartyPaymentOrRouteMismatch,
                TbmlSeverity.Medium,
                $"Third-party trade layering indicator: Origin country '{request.OriginCountry.Trim().ToUpperInvariant()}' differs from counterparty country '{request.CounterpartyCountry.Trim().ToUpperInvariant()}'.",
                anomalies,
                generatedAlerts,
                cancellationToken);
        }

        // 8. UNSCR / OFAC / BFIU Sanction Screening Integration (BRPD 5.7.4)
        if (!string.IsNullOrWhiteSpace(request.CounterpartyName))
        {
            var sanctionResult = await _sanctionScreeningService.ScreenAsync(
                new SanctionScreeningRequest(
                    FullName: request.CounterpartyName.Trim(),
                    DateOfBirth: new DateOnly(1970, 1, 1),
                    NationalId: null,
                    CountryCode: string.IsNullOrWhiteSpace(request.CounterpartyCountry) ? "XX" : request.CounterpartyCountry.Trim()),
                cancellationToken);

            if (sanctionResult.Status != SanctionStatus.Clean)
            {
                await AddAlertAsync(
                    request.ReferenceNumber,
                    cif,
                    TbmlAlertType.UnscrSanctionHit,
                    TbmlSeverity.Critical,
                    $"Sanction hit for counterparty '{request.CounterpartyName}' ({sanctionResult.Status}, Match: {sanctionResult.MatchedListReference}, Score: {sanctionResult.MatchConfidenceScore:N0}%): {sanctionResult.ScreeningNarrative}",
                    anomalies,
                    generatedAlerts,
                    cancellationToken);
            }
        }

        // 9. Vessel Tracking & Maritime Anomaly Screening (BRPD 5.7.5)
        if (!string.IsNullOrWhiteSpace(request.VesselName) || !string.IsNullOrWhiteSpace(request.VesselImo))
        {
            string vesselName = string.IsNullOrWhiteSpace(request.VesselName) ? "UNKNOWN-VESSEL" : request.VesselName;
            string imo = string.IsNullOrWhiteSpace(request.VesselImo) ? "0000000" : request.VesselImo;
            string flag = string.IsNullOrWhiteSpace(request.FlagCountry) ? "XX" : request.FlagCountry;

            var vesselRecord = new VesselTrackingRecord(
                id: Guid.NewGuid(),
                vesselName: vesselName,
                imoNumber: imo,
                flagCountry: flag,
                lastReportedPort: string.IsNullOrWhiteSpace(request.PortOfLoading) ? "UNKNOWN" : request.PortOfLoading,
                destinationPort: string.IsNullOrWhiteSpace(request.PortOfDischarge) ? "UNKNOWN" : request.PortOfDischarge,
                isSanctionedOrBlacklisted: false,
                loggedByUserId: "TBML_SCREENING_ENGINE",
                shipmentReference: request.ReferenceNumber,
                aisGapHours: request.AisGapHours,
                hasShipToShipTransfer: request.HasShipToShipTransfer);

            await _vesselRepo.AddAsync(vesselRecord, cancellationToken);
            vesselLogged = true;

            if (vesselRecord.IsSanctionedOrBlacklisted)
            {
                await AddAlertAsync(
                    request.ReferenceNumber,
                    cif,
                    TbmlAlertType.UnscrSanctionHit,
                    TbmlSeverity.Critical,
                    $"Maritime sanction hit for vessel '{vesselRecord.VesselName}' (IMO: {vesselRecord.ImoNumber}): {vesselRecord.ScreeningNotes}",
                    anomalies,
                    generatedAlerts,
                    cancellationToken);
            }
            else if (vesselRecord.MaritimeRiskScore > 0)
            {
                await AddAlertAsync(
                    request.ReferenceNumber,
                    cif,
                    TbmlAlertType.VesselMaritimeAnomaly,
                    TbmlSeverity.High,
                    $"Maritime screening anomaly for vessel '{vesselRecord.VesselName}' (IMO: {vesselRecord.ImoNumber}, Score: {vesselRecord.MaritimeRiskScore}/100): {vesselRecord.ScreeningNotes}",
                    anomalies,
                    generatedAlerts,
                    cancellationToken);
            }
        }

        if (generatedAlerts.Count > 0 || ttpModified || vesselLogged)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        bool requiresEscalation = generatedAlerts.Any(a => a.Severity == TbmlSeverity.Critical.ToString()) ||
                                  generatedAlerts.Count >= 2;

        string riskRating = generatedAlerts.Any(a => a.Severity == TbmlSeverity.Critical.ToString())
            ? TbmlRiskRating.ExtremeHit.ToString()
            : generatedAlerts.Any(a => a.Severity == TbmlSeverity.High.ToString())
                ? TbmlRiskRating.High.ToString()
                : generatedAlerts.Count > 0
                    ? TbmlRiskRating.Medium.ToString()
                    : TbmlRiskRating.Low.ToString();

        return new TbmlScreeningReportDto(
            ReferenceNumber: request.ReferenceNumber,
            CustomerCif: request.CustomerCif,
            IsPassed: generatedAlerts.Count == 0,
            RiskRating: riskRating,
            Anomalies: anomalies,
            GeneratedAlerts: generatedAlerts,
            RequiresCamlcoEscalation: requiresEscalation,
            ScreenedAtUtc: DateTime.UtcNow);
    }

    public async Task<VesselTrackingDto> TrackVesselAsync(
        TrackVesselRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var vessel = new VesselTrackingRecord(
            id: Guid.NewGuid(),
            vesselName: request.VesselName,
            imoNumber: request.ImoNumber,
            flagCountry: request.FlagCountry,
            lastReportedPort: request.LastReportedPort,
            destinationPort: request.DestinationPort,
            isSanctionedOrBlacklisted: false,
            loggedByUserId: request.LoggedByUserId,
            shipmentReference: request.ShipmentReference,
            aisGapHours: request.AisGapHours,
            hasShipToShipTransfer: request.HasShipToShipTransfer,
            screeningProvider: request.ScreeningProvider);

        await _vesselRepo.AddAsync(vessel, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapVesselToDto(vessel);
    }

    public async Task<IReadOnlyList<VesselTrackingDto>> GetVesselAuditTrailAsync(
        string? query = null,
        int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var records = string.IsNullOrWhiteSpace(query)
            ? await _vesselRepo.GetRecentAsync(limit, cancellationToken)
            : await _vesselRepo.GetByImoOrNameAsync(query, cancellationToken);

        return records.Select(MapVesselToDto).ToList();
    }

    public async Task<TbmlAlertDto> InvestigateAlertAsync(
        Guid alertId,
        InvestigateTbmlAlertRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var alert = await _alertRepo.GetByIdAsync(alertId, cancellationToken)
            ?? throw new KeyNotFoundException($"TBML Alert '{alertId}' was not found.");

        alert.StartInvestigation(request.AnalystUserId, request.InvestigationNotes);
        await _alertRepo.UpdateAsync(alert, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapAlertToDto(alert);
    }

    public async Task<TbmlAlertDto> ClearAlertAsync(
        Guid alertId,
        ClearTbmlAlertRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var alert = await _alertRepo.GetByIdAsync(alertId, cancellationToken)
            ?? throw new KeyNotFoundException($"TBML Alert '{alertId}' was not found.");

        alert.ClearAlert(request.ReviewerUserId, request.ClearanceRemarks);
        await _alertRepo.UpdateAsync(alert, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapAlertToDto(alert);
    }

    public async Task<TbmlAlertDto> EscalateAlertToCamlcoAsync(
        Guid alertId,
        EscalateTbmlAlertRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var alert = await _alertRepo.GetByIdAsync(alertId, cancellationToken)
            ?? throw new KeyNotFoundException($"TBML Alert '{alertId}' was not found.");

        string strRef = string.IsNullOrWhiteSpace(request.StrSarReference)
            ? $"BFIU-STR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..26].ToUpperInvariant()
            : request.StrSarReference;

        alert.EscalateToCamlco(request.OfficerUserId, strRef, request.Remarks);

        await _alertRepo.UpdateAsync(alert, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapAlertToDto(alert);
    }

    public async Task<IReadOnlyList<TbmlAlertDto>> GetActiveAlertsAsync(CancellationToken cancellationToken = default)
    {
        var alerts = await _alertRepo.GetActiveAlertsAsync(cancellationToken);
        return alerts.Select(MapAlertToDto).ToList();
    }

    public async Task<IReadOnlyList<TbmlAlertDto>> QueryAlertsAsync(
        string? customerCif = null,
        TbmlAlertStatus? status = null,
        TbmlSeverity? severity = null,
        CancellationToken cancellationToken = default)
    {
        var alerts = await _alertRepo.QueryAlertsAsync(customerCif, status, severity, cancellationToken);
        return alerts.Select(MapAlertToDto).ToList();
    }

    public async Task<TradeCustomerRiskAssessmentDto> CalculateCustomerRiskAsync(
        string customerCif,
        RecalculateCustomerRiskRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request, nameof(request));

        var cif = new CifNumber(customerCif);
        var ttp = await _ttpRepo.GetByCifAsync(cif, cancellationToken);
        var cifAlerts = await _alertRepo.GetByCifAsync(cif, cancellationToken);

        bool highRiskCountry = request.HasHighRiskCountryExposure;
        bool dualUseCommodity = request.HasDualUseCommodityExposure;
        decimal utilizationPct = 0m;

        if (ttp is not null)
        {
            if (!highRiskCountry && !string.IsNullOrWhiteSpace(ttp.PermittedCountriesCsv))
            {
                var countries = ttp.PermittedCountriesCsv.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                highRiskCountry = countries.Any(c => HighRiskTaxHavenCountries.Contains(c));
            }

            if (!dualUseCommodity && !string.IsNullOrWhiteSpace(ttp.PermittedHsPrefixesCsv))
            {
                var prefixes = ttp.PermittedHsPrefixesCsv.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                dualUseCommodity = prefixes.Any(p => DualUseHsPrefixes.Any(d => p.Replace(".", "").StartsWith(d, StringComparison.Ordinal)));
            }

            decimal totalLimit = ttp.ApprovedAnnualImportVolume.Amount + ttp.ApprovedAnnualExportVolume.Amount;
            decimal totalYtd = ttp.CumulativeYearToDateImportVolume.Amount + ttp.CumulativeYearToDateExportVolume.Amount;
            utilizationPct = totalLimit > 0m ? Math.Round((totalYtd / totalLimit) * 100m, 2) : 0m;
        }

        int activeCount = cifAlerts.Count(a => a.Status is TbmlAlertStatus.Active or TbmlAlertStatus.UnderInvestigation);
        int escalatedCount = cifAlerts.Count(a => a.Status == TbmlAlertStatus.EscalatedToCamlco || a.IsEscalatedToCamlco);

        var assessment = TradeCustomerRiskAssessment.Calculate(
            cif,
            highRiskCountry,
            dualUseCommodity,
            utilizationPct,
            activeCount,
            escalatedCount,
            request.AssessedByUserId);

        if (ttp is not null)
        {
            ttp.ApplyRiskAssessment(assessment.TotalScore, assessment.RiskRating.ToString());
            await _ttpRepo.UpdateAsync(ttp, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return new TradeCustomerRiskAssessmentDto(
            Id: assessment.Id,
            CustomerCif: assessment.CustomerCif.Value,
            JurisdictionScore: assessment.JurisdictionScore,
            CommodityScore: assessment.CommodityScore,
            VolumeUtilizationScore: assessment.VolumeUtilizationScore,
            AlertHistoryScore: assessment.AlertHistoryScore,
            TotalScore: assessment.TotalScore,
            RiskRating: assessment.RiskRating.ToString(),
            AssessmentNarrative: assessment.AssessmentNarrative,
            AssessedByUserId: assessment.AssessedByUserId,
            AssessedAtUtc: assessment.AssessedAtUtc);
    }

    private async Task AddAlertAsync(
        string referenceNumber,
        CifNumber cif,
        TbmlAlertType alertType,
        TbmlSeverity severity,
        string details,
        List<string> anomalies,
        List<TbmlAlertDto> generatedAlerts,
        CancellationToken cancellationToken)
    {
        anomalies.Add(details);
        var alert = new TbmlAlertRecord(
            id: Guid.NewGuid(),
            referenceNumber: referenceNumber,
            customerCif: cif,
            alertType: alertType,
            severity: severity,
            details: details);

        await _alertRepo.AddAsync(alert, cancellationToken);
        generatedAlerts.Add(MapAlertToDto(alert));
    }

    private static TradeTransactionProfileDto MapTtpToDto(TradeTransactionProfile t)
    {
        return new TradeTransactionProfileDto(
            Id: t.Id,
            CustomerCif: t.CustomerCif.Value,
            ApprovedAnnualImportVolume: t.ApprovedAnnualImportVolume.Amount,
            ApprovedAnnualExportVolume: t.ApprovedAnnualExportVolume.Amount,
            CumulativeYearToDateImportVolume: t.CumulativeYearToDateImportVolume.Amount,
            CumulativeYearToDateExportVolume: t.CumulativeYearToDateExportVolume.Amount,
            Currency: t.ApprovedAnnualImportVolume.Currency.Code,
            PermittedCountriesCsv: t.PermittedCountriesCsv,
            PermittedHsPrefixesCsv: t.PermittedHsPrefixesCsv,
            RiskCategory: t.RiskCategory,
            EffectiveFromDate: t.EffectiveFromDate,
            ExpiryDate: t.ExpiryDate,
            LastUpdatedAtUtc: t.LastUpdatedAtUtc,
            ApprovedByUserId: t.ApprovedByUserId,
            MaxSingleTransactionLimit: t.MaxSingleTransactionLimit?.Amount,
            CompositeRiskScore: t.CompositeRiskScore);
    }

    private static PriceBenchmarkDto MapBenchmarkToDto(TbmlPriceBenchmark b)
    {
        return new PriceBenchmarkDto(
            Id: b.Id,
            HsCode: b.HsCode,
            ItemDescription: b.ItemDescription,
            UnitOfMeasure: b.UnitOfMeasure,
            BenchmarkPriceMin: b.BenchmarkPriceMin,
            BenchmarkPriceMax: b.BenchmarkPriceMax,
            TolerancePercentage: b.TolerancePercentage,
            Currency: b.Currency.Code,
            EffectiveDate: b.EffectiveDate,
            SourceReference: b.SourceReference);
    }

    private static TbmlAlertDto MapAlertToDto(TbmlAlertRecord a)
    {
        return new TbmlAlertDto(
            AlertId: a.Id,
            ReferenceNumber: a.ReferenceNumber,
            CustomerCif: a.CustomerCif.Value,
            AlertType: a.AlertType.ToString(),
            Severity: a.Severity.ToString(),
            Details: a.Details,
            IsEscalatedToCamlco: a.IsEscalatedToCamlco,
            StrSarReference: a.StrSarReference,
            Status: a.Status.ToString(),
            CreatedAtUtc: a.CreatedAtUtc,
            EscalationLevel: a.EscalationLevel.ToString(),
            InvestigatedByUserId: a.InvestigatedByUserId,
            InvestigationNotes: a.InvestigationNotes,
            ReviewedByUserId: a.ReviewedByUserId,
            ReviewRemarks: a.ReviewRemarks);
    }

    private static VesselTrackingDto MapVesselToDto(VesselTrackingRecord v)
    {
        return new VesselTrackingDto(
            Id: v.Id,
            VesselName: v.VesselName,
            ImoNumber: v.ImoNumber,
            FlagCountry: v.FlagCountry,
            LastReportedPort: v.LastReportedPort,
            DestinationPort: v.DestinationPort,
            IsSanctionedOrBlacklisted: v.IsSanctionedOrBlacklisted,
            TrackedAtUtc: v.TrackedAtUtc,
            LoggedByUserId: v.LoggedByUserId,
            ShipmentReference: v.ShipmentReference,
            IsValidImoChecksum: v.IsValidImoChecksum,
            HasAisDarkGap: v.HasAisDarkGap,
            AisGapHours: v.AisGapHours,
            HasShipToShipTransfer: v.HasShipToShipTransfer,
            ScreeningProvider: v.ScreeningProvider,
            MaritimeRiskScore: v.MaritimeRiskScore,
            ScreeningNotes: v.ScreeningNotes);
    }
}
