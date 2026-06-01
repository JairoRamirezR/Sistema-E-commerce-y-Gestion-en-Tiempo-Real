using System.ComponentModel.DataAnnotations;

namespace Proyecto.Models
{
    public class OrderStatusConfiguration
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string StatusName { get; set; }

        [Range(0, 600, ErrorMessage = "The value must be within the allowed range.")]
        public int TimeInMinutes { get; set; }

        public string ColorCode { get; set; }
    }
}
