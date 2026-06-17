using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;
using TestAppDiplom.Services;

namespace TestAppDiplom.ViewModels
{
    public class CatalogViewModel : BaseViewModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        private ObservableCollection<Category> _categories;
        private ObservableCollection<Product> _products;
        private Category _selectedCategory;
        private string _searchQuery;
        private bool _isCategoryView = true;
        private int _productsCount;
        private bool _hasLoaded;

        public CatalogViewModel(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;

            LoadDataCommand = new Command(async () => await LoadDataAsync());
            SearchCommand = new Command(async () => await PerformSearchAsync());
            CategorySelectedCommand = new Command<Category>(async (category) => await SelectCategoryAsync(category));
            ProductTappedCommand = new Command<Product>(OnProductTapped);
            ClearFiltersCommand = new Command(async () => await ClearFiltersAsync());
        }

        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set
            {
                if (SetProperty(ref _categories, value))
                {
                    OnPropertyChanged(nameof(HasCategories));
                }
            }
        }

        public ObservableCollection<Product> Products
        {
            get => _products;
            set
            {
                if (SetProperty(ref _products, value))
                {
                    OnPropertyChanged(nameof(HasProducts));
                }
            }
        }

        public Category SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set => SetProperty(ref _searchQuery, value);
        }

        public bool IsCategoryView
        {
            get => _isCategoryView;
            set => SetProperty(ref _isCategoryView, value);
        }

        public int ProductsCount
        {
            get => _productsCount;
            set => SetProperty(ref _productsCount, value);
        }

        public bool HasCategories => Categories?.Any() == true;
        public bool HasProducts => Products?.Any() == true;

        public ICommand LoadDataCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand CategorySelectedCommand { get; }
        public ICommand ProductTappedCommand { get; }
        public ICommand ClearFiltersCommand { get; }

        public bool HasLoaded => _hasLoaded;

        public async Task LoadDataAsync(bool forceReload = false)
        {
            if (IsBusy || (_hasLoaded && !forceReload)) return;

            IsBusy = true;

            try
            {
                // Загружаем категории
                var categories = await _categoryService.GetAllCategoriesAsync();
                Categories = new ObservableCollection<Category>(categories);

                // Показываем категории по умолчанию
                IsCategoryView = true;
                _hasLoaded = true;
            }
            catch (Exception ex)
            {
                if (IsDatabaseAccessIssue(ex))
                {
                    Categories = new ObservableCollection<Category>(DemoDataService.GetCategories());
                    IsCategoryView = true;
                    _hasLoaded = true;
                    await ShowAlertAsync("Гостевой режим", "Категории загружены из локальных демонстрационных данных.");
                }
                else
                {
                    await ShowAlertAsync("Ошибка", $"Не удалось загрузить категории:{Environment.NewLine}{Environment.NewLine}{GetFullExceptionMessage(ex)}");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task OpenCategoryByIdAsync(int categoryId)
        {
            if (categoryId <= 0)
            {
                return;
            }

            if (Categories == null || !Categories.Any())
            {
                await LoadDataAsync(true);
            }

            var category = Categories?.FirstOrDefault(c => c.Id == categoryId);
            if (category != null)
            {
                await SelectCategoryAsync(category);
            }
        }

        private async Task PerformSearchAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            IsCategoryView = false;

            try
            {
                var products = await _productService.SearchProductsAsync(SearchQuery);
                Products = new ObservableCollection<Product>(products);
                ProductsCount = products.Count;
            }
            catch (Exception ex)
            {
                if (IsDatabaseAccessIssue(ex))
                {
                    var demoProducts = DemoDataService.SearchProducts(SearchQuery);
                    Products = new ObservableCollection<Product>(demoProducts);
                    ProductsCount = demoProducts.Count;
                    await ShowAlertAsync("Гостевой режим", "Поиск выполнен по локальным демонстрационным товарам.");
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

        private async Task SelectCategoryAsync(Category category)
        {
            if (category == null || IsBusy) return;

            IsBusy = true;
            IsCategoryView = false;
            SelectedCategory = category;

            try
            {
                var products = await _productService.GetProductsByCategoryAsync(category.Id);
                Products = new ObservableCollection<Product>(products);
                ProductsCount = products.Count;
            }
            catch (Exception ex)
            {
                if (IsDatabaseAccessIssue(ex))
                {
                    var demoProducts = DemoDataService.GetProductsByCategory(category.Id);
                    Products = new ObservableCollection<Product>(demoProducts);
                    ProductsCount = demoProducts.Count;
                    await ShowAlertAsync("Гостевой режим", "Товары категории загружены из локальных демонстрационных данных.");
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

        private async Task ClearFiltersAsync()
        {
            SearchQuery = string.Empty;
            SelectedCategory = null;
            await LoadDataAsync();
        }

        private async void OnProductTapped(Product product)
        {
            if (product == null) return;
            await Shell.Current.GoToAsync($"productdetail?productId={product.Id}");
        }
    }
}
