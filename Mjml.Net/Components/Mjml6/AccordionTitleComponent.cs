using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;

namespace Mjml.Net.Components.Mjml6;

public partial class AccordionTitleComponent : BodyComponentBase
{
    private string? colorDarkClass;
    private string? contentResponsiveClass;

    private static readonly AllowedParents Parents =
    [
        "mj-accordion-element"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override ContentType ContentType => ContentType.Text;

    public override string ComponentName => "mj-accordion-title";

    [Bind("background-color", BindType.Color)]
    public string? BackgroundColor;

    [Bind("background-color--dark", BindType.Color)]
    public string? BackgroundColorDark;

    [Bind("border", BindType.String)]
    public string? Border;

    [Bind("color", BindType.Color)]
    public string? Color;

    [Bind("color--dark", BindType.Color)]
    public string? ColorDark;

    [Bind("font-family", BindType.String)]
    public string? FontFamily;

    [Bind("font-size", BindType.PixelsOrRem)]
    public string FontSize = "16px";

    [Bind("font-size--responsive", BindType.PixelsOrRem)]
    public string? FontSizeResponsive;

    [Bind("font-weight", BindType.String)]
    public string? FontWeight;

    [Bind("icon-align", BindType.String)]
    public string IconAlign;

    [Bind("icon-height", BindType.PixelsOrPercent)]
    public string IconHeight;

    [Bind("icon-position", BindType.String)]
    public string IconPosition;

    [Bind("icon-unwrapped-alt", BindType.String)]
    public string? IconUnwrappedAlt;

    [Bind("icon-unwrapped-url", BindType.String)]
    public string? IconUnwrappedUrl;

    [Bind("icon-width", BindType.PixelsOrPercent)]
    public string IconWidth;

    [Bind("icon-wrapped-url", BindType.String)]
    public string IconWrappedUrl;

    [Bind("icon-wrapped-alt", BindType.String)]
    public string IconWrappedAlt;

    [Bind("padding", BindType.FourPixelsOrPercent)]
    public string Padding = "16px";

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

    [BindText]
    public InnerTextOrHtml? Text;

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        // The background and the inherited border are both on the table, so they share one class.
        var tableDarkClass = Modifiers.Dark(context,
        [
            new ModifierDeclaration("background-color", BackgroundColorDark),
            new ModifierDeclaration("border-bottom-color", GetAttribute("border-color--dark"))
        ]);

        colorDarkClass = Modifiers.Dark(context, "color", ColorDark);

        contentResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("font-size", FontSizeResponsive),
            new ModifierDeclaration("padding", PaddingResponsive),
            new ModifierDeclaration("padding-top", PaddingTopResponsive),
            new ModifierDeclaration("padding-right", PaddingRightResponsive),
            new ModifierDeclaration("padding-bottom", PaddingBottomResponsive),
            new ModifierDeclaration("padding-left", PaddingLeftResponsive)
        ]);

        Modifiers.EmitDark(context);
        Modifiers.EmitResponsive(context);

        renderer.StartElement("div")
            .Class("mj-accordion-title");

        renderer.StartElement("table") // Style table
            .Attr("cellspacing", "0")
            .Attr("cellpadding", "0")
            .Class(tableDarkClass)
            .Style("width", "100%")
            .Style("background-color", BackgroundColor)
            .StyleIf("border-bottom", AccordionComponent.HasBorder(Border), Border);

        renderer.StartElement("tr");

        if (IconPosition == "right")
        {
            RenderTitle(renderer);
            RenderIcons(renderer);
        }
        else
        {
            RenderIcons(renderer);
            RenderTitle(renderer);
        }

        renderer.EndElement("tr");
        renderer.EndElement("table");
        renderer.EndElement("div");
    }

    private void RenderTitle(IHtmlRenderer renderer)
    {
        renderer.StartElement("td") // Style td
            .Class(CssClass)
            .Class(colorDarkClass)
            .Class(contentResponsiveClass)
            .Style("width", "100%")
            .Style("color", Color)
            .Style("font-size", FontSize)
            .Style("font-family", AccordionElementComponent.ResolveFontFamily(this, FontFamily))
            .Style("font-weight", FontWeight)
            .Style("padding", Padding)
            .Style("padding-bottom", PaddingBottom)
            .Style("padding-left", PaddingLeft)
            .Style("padding-right", PaddingRight)
            .Style("padding-top", PaddingTop);

        renderer.Content(Text);

        renderer.EndElement("td");
    }

    private void RenderIcons(IHtmlRenderer renderer)
    {
        renderer.StartConditional("<!--[if !mso]><!-->");
        {
            renderer.StartElement("td") // Style td2
                .Class("mj-accordion-ico")
                .Style("padding", "16px")
                .Style("vertical-align", IconAlign);

            // The dark icons come from the element, so they cannot be set on the title.
            RenderIcon(renderer, IconWrappedUrl, IconWrappedAlt, Parent?.GetAttribute("icon-wrapped-url--dark"), "mj-accordion-more");
            RenderIcon(renderer, IconUnwrappedUrl, IconUnwrappedAlt, Parent?.GetAttribute("icon-unwrapped-url--dark"), "mj-accordion-less");

            renderer.EndElement("td");
        }

        renderer.EndConditional("<!--<![endif]-->");
    }

    private void RenderIcon(IHtmlRenderer renderer, string? src, string? alt, string? darkSrc, string toggleClass)
    {
        if (darkSrc != null)
        {
            renderer.StartElement("picture");
            renderer.StartElement("source", true)
                .Attr("srcset", darkSrc)
                .Attr("media", "(prefers-color-scheme: dark)");
        }

        renderer.StartElement("img", true) // Style img
            .Attr("src", src)
            .Attr("alt", alt)
            .Class(toggleClass)
            .Class((Parent as AccordionElementComponent)?.IconResponsiveClass)
            .Style("display", "none")
            .Style("height", IconHeight)
            .Style("width", IconWidth);

        if (darkSrc != null)
        {
            renderer.EndElement("picture");
        }
    }
}
