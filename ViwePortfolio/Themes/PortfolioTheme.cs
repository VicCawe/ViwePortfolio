using MudBlazor;

namespace ViwePortfolioApp.Themes;

public static class PortfolioTheme
{
    public static MudTheme Create()
    {
        return new MudTheme
        {
            PaletteDark = new PaletteDark()
            {
                Primary = "#10B981",
                PrimaryContrastText = "#0F172A",
                Background = "#0F172A",
                Surface = "#1E293B",
                TextPrimary = "#F8FAFC",
                TextSecondary = "#94A3B8",
                AppbarBackground = "#0F172A",
                AppbarText = "#F8FAFC",
                Divider = "#334155"
            },

            PaletteLight = new PaletteLight()
            {
                Primary = "#047857",
                PrimaryContrastText = "#FFFFFF",
                Background = "#F8FAFC",
                Surface = "#FFFFFF",
                TextPrimary = "#0F172A",
                TextSecondary = "#475569",
                AppbarBackground = "#FFFFFF",
                AppbarText = "#0F172A",
                Divider = "#E2E8F0"
            }
        };
    }
}