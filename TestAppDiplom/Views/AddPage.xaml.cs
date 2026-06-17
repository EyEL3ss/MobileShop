using TestAppDiplom.ViewModels;

namespace TestAppDiplom.Views;

public partial class AddPage : ContentPage
{
	public AddPage(AddPageViewModel viewModel)
    {
		InitializeComponent();
        BindingContext = viewModel;
    }
}