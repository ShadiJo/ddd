using BuildingBlocks.Domain;
using Repayment.Domain.ValueObjects;

namespace Repayment.Domain.Events;

public sealed record LoanSettled(LoanId id, BorrowerId borrowerId, DateTimeOffset OccurredAt)
    : IDomainEvent;
