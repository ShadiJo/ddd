namespace Loan.Domain.LoanApplications.ValueObjects;

public sealed record ChangedTermsDeclined(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    EmployeeId ConditionallyApprovedBy,
    DateTimeOffset OccurredAt) : IDomainEvent;