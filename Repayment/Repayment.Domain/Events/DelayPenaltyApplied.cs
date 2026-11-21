using BuildingBlocks.Domain;
using Repayment.Domain.ValueObjects;

namespace Repayment.Domain.Events;

public sealed record DelayPenaltyApplied(
    LoanId id,
    BorrowerId borrowerId,
    Sequence sequence,
    object penalty,
    DateTimeOffset OccurredAt
) : IDomainEvent;
