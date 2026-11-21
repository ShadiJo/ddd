using BuildingBlocks.Domain;
using Repayment.Domain.ValueObjects;

namespace Repayment.Domain.Events;

public sealed record InstallmentPaid(
    LoanId id,
    BorrowerId borrowerId,
    Sequence sequence,
    DueDate dueDate,
    DateTimeOffset OccurredAt,
    object total1,
    object total
) : IDomainEvent;
