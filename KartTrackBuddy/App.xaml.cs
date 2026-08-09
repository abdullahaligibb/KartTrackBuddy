using Microsoft.Maui.Storage;
using KartTrackBuddy.Services;

namespace KartTrackBuddy
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            double savedSize = Preferences.Get("TextSize", -1d);
            if (savedSize < 0)
            {
                savedSize = Preferences.Get("UiFontSize", 14d);
                Preferences.Set("TextSize", savedSize);
            }

            ApplyUiFontSizes(savedSize);
            ApplySavedTheme();
        }

        public static void ApplyUiFontSizes(double baseSize)
        {
            if (baseSize < 12) baseSize = 12;
            if (baseSize > 26) baseSize = 26;

            Current.Resources["UiFontBase"] = baseSize;
            Current.Resources["UiSmallSize"] = baseSize - 2;
            Current.Resources["UiLabelSize"] = baseSize;
            Current.Resources["UiTitleSize"] = baseSize + 6;
            Current.Resources["UiBrandSize"] = baseSize + 10;
        }

        public static void ApplySavedTheme()
        {
            ApplyTheme(Preferences.Get("AppTheme", "System"));
        }

        public static void ApplyTheme(string theme)
        {
            var normalized = ThemeMapper.Normalize(theme);
            Preferences.Set("AppTheme", normalized);

            Current.UserAppTheme = ThemeMapper.ToAppTheme(normalized);

            ApplyThemeResources(ThemeMapper.UsesDarkColors(normalized, Current.RequestedTheme));
        }

        private static void ApplyThemeResources(bool darkMode)
        {
            Current.Resources["BgBlack"] = Color.FromArgb(darkMode ? "#1E1E1E" : "#F4F6F8");
            Current.Resources["CardDark"] = Color.FromArgb(darkMode ? "#2D2D2D" : "#FFFFFF");
            Current.Resources["FieldDark"] = Color.FromArgb(darkMode ? "#383838" : "#FFFFFF");
            Current.Resources["FieldStroke"] = Color.FromArgb(darkMode ? "#666666" : "#AEB8C2");
            Current.Resources["ElectricBlue"] = Color.FromArgb(darkMode ? "#14AFFF" : "#087CC4");
            Current.Resources["LimeGreen"] = Color.FromArgb(darkMode ? "#96FF00" : "#3D9A00");
            Current.Resources["RaceRed"] = Color.FromArgb(darkMode ? "#E10600" : "#C92A2A");
            Current.Resources["SteelGray"] = Color.FromArgb(darkMode ? "#FFFFFF" : "#1F2933");
            Current.Resources["ButtonText"] = Color.FromArgb("#FFFFFF");
            Current.Resources["PlaceholderText"] = Color.FromArgb(darkMode ? "#B0B0B0" : "#687684");
            Current.Resources["ErrorText"] = Color.FromArgb(darkMode ? "#FF8A8A" : "#C92A2A");
            Current.Resources["FlyoutItemHighlight"] = Color.FromArgb(darkMode ? "#383838" : "#E8F2FA");
            Current.Resources["Primary"] = Current.Resources["ElectricBlue"];
            Current.Resources["Secondary"] = Current.Resources["CardDark"];

            ApplyShellResources();
        }

        public static void ApplyShellResources()
        {
            if (Shell.Current == null)
                return;

            var background = (Color)Current.Resources["BgBlack"];
            var surface = (Color)Current.Resources["CardDark"];
            var text = (Color)Current.Resources["SteelGray"];
            var border = (Color)Current.Resources["FieldStroke"];

            Shell.Current.BackgroundColor = background;
            Shell.Current.FlyoutBackgroundColor = surface;
            Shell.SetForegroundColor(Shell.Current, text);
            Shell.SetTitleColor(Shell.Current, text);
            Shell.SetDisabledColor(Shell.Current, border);
            Shell.SetUnselectedColor(Shell.Current, text);

            if (Shell.Current.CurrentPage != null)
            {
                Shell.Current.CurrentPage.BackgroundColor = background;
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell())
            {
                Title = "KartTrackBuddy"
            };

            if (Current.Resources.TryGetValue("BgBlack", out var background) && background is Color backgroundColor)
            {
                window.Page.BackgroundColor = backgroundColor;
            }

            return window;
        }
    }
}
