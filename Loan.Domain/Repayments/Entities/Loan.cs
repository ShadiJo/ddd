using Loan.Domain.Repayments.Enums;
using Loan.Domain.Repayments.Events;
using Loan.Domain.Repayments.ValueObjects;

namespace Loan.Domain.Repayments.Entities;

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

    static decimal Floor2(decimal x) => Math.Floor(x * 100m) / 100m;

}
