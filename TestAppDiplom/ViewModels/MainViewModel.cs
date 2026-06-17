using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;
using TestAppDiplom.Services;

namespace TestAppDiplom.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        private List<Product> _allHitProducts = new();
        private List<Product> _allNewProducts = new();
        private ObservableCollection<Product> _hitProducts;
        private ObservableCollection<Product> _newProducts;
        private ObservableCollection<Category> _mainCategories;
        private ObservableCollection<Category> _filterCategories;
        private ObservableCollection<string> _availableBrands;
        private ObservableCollection<string> _sortOptions;
        private ObservableCollection<Product> _comparedProducts;
        private Category? _selectedCategoryFilter;
        private string? _selectedBrand;
        private string? _selectedSortOption;
        private bool _hasLoaded;

        public MainViewModel(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;

            FilterCategories = new ObservableCollection<Category>();
            AvailableBrands = new ObservableCollection<string>();
            ComparedProducts = new ObservableCollection<Product>();
            SortOptions = new ObservableCollection<string>
            {
                "По умолчанию",
                "Сначала дешевле",
                "Сначала дороже"
            };
            _selectedSortOption = SortOptions.FirstOrDefault();

            LoadDataCommand = new Command(async () => await LoadDataAsync());
            ProductTappedCommand = new Command<Product>(OnProductTapped);
            CategoryTappedCommand = new Command<Category>(OnCategoryTapped);
            SearchCommand = new Command(OnSearch);
            CartCommand = new Command(OnCart);
            OpenProductsCommand = new Command(OnOpenProducts);
            ToggleCompareCommand = new Command<Product>(async product => await ToggleCompareAsync(product));
            RemoveComparedProductCommand = new Command<Product>(RemoveComparedProduct);
            ClearComparisonCommand = new Command(ClearComparison);
        }

        public ObservableCollection<Product> HitProducts
        {
            get => _hitProducts;
            set => SetProperty(ref _hitProducts, value);
        }

        public ObservableCollection<Product> NewProducts
        {
            get => _newProducts;
            set => SetProperty(ref _newProducts, value);
        }

        public ObservableCollection<Category> MainCategories
        {
            get => _mainCategories;
            set => SetProperty(ref _mainCategories, value);
        }

        public ObservableCollection<Category> FilterCategories
        {
            get => _filterCategories;
            set => SetProperty(ref _filterCategories, value);
        }

        public ObservableCollection<string> AvailableBrands
        {
            get => _availableBrands;
            set => SetProperty(ref _availableBrands, value);
        }

        public ObservableCollection<string> SortOptions
        {
            get => _sortOptions;
            set => SetProperty(ref _sortOptions, value);
        }

        public ObservableCollection<Product> ComparedProducts
        {
            get => _comparedProducts;
            set
            {
                if (SetProperty(ref _comparedProducts, value))
                {
                    NotifyComparisonChanged();
                }
            }
        }

        public Product? FirstComparedProduct => ComparedProducts.ElementAtOrDefault(0);
        public Product? SecondComparedProduct => ComparedProducts.ElementAtOrDefault(1);
        public bool HasComparedProducts => ComparedProducts.Any();
        public bool CanCompareProducts => ComparedProducts.Count == 2;
        public bool HasFirstComparedProduct => FirstComparedProduct != null;
        public bool HasSecondComparedProduct => SecondComparedProduct != null;
        public string CompareTitle => $"Сравнение товаров ({ComparedProducts.Count}/2)";
        public string CompareHint => CanCompareProducts
            ? "Сравните цену, бренд, рейтинг и наличие двух выбранных товаров."
            : "Добавьте два товара из блоков ниже, чтобы увидеть сравнение.";

        public Category? SelectedCategoryFilter
        {
            get => _selectedCategoryFilter;
            set
            {
                if (SetProperty(ref _selectedCategoryFilter, value))
                {
                    ApplyFilters();
                }
            }
        }

        public string? SelectedBrand
        {
            get => _selectedBrand;
            set
            {
                if (SetProperty(ref _selectedBrand, value))
                {
                    ApplyFilters();
                }
            }
        }

        public string? SelectedSortOption
        {
            get => _selectedSortOption;
            set
            {
                if (SetProperty(ref _selectedSortOption, value))
                {
                    ApplyFilters();
                }
            }
        }

        public ICommand LoadDataCommand { get; }
        public ICommand ProductTappedCommand { get; }
        public ICommand CategoryTappedCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand CartCommand { get; }
        public ICommand OpenProductsCommand { get; }
        public ICommand ToggleCompareCommand { get; }
        public ICommand RemoveComparedProductCommand { get; }
        public ICommand ClearComparisonCommand { get; }

        public bool HasLoaded => _hasLoaded;

        public async Task LoadDataAsync(bool forceReload = false)
        {
            if (IsBusy || (_hasLoaded && !forceReload)) return;

            IsBusy = true;

            try
            {
                _allHitProducts = await _productService.GetHitProductsAsync(10);
                _allNewProducts = await _productService.GetNewProductsAsync(10);

                var categories = await _categoryService.GetMainCategoriesAsync();
                MainCategories = new ObservableCollection<Category>(categories);

                InitializeFilterOptions(categories);
                ApplyFilters();
                _hasLoaded = true;
            }
            catch (Exception ex)
            {
                if (IsDatabaseAccessIssue(ex))
                {
                    _allHitProducts = DemoDataService.GetHitProducts(10);
                    _allNewProducts = DemoDataService.GetNewProducts(10);

                    var demoCategories = DemoDataService.GetCategories();
                    MainCategories = new ObservableCollection<Category>(demoCategories);

                    InitializeFilterOptions(demoCategories);
                    ApplyFilters();
                    _hasLoaded = true;
                    await ShowAlertAsync("Гостевой режим", "База недоступна. Главная страница открыта с демонстрационными данными.");
                }
                else
                {
                    await ShowAlertAsync("Ошибка", $"Не удалось загрузить данные:{Environment.NewLine}{Environment.NewLine}{GetFullExceptionMessage(ex)}");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void InitializeFilterOptions(IEnumerable<Category> categories)
        {
            var categoryOptions = new List<Category>
            {
                new() { Id = 0, Name = "Все категории" }
            };
            categoryOptions.AddRange(categories);
            FilterCategories = new ObservableCollection<Category>(categoryOptions);

            var brandOptions = new List<string> { "Все производители" };
            brandOptions.AddRange(_allHitProducts
                .Concat(_allNewProducts)
                .Select(p => p.Brand)
                .Where(b => !string.IsNullOrWhiteSpace(b))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(b => b));
            AvailableBrands = new ObservableCollection<string>(brandOptions);

            SelectedCategoryFilter ??= FilterCategories.FirstOrDefault();
            SelectedBrand ??= AvailableBrands.FirstOrDefault();
            SelectedSortOption ??= SortOptions.FirstOrDefault();
        }

        private void ApplyFilters()
        {
            HitProducts = new ObservableCollection<Product>(ApplyFilterAndSort(_allHitProducts));
            NewProducts = new ObservableCollection<Product>(ApplyFilterAndSort(_allNewProducts));
            RefreshCompareMarkers();
        }

        private List<Product> ApplyFilterAndSort(IEnumerable<Product> source)
        {
            var filtered = source.Where(MatchesSelectedFilters);

            filtered = SelectedSortOption switch
            {
                "Сначала дешевле" => filtered.OrderBy(p => p.Price),
                "Сначала дороже" => filtered.OrderByDescending(p => p.Price),
                _ => filtered
            };

            return filtered.ToList();
        }

        private bool MatchesSelectedFilters(Product product)
        {
            var isAllCategories = SelectedCategoryFilter == null || SelectedCategoryFilter.Id == 0;
            var isAllBrands = string.IsNullOrWhiteSpace(SelectedBrand) || SelectedBrand == "Все производители";

            var matchesCategory = isAllCategories || product.CategoryId == SelectedCategoryFilter!.Id;
            var matchesBrand = isAllBrands || string.Equals(product.Brand, SelectedBrand, StringComparison.OrdinalIgnoreCase);

            return matchesCategory && matchesBrand;
        }

        private async Task ToggleCompareAsync(Product? product)
        {
            if (product == null)
            {
                return;
            }

            var existing = ComparedProducts.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                RemoveComparedProduct(existing);
                return;
            }

            if (ComparedProducts.Count >= 2)
            {
                await ShowAlertAsync("Сравнение", "Можно сравнить только два товара одновременно.");
                return;
            }

            ComparedProducts.Add(product);
            product.IsCompared = true;
            NotifyComparisonChanged();
            RefreshCompareMarkers();
        }

        private void RemoveComparedProduct(Product? product)
        {
            if (product == null)
            {
                return;
            }

            var existing = ComparedProducts.FirstOrDefault(p => p.Id == product.Id);
            if (existing == null)
            {
                return;
            }

            existing.IsCompared = false;
            ComparedProducts.Remove(existing);
            NotifyComparisonChanged();
            RefreshCompareMarkers();
        }

        private void ClearComparison()
        {
            foreach (var product in ComparedProducts)
            {
                product.IsCompared = false;
            }

            ComparedProducts.Clear();
            NotifyComparisonChanged();
            RefreshCompareMarkers();
        }

        private void NotifyComparisonChanged()
        {
            OnPropertyChanged(nameof(HasComparedProducts));
            OnPropertyChanged(nameof(CanCompareProducts));
            OnPropertyChanged(nameof(HasFirstComparedProduct));
            OnPropertyChanged(nameof(HasSecondComparedProduct));
            OnPropertyChanged(nameof(CompareTitle));
            OnPropertyChanged(nameof(CompareHint));
            OnPropertyChanged(nameof(FirstComparedProduct));
            OnPropertyChanged(nameof(SecondComparedProduct));
        }

        private void RefreshCompareMarkers()
        {
            var comparedIds = ComparedProducts.Select(p => p.Id).ToHashSet();

            foreach (var product in _allHitProducts.Concat(_allNewProducts))
            {
                product.IsCompared = comparedIds.Contains(product.Id);
            }

            HitProducts = new ObservableCollection<Product>(HitProducts ?? new ObservableCollection<Product>());
            NewProducts = new ObservableCollection<Product>(NewProducts ?? new ObservableCollection<Product>());
        }

        private async void OnProductTapped(Product product)
        {
            if (product == null) return;
            await Shell.Current.GoToAsync($"productdetail?productId={product.Id}");
        }

        private async void OnCategoryTapped(Category category)
        {
            if (category == null) return;
            await Shell.Current.GoToAsync($"catalog?categoryId={category.Id}");
        }

        private async void OnSearch()
        {
            await Shell.Current.GoToAsync("products");
        }

        private async void OnCart()
        {
            await Shell.Current.GoToAsync("cart");
        }

        private async void OnOpenProducts()
        {
            await Shell.Current.GoToAsync("products");
        }
    }
}
