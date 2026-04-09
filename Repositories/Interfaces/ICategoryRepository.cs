using ECommerceAPI.Entities;

namespace ECommerceAPI.Repositories.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<List<Category>> GetByIdsAsync(List<int> ids);
    }
}
