namespace LoanApplication.Domain;

public sealed record ConditionalOfferExpired(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    DateTimeOffset OccurredAt
) : IDomainEvent;