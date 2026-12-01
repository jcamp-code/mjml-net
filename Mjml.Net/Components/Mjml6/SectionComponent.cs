using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;

namespace Mjml.Net.Components.Mjml6;

public partial class SectionComponent : BodyComponentBase
{
    private const string TablePlaceholder = "\u0001table\u0001";
    private const string CellPlaceholder = "\u0001cell\u0001";

    private static readonly AllowedParents Parents =
    [
        "mj-body",
        "mj-wrapper"
    ];

    private DarkClasses darkClasses;
    private ResponsiveClasses? responsiveClasses;

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-section";

    [Bind("aria-label")]
    public string? AriaLabel;

    [Bind("aria-roledescription")]
    public string? AriaRoledescription;

    [Bind("background-color", BindType.Color)]
    public string? BackgroundColor;

    [Bind("background-color--dark", BindType.Color)]
    public string? BackgroundColorDark;

    [Bind("background-position")]
    public string BackgroundPosition = "top center";

    [Bind("background-position--responsive", BindType.String)]
    public string? BackgroundPositionResponsive;

    [Bind("background-position-x")]
    public string? BackgroundPositionX;

    [Bind("background-position-x--responsive", BindType.String)]
    public string? BackgroundPositionXResponsive;

    [Bind("background-position-y")]
    public string? BackgroundPositionY;

    [Bind("background-position-y--responsive", BindType.String)]
    public string? BackgroundPositionYResponsive;

    [Bind("background-repeat")]
    public string? BackgroundRepeat;

    [Bind("background-repeat--responsive", BindType.String)]
    public string? BackgroundRepeatResponsive;

    [Bind("background-size")]
    public string BackgroundSize = "auto";

    [Bind("background-size--responsive", BindType.String)]
    public string? BackgroundSizeResponsive;

    [Bind("background-url")]
    public string? BackgroundUrl;

    [Bind("background-url--dark")]
    public string? BackgroundUrlDark;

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

    [Bind("column-align", BindType.Align)]
    public string? ColumnAlign;

    [Bind("column-align--responsive", BindType.Align)]
    public string? ColumnAlignResponsive;

    [Bind("direction", BindType.Direction)]
    public string? Direction;

    [Bind("full-width")]
    public string? FullWidth;

    [Bind("gutter", BindType.PixelsOrPercent)]
    public string? Gutter;

    [Bind("gutter--responsive", BindType.PixelsOrPercent)]
    public string? GutterResponsive;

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
    public string Padding = "20px 0";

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

    [Bind("text-align", BindType.Align)]
    public string TextAlign = "center";

    public override void Measure(GlobalContext context, double parentWidth, int numSiblings, int numNonRawSiblings)
    {
        ActualWidth = parentWidth;

        var innerWidth =
            ActualWidth -
            UnitParser.Parse(BorderLeft).Value -
            UnitParser.Parse(BorderRight).Value -
            UnitParser.Parse(PaddingLeft).Value -
            UnitParser.Parse(PaddingRight).Value;

        MeasureChildren(context, innerWidth);
    }

    protected override void AfterBind(GlobalContext context)
    {
        // Like MJML, only a background image on the element itself requires the VML namespace.
        if (!string.IsNullOrWhiteSpace(BackgroundUrl) && Binder.IsOwnAttribute("background-url"))
        {
            context.UsesVml = true;
        }
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        // Like MJML, the dark classes are registered before the children are rendered.
        darkClasses = GetDarkClasses(context);

        if (darkClasses.Background != null || darkClasses.BackgroundImage != null || darkClasses.Border != null)
        {
            Modifiers.EmitDark(context);
        }

        Modifiers.EmitResponsive(context);

        if (IsFullWidth())
        {
            RenderFullWidth(renderer, context);
        }
        else
        {
            RenderSimple(renderer, context);
        }
    }

    private DarkClasses GetDarkClasses(GlobalContext context)
    {
        var background = Modifiers.Dark(context, "background-color", BackgroundColorDark);

        var backgroundImage = BackgroundUrlDark != null
            ? Modifiers.Dark(context, "background-image", $"url({Modifiers.JsonString(BackgroundUrlDark)})")
            : null;

        // The colors of the sides are only needed when they differ from the color of the whole border.
        var border = Modifiers.Dark(context,
        [
            new ModifierDeclaration("border-color", BorderColorDark),
            new ModifierDeclaration("border-top-color", SideColor(BorderTopColorDark, BorderColorDark)),
            new ModifierDeclaration("border-bottom-color", SideColor(BorderBottomColorDark, BorderColorDark)),
            new ModifierDeclaration("border-left-color", SideColor(BorderLeftColorDark, BorderColorDark)),
            new ModifierDeclaration("border-right-color", SideColor(BorderRightColorDark, BorderColorDark))
        ]);

        return new DarkClasses(background, backgroundImage, border);
    }

    private ResponsiveClasses GetResponsiveClasses(GlobalContext context)
    {
        if (responsiveClasses is { } existing)
        {
            return existing;
        }

        var div = IsFirstSection() ? null : Modifiers.Responsive(context, [new ModifierDeclaration("margin-top", (Parent as WrapperComponent)?.GapResponsive)]);

        var table = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("background-position", GetResponsiveBackgroundPosition()),
            new ModifierDeclaration("background-repeat", BackgroundRepeatResponsive),
            new ModifierDeclaration("background-size", BackgroundSizeResponsive)
        ]);

        var cell = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("padding", PaddingResponsive),
            new ModifierDeclaration("padding-top", PaddingTopResponsive),
            new ModifierDeclaration("padding-right", PaddingRightResponsive),
            new ModifierDeclaration("padding-bottom", PaddingBottomResponsive),
            new ModifierDeclaration("padding-left", PaddingLeftResponsive),
            new ModifierDeclaration("text-align", ColumnAlignResponsive)
        ]);

        responsiveClasses = new ResponsiveClasses(div, table, cell);

        return responsiveClasses.Value;
    }

    private bool HasResponsiveTable()
    {
        return GetResponsiveBackgroundPosition() != null || BackgroundRepeatResponsive != null || BackgroundSizeResponsive != null;
    }

    private bool HasResponsiveCell()
    {
        return PaddingResponsive != null || PaddingTopResponsive != null || PaddingRightResponsive != null || PaddingBottomResponsive != null || PaddingLeftResponsive != null || ColumnAlignResponsive != null;
    }

    private string? GetResponsiveBackgroundPosition()
    {
        if (BackgroundPositionResponsive == null && BackgroundPositionXResponsive == null && BackgroundPositionYResponsive == null)
        {
            return null;
        }

        var (x, y) = ParseBackgroundPosition(BackgroundPositionResponsive ?? "top center");

        return $"{BackgroundPositionXResponsive ?? x} {BackgroundPositionYResponsive ?? y}";
    }

    internal static string? SideColor(string? side, string? all)
    {
        return side == null || (all != null && side == all) ? null : side;
    }

    public bool HasBackground()
    {
        return BackgroundUrl != null;
    }

    private bool IsFullWidth()
    {
        return FullWidth == "full-width";
    }

    private bool IsFirstSection()
    {
        return Parent is not Component parent || parent.ChildNodes.Count == 0 || ReferenceEquals(parent.ChildNodes[0], this);
    }

    private string? GetGap()
    {
        return IsFirstSection() ? null : (Parent as WrapperComponent)?.Gap;
    }

    private void RenderFullWidth(IHtmlRenderer renderer, GlobalContext context)
    {
        var responsive = GetResponsiveClasses(context);

        var tableElement = renderer.StartElement("table")
            .Attr("align", "center")
            .Attr("background", BackgroundUrl)
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", "none")
            .Class(CssClass)
            .Class(darkClasses.Background)
            .Class(darkClasses.BackgroundImage)
            .Class(responsive.Table);

        RenderBackgroundStyles(tableElement)
            .Style("width", "100%");

        renderer.StartElement("tr");
        renderer.StartElement("td");

        if (HasBackground())
        {
            RenderWithBackgroundStart(renderer, true);
        }

        RenderBefore(renderer);
        RenderSection(renderer, context, true);
        RenderAfter(renderer);

        if (HasBackground())
        {
            RenderWithBackgroundEnd(renderer);
        }

        renderer.EndElement("td");
        renderer.EndElement("tr");
        renderer.EndElement("table");
    }

    private void RenderSimple(IHtmlRenderer renderer, GlobalContext context)
    {
        RenderBefore(renderer);

        if (HasBackground())
        {
            RenderWithBackgroundStart(renderer, false);
        }

        RenderSection(renderer, context, false);

        if (HasBackground())
        {
            RenderWithBackgroundEnd(renderer);
        }

        RenderAfter(renderer);
    }

    private void RenderBefore(IHtmlRenderer renderer)
    {
        var gap = GetGap();

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.StartElement("table")
                .Attr("align", "center")
                .Attr("border", "0")
                .Attr("cellpadding", "0")
                .Attr("cellspacing", "0")
                .Attr("role", "none")
                .Attr("width", $"{ActualWidth}")
                .Attr("bgcolor", string.IsNullOrEmpty((Parent as WrapperComponent)?.Gap) ? BackgroundColor : null)
                .Classes(CssClass, "outlook")
                .Style("width", $"{ActualWidth}px")
                .Style("padding-top", gap);

            renderer.StartElement("tr");
            renderer.StartElement("td")
                .Style("line-height", "0px")
                .Style("font-size", "0px")
                .Style("mso-line-height-rule", "exactly");
        }
        renderer.EndConditional("<![endif]-->");
    }

    private static void RenderAfter(IHtmlRenderer renderer)
    {
        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.EndElement("td");
            renderer.EndElement("tr");
            renderer.EndElement("table");
        }
        renderer.EndConditional("<![endif]-->");
    }

    private IHtmlStyleRenderer RenderBackgroundStyles(IHtmlStyleRenderer element)
    {
        if (!HasBackground())
        {
            return element.Style("background", BackgroundColor);
        }

        // Size, repeat and position are separate, because Yahoo does not support the shorthand.
        return element
            .Style("background", GetBackground())
            .Style("background-position", GetBackgroundPositionString())
            .Style("background-repeat", BackgroundRepeat)
            .Style("background-size", BackgroundSize)
            .Style("background-color", BackgroundColor);
    }

    private void RenderSection(IHtmlRenderer renderer, GlobalContext context, bool fullWidth)
    {
        var hasBackground = HasBackground();
        var hasBorderRadius = !string.IsNullOrEmpty(BorderRadius);

        // Like MJML, the first section registers its responsive classes after its children, so they get placeholders.
        var deferResponsive = !fullWidth && responsiveClasses == null && IsFirstSection();

        var responsive = deferResponsive
            ? new ResponsiveClasses(null, HasResponsiveTable() ? TablePlaceholder : null, HasResponsiveCell() ? CellPlaceholder : null)
            : GetResponsiveClasses(context);

        var start = renderer.StringBuilder.Length;

        renderer.StartElement("div")
            .Class(fullWidth ? null : CssClass)
            .Class(responsive.Div)
            .Style("margin", "0px auto")
            .Style("max-width", $"{ActualWidth}px")
            .Style("border-radius", BorderRadius)
            .StyleIf("overflow", hasBorderRadius, "hidden")
            .Style("margin-top", GetGap())
            .StyleIf("line-height", hasBackground, "0")
            .StyleIf("font-size", hasBackground, "0");

        var tableElement = renderer.StartElement("table")
            .Attr("align", "center")
            .Attr("background", fullWidth ? null : BackgroundUrl)
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", Role ?? "none")
            .Attr("aria-label", AriaLabel)
            .Attr("aria-roledescription", AriaRoledescription)
            .Class(fullWidth ? null : darkClasses.Background)
            .Class(fullWidth ? null : darkClasses.BackgroundImage)
            .Class(hasBackground && context.SupportOutlookClassic && HasLeftAlignedButtons() ? "vml" : null)
            .Class(responsive.Table);

        if (!fullWidth)
        {
            RenderBackgroundStyles(tableElement);
        }

        tableElement
            .Style("width", "100%")
            .StyleIf("border-collapse", hasBorderRadius, "separate");

        renderer.StartElement("tr");
        renderer.StartElement("td")
            .Class(darkClasses.Border)
            .Class(responsive.Cell)
            .Style("border", Border)
            .Style("border-bottom", BorderBottom)
            .Style("border-left", BorderLeft)
            .Style("border-right", BorderRight)
            .Style("border-top", BorderTop)
            .Style("border-radius", BorderRadius)
            .Style("direction", Direction)
            .Style("font-size", "0px")
            .Style("padding", Padding)
            .Style("padding-bottom", PaddingBottom)
            .Style("padding-left", PaddingLeft)
            .Style("padding-right", PaddingRight)
            .Style("padding-top", PaddingTop)
            .StyleIf("mso-padding-alt", hasBackground && context.SupportOutlookClassic, "0")
            .Style("text-align", ColumnAlign ?? TextAlign);

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.StartElement("table")
                .Attr("role", "none")
                .Attr("border", "0")
                .Attr("cellpadding", "0")
                .Attr("cellspacing", "0");
        }
        renderer.EndConditional("<![endif]-->");

        RenderWrappedChildren(renderer, context);

        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.EndElement("table");
        }
        renderer.EndConditional("<![endif]-->");

        if (deferResponsive)
        {
            var registered = GetResponsiveClasses(context);
            var sb = renderer.StringBuilder;

            if (responsive.Table != null)
            {
                sb.Replace(TablePlaceholder, registered.Table, start, sb.Length - start);
            }

            if (responsive.Cell != null)
            {
                sb.Replace(CellPlaceholder, registered.Cell, start, sb.Length - start);
            }
        }

        renderer.EndElement("td");
        renderer.EndElement("tr");
        renderer.EndElement("table");
        renderer.EndElement("div");
    }

    private void RenderWithBackgroundStart(IHtmlRenderer renderer, bool fullWidth)
    {
        var (x, y) = GetBackgroundPosition();
        var (xPercent, yPercent) = GetBackgroundPositionAsPercentage(x, y);

        var (xOrigin, xPosition) = GetOriginBasedForAxis(true, xPercent, yPercent);
        var (yOrigin, yPosition) = GetOriginBasedForAxis(false, xPercent, yPercent);

        var isBackgroundSizeAuto = BackgroundSize.Equals("auto", StringComparison.OrdinalIgnoreCase);
        var isBackgroundSizeCover = BackgroundSize.Equals("cover", StringComparison.OrdinalIgnoreCase);
        var isBackgroundSizeContain = BackgroundSize.Equals("contain", StringComparison.OrdinalIgnoreCase);
        var isBackgroundRepeatNoRepeat = BackgroundRepeat == "no-repeat";

        string? vmlSize = null;
        string? vmlAspect = null;
        string? vmlType = isBackgroundRepeatNoRepeat ? "frame" : "tile";

        if (isBackgroundSizeCover || isBackgroundSizeContain)
        {
            vmlSize = "1,1";
            vmlAspect = isBackgroundSizeCover ? "atleast" : "atmost";
        }
        else if (!isBackgroundSizeAuto)
        {
            var positions = BackgroundSize.Split(' ');

            if (positions.Length == 1)
            {
                vmlSize = positions[0];
                vmlAspect = "atmost";
            }
            else
            {
                vmlSize = string.Join(',', positions);
            }
        }

        if (isBackgroundSizeAuto)
        {
            vmlType = "tile";
            xOrigin = "0.5";
            yOrigin = "0";
            xPosition = "0.5";
            yPosition = "0";
        }

        renderer.StartConditional("<!--[if mso]>");
        {
            var rectElement = renderer.StartElement("v:rect")
                .Attr("xmlns:v", "urn:schemas-microsoft-com:vml")
                .Attr("fill", "true")
                .Attr("stroke", "false");

            if (fullWidth)
            {
                rectElement.Style("mso-width-percent", "1000");
            }
            else
            {
                rectElement.Style("width", $"{ActualWidth}px");
            }

            renderer.StartElement("v:fill", true)
                .Attr("origin", $"{xOrigin}, {yOrigin}")
                .Attr("position", $"{xPosition}, {yPosition}")
                .Attr("src", BackgroundUrl)
                .Attr("color", BackgroundColor)
                .Attr("type", vmlType)
                .Attr("size", vmlSize)
                .Attr("aspect", vmlAspect);

            // The inset makes Outlook respect the padding of the section.
            renderer.StartElement("v:textbox")
                .Attr("inset", $"{GetPaddingAsInteger(PaddingLeft)}px,{GetPaddingAsInteger(PaddingTop)}px,{GetPaddingAsInteger(PaddingRight)}px,{GetPaddingAsInteger(PaddingBottom)}px")
                .Style("mso-fit-shape-to-text", "true");
        }
        renderer.EndConditional("<![endif]-->");
    }

    private static void RenderWithBackgroundEnd(IHtmlRenderer renderer)
    {
        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.EndElement("v:textbox");
            renderer.EndElement("v:rect");
        }
        renderer.EndConditional("<![endif]-->");
    }

    private bool HasLeftAlignedButtons()
    {
        foreach (var child in ChildNodes)
        {
            if (child is ColumnComponent column && column.HasLeftAlignedButtons())
            {
                return true;
            }

            if (child is GroupComponent group && group.ChildNodes.Any(x => x is ColumnComponent column && column.HasLeftAlignedButtons()))
            {
                return true;
            }
        }

        return false;
    }

    private static int GetPaddingAsInteger(string? padding)
    {
        // Like parseInt in JavaScript.
        return (int)UnitParser.Parse(padding).Value;
    }

    protected virtual void RenderWrappedChildren(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.StartConditional("<!--[if mso]>");
        {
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
                        .Attr("align", child.GetAttribute("align"))
                        .Classes(child.GetAttribute("css-class"), "outlook")
                        .Style("vertical-align", child.GetAttribute("vertical-align"))
                        .Style("width", $"{(child is ColumnComponent column ? column.GetOutlookWidth() : child.ActualWidth)}px")
                        .Style("padding", (child as ColumnComponent)?.GetOutlookGutterPadding());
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
        }
        renderer.EndConditional("<![endif]-->");
    }

    private string? GetBackground()
    {
        if (!HasBackground())
        {
            return BackgroundColor;
        }

        var sb = DefaultPools.StringBuilders.Get();
        try
        {
            if (!string.IsNullOrEmpty(BackgroundColor))
            {
                sb.Append(BackgroundColor).Append(' ');
            }

            sb.Append("url('").Append(BackgroundUrl).Append("') ");
            sb.Append(GetBackgroundPositionString()).Append(" / ").Append(BackgroundSize);

            // MJML only adds the repeat when it is set.
            if (!string.IsNullOrEmpty(BackgroundRepeat))
            {
                sb.Append(' ').Append(BackgroundRepeat);
            }

            return sb.ToString();
        }
        finally
        {
            DefaultPools.StringBuilders.Return(sb);
        }
    }

    private string GetBackgroundPositionString()
    {
        var (x, y) = GetBackgroundPosition();

        return $"{x} {y}";
    }

    private (string X, string Y) GetBackgroundPosition()
    {
        var (parsedX, parsedY) = ParseBackgroundPosition();

        var x = string.IsNullOrEmpty(BackgroundPositionX) ? parsedX : BackgroundPositionX;
        var y = string.IsNullOrEmpty(BackgroundPositionY) ? parsedY : BackgroundPositionY;

        return (x, y);
    }

    private (string X, string Y) ParseBackgroundPosition()
    {
        return ParseBackgroundPosition(BackgroundPosition);
    }

    private static (string X, string Y) ParseBackgroundPosition(string position)
    {
        var positions = position.Split(' ');

        static bool IsTopOrBottom(string axis)
        {
            return axis is "top" or "bottom";
        }

        switch (positions.Length)
        {
            case 1:
                if (IsTopOrBottom(positions[0]))
                {
                    return ("center", positions[0]);
                }

                return (positions[0], "center");

            case 2:
                if (IsTopOrBottom(positions[0]) || (positions[0] == "center" && positions[1] is "left" or "right"))
                {
                    return (positions[1], positions[0]);
                }

                return (positions[0], positions[1]);

            default:
                return ("center", "top");
        }
    }

    private static (string XPercent, string YPercent) GetBackgroundPositionAsPercentage(string backgroundPositionX, string backgroundPositionY)
    {
        var xPercent = backgroundPositionX;
        var yPercent = backgroundPositionY;

        switch (backgroundPositionX.ToLowerInvariant())
        {
            case "left":
                xPercent = "0%";
                break;

            case "center":
                xPercent = "50%";
                break;

            case "right":
                xPercent = "100%";
                break;

            default:
                if (!backgroundPositionX.Contains('%', StringComparison.OrdinalIgnoreCase))
                {
                    xPercent = "50%";
                }

                break;
        }

        switch (backgroundPositionY.ToLowerInvariant())
        {
            case "top":
                yPercent = "0%";
                break;

            case "center":
                yPercent = "50%";
                break;

            case "bottom":
                yPercent = "100%";
                break;

            default:
                if (!backgroundPositionY.Contains('%', StringComparison.OrdinalIgnoreCase))
                {
                    yPercent = "0%";
                }

                break;
        }

        return (xPercent, yPercent);
    }

    private (string Origin, string Position) GetOriginBasedForAxis(bool isXAxis, string positionX, string positionY)
    {
        var position = isXAxis ? positionX : positionY;

        // Outlook repeats the background unless it is explicitly disabled.
        var isRepeat = (BackgroundRepeat ?? "repeat") == "repeat";

        if (position.Contains('%', StringComparison.OrdinalIgnoreCase))
        {
            // Like parseInt in JavaScript.
            var decimalValue = Math.Truncate(UnitParser.Parse(position).Value) / 100.0;

            if (isRepeat)
            {
                var temp = decimalValue.ToInvariantString();

                return (temp, temp);
            }
            else
            {
                var temp = ((-50.0 + (decimalValue * 100)) / 100).ToInvariantString();

                return (temp, temp);
            }
        }
        else if (isRepeat)
        {
            var temp = isXAxis ? "0.5" : "0";

            return (temp, temp);
        }
        else
        {
            var temp = isXAxis ? "0" : "-0.5";

            return (temp, temp);
        }
    }

    private readonly record struct DarkClasses(string? Background, string? BackgroundImage, string? Border);

    private readonly record struct ResponsiveClasses(string? Div, string? Table, string? Cell);
}
