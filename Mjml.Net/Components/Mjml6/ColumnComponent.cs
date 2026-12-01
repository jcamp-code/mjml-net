using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;
using Mjml.Net.Helpers;

#pragma warning disable IDE0059 // Unnecessary assignment of a value

namespace Mjml.Net.Components.Mjml6;

public partial class ColumnComponent : BodyComponentBase
{
    private static readonly AllowedParents Parents =
    [
        "mj-group",
        "mj-section"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-column";

    [Bind("aria-label")]
    public string? AriaLabel;

    [Bind("aria-roledescription")]
    public string? AriaRoledescription;

    [Bind("background-color", BindType.Color)]
    public string? BackgroundColor;

    [Bind("background-color--dark", BindType.Color)]
    public string? BackgroundColorDark;

    [Bind("border")]
    public string? Border;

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

    [Bind("direction", BindType.Direction)]
    public string? Direction;

    [Bind("direction--responsive", BindType.Direction)]
    public string? DirectionResponsive;

    [Bind("inner-background-color", BindType.Color)]
    public string? InnerBackgroundColor;

    [Bind("inner-background-color--dark", BindType.Color)]
    public string? InnerBackgroundColorDark;

    [Bind("inner-border")]
    public string? InnerBorder;

    [Bind("inner-border-color--dark", BindType.Color)]
    public string? InnerBorderColorDark;

    [Bind("inner-border-bottom-color--dark", BindType.Color)]
    public string? InnerBorderBottomColorDark;

    [Bind("inner-border-left-color--dark", BindType.Color)]
    public string? InnerBorderLeftColorDark;

    [Bind("inner-border-right-color--dark", BindType.Color)]
    public string? InnerBorderRightColorDark;

    [Bind("inner-border-top-color--dark", BindType.Color)]
    public string? InnerBorderTopColorDark;

    [Bind("inner-border-bottom")]
    public string? InnerBorderBottom;

    [Bind("inner-border-left")]
    public string? InnerBorderLeft;

    [Bind("inner-border-radius")]
    public string? InnerBorderRadius;

    [Bind("inner-border-right")]
    public string? InnerBorderRight;

    [Bind("inner-border-top")]
    public string? InnerBorderTop;

    [Bind("mobile-width")]
    public string? MobileWidth;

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

    [Bind("width--responsive", BindType.PixelsOrPercent)]
    public string? WidthResponsive;

    [Bind("width", BindType.PixelsOrPercent)]
    public string? Width;

    public (double Value, Unit Unit, string WidthString, double InnerWidth) CurrentWidth;

    private double containerWidth;
    private string? outerDarkClass;
    private string? innerDarkClass;
    private string? gutterResponsiveClass;
    private int nonRawSiblings;

    public override void Measure(GlobalContext context, double parentWidth, int numSiblings, int numNonRawSiblings)
    {
        containerWidth = parentWidth;
        nonRawSiblings = numNonRawSiblings;

        var widthValue = 0d;
        var widthUnit = Unit.Pixels;
        var widthString = string.Empty;

        if (Width != null)
        {
            (widthValue, widthUnit) = UnitParser.Parse(Width, Unit.Pixels);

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

        var allPaddings =
            UnitParser.Parse(PaddingLeft).Value +
            UnitParser.Parse(PaddingRight).Value +
            UnitParser.Parse(BorderLeft).Value +
            UnitParser.Parse(BorderRight).Value +
            UnitParser.Parse(InnerBorderLeft).Value +
            UnitParser.Parse(InnerBorderRight).Value;

        var innerWidth = ActualWidth - (int)allPaddings;

        CurrentWidth = (widthValue, widthUnit, widthString, ActualWidth - allPaddings);

        MeasureChildren(context, innerWidth);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        var columnClass = GetColumnClass(context);

        // Like MJML, the responsive classes are registered after the class of the column and before the dark classes.
        var divResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("direction", DirectionResponsive),
            new ModifierDeclaration("width", WidthResponsive)
        ]);

        gutterResponsiveClass = Modifiers.ResponsivePadding(context, PaddingResponsive, PaddingTopResponsive, PaddingRightResponsive, PaddingBottomResponsive, PaddingLeftResponsive);

        renderer.StartElement("div") // Style div
            .Class(columnClass)
            .Class(HasColumnGutter() ? GetDesktopGutterClassName() : null)
            .Class(CssClass)
            .Class(divResponsiveClass)
            .Style("font-size", "0px")
            .Style("text-align", "left")
            .Style("direction", Direction)
            .Style("display", "inline-block")
            .Style("vertical-align", VerticalAlign)
            .Style("width", GetWidth()) // Overriden by mj-column-per-*
            .Style("padding", GetMobileGutterPadding());

        // Like MJML, the dark classes are registered after the responsive classes and before the children.
        RegisterDarkClasses(context);

        if (HasGutter())
        {
            RenderGutter(renderer, context);
        }
        else
        {
            RenderColumn(renderer, context);
        }

        renderer.EndElement("div");
    }

    private void RegisterDarkClasses(GlobalContext context)
    {
        // The outer classes go to the gutter or to the column without gutter, the inner ones to the column with gutter.
        outerDarkClass = Modifiers.Dark(context,
        [
            new ModifierDeclaration("background-color", BackgroundColorDark),
            new ModifierDeclaration("border-color", BorderColorDark),
            new ModifierDeclaration("border-top-color", SectionComponent.SideColor(BorderTopColorDark, BorderColorDark)),
            new ModifierDeclaration("border-bottom-color", SectionComponent.SideColor(BorderBottomColorDark, BorderColorDark)),
            new ModifierDeclaration("border-left-color", SectionComponent.SideColor(BorderLeftColorDark, BorderColorDark)),
            new ModifierDeclaration("border-right-color", SectionComponent.SideColor(BorderRightColorDark, BorderColorDark))
        ]);

        innerDarkClass = Modifiers.Dark(context,
        [
            new ModifierDeclaration("background-color", InnerBackgroundColorDark),
            new ModifierDeclaration("border-color", InnerBorderColorDark),
            new ModifierDeclaration("border-top-color", SectionComponent.SideColor(InnerBorderTopColorDark, InnerBorderColorDark)),
            new ModifierDeclaration("border-bottom-color", SectionComponent.SideColor(InnerBorderBottomColorDark, InnerBorderColorDark)),
            new ModifierDeclaration("border-left-color", SectionComponent.SideColor(InnerBorderLeftColorDark, InnerBorderColorDark)),
            new ModifierDeclaration("border-right-color", SectionComponent.SideColor(InnerBorderRightColorDark, InnerBorderColorDark))
        ]);

        // Columns always add the dark and responsive styles, if there are any.
        Modifiers.EmitDark(context);
        Modifiers.EmitResponsive(context);
    }

    private string GetWidth()
    {
        if (MobileWidth != "mobile-width")
        {
            return "100%";
        }

        // Columns in a group are not stacked, so they keep the width reduced by the gutter.
        if (Parent is GroupComponent && HasColumnGutter())
        {
            var desktopWidth = GetWidthWithGutter(GetMobileGutter());

            if (IsPercent())
            {
                return FormattableString.Invariant($"{desktopWidth}%");
            }

            return FormattableString.Invariant($"{NormalizeUnitValue(desktopWidth / (int)containerWidth * 100)}%");
        }

        // MJML truncates the default width and converts pixels to a percentage of the container.
        if (Width == null)
        {
            return FormattableString.Invariant($"{(int)(100d / Math.Max(1, nonRawSiblings))}%");
        }

        if (CurrentWidth.Unit == Unit.Percent)
        {
            return Width;
        }

        return FormattableString.Invariant($"{NormalizeUnitValue(CurrentWidth.Value / (int)containerWidth * 100)}%");
    }

    public double GetOutlookWidth()
    {
        // MJML 5 rounds the width of the Outlook cell to whole pixels.
        if (CurrentWidth.Unit == Unit.Percent)
        {
            return NormalizePxValue(containerWidth * CurrentWidth.Value / 100);
        }

        return NormalizePxValue(CurrentWidth.Value);
    }

    private static double NormalizeUnitValue(double value)
    {
        return Math.Round(value, 6, MidpointRounding.AwayFromZero);
    }

    private static double NormalizePxValue(double value)
    {
        // Math.round in JavaScript rounds halves up.
        return Math.Floor(value + 0.5);
    }

    private void RenderColumn(IHtmlRenderer renderer, GlobalContext context)
    {
        var tableElement = renderer.StartElement("table") // Style table
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("width", "100%")
            .Attr("role", Role ?? "none")
            .Attr("aria-label", AriaLabel)
            .Attr("aria-roledescription", AriaRoledescription)
            .Class(HasGutter() ? innerDarkClass : outerDarkClass);

        if (HasGutter())
        {
            tableElement // Style `table` with gutter
                .Style("background-color", InnerBackgroundColor)
                .Style("border", InnerBorder)
                .Style("border-bottom", InnerBorderBottom)
                .Style("border-left", InnerBorderLeft)
                .Style("border-radius", InnerBorderRadius)
                .Style("border-right", InnerBorderRight)
                .Style("border-top", InnerBorderTop)
                .Style("border-collapse", HasInnerBorderRadius() ? "separate" : null);
        }
        else
        {
            tableElement // Style `table`
                .Style("background-color", BackgroundColor)
                .Style("border", Border)
                .Style("border-bottom", BorderBottom)
                .Style("border-left", BorderLeft)
                .Style("border-radius", BorderRadius)
                .Style("border-right", BorderRight)
                .Style("border-top", BorderTop)
                .Style("border-collapse", HasBorderRadius() || HasInnerBorderRadius() ? "separate" : null);
        }

        var hasSectionBackgroundUrl = HasSectionBackgroundUrl(context);

        foreach (var child in ChildNodes)
        {
            if (child.Raw)
            {
                child.Render(renderer, context);
            }
            else
            {
                var trElement = renderer.StartElement("tr");

                // Outlook needs the left padding of buttons on top of a background image explicitly.
                if (hasSectionBackgroundUrl && IsLeftAlignedButton(child))
                {
                    var buttonClassName = $"vml-button-{context.Options.IdGenerator.Next()}";

                    VmlButtonStyles.Add(context, buttonClassName, GetPaddingLeft(child));

                    trElement.Class(buttonClassName);
                }

                var tdElement = renderer.StartElement("td")
                    .Attr("align", child.GetAttribute("align"));

                var classElement = child is IContainerClasses container
                    ? container.RenderContainerClasses(tdElement, context)
                    : tdElement.Class(child.GetAttribute("css-class"));

                classElement
                    .Style("background", child.GetAttribute("container-background-color"))
                    .Style("border-radius", child.GetAttribute("container-border-radius"))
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
    }

    internal bool HasLeftAlignedButtons()
    {
        return ChildNodes.Any(IsLeftAlignedButton);
    }

    private static bool IsLeftAlignedButton(IComponent component)
    {
        return component is ButtonComponent && component.GetAttribute("align") == "left";
    }

    private static string GetPaddingLeft(IComponent component)
    {
        var explicitPadding = component.GetAttribute("padding-left");

        if (!string.IsNullOrEmpty(explicitPadding))
        {
            return explicitPadding;
        }

        var padding = component.GetAttribute("padding");

        if (string.IsNullOrWhiteSpace(padding))
        {
            return "0px";
        }

        var values = padding.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return values[values.Length switch
        {
            2 or 3 => 1,
            4 => 3,
            _ => 0
        }];
    }

    private bool HasSectionBackgroundUrl(GlobalContext context)
    {
        // The fixes for the background images of sections are only needed in Outlook.
        return context.SupportOutlookClassic && GetSection()?.HasBackground() == true;
    }

    private SectionComponent? GetSection()
    {
        return Parent as SectionComponent ?? Parent?.Parent as SectionComponent;
    }

    private void RenderGutter(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.StartElement("table")
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", "none")
            .Attr("width", "100%")
            .Style("border-collapse", HasBorderRadius() ? "separate" : null);

        renderer.StartElement("tr");
        renderer.StartElement("td") // Style gutter
            .Class(outerDarkClass)
            .Class(gutterResponsiveClass)
            .Style("background-color", BackgroundColor)
            .Style("border", Border)
            .Style("border-bottom", BorderBottom)
            .Style("border-left", BorderLeft)
            .Style("border-radius", BorderRadius)
            .Style("border-right", BorderRight)
            .Style("border-top", BorderTop)
            .Style("border-collapse", HasBorderRadius() ? "separate" : null)
            .Style("padding", Padding)
            .Style("padding-bottom", PaddingBottom)
            .Style("padding-left", PaddingLeft)
            .Style("padding-right", PaddingRight)
            .Style("padding-top", PaddingTop)
            .Style("mso-para-margin-left", HasSectionBackgroundUrl(context) ? GetPaddingLeft(this) : null);

        RenderColumn(renderer, context);

        renderer.EndElement("td");
        renderer.EndElement("tr");
        renderer.EndElement("table");
    }

    private string GetColumnClass(GlobalContext context)
    {
        var isPercent = IsPercent();

        // With a gutter the desktop width is reduced by the share of the gutter.
        double width;

        if (HasColumnGutter())
        {
            width = GetWidthWithGutter(GetGutter());
        }
        else if (isPercent)
        {
            width = CurrentWidth.Value;
        }
        else
        {
            width = NormalizePxValue(CurrentWidth.Value);
        }

        var widthValue = width.ToInvariantString().Replace('.', '-');

        var className = isPercent ? $"mj-column-per-{widthValue}" : $"mj-column-px-{widthValue}";

        context.SetGlobalData(className, MediaQuery.Width(className, FormattableString.Invariant($"{width}{(isPercent ? "%" : "px")}"), MjmlVersion.Mjml6));

        // Columns in a group already have the gutter padding inline, unless it differs on mobile.
        if (HasColumnGutter() && (Parent is not GroupComponent || !string.IsNullOrEmpty(GetResponsiveGutter())))
        {
            var gutterClassName = GetDesktopGutterClassName();

            context.SetGlobalData(gutterClassName, MediaQuery.Padding(gutterClassName, GetDesktopPadding(), MjmlVersion.Mjml6));
        }

        return className;
    }

    private bool IsPercent()
    {
        return CurrentWidth.Unit == Unit.Percent;
    }

    private string? GetGutter()
    {
        return GetSection()?.Gutter;
    }

    private string? GetResponsiveGutter()
    {
        return GetSection()?.GutterResponsive;
    }

    private string? GetMobileGutter()
    {
        var responsive = GetResponsiveGutter();

        return string.IsNullOrEmpty(responsive) ? GetGutter() : responsive;
    }

    private bool HasColumnGutter()
    {
        return !string.IsNullOrEmpty(GetGutter()) || !string.IsNullOrEmpty(GetResponsiveGutter());
    }

    private bool IsRightToLeft()
    {
        var direction = Parent switch
        {
            GroupComponent group => group.Direction,
            SectionComponent section => section.Direction,
            _ => null
        };

        return direction == "rtl";
    }

    private (int Index, int Siblings) GetPosition()
    {
        // MJML counts raw siblings as well.
        var index = 0;
        var siblings = 0;

        foreach (var sibling in Parent?.ChildNodes ?? [])
        {
            if (ReferenceEquals(sibling, this))
            {
                index = siblings;
            }

            siblings++;
        }

        return (index, Math.Max(1, siblings));
    }

    private double GetNormalizedGutterValue(bool targetPercent, string? gutter)
    {
        var (value, unit) = UnitParser.Parse(gutter, Unit.Pixels);

        var isPercent = unit == Unit.Percent;

        if (isPercent == targetPercent)
        {
            return value;
        }

        if (targetPercent)
        {
            return value / containerWidth * 100;
        }

        return containerWidth * value / 100;
    }

    private double GetWidthWithGutter(string? gutterSource)
    {
        var isPercent = IsPercent();
        var (index, siblings) = GetPosition();

        if (string.IsNullOrEmpty(gutterSource))
        {
            return isPercent ? CurrentWidth.Value : NormalizePxValue(CurrentWidth.Value);
        }

        var gutter = GetNormalizedGutterValue(isPercent, gutterSource);
        var reduction = gutter * (siblings - 1) / siblings;

        var reducedWidth = Math.Max(0, NormalizeUnitValue(CurrentWidth.Value - reduction));

        if (isPercent)
        {
            return reducedWidth;
        }

        // Distribute the remaining pixels over the first columns.
        var floorWidth = Math.Floor(reducedWidth);
        var extraPixels = Math.Max(0, Math.Min(siblings, NormalizePxValue(siblings * (reducedWidth - floorWidth))));

        return floorWidth + (index < extraPixels ? 1 : 0);
    }

    private string GetDesktopGutterClassName()
    {
        var isPercent = IsPercent();
        var (index, siblings) = GetPosition();

        var gutter = GetNormalizedGutterValue(isPercent, GetGutter());

        if (!isPercent)
        {
            gutter = NormalizePxValue(gutter);
        }

        var gutterValue = NormalizeUnitValue(gutter).ToInvariantString().Replace('.', '-');
        var gutterUnit = isPercent ? "per" : "px";
        var gutterDirection = IsRightToLeft() ? "-rtl" : string.Empty;

        return $"mj-column-gutter-{siblings}-{index + 1}-{gutterUnit}-{gutterValue}{gutterDirection}";
    }

    private (double Top, double Right, double Bottom, double Left) GetDesktopPaddingValues(bool isPercent, string? gutterSource)
    {
        var (index, siblings) = GetPosition();

        if (siblings == 1)
        {
            return (0, 0, 0, 0);
        }

        var gutter = GetNormalizedGutterValue(isPercent, gutterSource);

        if (!isPercent)
        {
            gutter = NormalizePxValue(gutter);
        }

        var halfLeading = isPercent ? gutter / 2 : Math.Ceiling(gutter / 2);
        var halfTrailing = isPercent ? gutter / 2 : Math.Floor(gutter / 2);

        var first = index == 0;
        var last = index + 1 == siblings;

        // When right to left, the first and last visual positions are reversed.
        if (IsRightToLeft())
        {
            return (0, first ? 0 : halfTrailing, 0, last ? 0 : halfLeading);
        }

        return (0, last ? 0 : halfLeading, 0, first ? 0 : halfTrailing);
    }

    private (double Top, double Right, double Bottom, double Left) GetMobilePaddingValues()
    {
        var (index, siblings) = GetPosition();

        // Stacked columns are separated vertically, but not on the outer edges.
        var half = UnitParser.Parse(GetMobileGutter()).Value / 2;

        return (index == 0 ? 0 : half, 0, index + 1 == siblings ? 0 : half, 0);
    }

    private static string FormatPadding((double Top, double Right, double Bottom, double Left) padding, bool isPercent)
    {
        if (isPercent)
        {
            return FormattableString.Invariant(
                $"{NormalizeUnitValue(padding.Top)}% {NormalizeUnitValue(padding.Right)}% {NormalizeUnitValue(padding.Bottom)}% {NormalizeUnitValue(padding.Left)}%");
        }

        return FormattableString.Invariant(
            $"{NormalizePxValue(padding.Top)}px {NormalizePxValue(padding.Right)}px {NormalizePxValue(padding.Bottom)}px {NormalizePxValue(padding.Left)}px");
    }

    private string GetDesktopPadding()
    {
        var isPercent = IsPercent();

        return FormatPadding(GetDesktopPaddingValues(isPercent, GetGutter()), isPercent);
    }

    private string? GetMobileGutterPadding()
    {
        if (!HasColumnGutter())
        {
            return null;
        }

        // Columns in a group are not stacked on mobile.
        if (Parent is GroupComponent)
        {
            return FormatPadding(GetDesktopPaddingValues(IsPercent(), GetMobileGutter()), IsPercent());
        }

        // The mobile padding keeps the unit of the gutter.
        return FormatPadding(GetMobilePaddingValues(), UnitParser.Parse(GetMobileGutter(), Unit.Pixels).Unit == Unit.Percent);
    }

    public string? GetOutlookGutterPadding()
    {
        if (!HasColumnGutter())
        {
            return null;
        }

        return FormatPadding(GetDesktopPaddingValues(false, GetGutter()), false);
    }

    private bool HasBorderRadius()
    {
        return !string.IsNullOrEmpty(BorderRadius);
    }

    private bool HasInnerBorderRadius()
    {
        return !string.IsNullOrEmpty(InnerBorderRadius);
    }

    private bool HasGutter()
    {
        return
            !string.IsNullOrEmpty(PaddingBottom) ||
            !string.IsNullOrEmpty(PaddingLeft) ||
            !string.IsNullOrEmpty(PaddingRight) ||
            !string.IsNullOrEmpty(PaddingTop) ||
            PaddingResponsive != null ||
            PaddingTopResponsive != null ||
            PaddingRightResponsive != null ||
            PaddingBottomResponsive != null ||
            PaddingLeftResponsive != null;
    }
}
