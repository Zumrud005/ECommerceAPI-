using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductGetDTO>> GetAllAsync();
        Task<ProductDetailDTO?> GetDetailByIdAsync(int id);
        Task<ProductGetDTO?> GetByIdAsync(int id);
        Task CreateAsync(ProductCreateDTO dto);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, ProductUpdateDTO dto);
    }
}
