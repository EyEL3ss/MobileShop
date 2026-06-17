using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Storage;

namespace TestAppDiplom
{
    public partial class App : Application
    {
        private const string IsDarkThemePreferenceKey = "is_dark_theme";
        private readonly AppShell _appShell;

        public App(AppShell appShell)
        {
            InitializeComponent();
            _appShell = appShell;
            UserAppTheme = Preferences.Default.Get(IsDarkThemePreferenceKey, false)
                ? AppTheme.Dark
                : AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(_appShell);
        }
    }
}
