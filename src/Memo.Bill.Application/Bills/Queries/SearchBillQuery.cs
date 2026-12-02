using Memo.Bill.Application.Bills.Common;

namespace Memo.Bill.Application.Bills.Queries;

/// <summary>
/// 搜索账单
/// </summary>
[Authorize(Permissions = ApiPermission.Bill.Search)]
public record SearchBillQuery(bool? IsGroup) : BillSearchRequest, IAuthorizeableRequest<Result>;

internal class SearchBillQueryHandler(IBillService billService) : IRequestHandler<SearchBillQuery, Result>
{
    public async Task<Result> Handle(SearchBillQuery request, CancellationToken cancellationToken)
    {
        var result = await billService.SearchPageAsync(request, cancellationToken);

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
          
            groupRes.Add(new BillGroupDatePageResult
            {
                Date = date,
                Expend = gm.Where(b => b.Type == BillType.Expend).Sum(b => b.Amount),
                Income = gm.Where(b => b.Type == BillType.Income).Sum(b => b.Amount),
                Items = [.. result.Items.Where(b => b.Date >= date && b.Date <= dateEnd)]
            });
        }

        return Result.Success(new BillSearchPage
        {
            Expend = groupRes.Sum(g => g.Expend),
            Income = groupRes.Sum(g => g.Income),
            Items = groupRes,
            Total = result.Total
        });
    }
}