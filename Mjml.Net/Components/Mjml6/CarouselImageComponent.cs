using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;

namespace Mjml.Net.Components.Mjml6;

public partial class CarouselImageComponent : BodyComponentBase
{
    private static readonly AllowedParents Parents =
    [
        "mj-carousel"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-carousel-image";

    [Bind("alt", BindType.String)]
    public string Alt = string.Empty;

    [Bind("aria-label", BindType.String)]
    public string? AriaLabel;

    [Bind("aria-roledescription", BindType.String)]
    public string AriaRoledescription = "slide";

    [Bind("border-radius")]
    public string? BorderRadius;

    [Bind("href", BindType.String)]
    public string? Href;

    [Bind("rel", BindType.String)]
    public string? Rel;

    [Bind("role", BindType.String)]
    public string Role = "group";

    [Bind("src", BindType.String)]
    public string? Src;

    [Bind("target", BindType.String)]
    public string? Target;

    [Bind("tb-border", BindType.String)]
    public string? TbBorder;

    [Bind("tb-border-radius")]
    public string? TbBorderRadius;

    [Bind("tb-width", BindType.Pixels)]
    public string? TbWidth;

    [Bind("thumbnails-src", BindType.String)]
    public string? ThumbnailsSrc;

    [Bind("title", BindType.String)]
    public string? Title;

    public string CarouselID { get; set; }

    public int CarouselImageIndex { get; set; }

    public int CarouselImagesCount { get; set; }

    public string? CarouselBorderRadius { get; set; }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        var divElement = renderer.StartElement("div")
            .Attr("role", Role)
            .Attr("aria-label", AriaLabel ?? $"{CarouselImageIndex + 1} of {CarouselImagesCount}")
            .Attr("aria-roledescription", AriaRoledescription)
            .Class("mj-carousel-image")
            .Class($"mj-carousel-image-{CarouselImageIndex + 1}")
            .Class(CssClass);

        if (CarouselImageIndex != 0)
        {
            divElement // Style images.otherImageDiv
                .Style("display", "none");
        }

        RenderLinkAndImage(renderer, BorderRadius ?? CarouselBorderRadius, false);

        renderer.EndElement("div");
    }

    internal void RenderFallback(IHtmlRenderer renderer)
    {
        // Outlook gets a plain image without the border radius of the carousel.
        renderer.StartElement("div")
            .Class("mj-carousel-image")
            .Class("mj-carousel-image-1")
            .Class(CssClass);

        RenderLinkAndImage(renderer, BorderRadius, true);

        renderer.EndElement("div");
    }

    private void RenderLinkAndImage(IHtmlRenderer renderer, string? borderRadius, bool isFallback)
    {
        if (Href != null)
        {
            renderer.StartElement("a")
                .Attr("href", Href)
                .Attr("rel", Rel)
                .Attr("target", Target);

            RenderImage(renderer, borderRadius, isFallback);

            renderer.EndElement("a");
        }
        else
        {
            RenderImage(renderer, borderRadius, isFallback);
        }
    }

    private void RenderImage(IHtmlRenderer renderer, string? borderRadius, bool isFallback)
    {
        renderer.StartElement("img", true) // Style images.img
            .Attr("title", Title)
            .Attr("src", Src)
            .Attr("alt", Alt)
            .Attr("width", $"{(int)ActualWidth}")
            .Attr("border", "0")
            .Attr("aria-label", isFallback ? AriaLabel : null)
            .Attr("aria-roledescription", isFallback && AriaRoledescription != "slide" ? AriaRoledescription : null)
            .Style("border-radius", borderRadius)
            .Style("display", "block")
            .Style("width", $"{ActualWidth}px")
            .Style("max-width", "100%");
    }

    internal void RenderThumbnail(IHtmlRenderer renderer, string thumbnails)
    {
        var width = (int)UnitParser.Parse(TbWidth).Value;
        var imgIndex = CarouselImageIndex + 1;

        renderer.StartElement("a") // Style thumbnails.a
            .Attr("href", $"#{imgIndex}")
            .Attr("target", Target)
            .Attr("tabindex", "-1")
            .Class("mj-carousel-thumbnail")
            .Class($"mj-carousel-{CarouselID}-thumbnail")
            .Class($"mj-carousel-{CarouselID}-thumbnail-{imgIndex}")
            .Classes(CssClass, "thumbnail")
            .Style("border", TbBorder)
            .Style("border-radius", TbBorderRadius)
            .Style("display", thumbnails == "supported" ? "none" : "inline-block")
            .Style("overflow", "hidden")
            .Style("width", TbWidth);

        renderer.StartElement("label")
            .Attr("for", $"mj-carousel-{CarouselID}-radio-{imgIndex}");

        renderer.StartElement("img", true) // Style thumbnails.img
            .Attr("src", !string.IsNullOrEmpty(ThumbnailsSrc) ? ThumbnailsSrc : Src)
            .Attr("alt", Alt)
            .Attr("width", $"{width}")
            .Style("display", "block")
            .Style("width", "100%");

        renderer.EndElement("label");
        renderer.EndElement("a");
    }

    internal void RenderRadio(IHtmlRenderer renderer)
    {
        // MJML 6 renders the checked state as a boolean attribute.
        var isChecked = CarouselImageIndex == 0 ? " checked" : string.Empty;

        renderer.Content(
            $"<input class=\"mj-carousel-radio mj-carousel-{CarouselID}-radio mj-carousel-{CarouselID}-radio-{CarouselImageIndex + 1}\"{isChecked} type=\"radio\" name=\"mj-carousel-radio-{CarouselID}\" id=\"mj-carousel-{CarouselID}-radio-{CarouselImageIndex + 1}\" style=\"display:none;\" />");
    }
}
