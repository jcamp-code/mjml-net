using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;

namespace Mjml.Net.Components.Mjml6;

public partial class AccordionTextComponent : BodyComponentBase
{
    private static readonly AllowedParents Parents =
    [
        "mj-accordion-element"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override ContentType ContentType => ContentType.Raw;

    public override string ComponentName => "mj-accordion-text";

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

    [Bind("letter-spacing", BindType.PixelsOrEm)]
    public string? LetterSpacing;

    [Bind("line-height", BindType.PixelsOrPercentOrEmOrRem)]
    public string LineHeight = "150%";

    [Bind("line-height--responsive", BindType.PixelsOrPercentOrEmOrRem)]
    public string? LineHeightResponsive;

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

    [Bind("role", BindType.String)]
    public string Role = "region";

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        var contentDarkClass = Modifiers.Dark(context,
        [
            new ModifierDeclaration("background-color", BackgroundColorDark),
            new ModifierDeclaration("color", ColorDark)
        ]);

        // The border is inherited from the element and rendered on the table.
        var borderDarkClass = Modifiers.Dark(context, "border-bottom-color", GetAttribute("border-color--dark"));

        var contentResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("font-size", FontSizeResponsive),
            new ModifierDeclaration("line-height", LineHeightResponsive),
            new ModifierDeclaration("padding", PaddingResponsive),
            new ModifierDeclaration("padding-top", PaddingTopResponsive),
            new ModifierDeclaration("padding-right", PaddingRightResponsive),
            new ModifierDeclaration("padding-bottom", PaddingBottomResponsive),
            new ModifierDeclaration("padding-left", PaddingLeftResponsive)
        ]);

        Modifiers.EmitDark(context);
        Modifiers.EmitResponsive(context);

        renderer.StartElement("div")
            .Class("mj-accordion-content");

        renderer.StartElement("table") // Style table
            .Attr("cellspacing", "0")
            .Attr("cellpadding", "0")
            .Attr("role", Role)
            .Class(borderDarkClass)
            .Style("width", "100%")
            .StyleIf("border-bottom", AccordionComponent.HasBorder(Border), Border);

        renderer.StartElement("tr");

        renderer.StartElement("td") // Style td
            .Class(CssClass)
            .Class(contentDarkClass)
            .Class(contentResponsiveClass)
            .Style("background", BackgroundColor)
            .Style("font-family", AccordionElementComponent.ResolveFontFamily(this, FontFamily))
            .Style("font-size", FontSize)
            .Style("font-weight", FontWeight)
            .Style("letter-spacing", LetterSpacing)
            .Style("line-height", LineHeight)
            .Style("mso-line-height-alt", "120%")
            .Style("color", Color)
            .Style("padding", Padding)
            .Style("padding-bottom", PaddingBottom)
            .Style("padding-left", PaddingLeft)
            .Style("padding-right", PaddingRight)
            .Style("padding-top", PaddingTop);

        RenderRaw(renderer);

        renderer.EndElement("td");
        renderer.EndElement("tr");
        renderer.EndElement("table");
        renderer.EndElement("div");
    }
}
