using TestAppDiplom.ViewModels;

namespace TestAppDiplom.Views;

[QueryProperty(nameof(ProductId), "productId")]
public partial class ProductDetailPage : ContentPage
{
    private string? _productId;

    public string? ProductId
    {
        get => _productId;
        set
        {
            _productId = value;
            LoadProduct();
        }
    }

    public ProductDetailPage(ProductDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void LoadProduct()
    {
        if (BindingContext is ProductDetailViewModel viewModel &&
            int.TryParse(ProductId, out var productId))
        {
            await viewModel.LoadProductAsync(productId);
        }
    }
}
