using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Proyecto.Models.ViewModels
{
    public class OrderFilterVM
    {
        public IEnumerable<SelectListItem> ClientList { get; set; }
        public IEnumerable<SelectListItem> StatusList { get; set; }
        public int? SelectedClientId { get; set; }
        public string SelectedStatus { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}