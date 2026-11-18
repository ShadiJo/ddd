namespace LoanApplication.Domain;

public sealed record LoanApplicationSubmitted(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    LoanTerms RequestedTerms,
    IReadOnlyList<Guarantor> Guarantors,
    DateTimeOffset OccurredAt
) : IDomainEvent;
