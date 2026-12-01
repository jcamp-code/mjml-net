#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using System.Text;

namespace Mjml.Net.Helpers;

public sealed record Style(Action<IHtmlRenderer, GlobalContext> Renderer, bool Inline = false) : GlobalData
{
    public bool IsTag { get; init; }

    public bool IsTyped { get; init; }

    public static Style Static(InnerTextOrHtml text, bool inline)
    {
        return new Style((renderer, _) => renderer.Content(text), inline) { IsTag = true };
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

    public static MediaQuery Width(string className, string width, MjmlVersion version)
    {
        if (version != MjmlVersion.Mjml6)
        {
            return Width(className, width);
        }

        // MJML 6 skips the redundant width for full width columns.
        if (width == "100%")
        {
            return new MediaQuery(className, "{ max-width: 100%; }");
        }

        return new MediaQuery(className, $"{{ width:{width} !important; max-width: {width}; }}");
    }

    public static MediaQuery Padding(string className, string padding, MjmlVersion version)
    {
        if (version != MjmlVersion.Mjml6)
        {
            return Padding(className, padding);
        }

        return new MediaQuery(className, $"{{ padding: {padding} !important; }}");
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

        if (context.Version == MjmlVersion.Mjml6)
        {
            WriteMediaQueries6(renderer, context);
            WriteOptionStyles6(renderer, context);
            WriteStyles6(renderer, context);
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

        foreach (var (rule, className, others) in mediaQueries)
        {
            if (others == null)
            {
                renderer.Content($"  .{className} {rule}");
            }
            else
            {
                renderer.Content($"  {Selectors(className, others, ".")} {rule}");
            }
        }

        renderer.Content("}");

        renderer.EndElement("style");

        renderer.StartElement("style")
            .Attr("media", $"screen and (min-width:{context.Breakpoint})");

        foreach (var (rule, className, others) in mediaQueries)
        {
            if (others == null)
            {
                renderer.Content($"  .moz-text-html .{className} {rule}");
            }
            else
            {
                renderer.Content($"  {Selectors(className, others, ".moz-text-html .")} {rule}");
            }
        }

        renderer.EndElement("style");

        if (!context.Options.ForceOWAQueries)
        {
            return;
        }

        renderer.StartElement("style")
            .Attr("type", "text/css");

        foreach (var (rule, className, others) in mediaQueries)
        {
            // Like MJML, only the first selector of each group gets the prefix.
            if (others == null)
            {
                renderer.Content($"  [owa] .{className} {rule}");
            }
            else
            {
                renderer.Content($"  [owa] {Selectors(className, others, ".")} {rule}");
            }
        }

        renderer.EndElement("style");
    }

    private static string Selectors(string className, List<string> others, string prefix)
    {
        var sb = new StringBuilder();

        sb.Append(prefix).Append(className);

        foreach (var other in others)
        {
            sb.Append(", ").Append(prefix).Append(other);
        }

        return sb.ToString();
    }

    private static List<(string Rule, string ClassName, List<string>? Others)>? GroupMediaQueries(GlobalContext context)
    {
        List<(string Rule, string ClassName, List<string>? Others)>? result = null;

        // Classes with the same rule share one selector list, in the order of their first appearance.
        foreach (var item in context.GlobalData.Values)
        {
            if (item is not MediaQuery mediaQuery)
            {
                continue;
            }

            result ??= [];

            var index = -1;

            for (var i = 0; i < result.Count; i++)
            {
                if (string.Equals(result[i].Rule, mediaQuery.Rule, StringComparison.Ordinal))
                {
                    index = i;
                    break;
                }
            }

            if (index < 0)
            {
                result.Add((mediaQuery.Rule, mediaQuery.ClassName, null));
            }
            else
            {
                var group = result[index];

                group.Others ??= [];
                group.Others.Add(mediaQuery.ClassName);

                result[index] = group;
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

    private static void WriteMediaQueries6(IHtmlRenderer renderer, GlobalContext context)
    {
        var mediaQueries = GroupMediaQueries(context);

        if (mediaQueries == null)
        {
            return;
        }

        // The queries for OWA are part of the same style element in MJML 6.
        renderer.StartElement("style");

        renderer.Content($"@media only screen and (min-width:{context.Breakpoint}) {{");

        foreach (var (rule, className, others) in mediaQueries)
        {
            if (others == null)
            {
                renderer.Content($"  .{className} {rule}");
            }
            else
            {
                renderer.Content($"  {Selectors(className, others, ".")} {rule}");
            }
        }

        renderer.Content("}");

        if (context.Options.ForceOWAQueries || context.ForceOwaDesktop)
        {
            foreach (var (rule, className, others) in mediaQueries)
            {
                // Like MJML, only the first selector of each group gets the prefix.
                if (others == null)
                {
                    renderer.Content($"[owa] .{className} {rule}");
                }
                else
                {
                    renderer.Content($"[owa] {Selectors(className, others, ".")} {rule}");
                }
            }
        }

        renderer.EndElement("style");

        renderer.StartElement("style")
            .Attr("media", $"screen and (min-width:{context.Breakpoint})");

        foreach (var (rule, className, others) in mediaQueries)
        {
            if (others == null)
            {
                renderer.Content($"  .moz-text-html .{className} {rule}");
            }
            else
            {
                renderer.Content($"  {Selectors(className, others, ".moz-text-html .")} {rule}");
            }
        }

        renderer.EndElement("style");
    }

    private static void WriteStyles6(IHtmlRenderer renderer, GlobalContext context)
    {
        List<Style>? componentStyles = null;
        List<Style>? typedStyles = null;
        List<Style>? tagStyles = null;
        List<Style>? inlineStyles = null;

        // Like MJML, the styles of the components come before the styles of the mj-style elements.
        foreach (var item in context.GlobalData.Values)
        {
            if (item is Style style)
            {
                if (style.Inline)
                {
                    (inlineStyles ??= []).Add(style);
                }
                else if (style.IsTag)
                {
                    (tagStyles ??= []).Add(style);
                }
                else if (style.IsTyped)
                {
                    (typedStyles ??= []).Add(style);
                }
                else
                {
                    (componentStyles ??= []).Add(style);
                }
            }
        }

        if (componentStyles != null)
        {
            WriteStyles6(renderer, context, componentStyles, null, null);
        }

        if (typedStyles != null)
        {
            WriteStyles6(renderer, context, typedStyles, null, "text/css");
        }

        if (tagStyles != null)
        {
            WriteStyles6(renderer, context, tagStyles, null, null);
        }

        if (inlineStyles != null)
        {
            WriteStyles6(renderer, context, inlineStyles, "inline", null);
        }
    }

    private static void WriteStyles6(IHtmlRenderer renderer, GlobalContext context, List<Style> styles, string? inlineAttr, string? typeAttr)
    {
        renderer.StartElement("style")
            .Attr("inline", inlineAttr)
            .Attr("type", typeAttr);

        foreach (var style in styles)
        {
            style.Renderer(renderer, context);
        }

        renderer.EndElement("style");
    }

    private static void WriteOptionStyles6(IHtmlRenderer renderer, GlobalContext context)
    {
        if (context.Options.Styles is not { Length: > 0 })
        {
            return;
        }

        renderer.StartElement("style");

        foreach (var style in context.Options.Styles)
        {
            style.Renderer(renderer, context);
        }

        renderer.EndElement("style");
    }
}
