// ARCHITECTURAL INTENT: Amortization Repayment Schedule Item Entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clauses 4.2.4, 4.2.11, 4.2.16.
// Represents a single periodic installment in the loan amortization lifecycle.

using System;
using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Lending.Term;

public class RepaymentScheduleItem : Entity<Guid>
{
    public AccountNumber LoanAccountNumber { get; private set; }
    public int InstallmentNumber { get; private set; }
    public DateOnly DueDate { get; private set; }

    public Money OpeningPrincipal { get; private set; }
    public Money PrincipalDue { get; private set; }
    public Money InterestDue { get; private set; }
    public Money TotalInstallmentDue { get; private set; }
    public Money ClosingPrincipal { get; private set; }

    public Money PaidPrincipal { get; private set; }
    public Money PaidInterest { get; private set; }
    public ScheduleItemStatus Status { get; private set; }
    public DateTime? PaidAtUtc { get; private set; }

#pragma warning disable CS8618
    protected RepaymentScheduleItem() : base(Guid.NewGuid()) { }
#pragma warning restore CS8618

    public RepaymentScheduleItem(
        Guid id,
        AccountNumber loanAccountNumber,
        int installmentNumber,
        DateOnly dueDate,
        Money openingPrincipal,
        Money principalDue,
        Money interestDue,
        Money closingPrincipal) : base(id == Guid.Empty ? Guid.NewGuid() : id)
    {
        LoanAccountNumber = loanAccountNumber ?? throw new ArgumentNullException(nameof(loanAccountNumber));
        OpeningPrincipal = openingPrincipal ?? throw new ArgumentNullException(nameof(openingPrincipal));
        PrincipalDue = principalDue ?? throw new ArgumentNullException(nameof(principalDue));
        InterestDue = interestDue ?? throw new ArgumentNullException(nameof(interestDue));
        ClosingPrincipal = closingPrincipal ?? throw new ArgumentNullException(nameof(closingPrincipal));

        InstallmentNumber = installmentNumber;
        DueDate = dueDate;
        TotalInstallmentDue = principalDue + interestDue;

        PaidPrincipal = Money.Zero(Currency.BDT);
        PaidInterest = Money.Zero(Currency.BDT);
        Status = ScheduleItemStatus.Pending;
    }

    public void RecordPayment(Money principalPaid, Money interestPaid, DateTime paymentTime)
    {
        ArgumentNullException.ThrowIfNull(principalPaid, nameof(principalPaid));
        ArgumentNullException.ThrowIfNull(interestPaid, nameof(interestPaid));

        PaidPrincipal += principalPaid;
        PaidInterest += interestPaid;
        PaidAtUtc = paymentTime;

        if (PaidPrincipal >= PrincipalDue && PaidInterest >= InterestDue)
        {
            Status = ScheduleItemStatus.Paid;
        }
        else if (PaidPrincipal.Amount > 0 || PaidInterest.Amount > 0)
        {
            Status = ScheduleItemStatus.PartiallyPaid;
        }
    }

    public void MarkOverdue()
    {
        if (Status != ScheduleItemStatus.Paid)
        {
            Status = ScheduleItemStatus.Overdue;
        }
    }
}
