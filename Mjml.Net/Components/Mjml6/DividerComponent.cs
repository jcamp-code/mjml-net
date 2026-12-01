using Mjml.Net.Components.Body;
#pragma warning disable SA1119 // Statement should not use unnecessary parenthesis

namespace Mjml.Net.Components.Mjml6;

public partial class DividerComponent : BodyComponentBase
{
    private static readonly AllowedParents Parents =
    [
        "mj-column",
        "mj-hero"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-divider";

    [Bind("align", BindType.Align)]
    public string Align = "center";

    [Bind("aria-hidden")]
    public string? AriaHidden;

    [Bind("border-color", BindType.Color)]
    public string BorderColor = "#000000";

    [Bind("border-style")]
    public string BorderStyle = "solid";

    [Bind("border-width", BindType.Pixels)]
    public string BorderWidth = "4px";

    [Bind("container-background-color", BindType.Color)]
    public string? ContainerBackgroundColor;

    [Bind("container-border-radius")]
    public string? ContainerBorderRadius;

    [Bind("padding", BindType.FourPixelsOrPercent)]
    public string Padding = "10px 25px";

    [Bind("padding-bottom", BindType.PixelsOrPercent)]
    public string? PaddingBottom;

    [Bind("padding-left", BindType.PixelsOrPercent)]
    public string? PaddingLeft;

    [Bind("padding-right", BindType.PixelsOrPercent)]
    public string? PaddingRight;

    [Bind("padding-top", BindType.PixelsOrPercent)]
    public string? PaddingTop;

    [Bind("width", BindType.PixelsOrPercent)]
    public string Width = "100%";

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        var borderSetting = FormattableString.Invariant($"{BorderStyle} {BorderWidth} {BorderColor}");

        var margin = GetMargin(Align);

        // Without Outlook, MJML 6 only renders the rule itself.
        if (!context.SupportOutlookClassic)
        {
            renderer.StartElement("hr", true)
                .Attr("aria-hidden", AriaHidden == "true" ? "true" : null)
                .Style("border", "0")
                .Style("border-top", borderSetting)
                .Style("background", "0")
                .Style("height", "0")
                .Style("margin", margin)
                .Style("max-width", Width);

            return;
        }

        renderer.StartElement("table")
            .Attr("align", Align)
            .Attr("aria-hidden", AriaHidden == "true" ? "true" : null)
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", "none")
            .Attr("width", Width.EndsWith("px", StringComparison.Ordinal) ? Width[..^2] : Width)
            .Style("border-top", borderSetting)
            .Style("margin", margin)
            .Style("width", Width)
            .Style("max-width", "100%");

        renderer.StartElement("tr");
        renderer.StartElement("td");
        renderer.Content("<hr style=\"border:0;background:0;height:0;margin:0;\" noshade width=\"0\" />");
        renderer.EndElement("td");
        renderer.EndElement("tr");
        renderer.EndElement("table");
    }

    private static string GetMargin(string? align)
    {
        switch (align)
        {
            case "left":
                return "0px";
            case "right":
                return "0px 0px 0px auto";
            default:
                return "0px auto";
        }
    }
}
