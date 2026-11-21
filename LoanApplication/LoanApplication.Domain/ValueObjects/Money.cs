using BuildingBlocks.Domain;

namespace LoanApplication.Domain.ValueObjects;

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
}
