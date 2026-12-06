using Memo.Bill.Application.Bills.Common;

namespace Memo.Bill.Application.Bills.Queries;

/// <summary>
/// 获取账单汇总分类
/// </summary>
[Authorize(Permissions = ApiPermission.Bill.SummaryCategory)]
public record SummaryBillCategoryQuery : BillQueryRequest, IAuthorizeableRequest<Result>
{
}

public class SummaryBillCategoryQueryValidator : AbstractValidator<SummaryBillCategoryQuery>
{
    public SummaryBillCategoryQueryValidator()
    {
        RuleFor(x => x.BeginDate)
            .NotEmpty()
            .WithMessage("开始时间不能为空");

        RuleFor(x => x.EndDate)
             .NotEmpty()
            .WithMessage("结束时间不能为空");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.BeginDate).WithMessage("结束时间必须晚于开始时间");
    }
}

internal class SummaryBillCategoryQueryHandler(
    ICurrentUserProvider currentUserProvider,
    IBillService billService
    ) : IRequestHandler<SummaryBillCategoryQuery, Result>
{
    public async Task<Result> Handle(SummaryBillCategoryQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserProvider.UserId;
        var (begin, end) = (request.BeginDate!.Value.StartOfDay(), request.EndDate!.Value.EndOfDay());

        var result = new BillSummaryCategoryResult();
        request.LedgerIds = await billService.FilterLedgerAsync(request.LedgerIds, cancellationToken);
        if (request.LedgerIds.Count < 1)
            return Result.Success(result);

        var bills = await billService.GetBillQuerySelect(request)
            .Include(s => s.Category)
            .Where(s => s.CreateUserId == userId) // 统计时，只统计个人的
            .ToListAsync(b => new { Bill = new BillAmountSummaryDto(b.BillId, b.Type, b.Amount, b.Date), b.Category }, cancellationToken);

        var bGroups = bills.GroupBy(b => b.Bill.Type).ToList();

        var totalExpend = 0M;
        var totalIncome = 0M;
        foreach (var bg in bGroups)
        {
            var caGroups = bg.GroupBy(b => b.Category.CategoryId).ToList();
            foreach (var cg in caGroups)
            {
                var cgs = cg.ToList();
                var category = cgs.First().Category;
                var amount = cgs.Sum(b => b.Bill.Amount);
                var item = new BillSummaryCategoryItem
                {
                    CategoryId = category.CategoryId,
                    Name = category.Name,
                    Icon = category.Icon,
                    Count = cgs.Count,
                    Amount = amount,
                };

                if (bg.Key == BillType.Expend)
                {
                    totalExpend += amount;
                    result.Expends.Add(item);
                }
                else
                {
                    totalIncome += amount;
                    result.Incomes.Add(item);
                }
            }
        }

        result.Expends.ForEach(c =>
        {
            c.Percent = (c.Amount / totalExpend).ToRound(2) * 100;
        });
        result.Incomes.ForEach(c =>
        {
            c.Percent = (c.Amount / totalIncome).ToRound(2) * 100;
        });

        return Result.Success(result);
    }
}