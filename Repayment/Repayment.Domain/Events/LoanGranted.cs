using BuildingBlocks.Domain;
using Repayment.Domain.ValueObjects;

namespace Repayment.Domain.Events;

public sealed record LoanGranted(
    LoanId LoanId,
    Guid LoanApplicationId,
    InterestRate InterestRate,
    Money Amount,
    PaymentPeriod PaymentPeriod,
    DateTimeOffset OccurredAt
) : IDomainEvent;
