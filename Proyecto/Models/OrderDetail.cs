using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Proyecto.Models
{
    public class OrderDetail
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Order")]
        public int OrderId { get; set; }

        [Required]
        [ForeignKey("OrderId")]
        public Order Order { get; set; }

        [DisplayName("Dish")]
        public int DishId { get; set; }

        [Required]
        [ForeignKey("DishId")]
        public Dish Dish { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "The value must be within the allowed range.")]
        public int Quantity { get; set; }

        [Required]
        [Range(1, 1000000, ErrorMessage = "The value must be within the allowed range.")]
        public int UnitPrice { get; set; }
    }
}
