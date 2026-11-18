namespace LoanApplication.Domain;

public sealed record ChangedTermsDeclined(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    EmployeeId ConditionallyApprovedBy,
    DateTimeOffset OccurredAt) : IDomainEvent;