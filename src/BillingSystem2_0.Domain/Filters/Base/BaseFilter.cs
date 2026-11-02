namespace BillingSystem2_0.Domain.Filters.Base
{
    public class BaseFilter 
    {
        public string Search { get; set; }
        public string SortColumn { get; set; }
        public bool? SortAscending { get; set; }
        public int Offset { get; set; } = 0;
        public int PageSize { get; set; } = 10;

    }
}
