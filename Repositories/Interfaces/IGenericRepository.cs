namespace ECommerceAPI.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Delete(T entity);
        void Update(T entity);
        Task SaveChangesAsync();
    }
}
