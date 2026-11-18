namespace Loan.Domain;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}