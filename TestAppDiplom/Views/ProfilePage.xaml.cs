using TestAppDiplom.ViewModels;

namespace TestAppDiplom.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ProfileViewModel viewModel)
        {
            _ = viewModel.LoadProfileAsync(forceReload: viewModel.HasLoaded);
        }
    }
}
