using System.ComponentModel.DataAnnotations;

namespace ECommerceAPI.DTOs
{
    public class ProductCreateDTO
    {
        [Required]
        public string Name { get; set; } = null!;

     
        public string? Description { get; set; } = null!;

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        [Required]
        [Url]
        public string ImageUrl { get; set; } = null!;

        [MinLength(1)]
        public List<int> CategoryIds { get; set; } = new();
    }
}
