using BuildingBlocks.Domain;

namespace LoanApplication.Domain.ValueObjects;

public sealed record InterestRate
{
    public decimal Percent { get; }

    public InterestRate(decimal percent)
    {
        if (percent <= 0)
            throw new DomainException("Interest rate cannot be negative.");

        Percent = percent;
    }
}
