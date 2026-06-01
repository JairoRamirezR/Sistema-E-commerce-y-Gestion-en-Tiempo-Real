using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Proyecto.Models
{
    public class ApplicationUser: IdentityUser
    {

        [Required]
        public string Name{ get; set; }
        [Required]
        public string LastName { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public bool isEnable { get; set; } = true;

        [Required]
        public string Role {  get; set; }



        [ValidateNever]
        public List<Order>? Orders { get; set; } = new List<Order>();
    }
}
