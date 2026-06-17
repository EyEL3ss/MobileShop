using TestAppDiplom.ViewModels;

namespace TestAppDiplom.Views;

public partial class ProductPage : ContentPage
{
    public ProductPage(ProductListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ProductListViewModel viewModel && viewModel.LoadProductsCommand.CanExecute(null))
        {
            viewModel.LoadProductsCommand.Execute(null);
        }
    }
}
