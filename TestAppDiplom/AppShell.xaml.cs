using TestAppDiplom.Views;

namespace TestAppDiplom
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("productdetail", typeof(Views.ProductDetailPage));
            Routing.RegisterRoute("cart", typeof(Views.CartPage));
            Routing.RegisterRoute("wishlist", typeof(Views.WishlistPage));
            Routing.RegisterRoute("catalog", typeof(Views.CatalogPage));
            Routing.RegisterRoute("profile", typeof(Views.ProfilePage));
            Routing.RegisterRoute("login", typeof(Views.LoginPage));
            Routing.RegisterRoute("register", typeof(Views.RegisterPage));
            Routing.RegisterRoute("products", typeof(Views.ProductPage));
            Routing.RegisterRoute("main", typeof(MainPage));
            Routing.RegisterRoute("addproduct", typeof(Views.AddPage));
            Routing.RegisterRoute("productdetail", typeof(Views.ProductDetailPage));
        }
    }
}
