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

        var hasFont = context.GlobalData.Values.Any(x => x is Font);

        if (!hasFont)
        {
            return;
        }

        if (context.Version == MjmlVersion.Mjml6)
        {
            RenderImports(renderer, context);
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
        renderer.Content("<!--[if !mso]><!-->");

        renderer.StartElement("style");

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
}
