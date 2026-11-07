namespace Loan.Domain.Repayments.ValueObjects;

public sealed record PaymentDue(Money Principal, Money Interest, Money Penalty)
{
    public Money Total => new(Principal.Amount + Interest.Amount + Penalty.Amount);
    public bool HasPenalty => Penalty.Amount > 0;
}