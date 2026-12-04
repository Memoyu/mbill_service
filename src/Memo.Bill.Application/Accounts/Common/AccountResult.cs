namespace Memo.Bill.Application.Accounts.Common;

public record AccountBaseResult
{
    /// <summary>
    /// 账户Id
    /// </summary>
    public long AccountId { get; set; }

    /// <summary>
    /// 名称
    /// </summary>
    public string Name
    {
        get
        {
            if (Parent != null)
                return $"{Parent.Name}-{field}";
            return field;
        }
        set;
    } = string.Empty;

    /// <summary>
    /// 图标
    /// </summary>
    public string Icon { get; set; } = string.Empty;

    /// <summary>
    /// 父级Id
    /// </summary>
    public long? ParentId { get; set; }

    [JsonIgnore]
    public Account? Parent { get; set; }
}


public record AccountResult : AccountBaseResult
{
    /// <summary>
    /// 是否默认
    /// </summary>
    public bool Default { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; }
}

public record AccountWithParentResult : AccountResult
{
    /// <summary>
    /// 父账户
    /// </summary>
    public new AccountResult? Parent { get; set; }
}

public record AccountWithChildResult : AccountBaseResult
{
    public List<AccountResult> Childs { get; set; } = [];
}
