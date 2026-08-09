namespace KartTrackBuddy.Services;

public static class ThemeMapper
{
    public const string SystemTheme = "System";
    public const string LightTheme = "Light";
    public const string DarkTheme = "Dark";

    public static string Normalize(string? theme) => theme switch
    {
        LightTheme => LightTheme,
        DarkTheme => DarkTheme,
        SystemTheme => SystemTheme,
        _ => SystemTheme
    };

    public static AppTheme ToAppTheme(string? theme) => Normalize(theme) switch
    {
        LightTheme => AppTheme.Light,
        DarkTheme => AppTheme.Dark,
        _ => AppTheme.Unspecified
    };

    public static bool UsesDarkColors(string? theme, AppTheme requestedTheme)
    {
        var selectedTheme = ToAppTheme(theme);
        var effectiveTheme = selectedTheme == AppTheme.Unspecified
            ? requestedTheme
            : selectedTheme;

        return effectiveTheme == AppTheme.Dark;
    }
}
