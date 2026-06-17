using TestAppDiplom.ViewModels;

namespace TestAppDiplom.Views;

public partial class WishlistPage : ContentPage
{
    public WishlistPage(WishlistViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is WishlistViewModel viewModel)
        {
            _ = viewModel.LoadWishlistAsync(forceReload: viewModel.HasLoaded);
        }
    }
}
