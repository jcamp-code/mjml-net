using System.Globalization;
using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;

namespace Mjml.Net.Components.Mjml6;

public partial class TableComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;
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

    [Bind("font-size", BindType.Pixels)]
    public string FontSize = "16px";

    [Bind("font-weight", BindType.String)]
    public string? FontWeight;

    [Bind("line-height", BindType.PixelsOrPercentOrNone)]
    public string LineHeight = "150%";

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

    [Bind("width", BindType.PixelsOrPercentOrAuto)]
    public string Width = "100%";

    public IHtmlClassRenderer RenderContainerClasses(IHtmlClassRenderer element, GlobalContext context)
    {
        RegisterModifierClasses(context);

        return element.Class(CssClass).Class(containerDarkClass);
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

        Modifiers.EmitDark(context);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        RegisterModifierClasses(context);

        var isAutoWidth = Width == "auto";

        renderer.StartElement("table") // Style table
            .Attr("cellpadding", CellPadding)
            .Attr("cellspacing", CellSpacing)
            .Attr("aria-label", AriaLabel)
            .Attr("aria-roledescription", AriaRoledescription)
            .Attr("role", Role)
            .Attr("width", isAutoWidth ? null : GetWidth())
            .Attr("border", "0")
            .Class(tableDarkClass)
            .Style("color", Color)
            .Style("font-family", FontFamily)
            .Style("font-size", FontSize)
            .Style("line-height", LineHeight)
            .Style("mso-line-height-alt", "120%")
            .StyleIf("table-layout", TableLayout != "auto", TableLayout)
            .StyleIf("width", !isAutoWidth, Width)
            .Style("border", Border)
            .StyleIf("border-collapse", HasCellSpacing(), "separate");

        RenderRaw(renderer);

        renderer.EndElement("table");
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
