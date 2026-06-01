using System.ComponentModel.DataAnnotations;

namespace Proyecto.Models.DTOs
{
    public class UpdateProfileDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Address { get; set; }
    }
}