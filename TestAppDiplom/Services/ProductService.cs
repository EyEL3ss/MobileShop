using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;

namespace TestAppDiplom.Services
{
    public class ProductService : IProductService
    {
        private readonly IDbContextFactory<DbConnection> _contextFactory;

        public ProductService(IDbContextFactory<DbConnection> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Products
                .Include(p => p.Category)
                .Include(p => p.Images.OrderBy(i => i.SortOrder ?? 0))
                .Include(p => p.Specifications)
                .Include(p => p.Variants)
                .Include(p => p.Reviews.Where(r => r.Moderated == true).OrderByDescending(r => r.CreatedAt).Take(10))
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Product>> GetHitProductsAsync(int limit = 10)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Products
                .Where(p => p.IsHit == true && p.InStock == true && p.Status == "approved")
                .OrderByDescending(p => p.SalesCount ?? 0)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<List<Product>> GetNewProductsAsync(int limit = 10)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Products
                .Where(p => p.IsNew == true && p.InStock == true && p.Status == "approved")
                .OrderByDescending(p => p.CreatedAt)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<List<Product>> SearchProductsAsync(string query, int? categoryId = null,
            decimal? minPrice = null, decimal? maxPrice = null)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var products = context.Products
                .Where(p => p.InStock == true && p.Status == "approved")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                // Для MySQL с FULLTEXT индексом
                products = products.Where(p =>
                    EF.Functions.Like(p.Name, $"%{query}%") ||
                    EF.Functions.Like(p.Brand, $"%{query}%") ||
                    EF.Functions.Like(p.Description, $"%{query}%"));
            }

            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value);
            }

            if (minPrice.HasValue)
            {
                products = products.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                products = products.Where(p => p.Price <= maxPrice.Value);
            }

            return await products
                .OrderByDescending(p => p.Rating ?? 0)
                .Take(50)
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Products
                .Where(p => p.CategoryId == categoryId && p.InStock == true && p.Status == "approved")
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Product>> GetSimilarProductsAsync(int productId, int categoryId, int limit = 10)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Products
                .Where(p => p.CategoryId == categoryId &&
                           p.Id != productId &&
                           p.InStock == true &&
                           p.Status == "approved")
                .OrderByDescending(p => p.Rating ?? 0)
                .ThenByDescending(p => p.SalesCount ?? 0)
                .Take(limit)    
                .ToListAsync();
        }

        public async Task<Product> AddProductWithSpecsAsync(Product product, List<ProductSpecification> specifications)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            product.CreatedAt = DateTime.UtcNow;
            product.Status = "pending";
            product.InStock = product.StockQuantity > 0;

            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();

            if (specifications != null && specifications.Any())
            {
                foreach (var spec in specifications)
                {
                    spec.ProductId = product.Id;
                }
                await context.ProductSpecifications.AddRangeAsync(specifications);
                await context.SaveChangesAsync();
            }

            return product;
        }

        public async Task<Product> AddProductAsync(Product product)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            // Устанавливаем значения по умолчанию
            product.CreatedAt = DateTime.UtcNow;
            product.Status = "pending"; // На модерацию
            product.Rating = 0;
            product.ReviewsCount = 0;
            product.ViewsCount = 0;
            product.SalesCount = 0;
            product.IsNew = true;
            product.IsHit = false;
            product.InStock = product.StockQuantity > 0;

            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();

            return product;
        }

        public async Task<bool> IncrementViewsAsync(int productId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var product = await context.Products.FindAsync(productId);
            if (product == null) return false;

            product.ViewsCount = (product.ViewsCount ?? 0) + 1;
            return await context.SaveChangesAsync() > 0;
        }
    }
}
