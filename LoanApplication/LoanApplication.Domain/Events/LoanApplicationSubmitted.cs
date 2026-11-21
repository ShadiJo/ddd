using BuildingBlocks.Domain;
using LoanApplication.Domain.ValueObjects;

namespace LoanApplication.Domain.Events;

public sealed record LoanApplicationSubmitted(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    LoanTerms RequestedTerms,
    IReadOnlyList<Guarantor> Guarantors,
    DateTimeOffset OccurredAt
) : IDomainEvent;
