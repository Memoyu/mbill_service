namespace Memo.Bill.Application.Ledgers.Commands;

[Authorize(Permissions = "remove:user:ledger")]
public record RemoveLedgerUserCommand(long LedgerId, long UserId) : IAuthorizeableRequest<Result>;

public class RemoveLedgerUserCommandValidator : AbstractValidator<RemoveLedgerUserCommand>
{
    public RemoveLedgerUserCommandValidator()
    {
        RuleFor(x => x.LedgerId)
            .NotEmpty()
            .WithMessage("账本Id不能为空");

        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("用户Id不能为空");
    }
}

public class RemoveLedgerUserCommandHandler(
    ICurrentUserProvider currentUserProvider,
    IBaseDefaultRepository<Ledger> ledgerRepo,
    IBaseDefaultRepository<LedgerUser> ledgerUserRepo
    ) : IRequestHandler<RemoveLedgerUserCommand, Result>
{
    public async Task<Result> Handle(RemoveLedgerUserCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserProvider.GetCurrentUser().Id;
        var ledger = await ledgerRepo.Select.Where(l => l.LedgerId == request.LedgerId).FirstAsync(cancellationToken)
            ?? throw new ApplicationException("账本不存在或已删除");

        if (ledger.CreateUserId != userId)
            throw new ApplicationException("非账本创建者，无法移除成员");

        if (request.UserId == ledger.CreateUserId)
            throw new ApplicationException("账本创建者无法移除");

        var ledgerUser = await ledgerUserRepo.Select.Where(l => l.LedgerId == request.LedgerId && l.UserId == request.UserId).FirstAsync(cancellationToken)
            ?? throw new ApplicationException("该用户不是账本成员");

        if (await ledgerUserRepo.DeleteAsync(ledgerUser, cancellationToken) <= 0)
            throw new ApplicationException("移除账本用户失败");

        return Result.Success();
    }
}
