using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestAppDiplom.InterfaceServices;
using TestAppDiplom.Services;
using TestAppDiplom.ViewModels;
using TestAppDiplom.Views;

namespace TestAppDiplom
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddDbContextFactory<DbConnection>(options =>
                options.UseMySql(
                    DbConnection.ConnectionString,
                    new MySqlServerVersion(new Version(8, 0, 21)),
                    mySqlOptions => mySqlOptions.EnableRetryOnFailure()));

            // Регистрация сервисов
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<IWishlistService, WishlistService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddSingleton<IUserSessionService, UserSessionService>();

            // Регистрация ViewModels
            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<ProductDetailViewModel>();
            builder.Services.AddTransient<ProductListViewModel>();
            builder.Services.AddTransient<CartViewModel>();
            builder.Services.AddTransient<WishlistViewModel>();
            builder.Services.AddTransient<CatalogViewModel>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<AddPageViewModel>();

            // Регистрация страниц (для навигации)
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AddPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<ProductPage>();
            builder.Services.AddTransient<ProductDetailPage>();
            builder.Services.AddTransient<CartPage>();
            builder.Services.AddTransient<WishlistPage>();
            builder.Services.AddTransient<CatalogPage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddSingleton<AppShell>();

            return builder.Build();
        }
    }
}
