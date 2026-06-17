using TestAppDiplom.Classes;

namespace TestAppDiplom.Services
{
    public static class DemoDataService
    {
        public static List<Category> GetCategories()
        {
            return new List<Category>
            {
                new() { Id = 1, Name = "Смартфоны", Slug = "smartphones", SortOrder = 1, IsActive = true },
                new() { Id = 2, Name = "Ноутбуки", Slug = "laptops", SortOrder = 2, IsActive = true },
                new() { Id = 3, Name = "Планшеты", Slug = "tablets", SortOrder = 3, IsActive = true },
                new() { Id = 4, Name = "Аксессуары", Slug = "accessories", SortOrder = 4, IsActive = true }
            };
        }

        public static List<Product> GetProducts()
        {
            var categories = GetCategories().ToDictionary(c => c.Id);

            var products = new List<Product>
            {
                new()
                {
                    Id = 101,
                    Name = "Galaxy S24",
                    Brand = "Samsung",
                    CategoryId = 1,
                    Category = categories[1],
                    ShortDescription = "Флагманский смартфон с ярким AMOLED-экраном.",
                    Description = "Демонстрационный товар для гостевого режима. Смартфон с качественной камерой, быстрым процессором и хорошей автономностью.",
                    Price = 79990,
                    OldPrice = 89990,
                    MainImageUrl = "dotnet_bot.png",
                    Rating = 4.8m,
                    ReviewsCount = 124,
                    InStock = true,
                    StockQuantity = 12,
                    IsNew = true,
                    IsHit = true,
                    Status = "approved"
                },
                new()
                {
                    Id = 102,
                    Name = "iPhone 15",
                    Brand = "Apple",
                    CategoryId = 1,
                    Category = categories[1],
                    ShortDescription = "Популярный смартфон с мощной экосистемой.",
                    Description = "Демонстрационный товар для гостевого режима. Подходит для просмотра интерфейса без доступа к БД.",
                    Price = 89990,
                    OldPrice = 94990,
                    MainImageUrl = "dotnet_bot.png",
                    Rating = 4.9m,
                    ReviewsCount = 210,
                    InStock = true,
                    StockQuantity = 8,
                    IsNew = true,
                    IsHit = true,
                    Status = "approved"
                },
                new()
                {
                    Id = 201,
                    Name = "MateBook 14",
                    Brand = "Huawei",
                    CategoryId = 2,
                    Category = categories[2],
                    ShortDescription = "Лёгкий ноутбук для учебы и офисной работы.",
                    Description = "Демонстрационный ноутбук с алюминиевым корпусом и хорошим экраном.",
                    Price = 65990,
                    OldPrice = 72990,
                    MainImageUrl = "dotnet_bot.png",
                    Rating = 4.6m,
                    ReviewsCount = 48,
                    InStock = true,
                    StockQuantity = 6,
                    IsNew = false,
                    IsHit = true,
                    Status = "approved"
                },
                new()
                {
                    Id = 202,
                    Name = "RedmiBook Pro",
                    Brand = "Xiaomi",
                    CategoryId = 2,
                    Category = categories[2],
                    ShortDescription = "Производительный ноутбук на каждый день.",
                    Description = "Демонстрационный ноутбук для гостевого режима.",
                    Price = 73990,
                    OldPrice = null,
                    MainImageUrl = "dotnet_bot.png",
                    Rating = 4.5m,
                    ReviewsCount = 31,
                    InStock = true,
                    StockQuantity = 5,
                    IsNew = true,
                    IsHit = false,
                    Status = "approved"
                },
                new()
                {
                    Id = 301,
                    Name = "iPad Air",
                    Brand = "Apple",
                    CategoryId = 3,
                    Category = categories[3],
                    ShortDescription = "Планшет для учебы, заметок и мультимедиа.",
                    Description = "Демонстрационный планшет для просмотра экрана списка товаров.",
                    Price = 67990,
                    OldPrice = 71990,
                    MainImageUrl = "dotnet_bot.png",
                    Rating = 4.7m,
                    ReviewsCount = 83,
                    InStock = true,
                    StockQuantity = 9,
                    IsNew = false,
                    IsHit = true,
                    Status = "approved"
                },
                new()
                {
                    Id = 401,
                    Name = "Galaxy Buds",
                    Brand = "Samsung",
                    CategoryId = 4,
                    Category = categories[4],
                    ShortDescription = "Компактные беспроводные наушники.",
                    Description = "Демонстрационный аксессуар для витрины приложения.",
                    Price = 12990,
                    OldPrice = 14990,
                    MainImageUrl = "dotnet_bot.png",
                    Rating = 4.4m,
                    ReviewsCount = 65,
                    InStock = true,
                    StockQuantity = 17,
                    IsNew = false,
                    IsHit = false,
                    Status = "approved"
                }
            };

            foreach (var product in products)
            {
                product.Images = new List<ProductImage>
                {
                    new() { Id = product.Id * 10 + 1, ProductId = product.Id, ImageUrl = product.MainImageUrl, SortOrder = 1 }
                };

                product.Variants = new List<ProductVariant>
                {
                    new() { Id = product.Id * 10 + 2, ProductId = product.Id, Color = "Черный", Storage = "128 GB", StockQuantity = product.StockQuantity },
                    new() { Id = product.Id * 10 + 3, ProductId = product.Id, Color = "Синий", Storage = "256 GB", StockQuantity = product.StockQuantity }
                };

                product.Specifications = new List<ProductSpecification>
                {
                    new() { Id = product.Id * 10 + 4, ProductId = product.Id, SpecKey = "Гарантия", SpecValue = "12 месяцев" },
                    new() { Id = product.Id * 10 + 5, ProductId = product.Id, SpecKey = "Доставка", SpecValue = "1-3 дня" }
                };
            }

            return products;
        }

        public static List<Product> GetHitProducts(int limit = 10) =>
            GetProducts().Where(p => p.IsHit == true).Take(limit).ToList();

        public static List<Product> GetNewProducts(int limit = 10) =>
            GetProducts().Where(p => p.IsNew == true).Take(limit).ToList();

        public static List<Product> GetProductsByCategory(int categoryId) =>
            GetProducts().Where(p => p.CategoryId == categoryId).ToList();

        public static List<Product> SearchProducts(string? query)
        {
            var products = GetProducts();

            if (string.IsNullOrWhiteSpace(query))
            {
                return products;
            }

            return products.Where(p =>
                    p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    p.Brand.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    (p.Description?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
        }

        public static Product? GetProductById(int productId) =>
            GetProducts().FirstOrDefault(p => p.Id == productId);

        public static List<Product> GetSimilarProducts(int productId, int categoryId, int limit = 10) =>
            GetProducts()
                .Where(p => p.CategoryId == categoryId && p.Id != productId)
                .Take(limit)
                .ToList();
    }
}
