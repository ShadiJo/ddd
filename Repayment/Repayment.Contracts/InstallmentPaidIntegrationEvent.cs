namespace Repayment.Contracts
{
    public sealed record InstallmentPaidIntegrationEvent
    (Guid EventId,
        Guid LoanId,
        Guid BorrowerId,
        int InstallmentNumber,
        DateOnly DueDate,
        DateOnly PaidOn,
        string PaymentMethod,
        DateTimeOffset OccurredAt
       );

}
