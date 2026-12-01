namespace Mjml.Net.Helpers;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter
public sealed record Font(string Href) : GlobalData;
#pragma warning restore SA1313 // Parameter names should begin with lower-case letter

public sealed class FontHelper : IHelper
{
    public void Render(IHtmlRenderer renderer, HelperTarget target, GlobalContext context)
    {
        // MJML 6 renders the fonts before the default styles.
        if (target != (context.Version == MjmlVersion.Mjml6 ? HelperTarget.HeadFonts : HelperTarget.HeadEnd))
        {
            return;
        }

        if (context.Version == MjmlVersion.Mjml6)
        {
            RenderImports(renderer, context);
            return;
        }

        var hasFont = context.GlobalData.Values.Any(x => x is Font);

        if (!hasFont)
        {
            return;
        }

        renderer.Content("<!--[if !mso]><!-->");

        foreach (var (_, value) in context.GlobalData)
        {
            if (value is Font font)
            {
                renderer.StartElement("link")
                    .Attr("href", font.Href)
                    .Attr("rel", "stylesheet")
                    .Attr("type", "text/css");
            }
        }

        renderer.StartElement("style")
            .Attr("type", "text/css");

        foreach (var (_, value) in context.GlobalData)
        {
            if (value is Font font)
            {
                renderer.Content($"@import url({font.Href});");
            }
        }

        renderer.EndElement("style");

        renderer.Content("<!--<![endif]-->");
    }

    private static void RenderImports(IHtmlRenderer renderer, GlobalContext context)
    {
        List<string>? imports = null;

        // Like MJML 6, the default fonts come first and only fonts that are used are imported, the fonts of mj-font as well.
        foreach (var (name, font) in context.Options.Fonts)
        {
            if (IsUsed(context, name))
            {
                var href = context.GlobalData.TryGetValue((typeof(Font), name), out var custom) && custom is Font customFont ? customFont.Href : font.Href;

                (imports ??= []).Add(href);
            }
        }

        foreach (var (key, value) in context.GlobalData)
        {
            if (value is Font font && key.Identifier is string name && !context.Options.Fonts.ContainsKey(name) && IsUsed(context, name))
            {
                (imports ??= []).Add(font.Href);
            }
        }

        if (imports == null)
        {
            return;
        }

        // Without Outlook, MJML 6 does not hide the imports from it.
        if (context.SupportOutlookClassic)
        {
            renderer.Content("<!--[if !mso]><!-->");
        }

        renderer.StartElement("style");

        foreach (var href in imports)
        {
            renderer.Content($"@import url({href});");
        }

        renderer.EndElement("style");

        if (context.SupportOutlookClassic)
        {
            renderer.Content("<!--<![endif]-->");
        }
    }

    private static bool IsUsed(GlobalContext context, string name)
    {
        foreach (var fontFamily in context.FontFamilies)
        {
            if (fontFamily.Contains(name, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
