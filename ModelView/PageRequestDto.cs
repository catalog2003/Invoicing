using Invoicing.Models;

namespace Invoicing.ModelView
{
    public class PageRequestDto
    {
        public int page { get; set; } = 1;
        public int pageSize { get; set; } = 10;
        public int pkeyId { get; set; } = 0;
        public string? sortBy { get; set; } = "Id";
        public bool sortOrder { get; set; } = false;
        public List<FilterRule>? filterRules { get; set; } = new List<FilterRule>();
    }
}
