// ARCHITECTURAL INTENT: Fixed Term Loan Data Transfer Objects (DTOs)
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.2.

using System;
using System.Collections.Generic;

namespace CBS.Application.Lending.Term.DTOs;

public record CreateTermLoanProposalRequest(
    string CifNumber,
    string BranchCode,
    string PurposeCode,
    decimal SanctionLimit,
    decimal AnnualInterestRate,
    decimal MinInterestRate,
    decimal MaxInterestRate,
    decimal PenalInterestRate,
    int TenureMonths,
    int MoratoriumMonths,
    string MoratoriumTreatment,
    string AmortizationType,
    decimal? BalloonAmount,
    string SanctionAdviceReference,
    string SanctionDate,
    string FirstInstallmentDueDate,
    string RepaymentCsaAccountNumber,
    string? SanctionApprovedByUserId = null);

public record SubmitCadChecklistRequest(
    bool HasValidTradeLicense,
    bool HasAuditedBalanceSheet,
    bool HasTaxClearanceCertificate,
    bool HasLegalVettingReport,
    bool HasStatementOfAffairsCashFlow,
    bool HasCibClearance,
    decimal AuthenticatedCollateralFsv,
    string? ValuationSurveyorCompany,
    string? ValuationDate,
    string CadOfficerUserId,
    string? Remarks = null);

public record DisburseTrancheRequest(
    decimal Amount,
    string BranchDisbursingUserId,
    string DisbursedDate,
    string? Remarks = null);

public record CollectTermLoanInstallmentRequest(
    decimal Amount,
    string? CollectedByUserId = null);

public record PartSettlementRequest(
    decimal PrepaymentAmount,
    string Strategy,
    decimal PrepaymentFee,
    string ProcessedByUserId,
    string SettlementDate);

public record RepriceLoanRequest(
    decimal NewInterestRate,
    string? BenchmarkSpreadReference,
    string ApprovedByUserId,
    string EffectiveDate);

public record RepaymentScheduleItemDto(
    Guid Id,
    int InstallmentNumber,
    string DueDate,
    decimal OpeningPrincipal,
    decimal PrincipalDue,
    decimal InterestDue,
    decimal TotalInstallmentDue,
    decimal ClosingPrincipal,
    decimal PaidPrincipal,
    decimal PaidInterest,
    string Status,
    DateTime? PaidAtUtc);

public record TermLoanTrancheDto(
    Guid Id,
    int TrancheNumber,
    decimal Amount,
    string DisbursedDate,
    string DisbursedByUserId,
    string? Remarks,
    DateTime CreatedAtUtc);

public record PartSettlementResponseDto(
    Guid Id,
    string SettlementDate,
    decimal PrepaymentAmount,
    decimal PrepaymentFee,
    string Strategy,
    decimal PreviousEmi,
    decimal NewEmi,
    int PreviousRemainingTenor,
    int NewRemainingTenor,
    string PreviousMaturityDate,
    string NewMaturityDate,
    string ProcessedByUserId);

public record FixedTermLoanResponseDto(
    string AccountNumber,
    string CifNumber,
    string BranchCode,
    string PurposeCode,
    decimal SanctionLimit,
    decimal DisbursedAmount,
    decimal OutstandingPrincipal,
    decimal RegularAccruedInterest,
    decimal OverdueInterest,
    decimal PenalInterest,
    decimal AccruedCharges,
    decimal InterestSuspense,
    decimal AnnualInterestRate,
    decimal MinInterestRate,
    decimal MaxInterestRate,
    int TenureMonths,
    int MoratoriumMonths,
    string MoratoriumTreatment,
    string AmortizationType,
    decimal? BalloonAmount,
    string SanctionAdviceReference,
    string SanctionDate,
    string FirstInstallmentDueDate,
    string MaturityDate,
    string RepaymentCsaAccountNumber,
    string Status,
    string Classification,
    int DaysPastDue,
    decimal EligibleCollateralFsv,
    bool IsCadVetted,
    string? CadOfficerUserId,
    int TotalTranches,
    int TotalScheduleInstallments,
    IReadOnlyList<RepaymentScheduleItemDto>? Schedule = null,
    IReadOnlyList<TermLoanTrancheDto>? Tranches = null);

public record RepaymentBreakdownDto(
    decimal AllocatedCharges,
    decimal AllocatedPenalInterest,
    decimal AllocatedOverdueInterest,
    decimal AllocatedRegularInterest,
    decimal AllocatedPrincipal,
    decimal TotalPaymentAmount,
    decimal UnallocatedSurplus);

public record PayoffResponseDto(
    string AccountNumber,
    decimal TotalAmountPaid,
    string PayoffConfirmationReference,
    string Status,
    DateTime ClosedAtUtc);
