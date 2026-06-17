using TestAppDiplom.ViewModels;

namespace TestAppDiplom.Views;

[QueryProperty(nameof(CategoryId), "categoryId")]
public partial class CatalogPage : ContentPage
{
    private string? _categoryId;

    public CatalogPage(CatalogViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public string? CategoryId
    {
        get => _categoryId;
        set => _categoryId = value;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _ = RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        if (BindingContext is not CatalogViewModel viewModel)
        {
            return;
        }

        if (!viewModel.HasLoaded)
        {
            await viewModel.LoadDataAsync();
        }

        if (int.TryParse(CategoryId, out var categoryId))
        {
            await viewModel.OpenCategoryByIdAsync(categoryId);
            CategoryId = null;
        }
    }
}
