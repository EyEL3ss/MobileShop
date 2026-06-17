using System.Windows.Input;
using TestAppDiplom.InterfaceServices;

namespace TestAppDiplom.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IUserService _userService;
        private readonly IUserSessionService _userSessionService;

        private string? _email;
        private string? _passwordhash;

        public LoginViewModel(IUserService userService, IUserSessionService userSessionService)
        {
            _userService = userService;
            _userSessionService = userSessionService;

            LoginCommand = new Command(async () => await LoginAsync());
            FillDemoCredentialsCommand = new Command(FillDemoCredentials);
            ContinueAsGuestCommand = new Command(async () => await ContinueAsGuestAsync());
            RegisterNewAccountCommand = new Command(async () => await RegisterNewAccountAsync());
        }

        public string? Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string? PasswordHash
        {
            get => _passwordhash;
            set => SetProperty(ref _passwordhash, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand FillDemoCredentialsCommand { get; }
        public ICommand ContinueAsGuestCommand { get; }

        public ICommand RegisterNewAccountCommand { get; }

        private async Task LoginAsync()
        {
            if (IsBusy)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(PasswordHash))
            {
                await ShowAlertAsync("Вход", "Заполните логин и пароль.");
                return;
            }

            try
            {
                IsBusy = true;
                var result = await _userService.AuthenticateWithDetailsAsync(Email, PasswordHash);

                if (!result.Success || result.User == null)
                {
                    await ShowAlertAsync("Вход", result.ErrorMessage ?? "Не удалось выполнить вход.");
                    return;
                }

                _userSessionService.SignIn(result.User);
                await Shell.Current.GoToAsync("//app/main");
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Ошибка", $"Не удалось выполнить вход:{Environment.NewLine}{Environment.NewLine}{GetFullExceptionMessage(ex)}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ContinueAsGuestAsync()
        {
            _userSessionService.SignOut();
            await Shell.Current.GoToAsync("//app/main");
        }

        private async Task RegisterNewAccountAsync()
        {
            await Shell.Current.GoToAsync("register");
        }


        private void FillDemoCredentials()
        {
            Email = "demo@example.com";
            PasswordHash = "123456";
        }
    }
}
