using Loan.Domain.Repayments.ValueObjects;

namespace Loan.Domain.Repayments.Events;

public sealed record DelayPenaltyApplied(
    LoanId id,
    BorrowerId borrowerId,
    Sequence sequence,
    object penalty,
    DateTimeOffset OccurredAt
) : IDomainEvent;
