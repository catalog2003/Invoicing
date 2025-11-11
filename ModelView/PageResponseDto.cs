
namespace Invoicing.Models
{

    public class PageResponse<T>
    {
        public int PageNumber { get; set; }
        public int TotalRecords { get; set; }
        public IEnumerable<T> Data { get; set; }
    }
    public class FilterRule
    {
        public string Field { get; set; }
        public string Operator { get; set; }
        public object Value { get; set; }
    }
    public class PagedResult<TModel>
    {
        public IEnumerable<TModel> Items { get; set; }
        public int TotalRecords { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalRecords / PageSize) : 0;
        public List<string>? Headers { get; set; }
        public string? Error { get; set; } = null;

        public PagedResult(IEnumerable<TModel> items, int totalRecords, int pageNumber, int pageSize, string? error)
        {
            Items = items;
            TotalRecords = totalRecords;
            PageNumber = pageNumber;
            PageSize = pageSize;
            Error = error;
        }
        public PagedResult(IEnumerable<TModel> items, int totalRecords, int pageNumber, int pageSize, string? error = null, List<string>? headers = null)
        {
            Items = items;
            TotalRecords = totalRecords;
            PageNumber = pageNumber;
            PageSize = pageSize;
            Error = error;
            Headers = headers;
        }
    }
}
