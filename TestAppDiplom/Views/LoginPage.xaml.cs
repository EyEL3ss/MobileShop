using TestAppDiplom.ViewModels;

namespace TestAppDiplom.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
        
}
