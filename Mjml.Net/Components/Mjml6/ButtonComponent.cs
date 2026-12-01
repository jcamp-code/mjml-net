using System.Globalization;
using System.Text;
using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;

namespace Mjml.Net.Components.Mjml6;

public partial class ButtonComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;
    private string? containerResponsiveClass;
    private string? tableResponsiveClass;
    private string? cellResponsiveClass;
    private string? contentResponsiveClass;
    private string? buttonDarkClass;
    private string? contentDarkClass;

    private static readonly AllowedParents Parents =
    [
        "mj-hero",
        "mj-column"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override ContentType ContentType => ContentType.Raw;

    public override string ComponentName => "mj-button";

    [Bind("align")]
    public string Align = "center";

    [Bind("align--responsive", BindType.Align)]
    public string? AlignResponsive;

    [Bind("background-color", BindType.Color)]
    public string BackgroundColor = "#414141";

    [Bind("background-color--dark", BindType.Color)]
    public string? BackgroundColorDark;

    [Bind("border")]
    public string Border = "none";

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
    public string BorderRadius = "3px";

    [Bind("border-right")]
    public string? BorderRight;

    [Bind("border-top")]
    public string? BorderTop;

    [Bind("color", BindType.Color)]
    public string Color = "#ffffff";

    [Bind("color--dark", BindType.Color)]
    public string? ColorDark;

    [Bind("container-background-color", BindType.Color)]
    public string? ContainerBackgroundColor;

    [Bind("container-background-color--dark", BindType.Color)]
    public string? ContainerBackgroundColorDark;

    [Bind("container-border-radius")]
    public string? ContainerBorderRadius;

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

    [Bind("height", BindType.PixelsOrPercent)]
    public string? Height;

    [Bind("height--responsive", BindType.PixelsOrPercent)]
    public string? HeightResponsive;

    [Bind("href")]
    public string? Href;

    [Bind("inner-padding", BindType.FourPixelsOrPercent)]
    public string InnerPadding = "10px 25px";

    [Bind("inner-padding--responsive", BindType.FourPixelsOrPercent)]
    public string? InnerPaddingResponsive;

    [Bind("inner-padding-bottom", BindType.PixelsOrPercent)]
    public string? InnerPaddingBottom;

    [Bind("inner-padding-left", BindType.PixelsOrPercent)]
    public string? InnerPaddingLeft;

    [Bind("inner-padding-right", BindType.PixelsOrPercent)]
    public string? InnerPaddingRight;

    [Bind("inner-padding-top", BindType.PixelsOrPercent)]
    public string? InnerPaddingTop;

    [Bind("letter-spacing", BindType.PixelsOrEm)]
    public string? LetterSpacing;

    [Bind("line-height", BindType.PixelsOrPercentOrEmOrRem)]
    public string LineHeight = "150%";

    [Bind("line-height--responsive", BindType.PixelsOrPercentOrEmOrRem)]
    public string? LineHeightResponsive;

    [Bind("multiline", BindType.Boolean)]
    public string Multiline = "false";

    [Bind("name")]
    public string? Name;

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

    [Bind("rel")]
    public string? Rel;

    [Bind("target")]
    public string? Target;

    [Bind("text-align", BindType.Align)]
    public string? TextAlign;

    [Bind("text-decoration")]
    public string TextDecoration = "none";

    [Bind("text-transform")]
    public string? TextTransform;

    [Bind("title")]
    public string? Title;

    [Bind("vertical-align", BindType.VerticalAlign)]
    public string VerticalAlign = "middle";

    [Bind("width--responsive", BindType.PixelsOrPercent)]
    public string? WidthResponsive;

    [Bind("width", BindType.PixelsOrPercent)]
    public string? Width;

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
        buttonDarkClass = Modifiers.Dark(context,
        [
            new ModifierDeclaration("background-color", BackgroundColorDark),
            new ModifierDeclaration("border-color", BorderColorDark),
            new ModifierDeclaration("border-top-color", SectionComponent.SideColor(BorderTopColorDark, BorderColorDark)),
            new ModifierDeclaration("border-bottom-color", SectionComponent.SideColor(BorderBottomColorDark, BorderColorDark)),
            new ModifierDeclaration("border-left-color", SectionComponent.SideColor(BorderLeftColorDark, BorderColorDark)),
            new ModifierDeclaration("border-right-color", SectionComponent.SideColor(BorderRightColorDark, BorderColorDark))
        ]);

        // The content gets a border in the background color.
        contentDarkClass = Modifiers.Dark(context,
        [
            new ModifierDeclaration("background-color", BackgroundColorDark),
            new ModifierDeclaration("border-color", BackgroundColorDark),
            new ModifierDeclaration("color", ColorDark)
        ]);

        // Like MJML, the responsive classes are registered after the dark classes.
        containerResponsiveClass = Modifiers.ResponsivePadding(context, PaddingResponsive, PaddingTopResponsive, PaddingRightResponsive, PaddingBottomResponsive, PaddingLeftResponsive);

        tableResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("margin", AlignResponsive switch { null => null, "left" => "0 auto 0 0", "right" => "0 0 0 auto", _ => "0 auto" }),
            new ModifierDeclaration("width", WidthResponsive)
        ]);

        cellResponsiveClass = Modifiers.Responsive(context, [new ModifierDeclaration("height", HeightResponsive)]);

        // Without a responsive width there is no width to calculate, so do not parse the padding of every button.
        var width = WidthResponsive != null ? CalculateButtonWidth(WidthResponsive, GetHorizontalPadding(InnerPaddingResponsive ?? InnerPadding)) : double.NaN;

        contentResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("font-size", FontSizeResponsive),
            new ModifierDeclaration("line-height", LineHeightResponsive),
            new ModifierDeclaration("width", double.IsNaN(width) ? null : $"{width.ToInvariantString()}px"),
            new ModifierDeclaration("padding", InnerPaddingResponsive != null ? GetContentPadding(InnerPaddingResponsive) : null)
        ]);

        Modifiers.EmitDark(context);
        Modifiers.EmitResponsive(context);
    }

    private static double GetHorizontalPadding(string padding)
    {
        // Like parseInt in JavaScript, the units are ignored.
        var values = padding.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        static double Value(string value)
        {
            return Math.Truncate(UnitParser.Parse(value).Value);
        }

        return values.Length switch
        {
            1 => Value(values[0]) * 2,
            2 or 3 => Value(values[1]) * 2,
            _ => Value(values[1]) + Value(values[3])
        };
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        RegisterModifierClasses(context);

        renderer.StartElement("table")
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", "none")
            .Class(tableResponsiveClass)
            .Style("border-collapse", "separate")
            .Style("width", Width)
            .Style("line-height", "100%");

        renderer.StartElement("tr");
        renderer.StartElement("td")
            .Attr("align", "center")
            .Attr("bgcolor", BackgroundColor == "none" ? null : BackgroundColor)
            .Attr("role", "none")
            .Attr("valign", VerticalAlign)
            .Class(buttonDarkClass)
            .Class(cellResponsiveClass)
            .Style("border", Border)
            .Style("border-bottom", BorderBottom)
            .Style("border-left", BorderLeft)
            .Style("border-radius", BorderRadius)
            .Style("border-right", BorderRight)
            .Style("border-top", BorderTop)
            .Style("font-style", FontStyle)
            .Style("height", Height)
            .Style("mso-padding-alt", IsMultiline() && context.SupportOutlookClassic ? GetContentPadding() : null)
            .Style("text-align", TextAlign)
            .Style("background", BackgroundColor);

        RenderButton(renderer, context);

        renderer.EndElement("td");
        renderer.EndElement("tr");
        renderer.EndElement("table");
    }

    private bool IsMultiline()
    {
        return Multiline == "true";
    }

    protected void RenderButton(IHtmlRenderer renderer, GlobalContext context)
    {
        RegisterModifierClasses(context);

        var buttonHtmlTag = !string.IsNullOrEmpty(Href) ? "a" : "p";

        renderer.StartElement(buttonHtmlTag)
            .Attr("href", Href)
            .Attr("name", Name)
            .Attr("rel", Rel)
            .Attr("title", Title)
            .Attr("target", !string.IsNullOrEmpty(Href) ? Target : null)
            .Class(contentDarkClass)
            .Class(contentResponsiveClass)
            .Style("display", IsMultiline() ? "inline-block" : "block")
            .StyleIfNumber("width", CalculateButtonWidth(), "px")
            .Style("background", BackgroundColor)
            .Style("color", Color)
            .Style("font-family", FontFamily)
            .Style("font-size", FontSize)
            .Style("font-style", FontStyle)
            .Style("font-weight", FontWeight)
            .Style("line-height", LineHeight)
            .Style("mso-line-height-alt", "120%")
            .Style("letter-spacing", LetterSpacing)
            .StyleIf("margin", string.IsNullOrEmpty(Href), "0")
            .Style("text-decoration", TextDecoration)
            .Style("text-transform", TextTransform)
            .Style("padding", GetContentPadding())
            .Style("border", $"1px solid {BackgroundColor}")
            .StyleIf("mso-padding-alt", IsMultiline() && context.SupportOutlookClassic, "0px")
            .Style("border-radius", BorderRadius);

        RenderRaw(renderer);

        renderer.EndElement(buttonHtmlTag);
    }

    private string GetContentPadding()
    {
        return GetContentPadding(InnerPadding);
    }

    private static string GetContentPadding(string innerPadding)
    {
        // The content has a border of 1px in the background color, which is subtracted from the inner padding.
        var sb = DefaultPools.StringBuilders.Get();
        try
        {
            var remaining = innerPadding.AsSpan().Trim();

            while (!remaining.IsEmpty)
            {
                var index = remaining.IndexOf(' ');
                var value = index < 0 ? remaining : remaining[..index];

                if (sb.Length > 0)
                {
                    sb.Append(' ');
                }

                AppendWithoutBorder(sb, value);

                remaining = index < 0 ? default : remaining[index..].TrimStart();
            }

            return sb.ToString();
        }
        finally
        {
            DefaultPools.StringBuilders.Return(sb);
        }
    }

    private static void AppendWithoutBorder(StringBuilder sb, ReadOnlySpan<char> value)
    {
        if (value.EndsWith("px", StringComparison.Ordinal) &&
            double.TryParse(value[..^2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount))
        {
            sb.Append(Math.Max(amount - 1, 0).ToInvariantString()).Append("px");
        }
        else
        {
            sb.Append(value);
        }
    }

    private double CalculateButtonWidth()
    {
        return CalculateButtonWidth(Width, null);
    }

    private double CalculateButtonWidth(string? width, double? innerPaddings)
    {
        var widthParsed = UnitParser.Parse(width, Unit.Pixels);

        if (widthParsed.Value <= 0 || widthParsed.Unit != Unit.Pixels)
        {
            return double.NaN;
        }

        var borders =
            UnitParser.Parse(BorderLeft).Value +
            UnitParser.Parse(BorderRight).Value;

        var innerPadding = innerPaddings ??
            UnitParser.Parse(InnerPaddingLeft).Value +
            UnitParser.Parse(InnerPaddingRight).Value;

        return widthParsed.Value - innerPadding - borders;
    }
}
