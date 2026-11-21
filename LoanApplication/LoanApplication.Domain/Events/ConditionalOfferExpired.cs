using BuildingBlocks.Domain;
using LoanApplication.Domain.ValueObjects;

namespace LoanApplication.Domain.Events;

public sealed record ConditionalOfferExpired(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    DateTimeOffset OccurredAt
) : IDomainEvent;