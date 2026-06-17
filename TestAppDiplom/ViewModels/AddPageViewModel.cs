using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;

namespace TestAppDiplom.ViewModels
{
    public class AddPageViewModel : BaseViewModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IUserSessionService _userSessionService;

        private string _productName;
        private string _brand;
        private Category _selectedCategory;
        private string _price;
        private string _stockQuantity;
        private string _description;
        private ObservableCollection<SpecificationItem> _specifications;
        private ObservableCollection<string> _imageUrls;
        private string _statusMessage;
        private Color _statusColor;

        public AddPageViewModel(
            IProductService productService,
            ICategoryService categoryService,
            IUserSessionService userSessionService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _userSessionService = userSessionService;

            Specifications = new ObservableCollection<SpecificationItem>();
            ImageUrls = new ObservableCollection<string>();
            Categories = new ObservableCollection<Category>();

            AddSpecificationCommand = new Command(AddSpecification);
            RemoveSpecificationCommand = new Command<SpecificationItem>(RemoveSpecification);
            AddImageCommand = new Command(AddImage);
            SaveCommand = new Command(async () => await SaveAsync());
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));

            LoadedCommand = new Command(async () => await LoadCategoriesAsync());
        }

        public string ProductName { get => _productName; set => SetProperty(ref _productName, value); }
        public string Brand { get => _brand; set => SetProperty(ref _brand, value); }
        public Category SelectedCategory { get => _selectedCategory; set => SetProperty(ref _selectedCategory, value); }
        public string Price { get => _price; set => SetProperty(ref _price, value); }
        public string StockQuantity { get => _stockQuantity; set => SetProperty(ref _stockQuantity, value); }
        public string Description { get => _description; set => SetProperty(ref _description, value); }
        public ObservableCollection<Category> Categories { get; }
        public ObservableCollection<SpecificationItem> Specifications { get; }
        public ObservableCollection<string> ImageUrls { get; }
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
        public Color StatusColor { get => _statusColor; set => SetProperty(ref _statusColor, value); }

        public ICommand AddSpecificationCommand { get; }
        public ICommand RemoveSpecificationCommand { get; }
        public ICommand AddImageCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand LoadedCommand { get; }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                Categories.Clear();
                foreach (var cat in categories)
                {
                    Categories.Add(cat);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки категорий: {ex.Message}";
                StatusColor = Color.FromArgb("#DC3545");
            }
        }

        private void AddSpecification() => Specifications.Add(new SpecificationItem());

        private void RemoveSpecification(SpecificationItem item)
        {
            if (item != null)
                Specifications.Remove(item);
        }

        private void AddImage()
        {
            // В реальном приложении здесь открывается диалог выбора фото
            ImageUrls.Add("placeholder.png");
        }

        private async Task SaveAsync()
        {
            if (!ValidateInputs()) return;

            IsBusy = true;
            StatusMessage = "Сохранение...";
            StatusColor = Color.FromArgb("#1F6FEB");

            try
            {
                var product = new Product
                {
                    Name = ProductName.Trim(),
                    Brand = string.IsNullOrWhiteSpace(Brand) ? null : Brand.Trim(),
                    CategoryId = SelectedCategory.Id,
                    Price = decimal.Parse(Price),
                    StockQuantity = int.Parse(StockQuantity),
                    Description = Description,
                    Status = "pending",
                    InStock = int.Parse(StockQuantity) > 0,
                    CreatedAt = DateTime.UtcNow,
                    IsNew = true,
                    IsHit = false
                };

                // ✅ Теперь этот метод существует
                await _productService.AddProductAsync(product);

                StatusMessage = "✅ Товар успешно добавлен и отправлен на модерацию!";
                StatusColor = Color.FromArgb("#28A745");

                ClearForm();

                await Task.Delay(1500);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Ошибка: {ex.Message}";
                StatusColor = Color.FromArgb("#DC3545");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(ProductName))
            {
                StatusMessage = "Введите название товара";
                StatusColor = Color.FromArgb("#DC3545");
                return false;
            }

            if (!decimal.TryParse(Price, out var price) || price <= 0)
            {
                StatusMessage = "Введите корректную цену";
                StatusColor = Color.FromArgb("#DC3545");
                return false;
            }

            if (!int.TryParse(StockQuantity, out var stock) || stock < 0)
            {
                StatusMessage = "Введите корректное количество";
                StatusColor = Color.FromArgb("#DC3545");
                return false;
            }

            if (SelectedCategory == null)
            {
                StatusMessage = "Выберите категорию";
                StatusColor = Color.FromArgb("#DC3545");
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            ProductName = string.Empty;
            Brand = string.Empty;
            Price = string.Empty;
            StockQuantity = string.Empty;
            Description = string.Empty;
            Specifications.Clear();
            ImageUrls.Clear();
            SelectedCategory = null;
        }
    }

    public class SpecificationItem
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
