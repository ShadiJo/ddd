using BuildingBlocks.Domain;
using LoanApplication.Domain.ValueObjects;

namespace LoanApplication.Domain.Events;

public sealed record ChangedTermsDeclined(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    EmployeeId ConditionallyApprovedBy,
    DateTimeOffset OccurredAt) : IDomainEvent;