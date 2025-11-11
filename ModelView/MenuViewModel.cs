using Invoicing.Models;

namespace Invoicing.ModelView
{
    public class MenuViewModel
    {
        public int? ParentId { get; set; }
        public string ParentMenuName { get; set; }
        public string Icon { get; set; }
        public List<MenuDto> Menus { get; set; }

        public int? GroupSequence { get; set; }
    }
}
