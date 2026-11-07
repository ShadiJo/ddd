using Loan.Domain.Repayments.Enums;
using Loan.Domain.Repayments.ValueObjects;

namespace Loan.Domain.Repayments.Entities;

public class Installment
{
    public InstallmentId InstallmentId { get; private set; }
    public Sequence Sequence { get; private set; }
    public Money PrincipalAmount { get; private set; }
    public Money InterestAmount { get; private set; }
    public DueDate DueDate { get; private set; }
    public InstallmentStatus Status { get; private set; }

    public Money ScheduledAmount => PrincipalAmount + InterestAmount;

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

    internal (Money Amount, bool PenaltyApplied, Money PenlatyAmount) GetAmountToBePaid(
        PenaltyRules rules,
        DateTimeOffset now
    )
    {
        if (Status == InstallmentStatus.Paid)
            return (new Money(0.0M), false, new Money(0.0M));

        var baseAmount = InterestAmount.Amount + PrincipalAmount.Amount;
        var valueToBePaid = baseAmount;
        var penaltyAmount = 0.0M;

        var applyPenalty = Status == InstallmentStatus.Overdue;
        if (applyPenalty)
        {
            var numberOfDays = DateOnly.FromDateTime(now.Date).DayNumber - DueDate.Date.DayNumber;
            penaltyAmount = numberOfDays * rules.DailyAmount.Amount;
            valueToBePaid = baseAmount + penaltyAmount;
        }

        return (new Money(valueToBePaid), applyPenalty, new Money(penaltyAmount));
    }

    internal void MarkAsPaid()
    {
        if (Status == InstallmentStatus.Paid)
            throw new DomainException("this installment is already paid");

        Status = InstallmentStatus.Paid;
    }
}
