namespace Loan.Domain.LoanApplications.ValueObjects;

public sealed record LoanApplicationRejected(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    EmployeeId RejectedBy,
    RejectionReason RejectionReason,
    DateTimeOffset OccurredAt
) : IDomainEvent;

