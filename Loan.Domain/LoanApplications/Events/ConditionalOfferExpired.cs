namespace Loan.Domain.LoanApplications.ValueObjects;

public sealed record ConditionalOfferExpired(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    DateTimeOffset OccurredAt
) : IDomainEvent;