namespace Stock_Market.Helpers
{
    public class QueryObject
    {
        public string? Symbol { get; set; } = null;
        public string? CompanyName { get; set; } = null;

        public string? SortBy { get; set; } = null;

        public bool IsDecsinding { get; set; } = false;

        public int PageSize { get; set; } = 20;
        public int PageNumber { get; set; } = 1;


    }
}
