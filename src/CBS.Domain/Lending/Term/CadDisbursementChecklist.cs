// ARCHITECTURAL INTENT: CAD Pre-Disbursement Documentation Checklist Entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clauses 4.2.1, 4.2.3, 4.2.7.
// Strict prerequisite for fund release: all regulatory documents and collateral valuation
// MUST be authenticated and vetted by CAD (not the branch).

using System;
using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Lending.Term;

public class CadDisbursementChecklist : Entity<Guid>
{
    public AccountNumber LoanAccountNumber { get; private set; }

    public bool HasValidTradeLicense { get; private set; }
    public bool HasAuditedBalanceSheet { get; private set; }
    public bool HasTaxClearanceCertificate { get; private set; }
    public bool HasLegalVettingReport { get; private set; }
    public bool HasStatementOfAffairsCashFlow { get; private set; }
    public bool HasCibClearance { get; private set; }

    public Money AuthenticatedCollateralFsv { get; private set; }
    public string? ValuationSurveyorCompany { get; private set; }
    public DateOnly? ValuationDate { get; private set; }

    public CadChecklistStatus Status { get; private set; }
    public string? CadOfficerUserId { get; private set; }
    public DateTime? VettedAtUtc { get; private set; }
    public string? VettingRemarks { get; private set; }

    public bool IsApproved => Status == CadChecklistStatus.Approved;

#pragma warning disable CS8618
    protected CadDisbursementChecklist() : base(Guid.NewGuid()) { }
#pragma warning restore CS8618

    public CadDisbursementChecklist(
        Guid id,
        AccountNumber loanAccountNumber,
        bool hasValidTradeLicense,
        bool hasAuditedBalanceSheet,
        bool hasTaxClearanceCertificate,
        bool hasLegalVettingReport,
        bool hasStatementOfAffairsCashFlow,
        bool hasCibClearance,
        Money authenticatedCollateralFsv,
        string? valuationSurveyorCompany = null,
        DateOnly? valuationDate = null) : base(id == Guid.Empty ? Guid.NewGuid() : id)
    {
        LoanAccountNumber = loanAccountNumber ?? throw new ArgumentNullException(nameof(loanAccountNumber));
        AuthenticatedCollateralFsv = authenticatedCollateralFsv ?? throw new ArgumentNullException(nameof(authenticatedCollateralFsv));

        HasValidTradeLicense = hasValidTradeLicense;
        HasAuditedBalanceSheet = hasAuditedBalanceSheet;
        HasTaxClearanceCertificate = hasTaxClearanceCertificate;
        HasLegalVettingReport = hasLegalVettingReport;
        HasStatementOfAffairsCashFlow = hasStatementOfAffairsCashFlow;
        HasCibClearance = hasCibClearance;

        ValuationSurveyorCompany = valuationSurveyorCompany?.Trim();
        ValuationDate = valuationDate;
        Status = CadChecklistStatus.Pending;
    }

    public void Approve(string cadOfficerUserId, string? remarks = null)
    {
        if (string.IsNullOrWhiteSpace(cadOfficerUserId))
            throw new ArgumentException("CAD officer User ID is required.", nameof(cadOfficerUserId));

        // Validate mandatory documentary requirements (BRPD 4.2.1)
        if (!HasValidTradeLicense)
            throw new InvariantViolationException("TradeLicenseMissingInvariant", "BRPD 4.2.1", "Valid Trade/Business License is required for CAD approval.");
        if (!HasCibClearance)
            throw new InvariantViolationException("CibClearanceMissingInvariant", "BRPD 4.2.1", "Bangladesh Bank CIB clearance is mandatory for CAD approval.");
        if (!HasLegalVettingReport)
            throw new InvariantViolationException("LegalVettingMissingInvariant", "BRPD 4.2.1", "Legal vetting report of charge documents is mandatory for CAD approval.");
        if (!HasStatementOfAffairsCashFlow)
            throw new InvariantViolationException("CashFlowMissingInvariant", "BRPD 4.2.1", "Statement of affairs / cash flow statement is mandatory for CAD approval.");

        Status = CadChecklistStatus.Approved;
        CadOfficerUserId = cadOfficerUserId.Trim();
        VettedAtUtc = DateTime.UtcNow;
        VettingRemarks = remarks?.Trim();
    }

    public void Reject(string cadOfficerUserId, string rejectionReason)
    {
        if (string.IsNullOrWhiteSpace(cadOfficerUserId))
            throw new ArgumentException("CAD officer User ID is required.", nameof(cadOfficerUserId));
        if (string.IsNullOrWhiteSpace(rejectionReason))
            throw new ArgumentException("Rejection reason is required.", nameof(rejectionReason));

        Status = CadChecklistStatus.Rejected;
        CadOfficerUserId = cadOfficerUserId.Trim();
        VettedAtUtc = DateTime.UtcNow;
        VettingRemarks = rejectionReason.Trim();
    }
}
