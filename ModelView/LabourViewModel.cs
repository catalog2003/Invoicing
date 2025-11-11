using Invoicing.Models;

namespace Invoicing.ModelView
{
    public class LabourViewModel
    {
        public List<LabourDto> Labours { get; set; } = new List<LabourDto>();
        public LabourDto Labour { get; set; } = new LabourDto();
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
        public string SearchTerm { get; set; } = string.Empty;
    }
}