using BuildingBlocks.Domain;
using LoanApplication.Domain.ValueObjects;

namespace LoanApplication.Domain.Events;

public sealed record LoanApplicationRejected(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    EmployeeId RejectedBy,
    RejectionReason RejectionReason,
    DateTimeOffset OccurredAt
) : IDomainEvent;

