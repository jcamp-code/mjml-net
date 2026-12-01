using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;
using Mjml.Net.Helpers;

namespace Mjml.Net.Components.Mjml6;

public partial class AccordionComponent : BodyComponentBase
{
    private static readonly AllowedParents Parents =
    [
        "mj-column",
        "mj-hero"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-accordion";

    [Bind("aria-label")]
    public string? AriaLabel;

    [Bind("aria-roledescription")]
    public string? AriaRoledescription;

    [Bind("border", BindType.String)]
    public string Border = "2px solid black";

    [Bind("container-background-color", BindType.Color)]
    public string? ContainerBackgroundColor;

    [Bind("container-border-radius")]
    public string? ContainerBorderRadius;

    [Bind("font-family", BindType.String)]
    public string FontFamily = "Ubuntu, sans-serif";

    [Bind("icon-align", BindType.VerticalAlign)]
    public string? IconAlign;

    [Bind("icon-height", BindType.PixelsOrPercent)]
    public string IconHeight = "32px";

    [Bind("icon-position", BindType.LeftRight)]
    public string IconPosition = "right";

    [Bind("icon-unwrapped-alt", BindType.String)]
    public string IconUnwrappedAlt = "-";

    [Bind("icon-unwrapped-url", BindType.String)]
    public string IconUnwrappedUrl = "https://i.imgur.com/w4uTygT.png";

    [Bind("icon-width", BindType.PixelsOrPercent)]
    public string IconWidth = "32px";

    [Bind("icon-wrapped-alt", BindType.String)]
    public string IconWrappedAlt = "+";

    [Bind("icon-wrapped-url", BindType.String)]
    public string IconWrappedUrl = "https://i.imgur.com/bIXv1bk.png";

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

    [Bind("role")]
    public string? Role;

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        // MJML renders the styles of the accordion in their own style element.
        context.SetGlobalData(ComponentName, new Style(HeadStyle) { IsTyped = true });

        renderer.StartElement("table") // Style table
            .Attr("cellspacing", "0")
            .Attr("cellpadding", "0")
            .Attr("role", Role)
            .Attr("aria-label", AriaLabel)
            .Attr("aria-roledescription", AriaRoledescription)
            .Class("mj-accordion")
            .Style("width", "100%")
            .Style("border-collapse", "collapse")
            .Style("border", Border)
            .StyleIf("border-bottom", HasBorder(Border), "0");

        foreach (var child in ChildNodes)
        {
            child.Render(renderer, context);
        }

        renderer.EndElement("table");
    }

    internal static bool HasBorder(string? border)
    {
        return border is not "none" and not "0" and not "0px";
    }

    private void HeadStyle(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.Content("noinput.mj-accordion-checkbox { display:block!important; }");
        renderer.Content("@media only screen and (min-width:0) {");
        renderer.Content("	.mj-accordion-element { display:block; }");
        renderer.Content("	.mj-accordion-checkbox[type=\"checkbox\"] { display:block!important; position: absolute; opacity:0; pointer-events:none; }");
        renderer.Content("	.mj-accordion-checkbox[type=\"checkbox\"]:focus-visible ~ div .mj-accordion-title { outline: 5px auto Highlight; outline-color:-webkit-focus-ring-color; }");
        renderer.Content("	.mj-accordion-less { display:none!important; }");
        renderer.Content("	.mj-accordion-checkbox[type=\"checkbox\"] + * .mj-accordion-title { cursor:pointer; touch-action:manipulation; -webkit-user-select:none; -moz-user-select:none; user-select:none; }");
        renderer.Content("	.mj-accordion-checkbox[type=\"checkbox\"] + * .mj-accordion-content { overflow:hidden; display:none; }");
        renderer.Content("	.mj-accordion-checkbox[type=\"checkbox\"] + * .mj-accordion-more { display:block!important; }");
        renderer.Content("	.mj-accordion-checkbox:checked + * .mj-accordion-content { display:block; }");
        renderer.Content("	.mj-accordion-checkbox:checked + * .mj-accordion-more { display:none!important; }");
        renderer.Content("	.mj-accordion-checkbox:checked + * .mj-accordion-less { display:block!important; }");
        renderer.Content("}");
        renderer.Content(".moz-text-html input.mj-accordion-checkbox + * .mj-accordion-title { cursor: auto; touch-action: auto; -webkit-user-select: auto; -moz-user-select: auto; user-select: auto; }");
        renderer.Content(".moz-text-html input.mj-accordion-checkbox + * .mj-accordion-content { overflow: hidden; display: block; }");
        renderer.Content(".moz-text-html input.mj-accordion-checkbox + * .mj-accordion-ico { display: none; }");
        renderer.Content("@goodbye { @gmail }");
    }

    public override void AddInheritingAttributes(Action<string, string?> add)
    {
        add("border", Border);
        add("icon-align", IconAlign);
        add("icon-height", IconHeight);
        add("icon-position", IconPosition);
        add("icon-width", IconWidth);
        add("icon-unwrapped-url", IconUnwrappedUrl);
        add("icon-unwrapped-alt", IconUnwrappedAlt);
        add("icon-wrapped-url", IconWrappedUrl);
        add("icon-wrapped-alt", IconWrappedAlt);
    }
}
