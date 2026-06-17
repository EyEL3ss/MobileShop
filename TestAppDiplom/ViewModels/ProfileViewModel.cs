using Microsoft.Maui.Storage;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;

namespace TestAppDiplom.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private const string IsDarkThemePreferenceKey = "is_dark_theme";

        private readonly IUserService _userService;
        private readonly IOrderService _orderService;
        private readonly IUserSessionService _userSessionService;

        private User? _currentUser;
        private List<Order>? _recentOrders;
        private bool _hasLoaded;
        private bool _isDarkTheme;

        public ProfileViewModel(IUserService userService, IOrderService orderService, IUserSessionService userSessionService)
        {
            _userService = userService;
            _orderService = orderService;
            _userSessionService = userSessionService;

            _isDarkTheme = Preferences.Default.Get(IsDarkThemePreferenceKey, false);

            LoadProfileCommand = new Command(async () => await LoadProfileAsync());
            EditProfileCommand = new Command(async () => await EditProfileAsync());
            LogoutCommand = new Command(async () => await LogoutAsync());
            ViewAllOrdersCommand = new Command(async () => await ViewAllOrdersAsync());
            OrderTappedCommand = new Command<Order>(OnOrderTapped);

            // ✅ КОМАНДА ДЛЯ ДОБАВЛЕНИЯ ТОВАРА
            AddProductCommand = new Command(async () => await AddProductAsync());
        }

        public User? CurrentUser
        {
            get => _currentUser;
            set
            {
                if (SetProperty(ref _currentUser, value))
                {
                    OnPropertyChanged(nameof(UserFullName));
                    OnPropertyChanged(nameof(UserInitials));
                    OnPropertyChanged(nameof(IsAdmin));
                    OnPropertyChanged(nameof(IsAuthenticated));
                    OnPropertyChanged(nameof(RoleText));
                    OnPropertyChanged(nameof(RoleColor));
                }
            }
        }

        public List<Order>? RecentOrders
        {
            get => _recentOrders;
            set
            {
                if (SetProperty(ref _recentOrders, value))
                {
                    OnPropertyChanged(nameof(HasOrders));
                }
            }
        }

        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (SetProperty(ref _isDarkTheme, value))
                {
                    OnPropertyChanged(nameof(ThemeModeText));
                    Preferences.Default.Set(IsDarkThemePreferenceKey, value);
                    if (Application.Current != null)
                    {
                        Application.Current.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
                    }
                }
            }
        }

        // ✅ НОВЫЕ СВОЙСТВА ДЛЯ РОЛИ
        public bool IsAuthenticated => _userSessionService.IsAuthenticated;
        public bool IsAdmin => _userSessionService.IsAuthenticated &&
                                _userSessionService.CurrentUser?.Role?.ToLower() == "admin";

        public string RoleText
        {
            get
            {
                if (!_userSessionService.IsAuthenticated) return "Гость";

                var role = _userSessionService.CurrentUser?.Role?.ToLower();
                return role switch
                {
                    "admin" => "👑 Администратор",
                    "seller" => "🛒 Продавец",
                    "customer" => "👤 Покупатель",
                    _ => "👤 Пользователь"
                };
            }
        }

        public Color RoleColor
        {
            get
            {
                if (!_userSessionService.IsAuthenticated) return Color.FromArgb("#60708F");

                var role = _userSessionService.CurrentUser?.Role?.ToLower();
                return role switch
                {
                    "admin" => Color.FromArgb("#DC3545"),
                    "seller" => Color.FromArgb("#FFC107"),
                    _ => Color.FromArgb("#28A745")
                };
            }
        }

        public string ThemeModeText => IsDarkTheme ? "Тёмная тема включена" : "Светлая тема включена";
        public string UserFullName => $"{CurrentUser?.FirstName} {CurrentUser?.LastName}".Trim();
        public bool HasLoaded => _hasLoaded;

        public string UserInitials
        {
            get
            {
                var firstNameInitial = string.IsNullOrWhiteSpace(CurrentUser?.FirstName)
                    ? string.Empty
                    : CurrentUser.FirstName.Substring(0, 1);
                var lastNameInitial = string.IsNullOrWhiteSpace(CurrentUser?.LastName)
                    ? string.Empty
                    : CurrentUser.LastName.Substring(0, 1);

                return (firstNameInitial + lastNameInitial).ToUpperInvariant();
            }
        }

        public bool HasOrders => RecentOrders?.Any() == true;

        // ✅ НОВАЯ КОМАНДА
        public ICommand AddProductCommand { get; }

        public ICommand LoadProfileCommand { get; }
        public ICommand EditProfileCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand ViewAllOrdersCommand { get; }
        public ICommand OrderTappedCommand { get; }

        public async Task LoadProfileAsync(bool forceReload = false)
        {
            if (IsBusy || (_hasLoaded && !forceReload)) return;

            IsBusy = true;

            try
            {
                if (!_userSessionService.IsAuthenticated)
                {
                    CurrentUser = new User
                    {
                        FirstName = "Гость",
                        LastName = string.Empty,
                        Email = "Гостевой режим",
                        Phone = string.Empty
                    };
                    RecentOrders = new List<Order>();
                    _hasLoaded = true;
                    return;
                }

                CurrentUser = _userSessionService.CurrentUser ?? await _userService.GetUserByIdAsync(_userSessionService.CurrentUserId);

                var orders = await _orderService.GetUserOrdersAsync(_userSessionService.CurrentUserId);
                RecentOrders = orders.Take(5).ToList();
                _hasLoaded = true;
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Ошибка", $"Не удалось загрузить профиль:{Environment.NewLine}{Environment.NewLine}{GetFullExceptionMessage(ex)}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task EditProfileAsync()
        {
            await Shell.Current.DisplayAlert("Редактирование", "Функция в разработке", "OK");
        }

        private async Task LogoutAsync()
        {
            var confirm = await Shell.Current.DisplayAlert("Выход", "Вы уверены, что хотите выйти?", "Да", "Нет");
            if (confirm)
            {
                _userSessionService.SignOut();
                await Shell.Current.GoToAsync("//login");
            }
        }

        private async Task ViewAllOrdersAsync()
        {
            await Shell.Current.GoToAsync("orders");
        }

        private async void OnOrderTapped(Order order)
        {
            if (order == null) return;
            await Shell.Current.GoToAsync($"orderdetail?orderId={order.Id}");
        }

        // ✅ МЕТОД ДЛЯ ПЕРЕХОДА НА СТРАНИЦУ ДОБАВЛЕНИЯ ТОВАРА
        private async Task AddProductAsync()
        {
            await Shell.Current.GoToAsync("addproduct");
        }
    }
}
