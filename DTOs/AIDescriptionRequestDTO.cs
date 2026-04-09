using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.DTOs
{
    public class AIDescriptionRequestDTO
    {
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public string Category { get; set; } = null!;
    }
}
