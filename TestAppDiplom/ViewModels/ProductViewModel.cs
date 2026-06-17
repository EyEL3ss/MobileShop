using System.Windows.Input;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;
using TestAppDiplom.Services;

namespace TestAppDiplom.ViewModels
{
    public class ProductDetailViewModel : BaseViewModel
    {
        private readonly IProductService _productService;
        private readonly ICartService _cartService;
        private readonly IWishlistService _wishlistService;
        private readonly IUserSessionService _userSessionService;

        private Product? _product;
        private bool _isInWishlist;
        private int _quantity = 1;
        private string? _selectedColor;
        private string? _selectedStorage;
        private List<Product>? _similarProducts;

        public ProductDetailViewModel(
            IProductService productService,
            ICartService cartService,
            IWishlistService wishlistService,
            IUserSessionService userSessionService)
        {
            _productService = productService;
            _cartService = cartService;
            _wishlistService = wishlistService;
            _userSessionService = userSessionService;

            AddToCartCommand = new Command(async () => await AddToCartAsync());
            ToggleWishlistCommand = new Command(async () => await ToggleWishlistAsync());
            IncreaseQuantityCommand = new Command(() => { if (Quantity < 99) Quantity++; });
            DecreaseQuantityCommand = new Command(() => { if (Quantity > 1) Quantity--; });
            SelectColorCommand = new Command<string>(color => SelectedColor = color);
            SelectStorageCommand = new Command<string>(storage => SelectedStorage = storage);
            OpenSimilarProductCommand = new Command<Product>(async product => await OpenSimilarProductAsync(product));
        }

        public Product? Product
        {
            get => _product;
            set
            {
                if (SetProperty(ref _product, value))
                {
                    OnPropertyChanged(nameof(TotalPrice));
                    OnPropertyChanged(nameof(StockStatus));
                    OnPropertyChanged(nameof(StockStatusColor));
                    OnPropertyChanged(nameof(MainImageUrl));
                    OnPropertyChanged(nameof(AvailableColors));
                    OnPropertyChanged(nameof(AvailableStorages));
                    OnPropertyChanged(nameof(HasSimilarProducts));
                }
            }
        }

        public bool IsInWishlist
        {
            get => _isInWishlist;
            set => SetProperty(ref _isInWishlist, value);
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (SetProperty(ref _quantity, value))
                {
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
        }

        public string? SelectedColor
        {
            get => _selectedColor;
            set => SetProperty(ref _selectedColor, value);
        }

        public string? SelectedStorage
        {
            get => _selectedStorage;
            set => SetProperty(ref _selectedStorage, value);
        }

        public List<Product>? SimilarProducts
        {
            get => _similarProducts;
            set
            {
                if (SetProperty(ref _similarProducts, value))
                {
                    OnPropertyChanged(nameof(HasSimilarProducts));
                }
            }
        }

        public decimal TotalPrice => (Product?.Price ?? 0) * Quantity;

        public string MainImageUrl =>
            Product?.MainImageUrl ??
            Product?.Images?.FirstOrDefault()?.ImageUrl ??
            string.Empty;

        public List<string> AvailableColors =>
            Product?.Variants?
                .Where(v => !string.IsNullOrWhiteSpace(v.Color))
                .Select(v => v.Color!)
                .Distinct()
                .ToList() ?? new List<string>();

        public List<string> AvailableStorages =>
            Product?.Variants?
                .Where(v => !string.IsNullOrWhiteSpace(v.Storage))
                .Select(v => v.Storage!)
                .Distinct()
                .ToList() ?? new List<string>();

        public bool HasSimilarProducts => SimilarProducts?.Any() == true;

        public string StockStatus => Product?.InStock == true
            ? $"В наличии · {Product.StockQuantity ?? 0} шт."
            : "Нет в наличии";

        public Color StockStatusColor => Product?.InStock == true
            ? Color.FromArgb("#28A745")
            : Color.FromArgb("#DC3545");

        public ICommand AddToCartCommand { get; }
        public ICommand ToggleWishlistCommand { get; }
        public ICommand IncreaseQuantityCommand { get; }
        public ICommand DecreaseQuantityCommand { get; }
        public ICommand SelectColorCommand { get; }
        public ICommand SelectStorageCommand { get; }
        public ICommand OpenSimilarProductCommand { get; }

        public async Task LoadProductAsync(int productId)
        {
            if (IsBusy)
            {
                return;
            }

            IsBusy = true;

            try
            {
                Product = await _productService.GetProductByIdAsync(productId);

                if (Product != null)
                {
                    IsInWishlist = await _wishlistService.IsInWishlistAsync(_userSessionService.CurrentUserId, productId);
                    await _productService.IncrementViewsAsync(productId);
                    SimilarProducts = await _productService.GetSimilarProductsAsync(productId, Product.CategoryId, 10);

                    if (Product.Variants != null && Product.Variants.Any())
                    {
                        SelectedColor = Product.Variants.Select(v => v.Color).FirstOrDefault();
                        SelectedStorage = Product.Variants.Select(v => v.Storage).FirstOrDefault();
                    }

                    OnPropertyChanged(nameof(TotalPrice));
                    OnPropertyChanged(nameof(StockStatus));
                    OnPropertyChanged(nameof(StockStatusColor));
                    OnPropertyChanged(nameof(MainImageUrl));
                    OnPropertyChanged(nameof(AvailableColors));
                    OnPropertyChanged(nameof(AvailableStorages));
                }
            }
            catch (Exception ex)
            {
                if (IsDatabaseAccessIssue(ex))
                {
                    Product = DemoDataService.GetProductById(productId);

                    if (Product != null)
                    {
                        IsInWishlist = false;
                        SimilarProducts = DemoDataService.GetSimilarProducts(productId, Product.CategoryId, 10);
                        SelectedColor = Product.Variants.Select(v => v.Color).FirstOrDefault();
                        SelectedStorage = Product.Variants.Select(v => v.Storage).FirstOrDefault();
                    }

                    await ShowAlertAsync("Гостевой режим", "Карточка товара загружена из локальных демонстрационных данных.");
                }
                else
                {
                    await ShowAlertAsync("Ошибка", $"Не удалось загрузить товар:{Environment.NewLine}{Environment.NewLine}{GetFullExceptionMessage(ex)}");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddToCartAsync()
        {
            if (Product == null)
            {
                return;
            }

            if (Product.InStock != true)
            {
                await ShowAlertAsync("Внимание", "Товар отсутствует на складе");
                return;
            }

            await _cartService.AddToCartAsync(_userSessionService.CurrentUserId, Product.Id, null, Quantity);
            await ShowAlertAsync("Успешно", "Товар добавлен в корзину");
        }

        private async Task ToggleWishlistAsync()
        {
            if (Product == null)
            {
                return;
            }

            if (IsInWishlist)
            {
                await _wishlistService.RemoveFromWishlistAsync(_userSessionService.CurrentUserId, Product.Id);
                IsInWishlist = false;
                await ShowAlertAsync("Избранное", "Товар удален из избранного");
            }
            else
            {
                await _wishlistService.AddToWishlistAsync(_userSessionService.CurrentUserId, Product.Id);
                IsInWishlist = true;
                await ShowAlertAsync("Избранное", "Товар добавлен в избранное");
            }
        }

        private async Task OpenSimilarProductAsync(Product product)
        {
            if (product == null)
            {
                return;
            }

            await Shell.Current.GoToAsync($"productdetail?productId={product.Id}");
        }
    }
}
