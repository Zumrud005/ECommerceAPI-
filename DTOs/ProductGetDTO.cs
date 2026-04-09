namespace ECommerceAPI.DTOs
{
    public class ProductGetDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public List<string> Categories { get; set; } = new();
    }
}
