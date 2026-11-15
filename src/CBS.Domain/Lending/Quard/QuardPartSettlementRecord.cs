// ARCHITECTURAL INTENT: Quard Financing Part Settlement Record Entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clause 4.3.8.
// Part settlement reduces the outstanding principal debt and either:
// Option A: Reduces tenor while keeping installment amount constant.
// Option B: Reduces monthly installment while keeping remaining tenor constant.

using System;
using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Lending.Quard;

public class QuardPartSettlementRecord : Entity<Guid>
{
    public AccountNumber LoanAccountNumber { get; private set; }
    public Money SettlementAmount { get; private set; }
    public QuardPartSettlementOption Option { get; private set; }
    public DateOnly SettlementDate { get; private set; }

    public Money PreSettlementPrincipal { get; private set; }
    public Money PostSettlementPrincipal { get; private set; }

    public int PreSettlementTenorMonths { get; private set; }
    public int PostSettlementTenorMonths { get; private set; }

    public Money PreSettlementInstallment { get; private set; }
    public Money PostSettlementInstallment { get; private set; }

    public string ProcessedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

#pragma warning disable CS8618
    protected QuardPartSettlementRecord() : base(Guid.NewGuid()) { }
#pragma warning restore CS8618

    public QuardPartSettlementRecord(
        Guid id,
        AccountNumber loanAccountNumber,
        Money settlementAmount,
        QuardPartSettlementOption option,
        DateOnly settlementDate,
        Money preSettlementPrincipal,
        Money postSettlementPrincipal,
        int preSettlementTenorMonths,
        int postSettlementTenorMonths,
        Money preSettlementInstallment,
        Money postSettlementInstallment,
        string processedByUserId) : base(id == Guid.Empty ? Guid.NewGuid() : id)
    {
        LoanAccountNumber = loanAccountNumber ?? throw new ArgumentNullException(nameof(loanAccountNumber));
        SettlementAmount = settlementAmount ?? throw new ArgumentNullException(nameof(settlementAmount));
        PreSettlementPrincipal = preSettlementPrincipal ?? throw new ArgumentNullException(nameof(preSettlementPrincipal));
        PostSettlementPrincipal = postSettlementPrincipal ?? throw new ArgumentNullException(nameof(postSettlementPrincipal));
        PreSettlementInstallment = preSettlementInstallment ?? throw new ArgumentNullException(nameof(preSettlementInstallment));
        PostSettlementInstallment = postSettlementInstallment ?? throw new ArgumentNullException(nameof(postSettlementInstallment));

        if (string.IsNullOrWhiteSpace(processedByUserId))
            throw new ArgumentException("Processing user ID is required.", nameof(processedByUserId));

        if (settlementAmount.Amount <= 0)
        {
            throw new InvariantViolationException(
                "InvalidQuardPartSettlementAmountInvariant",
                "BRPD 4.3.8",
                "Part settlement amount must be strictly positive.");
        }

        Option = option;
        SettlementDate = settlementDate;
        PreSettlementTenorMonths = preSettlementTenorMonths;
        PostSettlementTenorMonths = postSettlementTenorMonths;
        ProcessedByUserId = processedByUserId.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }
}
