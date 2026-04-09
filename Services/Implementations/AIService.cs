using ECommerceAPI.Services.Interfaces;
using System.Text;
using System.Text.Json;

namespace ECommerceAPI.Services.Implementations
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public AIService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> GenerateDescriptionAsync(string name, string category)
        {
            var apiKey = _configuration["OpenAI:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("OpenAI ApiKey not found");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var requestBody = new
            {
                model = "gpt-4.1-mini",
                input = $"Write a unique, natural, attractive product description for a product named '{name}' in the '{category}' category. Keep it short and suitable for an e-commerce site."
            };

            var json = JsonSerializer.Serialize(requestBody);

            var response = await _httpClient.PostAsync(
                "https://api.openai.com/v1/responses",
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"OpenAI error: {responseText}");

            using var document = JsonDocument.Parse(responseText);

            var output = document.RootElement.GetProperty("output");

            if (output.GetArrayLength() == 0)
                throw new Exception("No AI response returned");

            var content = output[0].GetProperty("content");

            if (content.GetArrayLength() == 0)
                throw new Exception("No AI content returned");

            var description = content[0].GetProperty("text").GetString();

            return description ?? "Description could not be generated";
        }
    }
}
