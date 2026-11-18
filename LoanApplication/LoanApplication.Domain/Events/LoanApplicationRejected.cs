namespace LoanApplication.Domain;

public sealed record LoanApplicationRejected(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    EmployeeId RejectedBy,
    RejectionReason RejectionReason,
    DateTimeOffset OccurredAt
) : IDomainEvent;

