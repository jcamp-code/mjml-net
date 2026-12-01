using Mjml.Net.Internal;
using Mjml.Net.Properties;

namespace Mjml.Net.Components;

public partial class RootComponent : Component
{
    private const string OfficeDocumentSettings =
        """
        <!--[if mso]>
        <noscript>
        <xml>
        <o:OfficeDocumentSettings>
          <o:AllowPNG/>
          <o:PixelsPerInch>96</o:PixelsPerInch>
        </o:OfficeDocumentSettings>
        </xml>
        </noscript>
        <![endif]-->
        """;

    private static readonly string DefaultMeta = Resources.DefaultMeta;
    private static readonly string DefaultStyles = Resources.DefaultStyles;
    private static readonly string DefaultComments = Resources.DefaultComments;

    public override string ComponentName => "mjml";

    [Bind("lang", BindType.RequiredString)]
    public string Lang = "und";

    [Bind("dir", BindType.RequiredString)]
    public string Dir = "auto";

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        context.ClearGlobalData();
        context.SetGlobalData("lang", new Language(Lang));
        context.SetGlobalData("dir", new Direction(Dir));

        RenderChildren(renderer, context);

        if (Parent != null)
        {
            return;
        }

        if (context.Version == MjmlVersion.Mjml6)
        {
            Render6(renderer, context);
            return;
        }

        renderer.Content("<!doctype html>");
        renderer.Content($"<html lang=\"{Lang}\" dir=\"{Dir}\" xmlns=\"http://www.w3.org/1999/xhtml\" xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\">");
        renderer.Content(string.Empty);

        RenderHead(renderer, context);

        renderer.Content(string.Empty);

        RenderBody(renderer, context);

        renderer.Content(string.Empty);
        renderer.Content("</html>");
    }

    private static void RenderHead(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.StartElement("head");

        renderer.RenderHelpers(HelperTarget.HeadStart);

        // Add default meta tags.
        renderer.Content(DefaultMeta);

        renderer.StartElement("style").Attr("type", "text/css");
        renderer.Content(DefaultStyles);
        renderer.EndElement("style");

        renderer.Content(DefaultComments);

        foreach (var (_, value) in context.GlobalData)
        {
            if (value is HeadBuffer head && head.Buffer != null)
            {
                // Already formatted properly.
                renderer.Plain(head.Buffer);
            }
        }

        renderer.RenderHelpers(HelperTarget.HeadEnd);
        renderer.EndElement("head");
    }

    private static void RenderBody(IHtmlRenderer renderer, GlobalContext context)
    {
        var attributes = context.GlobalData.Values.OfType<BodyAttributes>().FirstOrDefault();

        renderer.StartElement("body")
            .Attr("id", attributes?.Id)
            .Class(attributes?.CssClass)
            .Style("word-spacing", "normal")
            .Style("background-color", attributes?.BackgroundColor);

        renderer.RenderHelpers(HelperTarget.BodyStart);

        foreach (var (_, value) in context.GlobalData)
        {
            if (value is BodyBuffer body && body.Buffer != null)
            {
                // Already formatted properly.
                renderer.Plain(body.Buffer);
            }
        }

        renderer.RenderHelpers(HelperTarget.BodyEnd);
        renderer.EndElement("body");
    }

    private void Render6(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.Content("<!doctype html>");
        var classic = context.SupportOutlookClassic;

        // The namespaces are only needed for Outlook, and the VML namespace only for background images.
        renderer.Content($"<html lang=\"{Lang}\" dir=\"{Dir}\"{(classic && context.UsesVml ? " xmlns:v=\"urn:schemas-microsoft-com:vml\"" : string.Empty)}{(classic ? " xmlns:o=\"urn:schemas-microsoft-com:office:office\"" : string.Empty)}>");

        RenderHead6(renderer, context);
        RenderBody6(renderer, context);

        renderer.Content("</html>");
    }

    private static void RenderHead6(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.StartElement("head");

        // MJML 6 merges adjacent style elements of the head, so render it into its own buffer first.
        renderer.StartBuffer();

        renderer.RenderHelpers(HelperTarget.HeadStart);

        var classic = context.SupportOutlookClassic;

        renderer.Content("<meta charset=\"utf-8\">");
        renderer.Content("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1, user-scalable=yes\">");

        if (context.SupportDarkMode)
        {
            renderer.Content("<meta name=\"color-scheme\" content=\"light dark\">");
            renderer.Content("<meta name=\"supported-color-schemes\" content=\"light dark\">");
        }

        renderer.RenderHelpers(HelperTarget.HeadFonts);

        // Without Outlook, MJML 6 leaves out the styles that are only used by Outlook.
        renderer.StartElement("style");

        if (classic)
        {
            renderer.Content("#outlook a { padding:0; }");
            renderer.Content("body { margin:0;padding:0;text-size-adjust:100%; -ms-text-size-adjust:100%; }");
            renderer.Content("table, td { border-collapse:collapse; mso-table-lspace:0pt;mso-table-rspace:0pt;}");
            renderer.Content("img { border:0;height:auto;line-height:100%; outline:none;text-decoration:none; -ms-interpolation-mode:bicubic;}");
        }
        else
        {
            renderer.Content("body { margin:0;padding:0;text-size-adjust:100%; }");
            renderer.Content("table, td { border-collapse:collapse;}");
            renderer.Content("img { border:0;height:auto;line-height:100%; outline:none;text-decoration:none;}");
        }

        renderer.Content("p { display:block;margin:1em 0; }");

        if (context.SupportDarkMode)
        {
            renderer.Content(":root { color-scheme: light dark; supported-color-schemes:light dark; }");
        }

        renderer.Content("a[x-apple-data-detectors],");
        renderer.Content("u + #body a,");
        renderer.Content("#MessageViewBody a {");
        renderer.Content("  color: inherit !important;");
        renderer.Content("  text-decoration: none !important;");
        renderer.Content("}");
        renderer.EndElement("style");

        renderer.RenderHelpers(HelperTarget.HeadEnd);

        // The raw elements of the head and the blocks that are added while rendering the body, in order.
        foreach (var (_, value) in context.GlobalData)
        {
            if (value is HeadBuffer head && head.Buffer != null)
            {
                // Already formatted properly.
                renderer.Plain(head.Buffer);
            }
            else if (value is HeadRaw raw)
            {
                raw.Renderer(renderer, context);
            }
        }

        // MJML 6 adds the blocks of the components after rendering the body, in the order of the components.
        foreach (var (_, value) in context.GlobalData)
        {
            if (value is DeferredHeadRaw raw)
            {
                raw.Renderer(renderer, context);
            }
        }

        if (classic)
        {
            renderer.Content(OfficeDocumentSettings);
        }

        var headContent = renderer.EndBuffer();

        HeadStyleMerger.Merge(headContent, renderer);

        renderer.EndElement("head");
    }

    private static void RenderBody6(IHtmlRenderer renderer, GlobalContext context)
    {
        var attributes = context.GlobalData.Values.OfType<BodyAttributes>().FirstOrDefault();
        var language = context.GlobalData.Values.OfType<Language>().FirstOrDefault()?.Value;

        renderer.StartElement("body")
            .Attr("id", attributes?.Id)
            .Attr("xml:lang", language)
            .Class(attributes?.CssClass)
            .Style("background-color", attributes?.BackgroundColor);

        renderer.RenderHelpers(HelperTarget.BodyStart);

        foreach (var (_, value) in context.GlobalData)
        {
            if (value is BodyBuffer body && body.Buffer != null)
            {
                // Already formatted properly.
                renderer.Plain(body.Buffer);
            }
        }

        renderer.RenderHelpers(HelperTarget.BodyEnd);
        renderer.EndElement("body");
    }
}
