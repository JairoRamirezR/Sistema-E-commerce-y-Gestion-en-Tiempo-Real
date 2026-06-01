using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Proyecto.Models
{
    public class Dish
    {        
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [Range(1, 1000000, ErrorMessage = "The value must be within the allowed range.")]
        public int Price { get; set; }

        [DisplayName("Available")]
        public bool IsActive { get; set; } = true;

        [DisplayName("Image")]
        public string? ImageURL { get; set; }
    }
}
