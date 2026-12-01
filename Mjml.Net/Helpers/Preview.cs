namespace Mjml.Net.Helpers;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter
public sealed record Preview(InnerTextOrHtml Value) : GlobalData
#pragma warning restore SA1313 // Parameter names should begin with lower-case letter
{
}

public sealed class PreviewHelper : IHelper
{
    public void Render(IHtmlRenderer renderer, HelperTarget target, GlobalContext context)
    {
        if (target != HelperTarget.BodyStart)
        {
            return;
        }

        if (context.Version == MjmlVersion.Mjml6)
        {
            RenderPreview6(renderer, context);
            return;
        }

        if (context.GlobalData.Values.OfType<Preview>().Any())
        {
            renderer.StartElement("div")
                .Attr("style", "display:none;font-size:1px;color:#ffffff;line-height:1px;max-height:0px;max-width:0px;opacity:0;overflow:hidden;");

            foreach (var preview in context.GlobalData.Values.OfType<Preview>())
            {
                renderer.Content(preview.Value);
            }

            renderer.EndElement("div");
        }
    }

    private static void RenderPreview6(IHtmlRenderer renderer, GlobalContext context)
    {
        // Like MJML 6, the last preview wins.
        var preview = context.GlobalData.Values.OfType<Preview>().LastOrDefault();

        if (preview == null)
        {
            return;
        }

        renderer.StartElement("div")
            .Attr("style", "display:none;font-size:1px;color:#ffffff;line-height:1px;height:0px;width:0px;opacity:0;overflow:hidden;");

        renderer.Content(preview.Value);

        renderer.EndElement("div");
    }
}
