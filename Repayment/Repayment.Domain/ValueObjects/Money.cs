using BuildingBlocks.Domain;

namespace Repayment.Domain.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }

    public Money(decimal amount)
    {
        if (Amount < 0)
        {
            throw new DomainException("Money cannot be negative");
        }

        Amount = amount;
    }

    public bool IsGreaterThan(Money other) => other.Amount < Amount;

    public static Money operator +(Money left, Money right) =>
        new Money(left.Amount + right.Amount);
}
