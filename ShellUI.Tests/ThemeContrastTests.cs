using System.Globalization;
using System.Text.RegularExpressions;
using ShellUI.Templates;

namespace ShellUI.Tests;

// Text needs 4.5:1 against what it is drawn on (WCAG 2.2, 1.4.3).
public class ThemeContrastTests
{
    [Theory]
    [InlineData(":root {")]
    [InlineData(".dark {")]
    public void Theme_TextIsReadable(string block)
    {
        foreach (var css in new[] { CssTemplates.InputCss, PackageTheme() })
        {
            var colors = Colors(css, block);
            var pairs = new List<(string Text, string Surface, double Opacity)>
            {
                ("destructive", "destructive", 0.1),
                ("destructive-foreground", "destructive", 0.9),
            };
            pairs.AddRange(new[] { "background", "card", "popover" }.SelectMany(s => new[] { "foreground", "muted-foreground", "destructive" }.Select(t => (t, s, 1d))));
            pairs.AddRange(new[] { "card", "popover", "primary", "secondary", "accent", "destructive", "sidebar", "sidebar-primary", "sidebar-accent" }.Select(s => (s + "-foreground", s, 1d)));

            foreach (var (text, surface, opacity) in pairs)
            {
                var under = colors[surface].Zip(colors["background"], (c, b) => opacity * c + (1 - opacity) * b).ToArray();
                var ratio = Contrast(colors[text], under);
                Assert.True(ratio >= 4.5, $"{block} {text} on {surface} at {opacity:P0} is {ratio:0.00}:1");
            }
        }
    }

    private static Dictionary<string, double[]> Colors(string css, string block)
    {
        var start = css.IndexOf(block, StringComparison.Ordinal);
        return Regex.Matches(css[start..css.IndexOf('}', start)], @"--([\w-]+): oklch\(([\d.]+) ([\d.]+) ([\d.]+)\)")
            .ToDictionary(m => m.Groups[1].Value, m => ToSrgb(Number(m, 2), Number(m, 3), Number(m, 4)));
    }

    private static double Number(Match match, int group) => double.Parse(match.Groups[group].Value, CultureInfo.InvariantCulture);

    private static double[] ToSrgb(double lightness, double chroma, double hue)
    {
        var a = chroma * Math.Cos(hue * Math.PI / 180);
        var b = chroma * Math.Sin(hue * Math.PI / 180);
        var l = Math.Pow(lightness + 0.3963377774 * a + 0.2158037573 * b, 3);
        var m = Math.Pow(lightness - 0.1055613458 * a - 0.0638541728 * b, 3);
        var s = Math.Pow(lightness - 0.0894841775 * a - 1.2914855480 * b, 3);
        return new[]
        {
            4.0767416621 * l - 3.3077115913 * m + 0.2309699292 * s,
            -1.2684380046 * l + 2.6097574011 * m - 0.3413193965 * s,
            -0.0041960863 * l - 0.7034186147 * m + 1.7076147010 * s,
        }.Select(c => Math.Clamp(c, 0, 1)).Select(c => c <= 0.0031308 ? 12.92 * c : 1.055 * Math.Pow(c, 1 / 2.4) - 0.055).ToArray();
    }

    private static double Contrast(double[] a, double[] b)
    {
        var (x, y) = (Luminance(a), Luminance(b));
        return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05);
    }

    private static double Luminance(double[] rgb)
    {
        var c = rgb.Select(v => v <= 0.04045 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4)).ToArray();
        return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2];
    }

    private static string PackageTheme()
    {
        var root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "ShellUI.slnx"))) root = Path.GetDirectoryName(root)!;
        return File.ReadAllText(Path.Combine(root, "src", "ShellUI.Components", "wwwroot", "shellui-theme.css"));
    }
}
