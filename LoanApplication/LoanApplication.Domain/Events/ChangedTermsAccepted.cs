using BuildingBlocks.Domain;
using LoanApplication.Domain.ValueObjects;

namespace LoanApplication.Domain.Events;

public sealed record ChangedTermsAccepted(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    LoanTerms AcceptedTerms,
    IReadOnlyList<Guarantor> Guarantors,
    DateTimeOffset OccurredAt
) : IDomainEvent;
