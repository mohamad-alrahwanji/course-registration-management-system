namespace Framework.Common.Pagination
{
    public class PagedRequest
    {
        public string SearchText { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string ColumnToSort { get; set; } = string.Empty;
        public bool SortDescending { get; set; }
    }
}
