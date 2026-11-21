using BuildingBlocks.Domain;
using LoanApplication.Domain.ValueObjects;

namespace LoanApplication.Domain.Events;

public sealed record LoanApplicationConditionallyApproved(
    LoanApplicationId ApplicationId,
    EmployeeId BorrowerId,
    EmployeeId RConditionallyApprovedBy,
    LoanTerms proposedTerms,
    ConditionallyApprovedReason ConditionallyApprovedReason,
    DateTimeOffset OccurredAt
) : IDomainEvent;

