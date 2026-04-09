using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.DTOs
{
    public class LoginDto
    {
        [Required]
        public string Email { get; set; } = null!;
        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
    }
}
