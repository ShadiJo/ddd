namespace LoanApplication.Domain;

public sealed record ChangedTermsAccepted(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    LoanTerms AcceptedTerms,
    IReadOnlyList<Guarantor> Guarantors,
    DateTimeOffset OccurredAt
) : IDomainEvent;
