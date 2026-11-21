using BuildingBlocks.Domain;

namespace Repayment.Domain.ValueObjects;

public sealed record PaymentPeriod
{
    public int Months { get; }

    public PaymentPeriod(int months)
    {
        if (months <= 0)
            throw new DomainException("Payment period must be positive.");

        Months = months;
    }
}
