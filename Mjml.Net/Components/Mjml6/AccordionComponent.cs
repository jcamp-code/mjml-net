using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;
using Mjml.Net.Helpers;

namespace Mjml.Net.Components.Mjml6;

public partial class AccordionComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;
    private string? borderDarkClass;
    private string? containerResponsiveClass;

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

    [Bind("border-color--dark", BindType.Color)]
    public string? BorderColorDark;

    [Bind("container-background-color", BindType.Color)]
    public string? ContainerBackgroundColor;

    [Bind("container-background-color--dark", BindType.Color)]
    public string? ContainerBackgroundColorDark;

    [Bind("container-border-radius")]
    public string? ContainerBorderRadius;

    [Bind("font-family", BindType.String)]
    public string FontFamily = "Ubuntu, sans-serif";

    [Bind("icon-align", BindType.VerticalAlign)]
    public string? IconAlign;

    [Bind("icon-height", BindType.PixelsOrPercent)]
    public string IconHeight = "32px";

    [Bind("icon-height--responsive", BindType.PixelsOrPercent)]
    public string? IconHeightResponsive;

    [Bind("icon-position", BindType.LeftRight)]
    public string IconPosition = "right";

    [Bind("icon-unwrapped-alt", BindType.String)]
    public string IconUnwrappedAlt = "-";

    [Bind("icon-unwrapped-url", BindType.String)]
    public string IconUnwrappedUrl = "https://i.imgur.com/w4uTygT.png";

    [Bind("icon-unwrapped-url--dark", BindType.String)]
    public string? IconUnwrappedUrlDark;

    [Bind("icon-width", BindType.PixelsOrPercent)]
    public string IconWidth = "32px";

    [Bind("icon-width--responsive", BindType.PixelsOrPercent)]
    public string? IconWidthResponsive;

    [Bind("icon-wrapped-alt", BindType.String)]
    public string IconWrappedAlt = "+";

    [Bind("icon-wrapped-url", BindType.String)]
    public string IconWrappedUrl = "https://i.imgur.com/bIXv1bk.png";

    [Bind("icon-wrapped-url--dark", BindType.String)]
    public string? IconWrappedUrlDark;

    [Bind("padding", BindType.FourPixelsOrPercent)]
    public string Padding = "10px 25px";

    [Bind("padding--responsive", BindType.FourPixelsOrPercent)]
    public string? PaddingResponsive;

    [Bind("padding-bottom", BindType.PixelsOrPercent)]
    public string? PaddingBottom;

    [Bind("padding-bottom--responsive", BindType.PixelsOrPercent)]
    public string? PaddingBottomResponsive;

    [Bind("padding-left", BindType.PixelsOrPercent)]
    public string? PaddingLeft;

    [Bind("padding-left--responsive", BindType.PixelsOrPercent)]
    public string? PaddingLeftResponsive;

    [Bind("padding-right", BindType.PixelsOrPercent)]
    public string? PaddingRight;

    [Bind("padding-right--responsive", BindType.PixelsOrPercent)]
    public string? PaddingRightResponsive;

    [Bind("padding-top", BindType.PixelsOrPercent)]
    public string? PaddingTop;

    [Bind("padding-top--responsive", BindType.PixelsOrPercent)]
    public string? PaddingTopResponsive;

    [Bind("role")]
    public string? Role;

    public IHtmlClassRenderer RenderContainerClasses(IHtmlClassRenderer element, GlobalContext context)
    {
        RegisterModifierClasses(context);

        return element.Class(CssClass).Class(containerDarkClass).Class(containerResponsiveClass);
    }

    private void RegisterModifierClasses(GlobalContext context)
    {
        if (hasModifierClasses)
        {
            return;
        }

        hasModifierClasses = true;

        containerDarkClass = Modifiers.Dark(context, "background-color", ContainerBackgroundColorDark);
        borderDarkClass = Modifiers.Dark(context, "border-color", BorderColorDark);

        // Like MJML, the responsive classes are registered after the dark classes.
        containerResponsiveClass = Modifiers.ResponsivePadding(context, PaddingResponsive, PaddingTopResponsive, PaddingRightResponsive, PaddingBottomResponsive, PaddingLeftResponsive);

        Modifiers.EmitDark(context);
        Modifiers.EmitResponsive(context);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        RegisterModifierClasses(context);

        // MJML renders the styles of the accordion in their own style element.
        context.SetGlobalData(ComponentName, new Style(HeadStyle) { IsTyped = true });

        renderer.StartElement("table") // Style table
            .Attr("cellspacing", "0")
            .Attr("cellpadding", "0")
            .Attr("role", Role)
            .Attr("aria-label", AriaLabel)
            .Attr("aria-roledescription", AriaRoledescription)
            .Class("mj-accordion")
            .Class(borderDarkClass)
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
        add("border-color--dark", BorderColorDark);
        add("icon-wrapped-url--dark", IconWrappedUrlDark);
        add("icon-unwrapped-url--dark", IconUnwrappedUrlDark);
        add("icon-align", IconAlign);
        add("icon-height", IconHeight);
        add("icon-height--responsive", IconHeightResponsive);
        add("icon-position", IconPosition);
        add("icon-width", IconWidth);
        add("icon-width--responsive", IconWidthResponsive);
        add("icon-unwrapped-url", IconUnwrappedUrl);
        add("icon-unwrapped-alt", IconUnwrappedAlt);
        add("icon-wrapped-url", IconWrappedUrl);
        add("icon-wrapped-alt", IconWrappedAlt);
    }
}
