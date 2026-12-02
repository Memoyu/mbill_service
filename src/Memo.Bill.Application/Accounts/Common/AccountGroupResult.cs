namespace Memo.Bill.Application.Accounts.Common;

public record AccountGroupResult
{
    public List<AccountWithChildResult> Tops { get; set; } = [];

    public List<AccountWithChildResult> List { get; set; } = [];
}
