namespace Memo.Bill.Application.Tags.Common;

public record TagGroupResult : TagBaseResult
{
    public List<TagResult> Childs { get; set; } = [];
}
