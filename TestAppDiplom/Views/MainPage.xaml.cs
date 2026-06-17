using TestAppDiplom.ViewModels;

namespace TestAppDiplom;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is MainViewModel viewModel && !viewModel.HasLoaded && viewModel.LoadDataCommand.CanExecute(null))
        {
            viewModel.LoadDataCommand.Execute(null);
        }
    }
}
