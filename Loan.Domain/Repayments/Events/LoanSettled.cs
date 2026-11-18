using Loan.Domain.Repayments.ValueObjects;

namespace Loan.Domain.Repayments.Events;

public sealed record LoanSettled(LoanId id, BorrowerId borrowerId, DateTimeOffset OccurredAt)
    : IDomainEvent;
