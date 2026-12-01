using System.Globalization;
using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;

namespace Mjml.Net.Components.Mjml6;

public partial class TableComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;
    private string? containerResponsiveClass;
    private string? tableResponsiveClass;
    private string? tableDarkClass;

    private static readonly AllowedParents Parents =
    [
        "mj-column",
        "mj-hero"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override ContentType ContentType => ContentType.Raw;

    public override string ComponentName => "mj-table";

    [Bind("align", BindType.Align)]
    public string Align = "left";

    [Bind("align--responsive", BindType.Align)]
    public string? AlignResponsive;

    [Bind("aria-label")]
    public string? AriaLabel;

    [Bind("aria-roledescription")]
    public string? AriaRoledescription;

    [Bind("border", BindType.String)]
    public string Border = "none";

    [Bind("border-color--dark", BindType.Color)]
    public string? BorderColorDark;

    [Bind("cellpadding", BindType.IntegerOrPixels)]
    public string CellPadding = "0";

    [Bind("cellspacing", BindType.IntegerOrPixels)]
    public string CellSpacing = "0";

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

    [Bind("font-family", BindType.String)]
    public string FontFamily = "Ubuntu, sans-serif";

    [Bind("font-size", BindType.PixelsOrRem)]
    public string FontSize = "16px";

    [Bind("font-size--responsive", BindType.PixelsOrRem)]
    public string? FontSizeResponsive;

    [Bind("font-weight", BindType.String)]
    public string? FontWeight;

    [Bind("line-height", BindType.PixelsOrPercentOrEmOrRem)]
    public string LineHeight = "150%";

    [Bind("layout--responsive", BindType.StackScroll)]
    public string? LayoutResponsive;

    [Bind("line-height--responsive", BindType.PixelsOrPercentOrEmOrRem)]
    public string? LineHeightResponsive;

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

    [Bind("role", BindType.String)]
    public string? Role;

    [Bind("table-layout", BindType.String)]
    public string? TableLayout;

    [Bind("vertical-align", BindType.VerticalAlign)]
    public string? VerticalAlign;

    [Bind("width--responsive", BindType.PixelsOrPercent)]
    public string? WidthResponsive;

    [Bind("width", BindType.PixelsOrPercentOrAuto)]
    public string Width = "100%";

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
        tableDarkClass = Modifiers.Dark(context,
        [
            new ModifierDeclaration("border-color", BorderColorDark),
            new ModifierDeclaration("color", ColorDark)
        ]);

        // Like MJML, the responsive classes are registered after the dark classes.
        containerResponsiveClass = Modifiers.ResponsivePadding(context, PaddingResponsive, PaddingTopResponsive, PaddingRightResponsive, PaddingBottomResponsive, PaddingLeftResponsive);
        tableResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("font-size", FontSizeResponsive),
            new ModifierDeclaration("line-height", LineHeightResponsive),
            new ModifierDeclaration("width", WidthResponsive),
            new ModifierDeclaration("margin", AlignResponsive switch { null => null, "left" => "0 auto 0 0", "right" => "0 0 0 auto", _ => "0 auto" })
        ]);

        Modifiers.EmitDark(context);
        Modifiers.EmitResponsive(context);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        RegisterModifierClasses(context);

        var isAutoWidth = Width == "auto";
        var isStack = LayoutResponsive == "stack";
        var isScroll = LayoutResponsive == "scroll";

        // Like MJML 6, any table adds the layout styles to the head, when one of the tables uses them.
        var modifiers = Modifiers.Get(context);

        modifiers.HasScrollTable |= isScroll;
        modifiers.HasStackTable |= isStack;

        context.SetGlobalData("mj-scroll-table", new DeferredHeadRaw(RenderScrollStyle), true);
        context.SetGlobalData("mj-stack-table", new DeferredHeadRaw(RenderStackStyle), true);

        if (isScroll)
        {
            renderer.StartElement("table")
                .Attr("border", "0")
                .Attr("cellpadding", "0")
                .Attr("cellspacing", "0")
                .Attr("role", "none")
                .Attr("width", "100%")
                .Class("mj-scroll-table-outer");

            renderer.StartElement("tr");
            renderer.StartElement("td");
            renderer.StartElement("div")
                .Attr("tabindex", "0")
                .Class("mj-scroll-table-inner");
        }

        renderer.StartElement("table") // Style table
            .Attr("cellpadding", CellPadding)
            .Attr("cellspacing", CellSpacing)
            .Attr("aria-label", AriaLabel)
            .Attr("aria-roledescription", AriaRoledescription)
            .Attr("role", Role)
            .Attr("width", isAutoWidth ? null : GetWidth())
            .Attr("border", "0")
            .Class(tableDarkClass)
            .Class(tableResponsiveClass)
            .Class(isStack ? "mj-stack-table" : null)
            .Style("color", Color)
            .Style("font-family", FontFamily)
            .Style("font-size", FontSize)
            .Style("line-height", LineHeight)
            .Style("mso-line-height-alt", "120%")
            .StyleIf("table-layout", TableLayout != "auto", TableLayout)
            .StyleIf("width", !isAutoWidth, Width)
            .Style("border", Border)
            .StyleIf("border-collapse", HasCellSpacing(), "separate");

        if (isStack)
        {
            renderer.Plain(TableLabels.Inject(GetRawText()));
        }
        else
        {
            RenderRaw(renderer);
        }

        renderer.EndElement("table");

        if (isScroll)
        {
            renderer.EndElement("div");
            renderer.EndElement("td");
            renderer.EndElement("tr");
            renderer.EndElement("table");
        }
    }

    private static void RenderScrollStyle(IHtmlRenderer renderer, GlobalContext context)
    {
        if (Modifiers.Find(context)?.HasScrollTable != true)
        {
            return;
        }

        renderer.Content("<style>");
        renderer.Content(".mj-scroll-table-outer { table-layout: fixed; }");
        renderer.Content(".mj-scroll-table-inner { overflow: auto; }");
        renderer.Content(".mj-scroll-table-inner table { margin: 0; border: none; word-break: keep-all; }");
        renderer.Content("</style>");
    }

    private static void RenderStackStyle(IHtmlRenderer renderer, GlobalContext context)
    {
        if (Modifiers.Find(context)?.HasStackTable != true)
        {
            return;
        }

        renderer.Content("<style id=\"mj-stack-table\">");
        renderer.Content("@media screen and (max-width: 479px) {");
        renderer.Content("  .mj-stack-table :is(caption + tbody, tbody:first-child, thead) > tr:first-child,");
        renderer.Content("  .mj-stack-table:is(table) tbody th { border: none; clip: rect(0 0 0 0); height: 1px; margin: -1px; overflow: hidden; padding: 0; position: absolute; width: 1px; }");
        renderer.Content("  .mj-stack-table:is(table) tr:not(:last-child) { display: block; }");
        renderer.Content("  .mj-stack-table:is(table) td { display: block; text-align: right; }");
        renderer.Content("  .mj-stack-table:is(table) td:before { content: attr(data-label); float: left; font-weight: bold; }");
        renderer.Content("}");
        renderer.Content("</style>");
    }

    private string GetWidth()
    {
        var (widthValue, widthUnit) = UnitParser.Parse(Width);

        // Like parseInt in JavaScript.
        return widthUnit == Unit.Percent ? Width : Math.Truncate(widthValue).ToInvariantString();
    }

    private bool HasCellSpacing()
    {
        if (CellSpacing == "0")
        {
            return false;
        }

        // Like MJML, ignore everything but digits and the decimal separator.
        var digits = new string(CellSpacing.Where(c => char.IsAsciiDigit(c) || c == '.').ToArray());

        return double.TryParse(digits, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value) && value > 0;
    }
}
