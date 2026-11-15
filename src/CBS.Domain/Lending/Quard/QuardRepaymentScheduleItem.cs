// ARCHITECTURAL INTENT: Quard Financing Repayment Schedule Item Entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clause 4.3.3.
// Generates monthly standing-instruction amortization items.
// Invariant: Interest rate and interest due are strictly 0.00m.

using System;
using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.ValueObjects;

namespace CBS.Domain.Lending.Quard;

public class QuardRepaymentScheduleItem : Entity<Guid>
{
    public AccountNumber LoanAccountNumber { get; private set; }
    public int InstallmentNumber { get; private set; }
    public DateOnly DueDate { get; private set; }

    public Money OpeningPrincipal { get; private set; }
    public Money PrincipalDue { get; private set; }
    public Money FeeDue { get; private set; }
    public Money TotalDue => PrincipalDue + FeeDue;

    public Money PrincipalPaid { get; private set; }
    public Money FeePaid { get; private set; }
    public Money TotalPaid => PrincipalPaid + FeePaid;

    public Money ClosingPrincipal { get; private set; }
    public QuardScheduleItemStatus Status { get; private set; }
    public DateOnly? PaidDate { get; private set; }

#pragma warning disable CS8618
    protected QuardRepaymentScheduleItem() : base(Guid.NewGuid()) { }
#pragma warning restore CS8618

    public QuardRepaymentScheduleItem(
        Guid id,
        AccountNumber loanAccountNumber,
        int installmentNumber,
        DateOnly dueDate,
        Money openingPrincipal,
        Money principalDue,
        Money feeDue,
        Money closingPrincipal) : base(id == Guid.Empty ? Guid.NewGuid() : id)
    {
        LoanAccountNumber = loanAccountNumber ?? throw new ArgumentNullException(nameof(loanAccountNumber));
        OpeningPrincipal = openingPrincipal ?? throw new ArgumentNullException(nameof(openingPrincipal));
        PrincipalDue = principalDue ?? throw new ArgumentNullException(nameof(principalDue));
        FeeDue = feeDue ?? throw new ArgumentNullException(nameof(feeDue));
        ClosingPrincipal = closingPrincipal ?? throw new ArgumentNullException(nameof(closingPrincipal));

        if (installmentNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(installmentNumber), "Installment number must be >= 1.");

        InstallmentNumber = installmentNumber;
        DueDate = dueDate;
        PrincipalPaid = Money.Zero(openingPrincipal.Currency);
        FeePaid = Money.Zero(openingPrincipal.Currency);
        Status = QuardScheduleItemStatus.Pending;
    }

    public void ApplyPayment(ref Money availableFeePayment, ref Money availablePrincipalPayment, DateOnly paymentDate)
    {
        // 1. Recover Admin Fee
        if (FeePaid < FeeDue && availableFeePayment.Amount > 0)
        {
            var feeShortfall = FeeDue - FeePaid;
            var feeToPay = feeShortfall < availableFeePayment ? feeShortfall : availableFeePayment;
            FeePaid += feeToPay;
            availableFeePayment -= feeToPay;
        }

        // 2. Recover Principal
        if (PrincipalPaid < PrincipalDue && availablePrincipalPayment.Amount > 0)
        {
            var principalShortfall = PrincipalDue - PrincipalPaid;
            var principalToPay = principalShortfall < availablePrincipalPayment ? principalShortfall : availablePrincipalPayment;
            PrincipalPaid += principalToPay;
            availablePrincipalPayment -= principalToPay;
        }

        if (PrincipalPaid >= PrincipalDue && FeePaid >= FeeDue)
        {
            Status = QuardScheduleItemStatus.Paid;
            PaidDate = paymentDate;
        }
        else if (PrincipalPaid.Amount > 0 || FeePaid.Amount > 0)
        {
            Status = QuardScheduleItemStatus.PartiallyPaid;
        }
    }

    public void MarkOverdue()
    {
        if (Status == QuardScheduleItemStatus.Pending || Status == QuardScheduleItemStatus.PartiallyPaid)
        {
            Status = QuardScheduleItemStatus.Overdue;
        }
    }
}
