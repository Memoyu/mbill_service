namespace Memo.Bill.Application.Bills.Common;

public record BillSummaryCategoryResult
{
    public List<BillSummaryCategoryItem> Expends { get; set; } = [];

    public List<BillSummaryCategoryItem> Incomes { get; set; } = [];
}

public record BillSummaryCategoryItem
{
    /// <summary>
    /// 分类Id
    /// </summary>
    public long CategoryId { get; set; }

    /// <summary>
    /// 分类名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 分类图标
    /// </summary>
    public string Icon { get; set; } = string.Empty;

    /// <summary>
    /// 账单笔数
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// 金额
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// 占比
    /// </summary>
    public decimal Percent { get; set; }
}
