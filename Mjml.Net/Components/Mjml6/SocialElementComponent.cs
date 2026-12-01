using Mjml.Net.Components.Body;

namespace Mjml.Net.Components.Mjml6;

public partial class SocialElementComponent : BodyComponentBase
{
    private string? backgroundDarkClass;
    private string? colorDarkClass;
    private string? darkPictureClass;
    private string? outlookBackgroundClass;
    private string? tdResponsiveClass;
    private string? iconResponsiveClass;
    private string? tdTextResponsiveClass;
    private string? textResponsiveClass;

    private static readonly AllowedParents Parents =
    [
        "mj-social"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override ContentType ContentType => ContentType.Text;

    public override string ComponentName => "mj-social-element";

    [Bind("align", BindType.Align)]
    public string? Align;

    [Bind("align--responsive", BindType.Align)]
    public string? AlignResponsive;

    [Bind("alt")]
    public string Alt = string.Empty;

    [Bind("aria-hidden")]
    public string? AriaHidden;

    [Bind("background-color", BindType.Color)]
    public string? BackgroundColor;

    [Bind("background-color--dark", BindType.Color)]
    public string? BackgroundColorDark;

    [Bind("border")]
    public string Border = "0";

    [Bind("border-radius")]
    public string BorderRadius = "3px";

    [Bind("color", BindType.Color)]
    public string Color = "#000";

    [Bind("color--dark", BindType.Color)]
    public string? ColorDark;

    [Bind("font-family")]
    public string FontFamily = "Ubuntu, sans-serif";

    [Bind("font-size", BindType.PixelsOrRem)]
    public string FontSize = "16px";

    [Bind("font-size--responsive", BindType.PixelsOrRem)]
    public string? FontSizeResponsive;

    [Bind("font-style")]
    public string? FontStyle;

    [Bind("font-weight")]
    public string? FontWeight;

    [Bind("href")]
    public string? Href;

    [Bind("icon-height", BindType.PixelsOrPercent)]
    public string? IconHeight;

    [Bind("icon-height--responsive", BindType.PixelsOrPercent)]
    public string? IconHeightResponsive;

    [Bind("icon-padding", BindType.FourPixelsOrPercent)]
    public string? IconPadding;

    [Bind("icon-padding--responsive", BindType.FourPixelsOrPercent)]
    public string? IconPaddingResponsive;

    [Bind("icon-position", BindType.LeftRight)]
    public string IconPosition = "left";

    [Bind("icon-size", BindType.PixelsOrPercent)]
    public string? IconSize;

    [Bind("icon-size--responsive", BindType.PixelsOrPercent)]
    public string? IconSizeResponsive;

    [Bind("line-height", BindType.PixelsOrPercentOrEmOrRem)]
    public string LineHeight = "150%";

    [Bind("line-height--responsive", BindType.PixelsOrPercentOrEmOrRem)]
    public string? LineHeightResponsive;

    [Bind("name")]
    public string? Name;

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

    [Bind("text-decoration")]
    public string TextDecoration = "none";

    [Bind("support-dark-mode-image", BindType.Outlook)]
    public string? SupportDarkModeImage;

    [Bind("title")]
    public string? Title;

    [Bind("vertical-align", BindType.VerticalAlign)]
    public string? VerticalAlign;

    [BindText]
    public InnerTextOrHtml? Text;

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        var (socialNetwork, href) = GetSocialAttributes();

        backgroundDarkClass = Modifiers.Dark(context, "background-color", BackgroundColorDark);
        colorDarkClass = Modifiers.Dark(context, "color", ColorDark);

        RegisterResponsiveClasses(context);

        if (backgroundDarkClass != null || colorDarkClass != null)
        {
            Modifiers.EmitDark(context);
        }

        Modifiers.EmitResponsive(context);

        if (SrcDark != null && SupportDarkModeImage == "outlook")
        {
            darkPictureClass = Modifiers.OutlookImage(context, SrcDark);

            if (BackgroundColorDark != null)
            {
                outlookBackgroundClass = Modifiers.OutlookBackgroundClass(context);

                Modifiers.OutlookBackground(context, outlookBackgroundClass, BackgroundColorDark);
            }

            Modifiers.EmitOutlookDarkMode(context);
        }

        var hasLink = Href != null;
        var hasText = Text?.IsEmpty() == false;

        renderer.StartElement("tr")
            .Class(CssClass);

        renderer.StartElement("td") // Style td
            .Class(tdResponsiveClass)
            .Style("padding", GetPadding(GetAttribute("padding")))
            .Style("vertical-align", VerticalAlign);

        renderer.StartElement("table")
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", "none")
            .Class(iconResponsiveClass);

        renderer.StartElement("tr");

        if (IconPosition == "left")
        {
            RenderIcon(renderer, socialNetwork, href, hasLink, hasText);
            RenderText(renderer, href, hasLink, hasText);
        }
        else
        {
            RenderText(renderer, href, hasLink, hasText);
            RenderIcon(renderer, socialNetwork, href, hasLink, hasText);
        }

        renderer.EndElement("tr");
        renderer.EndElement("table");
        renderer.EndElement("td");
        renderer.EndElement("tr");
    }

    private void RenderIcon(IHtmlRenderer renderer, SocialNetwork socialNetwork, string? href, bool hasLink, bool hasText)
    {
        // The icon is decorative when there is a text.
        var ariaHidden = hasText && AriaHidden != "false";

        renderer.StartElement("td") // Style icon
            .Class(backgroundDarkClass)
            .Style("padding", IconPadding)
            .Style("font-size", "0")
            .Style("height", IconHeight ?? IconSize)
            .Style("background", socialNetwork.BackgroundUrl)
            .Style("border-radius", BorderRadius);

        if (darkPictureClass != null)
        {
            // Outlook.com shows the dark icon as background of the wrapper.
            renderer.StartElement("div")
                .Class("mj-dark-image-bg")
                .Class(outlookBackgroundClass)
                .Class(backgroundDarkClass)
                .Style("background-color", socialNetwork.BackgroundUrl ?? "#f7f7f7")
                .Style("mso-margin-top-alt", "0")
                .Style("mso-margin-bottom-alt", "0");

            renderer.StartElement("div")
                .Class("mj-dark-image")
                .Class(darkPictureClass)
                .Style("margin", "auto")
                .Style("text-align", "center")
                .Style("width", "100%")
                .Style("height", "auto")
                .Style("mso-margin-top-alt", "0")
                .Style("mso-margin-bottom-alt", "0");

            if (hasLink)
            {
                renderer.StartElement("a")
                    .Attr("href", href)
                    .Attr("rel", Rel)
                    .Attr("target", Target);
            }

            RenderPicture(renderer, socialNetwork, ariaHidden && !hasLink);

            if (hasLink)
            {
                renderer.EndElement("a");
            }

            renderer.EndElement("div");
            renderer.EndElement("div");
            renderer.EndElement("td");
            return;
        }

        if (hasLink)
        {
            renderer.StartElement("a")
                .Attr("href", href)
                .Attr("rel", Rel)
                .Attr("target", Target)
                .Attr("aria-hidden", ariaHidden ? "true" : null)
                .Attr("tabindex", ariaHidden ? "-1" : null);
        }

        RenderPicture(renderer, socialNetwork, ariaHidden && !hasLink);

        if (hasLink)
        {
            renderer.EndElement("a");
        }

        renderer.EndElement("td");
    }

    private void RenderPicture(IHtmlRenderer renderer, SocialNetwork socialNetwork, bool ariaHidden)
    {
        if (SrcDark != null)
        {
            renderer.StartElement("picture");
            renderer.StartElement("source", true)
                .Attr("srcset", SrcDark)
                .Attr("media", "(prefers-color-scheme: dark)");
        }

        renderer.StartElement("img", true) // Style img
            .Attr("alt", Alt)
            .Attr("title", Title)
            .Attr("src", socialNetwork.ImageUrl)
            .Attr("width", $"{(int)UnitParser.Parse(IconSize).Value}")
            .Attr("sizes", Sizes)
            .Attr("srcset", Srcset)
            .Attr("aria-hidden", ariaHidden ? "true" : null)
            .Style("border", Border)
            .Style("border-radius", BorderRadius)
            .Style("display", "block");

        if (SrcDark != null)
        {
            renderer.EndElement("picture");
        }
    }

    private void RenderText(IHtmlRenderer renderer, string? href, bool hasLink, bool hasText)
    {
        if (!hasText)
        {
            return;
        }

        renderer.StartElement("td") // Style tdText
            .Class(tdTextResponsiveClass)
            .Style("padding-left", GetAttribute("text-spacing"))
            .Style("text-align", Align);

        var textElement = hasLink
            ? renderer.StartElement("a") // Style text
                .Attr("href", href)
                .Attr("rel", Rel)
                .Attr("target", Target)
            : renderer.StartElement("span"); // Style text

        textElement.Class(colorDarkClass)
            .Class(textResponsiveClass)
            .Style("color", Color)
            .Style("font-size", FontSize)
            .Style("font-weight", FontWeight)
            .Style("font-style", FontStyle)
            .Style("font-family", FontFamily)
            .Style("line-height", LineHeight)
            .Style("mso-line-height-alt", "120%")
            .Style("text-decoration", TextDecoration);

        renderer.Content(Text);

        renderer.EndElement(hasLink ? "a" : "span");
        renderer.EndElement("td");
    }

    private void RegisterResponsiveClasses(GlobalContext context)
    {
        tdResponsiveClass = Modifiers.Responsive(context, [new ModifierDeclaration("padding", GetPadding(GetAttribute("padding--responsive")))]);

        // Without its own height, the icon is as high as it is wide.
        iconResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("padding", IconPaddingResponsive, [" td"]),
            new ModifierDeclaration("height", IconHeightResponsive ?? IconSizeResponsive, [string.Empty, " td"]),
            new ModifierDeclaration("width", IconSizeResponsive, [" img"])
        ]);

        tdTextResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("padding-left", GetAttribute("text-spacing--responsive")),
            new ModifierDeclaration("text-align", AlignResponsive)
        ]);

        textResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("font-size", FontSizeResponsive),
            new ModifierDeclaration("line-height", LineHeightResponsive)
        ]);
    }

    private string? GetPadding(string? padding)
    {
        // The gutter of the social element is not added at the outer edges.
        if (string.IsNullOrWhiteSpace(padding) || Parent is not Component parent)
        {
            return padding;
        }

        var siblings = parent.ChildNodes;
        var first = siblings.Count > 0 && ReferenceEquals(siblings[0], this);
        var last = siblings.Count > 0 && ReferenceEquals(siblings[^1], this);

        if (!first && !last)
        {
            return padding;
        }

        var parts = padding.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var top = parts[0];
        var right = parts.Length > 1 ? parts[1] : top;
        var bottom = parts.Length > 2 ? parts[2] : top;
        var left = parts.Length > 3 ? parts[3] : right;

        var vertical = GetAttribute("mode") == "vertical";
        var horizontal = GetAttribute("mode") == "horizontal";

        return string.Join(' ',
            vertical && first ? "0" : top,
            horizontal && last ? "0" : right,
            vertical && last ? "0" : bottom,
            horizontal && first ? "0" : left);
    }

    private (SocialNetwork Network, string? Href) GetSocialAttributes()
    {
        var socialNetwork = SocialNetwork.Default;

        if (Name != null && SocialNetwork.Defaults.TryGetValue(Name, out var network))
        {
            socialNetwork = network;
        }

        var href = Href;

        if (href != null && socialNetwork.ShareUrl != null)
        {
            href = socialNetwork.ShareUrl.Replace("[[URL]]", href, StringComparison.Ordinal);
        }

        if (BackgroundColor != null)
        {
            socialNetwork = socialNetwork with { BackgroundUrl = BackgroundColor };
        }

        if (Src != null)
        {
            socialNetwork = socialNetwork with { ImageUrl = Src };
        }

        return (socialNetwork, href);
    }
}
