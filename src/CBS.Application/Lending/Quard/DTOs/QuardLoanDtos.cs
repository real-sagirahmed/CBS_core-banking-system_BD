// ARCHITECTURAL INTENT: Quard Financing Application Data Transfer Objects
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.3 (Clauses 4.3.1 - 4.3.13).

using System;
using System.Collections.Generic;
using CBS.Domain.Enums;

namespace CBS.Application.Lending.Quard.DTOs;

public sealed record BookQuardFacilityRequest(
    string Cif,
    string BranchCode,
    QuardLoanType QuardType,
    decimal SanctionLimit,
    decimal ActualAdministrativeFee,
    int TenureMonths,
    DateOnly SanctionDate,
    DateOnly FirstInstallmentDate,
    string RepaymentSourceAccountNumber,
    string? PurposeCode = null,
    string? MisSectorCode = null,
    // QTDR
    string? LienDepositAccountNumber = null,
    decimal? LienDepositAmount = null,
    DateTime? LienDepositMaturityDate = null,
    decimal? LienMarginPercentage = null,
    // QHG
    string? PropertyAddress = null,
    decimal? MarketValue = null,
    decimal? ForcedSaleValue = null,
    DateTime? ValuationDate = null,
    string? SurveyorFirmName = null,
    string? DeedNumber = null,
    string? KhatianNumber = null,
    // QPF
    string? EmployerOrganizationName = null,
    string? ProvidentFundMembershipNumber = null,
    decimal? VestedPfBalance = null,
    string? PfLienConfirmationRef = null,
    // QBF
    string? BenevolentFundName = null,
    string? BenevolentMembershipNumber = null,
    decimal? EntitledBenefitAmount = null,
    // QACA
    string? LinkedAlWadiahAccountNumber = null,
    decimal? OverdraftLimit = null);

public sealed record DisburseQuardTrancheRequest(
    decimal Amount,
    DateOnly DisbursementDate,
    string DisbursedByUserId,
    string DisbursedToAccountNumber,
    string? Remarks = null);

public sealed record ExecuteQuardStandingInstructionRepaymentRequest(
    decimal Amount,
    DateOnly PaymentDate);

public sealed record ProcessQuardPartSettlementRequest(
    decimal Amount,
    QuardPartSettlementOption Option,
    DateOnly SettlementDate,
    string ProcessedByUserId);

public sealed record EarlyRedemptionQuardPayoffRequest(
    DateOnly PayoffDate,
    string ProcessedByUserId);

public sealed record EvaluateQuardArrearsAndProvisioningRequest(
    DateOnly EvaluationDate);

public sealed record UpdateQuardStaticDataRequest(
    string? PurposeCode,
    string? MisSectorCode);

public sealed record QuardTrancheDto(
    Guid Id,
    string LoanAccountNumber,
    int TrancheNumber,
    decimal Amount,
    DateOnly DisbursedDate,
    string DisbursedByUserId,
    string DisbursedToAccountNumber,
    string? Remarks,
    DateTime CreatedAtUtc);

public sealed record QuardScheduleItemDto(
    Guid Id,
    string LoanAccountNumber,
    int InstallmentNumber,
    DateOnly DueDate,
    decimal OpeningPrincipal,
    decimal PrincipalDue,
    decimal FeeDue,
    decimal TotalDue,
    decimal PrincipalPaid,
    decimal FeePaid,
    decimal TotalPaid,
    decimal ClosingPrincipal,
    string Status,
    DateOnly? PaidDate);

public sealed record QuardPartSettlementRecordDto(
    Guid Id,
    string LoanAccountNumber,
    decimal SettlementAmount,
    string Option,
    DateOnly SettlementDate,
    decimal PreSettlementPrincipal,
    decimal PostSettlementPrincipal,
    int PreSettlementTenorMonths,
    int PostSettlementTenorMonths,
    decimal PreSettlementInstallment,
    decimal PostSettlementInstallment,
    string ProcessedByUserId,
    DateTime CreatedAtUtc);

public sealed record QuardCollateralDto(
    string QuardType,
    string? LienDepositAccountNumber,
    decimal? LienDepositAmount,
    DateTime? LienDepositMaturityDate,
    decimal? LienMarginPercentage,
    string? PropertyAddress,
    decimal? MarketValue,
    decimal? ForcedSaleValue,
    DateTime? ValuationDate,
    string? SurveyorFirmName,
    string? DeedNumber,
    string? KhatianNumber,
    string? EmployerOrganizationName,
    string? ProvidentFundMembershipNumber,
    decimal? VestedPfBalance,
    string? PfLienConfirmationRef,
    string? BenevolentFundName,
    string? BenevolentMembershipNumber,
    decimal? EntitledBenefitAmount,
    string? LinkedAlWadiahAccountNumber,
    decimal? OverdraftLimit);

public sealed record QuardFacilityDto(
    string AccountNumber,
    string Cif,
    string BranchCode,
    string QuardType,
    string Status,
    decimal SanctionLimit,
    decimal DisbursedAmount,
    decimal OutstandingPrincipal,
    decimal InterestRate,
    decimal ProfitRate,
    decimal ActualAdministrativeFee,
    decimal PaidAdministrativeFee,
    decimal AccruedTaWidhCharity,
    decimal PaidTaWidhCharity,
    int TenureMonths,
    int RemainingTenorMonths,
    decimal MonthlyInstallmentAmount,
    DateOnly SanctionDate,
    DateOnly MaturityDate,
    DateOnly FirstInstallmentDate,
    string RepaymentSourceAccountNumber,
    string PurposeCode,
    string MisSectorCode,
    int DaysPastDue,
    string ClassificationStatus,
    decimal RequiredProvisionAmount,
    QuardCollateralDto Collateral,
    IReadOnlyList<QuardTrancheDto> Tranches,
    IReadOnlyList<QuardScheduleItemDto> Schedule,
    IReadOnlyList<QuardPartSettlementRecordDto> PartSettlements,
    DateTime CreatedAtUtc,
    DateTime? ClosedAtUtc);

public sealed record QuardRepaymentResultDto(
    string AccountNumber,
    decimal TotalCollected,
    decimal FeePaid,
    decimal TaWidhCharityPaid,
    decimal PrincipalPaid,
    decimal RemainingPrincipal,
    string Status);

public sealed record QuardPartSettlementResultDto(
    string AccountNumber,
    decimal SettlementAmount,
    string Option,
    decimal RemainingPrincipal,
    int NewTenorMonths,
    decimal NewInstallmentAmount);

public sealed record QuardEarlyRedemptionResultDto(
    string AccountNumber,
    decimal PrincipalPayoff,
    decimal FeePayoff,
    decimal TaWidhPayoff,
    decimal PrepaymentPenalty,
    string Status);

public sealed record QuardArrearsEvaluationResultDto(
    string AccountNumber,
    int DaysPastDue,
    string ClassificationStatus,
    decimal RequiredProvisionAmount,
    decimal AccruedTaWidhCharity,
    string Status);
