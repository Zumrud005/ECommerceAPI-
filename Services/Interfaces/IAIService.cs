namespace ECommerceAPI.Services.Interfaces
{
    public interface IAIService
    {
        Task<string> GenerateDescriptionAsync(string name, string category);
    }
}
