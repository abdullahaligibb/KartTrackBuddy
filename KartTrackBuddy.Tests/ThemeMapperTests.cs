using KartTrackBuddy.Services;

namespace KartTrackBuddy.Tests;

public class ThemeMapperTests
{
    [Theory]
    [InlineData("Light", AppTheme.Light, false)]
    [InlineData("Dark", AppTheme.Dark, true)]
    public void ThemeMapper_WithValidTheme_MapsToSelectedTheme(string storedTheme, AppTheme expectedTheme, bool expectedDarkColors)
    {
        var appTheme = ThemeMapper.ToAppTheme(storedTheme);
        var usesDarkColors = ThemeMapper.UsesDarkColors(storedTheme, AppTheme.Light);

        Assert.Equal(expectedTheme, appTheme);
        Assert.Equal(expectedDarkColors, usesDarkColors);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("Dunkel")]
    [InlineData(null)]
    public void ThemeMapper_WithInvalidTheme_FallsBackToSystemTheme(string? storedTheme)
    {
        var normalized = ThemeMapper.Normalize(storedTheme);
        var appTheme = ThemeMapper.ToAppTheme(storedTheme);
        var usesDarkColors = ThemeMapper.UsesDarkColors(storedTheme, AppTheme.Dark);

        Assert.Equal("System", normalized);
        Assert.Equal(AppTheme.Unspecified, appTheme);
        Assert.True(usesDarkColors);
    }
}
