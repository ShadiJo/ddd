namespace LoanApplication.Domain;

public sealed record LoanApplicationApproved(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    LoanTerms ApprovedTerms,
    EmployeeId ApprovedBy,
    IReadOnlyList<Guarantor> Guarantors,
    DateTimeOffset OccurredAt
) : IDomainEvent;
