using Memo.Bill.Application.Users.Common;

namespace Memo.Bill.Application.Ledgers.Common;

public record LedgerWithCreaterResult : LedgerBaseResult
{
    public UserBaseResult Creater { get; set; } = new();

    public List<UserBaseResult> Users { get; set; } = [];

    /// <summary>
    /// 支出
    /// </summary>
    public decimal Expend { get; set; }

    /// <summary>
    /// 收入
    /// </summary>
    public decimal Income { get; set; }

    /// <summary>
    /// 账单总数
    /// </summary>
    public long BillCount { get; set; }
}
