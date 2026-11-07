namespace Loan.Domain.LoanApplications.ValueObjects;

public sealed record LoanApplicationConditionallyApproved(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    EmployeeId RConditionallyApprovedBy,
    LoanTerms proposedTerms,
    ConditionallyApprovedReason ConditionallyApprovedReason,
    DateTimeOffset OccurredAt
) : IDomainEvent;

