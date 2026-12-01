using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;

namespace Mjml.Net.Components.Mjml6;

public partial class HeroComponent : BodyComponentBase
{
    private static readonly AllowedParents Parents =
    [
        "mj-body",
        "mj-wrapper"
    ];

    private string? backgroundDarkClass;
    private string? backgroundImageDarkClass;
    private string? innerBackgroundDarkClass;
    private string? outerResponsiveClass;
    private string? innerResponsiveClass;

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-hero";

    [Bind("align", BindType.Align)]
    public string? Align;

    [Bind("aria-label")]
    public string? AriaLabel;

    [Bind("aria-roledescription")]
    public string? AriaRoledescription;

    [Bind("background-color")]
    public string BackgroundColor = "#ffffff";

    [Bind("background-color--dark", BindType.Color)]
    public string? BackgroundColorDark;

    [Bind("background-height", BindType.PixelsOrPercent)]
    public string? BackgroundHeight;

    [Bind("background-height--responsive", BindType.PixelsOrPercent)]
    public string? BackgroundHeightResponsive;

    [Bind("background-position")]
    public string BackgroundPosition = "center";

    [Bind("background-position--responsive", BindType.String)]
    public string? BackgroundPositionResponsive;

    [Bind("background-url")]
    public string? BackgroundUrl;

    [Bind("background-width", BindType.PixelsOrPercent)]
    public string? BackgroundWidth;

    [Bind("background-url--dark")]
    public string? BackgroundUrlDark;

    [Bind("background-width--responsive", BindType.PixelsOrPercent)]
    public string? BackgroundWidthResponsive;

    [Bind("border-radius")]
    public string? BorderRadius;

    [Bind("height--responsive", BindType.PixelsOrPercent)]
    public string? HeightResponsive;

    [Bind("height", BindType.PixelsOrPercent)]
    public string Height = "0px";

    [Bind("inner-background-color", BindType.Color)]
    public string? InnerBackgroundColor;

    [Bind("inner-background-color--dark", BindType.Color)]
    public string? InnerBackgroundColorDark;

    [Bind("inner-padding--responsive", BindType.FourPixelsOrPercent)]
    public string? InnerPaddingResponsive;

    [Bind("inner-padding-bottom--responsive", BindType.PixelsOrPercent)]
    public string? InnerPaddingBottomResponsive;

    [Bind("inner-padding-left--responsive", BindType.PixelsOrPercent)]
    public string? InnerPaddingLeftResponsive;

    [Bind("inner-padding-right--responsive", BindType.PixelsOrPercent)]
    public string? InnerPaddingRightResponsive;

    [Bind("inner-padding-top--responsive", BindType.PixelsOrPercent)]
    public string? InnerPaddingTopResponsive;

    [Bind("inner-padding", BindType.FourPixelsOrPercent)]
    public string? InnerPadding;

    [Bind("inner-padding-bottom", BindType.PixelsOrPercent)]
    public string? InnerPaddingBottom;

    [Bind("inner-padding-left", BindType.PixelsOrPercent)]
    public string? InnerPaddingLeft;

    [Bind("inner-padding-right", BindType.PixelsOrPercent)]
    public string? InnerPaddingRight;

    [Bind("inner-padding-top", BindType.PixelsOrPercent)]
    public string? InnerPaddingTop;

    [Bind("mode")]
    public string Mode = "fixed-height";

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
    public string? Padding;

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

    [Bind("vertical-align", BindType.VerticalAlign)]
    public string VerticalAlign = "top";

    [Bind("width", BindType.Pixels)]
    public string? Width;

    protected override void AfterBind(GlobalContext context)
    {
        // Like MJML, only a background image on the element itself requires the VML namespace.
        if (!string.IsNullOrWhiteSpace(BackgroundUrl) && Binder.IsOwnAttribute("background-url"))
        {
            context.UsesVml = true;
        }
    }

    public override void Measure(GlobalContext context, double parentWidth, int numSiblings, int numNonRawSiblings)
    {
        ActualWidth = parentWidth;

        var innerWidth =
            ActualWidth -
            UnitParser.Parse(PaddingLeft).Value -
            UnitParser.Parse(PaddingRight).Value;

        MeasureChildren(context, innerWidth);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        // Like MJML, all dark classes are registered at once, before the children are rendered.
        backgroundDarkClass = Modifiers.Dark(context, "background-color", BackgroundColorDark);
        backgroundImageDarkClass = BackgroundUrlDark != null ? Modifiers.Dark(context, "background-image", $"url({Modifiers.JsonString(BackgroundUrlDark)})") : null;
        innerBackgroundDarkClass = Modifiers.Dark(context, "background-color", InnerBackgroundColorDark);

        if (backgroundDarkClass != null || backgroundImageDarkClass != null || innerBackgroundDarkClass != null)
        {
            Modifiers.EmitDark(context);
        }

        Modifiers.EmitResponsive(context);

        // Like MJML, the responsive classes are registered after the dark classes.
        var responsiveBackgroundSize = BackgroundWidthResponsive != null || BackgroundHeightResponsive != null
            ? $"{BackgroundWidthResponsive ?? BackgroundWidth ?? "auto"} {BackgroundHeightResponsive ?? BackgroundHeight ?? "auto"}"
            : null;

        outerResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("background-size", responsiveBackgroundSize),
            new ModifierDeclaration("background-position", BackgroundPositionResponsive),
            new ModifierDeclaration("height", HeightResponsive),
            new ModifierDeclaration("padding", PaddingResponsive),
            new ModifierDeclaration("padding-top", PaddingTopResponsive),
            new ModifierDeclaration("padding-right", PaddingRightResponsive),
            new ModifierDeclaration("padding-bottom", PaddingBottomResponsive),
            new ModifierDeclaration("padding-left", PaddingLeftResponsive)
        ]);

        innerResponsiveClass = Modifiers.ResponsivePadding(context, InnerPaddingResponsive, InnerPaddingTopResponsive, InnerPaddingRightResponsive, InnerPaddingBottomResponsive, InnerPaddingLeftResponsive);

        var fluidResponsiveClass = Mode == "fluid-height"
            ? Modifiers.Responsive(context, [new ModifierDeclaration("padding-bottom", GetResponsiveBackgroundRatio())])
            : null;

        var backgroundHeight = UnitParser.Parse(BackgroundHeight);
        var backgroundWidth = UnitParser.Parse(BackgroundWidth);
        var backgroundString = BackgroundColor;

        if (BackgroundUrl != null)
        {
            backgroundString = FormattableString.Invariant($"{backgroundString} url('{BackgroundUrl}') {BackgroundPosition} / cover");
        }

        // Like Math.round in JavaScript.
        var backgroundRatio = Math.Floor((100 *
            backgroundHeight.Value /
            backgroundWidth.Value) + 0.5);

        var width = backgroundWidth.Value > 0 ? backgroundWidth.Value : ActualWidth;

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.StartElement("table") // Style: outlook-table
                .Attr("align", "center")
                .Attr("border", "0")
                .Attr("cellpadding", "0")
                .Attr("cellspacing", "0")
                .Attr("role", "none")
                .Attr("width", $"{ActualWidth}")
                .Style("width", $"{ActualWidth}px");

            renderer.StartElement("tr");

            renderer.StartElement("td")
                .Style("line-height", "0")
                .Style("font-size", "0")
                .Style("mso-line-height-rule", "exactly"); // Style: outlook-td

            renderer.StartElement("v:image", true) // Style: outlook-image
                .Attr("src", BackgroundUrl)
                .Attr("xmlns:v", "urn:schemas-microsoft-com:vml")
                .Style("border", "0")
                .Style("height", BackgroundHeight)
                .Style("mso-position-horizontal", "center")
                .Style("position", "absolute")
                .Style("top", "0")
                .Style("width", $"{width}px")
                .Style("z-index", "-3");
        }
        renderer.EndConditional("<![endif]-->");

        renderer.StartElement("div") // Style div
            .Attr("align", Align)
            .Class(CssClass)
            .Style("margin", "0 auto")
            .Style("max-width", $"{ActualWidth}px");

        renderer.StartElement("table") // Style table
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", Role ?? "none")
            .Attr("aria-label", AriaLabel)
            .Attr("aria-roledescription", AriaRoledescription)
            .Style("width", "100%");

        renderer.StartElement("tr");

        if (Mode == "fluid-height")
        {
            static void MagicId(IHtmlRenderer renderer, double backgroundRatio, string? responsiveClass)
            {
                renderer.StartElement("td") // Style td-fluid
                    .Class(responsiveClass)
                    .Style("width", "0.01%")
                    .Style("padding-bottom", $"{backgroundRatio}%")
                    .Style("mso-padding-bottom-alt", "0");

                renderer.EndElement("td");
            }

            MagicId(renderer, backgroundRatio, fluidResponsiveClass);

            renderer.StartElement("td") // Style: hero
                .Attr("background", BackgroundUrl)
                .Class(backgroundDarkClass)
                .Class(backgroundImageDarkClass)
                .Class(outerResponsiveClass)
                .Style("background", backgroundString)
                .Style("background-position", BackgroundPosition)
                .Style("background-repeat", "no-repeat")
                .Style("background-size", "cover")
                .Style("border-radius", BorderRadius)
                .Style("padding", Padding)
                .Style("padding-bottom", PaddingBottom)
                .Style("padding-left", PaddingLeft)
                .Style("padding-right", PaddingRight)
                .Style("padding-top", PaddingTop)
                .Style("vertical-align", VerticalAlign);

            RenderContent(renderer, context);

            renderer.EndElement("td");

            MagicId(renderer, backgroundRatio, fluidResponsiveClass);
        }
        else
        {
            var height =
                UnitParser.Parse(Height).Value -
                UnitParser.Parse(PaddingTop).Value -
                UnitParser.Parse(PaddingBottom).Value;

            renderer.StartElement("td") // Style: hero
                .Attr("background", BackgroundUrl)
                .Attr("height", $"{height}")
                .Class(backgroundDarkClass)
                .Class(backgroundImageDarkClass)
                .Class(outerResponsiveClass)
                .Style("background", backgroundString)
                .Style("background-position", BackgroundPosition)
                .Style("background-repeat", "no-repeat")
                .Style("background-size", "cover")
                .Style("border-radius", BorderRadius)
                .Style("padding", Padding)
                .Style("padding-bottom", PaddingBottom)
                .Style("padding-left", PaddingLeft)
                .Style("padding-right", PaddingRight)
                .Style("padding-top", PaddingTop)
                .Style("vertical-align", VerticalAlign)
                .Style("height", $"{height}px");

            RenderContent(renderer, context);

            renderer.EndElement("td");
        }

        renderer.EndElement("tr");
        renderer.EndElement("table");
        renderer.EndElement("div");

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.EndElement("td");
            renderer.EndElement("tr");
            renderer.EndElement("table");
        }
        renderer.EndConditional("<![endif]-->");
    }

    private void RenderContent(IHtmlRenderer renderer, GlobalContext context)
    {
        // Like the children, the Outlook table excludes the horizontal padding of the hero.
        var innerWidth = (int)(ActualWidth - UnitParser.Parse(PaddingLeft).Value - UnitParser.Parse(PaddingRight).Value);

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.StartElement("table") // Style: outlook-inner-table
                .Attr("align", Align)
                .Attr("border", "0")
                .Attr("cellpadding", "0")
                .Attr("cellspacing", "0")
                .Attr("width", $"{innerWidth}")
                .Style("width", $"{innerWidth}px");

            renderer.StartElement("tr");

            renderer.StartElement("td") // Style: outlook-inner-td
                .Style("background-color", InnerBackgroundColor)
                .Style("padding", InnerPadding)
                .Style("padding-bottom", InnerPaddingBottom)
                .Style("padding-left", InnerPaddingLeft)
                .Style("padding-right", InnerPaddingRight)
                .Style("padding-top", InnerPaddingTop)
                .Style("width", BackgroundUrl != null ? $"{innerWidth}px" : null);
        }
        renderer.EndConditional("<![endif]-->");

        renderer.StartElement("div") // Style: inner-div
            .Attr("align", Align)
            .Class("mj-hero-content")
            .Class(innerBackgroundDarkClass)
            .Class(innerResponsiveClass)
            .Style("background-color", InnerBackgroundColor)
            .Style("float", Align)
            .Style("margin", "0px auto")
            .Style("width", Width)
            .Style("padding", InnerPadding)
            .Style("padding-bottom", InnerPaddingBottom)
            .Style("padding-left", InnerPaddingLeft)
            .Style("padding-right", InnerPaddingRight)
            .Style("padding-top", InnerPaddingTop);

        renderer.StartElement("table") // Style: inner-table
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", "none")
            .Style("width", "100%")
            .Style("margin", "0px");

        renderer.StartElement("tr");
        renderer.StartElement("td");

        renderer.StartElement("table") // Style: inner-table
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", "none")
            .Style("width", "100%")
            .Style("margin", "0px");

        foreach (var child in ChildNodes)
        {
            if (child.Raw)
            {
                child.Render(renderer, context);
            }
            else
            {
                var backgroundColor = child.GetAttribute("container-background-color");

                renderer.StartElement("tr");

                var tdElement = renderer.StartElement("td")
                    .Attr("align", child.GetAttribute("align"))
                    .Attr("background", backgroundColor);

                var classElement = child is IContainerClasses container
                    ? container.RenderContainerClasses(tdElement, context)
                    : tdElement.Class(child.GetAttribute("css-class"));

                classElement
                    .Style("background", backgroundColor)
                    .Style("font-size", "0px")
                    .Style("padding", child.GetAttribute("padding"))
                    .Style("padding-bottom", child.GetAttribute("padding-bottom"))
                    .Style("padding-left", child.GetAttribute("padding-left"))
                    .Style("padding-right", child.GetAttribute("padding-right"))
                    .Style("padding-top", child.GetAttribute("padding-top"))
                    .Style("word-break", "break-word");

                child.Render(renderer, context);

                renderer.EndElement("td");
                renderer.EndElement("tr");
            }
        }

        renderer.EndElement("table");
        renderer.EndElement("td");
        renderer.EndElement("tr");
        renderer.EndElement("table");
        renderer.EndElement("div");

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.EndElement("td");
            renderer.EndElement("tr");
            renderer.EndElement("table");
        }
        renderer.EndConditional("<![endif]-->");
    }

    private string? GetResponsiveBackgroundRatio()
    {
        // Like parseFloat in JavaScript, only the leading number counts.
        var height = UnitParser.Parse(BackgroundHeightResponsive ?? BackgroundHeight);
        var width = UnitParser.Parse(BackgroundWidthResponsive ?? BackgroundWidth);

        if (height.Unit == Unit.Unknown || width.Unit == Unit.Unknown || width.Value <= 0)
        {
            return null;
        }

        return $"{Math.Floor((height.Value / width.Value * 100) + 0.5).ToInvariantString()}%";
    }
}
