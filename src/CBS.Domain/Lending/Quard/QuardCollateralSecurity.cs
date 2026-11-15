// ARCHITECTURAL INTENT: Quard Collateral Security Value Object
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clauses 4.3.1 & 4.3.13.
// Enforces mandatory collateral specification per Quard sub-type:
// - QTDR: Lien over Term Deposit Receipt (TDR/FDR) account and lien amount.
// - QHG: Real estate mortgage with Market Value (MV), Forced Sale Value (FSV), Valuation Date, and Valuer details.
// - QPF: Employer Provident Fund membership and vested balance lien.
// - QBF: Benevolent Fund membership entitlement.
// - QACA: Linked Al-Wadiah current account overdraft.

using System;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;

namespace CBS.Domain.Lending.Quard;

public sealed record QuardCollateralSecurity
{
    public QuardLoanType QuardType { get; init; }

    // QTDR Fields (4.3.13)
    public string? LienDepositAccountNumber { get; init; }
    public decimal? LienDepositAmount { get; init; }
    public DateTime? LienDepositMaturityDate { get; init; }
    public decimal? LienMarginPercentage { get; init; }

    // QHG Fields (4.3.13)
    public string? PropertyAddress { get; init; }
    public decimal? MarketValue { get; init; }
    public decimal? ForcedSaleValue { get; init; }
    public DateTime? ValuationDate { get; init; }
    public string? SurveyorFirmName { get; init; }
    public string? DeedNumber { get; init; }
    public string? KhatianNumber { get; init; }

    // QPF Fields
    public string? EmployerOrganizationName { get; init; }
    public string? ProvidentFundMembershipNumber { get; init; }
    public decimal? VestedPfBalance { get; init; }
    public string? PfLienConfirmationRef { get; init; }

    // QBF Fields
    public string? BenevolentFundName { get; init; }
    public string? BenevolentMembershipNumber { get; init; }
    public decimal? EntitledBenefitAmount { get; init; }

    // QACA Fields
    public string? LinkedAlWadiahAccountNumber { get; init; }
    public decimal? OverdraftLimit { get; init; }

    // Private constructor for EF Core
    private QuardCollateralSecurity() { }

    public QuardCollateralSecurity(
        QuardLoanType quardType,
        string? lienDepositAccountNumber = null,
        decimal? lienDepositAmount = null,
        DateTime? lienDepositMaturityDate = null,
        decimal? lienMarginPercentage = null,
        string? propertyAddress = null,
        decimal? marketValue = null,
        decimal? forcedSaleValue = null,
        DateTime? valuationDate = null,
        string? surveyorFirmName = null,
        string? deedNumber = null,
        string? khatianNumber = null,
        string? employerOrganizationName = null,
        string? providentFundMembershipNumber = null,
        decimal? vestedPfBalance = null,
        string? pfLienConfirmationRef = null,
        string? benevolentFundName = null,
        string? benevolentMembershipNumber = null,
        decimal? entitledBenefitAmount = null,
        string? linkedAlWadiahAccountNumber = null,
        decimal? overdraftLimit = null)
    {
        QuardType = quardType;

        switch (quardType)
        {
            case QuardLoanType.QTDR:
                if (string.IsNullOrWhiteSpace(lienDepositAccountNumber))
                    throw new InvariantViolationException("MissingTdrLienAccountInvariant", "BRPD 4.3.13", "QTDR facility requires Lien Deposit Account Number.");
                if (!lienDepositAmount.HasValue || lienDepositAmount.Value <= 0)
                    throw new InvariantViolationException("InvalidTdrLienAmountInvariant", "BRPD 4.3.13", "QTDR facility requires positive Lien Deposit Amount.");
                break;

            case QuardLoanType.QHG:
                if (string.IsNullOrWhiteSpace(propertyAddress))
                    throw new InvariantViolationException("MissingPropertyAddressInvariant", "BRPD 4.3.13", "QHG Mortgage facility requires Property Address.");
                if (!marketValue.HasValue || marketValue.Value <= 0)
                    throw new InvariantViolationException("InvalidMarketValueInvariant", "BRPD 4.3.13", "QHG Mortgage facility requires positive Market Value (MV).");
                if (!forcedSaleValue.HasValue || forcedSaleValue.Value <= 0)
                    throw new InvariantViolationException("InvalidForcedSaleValueInvariant", "BRPD 4.3.13", "QHG Mortgage facility requires positive Forced Sale Value (FSV).");
                if (forcedSaleValue.Value > marketValue.Value)
                    throw new InvariantViolationException("FsvExceedsMvInvariant", "BRPD 4.3.13", "Forced Sale Value cannot exceed Market Value.");
                if (!valuationDate.HasValue || valuationDate.Value == default)
                    throw new InvariantViolationException("MissingValuationDateInvariant", "BRPD 4.3.13", "QHG Mortgage facility requires valid Valuation Date.");
                break;

            case QuardLoanType.QPF:
                if (string.IsNullOrWhiteSpace(employerOrganizationName))
                    throw new InvariantViolationException("MissingEmployerNameInvariant", "BRPD 4.3.1", "QPF facility requires Employer Organization Name.");
                if (string.IsNullOrWhiteSpace(providentFundMembershipNumber))
                    throw new InvariantViolationException("MissingPfMembershipInvariant", "BRPD 4.3.1", "QPF facility requires Provident Fund Membership Number.");
                if (!vestedPfBalance.HasValue || vestedPfBalance.Value <= 0)
                    throw new InvariantViolationException("InvalidPfBalanceInvariant", "BRPD 4.3.1", "QPF facility requires positive Vested PF Balance.");
                break;

            case QuardLoanType.QBF:
                if (string.IsNullOrWhiteSpace(benevolentFundName))
                    throw new InvariantViolationException("MissingBenevolentFundInvariant", "BRPD 4.3.1", "QBF facility requires Benevolent Fund Name.");
                if (string.IsNullOrWhiteSpace(benevolentMembershipNumber))
                    throw new InvariantViolationException("MissingBenevolentMembershipInvariant", "BRPD 4.3.1", "QBF facility requires Benevolent Membership Number.");
                if (!entitledBenefitAmount.HasValue || entitledBenefitAmount.Value <= 0)
                    throw new InvariantViolationException("InvalidBenefitAmountInvariant", "BRPD 4.3.1", "QBF facility requires positive Entitled Benefit Amount.");
                break;

            case QuardLoanType.QACA:
                if (string.IsNullOrWhiteSpace(linkedAlWadiahAccountNumber))
                    throw new InvariantViolationException("MissingAlWadiahAccountInvariant", "BRPD 4.3.1", "QACA facility requires Linked Al-Wadiah Current Account Number.");
                break;
        }

        LienDepositAccountNumber = lienDepositAccountNumber?.Trim();
        LienDepositAmount = lienDepositAmount;
        LienDepositMaturityDate = lienDepositMaturityDate;
        LienMarginPercentage = lienMarginPercentage ?? (quardType == QuardLoanType.QTDR ? 90.0m : null);

        PropertyAddress = propertyAddress?.Trim();
        MarketValue = marketValue;
        ForcedSaleValue = forcedSaleValue;
        ValuationDate = valuationDate;
        SurveyorFirmName = surveyorFirmName?.Trim();
        DeedNumber = deedNumber?.Trim();
        KhatianNumber = khatianNumber?.Trim();

        EmployerOrganizationName = employerOrganizationName?.Trim();
        ProvidentFundMembershipNumber = providentFundMembershipNumber?.Trim();
        VestedPfBalance = vestedPfBalance;
        PfLienConfirmationRef = pfLienConfirmationRef?.Trim();

        BenevolentFundName = benevolentFundName?.Trim();
        BenevolentMembershipNumber = benevolentMembershipNumber?.Trim();
        EntitledBenefitAmount = entitledBenefitAmount;

        LinkedAlWadiahAccountNumber = linkedAlWadiahAccountNumber?.Trim();
        OverdraftLimit = overdraftLimit;
    }

    public static QuardCollateralSecurity CreateTdrLien(
        string depositAccountNumber,
        decimal depositAmount,
        DateTime maturityDate,
        decimal marginPercentage = 90.0m) =>
        new(QuardLoanType.QTDR,
            lienDepositAccountNumber: depositAccountNumber,
            lienDepositAmount: depositAmount,
            lienDepositMaturityDate: maturityDate,
            lienMarginPercentage: marginPercentage);

    public static QuardCollateralSecurity CreateRealEstateMortgage(
        string propertyAddress,
        decimal marketValue,
        decimal forcedSaleValue,
        DateTime valuationDate,
        string surveyorFirmName,
        string deedNumber,
        string khatianNumber) =>
        new(QuardLoanType.QHG,
            propertyAddress: propertyAddress,
            marketValue: marketValue,
            forcedSaleValue: forcedSaleValue,
            valuationDate: valuationDate,
            surveyorFirmName: surveyorFirmName,
            deedNumber: deedNumber,
            khatianNumber: khatianNumber);

    public static QuardCollateralSecurity CreateProvidentFundLien(
        string employerName,
        string membershipNumber,
        decimal vestedBalance,
        string confirmationRef) =>
        new(QuardLoanType.QPF,
            employerOrganizationName: employerName,
            providentFundMembershipNumber: membershipNumber,
            vestedPfBalance: vestedBalance,
            pfLienConfirmationRef: confirmationRef);

    public static QuardCollateralSecurity CreateBenevolentFundLien(
        string fundName,
        string membershipNumber,
        decimal entitledBenefit) =>
        new(QuardLoanType.QBF,
            benevolentFundName: fundName,
            benevolentMembershipNumber: membershipNumber,
            entitledBenefitAmount: entitledBenefit);

    public static QuardCollateralSecurity CreateAlWadiahOverdraft(
        string currentAccountNumber,
        decimal limit) =>
        new(QuardLoanType.QACA,
            linkedAlWadiahAccountNumber: currentAccountNumber,
            overdraftLimit: limit);
}
