using System.Globalization;
using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;
using Mjml.Net.Helpers;

namespace Mjml.Net.Components.Mjml6;

public partial class ImageComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;
    private string? borderDarkClass;
    private string? containerResponsiveClass;
    private string? tableResponsiveClass;
    private string? imageResponsiveClass;

    private static readonly AllowedParents Parents =
    [
        "mj-column",
        "mj-hero"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-image";

    [Bind("align", BindType.Align)]
    public string Align = "center";

    [Bind("align--responsive", BindType.Align)]
    public string? AlignResponsive;

    [Bind("alt")]
    public string? Alt;

    [Bind("aria-hidden")]
    public string? AriaHidden;

    [Bind("border")]
    public string Border = "0";

    [Bind("border-color--dark", BindType.Color)]
    public string? BorderColorDark;

    [Bind("border-bottom-color--dark", BindType.Color)]
    public string? BorderBottomColorDark;

    [Bind("border-left-color--dark", BindType.Color)]
    public string? BorderLeftColorDark;

    [Bind("border-right-color--dark", BindType.Color)]
    public string? BorderRightColorDark;

    [Bind("border-top-color--dark", BindType.Color)]
    public string? BorderTopColorDark;

    [Bind("border-bottom")]
    public string? BorderBottom;

    [Bind("border-left")]
    public string? BorderLeft;

    [Bind("border-radius")]
    public string? BorderRadius;

    [Bind("border-right")]
    public string? BorderRight;

    [Bind("border-top")]
    public string? BorderTop;

    [Bind("container-background-color", BindType.Color)]
    public string? ContainerBackgroundColor;

    [Bind("container-background-color--dark", BindType.Color)]
    public string? ContainerBackgroundColorDark;

    [Bind("container-border-radius")]
    public string? ContainerBorderRadius;

    [Bind("fluid-on-mobile")]
    public string? FluidOnMobile;

    [Bind("full-width", BindType.Boolean)]
    public string? FullWidth;

    [Bind("font-size", BindType.PixelsOrRem)]
    public string FontSize = "16px";

    [Bind("font-size--responsive", BindType.PixelsOrRem)]
    public string? FontSizeResponsive;

    [Bind("height", BindType.PixelsOrAuto)]
    public string Height = "auto";

    [Bind("height--responsive", BindType.PixelsOrAuto)]
    public string? HeightResponsive;

    [Bind("href")]
    public string? Href;

    [Bind("max-height", BindType.PixelsOrPercent)]
    public string? MaxHeight;

    [Bind("max-height--responsive", BindType.PixelsOrPercent)]
    public string? MaxHeightResponsive;

    [Bind("name")]
    public string? Name;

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

    [Bind("rel")]
    public string? Rel;

    [Bind("sizes")]
    public string? Sizes;

    [Bind("src")]
    public string? Src;

    [Bind("src--dark")]
    public string? SrcDark;

    [Bind("srcset")]
    public string? Srcset;

    [Bind("target")]
    public string? Target;

    [Bind("support-dark-mode-image", BindType.Outlook)]
    public string? SupportDarkModeImage;

    [Bind("title")]
    public string? Title;

    [Bind("usemap")]
    public string? Usemap;

    [Bind("width", BindType.Pixels)]
    public string? Width;

    [Bind("width--responsive", BindType.PixelsOrPercent)]
    public string? WidthResponsive;

    public override void Measure(GlobalContext context, double parentWidth, int numSiblings, int numNonRawSiblings)
    {
        var width =
            parentWidth -
            UnitParser.Parse(BorderLeft).Value -
            UnitParser.Parse(BorderRight).Value -
            UnitParser.Parse(PaddingLeft).Value -
            UnitParser.Parse(PaddingRight).Value;

        if (Width != null)
        {
            var parsedWidth = UnitParser.Parse(Width);

            if (parsedWidth.Value > 0)
            {
                width = Math.Min(width, parsedWidth.Value);
            }
        }

        ActualWidth = (int)width;
    }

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

        // The default border is "0", so MJML 6 always considers the border visible.
        borderDarkClass = Modifiers.Dark(context,
        [
            new ModifierDeclaration("border-color", BorderColorDark),
            new ModifierDeclaration("border-top-color", SectionComponent.SideColor(BorderTopColorDark, BorderColorDark)),
            new ModifierDeclaration("border-bottom-color", SectionComponent.SideColor(BorderBottomColorDark, BorderColorDark)),
            new ModifierDeclaration("border-left-color", SectionComponent.SideColor(BorderLeftColorDark, BorderColorDark)),
            new ModifierDeclaration("border-right-color", SectionComponent.SideColor(BorderRightColorDark, BorderColorDark))
        ]);

        // Like MJML, the responsive classes are registered after the dark classes.
        containerResponsiveClass = Modifiers.ResponsivePadding(context, PaddingResponsive, PaddingTopResponsive, PaddingRightResponsive, PaddingBottomResponsive, PaddingLeftResponsive);

        if (AlignResponsive != null)
        {
            tableResponsiveClass = Modifiers.Responsive(context, [new ModifierDeclaration("margin", GetAlignMargin(AlignResponsive))]);
        }

        // The minimum height only follows the maximum height, unless the element defines the height itself.
        var minHeight = Binder.IsExplicitAttribute("height--responsive") ? null : MaxHeightResponsive;

        imageResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("font-size", FontSizeResponsive),
            new ModifierDeclaration("height", HeightResponsive),
            new ModifierDeclaration("max-height", MaxHeightResponsive),
            new ModifierDeclaration("min-height", minHeight),
            new ModifierDeclaration("width", WidthResponsive),
            new ModifierDeclaration("min-width", WidthResponsive)
        ], [" img"]);
    }

    private static string GetAlignMargin(string align)
    {
        return align switch
        {
            "left" => "0 auto 0 0",
            "right" => "0 0 0 auto",
            _ => "0 auto"
        };
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        RegisterModifierClasses(context);

        var isFluidWidth = FluidOnMobile == "true";
        var isFullWidth = FullWidth == "full-width";
        var isOutlookDarkImage = SrcDark != null && SupportDarkModeImage == "outlook";

        if (isFluidWidth)
        {
            context.SetGlobalData(ComponentName, new Style(HeadStyle));
        }

        if (containerDarkClass != null || borderDarkClass != null)
        {
            Modifiers.EmitDark(context);
        }

        Modifiers.EmitResponsive(context);

        if (isOutlookDarkImage)
        {
            Modifiers.EmitOutlookDarkMode(context);
        }

        renderer.StartElement("table")
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", "none")
            .Class(isFluidWidth ? "mj-full-width-mobile" : null)
            .Class(tableResponsiveClass)
            .StyleIf("min-width", isFullWidth, "100%")
            .StyleIf("max-width", isFullWidth, "100%")
            .StyleIf("width", isFullWidth, ActualWidth, "px")
            .Style("border-collapse", "collapse");

        renderer.StartElement("tr");

        // The borders are on the cell, so its width excludes them.
        renderer.StartElement("td")
            .Class(borderDarkClass)
            .Class(imageResponsiveClass)
            .Style("border", Border)
            .Style("border-left", BorderLeft)
            .Style("border-right", BorderRight)
            .Style("border-top", BorderTop)
            .Style("border-bottom", BorderBottom)
            .Style("border-radius", BorderRadius)
            .StyleIf("width", !isFullWidth, Math.Max(0, ActualWidth - GetHorizontalBorderWidth()), "px");

        if (isOutlookDarkImage)
        {
            // Outlook.com shows the dark image as background of the wrapper.
            var darkPictureClass = Modifiers.OutlookImage(context, SrcDark, fluidOnMobile: isFluidWidth, childDiv: true);

            renderer.StartElement("div")
                .Class("mj-dark-image-bg")
                .Class(darkPictureClass)
                .Style("background-color", "#f7f7f7");

            renderer.StartElement("div")
                .Class("mj-dark-image")
                .Style("text-align", "center")
                .Style("width", "100%")
                .Style("height", "auto");

            RenderLink(renderer, false);
            RenderPicture(renderer, isFullWidth);
            RenderLinkEnd(renderer);

            renderer.EndElement("div");
            renderer.EndElement("div");
        }
        else
        {
            RenderLink(renderer, true);
            RenderPicture(renderer, isFullWidth);
            RenderLinkEnd(renderer);
        }

        renderer.EndElement("td");
        renderer.EndElement("tr");
        renderer.EndElement("table");
    }

    private void RenderLink(IHtmlRenderer renderer, bool withAria)
    {
        if (string.IsNullOrEmpty(Href))
        {
            return;
        }

        renderer.StartElement("a")
            .Attr("href", Href)
            .Attr("target", Target)
            .Attr("rel", Rel)
            .Attr("name", Name)
            .Attr("title", Title)
            .Attr("aria-hidden", withAria && AriaHidden == "true" ? "true" : null)
            .Attr("tabindex", withAria && AriaHidden == "true" ? "-1" : null);
    }

    private void RenderLinkEnd(IHtmlRenderer renderer)
    {
        if (!string.IsNullOrEmpty(Href))
        {
            renderer.EndElement("a");
        }
    }

    private void RenderPicture(IHtmlRenderer renderer, bool fullWidth)
    {
        if (SrcDark == null)
        {
            RenderImage(renderer, fullWidth);
            return;
        }

        renderer.StartElement("picture");
        renderer.StartElement("source", true)
            .Attr("srcset", SrcDark)
            .Attr("media", "(prefers-color-scheme: dark)");

        RenderImage(renderer, fullWidth);

        renderer.EndElement("picture");
    }

    private void RenderImage(IHtmlRenderer renderer, bool fullWidth)
    {
        renderer.StartElement("img", true)
            .Attr("alt", Alt)
            .Attr("aria-hidden", AriaHidden == "true" && Href == null ? "true" : null)
            .Attr("src", Src)
            .Attr("srcset", Srcset)
            .Attr("sizes", Sizes)
            .Attr("title", Title)
            .Attr("width", $"{ActualWidth}")
            .Attr("usemap", Usemap)
            .AttrOrAuto("height", Height)
            .Style("display", "block")
            .Style("height", Height)
            .Style("max-height", MaxHeight)
            .StyleIf("min-width", fullWidth, "100%")
            .Style("width", "100%")
            .Style("font-size", FontSize);
    }

    private double GetHorizontalBorderWidth()
    {
        return ParseBorderWidth(BorderLeft ?? Border) + ParseBorderWidth(BorderRight ?? Border);
    }

    private static double ParseBorderWidth(string? border)
    {
        if (string.IsNullOrWhiteSpace(border))
        {
            return 0;
        }

        // Like MJML, use the first pixel value, or the value itself when it is a number.
        foreach (var part in border.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part.EndsWith("px", StringComparison.OrdinalIgnoreCase) &&
                double.TryParse(part.AsSpan(0, part.Length - 2), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var pixels))
            {
                return Math.Max(0, pixels);
            }
        }

        if (double.TryParse(border.Trim(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number))
        {
            return Math.Max(0, number);
        }

        return 0;
    }

    private static void HeadStyle(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.Content($"@media only screen and (max-width:{BindingHelper.MakeLowerEndpoint(context.Breakpoint)}) {{");
        renderer.Content("  .mj-full-width-mobile { width: 100% !important; }");
        renderer.Content("  .mj-full-width-mobile td { width: auto !important; }");

        if (Modifiers.HasOutlookFluidImage(context))
        {
            renderer.Content("  .mj-full-width-mobile .mj-dark-image { width: 100% !important; }");
        }
        renderer.Content("}");
    }
}
