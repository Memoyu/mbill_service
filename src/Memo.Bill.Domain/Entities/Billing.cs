using Memo.Bill.Domain.Enums;

namespace Memo.Bill.Domain.Entities;

/// <summary>
/// 账单表
/// </summary>
[Table(Name = "billing")]
[Description("账单")]
[Index("idx_billing_id", nameof(BillId), false)]
[Index("idx_billing_ledger_id", nameof(LedgerId), false)]
[Index("idx_billing_category_id", nameof(CategoryId), false)]
[Index("idx_billing_account_id", nameof(AccountId), false)]
public class Billing : BaseAuditEntity
{
    /// <summary>
    /// 账单Id
    /// </summary>
    [Snowflake]
    [Description("账单Id")]
    [Column(CanUpdate = false)]
    public long BillId { get; set; }

    /// <summary>
    /// 账本Id
    /// </summary>
    [Description("账本Id")]
    public long LedgerId { get; set; }

    /// <summary>
    /// 分类Id
    /// </summary>
    [Description("分类Id")]
    public long CategoryId { get; set; }

    /// <summary>
    /// 账户Id
    /// </summary>
    [Description("账户Id")]
    public long AccountId { get; set; }

    /// <summary>
    /// 记账金额
    /// </summary>
    [Description("记账金额")]
    [Column(Precision = 12, Scale = 2)]
    public decimal Amount { get; set; }

    /// <summary>
    /// 类型：0-支出、1-收入
    /// </summary>
    [Description("类型：0-支出、1-收入")]
    public BillType Type { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [Description("备注")]
    [Column(StringLength = 200, IsNullable = false)]
    public string Remark { get; set; } = string.Empty;

    /// <summary>
    /// 坐标
    /// </summary>
    [Description("坐标")]
    [Column(StringLength = 100, IsNullable = false)]
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// 地点
    /// </summary>
    [Description("地点")]
    [Column(StringLength = 200, IsNullable = false)]
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// 日期
    /// </summary>
    [Description("日期")]
    public DateTime Date { get; set; }

    /// <summary>
    /// 账单分类
    /// </summary>
    [Navigate(nameof(CategoryId), TempPrimary = nameof(Category.CategoryId))]
    public virtual Category Category { get; set; } = new();

    /// <summary>
    /// 账单账户
    /// </summary>
    [Navigate(nameof(AccountId), TempPrimary = nameof(Account.AccountId))]
    public virtual Account Account { get; set; } = new();

    /// <summary>
    /// 账本账户
    /// </summary>
    [Navigate(nameof(LedgerId), TempPrimary = nameof(Ledger.LedgerId))]
    public virtual Ledger Ledger { get; set; } = new();

    /// <summary>
    /// 账单关联标签
    /// </summary>
    [Navigate(nameof(BillTag.BillId), TempPrimary = nameof(BillId))]
    public virtual List<BillTag> BillTags { get; set; } = new();

    /// <summary>
    /// 标签
    /// </summary>
    public virtual List<Tag> Tags { get; set; } = new();
}
