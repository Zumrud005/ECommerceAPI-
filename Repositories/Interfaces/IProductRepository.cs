using ECommerceAPI.Entities;

namespace ECommerceAPI.Repositories.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<List<Product>> GetAllWithCategoriesAsync();
        Task<Product?> GetByIdWithCategoriesAsync(int id);
    }
}
