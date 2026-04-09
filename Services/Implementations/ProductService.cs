using ECommerceAPI.DTOs;
using ECommerceAPI.Entities;
using ECommerceAPI.Repositories.Interfaces;
using ECommerceAPI.Services.Interfaces;

namespace ECommerceAPI.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IAIService _aiService;

        public ProductService(IProductRepository productRepository , IAIService aIService)
        {
            _productRepository = productRepository;
            _aiService = aIService;
        }

        public async Task<List<ProductGetDTO>> GetAllAsync()
        {
            var products = await _productRepository.GetAllWithCategoriesAsync();

            return products.Select(p => new ProductGetDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Categories = p.ProductCategories
                    .Select(pc => pc.Category.Name)
                    .ToList()
            }).ToList();
        }

        public async Task<ProductDetailDTO?> GetDetailByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdWithCategoriesAsync(id);

            if (product == null)
                return null;

            return new ProductDetailDTO
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                ImageUrl = product.ImageUrl,
                Categories = product.ProductCategories
                    .Select(pc => pc.Category.Name)
                    .ToList()
            };
        }

        public async Task CreateAsync(ProductCreateDTO dto)
        {
            var description = dto.Description;

            if (string.IsNullOrWhiteSpace(description))
            {
                description = await _aiService.GenerateDescriptionAsync(dto.Name, "General");
            }

            var product = new Product
            {
                Name = dto.Name,
                Description = description,
                Price = dto.Price,
                Stock = dto.Stock,
                ImageUrl = dto.ImageUrl,
                ProductCategories = dto.CategoryIds.Select(id => new ProductCategory
                {
                    CategoryId = id
                }).ToList()
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdWithCategoriesAsync(id);

            if (product == null)
                throw new Exception("Product not found");

            _productRepository.Delete(product);
            await _productRepository.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, ProductUpdateDTO dto)
        {
            var product = await _productRepository.GetByIdWithCategoriesAsync(id);

            if (product == null)
                throw new Exception("Product not found");

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.ImageUrl = dto.ImageUrl;

            product.ProductCategories.Clear();

            product.ProductCategories = dto.CategoryIds.Select(categoryId => new ProductCategory
            {
                ProductId = product.Id,
                CategoryId = categoryId
            }).ToList();

            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();
        }

        public async Task<ProductGetDTO?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdWithCategoriesAsync(id);

            if (product == null)
                return null;

            return new ProductGetDTO
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Categories = product.ProductCategories
                    .Select(pc => pc.Category.Name)
                    .ToList()
            };
        }
    }
}
