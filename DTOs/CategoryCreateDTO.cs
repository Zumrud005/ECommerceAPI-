using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.DTOs
{
    public class CategoryCreateDTO
    {
        [Required]
        public string Name { get; set; } = null!;
    }
}
