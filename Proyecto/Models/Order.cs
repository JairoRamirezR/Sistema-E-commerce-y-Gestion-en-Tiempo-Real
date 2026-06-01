using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Proyecto.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }


        [Display(Name ="User")]
        public string? ApplicationUserId { get; set; }

       
        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }


        [Required]
        public DateTime OrderDate { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        public DateTime LastStatusChange { get; set; }

        public List<OrderDetail> OrderDetailList { get; set; } = new List<OrderDetail>();
    }
}
