using BuildingBlocks.Domain;
namespace Repayment.Domain.ValueObjects;

public sealed record Sequence
{
    public int Value { get; }

    public Sequence(int value)
    {
        if (value <= 0)
            throw new DomainException("Value can not be less than or equal to zero");

        Value = value;
    }
}
