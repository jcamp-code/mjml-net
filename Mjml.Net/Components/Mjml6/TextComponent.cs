using Mjml.Net.Components.Body;

namespace Mjml.Net.Components.Mjml6;

public partial class TextComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;
    private string? containerResponsiveClass;
    private string? textResponsiveClass;
    private string? colorDarkClass;

    private static readonly AllowedParents Parents =
    [
        "mj-column",
        "mj-hero"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override ContentType ContentType => ContentType.Raw;

    public override string ComponentName => "mj-text";

    [Bind("align", BindType.AlignJustify)]
    public string Align = "left";

    [Bind("align--responsive", BindType.AlignJustify)]
    public string? AlignResponsive;

    [Bind("color", BindType.Color)]
    public string Color = "#000000";

    [Bind("color--dark", BindType.Color)]
    public string? ColorDark;

    [Bind("container-background-color", BindType.Color)]
    public string? ContainerBackgroundColor;

    [Bind("container-background-color--dark", BindType.Color)]
    public string? ContainerBackgroundColorDark;

    [Bind("container-border-radius")]
    public string? ContainerBorderRadius;

    [Bind("font-family")]
    public string FontFamily = "Ubuntu, sans-serif";

    [Bind("font-size", BindType.PixelsOrRem)]
    public string FontSize = "16px";

    [Bind("font-size--responsive", BindType.PixelsOrRem)]
    public string? FontSizeResponsive;

    [Bind("font-style")]
    public string FontStyle;

    [Bind("font-weight")]
    public string? FontWeight;

    [Bind("height", BindType.PixelsOrPercent)]
    public string? Height;

    [Bind("height--responsive", BindType.PixelsOrPercent)]
    public string? HeightResponsive;

    [Bind("letter-spacing", BindType.PixelsOrEm)]
    public string LetterSpacing;

    [Bind("line-height", BindType.PixelsOrPercentOrEmOrRemOrNone)]
    public string LineHeight = "150%";

    [Bind("line-height--responsive", BindType.PixelsOrPercentOrEmOrRem)]
    public string? LineHeightResponsive;

    [Bind("normalize-elements")]
    public string? NormalizeElements;

    [Bind("padding--responsive", BindType.FourPixelsOrPercent)]
    public string? PaddingResponsive;

    [Bind("padding-bottom--responsive", BindType.PixelsOrPercent)]
    public string? PaddingBottomResponsive;

    [Bind("padding-left--responsive", BindType.PixelsOrPercent)]
    public string? PaddingLeftResponsive;

    [Bind("padding-right--responsive", BindType.PixelsOrPercent)]
    public string? PaddingRightResponsive;

    [Bind("padding-top--responsive", BindType.PixelsOrPercent)]
    public string? PaddingTopResponsive;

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

    [Bind("text-decoration")]
    public string? TextDecoration;

    [Bind("text-transform")]
    public string? TextTransform;

    [Bind("vertical-align", BindType.VerticalAlign)]
    public string? VerticalAlign;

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
        colorDarkClass = Modifiers.Dark(context, "color", ColorDark);

        // Like MJML, the responsive classes are registered after the dark classes.
        containerResponsiveClass = Modifiers.ResponsivePadding(context, PaddingResponsive, PaddingTopResponsive, PaddingRightResponsive, PaddingBottomResponsive, PaddingLeftResponsive);
        textResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("font-size", FontSizeResponsive),
            new ModifierDeclaration("line-height", LineHeightResponsive),
            new ModifierDeclaration("text-align", AlignResponsive),
            new ModifierDeclaration("height", HeightResponsive)
        ]);

        Modifiers.EmitDark(context);
        Modifiers.EmitResponsive(context);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        RegisterModifierClasses(context);

        var height = Height;

        var normalizeElements = ListNormalizer.ParseElements(NormalizeElements);

        if (normalizeElements != ListElements.None)
        {
            // Outlook needs extra styles for the normalized lists, which MJML 6 adds once.
            context.SetGlobalData("normalize-elements", new DeferredHeadRaw(ListNormalizer.RenderHeadStyle), true);
        }

        if (string.IsNullOrEmpty(height))
        {
            RenderTextContent(renderer, normalizeElements);
        }
        else
        {
            renderer.StartConditional("<!--[if mso]>");
            {
                renderer.StartElement("table")
                    .Attr("role", "none")
                    .Attr("border", "0")
                    .Attr("cellpadding", "0")
                    .Attr("cellspacing", "0");

                renderer.StartElement("tr");
                renderer.StartElement("td")
                    .Attr("height", height)
                    .Style("vertical-align", "top")
                    .Style("height", height);
            }
            renderer.EndConditional("<![endif]-->");

            RenderTextContent(renderer, normalizeElements);

            renderer.StartConditional("<!--[if mso]>");
            {
                renderer.EndElement("td");
                renderer.EndElement("tr");
                renderer.EndElement("table");
            }
            renderer.EndConditional("<![endif]-->");
        }
    }

    private void RenderTextContent(IHtmlRenderer renderer, ListElements normalizeElements)
    {
        renderer.StartElement("div")
            .Class(colorDarkClass)
            .Class(textResponsiveClass)
            .Class(normalizeElements != ListElements.None ? "normalize" : null)
            .Style("font-family", FontFamily)
            .Style("font-size", FontSize)
            .Style("font-style", FontStyle)
            .Style("font-weight", FontWeight)
            .Style("letter-spacing", LetterSpacing)
            .Style("line-height", LineHeight)
            .Style("mso-line-height-alt", "120%")
            .Style("text-align", Align)
            .Style("text-decoration", TextDecoration)
            .Style("text-transform", TextTransform)
            .Style("color", Color)
            .Style("height", Height);

        if (normalizeElements != ListElements.None)
        {
            renderer.Plain(ListNormalizer.Normalize(GetRawText(), normalizeElements));
        }
        else
        {
            RenderRaw(renderer);
        }

        renderer.EndElement("div");
    }
}
