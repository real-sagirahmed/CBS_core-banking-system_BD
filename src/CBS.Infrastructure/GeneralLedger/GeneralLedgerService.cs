using CBS.Application.Common.Interfaces;
using CBS.Application.GeneralLedger.Services;
using CBS.Domain.Enums;
using CBS.Domain.GeneralLedger;
using CBS.Domain.ValueObjects;

namespace CBS.Infrastructure.GeneralLedger;

public class GeneralLedgerService : IGeneralLedgerService
{
    private readonly IFinancialVoucherRepository _voucherRepository;
    private static int _voucherSequence = 1000;

    public GeneralLedgerService(IFinancialVoucherRepository voucherRepository)
    {
        _voucherRepository = voucherRepository ?? throw new ArgumentNullException(nameof(voucherRepository));
    }

    private static string GenerateVoucherNumber(string branchSol, VoucherType type)
    {
        int seq = Interlocked.Increment(ref _voucherSequence);
        string prefix = type switch
        {
            VoucherType.Cash => "CSH",
            VoucherType.Transfer => "TRF",
            VoucherType.Clearing => "CLR",
            VoucherType.Reversal => "REV",
            _ => "JRN"
        };
        return $"{prefix}-{branchSol}-{DateTime.UtcNow:yyyyMMdd}-{seq:D5}";
    }

    public async Task<FinancialVoucher> PostCashDepositAsync(
        string branchSol,
        string accountNumber,
        decimal amount,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Cash);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Cash, today, makerUserId);
        voucher.AddEntry(StandardGlAccounts.TellerTillCash, DebitCredit.Debit, Money.Bdt(amount), 1.0m, $"Teller Cash Till Deposit - Acct {accountNumber}");
        voucher.AddEntry(StandardGlAccounts.CustomerSavingsDeposit, DebitCredit.Credit, Money.Bdt(amount), 1.0m, $"Customer Deposit Liability Credit - Acct {accountNumber}");

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostCashWithdrawalAsync(
        string branchSol,
        string accountNumber,
        decimal amount,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Cash);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Cash, today, makerUserId);
        voucher.AddEntry(StandardGlAccounts.CustomerSavingsDeposit, DebitCredit.Debit, Money.Bdt(amount), 1.0m, $"Customer Deposit Liability Debit - Acct {accountNumber}");
        voucher.AddEntry(StandardGlAccounts.TellerTillCash, DebitCredit.Credit, Money.Bdt(amount), 1.0m, $"Teller Cash Till Payout - Acct {accountNumber}");

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostVaultMovementAsync(
        string branchSol,
        decimal amount,
        bool isVaultToTeller,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);
        if (isVaultToTeller)
        {
            voucher.AddEntry(StandardGlAccounts.TellerTillCash, DebitCredit.Debit, Money.Bdt(amount), 1.0m, "Vault Allocation to Cashier Till");
            voucher.AddEntry(StandardGlAccounts.MainVaultCash, DebitCredit.Credit, Money.Bdt(amount), 1.0m, "Vault Cash Outflow to Till");
        }
        else
        {
            voucher.AddEntry(StandardGlAccounts.MainVaultCash, DebitCredit.Debit, Money.Bdt(amount), 1.0m, "Teller Till Return to Main Vault");
            voucher.AddEntry(StandardGlAccounts.TellerTillCash, DebitCredit.Credit, Money.Bdt(amount), 1.0m, "Till Cash Outflow to Vault");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostRemittanceIssueAsync(
        string branchSol,
        string instrumentNumber,
        decimal principal,
        decimal commission,
        decimal vat,
        bool isCash,
        string? customerAccount,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, isCash ? VoucherType.Cash : VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        decimal totalAmount = principal + commission + vat;
        var voucher = new FinancialVoucher(voucherNumber, branchSol, isCash ? VoucherType.Cash : VoucherType.Transfer, today, makerUserId);

        // Debit Total: Cash or Customer Account
        if (isCash)
        {
            voucher.AddEntry(StandardGlAccounts.TellerTillCash, DebitCredit.Debit, Money.Bdt(totalAmount), 1.0m, $"Cash Inflow for Remittance #{instrumentNumber}");
        }
        else
        {
            voucher.AddEntry(StandardGlAccounts.CustomerSavingsDeposit, DebitCredit.Debit, Money.Bdt(totalAmount), 1.0m, $"Account Debit for Remittance #{instrumentNumber} - Acct {customerAccount}");
        }

        // Credit Principal: PO Payable
        voucher.AddEntry(StandardGlAccounts.PayOrderPayable, DebitCredit.Credit, Money.Bdt(principal), 1.0m, $"Remittance Liability Issue - #{instrumentNumber}");

        // Credit Fee: Commission Income
        if (commission > 0m)
        {
            voucher.AddEntry(StandardGlAccounts.RemittanceCommissionIncome, DebitCredit.Credit, Money.Bdt(commission), 1.0m, $"Remittance Commission Fee - #{instrumentNumber}");
        }

        // Credit VAT: NBR 15% VAT Payable
        if (vat > 0m)
        {
            voucher.AddEntry(StandardGlAccounts.StatutoryVatPayable, DebitCredit.Credit, Money.Bdt(vat), 1.0m, $"NBR Statutory 15% VAT - #{instrumentNumber}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostRemittanceLiquidationAsync(
        string branchSol,
        string instrumentNumber,
        decimal principal,
        bool isCash,
        string? customerAccount,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, isCash ? VoucherType.Cash : VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, isCash ? VoucherType.Cash : VoucherType.Transfer, today, makerUserId);

        // Debit: PO Payable
        voucher.AddEntry(StandardGlAccounts.PayOrderPayable, DebitCredit.Debit, Money.Bdt(principal), 1.0m, $"Remittance Liability Encashment - #{instrumentNumber}");

        // Credit: Cash or Customer Account
        if (isCash)
        {
            voucher.AddEntry(StandardGlAccounts.TellerTillCash, DebitCredit.Credit, Money.Bdt(principal), 1.0m, $"Cash Payout for Remittance #{instrumentNumber}");
        }
        else
        {
            voucher.AddEntry(StandardGlAccounts.CustomerSavingsDeposit, DebitCredit.Credit, Money.Bdt(principal), 1.0m, $"Account Credit for Remittance #{instrumentNumber} - Acct {customerAccount}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostChequeClearingAsync(
        string branchSol,
        string draweeAccount,
        decimal amount,
        string chequeNumber,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Clearing);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Clearing, today, makerUserId);
        voucher.AddEntry(StandardGlAccounts.CustomerSavingsDeposit, DebitCredit.Debit, Money.Bdt(amount), 1.0m, $"BACH Inward Cheque #{chequeNumber} Drawee Account Debit - Acct {draweeAccount}");
        voucher.AddEntry(StandardGlAccounts.BachClearingAdjustment, DebitCredit.Credit, Money.Bdt(amount), 1.0m, $"BACH Central Bank Settlement Credit - Cheque #{chequeNumber}");

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostPaymentRailTransferAsync(
        string branchSol,
        string originatingAccount,
        decimal amount,
        string railType,
        string refId,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);
        voucher.AddEntry(StandardGlAccounts.CustomerSavingsDeposit, DebitCredit.Debit, Money.Bdt(amount), 1.0m, $"{railType} Outward Customer Debit - Acct {originatingAccount}");
        voucher.AddEntry(StandardGlAccounts.BangladeshBankSettlement, DebitCredit.Credit, Money.Bdt(amount), 1.0m, $"{railType} Central Bank Settlement Credit (Ref: {refId})");

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostDepositInterestAccrualAsync(
        string branchSol,
        decimal totalAccruedAmount,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.SystemGenerated);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.SystemGenerated, today, makerUserId);
        voucher.AddEntry(StandardGlAccounts.DepositInterestExpense, DebitCredit.Debit, Money.Bdt(totalAccruedAmount), 1.0m, "EOD Daily Deposit Interest Accrual Provision");
        voucher.AddEntry(StandardGlAccounts.CustomerSavingsDeposit, DebitCredit.Credit, Money.Bdt(totalAccruedAmount), 1.0m, "EOD Daily Deposit Interest Accrued Payable");

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostDepositInterestCapitalizationAsync(
        string branchSol,
        string customerAccountNumber,
        decimal grossInterest,
        decimal withholdingTax,
        decimal netInterest,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.SystemGenerated);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.SystemGenerated, today, makerUserId);
        // Dr Accrued Interest Provision (Gross)
        voucher.AddEntry(StandardGlAccounts.CustomerSavingsDeposit, DebitCredit.Debit, Money.Bdt(grossInterest), 1.0m, $"Interest Capitalization - Gross Accrual Debit for Acct {customerAccountNumber}");
        // Cr Customer Account Liability (Net Interest)
        voucher.AddEntry(StandardGlAccounts.CustomerSavingsDeposit, DebitCredit.Credit, Money.Bdt(netInterest), 1.0m, $"Interest Capitalization - Net Interest Credit to Acct {customerAccountNumber}");
        // Cr NBR Withholding Tax Liability (Tax)
        if (withholdingTax > 0m)
        {
            voucher.AddEntry(StandardGlAccounts.StatutorySourceTaxPayable, DebitCredit.Credit, Money.Bdt(withholdingTax), 1.0m, $"NBR Statutory Withholding Tax (AIT) for Acct {customerAccountNumber}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> Post10YearUnclaimedTransferAsync(
        string branchSol,
        string customerAccountNumber,
        decimal transferredAmount,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);
        voucher.AddEntry(StandardGlAccounts.CustomerSavingsDeposit, DebitCredit.Debit, Money.Bdt(transferredAmount), 1.0m, $"BRPD 3.1.21 10-Yr Unclaimed Transfer Debit for Acct {customerAccountNumber}");
        voucher.AddEntry(StandardGlAccounts.BangladeshBankUnclaimedFunds, DebitCredit.Credit, Money.Bdt(transferredAmount), 1.0m, $"BRPD 3.1.21 Bangladesh Bank Unclaimed Funds Government Account (Acct {customerAccountNumber})");

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostLoanDisbursementAsync(
        string branchSol,
        string loanAccountNumber,
        decimal amount,
        bool isMurabahaVendor,
        string? vendorBeneficiary,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);
        voucher.AddEntry(StandardGlAccounts.CustomerLoansAdvances, DebitCredit.Debit, Money.Bdt(amount), 1.0m, $"Loan Facility Disbursement - Acct {loanAccountNumber}");

        if (isMurabahaVendor)
        {
            voucher.AddEntry(StandardGlAccounts.PayOrderPayable, DebitCredit.Credit, Money.Bdt(amount), 1.0m, $"Murabaha Vendor Pay Order (BRPD 4.1.5-iv) - Vendor {vendorBeneficiary}");
        }
        else
        {
            voucher.AddEntry(StandardGlAccounts.CustomerCurrentDeposit, DebitCredit.Credit, Money.Bdt(amount), 1.0m, $"Loan Proceeds Credit to Customer Deposit Account - Acct {loanAccountNumber}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostLoanInterestAccrualAsync(
        string branchSol,
        string loanAccountNumber,
        decimal interestAmount,
        bool isSuspenseClassified,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.SystemGenerated);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.SystemGenerated, today, makerUserId);
        voucher.AddEntry(StandardGlAccounts.CustomerLoansAdvances, DebitCredit.Debit, Money.Bdt(interestAmount), 1.0m, $"Loan Interest Accrual - Acct {loanAccountNumber}");

        if (isSuspenseClassified)
        {
            // BRPD 4.1.11-iii: Non-Performing Classified Loans route to Suspense Liability, strictly ZERO P&L Income
            voucher.AddEntry(StandardGlAccounts.LoanInterestSuspense, DebitCredit.Credit, Money.Bdt(interestAmount), 1.0m, $"Classified NPL Interest Suspense Accrual (BRPD 4.1.11-iii) - Acct {loanAccountNumber}");
        }
        else
        {
            voucher.AddEntry(StandardGlAccounts.LoanInterestIncome, DebitCredit.Credit, Money.Bdt(interestAmount), 1.0m, $"Performing Facility Interest Income - Acct {loanAccountNumber}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostLoanRepaymentAsync(
        string branchSol,
        string loanAccountNumber,
        decimal totalPayment,
        decimal principalAllocated,
        decimal interestAllocated,
        decimal chargesAllocated,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Cash);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Cash, today, makerUserId);
        voucher.AddEntry(StandardGlAccounts.TellerTillCash, DebitCredit.Debit, Money.Bdt(totalPayment), 1.0m, $"Loan Repayment Cash Inflow - Acct {loanAccountNumber}");

        if (principalAllocated > 0m)
        {
            voucher.AddEntry(StandardGlAccounts.CustomerLoansAdvances, DebitCredit.Credit, Money.Bdt(principalAllocated), 1.0m, $"Loan Principal Recovery - Acct {loanAccountNumber}");
        }

        if (interestAllocated > 0m)
        {
            voucher.AddEntry(StandardGlAccounts.CustomerLoansAdvances, DebitCredit.Credit, Money.Bdt(interestAllocated), 1.0m, $"Loan Interest Recovery - Acct {loanAccountNumber}");
        }

        if (chargesAllocated > 0m)
        {
            voucher.AddEntry(StandardGlAccounts.AccountMaintenanceHoveringFeeIncome, DebitCredit.Credit, Money.Bdt(chargesAllocated), 1.0m, $"Loan Charges Recovery - Acct {loanAccountNumber}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostDocumentaryCreditIssuanceAsync(
        string branchSol,
        string lcNumber,
        decimal lcAmount,
        decimal cashMarginAmount,
        string? customerAccountNumber,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);

        // 1. Off-Balance Sheet Contingent Liability (BRPD 5.1.1-xi, 5.1.8-i)
        voucher.AddEntry(
            StandardGlAccounts.CustomerLiabilityForLettersOfCredit,
            DebitCredit.Debit,
            Money.Bdt(lcAmount),
            1.0m,
            $"Contingent Asset: Customer Liability for LC {lcNumber}");

        voucher.AddEntry(
            StandardGlAccounts.BankAcceptanceAndLcLiability,
            DebitCredit.Credit,
            Money.Bdt(lcAmount),
            1.0m,
            $"Contingent Liability: Bank Letter of Credit Liability {lcNumber}");

        // 2. Cash Margin hold (if cash margin > 0 and customer deposit account provided)
        if (cashMarginAmount > 0 && !string.IsNullOrWhiteSpace(customerAccountNumber))
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCurrentDeposit,
                DebitCredit.Debit,
                Money.Bdt(cashMarginAmount),
                1.0m,
                $"Cash Margin Debit from Acct {customerAccountNumber} for LC {lcNumber}");

            voucher.AddEntry(
                StandardGlAccounts.CustomerCashMarginDeposit,
                DebitCredit.Credit,
                Money.Bdt(cashMarginAmount),
                1.0m,
                $"Cash Margin Deposit Liability on LC {lcNumber}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostShippingGuaranteeIssuanceAsync(
        string branchSol,
        string sgReference,
        decimal guaranteeAmount,
        decimal cashMarginAmount,
        string customerAccountNumber,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);

        // BRPD 5.1.2-iii: Mandatory 100% Cash Margin hold for Shipping Guarantee
        voucher.AddEntry(
            StandardGlAccounts.CustomerCurrentDeposit,
            DebitCredit.Debit,
            Money.Bdt(cashMarginAmount),
            1.0m,
            $"100% Cash Margin Debit from Acct {customerAccountNumber} for SG {sgReference}");

        voucher.AddEntry(
            StandardGlAccounts.CustomerCashMarginDeposit,
            DebitCredit.Credit,
            Money.Bdt(cashMarginAmount),
            1.0m,
            $"Cash Margin Deposit Liability on SG {sgReference}");

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostDocumentaryCreditSettlementAsync(
        string branchSol,
        string lcNumber,
        decimal billAmount,
        decimal cashMarginAmount,
        string customerAccountNumber,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);

        // 1. Derecognize Contingent Liability
        voucher.AddEntry(
            StandardGlAccounts.BankAcceptanceAndLcLiability,
            DebitCredit.Debit,
            Money.Bdt(billAmount),
            1.0m,
            $"Derecognition of Contingent Liability for settled LC {lcNumber}");

        voucher.AddEntry(
            StandardGlAccounts.CustomerLiabilityForLettersOfCredit,
            DebitCredit.Credit,
            Money.Bdt(billAmount),
            1.0m,
            $"Derecognition of Contingent Asset for settled LC {lcNumber}");

        // 2. Settlement of Bill (Adjust Margin + Debit Customer for remainder -> Credit Nostro Settlement)
        decimal remainingDebit = billAmount - cashMarginAmount;

        if (cashMarginAmount > 0)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCashMarginDeposit,
                DebitCredit.Debit,
                Money.Bdt(cashMarginAmount),
                1.0m,
                $"Margin Release Adjustment for LC {lcNumber} Retirement");
        }

        if (remainingDebit > 0)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCurrentDeposit,
                DebitCredit.Debit,
                Money.Bdt(remainingDebit),
                1.0m,
                $"Settlement Balance Debit from Acct {customerAccountNumber} for LC {lcNumber}");
        }

        voucher.AddEntry(
            StandardGlAccounts.BangladeshBankSettlement,
            DebitCredit.Credit,
            Money.Bdt(billAmount),
            1.0m,
            $"Nostro Settlement Outflow for LC {lcNumber} Retirement");

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostTreasuryDealSettlementAsync(
        string branchSol,
        string dealReference,
        TreasuryDealType dealType,
        DealDirection direction,
        decimal settlementAmount,
        string currency,
        string counterpartyName,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);
        var money = Money.Bdt(settlementAmount);

        switch (dealType)
        {
            case TreasuryDealType.CallMoneyBorrowing:
            case TreasuryDealType.TermBorrowing:
                voucher.AddEntry(
                    StandardGlAccounts.BangladeshBankSettlement,
                    DebitCredit.Debit,
                    money,
                    1.0m,
                    $"Treasury {dealType} from {counterpartyName} Ref {dealReference}");
                voucher.AddEntry(
                    StandardGlAccounts.CallMoneyBorrowingsFromBanks,
                    DebitCredit.Credit,
                    money,
                    1.0m,
                    $"Treasury {dealType} Liability to {counterpartyName} Ref {dealReference}");
                break;

            case TreasuryDealType.CallMoneyLending:
            case TreasuryDealType.TermPlacement:
                voucher.AddEntry(
                    StandardGlAccounts.CallMoneyPlacementsWithBanks,
                    DebitCredit.Debit,
                    money,
                    1.0m,
                    $"Treasury {dealType} Placement with {counterpartyName} Ref {dealReference}");
                voucher.AddEntry(
                    StandardGlAccounts.BangladeshBankSettlement,
                    DebitCredit.Credit,
                    money,
                    1.0m,
                    $"Treasury {dealType} Outflow to {counterpartyName} Ref {dealReference}");
                break;

            case TreasuryDealType.TreasuryBillPurchase:
                voucher.AddEntry(
                    StandardGlAccounts.TreasuryBillsHeldForTrading,
                    DebitCredit.Debit,
                    money,
                    1.0m,
                    $"Treasury Bill Purchase (HFT) Ref {dealReference}");
                voucher.AddEntry(
                    StandardGlAccounts.BangladeshBankSettlement,
                    DebitCredit.Credit,
                    money,
                    1.0m,
                    $"Treasury Bill Settlement Outflow Ref {dealReference}");
                break;

            case TreasuryDealType.TreasuryBondPurchase:
                voucher.AddEntry(
                    StandardGlAccounts.TreasuryBondsHeldToMaturity,
                    DebitCredit.Debit,
                    money,
                    1.0m,
                    $"Treasury Bond Purchase (HTM) Ref {dealReference}");
                voucher.AddEntry(
                    StandardGlAccounts.BangladeshBankSettlement,
                    DebitCredit.Credit,
                    money,
                    1.0m,
                    $"Treasury Bond Settlement Outflow Ref {dealReference}");
                break;

            case TreasuryDealType.FxSpot:
            case TreasuryDealType.FxForward:
            case TreasuryDealType.FxSwap:
                if (direction == DealDirection.Buy)
                {
                    voucher.AddEntry(
                        StandardGlAccounts.NostroForeignCurrencyBalances,
                        DebitCredit.Debit,
                        money,
                        1.0m,
                        $"Treasury FX Buy {currency} from {counterpartyName} Ref {dealReference}");
                    voucher.AddEntry(
                        StandardGlAccounts.BangladeshBankSettlement,
                        DebitCredit.Credit,
                        money,
                        1.0m,
                        $"Treasury FX Settlement BDT Outflow Ref {dealReference}");
                }
                else
                {
                    voucher.AddEntry(
                        StandardGlAccounts.BangladeshBankSettlement,
                        DebitCredit.Debit,
                        money,
                        1.0m,
                        $"Treasury FX Settlement BDT Inflow from {counterpartyName} Ref {dealReference}");
                    voucher.AddEntry(
                        StandardGlAccounts.NostroForeignCurrencyBalances,
                        DebitCredit.Credit,
                        money,
                        1.0m,
                        $"Treasury FX Sell {currency} Outflow Ref {dealReference}");
                }
                break;

            default:
                voucher.AddEntry(
                    StandardGlAccounts.CallMoneyPlacementsWithBanks,
                    DebitCredit.Debit,
                    money,
                    1.0m,
                    $"Treasury Interbank Settlement Ref {dealReference}");
                voucher.AddEntry(
                    StandardGlAccounts.BangladeshBankSettlement,
                    DebitCredit.Credit,
                    money,
                    1.0m,
                    $"Treasury Settlement Outflow Ref {dealReference}");
                break;
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostTreasurySecuritiesMtmRevaluationAsync(
        string branchSol,
        string securityId,
        decimal unrealizedGainLossAmount,
        bool isGain,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.SystemGenerated);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.SystemGenerated, today, makerUserId);
        var money = Money.Bdt(Math.Abs(unrealizedGainLossAmount));

        if (isGain)
        {
            voucher.AddEntry(
                StandardGlAccounts.TreasuryBillsHeldForTrading,
                DebitCredit.Debit,
                money,
                1.0m,
                $"MTM Daily Revaluation Gain for HFT Security {securityId}");
            voucher.AddEntry(
                StandardGlAccounts.TreasuryRevaluationReserve,
                DebitCredit.Credit,
                money,
                1.0m,
                $"MTM Revaluation Reserve Credit (DOS Cir 05/2014) for {securityId}");
        }
        else
        {
            voucher.AddEntry(
                StandardGlAccounts.TreasuryRevaluationReserve,
                DebitCredit.Debit,
                money,
                1.0m,
                $"MTM Revaluation Reserve Debit (DOS Cir 05/2014) for {securityId}");
            voucher.AddEntry(
                StandardGlAccounts.TreasuryBillsHeldForTrading,
                DebitCredit.Credit,
                money,
                1.0m,
                $"MTM Daily Revaluation Loss for HFT Security {securityId}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostExportProceedsRealizationAsync(
        string branchSol,
        string billNumber,
        string expNumber,
        decimal grossProceedsBdt,
        decimal foreignAgentCommissionBdt,
        decimal localAgentCommissionBdt,
        decimal btbSundryRetentionBdt,
        decimal loanLiquidationBdt,
        decimal aitTaxBdt,
        decimal erqRetentionBdt,
        decimal netCreditedToCasaBdt,
        string exporterAccountNumber,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);

        // Debit: Nostro Foreign Currency Inflow (Asset)
        voucher.AddEntry(
            StandardGlAccounts.NostroForeignCurrencyBalances,
            DebitCredit.Debit,
            Money.Bdt(grossProceedsBdt),
            1.0m,
            $"Export Proceeds Nostro Inward Settlement for Bill {billNumber} / EXP {expNumber}");

        // Credit 1: Foreign Agent Commission
        if (foreignAgentCommissionBdt > 0)
        {
            voucher.AddEntry(
                StandardGlAccounts.PayOrderPayable,
                DebitCredit.Credit,
                Money.Bdt(foreignAgentCommissionBdt),
                1.0m,
                $"Foreign Agent Commission Payable for Bill {billNumber}");
        }

        // Credit 2: Local Agent Commission
        if (localAgentCommissionBdt > 0)
        {
            voucher.AddEntry(
                StandardGlAccounts.PayOrderPayable,
                DebitCredit.Credit,
                Money.Bdt(localAgentCommissionBdt),
                1.0m,
                $"Local Agent Commission Payable for Bill {billNumber}");
        }

        // Credit 3: Back-to-Back (BTB) LC Sundry Margin Retention
        if (btbSundryRetentionBdt > 0)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCashMarginDeposit,
                DebitCredit.Credit,
                Money.Bdt(btbSundryRetentionBdt),
                1.0m,
                $"BTB LC Sundry FC Retention for Bill {billNumber} / EXP {expNumber}");
        }

        // Credit 4: Pre-Shipment PC / FDBP Loan Liquidation
        if (loanLiquidationBdt > 0)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerLoansAdvances,
                DebitCredit.Credit,
                Money.Bdt(loanLiquidationBdt),
                1.0m,
                $"Packing Credit / FDBP Debt Liquidation for Bill {billNumber}");
        }

        // Credit 5: Advance Income Tax (AIT at source under NBR rules)
        if (aitTaxBdt > 0)
        {
            voucher.AddEntry(
                StandardGlAccounts.StatutorySourceTaxPayable,
                DebitCredit.Credit,
                Money.Bdt(aitTaxBdt),
                1.0m,
                $"Export Proceeds AIT Tax Deducted at Source for Bill {billNumber}");
        }

        // Credit 6: Export Retention Quota (ERQ) FC Account
        if (erqRetentionBdt > 0)
        {
            voucher.AddEntry(
                StandardGlAccounts.SpecialNoticeDeposit,
                DebitCredit.Credit,
                Money.Bdt(erqRetentionBdt),
                1.0m,
                $"Export Retention Quota (ERQ) Credit for Exporter {exporterAccountNumber}");
        }

        // Credit 7: Net Residual Proceeds to Exporter CASA Account
        if (netCreditedToCasaBdt > 0)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCurrentDeposit,
                DebitCredit.Credit,
                Money.Bdt(netCreditedToCasaBdt),
                1.0m,
                $"Net Export Proceeds Credited to Exporter CASA {exporterAccountNumber}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostForeignRemittanceSettlementAsync(
        string branchSol,
        string referenceNumber,
        RemittanceDirection direction,
        RemittanceChannel channel,
        decimal equivalentBdtAmount,
        decimal incentiveAmount,
        string customerAccountNumber,
        string nostroAccountCode,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);

        if (direction == RemittanceDirection.Inward)
        {
            // Inward Remittance:
            // 1. Debit Nostro Mirror Account for Equivalent BDT Amount
            voucher.AddEntry(
                StandardGlAccounts.NostroForeignCurrencyBalances,
                DebitCredit.Debit,
                Money.Bdt(equivalentBdtAmount),
                1.0m,
                $"CFRC Inward Remittance Nostro Mirror Debit Ref {referenceNumber} ({nostroAccountCode})");

            if (incentiveAmount > 0)
            {
                // 2. Debit Government Incentive Claim Receivable (FE Circular No. 01)
                voucher.AddEntry(
                    StandardGlAccounts.GovernmentRemittanceIncentiveReceivable,
                    DebitCredit.Debit,
                    Money.Bdt(incentiveAmount),
                    1.0m,
                    $"CFRC Govt 2.50% Incentive Receivable Claim Ref {referenceNumber}");

                // 3. Credit Customer CASA for Total (Principal + Incentive)
                decimal totalCredit = equivalentBdtAmount + incentiveAmount;
                voucher.AddEntry(
                    StandardGlAccounts.CustomerCurrentDeposit,
                    DebitCredit.Credit,
                    Money.Bdt(totalCredit),
                    1.0m,
                    $"CFRC Inward Remittance Credit to Acc {customerAccountNumber} (Principal + 2.5% Incentive) Ref {referenceNumber}");
            }
            else
            {
                // Credit Customer CASA for Principal
                voucher.AddEntry(
                    StandardGlAccounts.CustomerCurrentDeposit,
                    DebitCredit.Credit,
                    Money.Bdt(equivalentBdtAmount),
                    1.0m,
                    $"CFRC Inward Remittance Credit to Acc {customerAccountNumber} Ref {referenceNumber}");
            }
        }
        else // Outward Remittance or Trade Payment Instrument
        {
            switch (channel)
            {
                case RemittanceChannel.ForeignDemandDraft:
                    voucher.AddEntry(
                        StandardGlAccounts.CustomerCurrentDeposit,
                        DebitCredit.Debit,
                        Money.Bdt(equivalentBdtAmount),
                        1.0m,
                        $"FDD Issuance Settlement Debit Acc {customerAccountNumber} Ref {referenceNumber}");
                    voucher.AddEntry(
                        StandardGlAccounts.ForeignDemandDraftPayable,
                        DebitCredit.Credit,
                        Money.Bdt(equivalentBdtAmount),
                        1.0m,
                        $"Foreign Currency Demand Draft Payable Credit Ref {referenceNumber} Drawee {nostroAccountCode}");
                    break;

                case RemittanceChannel.LcyPayOrderAgainstLc:
                    voucher.AddEntry(
                        StandardGlAccounts.CustomerCurrentDeposit,
                        DebitCredit.Debit,
                        Money.Bdt(equivalentBdtAmount),
                        1.0m,
                        $"LCY Pay Order Issuance against LC Settlement Ref {referenceNumber}");
                    voucher.AddEntry(
                        StandardGlAccounts.PayOrderPayable,
                        DebitCredit.Credit,
                        Money.Bdt(equivalentBdtAmount),
                        1.0m,
                        $"Pay Order Payable Credit Ref {referenceNumber} for Beneficiary {customerAccountNumber}");
                    break;

                default: // SWIFT MT103 Outward
                    voucher.AddEntry(
                        StandardGlAccounts.CustomerCurrentDeposit,
                        DebitCredit.Debit,
                        Money.Bdt(equivalentBdtAmount),
                        1.0m,
                        $"CFRC Outward Remittance Debit Acc {customerAccountNumber} Ref {referenceNumber}");
                    voucher.AddEntry(
                        StandardGlAccounts.NostroForeignCurrencyBalances,
                        DebitCredit.Credit,
                        Money.Bdt(equivalentBdtAmount),
                        1.0m,
                        $"CFRC Outward Remittance Nostro Funding Credit Ref {referenceNumber} ({nostroAccountCode})");
                    break;
            }
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostBankGuaranteeIssuanceAsync(
        string branchSol,
        string bgNumber,
        decimal guaranteeAmountBdt,
        decimal cashMarginBdt,
        decimal commissionBdt,
        decimal vatBdt,
        CommissionSettlementSource commissionSource,
        CommissionRealizationMode realizationMode,
        string? operativeAccountNumber,
        string? commissionNostroAccountCode,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);

        // Leg 1: Contingent Contra Recognition (BRPD 5.4.1-i)
        voucher.AddEntry(
            StandardGlAccounts.CustomerLiabilityForBankGuarantees,
            DebitCredit.Debit,
            Money.Bdt(guaranteeAmountBdt),
            1.0m,
            $"BG Contingent Contra Debit (Asset) for {bgNumber}");
        voucher.AddEntry(
            StandardGlAccounts.BankLiabilityOnGuaranteesIssued,
            DebitCredit.Credit,
            Money.Bdt(guaranteeAmountBdt),
            1.0m,
            $"BG Contingent Contra Credit (Liability) for {bgNumber}");

        // Leg 2: Cash Margin Hold (BRPD 5.4.1-xii)
        if (cashMarginBdt > 0m)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCurrentDeposit,
                DebitCredit.Debit,
                Money.Bdt(cashMarginBdt),
                1.0m,
                $"BG Cash Margin Hold Debit Operative A/C {operativeAccountNumber ?? "APPLICANT"} for {bgNumber}");
            voucher.AddEntry(
                StandardGlAccounts.CustomerCashMarginDeposit,
                DebitCredit.Credit,
                Money.Bdt(cashMarginBdt),
                1.0m,
                $"BG Cash Margin Liability Credit for {bgNumber}");
        }

        // Leg 3: Commission + 15% Statutory NBR VAT from Operative CASA or Nostro A/C (BRPD 5.4.1-x, xi)
        if (commissionBdt > 0m || vatBdt > 0m)
        {
            decimal totalFee = commissionBdt + vatBdt;
            string debitGl = commissionSource == CommissionSettlementSource.NostroAccount
                ? StandardGlAccounts.NostroForeignCurrencyBalances
                : StandardGlAccounts.CustomerCurrentDeposit;
            string sourceDesc = commissionSource == CommissionSettlementSource.NostroAccount
                ? $"Nostro {commissionNostroAccountCode}"
                : $"Operative A/C {operativeAccountNumber}";

            voucher.AddEntry(
                debitGl,
                DebitCredit.Debit,
                Money.Bdt(totalFee),
                1.0m,
                $"BG Commission & 15% VAT Recovery via {sourceDesc} for {bgNumber}");

            if (commissionBdt > 0m)
            {
                string commissionCreditGl = realizationMode == CommissionRealizationMode.OneTimeUpfront
                    ? StandardGlAccounts.TradeCommissionAndFeeIncome
                    : StandardGlAccounts.UnearnedGuaranteeCommissionLiability;
                string commDesc = realizationMode == CommissionRealizationMode.OneTimeUpfront
                    ? $"BG Commission Income Upfront Realization for {bgNumber}"
                    : $"BG Deferred Commission Liability ({realizationMode}) for {bgNumber}";

                voucher.AddEntry(commissionCreditGl, DebitCredit.Credit, Money.Bdt(commissionBdt), 1.0m, commDesc);
            }

            if (vatBdt > 0m)
            {
                voucher.AddEntry(
                    StandardGlAccounts.StatutoryVatPayable,
                    DebitCredit.Credit,
                    Money.Bdt(vatBdt),
                    1.0m,
                    $"BG Commission 15% Statutory NBR VAT Payable for {bgNumber}");
            }
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostBankGuaranteeAmendmentAsync(
        string branchSol,
        string bgNumber,
        decimal amountDeltaBdt,
        decimal additionalCommissionBdt,
        decimal additionalVatBdt,
        CommissionSettlementSource commissionSource,
        CommissionRealizationMode realizationMode,
        string? operativeAccountNumber,
        string? commissionNostroAccountCode,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);

        if (amountDeltaBdt > 0m)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerLiabilityForBankGuarantees,
                DebitCredit.Debit,
                Money.Bdt(amountDeltaBdt),
                1.0m,
                $"BG Amendment Liability Enhancement Contra Debit for {bgNumber}");
            voucher.AddEntry(
                StandardGlAccounts.BankLiabilityOnGuaranteesIssued,
                DebitCredit.Credit,
                Money.Bdt(amountDeltaBdt),
                1.0m,
                $"BG Amendment Liability Enhancement Contra Credit for {bgNumber}");
        }
        else if (amountDeltaBdt < 0m)
        {
            decimal reduction = Math.Abs(amountDeltaBdt);
            voucher.AddEntry(
                StandardGlAccounts.BankLiabilityOnGuaranteesIssued,
                DebitCredit.Debit,
                Money.Bdt(reduction),
                1.0m,
                $"BG Amendment Value Reduction Contra Debit for {bgNumber}");
            voucher.AddEntry(
                StandardGlAccounts.CustomerLiabilityForBankGuarantees,
                DebitCredit.Credit,
                Money.Bdt(reduction),
                1.0m,
                $"BG Amendment Value Reduction Contra Credit for {bgNumber}");
        }

        if (additionalCommissionBdt > 0m || additionalVatBdt > 0m)
        {
            decimal totalFee = additionalCommissionBdt + additionalVatBdt;
            string debitGl = commissionSource == CommissionSettlementSource.NostroAccount
                ? StandardGlAccounts.NostroForeignCurrencyBalances
                : StandardGlAccounts.CustomerCurrentDeposit;

            voucher.AddEntry(
                debitGl,
                DebitCredit.Debit,
                Money.Bdt(totalFee),
                1.0m,
                $"BG Amendment Commission & VAT Debit for {bgNumber}");

            if (additionalCommissionBdt > 0m)
            {
                string commissionCreditGl = realizationMode == CommissionRealizationMode.OneTimeUpfront
                    ? StandardGlAccounts.TradeCommissionAndFeeIncome
                    : StandardGlAccounts.UnearnedGuaranteeCommissionLiability;

                voucher.AddEntry(
                    commissionCreditGl,
                    DebitCredit.Credit,
                    Money.Bdt(additionalCommissionBdt),
                    1.0m,
                    $"BG Amendment Commission Credit for {bgNumber}");
            }

            if (additionalVatBdt > 0m)
            {
                voucher.AddEntry(
                    StandardGlAccounts.StatutoryVatPayable,
                    DebitCredit.Credit,
                    Money.Bdt(additionalVatBdt),
                    1.0m,
                    $"BG Amendment 15% VAT Payable for {bgNumber}");
            }
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostBankGuaranteeMarginAdjustmentAsync(
        string branchSol,
        string bgNumber,
        GuaranteeMarginActionType actionType,
        decimal adjustmentAmountBdt,
        string operativeAccountNumber,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);

        if (actionType == GuaranteeMarginActionType.Increase)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCurrentDeposit,
                DebitCredit.Debit,
                Money.Bdt(adjustmentAmountBdt),
                1.0m,
                $"BG Cash Margin Top-Up Debit A/C {operativeAccountNumber} for {bgNumber}");
            voucher.AddEntry(
                StandardGlAccounts.CustomerCashMarginDeposit,
                DebitCredit.Credit,
                Money.Bdt(adjustmentAmountBdt),
                1.0m,
                $"BG Cash Margin Top-Up Credit for {bgNumber}");
        }
        else
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCashMarginDeposit,
                DebitCredit.Debit,
                Money.Bdt(adjustmentAmountBdt),
                1.0m,
                $"BG Cash Margin Partial Release Debit for {bgNumber}");
            voucher.AddEntry(
                StandardGlAccounts.CustomerCurrentDeposit,
                DebitCredit.Credit,
                Money.Bdt(adjustmentAmountBdt),
                1.0m,
                $"BG Cash Margin Refund Credit A/C {operativeAccountNumber} for {bgNumber}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostBankGuaranteeCommissionAccrualAsync(
        string branchSol,
        string bgNumber,
        int periodNumber,
        decimal accrualAmountBdt,
        string officerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.SystemGenerated);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == officerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.SystemGenerated, today, officerUserId);

        voucher.AddEntry(
            StandardGlAccounts.UnearnedGuaranteeCommissionLiability,
            DebitCredit.Debit,
            Money.Bdt(accrualAmountBdt),
            1.0m,
            $"BG Deferred Commission Amortization Debit (Period {periodNumber}) for {bgNumber}");
        voucher.AddEntry(
            StandardGlAccounts.TradeCommissionAndFeeIncome,
            DebitCredit.Credit,
            Money.Bdt(accrualAmountBdt),
            1.0m,
            $"BG Commission Income Realization Credit (Period {periodNumber}) for {bgNumber}");

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostBankGuaranteeClaimEncashmentAsync(
        string branchSol,
        string bgNumber,
        decimal claimAmountBdt,
        decimal marginAppropriatedBdt,
        decimal shortfallBdt,
        bool convertShortfallToForcedLoan,
        bool isOverseasBeneficiary,
        string? operativeAccountNumber,
        string? nostroAccountCode,
        string? forcedLoanReference,
        string supervisorUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == supervisorUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, supervisorUserId);

        // Leg 1: Extinguish Encashed Contingent Contra
        voucher.AddEntry(
            StandardGlAccounts.BankLiabilityOnGuaranteesIssued,
            DebitCredit.Debit,
            Money.Bdt(claimAmountBdt),
            1.0m,
            $"BG Claim Encashment Contra Extinguishment Debit for {bgNumber}");
        voucher.AddEntry(
            StandardGlAccounts.CustomerLiabilityForBankGuarantees,
            DebitCredit.Credit,
            Money.Bdt(claimAmountBdt),
            1.0m,
            $"BG Claim Encashment Contra Extinguishment Credit for {bgNumber}");

        // Leg 2: Funding & Beneficiary Payout
        if (marginAppropriatedBdt > 0m)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCashMarginDeposit,
                DebitCredit.Debit,
                Money.Bdt(marginAppropriatedBdt),
                1.0m,
                $"BG Held Cash Margin Appropriation for Claim on {bgNumber}");
        }

        if (shortfallBdt > 0m)
        {
            string shortfallGl = convertShortfallToForcedLoan
                ? StandardGlAccounts.CustomerLoansAdvances
                : StandardGlAccounts.CustomerCurrentDeposit;
            string shortfallDesc = convertShortfallToForcedLoan
                ? $"BG Invoked Forced Loan PAD-BG {forcedLoanReference} Debit for {bgNumber}"
                : $"BG Claim Shortfall Recovery Debit Operative A/C {operativeAccountNumber} for {bgNumber}";

            voucher.AddEntry(shortfallGl, DebitCredit.Debit, Money.Bdt(shortfallBdt), 1.0m, shortfallDesc);
        }

        string payoutGl = isOverseasBeneficiary
            ? StandardGlAccounts.NostroForeignCurrencyBalances
            : StandardGlAccounts.PayOrderPayable;
        string payoutDesc = isOverseasBeneficiary
            ? $"BG Claim Overseas Payout via Nostro {nostroAccountCode} for {bgNumber}"
            : $"BG Claim Pay Order Payable Issuance for {bgNumber}";

        voucher.AddEntry(payoutGl, DebitCredit.Credit, Money.Bdt(claimAmountBdt), 1.0m, payoutDesc);

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostBankGuaranteeCancellationAsync(
        string branchSol,
        string bgNumber,
        decimal remainingLiabilityBdt,
        decimal remainingCashMarginBdt,
        string? operativeAccountNumber,
        string supervisorUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == supervisorUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, supervisorUserId);

        if (remainingLiabilityBdt > 0m)
        {
            voucher.AddEntry(
                StandardGlAccounts.BankLiabilityOnGuaranteesIssued,
                DebitCredit.Debit,
                Money.Bdt(remainingLiabilityBdt),
                1.0m,
                $"BG Cancellation Contingent Contra Reversal Debit for {bgNumber}");
            voucher.AddEntry(
                StandardGlAccounts.CustomerLiabilityForBankGuarantees,
                DebitCredit.Credit,
                Money.Bdt(remainingLiabilityBdt),
                1.0m,
                $"BG Cancellation Contingent Contra Reversal Credit for {bgNumber}");
        }

        if (remainingCashMarginBdt > 0m)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCashMarginDeposit,
                DebitCredit.Debit,
                Money.Bdt(remainingCashMarginBdt),
                1.0m,
                $"BG Cancellation Cash Margin Refund Debit for {bgNumber}");
            voucher.AddEntry(
                StandardGlAccounts.CustomerCurrentDeposit,
                DebitCredit.Credit,
                Money.Bdt(remainingCashMarginBdt),
                1.0m,
                $"BG Cancellation Cash Margin Refund Credit A/C {operativeAccountNumber ?? "APPLICANT"} for {bgNumber}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostBackToBackLcIssuanceAsync(
        string branchSol,
        string b2bLcNumber,
        string masterLcNumber,
        decimal lcAmount,
        decimal cashMarginAmount,
        decimal commissionAmount,
        decimal vatAmount,
        string? operativeAccountNumber,
        string makerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == makerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);

        // Leg 1: Contingent Contra Recognition (BRPD 5.5.1-ix)
        voucher.AddEntry(
            StandardGlAccounts.CustomerLiabilityForLettersOfCredit,
            DebitCredit.Debit,
            Money.Bdt(lcAmount),
            1.0m,
            $"BTB LC Contingent Contra Debit {b2bLcNumber} (Master {masterLcNumber})");
        voucher.AddEntry(
            StandardGlAccounts.BankAcceptanceAndLcLiability,
            DebitCredit.Credit,
            Money.Bdt(lcAmount),
            1.0m,
            $"BTB LC Contingent Contra Credit {b2bLcNumber} (Master {masterLcNumber})");

        // Leg 2: Marginal Deposit Hold (BRPD 5.5.1-x)
        if (cashMarginAmount > 0m)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCurrentDeposit,
                DebitCredit.Debit,
                Money.Bdt(cashMarginAmount),
                1.0m,
                $"BTB LC Margin Hold Debit A/C {operativeAccountNumber ?? "EXPORTER"} for {b2bLcNumber}");
            voucher.AddEntry(
                StandardGlAccounts.CustomerCashMarginDeposit,
                DebitCredit.Credit,
                Money.Bdt(cashMarginAmount),
                1.0m,
                $"BTB LC Cash Margin Liability Credit for {b2bLcNumber}");
        }

        // Leg 3: Standard/Preferential Commission + 15% VAT (BRPD 5.5.1-xv, xvi)
        if (commissionAmount > 0m || vatAmount > 0m)
        {
            decimal totalFee = commissionAmount + vatAmount;
            voucher.AddEntry(
                StandardGlAccounts.CustomerCurrentDeposit,
                DebitCredit.Debit,
                Money.Bdt(totalFee),
                1.0m,
                $"BTB LC Commission & 15% VAT Debit A/C {operativeAccountNumber ?? "EXPORTER"} for {b2bLcNumber}");

            if (commissionAmount > 0m)
            {
                voucher.AddEntry(
                    StandardGlAccounts.TradeCommissionAndFeeIncome,
                    DebitCredit.Credit,
                    Money.Bdt(commissionAmount),
                    1.0m,
                    $"BTB LC Commission Income Credit for {b2bLcNumber}");
            }

            if (vatAmount > 0m)
            {
                voucher.AddEntry(
                    StandardGlAccounts.StatutoryVatPayable,
                    DebitCredit.Credit,
                    Money.Bdt(vatAmount),
                    1.0m,
                    $"BTB LC 15% Statutory VAT Credit for {b2bLcNumber}");
            }
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostBackToBackLcClosureAsync(
        string branchSol,
        string b2bLcNumber,
        decimal lcAmount,
        decimal cashMarginAmount,
        string? operativeAccountNumber,
        string officerUserId,
        string? checkerUserId = null,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveChecker = string.IsNullOrWhiteSpace(checkerUserId) || checkerUserId == officerUserId
            ? "SYSTEM_GL_AUTOPOST"
            : checkerUserId;

        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, officerUserId);

        if (lcAmount > 0m)
        {
            voucher.AddEntry(
                StandardGlAccounts.BankAcceptanceAndLcLiability,
                DebitCredit.Debit,
                Money.Bdt(lcAmount),
                1.0m,
                $"BTB LC Closure Contra Reversal Debit for {b2bLcNumber}");
            voucher.AddEntry(
                StandardGlAccounts.CustomerLiabilityForLettersOfCredit,
                DebitCredit.Credit,
                Money.Bdt(lcAmount),
                1.0m,
                $"BTB LC Closure Contra Reversal Credit for {b2bLcNumber}");
        }

        if (cashMarginAmount > 0m)
        {
            voucher.AddEntry(
                StandardGlAccounts.CustomerCashMarginDeposit,
                DebitCredit.Debit,
                Money.Bdt(cashMarginAmount),
                1.0m,
                $"BTB LC Closure Cash Margin Release Debit for {b2bLcNumber}");
            voucher.AddEntry(
                StandardGlAccounts.CustomerCurrentDeposit,
                DebitCredit.Credit,
                Money.Bdt(cashMarginAmount),
                1.0m,
                $"BTB LC Closure Cash Margin Refund Credit A/C {operativeAccountNumber ?? "EXPORTER"} for {b2bLcNumber}");
        }

        voucher.AuthorizeAndPost(effectiveChecker);
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostTreasuryDealReversalAsync(
        string branchSol,
        string dealReference,
        TreasuryDealType dealType,
        decimal settlementAmount,
        string currency,
        string makerUserId,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);

        var money = Money.Bdt(settlementAmount);
        voucher.AddEntry(StandardGlAccounts.NostroForeignCurrencyBalances, DebitCredit.Debit, money, 1.0m,
            $"Treasury Deal Reversal ({dealType}) Debit for {dealReference}");
        voucher.AddEntry(StandardGlAccounts.BangladeshBankSettlement, DebitCredit.Credit, money, 1.0m,
            $"Treasury Deal Reversal ({dealType}) Credit for {dealReference}");

        voucher.AuthorizeAndPost("SYSTEM_GL_AUTOPOST");
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostTreasurySecurityCouponAsync(
        string branchSol,
        string securityId,
        decimal netCouponAmount,
        decimal aitTaxAmount,
        string currency,
        string makerUserId,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);

        decimal gross = netCouponAmount + aitTaxAmount;
        voucher.AddEntry(StandardGlAccounts.BangladeshBankSettlement, DebitCredit.Debit, Money.Bdt(netCouponAmount), 1.0m,
            $"Treasury Security Net Coupon Receipt for {securityId}");
        if (aitTaxAmount > 0m)
        {
            voucher.AddEntry(StandardGlAccounts.StatutorySourceTaxPayable, DebitCredit.Debit, Money.Bdt(aitTaxAmount), 1.0m,
                $"Treasury Security Coupon AIT Deducted at Source for {securityId}");
        }
        voucher.AddEntry(StandardGlAccounts.LoanInterestIncome, DebitCredit.Credit, Money.Bdt(gross), 1.0m,
            $"Treasury Security Gross Coupon Income for {securityId}");

        voucher.AuthorizeAndPost("SYSTEM_GL_AUTOPOST");
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostTreasurySecurityRedemptionAsync(
        string branchSol,
        string securityId,
        decimal faceValueAmount,
        string currency,
        string makerUserId,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);
        var money = Money.Bdt(faceValueAmount);

        voucher.AddEntry(StandardGlAccounts.BangladeshBankSettlement, DebitCredit.Debit, money, 1.0m,
            $"Treasury Security Maturity Redemption Proceeds for {securityId}");
        voucher.AddEntry(StandardGlAccounts.TreasuryBondsHeldToMaturity, DebitCredit.Credit, money, 1.0m,
            $"Treasury Security Principal Derecognition on Maturity for {securityId}");

        voucher.AuthorizeAndPost("SYSTEM_GL_AUTOPOST");
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> PostTreasuryRepoOrDerivativeSettlementAsync(
        string branchSol,
        string contractReference,
        TreasuryDealType contractType,
        decimal settlementAmount,
        string currency,
        string makerUserId,
        CancellationToken ct = default)
    {
        var voucherNumber = GenerateVoucherNumber(branchSol, VoucherType.Transfer);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var voucher = new FinancialVoucher(voucherNumber, branchSol, VoucherType.Transfer, today, makerUserId);
        var money = Money.Bdt(settlementAmount);

        voucher.AddEntry(StandardGlAccounts.CallMoneyPlacementsWithBanks, DebitCredit.Debit, money, 1.0m,
            $"Treasury {contractType} Settlement Debit for {contractReference}");
        voucher.AddEntry(StandardGlAccounts.BangladeshBankSettlement, DebitCredit.Credit, money, 1.0m,
            $"Treasury {contractType} Settlement Credit for {contractReference}");

        voucher.AuthorizeAndPost("SYSTEM_GL_AUTOPOST");
        await _voucherRepository.AddAsync(voucher, ct);
        return voucher;
    }

    public async Task<FinancialVoucher> ReverseVoucherAsync(
        string voucherNumber,
        string reversalMakerUserId,
        string reversalCheckerUserId,
        string reason,
        CancellationToken ct = default)
    {
        var original = await _voucherRepository.GetByVoucherNumberAsync(voucherNumber, ct)
            ?? throw new KeyNotFoundException($"Financial voucher '{voucherNumber}' not found for reversal.");

        var revNumber = $"REV-{original.VoucherNumber}";
        var reversalVoucher = original.CreateReversal(revNumber, reversalMakerUserId, reason);
        reversalVoucher.AuthorizeAndPost(reversalCheckerUserId);

        await _voucherRepository.AddAsync(reversalVoucher, ct);
        return reversalVoucher;
    }
}
