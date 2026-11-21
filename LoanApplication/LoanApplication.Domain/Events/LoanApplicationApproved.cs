using BuildingBlocks.Domain;
using LoanApplication.Domain.ValueObjects;

namespace LoanApplication.Domain.Events;

public sealed record LoanApplicationApproved(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    LoanTerms ApprovedTerms,
    EmployeeId ApprovedBy,
    IReadOnlyList<Guarantor> Guarantors,
    DateTimeOffset OccurredAt
) : IDomainEvent;
