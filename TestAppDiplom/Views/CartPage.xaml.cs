using TestAppDiplom.ViewModels;

namespace TestAppDiplom.Views;

public partial class CartPage : ContentPage
{
    public CartPage(CartViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is CartViewModel viewModel && viewModel.LoadCartCommand.CanExecute(null))
        {
            viewModel.LoadCartCommand.Execute(null);
        }
    }

    private async void OnGoToCatalogClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//catalog");
    }
}
