using TestAppDiplom.InterfaceServices;
using TestAppDiplom.ViewModels;

namespace TestAppDiplom.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage(IUserService userService)
    {
        InitializeComponent();
        BindingContext = new RegisterViewModel(userService);
    }

    private async void OnTermsTapped(object sender, EventArgs e)
    {
        await DisplayAlert("Условия использования",
            "Продолжая регистрацию, вы соглашаетесь с условиями использования сервиса " +
            "и политикой обработки персональных данных.", "OK");
    }

    private async void OnGoogleRegisterClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Регистрация через Google",
            "Функция находится в разработке", "OK");
    }

    private async void OnVkRegisterClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Регистрация через VK",
            "Функция находится в разработке", "OK");
    }

    private async void OnPhoneRegisterClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Регистрация по телефону",
            "Функция находится в разработке", "OK");
    }
}
