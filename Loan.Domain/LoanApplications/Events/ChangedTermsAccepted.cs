namespace Loan.Domain.LoanApplications.ValueObjects;

public sealed record ChangedTermsAccepted(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    LoanTerms AcceptedTerms,
    IReadOnlyList<Guarantor> Guarantors,
    DateTimeOffset OccurredAt
) : IDomainEvent;
