namespace Memo.Bill.Application.Bills.Common
{
    public record BillSearchPage : PaginationResult<BillGroupDatePageResult>
    {
        /// <summary>
        /// 日期内总支出
        /// </summary>
        public decimal Expend { get; set; }

        /// <summary>
        /// 日期内总收入
        /// </summary>
        public decimal Income { get; set; }
    }
}
