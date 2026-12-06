using MudBlazor;

namespace VikashERP.Web.Wasm;

public static class VikashTheme
{
    /// <summary>Fixed app shell palette (login panel, sidebar accents, MudBlazor theme).</summary>
    public const string ShellPrimary = "#222221";
    public const string ShellSecondary = "#161616";
    public const string ShellSurface = "#242423";
    public const string ShellAccent = "#eae5d9";

    public static MudTheme DefaultTheme => CreateTheme(ShellPrimary, ShellSecondary);

    public static MudTheme CreateTheme(string? primaryColor, string? secondaryColor)
    {
        var primary = NormalizeHex(primaryColor, ShellPrimary);
        var secondary = NormalizeHex(secondaryColor, ShellSecondary);
        var primaryDark = Lighten(primary, 0.22);

        return new MudTheme
        {
            PaletteLight = new PaletteLight
            {
                Primary = primary,
                Secondary = secondary,
                AppbarBackground = "#ffffff",
                AppbarText = "#403d39",
                Background = "#f6f5f2",
                Surface = "#ffffff",
                TextPrimary = "#191918",
                TextSecondary = "#5e5b56",
                Divider = "#e2ded7",
                LinesDefault = "#e2ded7",
                TableLines = "#e2ded7",
                DrawerBackground = secondary,
                DrawerText = "#e2ded7",
                DrawerIcon = "#aaa49a",
                ActionDefault = "#5e5b56"
            },
            PaletteDark = new PaletteDark
            {
                Primary = primaryDark,
                Secondary = "#aaa49a",
                AppbarBackground = ShellSurface,
                AppbarText = "#efede7",
                Background = "#191918",
                Surface = ShellSurface,
                TextPrimary = "#f1eee7",
                TextSecondary = "#aaa49a",
                Divider = "#403d39",
                LinesDefault = "#403d39",
                TableLines = "#403d39",
                DrawerBackground = secondary,
                DrawerText = "#e2ded7",
                DrawerIcon = "#aaa49a",
                ActionDefault = "#d3cec6"
            },
            LayoutProperties = new LayoutProperties
            {
                DrawerWidthLeft = "260px",
                DrawerWidthRight = "300px"
            }
        };
    }

    private static string NormalizeHex(string? value, string fallback) =>
        string.IsNullOrWhiteSpace(value) || !value.TrimStart().StartsWith('#')
            ? fallback
            : value.Trim();

    private static string Lighten(string hex, double amount)
    {
        if (!TryParseHex(hex, out var r, out var g, out var b))
            return "#696259";

        r = (int)Math.Min(255, r + 255 * amount);
        g = (int)Math.Min(255, g + 255 * amount);
        b = (int)Math.Min(255, b + 255 * amount);
        return $"#{r:x2}{g:x2}{b:x2}";
    }

    private static bool TryParseHex(string hex, out int r, out int g, out int b)
    {
        r = g = b = 0;
        hex = hex.TrimStart('#');
        if (hex.Length != 6)
            return false;

        return int.TryParse(hex[..2], System.Globalization.NumberStyles.HexNumber, null, out r)
            && int.TryParse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber, null, out g)
            && int.TryParse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber, null, out b);
    }
}
