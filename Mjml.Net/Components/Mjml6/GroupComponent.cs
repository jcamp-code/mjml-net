using Mjml.Net.Components.Body;
using Mjml.Net.Helpers;

#pragma warning disable IDE0059 // Unnecessary assignment of a value

namespace Mjml.Net.Components.Mjml6;

public partial class GroupComponent : BodyComponentBase
{
    private static readonly AllowedParents Parents =
    [
        "mj-section"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-group";

    [Bind("aria-label")]
    public string? AriaLabel;

    [Bind("aria-roledescription")]
    public string? AriaRoledescription;

    [Bind("background-color", BindType.Color)]
    public string? BackgroundColor;

    [Bind("background-color--dark", BindType.Color)]
    public string? BackgroundColorDark;

    [Bind("direction", BindType.Direction)]
    public string? Direction;

    [Bind("role")]
    public string? Role;

    [Bind("direction--responsive", BindType.Direction)]
    public string? DirectionResponsive;

    [Bind("vertical-align", BindType.VerticalAlign)]
    public string? VerticalAlign;

    [Bind("width--responsive", BindType.PixelsOrPercent)]
    public string? WidthResponsive;

    [Bind("width", BindType.PixelsOrPercent)]
    public string? Width;

    public (double Value, Unit Unit, string WidthString, double InnerWidth) CurrentWidth;

    public override void Measure(GlobalContext context, double parentWidth, int numSiblings, int numNonRawSiblings)
    {
        var widthValue = 0d;
        var widthUnit = Unit.Pixels;
        var widthString = string.Empty;

        if (Width != null)
        {
            (widthValue, widthUnit) = UnitParser.Parse(Width);

            widthString = Width;
        }
        else
        {
            widthValue = 100d / Math.Max(1, numNonRawSiblings);
            widthUnit = Unit.Percent;
            widthString = FormattableString.Invariant($"{widthValue}%");
        }

        if (widthUnit != Unit.Pixels)
        {
            ActualWidth = parentWidth * widthValue / 100;
        }
        else
        {
            ActualWidth = widthValue;
        }

        CurrentWidth = (widthValue, widthUnit, widthString, ActualWidth);

        MeasureChildren(context, ActualWidth);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        var darkClass = Modifiers.Dark(context, "background-color", BackgroundColorDark);

        var responsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("direction", DirectionResponsive),
            new ModifierDeclaration("width", WidthResponsive)
        ]);

        if (darkClass != null)
        {
            Modifiers.EmitDark(context);
        }

        Modifiers.EmitResponsive(context);

        renderer.StartElement("div") // Style div
            .Attr("role", Role)
            .Attr("aria-label", AriaLabel)
            .Attr("aria-roledescription", AriaRoledescription)
            .Class(GetColumnClass(context))
            .Class(CssClass)
            .Class(darkClass)
            .Class(responsiveClass)
            .Style("font-size", "0")
            .Style("line-height", "0")
            .Style("display", "inline-block")
            .Style("width", "100%")
            .Style("direction", Direction)
            .Style("vertical-align", VerticalAlign)
            .Style("background-color", BackgroundColor);

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.StartElement("table")
                .Attr("bgcolor", BackgroundColor == "none" ? null : BackgroundColor)
                .Attr("border", "0")
                .Attr("cellpadding", "0")
                .Attr("cellspacing", "0")
                .Attr("role", "none");

            renderer.StartElement("tr");
        }
        renderer.EndConditional("<![endif]-->");

        foreach (var child in ChildNodes)
        {
            if (child.Raw)
            {
                child.Render(renderer, context);
            }
            else
            {
                renderer.StartConditional("<!--[if mso]>");
                {
                    renderer.StartElement("td")
                        .Style("align", child.GetAttribute("align"))
                        .Style("vertical-align", child.GetAttribute("vertical-align"))
                        .Style("width", $"{(child is ColumnComponent column ? column.GetOutlookWidth() : child.ActualWidth)}px");
                }
                renderer.EndConditional("<![endif]-->");

                child.Render(renderer, context);

                renderer.StartConditional("<!--[if mso]>");
                {
                    renderer.EndElement("td");
                }
                renderer.EndConditional("<![endif]-->");
            }
        }

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.EndElement("tr");
            renderer.EndElement("table");
        }
        renderer.EndConditional("<![endif]-->");

        renderer.EndElement("div");
    }

    private string GetColumnClass(GlobalContext context)
    {
        string className;

        var widthValue = (int)CurrentWidth.Value;

        if (CurrentWidth.Unit == Unit.Percent)
        {
            className = FormattableString.Invariant($"mj-column-per-{widthValue}");
        }
        else
        {
            className = FormattableString.Invariant($"mj-column-px-{widthValue}");
        }

        context.SetGlobalData(className, MediaQuery.Width(className, CurrentWidth.WidthString, MjmlVersion.Mjml6));

        return className;
    }

    public override void AddInheritingAttributes(Action<string, string?> add)
    {
        add("mobile-width", "mobile-width");
    }
}
