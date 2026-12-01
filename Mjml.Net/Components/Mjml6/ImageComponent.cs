using System.Globalization;
using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;
using Mjml.Net.Helpers;

namespace Mjml.Net.Components.Mjml6;

public partial class ImageComponent : BodyComponentBase
{
    private static readonly AllowedParents Parents =
    [
        "mj-column",
        "mj-hero"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-image";

    [Bind("align", BindType.Align)]
    public string Align = "center";

    [Bind("alt")]
    public string? Alt;

    [Bind("aria-hidden")]
    public string? AriaHidden;

    [Bind("border")]
    public string Border = "0";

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

    [Bind("container-border-radius")]
    public string? ContainerBorderRadius;

    [Bind("fluid-on-mobile")]
    public string? FluidOnMobile;

    [Bind("full-width", BindType.Boolean)]
    public string? FullWidth;

    [Bind("font-size", BindType.Pixels)]
    public string FontSize = "16px";

    [Bind("height", BindType.PixelsOrAuto)]
    public string Height = "auto";

    [Bind("href")]
    public string? Href;

    [Bind("max-height", BindType.PixelsOrPercent)]
    public string? MaxHeight;

    [Bind("name")]
    public string? Name;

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

    [Bind("rel")]
    public string? Rel;

    [Bind("sizes")]
    public string? Sizes;

    [Bind("src")]
    public string? Src;

    [Bind("srcset")]
    public string? Srcset;

    [Bind("target")]
    public string? Target;

    [Bind("title")]
    public string? Title;

    [Bind("usemap")]
    public string? Usemap;

    [Bind("width", BindType.Pixels)]
    public string? Width;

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

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        var isFluidWidth = FluidOnMobile == "true";
        var isFullWidth = FullWidth == "full-width";

        if (isFluidWidth)
        {
            context.SetGlobalData(ComponentName, new Style(HeadStyle));
        }

        renderer.StartElement("table")
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", "none")
            .Class(isFluidWidth ? "mj-full-width-mobile" : null)
            .StyleIf("min-width", isFullWidth, "100%")
            .StyleIf("max-width", isFullWidth, "100%")
            .StyleIf("width", isFullWidth, ActualWidth, "px")
            .Style("border-collapse", "collapse");

        renderer.StartElement("tr");

        // The borders are on the cell, so its width excludes them.
        renderer.StartElement("td")
            .Style("border", Border)
            .Style("border-left", BorderLeft)
            .Style("border-right", BorderRight)
            .Style("border-top", BorderTop)
            .Style("border-bottom", BorderBottom)
            .Style("border-radius", BorderRadius)
            .StyleIf("width", !isFullWidth, Math.Max(0, ActualWidth - GetHorizontalBorderWidth()), "px");

        if (!string.IsNullOrEmpty(Href))
        {
            renderer.StartElement("a")
              .Attr("href", Href)
              .Attr("target", Target)
              .Attr("rel", Rel)
              .Attr("name", Name)
              .Attr("title", Title)
              .Attr("aria-hidden", AriaHidden == "true" ? "true" : null)
              .Attr("tabindex", AriaHidden == "true" ? "-1" : null);

            RenderImage(renderer, isFullWidth);

            renderer.EndElement("a");
        }
        else
        {
            RenderImage(renderer, isFullWidth);
        }

        renderer.EndElement("td");
        renderer.EndElement("tr");
        renderer.EndElement("table");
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
        renderer.Content("}");
    }
}
