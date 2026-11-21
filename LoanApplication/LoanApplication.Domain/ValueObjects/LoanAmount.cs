using BuildingBlocks.Domain;

namespace LoanApplication.Domain.ValueObjects;

public sealed record LoanAmount
{
    public Money Value { get; }

    public LoanAmount(Money value)
    {
        if (value.Amount <= 0)
            throw new DomainException("Loan amount must be greater than zero.");
        Value = value;
    }
}