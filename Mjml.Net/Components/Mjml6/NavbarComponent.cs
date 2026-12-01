using Mjml.Net.Components.Body;
using Mjml.Net.Helpers;

namespace Mjml.Net.Components.Mjml6;

public partial class NavbarComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;
    private string? icoColorDarkClass;
    private string? containerResponsiveClass;
    private string? inlineLinksResponsiveClass;

    private static readonly Style StackStyle = new Style(RenderStackStyle);

    private static readonly AllowedParents Parents =
    [
        "mj-column",
        "mj-hero"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-navbar";

    [Bind("align", BindType.Align)]
    public string Align = "center";

    [Bind("align--responsive", BindType.Align)]
    public string? AlignResponsive;

    [Bind("aria-label")]
    public string? AriaLabel;

    [Bind("aria-roledescription")]
    public string? AriaRoledescription;

    [Bind("container-background-color", BindType.Color)]
    public string? ContainerBackgroundColor;

    [Bind("container-background-color--dark", BindType.Color)]
    public string? ContainerBackgroundColorDark;

    [Bind("container-border-radius")]
    public string? ContainerBorderRadius;

    [Bind("base-url", BindType.String)]
    public string? BaseUrl;

    [Bind("hamburger", BindType.String)]
    public string? Hamburger;

    [Bind("ico-align", BindType.Align)]
    public string IcoAlign = "center";

    [Bind("ico-close", BindType.String)]
    public string IcoClose = "&#8855;";

    [Bind("ico-color--dark", BindType.Color)]
    public string? IcoColorDark;

    [Bind("ico-color", BindType.Color)]
    public string IcoColor = "#000000";

    [Bind("ico-font-family", BindType.String)]
    public string IcoFontFamily = "Ubuntu, sans-serif";

    [Bind("ico-font-size", BindType.PixelsOrPercent)]
    public string IcoFontSize = "30px";

    [Bind("ico-line-height", BindType.PixelsOrPercentOrNone)]
    public string IcoLineHeight = "30px";

    [Bind("ico-open", BindType.String)]
    public string IcoOpen = "&#9776;";

    [Bind("ico-padding", BindType.FourPixelsOrPercent)]
    public string IcoPadding = "10px";

    [Bind("ico-padding-bottom", BindType.PixelsOrPercent)]
    public string? IcoPaddingBottom;

    [Bind("ico-padding-left", BindType.PixelsOrPercent)]
    public string? IcoPaddingLeft;

    [Bind("ico-padding-right", BindType.PixelsOrPercent)]
    public string? IcoPaddingRight;

    [Bind("ico-padding-top", BindType.PixelsOrPercent)]
    public string? IcoPaddingTop;

    [Bind("ico-text-decoration", BindType.String)]
    public string? IcoTextDecoration;

    [Bind("ico-text-transform", BindType.String)]
    public string IcoTextTransform = "uppercase";

    [Bind("layout--responsive", BindType.Stack)]
    public string? LayoutResponsive;

    [Bind("role")]
    public string? Role;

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
        icoColorDarkClass = Modifiers.Dark(context, "color", IcoColorDark);

        // Like MJML, the responsive classes are registered after the dark classes.
        containerResponsiveClass = Modifiers.ResponsivePadding(context, PaddingResponsive, PaddingTopResponsive, PaddingRightResponsive, PaddingBottomResponsive, PaddingLeftResponsive);
        inlineLinksResponsiveClass = Modifiers.Responsive(context, [new ModifierDeclaration("text-align", AlignResponsive)]);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        RegisterModifierClasses(context);

        var hasHamburger = Hamburger == "hamburger";

        if (hasHamburger)
        {
            // MJML 6 only adds the styles when they are needed.
            context.SetGlobalData(ComponentName, new Style(HeadStyle));
        }

        string? stackClass = null;

        if (LayoutResponsive == "stack")
        {
            // One style stacks the links of all stacked navbars.
            stackClass = $"mj-inline-links-{++Modifiers.Get(context).NavbarStackCount}";

            context.SetGlobalData("mj-navbar-stack", StackStyle);
        }

        if (hasHamburger)
        {
            RenderHamburger(renderer, context);
        }

        Modifiers.EmitDark(context);
        Modifiers.EmitResponsive(context);

        renderer.StartElement("div")
            .Attr("role", Role)
            .Attr("aria-label", AriaLabel)
            .Attr("aria-roledescription", AriaRoledescription)
            .Class("mj-inline-links")
            .Class(stackClass)
            .Class(inlineLinksResponsiveClass)
            .Style("text-align", Align)
            .Style("width", "100%");

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.StartElement("table")
                .Attr("role", "none")
                .Attr("border", "0")
                .Attr("cellpadding", "0")
                .Attr("cellspacing", "0")
                .Attr("align", Align);
            renderer.StartElement("tr");
        }
        renderer.EndConditional("<![endif]-->");

        foreach (var child in ChildNodes)
        {
            child.Render(renderer, context);
        }

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.EndElement("tr");
            renderer.EndElement("table");
        }
        renderer.EndConditional("<![endif]-->");

        renderer.EndElement("div");
    }

    private void RenderHamburger(IHtmlRenderer renderer, GlobalContext context)
    {
        var key = context.Options.IdGenerator.Next();

        renderer.StartConditional("<!--[if !mso]><!-->");
        {
            renderer.StartElement("input", true)
                .Attr("id", key)
                .Attr("type", "checkbox")
                .Class("mj-menu-checkbox")
                .Style("display", "none")
                .Style("max-height", "0")
                .Style("visibility", "hidden");
        }
        renderer.EndConditional("<!--<![endif]-->");

        renderer.StartElement("div") // Style trigger
            .Class("mj-menu-trigger")
            .Style("display", "none")
            .Style("font-size", "0px")
            .Style("max-height", "0px")
            .Style("max-width", "0px")
            .Style("overflow", "hidden");

        renderer.StartElement("label") // Style label
            .Attr("for", key)
            .Attr("align", IcoAlign)
            .Class("mj-menu-label")
            .Class(icoColorDarkClass)
            .Style("display", "block")
            .Style("cursor", "pointer")
            .Style("user-select", "none")
            .Style("color", IcoColor)
            .Style("font-size", GetIcoAttribute("ico-font-size", "font-size", IcoFontSize))
            .Style("font-family", GetIcoAttribute("ico-font-family", "font-family", IcoFontFamily))
            .Style("text-transform", IcoTextTransform)
            .Style("text-decoration", IcoTextDecoration)
            .Style("line-height", GetIcoAttribute("ico-line-height", "line-height", IcoLineHeight))
            .Style("padding", IcoPadding)
            .Style("padding-top", IcoPaddingTop)
            .Style("padding-right", IcoPaddingRight)
            .Style("padding-bottom", IcoPaddingBottom)
            .Style("padding-left", IcoPaddingLeft);

        renderer.StartElement("span") // Style icoOpen
            .Class("mj-menu-icon-open");

        renderer.Content(IcoOpen);

        renderer.EndElement("span");

        renderer.StartElement("span") // Style icoClose
            .Class("mj-menu-icon-close")
            .Style("display", "none");

        renderer.Content(IcoClose);

        renderer.EndElement("span");

        renderer.EndElement("label");
        renderer.EndElement("div");
    }

    private string? GetIcoAttribute(string icoName, string fallbackName, string icoValue)
    {
        // Without an explicit value, the label uses the font of the navbar, which can come from mj-all.
        if (Binder.IsExplicitAttribute(icoName))
        {
            return icoValue;
        }

        return GetAttribute(fallbackName) ?? icoValue;
    }

    private static void RenderStackStyle(IHtmlRenderer renderer, GlobalContext context)
    {
        var count = Modifiers.Find(context)?.NavbarStackCount ?? 0;

        renderer.Content($"@media only screen and (max-width:{BindingHelper.MakeLowerEndpoint(context.Breakpoint)}) {{");

        for (var i = 1; i <= count; i++)
        {
            renderer.Content(i < count ? $"  .mj-inline-links-{i} .mj-link," : $"  .mj-inline-links-{i} .mj-link {{ display: block !important }}");
        }

        renderer.Content("}");
    }

    private static void HeadStyle(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.Content("noinput.mj-menu-checkbox { display:block!important; max-height:none!important; visibility:visible!important; }");
        renderer.Content($"@media only screen and (max-width:{BindingHelper.MakeLowerEndpoint(context.Breakpoint)}) {{");
        renderer.Content("  .mj-menu-checkbox[type=\"checkbox\"] { display: block !important; max-height: auto !important; visibility: visible !important; position: absolute; opacity: 0; pointer-events: none; }");
        renderer.Content("  .mj-menu-checkbox[type=\"checkbox\"] ~ .mj-inline-links,");
        renderer.Content("  .mj-menu-checkbox[type=\"checkbox\"]:checked ~ .mj-menu-trigger .mj-menu-icon-open { display:none!important; }");
        renderer.Content("  .mj-menu-checkbox[type=\"checkbox\"] ~ .mj-inline-links > a,");
        renderer.Content("  .mj-menu-checkbox[type=\"checkbox\"]:checked ~ .mj-menu-trigger .mj-menu-icon-close { display:block!important; }");
        renderer.Content("  .mj-menu-checkbox[type=\"checkbox\"]:checked ~ .mj-inline-links,");
        renderer.Content("  .mj-menu-checkbox[type=\"checkbox\"] ~ .mj-menu-trigger { display:block!important; max-width:none!important; max-height:none!important; font-size:inherit!important; }");
        renderer.Content("  .mj-menu-checkbox[type=\"checkbox\"]:focus-visible~.mj-menu-trigger {");
        renderer.Content("  outline: 5px auto Highlight;");
        renderer.Content("  outline-color: -webkit-focus-ring-color;");
        renderer.Content("}");
        renderer.Content("}");
    }

    public override void AddInheritingAttributes(Action<string, string?> add)
    {
        add("navbar-base-url", BaseUrl);
    }
}
