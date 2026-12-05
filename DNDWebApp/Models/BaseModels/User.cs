using DNDWebApp.Models.BaseModels;
using DNDWebApp.Models.CombatModels;
using System.ComponentModel.DataAnnotations;

namespace DNDWebApp.Models
{
    public class User
    {
        [Required]
        public string Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

    }
}