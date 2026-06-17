using System.Collections.ObjectModel;
using System.Windows.Input;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;
using TestAppDiplom.Services;

namespace TestAppDiplom.ViewModels
{
    public class ProductListViewModel : BaseViewModel
    {
        private readonly IProductService _productService;

        private ObservableCollection<Product>? _products;
        private string? _searchQuery;

        public ProductListViewModel(IProductService productService)
        {
            _productService = productService;

            LoadProductsCommand = new Command(async () => await LoadProductsAsync());
            SearchCommand = new Command(async () => await SearchAsync());
            OpenProductCommand = new Command<Product>(async product => await OpenProductAsync(product));
        }

        public ObservableCollection<Product>? Products
        {
            get => _products;
            set
            {
                if (SetProperty(ref _products, value))
                {
                    OnPropertyChanged(nameof(HasProducts));
                    OnPropertyChanged(nameof(ProductCount));
                }
            }
        }

        public string? SearchQuery
        {
            get => _searchQuery;
            set => SetProperty(ref _searchQuery, value);
        }

        public bool HasProducts => Products?.Any() == true;
        public int ProductCount => Products?.Count ?? 0;

        public ICommand LoadProductsCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand OpenProductCommand { get; }

        public async Task LoadProductsAsync()
        {
            if (IsBusy)
            {
                return;
            }

            try
            {
                IsBusy = true;
                var products = await _productService.GetAllProductsAsync();
                Products = new ObservableCollection<Product>(products);
            }
            catch (Exception ex)
            {
                if (IsDatabaseAccessIssue(ex))
                {
                    Products = new ObservableCollection<Product>(DemoDataService.GetProducts());
                    await ShowAlertAsync("Гостевой режим", "Список товаров загружен из локальных демонстрационных данных.");
                }
                else
                {
                    await ShowAlertAsync("Ошибка", $"Не удалось загрузить товары:{Environment.NewLine}{Environment.NewLine}{GetFullExceptionMessage(ex)}");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task SearchAsync()
        {
            if (IsBusy)
            {
                return;
            }

            try
            {
                IsBusy = true;
                var products = string.IsNullOrWhiteSpace(SearchQuery)
                    ? await _productService.GetAllProductsAsync()
                    : await _productService.SearchProductsAsync(SearchQuery);

                Products = new ObservableCollection<Product>(products);
            }
            catch (Exception ex)
            {
                if (IsDatabaseAccessIssue(ex))
                {
                    Products = new ObservableCollection<Product>(DemoDataService.SearchProducts(SearchQuery));
                    await ShowAlertAsync("Гостевой режим", "Поиск выполнен по локальным демонстрационным данным.");
                }
                else
                {
                    await ShowAlertAsync("Ошибка", $"Не удалось выполнить поиск:{Environment.NewLine}{Environment.NewLine}{GetFullExceptionMessage(ex)}");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OpenProductAsync(Product? product)
        {
            if (product == null)
            {
                return;
            }

            await Shell.Current.GoToAsync($"productdetail?productId={product.Id}");
        }
    }
}
