namespace Loan.Domain.LoanApplications.ValueObjects;

public sealed record LoanApplicationSubmitted(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    LoanTerms RequestedTerms,
    IReadOnlyList<Guarantor> Guarantors,
    DateTimeOffset OccurredAt
) : IDomainEvent;
