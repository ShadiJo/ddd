using System;
using BuildingBlocks.Application;
using LoanApplication.Domain.Repositories;

namespace LoanApplication.Application;

public sealed record ApproveLoanApplicationCommand(Guid ApplicationId, Guid OfficerId);

public class ApproveLoanApplicationHandler
{
    private readonly ILoanApplicationRepository _applications;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _clock;

    public ApproveLoanApplicationHandler(
        ILoanApplicationRepository applications,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
    {
        _applications = applications;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task Handle(ApproveLoanApplicationCommand command, CancellationToken ct)
    {
        var application = await _applications.Get(
            new Domain.ValueObjects.LoanApplicationId(command.ApplicationId),
            ct
        )  ?? throw new Exception("Loan application not found.");

        application.Approve(
            new Domain.ValueObjects.EmployeeId(command.OfficerId),
            _clock.GetUtcNow()
        );

        await _unitOfWork.Commit(ct);
    }
}
