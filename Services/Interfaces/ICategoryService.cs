using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryGetDTO>> GetAllAsync();
        Task<CategoryGetDTO?> GetByIdAsync(int id);
        Task CreateAsync(CategoryCreateDTO dto);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, CategoryUpdateDTO dto);
    }
}
