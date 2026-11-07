namespace Loan.Domain.LoanApplications.ValueObjects;

public sealed record LoanApplicationApproved(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    LoanTerms ApprovedTerms,
    EmployeeId ApprovedBy,
    IReadOnlyList<Guarantor> Guarantors,
    DateTimeOffset OccurredAt
) : IDomainEvent;
