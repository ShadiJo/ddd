using System.Data;
using BuildingBlocks.Domain;
using Repayment.Domain.Enums;
using Repayment.Domain.Events;
using Repayment.Domain.ValueObjects;

namespace Repayment.Domain.Entities;

public class Loan : AggregateRoot<LoanId>
{
    private List<Installment> _installments = new();
    private List<LoanGuarantor> _guarantors = new();

    public Guid LoanApplicationId { get; private set; }
    public BorrowerId BorrowerId { get; private set; }
    public Money Amount { get; private set; }
    public InterestRate InterestRate { get; private set; }
    public PaymentPeriod PaymentPeriod { get; private set; }
    public LoanStatus Status { get; private set; }
    public IReadOnlyList<Installment> Installments => _installments.AsReadOnly();
    public IReadOnlyList<LoanGuarantor> Guarantors => _guarantors.AsReadOnly();

    private Loan() { }

    public static Loan Grant(
        BorrowerId borrowerId,
        Guid loanApplicationId,
        Money grantAmount,
        InterestRate interestRate,
        PaymentPeriod paymentPeriod,
        DateTimeOffset grantDate,
        List<LoanGuarantor> loanGuarantors
    )
    {
        if (grantAmount.Amount == 0)
            throw new DomainException("grantAmount can not be zero");

        List<Installment> installments = ScheduleInstallments(
            grantAmount,
            interestRate,
            paymentPeriod,
            grantDate
        );

        var loan = new Loan()
        {
            Id = LoanId.New(),
            LoanApplicationId = loanApplicationId,
            BorrowerId = borrowerId,
            Amount = grantAmount,
            InterestRate = interestRate,
            PaymentPeriod = paymentPeriod,
            Status = LoanStatus.Active,
            _installments = installments,
            _guarantors = loanGuarantors
        };

        loan.Raise(
            new LoanGranted(
                loan.Id,
                loanApplicationId,
                interestRate,
                loan.Amount,
                loan.PaymentPeriod,
                grantDate
            )
        );

        return loan;
    }

    public void MarkOverdueInstallments(DateTimeOffset now)
    {
        var overdueInstallments = _installments
            .Where(p =>
                p.DueDate.Date < DateOnly.FromDateTime(now.Date)
                && p.Status == InstallmentStatus.Pending
            )
            .ToList();

        foreach (var installment in overdueInstallments)
        {
            installment.MarkAsOverdue();
            Raise(
                new InstallmentBecameOverdue(
                    BorrowerId,
                    Id,
                    installment.InstallmentId,
                    installment.ScheduledAmount,
                    installment.Sequence,
                    installment.DueDate,
                    now
                )
            );
        }
    }

    private Installment? NextUnpaid() =>
        _installments
            .Where(i => i.Status != InstallmentStatus.Paid)
            .OrderBy(i => i.Sequence.Value)
            .FirstOrDefault();

    private static DateOnly Today(DateTimeOffset now) => DateOnly.FromDateTime(now.Date);

    public PaymentDue? GetPaymentDue(PenaltyRules rules, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(rules);
        return NextUnpaid()?.GetPaymentDue(rules, Today(now));
    }

    public void PayInstallment(
        PenaltyRules rules,
        Money paidAmount,
        PaymentMethod method,
        DateTimeOffset now
    )
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(paidAmount);

        var installment =
            NextUnpaid() ?? throw new DomainException("There is no installment to be paid.");

        var due = installment.GetPaymentDue(rules, Today(now));
        if (paidAmount != due.Total)
            throw new DomainException($"The amount due is {due.Total.Amount}.");

        MarkOverdueInstallments(now); // events and state stay consistent
        installment.MarkAsPaid(due, method, now);

        if (due.HasPenalty)
            Raise(new DelayPenaltyApplied(Id, BorrowerId, installment.Sequence, due.Penalty, now));

        Raise(
            new InstallmentPaid(
                Id,
                BorrowerId,
                installment.Sequence,
                installment.DueDate,
                now,
                due.Total,
                method
            )
        );

        if (_installments.All(i => i.Status == InstallmentStatus.Paid))
        {
            Status = LoanStatus.Settled;
            Raise(new LoanSettled(Id, BorrowerId, now));
        }
    }

    private static List<Installment> ScheduleInstallments(
        Money grantAmount,
        InterestRate rate,
        PaymentPeriod period,
        DateTimeOffset grantDate
    )
    {
        var months = period.Months;

        var interest = Math.Round(
            grantAmount.Amount * (rate.Percent / 100m) * months / 12m,
            2,
            MidpointRounding.AwayFromZero
        );

        var principalRegular = Floor2(grantAmount.Amount / months);
        var principalLast = grantAmount.Amount - principalRegular * (months - 1);

        var interestRegular = Floor2(interest / months);
        var interestLast = interest - interestRegular * (months - 1);

        var firstDate = DateOnly.FromDateTime(grantDate.Date);

        var installments = new List<Installment>(months);
        for (var i = 1; i <= months; i++)
        {
            var isLast = i == months;
            installments.Add(
                new Installment(
                    new Money(isLast ? principalLast : principalRegular),
                    new Money(isLast ? interestLast : interestRegular),
                    new Sequence(i),
                    new DueDate(firstDate.AddMonths(i))
                )
            );
        }
        return installments;
    }

    private List<(Installment Installment, PaymentDue Due)> BuildSettlementPlan(
        PenaltyRules rules,
        DateOnly today
    )
    {
        if (Status != LoanStatus.Active)
            throw new DomainException("Only an active loan can be settled early.");

        var plan = _installments
            .Where(i => i.Status != InstallmentStatus.Paid)
            .OrderBy(i => i.Sequence.Value)
            .Select(i => (Installment: i, Due: i.GetSettlementDue(rules, today)))
            .ToList();

        if (plan.All(p => p.Installment.DueDate.Date <= today))
            throw new DomainException(
                "Early settlement is not possible: every unpaid installment is already due."
            );

        return plan;
    }

    public Money GetEarlySettlementPaymentAmount(PenaltyRules rules, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(rules);

        var plan = BuildSettlementPlan(rules, Today(now));
        return new Money(plan.Sum(p => p.Due.Total.Amount));
    }

    public void SettleEarly(
        PenaltyRules rules,
        PaymentMethod method,
        Money paidAmount,
        DateTimeOffset now
    )
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(paidAmount);

        var today = Today(now);
        var plan = BuildSettlementPlan(rules, today);

        var payoff = new Money(plan.Sum(p => p.Due.Total.Amount));
        if (paidAmount != payoff)
            throw new DomainException($"The payoff amount is {payoff.Amount}.");

        MarkOverdueInstallments(now);

        foreach (var (installment, due) in plan)
        {
           // installment.MarkAsPaid(due, method, now);

            if (due.HasPenalty)
                Raise(
                    new DelayPenaltyApplied(Id, BorrowerId, installment.Sequence, due.Penalty, now)
                );

            if (installment.DueDate.Date <= today) // only installments that were due
                Raise(
                    new InstallmentPaid(
                        Id,
                        BorrowerId,
                        installment.Sequence,
                        installment.DueDate,
                        now,
                        due.Total,
                        method
                    )
                );
        }

        Status = LoanStatus.SettledEarly;
        Raise(new LoanSettledEarly(Id, BorrowerId, now));
    }

    private static decimal Floor2(decimal x) => Math.Floor(x * 100m) / 100m;
}
