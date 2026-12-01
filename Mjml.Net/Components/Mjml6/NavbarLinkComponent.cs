using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;

namespace Mjml.Net.Components.Mjml6;

public partial class NavbarLinkComponent : BodyComponentBase
{
    private static readonly AllowedParents Parents =
    [
        "mj-navbar"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override ContentType ContentType => ContentType.Text;

    public override string ComponentName => "mj-navbar-link";

    [Bind("color", BindType.Color)]
    public string Color = "#000000";

    [Bind("color--dark", BindType.Color)]
    public string? ColorDark;

    [Bind("font-family", BindType.String)]
    public string FontFamily = "Ubuntu, sans-serif";

    [Bind("font-size", BindType.PixelsOrRem)]
    public string FontSize = "16px";

    [Bind("font-size--responsive", BindType.PixelsOrRem)]
    public string? FontSizeResponsive;

    [Bind("font-style", BindType.String)]
    public string? FontStyle;

    [Bind("font-weight", BindType.String)]
    public string? FontWeight;

    [Bind("href", BindType.String)]
    public string? Href;

    [Bind("letter-spacing", BindType.PixelsOrEm)]
    public string? LetterSpacing;

    [Bind("line-height", BindType.PixelsOrPercentOrEmOrRem)]
    public string LineHeight = "150%";

    [Bind("line-height--responsive", BindType.PixelsOrPercentOrEmOrRem)]
    public string? LineHeightResponsive;

    [Bind("name", BindType.String)]
    public string? Name;

    [Bind("padding", BindType.FourPixelsOrPercent)]
    public string Padding = "15px 10px";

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

    [Bind("rel", BindType.String)]
    public string? Rel;

    [Bind("target", BindType.String)]
    public string? Target;

    [Bind("text-decoration", BindType.String)]
    public string TextDecoration = "none";

    [Bind("text-transform", BindType.String)]
    public string TextTransform = "uppercase";

    [Bind("navbar-base-url")]
    public string? NavbarBaseUrl;

    [BindText]
    public InnerTextOrHtml Text;

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        var colorDarkClass = Modifiers.Dark(context, "color", ColorDark);
        var responsiveClass = Modifiers.Responsive(context,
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

        var link = Href;

        if (NavbarBaseUrl != null)
        {
            link = FormattableString.Invariant($"{NavbarBaseUrl}{link}");
        }

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.StartElement("td") // Style td
                .Classes(CssClass, "outlook")
                .Style("padding", Padding)
                .Style("padding-bottom", PaddingBottom)
                .Style("padding-left", PaddingLeft)
                .Style("padding-right", PaddingRight)
                .Style("padding-top", PaddingTop);
        }
        renderer.EndConditional("<![endif]-->");

        renderer.StartElement("a") // Style a
            .Attr("href", link)
            .Attr("name", Name)
            .Attr("rel", Rel)
            .Attr("target", Target)
            .Class("mj-link").Class(CssClass).Class(colorDarkClass).Class(responsiveClass)
            .Style("color", Color)
            .Style("display", "inline-block")
            .Style("font-family", FontFamily)
            .Style("font-size", FontSize)
            .Style("font-style", FontStyle)
            .Style("font-weight", FontWeight)
            .Style("letter-spacing", LetterSpacing)
            .Style("line-height", LineHeight)
            .Style("mso-line-height-alt", "120%")
            .Style("padding", Padding)
            .Style("padding-bottom", PaddingBottom)
            .Style("padding-left", PaddingLeft)
            .Style("padding-right", PaddingRight)
            .Style("padding-top", PaddingTop)
            .Style("text-decoration", TextDecoration)
            .Style("text-transform", TextTransform);

        renderer.Content(Text);

        renderer.EndElement("a");

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.EndElement("td");
        }
        renderer.EndConditional("<![endif]-->");
    }
}
