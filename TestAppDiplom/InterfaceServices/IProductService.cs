using System;
using System.Collections.Generic;
using System.Text;
using TestAppDiplom.Classes;

namespace TestAppDiplom.InterfaceServices
{
    public interface IProductService
    {
        Task<Product> GetProductByIdAsync(int id);
        Task<List<Product>> GetAllProductsAsync();
        Task<List<Product>> GetHitProductsAsync(int limit = 10);
        Task<List<Product>> GetNewProductsAsync(int limit = 10);
        Task<List<Product>> SearchProductsAsync(string query, int? categoryId = null, decimal? minPrice = null, decimal? maxPrice = null);
        Task<List<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<List<Product>> GetSimilarProductsAsync(int productId, int categoryId, int limit = 10);
        Task<Product> AddProductWithSpecsAsync(Product product, List<ProductSpecification> specifications);
        Task<bool> IncrementViewsAsync(int productId);

        // ✅ НОВЫЙ МЕТОД ДЛЯ ДОБАВЛЕНИЯ ТОВАРА
        Task<Product> AddProductAsync(Product product);
    }
}
