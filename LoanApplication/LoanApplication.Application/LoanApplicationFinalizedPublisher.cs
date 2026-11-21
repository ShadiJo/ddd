using BuildingBlocks.Application;
using LoanApplication.Contracts;
using LoanApplication.Domain.Events;
using LoanApplication.Domain.ValueObjects;
using System;

namespace LoanApplication.Application;

public class LoanApplicationFinalizedPublisher : IDomainEventHandler<ChangedTermsAccepted>, IDomainEventHandler<LoanApplicationApproved>
{
    private readonly IOutbox _outbox;
    public LoanApplicationFinalizedPublisher(IOutbox outbox) => _outbox = outbox;

    public Task Handle(ChangedTermsAccepted e, CancellationToken ct)
      => Publish(e.ApplicationId, e.BorrowerId, e.AcceptedTerms, e.Guarantors, e.OccurredAt, ct);

    public Task Handle(LoanApplicationApproved e, CancellationToken ct)
        => Publish(e.ApplicationId, e.BorrowerId, e.ApprovedTerms, e.Guarantors, e.OccurredAt, ct);

    private Task Publish(LoanApplicationId applicationId, EmployeeId borrowerId,
                                LoanTerms terms, IReadOnlyList<Guarantor> guarantors,
                                DateTimeOffset occurredAt, CancellationToken ct)
    {
        var loanApplicationFinalizedDomainEvent = new LoanApplicationFinalizedIntegrationEvent(Guid.NewGuid(),
                                                                                               applicationId.Id,
                                                                                               borrowerId.Value,
                                                                                               terms.Amount.Value.Amount,
                                                                                               terms.Period.Months,
                                                                                               terms.Rate.Percent,
                                                                                               guarantors.Select(p => new GuarantorDto(p.FullName, p.PhoneNumber.Value)).ToList(),
                                                                                               occurredAt);

        return _outbox.Add(loanApplicationFinalizedDomainEvent);
    }
}
