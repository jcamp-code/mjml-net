#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Mjml.Net.Helpers;

public sealed record Style(Action<IHtmlRenderer, GlobalContext> Renderer, bool Inline = false) : GlobalData
{
    public static Style Static(InnerTextOrHtml text, bool inline)
    {
        return new Style((renderer, _) => renderer.Content(text), inline);
    }
}

public sealed record MediaQuery(string ClassName, string Rule) : GlobalData
{
    public static MediaQuery Width(string className, string width)
    {
        return new MediaQuery(className, FormattableString.Invariant($"{{\r\nwidth:{width} !important;\r\nmax-width: {width};\r\n}}"));
    }

    public static MediaQuery Padding(string className, string padding)
    {
        return new MediaQuery(className, $"{{\r\npadding: {padding} !important;\r\n}}");
    }
}

public sealed class StyleHelper : IHelper
{
    public void Render(IHtmlRenderer renderer, HelperTarget target, GlobalContext context)
    {
        if (target != HelperTarget.HeadEnd)
        {
            return;
        }

        WriteMediaQueries(renderer, context);
        WriteOptionStyles(renderer, context);
        WriteStyles(renderer, context);
    }

    private static void WriteMediaQueries(IHtmlRenderer renderer, GlobalContext context)
    {
        var mediaQueries = GroupMediaQueries(context);

        if (mediaQueries == null)
        {
            return;
        }

        renderer.StartElement("style")
            .Attr("type", "text/css");

        renderer.Content($"@media only screen and (min-width:{context.Breakpoint}) {{");

        foreach (var (rule, classNames) in mediaQueries)
        {
            renderer.Content($"  {string.Join(", ", classNames.Select(x => $".{x}"))} {rule}");
        }

        renderer.Content("}");

        renderer.EndElement("style");

        renderer.StartElement("style")
            .Attr("media", $"screen and (min-width:{context.Breakpoint})");

        foreach (var (rule, classNames) in mediaQueries)
        {
            renderer.Content($"  {string.Join(", ", classNames.Select(x => $".moz-text-html .{x}"))} {rule}");
        }

        renderer.EndElement("style");

        if (!context.Options.ForceOWAQueries)
        {
            return;
        }

        renderer.StartElement("style")
            .Attr("type", "text/css");

        foreach (var (rule, classNames) in mediaQueries)
        {
            // Like MJML, only the first selector of each group gets the prefix.
            renderer.Content($"  [owa] {string.Join(", ", classNames.Select(x => $".{x}"))} {rule}");
        }

        renderer.EndElement("style");
    }

    private static List<(string Rule, List<string> ClassNames)>? GroupMediaQueries(GlobalContext context)
    {
        List<(string Rule, List<string> ClassNames)>? result = null;

        // Classes with the same rule share one selector list, in the order of their first appearance.
        foreach (var item in context.GlobalData.Values)
        {
            if (item is not MediaQuery mediaQuery)
            {
                continue;
            }

            result ??= [];

            var group = result.Find(x => string.Equals(x.Rule, mediaQuery.Rule, StringComparison.Ordinal));

            if (group.ClassNames == null)
            {
                result.Add((mediaQuery.Rule, [mediaQuery.ClassName]));
            }
            else
            {
                group.ClassNames.Add(mediaQuery.ClassName);
            }
        }

        return result;
    }

    private static void WriteStyles(IHtmlRenderer renderer, GlobalContext context)
    {
        List<Style>? regularStyles = null;
        List<Style>? inlineStyles = null;

        // Separate inline and non-inline styles in a single pass
        foreach (var item in context.GlobalData.Values)
        {
            if (item is Style style)
            {
                if (style.Inline)
                {
                    inlineStyles ??= new List<Style>();
                    inlineStyles.Add(style);
                }
                else
                {
                    regularStyles ??= new List<Style>();
                    regularStyles.Add(style);
                }
            }
        }

        // Write non-inline styles
        if (regularStyles != null)
        {
            WriteStyles(renderer, context, regularStyles, null);
        }

        // Write inline styles
        if (inlineStyles != null)
        {
            WriteStyles(renderer, context, inlineStyles, "inline");
        }
    }

    private static void WriteStyles(IHtmlRenderer renderer, GlobalContext context, IEnumerable<Style> inline, string? inlineAttr)
    {
        renderer.StartElement("style")
            .Attr("inline", inlineAttr)
            .Attr("type", "text/css");

        foreach (var style in inline)
        {
            style.Renderer(renderer, context);
        }

        renderer.EndElement("style");
    }

    private static void WriteOptionStyles(IHtmlRenderer renderer, GlobalContext context)
    {
        if (context.Options.Styles is not { Length: > 0 })
        {
            return;
        }

        renderer.StartElement("style")
            .Attr("type", "text/css");

        foreach (var style in context.Options.Styles ?? Array.Empty<Style>())
        {
            style.Renderer(renderer, context);
        }

        renderer.EndElement("style");
    }
}
