using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;
using Mjml.Net.Helpers;

namespace Mjml.Net.Components.Mjml6;

public partial class CarouselComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;
    private string? containerResponsiveClass;
    private string? contentResponsiveClass;
    private string? iconsCellResponsiveClass;
    private string? iconImageResponsiveClass;
    private string? thumbnailResponsiveClass;

    private static readonly AllowedParents Parents =
    [
        "mj-column",
        "mj-hero"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-carousel";

    [Bind("align", BindType.Align)]
    public string Align = "center";

    [Bind("align--responsive", BindType.Align)]
    public string? AlignResponsive;

    [Bind("aria-label")]
    public string? AriaLabel;

    [Bind("aria-roledescription")]
    public string? AriaRoledescription;

    [Bind("border-radius")]
    public string BorderRadius = "6px";

    [Bind("container-background-color", BindType.Color)]
    public string? ContainerBackgroundColor;

    [Bind("container-background-color--dark", BindType.Color)]
    public string? ContainerBackgroundColorDark;

    [Bind("container-border-radius")]
    public string? ContainerBorderRadius;

    [Bind("icon-width", BindType.PixelsOrPercent)]
    public string IconWidth = "44px";

    [Bind("icon-width--responsive", BindType.PixelsOrPercent)]
    public string? IconWidthResponsive;

    [Bind("left-icon", BindType.String)]
    public string LeftIcon = "https://i.imgur.com/xTh3hln.png";

    [Bind("left-icon--dark", BindType.String)]
    public string? LeftIconDark;

    [Bind("padding", BindType.FourPixelsOrPercent)]
    public string? Padding;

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

    [Bind("right-icon", BindType.String)]
    public string RightIcon = "https://i.imgur.com/os7o9kz.png";

    [Bind("role")]
    public string? Role;

    [Bind("right-icon--dark", BindType.String)]
    public string? RightIconDark;

    [Bind("support-dark-mode-image", BindType.Outlook)]
    public string? SupportDarkModeImage;

    [Bind("tb-border", BindType.String)]
    public string TbBorder = "2px solid transparent";

    [Bind("tb-border-color--dark", BindType.Color)]
    public string? TbBorderColorDark;

    [Bind("tb-border-radius")]
    public string TbBorderRadius = "6px";

    [Bind("tb-hover-border-color", BindType.Color)]
    public string TbHoverBorderColor = "#fead0d";

    [Bind("tb-hover-border-color--dark", BindType.Color)]
    public string? TbHoverBorderColorDark;

    [Bind("tb-selected-border-color", BindType.Color)]
    public string TbSelectedBorderColor = "#cccccc";

    [Bind("tb-selected-border-color--dark", BindType.Color)]
    public string? TbSelectedBorderColorDark;

    [Bind("tb-width", BindType.PixelsOrPercent)]
    public string? TbWidth;

    [Bind("tb-width--responsive", BindType.PixelsOrPercent)]
    public string? TbWidthResponsive;

    [Bind("thumbnails", BindType.String)]
    public string Thumbnails = "visible";

    private bool includeSharedStyles;

    public string CarouselID { get; private set; }

    public List<CarouselImageComponent> CarouselImages { get; } = [];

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

        // MJML creates the id of the carousel before its classes are registered.
        CarouselID = context.Options.IdGenerator.Next();

        CarouselImages.Clear();
        CarouselImages.AddRange(ChildNodes.OfType<CarouselImageComponent>());

        containerDarkClass = Modifiers.Dark(context, "background-color", ContainerBackgroundColorDark);

        var length = CarouselImages.Count;
        var id = CarouselID;

        if (length > 0)
        {
            if (TbSelectedBorderColorDark != null)
            {
                var selectors = string.Join(',', Enumerable.Range(0, length).Select(i => $".mj-carousel-{id}-radio-{i + 1}:checked {Siblings(length - i - 1)}+ .mj-carousel-content .mj-carousel-{id}-thumbnail-{i + 1}"));

                Modifiers.DarkSelector(context, selectors, "border-color", TbSelectedBorderColorDark);
            }

            Modifiers.DarkSelector(context, $".mj-carousel-{id}-thumbnail:hover", "border-color", TbHoverBorderColorDark);
        }

        // Like MJML, the responsive classes are registered after the dark classes.
        containerResponsiveClass = Modifiers.ResponsivePadding(context, PaddingResponsive, PaddingTopResponsive, PaddingRightResponsive, PaddingBottomResponsive, PaddingLeftResponsive);
        contentResponsiveClass = Modifiers.Responsive(context, [new ModifierDeclaration("text-align", AlignResponsive)]);
        iconsCellResponsiveClass = Modifiers.Responsive(context, [new ModifierDeclaration("width", IconWidthResponsive)]);
        iconImageResponsiveClass = Modifiers.Responsive(context, [new ModifierDeclaration("width", IconWidthResponsive)]);
        thumbnailResponsiveClass = Modifiers.Responsive(context, [new ModifierDeclaration("width", TbWidthResponsive)]);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        RegisterModifierClasses(context);

        // With images, MJML adds the responsive styles before the dark styles.
        if (CarouselImages.Count > 0)
        {
            Modifiers.EmitResponsive(context);
        }

        if (containerDarkClass != null || (CarouselImages.Count > 0 && (TbSelectedBorderColorDark != null || TbHoverBorderColorDark != null)))
        {
            Modifiers.EmitDark(context);
        }

        if (CarouselImages.Count > 0)
        {
            // The styles that do not depend on the carousel are only added once per document.
            includeSharedStyles = !context.GlobalData.ContainsKey((typeof(CarouselSharedStyles), string.Empty));

            context.SetGlobalData(string.Empty, new CarouselSharedStyles());
            context.SetGlobalData($"mj-carousel-{CarouselID}", new Style(HeadStyle));
        }

        renderer.StartConditional("<!--[if !mso]><!-->");
        {
            renderer.StartElement("div")
                .Class("mj-carousel");

            GenerateRadios(renderer);

            renderer.StartElement("div") // Style carousel.div
                .Class("mj-carousel-content")
                .Class($"mj-carousel-{CarouselID}-content")
                .Class(contentResponsiveClass)
                .Style("display", "table")
                .Style("width", "100%")
                .Style("table-layout", "fixed")
                .Style("text-align", Align)
                .Style("font-size", "0px");

            GenerateThumbnails(renderer, context);
            GenerateCarousel(renderer, context);

            renderer.EndElement("div");
            renderer.EndElement("div");
        }
        renderer.EndConditional("<!--<![endif]-->");

        RenderFallback(renderer);
    }

    private void GenerateRadios(IHtmlRenderer renderer)
    {
        for (var i = 0; i < CarouselImages.Count; i++)
        {
            var carouselImage = CarouselImages[i];

            carouselImage.CarouselID = CarouselID;
            carouselImage.CarouselImageIndex = i;
            carouselImage.RenderRadio(renderer);
        }
    }

    private void GenerateThumbnails(IHtmlRenderer renderer, GlobalContext context)
    {
        if (Thumbnails is not "visible" and not "supported")
        {
            return;
        }

        var thumbnailsWidth = GetThumbnailsWidth();

        for (var i = 0; i < CarouselImages.Count; i++)
        {
            var carouselImage = CarouselImages[i];

            carouselImage.CarouselID = CarouselID;
            carouselImage.CarouselImageIndex = i;
            carouselImage.TbBorder = TbBorder;
            carouselImage.TbBorderRadius = TbBorderRadius;
            carouselImage.TbWidth = thumbnailsWidth;
            carouselImage.CarouselTbBorderColorDark = TbBorderColorDark;
            carouselImage.CarouselThumbnailResponsiveClass = thumbnailResponsiveClass;
            carouselImage.CarouselSupportDarkModeImage = SupportDarkModeImage;
            carouselImage.RenderThumbnail(renderer, context, Thumbnails);
        }
    }

    private void GenerateCarousel(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.StartElement("table") // Style carousel.table
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("width", "100%")
            .Attr("role", Role ?? "none")
            .Attr("aria-label", AriaLabel)
            .Attr("aria-roledescription", AriaRoledescription)
            .Class("mj-carousel-main")
            .Style("caption-side", "top")
            .Style("display", "table-caption")
            .Style("table-layout", "fixed")
            .Style("width", "100%");

        renderer.StartElement("tr");

        GenerateControls(renderer, "previous", LeftIcon, LeftIconDark);
        GenerateImages(renderer, context);
        GenerateControls(renderer, "next", RightIcon, RightIconDark);

        renderer.EndElement("tr");
        renderer.EndElement("table");
    }

    private void GenerateControls(IHtmlRenderer renderer, string direction, string icon, string? darkIcon)
    {
        var iconWidth = (int)UnitParser.Parse(IconWidth).Value;

        renderer.StartElement("td") // Style controls.td
            .Class($"mj-carousel-{CarouselID}-icons-cell")
            .Class(iconsCellResponsiveClass)
            .Style("font-size", "0px")
            .Style("display", "none")
            .Style("padding", "0px");

        renderer.StartElement("div") // Style controls.div
            .Class($"mj-carousel-{direction}-icons")
            .Style("display", "none");

        for (var i = 0; i < CarouselImages.Count; i++)
        {
            renderer.StartElement("label")
                .Attr("for", $"mj-carousel-{CarouselID}-radio-{i + 1}")
                .Class($"mj-carousel-{direction}")
                .Class($"mj-carousel-{direction}-{i + 1}");

            if (darkIcon != null)
            {
                renderer.StartElement("picture");
                renderer.StartElement("source", true)
                    .Attr("srcset", darkIcon)
                    .Attr("media", "(prefers-color-scheme: dark)");
            }

            renderer.StartElement("img", true) // Style controls.img
                .Attr("src", icon)
                .Attr("alt", direction)
                .Attr("width", $"{iconWidth}")
                .Class(iconImageResponsiveClass)
                .Style("display", "block")
                .Style("width", IconWidth);

            if (darkIcon != null)
            {
                renderer.EndElement("picture");
            }

            renderer.EndElement("label");
        }

        renderer.EndElement("div");
        renderer.EndElement("td");
    }

    private void GenerateImages(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.StartElement("td") // Style images.td
            .Style("padding", "0px");

        renderer.StartElement("div")
            .Class("mj-carousel-images");

        for (var i = 0; i < CarouselImages.Count; i++)
        {
            var image = CarouselImages[i];

            image.CarouselID = CarouselID;
            image.CarouselImageIndex = i;
            image.CarouselImagesCount = CarouselImages.Count;
            image.CarouselBorderRadius = BorderRadius;
            image.CarouselSupportDarkModeImage = SupportDarkModeImage;
            image.Render(renderer, context);
        }

        renderer.EndElement("div");
        renderer.EndElement("td");
    }

    private void RenderFallback(IHtmlRenderer renderer)
    {
        if (CarouselImages.Count == 0)
        {
            return;
        }

        renderer.StartConditional("<!--[if mso]>");
        {
            CarouselImages[0].RenderFallback(renderer);
        }
        renderer.EndConditional("<![endif]-->");
    }

    private string GetThumbnailsWidth()
    {
        if (!string.IsNullOrEmpty(TbWidth))
        {
            return TbWidth;
        }

        // MJML divides an undefined width, so the result is always the maximum.
        return "110px";
    }

    private void HeadStyle(IHtmlRenderer renderer, GlobalContext context)
    {
        var length = CarouselImages.Count;
        var id = CarouselID;

        if (includeSharedStyles)
        {
            renderer.Content(".mj-carousel {");
            renderer.Content("  -webkit-user-select: none;");
            renderer.Content("  -moz-user-select: none;");
            renderer.Content("  user-select: none;");
            renderer.Content("}");
            renderer.Content(".mj-carousel-thumbnail,");
            renderer.Content(".mj-carousel-next,");
            renderer.Content(".mj-carousel-previous {");
            renderer.Content("  touch-action: manipulation;");
            renderer.Content("}");
            renderer.Content(".mj-carousel-radio,");
            renderer.Content(".mj-carousel-next,");
            renderer.Content(".mj-carousel-previous,");
            renderer.Content(".mj-carousel-image img + div,");
            renderer.Content(".mj-carousel-thumbnail img + div,");
            renderer.Content(".mj-carousel noinput .mj-carousel-arrows,");
            renderer.Content(".mj-carousel noinput .mj-carousel-thumbnails {");
            renderer.Content("  display: none !important;");
            renderer.Content("}");
            renderer.Content(".mj-carousel-previous-icons,");
            renderer.Content(".mj-carousel-next-icons,");
            renderer.Content(".mj-carousel noinput,");
            renderer.Content(".mj-carousel noinput .mj-carousel-image-1 {");
            renderer.Content("  display: block !important;");
            renderer.Content("}");
            renderer.Content("@media screen yahoo {");
            renderer.Content("  .mj-carousel-previous-icons,");
            renderer.Content("  .mj-carousel-next-icons {");
            renderer.Content("    display: none !important;");
            renderer.Content("  }");
            renderer.Content("}");
        }

        renderer.Content($".mj-carousel-{id}-icons-cell {{");
        renderer.Content("  display: table-cell !important;");
        renderer.Content($"  width: {IconWidth} !important;");
        renderer.Content("}");

        WriteSelectors(renderer, length, ",", i => $".mj-carousel-{id}-radio:checked {Siblings(i)}+ .mj-carousel-content .mj-carousel-image");
        renderer.Content("{ display: none !important; }");

        WriteSelectors(renderer, length, ",", i => $".mj-carousel-{id}-radio-{i + 1}:checked {Siblings(length - i - 1)}+ .mj-carousel-content .mj-carousel-image-{i + 1}");
        renderer.Content(",");
        WriteSelectors(renderer, length, ",", i => $".mj-carousel-{id}-radio-{i + 1}:checked {Siblings(length - i - 1)}+ .mj-carousel-content .mj-carousel-next-{((i + (1 % length) + length) % length) + 1}");
        renderer.Content(",");
        WriteSelectors(renderer, length, ",", i => $".mj-carousel-{id}-radio-{i + 1}:checked {Siblings(length - i - 1)}+ .mj-carousel-content .mj-carousel-previous-{((i - (1 % length) + length) % length) + 1}");
        renderer.Content("{ display: block !important; }");

        WriteSelectors(renderer, length, ",", i => $".mj-carousel-{id}-radio-{i + 1}:checked {Siblings(length - i - 1)}+ .mj-carousel-content .mj-carousel-{id}-thumbnail-{i + 1}");
        renderer.Content($"{{ border-color: {TbSelectedBorderColor} !important; }}");

        WriteSelectors(renderer, length, ",", i => $".mj-carousel-{id}-radio-{i + 1}:checked {Siblings(length - i - 1)}+ .mj-carousel-content .mj-carousel-{id}-thumbnail");
        renderer.Content("{ display: inline-block !important; }");

        WriteSelectors(renderer, length, ",", i => $".mj-carousel-{id}-radio-{i + 1}:focus-visible {Siblings(length - i - 1)}+ .mj-carousel-content .mj-carousel-{id}-thumbnail-{i + 1}");
        renderer.Content("{ outline: 5px auto Highlight; outline-color: -webkit-focus-ring-color; }");

        WriteSelectors(renderer, length, ",", i => $".mj-carousel-{id}-thumbnail:hover {Siblings(length - i - 1)}+ .mj-carousel-main .mj-carousel-image");
        renderer.Content("{ display: none !important; }");

        renderer.Content($".mj-carousel-{id}-thumbnail:hover {{ border-color: {TbHoverBorderColor} !important; }}");

        WriteSelectors(renderer, length, ",", i => $".mj-carousel-{id}-thumbnail-{i + 1}:hover {Siblings(length - i - 1)}+ .mj-carousel-main .mj-carousel-image-{i + 1}");
        renderer.Content("{ display: block !important; }");

        renderer.Content("@media only screen and (min-width:0) {");
        WriteSelectors(renderer, length, ",", i => $".mj-carousel-{id}-radio-{i + 1}");
        renderer.Content("{ display: block !important; position: absolute; opacity: 0; height: 0; }");
        renderer.Content("}");

        renderer.Content("@media screen yahoo {");
        renderer.Content($".mj-carousel-{id}-icons-cell {{ display: none !important; }}");

        // MJML repeats the sibling selector without a trailing space here.
        renderer.Content($".mj-carousel-{id}-radio-1:checked {string.Concat(Enumerable.Repeat("+ *", length - 1))}+ .mj-carousel-content .mj-carousel-{id}-thumbnail-1 {{ border-color: transparent; }}");
        renderer.Content("}");
    }

    private static void WriteSelectors(IHtmlRenderer renderer, int length, string separator, Func<int, string> selector)
    {
        for (var i = 0; i < length; i++)
        {
            renderer.Content(i < length - 1 ? selector(i) + separator : selector(i));
        }
    }

    private static string Siblings(int count)
    {
        return string.Concat(Enumerable.Repeat("+ * ", count));
    }

    private sealed record CarouselSharedStyles : GlobalData;
}
