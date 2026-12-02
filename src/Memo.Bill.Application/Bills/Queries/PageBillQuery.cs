using Memo.Bill.Application.Bills.Common;

namespace Memo.Bill.Application.Bills.Queries;

/// <summary>
/// 获取账单分页
/// </summary>
[Authorize(Permissions = ApiPermission.Bill.Page)]
public record PageBillQuery(bool? IsGroup) : BillQueryRequest, IAuthorizeableRequest<Result>;

public class PageBillQueryValidator : AbstractValidator<PageBillQuery>
{
    public PageBillQueryValidator()
    {
    }
}

internal class PageBillQueryHandler(
    IBaseDefaultRepository<Billing> billRepo,
    IBillService billService
    ) : IRequestHandler<PageBillQuery, Result>
{
    public async Task<Result> Handle(PageBillQuery request, CancellationToken cancellationToken)
    {
        var result = await billService.PageAsync(request, cancellationToken);

        // 不分组，直接返回列表数据
        if (request.IsGroup != true)
            return Result.Success(result);

        // 进行按日期分组
        var groupRes = new List<BillGroupDatePageResult>();
        var dateGroup = result.Items.GroupBy(b => b.Date.Date).ToList();

        foreach (var gm in dateGroup)
        {
            var date = gm.Key;
            var dateEnd = date.AddDays(1).AddSeconds(-1);
            // 时段内总支出和总收入需要重新计算，不能直接使用gm的结果，因为gm可能只包含部分账单
            var dateBills = await billRepo.Select
                .Where(s => request.LedgerIds!.Contains(s.LedgerId))
                .Where(b => b.Date >= date && b.Date <= dateEnd)
                .ToListAsync(b => new { b.Type, b.Amount }, cancellationToken) ?? [];
            groupRes.Add(new BillGroupDatePageResult
            {
                Date = date,
                Expend = dateBills.Where(b => b.Type == BillType.Expend).Sum(b => b.Amount),
                Income = dateBills.Where(b => b.Type == BillType.Income).Sum(b => b.Amount),
                Items = [.. result.Items.Where(b => b.Date >= date && b.Date <= dateEnd)]
            });
        }

        return Result.Success(new PaginationResult<BillGroupDatePageResult>(groupRes, result.Total));
    }
}