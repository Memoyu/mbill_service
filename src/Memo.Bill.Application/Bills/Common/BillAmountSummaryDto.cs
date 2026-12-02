namespace Memo.Bill.Application.Bills.Common;

public record BillAmountSummaryDto(long BillId, BillType Type, decimal Amount, DateTime Date);
