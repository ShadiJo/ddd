
using BuildingBlocks.Domain;
using LoanApplication.Domain.Enums;
using LoanApplication.Domain.Events;
using LoanApplication.Domain.ValueObjects;

namespace LoanApplication.Domain.Entities;

public class LoanApplication : AggregateRoot<LoanApplicationId>
{
    private readonly List<Guarantor> _guarantors = new();

    public EmployeeId BorrowerId { get; private set; }
    public LoanApplicationStatus Status { get; private set; }
    public DateTimeOffset SubmittedAt { get; private set; }
    public IReadOnlyList<Guarantor> Guarantors => _guarantors;
    public LoanTerms RequestedTerms { get; private set; }
    public LoanTerms? ProposedTerms { get; private set; }
    public EmployeeId? DecidedBy { get; private set; }
    public DateTimeOffset? DecidedAt { get; private set; }
    public DateTimeOffset? BorrowerRespondedAt { get; private set; }
    public DateTimeOffset? ConditionalOfferExpiresAt { get; private set; }

    private LoanApplication() { }

    public static LoanApplication Submit(
        EmployeeId borrowerId,
        LoanTerms requestedTerms,
        IEnumerable<Guarantor> guarantors,
        LoanApplicationRules rules,
        DateTimeOffset now
    )
    {
        ArgumentNullException.ThrowIfNull(requestedTerms);
        ArgumentNullException.ThrowIfNull(guarantors);
        ArgumentNullException.ThrowIfNull(rules);

        var guarantorList = guarantors.ToList();

        if (requestedTerms.Amount.Value.IsGreaterThan(rules.MaxLoanAmount))
            throw new DomainException("Requested amount exceeds the maximum allowed loan amount.");

        if (rules.AllowedPaymentPeriodsInMonths.Contains(requestedTerms.Period.Months))
            throw new DomainException("Requested amount must be greater than zero.");

        // Invariants: payment period
        if (!rules.AllowedPaymentPeriodsInMonths.Contains(requestedTerms.Period.Months))
            throw new DomainException("Payment period is not one of the allowed values.");

        // Invariants: guarantors
        if (guarantorList.Count == 0 || guarantorList.Count < rules.MinGuarantorCount)
            throw new DomainException(
                $"At least {Math.Max(1, rules.MinGuarantorCount)} guarantor(s) are required."
            );

        if (guarantorList.Any(g => g.EmployeeId == borrowerId))
            throw new DomainException("The borrower cannot be their own guarantor.");

        if (guarantorList.Distinct().Count() != guarantorList.Count)
            throw new DomainException("The same guarantor cannot be added twice.");

        var loanApplication = new LoanApplication()
        {
            Id = LoanApplicationId.New(),
            BorrowerId = borrowerId,
            SubmittedAt = now,
            RequestedTerms = requestedTerms,
            Status = LoanApplicationStatus.Submitted,
        };
        loanApplication._guarantors.AddRange(guarantors);

        loanApplication.Raise(
            new LoanApplicationSubmitted(
                loanApplication.Id,
                borrowerId,
                requestedTerms,
                loanApplication._guarantors.ToList().AsReadOnly(),
                now
            )
        );

        return loanApplication;
    }

    public void Approve(EmployeeId officerId, DateTimeOffset now)
    {
        EnsureCanBeDecidedBy(officerId, now);

        Status = LoanApplicationStatus.Approved;
        DecidedAt = now;
        DecidedBy = officerId;

        Raise(
            new LoanApplicationApproved(
                Id,
                BorrowerId,
                RequestedTerms,
                DecidedBy.Value,
                _guarantors.ToList().AsReadOnly(),
                now
            )
        );
    }

    public void Reject(EmployeeId officerId, RejectionReason rejectionReason, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(rejectionReason);
        EnsureCanBeDecidedBy(officerId, now);

        Status = LoanApplicationStatus.Rejected;
        DecidedAt = now;
        DecidedBy = officerId;

        Raise(new LoanApplicationRejected(Id, BorrowerId, DecidedBy.Value, rejectionReason, now));
    }

    public void ConditionallyApprove(
        EmployeeId officerId,
        ConditionallyApprovedReason reason,
        LoanTerms proposedTerms,
        LoanApplicationRules rules,
        DateTimeOffset now
    )
    {
        ArgumentNullException.ThrowIfNull(reason);
        EnsureCanBeDecidedBy(officerId, now);

        if (proposedTerms == RequestedTerms)
            throw new DomainException("Proposed terms must differ from the requested terms.");

        if (proposedTerms.Amount.Value.IsGreaterThan(RequestedTerms.Amount.Value))
            throw new DomainException("Proposed amount exceeds the requested amount.");

        if (!rules.AllowedPaymentPeriodsInMonths.Contains(proposedTerms.Period.Months))
            throw new DomainException("Proposed payment period is not one of the allowed values.");

        Status = LoanApplicationStatus.ConditionallyApproved;
        ProposedTerms = proposedTerms;
        DecidedBy = officerId;
        DecidedAt = now;
        ConditionalOfferExpiresAt = now + rules.ConditionalApprovalValidity;

        Raise(
            new LoanApplicationConditionallyApproved(
                Id,
                BorrowerId,
                DecidedBy.Value,
                proposedTerms,
                reason,
                now
            )
        );
    }

    public void AcceptChangedTerms(EmployeeId acceptedBy, DateTimeOffset now)
    {
        if (Status != LoanApplicationStatus.ConditionallyApproved)
            throw new DomainException(
                "Only conditionally approved applications can have their changed terms accepted."
            );

        if (ProposedTerms == null)
            throw new DomainException(
                "Proposed terms must have a value before changed terms being accepted."
            );

        if (acceptedBy != BorrowerId)
            throw new DomainException("Only the borrower can accept the proposed terms.");

        Status = LoanApplicationStatus.Approved;
        BorrowerRespondedAt = now;

        Raise(
            new ChangedTermsAccepted(
                Id,
                BorrowerId,
                ProposedTerms,
                _guarantors.ToList().AsReadOnly(),
                now
            )
        );
    }

    public void DeclineChangedTerms(EmployeeId declinedBy, DateTimeOffset now)
    {
        EnsureTermsCanBeAnsweredBy(declinedBy);

        Status = LoanApplicationStatus.DeclinedByBorrower;
        BorrowerRespondedAt = now;

        Raise(new ChangedTermsDeclined(Id, BorrowerId, DecidedBy!.Value, now));
    }

    public void Expire(DateTimeOffset now)
    {
        if (Status != LoanApplicationStatus.ConditionallyApproved)
            throw new DomainException("Only a pending conditional offer can expire.");

        if (now < ConditionalOfferExpiresAt)
            throw new DomainException("The offer has not reached its expiry time.");

        Status = LoanApplicationStatus.Expired;

        Raise(new ConditionalOfferExpired(Id, BorrowerId, now));
    }

    private void EnsureCanBeDecidedBy(EmployeeId officerId, DateTimeOffset now)
    {
        if (Status != LoanApplicationStatus.Submitted)
            throw new DomainException("Only submitted applications can be decided.");

        if (BorrowerId == officerId)
            throw new DomainException("The officer cannot be the borrower.");

        if (now >= ConditionalOfferExpiresAt)
            throw new DomainException("The offer has expired.");
    }

    private void EnsureTermsCanBeAnsweredBy(EmployeeId employeeId)
    {
        if (Status != LoanApplicationStatus.ConditionallyApproved)
            throw new DomainException(
                "Only conditionally approved applications can have their changed terms answered."
            );

        if (employeeId != BorrowerId)
            throw new DomainException("Only the borrower can respond to the proposed terms.");
    }
}
