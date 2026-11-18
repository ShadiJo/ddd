namespace LoanApplication.Contracts;

public sealed record LoanApplicationFinalizedIntegrationEvent(
    Guid EventId,                 // for idempotency
    Guid ApplicationId,
    Guid BorrowerId,
    decimal Amount,
    int PaymentPeriodMonths,
    decimal InterestRatePercent,
    IReadOnlyList<GuarantorDto> Guarantors,
    DateTimeOffset OccurredAt);

public sealed record GuarantorDto(string FullName, string PhoneNumber);