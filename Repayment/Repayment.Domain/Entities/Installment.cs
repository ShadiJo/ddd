using BuildingBlocks.Domain;
using Repayment.Domain.Enums;
using Repayment.Domain.ValueObjects;

namespace Repayment.Domain.Entities;

public class Installment
{
    public InstallmentId InstallmentId { get; private set; }
    public Sequence Sequence { get; private set; }
    public Money PrincipalAmount { get; private set; }
    public Money InterestAmount { get; private set; }
    public DueDate DueDate { get; private set; }
    public InstallmentStatus Status { get; private set; }

    public Money ScheduledAmount => PrincipalAmount + InterestAmount;
    public Money? PenaltyAmount { get; private set; }
    public DateTimeOffset? PaidAt { get; private set; }
    public PaymentMethod? PaymentMethod { get; private set; }

    private Installment() { }

    internal Installment(
        Money principalAmount,
        Money interestAmount,
        Sequence sequence,
        DueDate dueDate
    )
    {
        InstallmentId = InstallmentId.New();
        Sequence = sequence;
        PrincipalAmount = principalAmount;
        InterestAmount = interestAmount;
        DueDate = dueDate;
        Status = InstallmentStatus.Pending;
    }

    internal void MarkAsOverdue()
    {
        if (Status != InstallmentStatus.Pending)
            throw new DomainException("Only pending installments can become overdue");

        Status = InstallmentStatus.Overdue;
    }

    internal PaymentDue GetAmountToBePaid(PenaltyRules rules, DateTimeOffset now)
    {
        if (Status == InstallmentStatus.Paid)
            throw new DomainException("This installment is already paid.");

        var penaltyAmount = 0.0M;
        if (Status == InstallmentStatus.Overdue)
        {
            var numberOfDays = DateOnly.FromDateTime(now.Date).DayNumber - DueDate.Date.DayNumber;
            penaltyAmount = numberOfDays * rules.DailyAmount.Amount;
        }

        var paymentDue = new PaymentDue(
            new Money(PrincipalAmount.Amount),
            new Money(InterestAmount.Amount),
            new Money(penaltyAmount)
        );

        return paymentDue;
    }

    internal void MarkAsPaid(PaymentDue due, PaymentMethod method, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(due);

        if (Status is not (InstallmentStatus.Pending or InstallmentStatus.Overdue))
            throw new DomainException("Only unpaid installments can be paid.");

        Status = InstallmentStatus.Paid;
        PenaltyAmount = due.Penalty;
        PaidAt = now;
        PaymentMethod = method;
    }

    internal PaymentDue GetPaymentDue(PenaltyRules rules, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(rules);

        if (Status == InstallmentStatus.Paid)
            throw new DomainException("This installment is already paid.");

        var daysLate = Math.Max(0, today.DayNumber - DueDate.Date.DayNumber);
        var penalty = new Money(daysLate * rules.DailyAmount.Amount);

        return new PaymentDue(PrincipalAmount, InterestAmount, penalty);
    }

    internal PaymentDue GetSettlementDue(PenaltyRules rules, DateOnly today)
    {
        var due = GetPaymentDue(rules, today);

        // Not yet due: the unelapsed period carries no interest.
        return DueDate.Date > today
            ? due with { Interest = new Money(0) }
            : due;
    }
}
