using Mjml.Net.Components.Body;

namespace Mjml.Net.Components.Mjml6;

public partial class SocialComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;

    private static readonly AllowedParents Parents =
    [
        "mj-column",
        "mj-hero"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-social";

    [Bind("align", BindType.Align)]
    public string Align = "center";

    [Bind("border")]
    public string? Border;

    [Bind("border-radius")]
    public string BorderRadius = "3px";

    [Bind("color")]
    public string Color = "#333333";

    [Bind("container-background-color", BindType.Color)]
    public string ContainerBackgroundColor;

    [Bind("color--dark", BindType.Color)]
    public string? ColorDark;

    [Bind("container-background-color--dark", BindType.Color)]
    public string? ContainerBackgroundColorDark;

    [Bind("container-border-radius")]
    public string? ContainerBorderRadius;

    [Bind("font-family")]
    public string FontFamily = "Ubuntu, sans-serif";

    [Bind("font-size", BindType.Pixels)]
    public string FontSize = "16px";

    [Bind("font-style")]
    public string? FontStyle;

    [Bind("font-weight")]
    public string? FontWeight;

    [Bind("icon-height", BindType.PixelsOrPercent)]
    public string? IconHeight;

    [Bind("icon-padding", BindType.FourPixelsOrPercent)]
    public string? IconPadding;

    [Bind("icon-size", BindType.PixelsOrPercent)]
    public string IconSize = "20px";

    [Bind("gutter", BindType.FourPixelsOrPercent)]
    public string Gutter = "10px";

    [Bind("line-height", BindType.PixelsOrPercentOrNone)]
    public string LineHeight = "150%";

    [Bind("mode", BindType.SocialMode)]
    public string Mode = "horizontal";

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

    [Bind("table-layout", BindType.SocialTableLayout)]
    public string? TableLayout;

    [Bind("text-decoration")]
    public string TextDecoration = "none";

    [Bind("text-spacing", BindType.Pixels)]
    public string TextSpacing = "10px";

    [Bind("vertical-align", BindType.VerticalAlign)]
    public string? VerticalAlign;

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

        Modifiers.EmitDark(context);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        RegisterModifierClasses(context);

        if (Mode == "horizontal")
        {
            RenderHorizontal(renderer, context);
        }
        else
        {
            RenderVertical(renderer, context);
        }
    }

    private void RenderHorizontal(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.StartConditional("<!--[if mso]>");
        {
            renderer.StartElement("table")
                .Attr("align", Align)
                .Attr("border", "0")
                .Attr("cellpadding", "0")
                .Attr("cellspacing", "0")
                .Attr("role", "none");

            renderer.StartElement("tr");
        }
        renderer.EndConditional("<![endif]-->");

        foreach (var child in ChildNodes)
        {
            if (child.ContentType == ContentType.Raw)
            {
                child.Render(renderer, context);
            }
            else
            {
                renderer.StartConditional("<!--[if mso]>");
                {
                    renderer.StartElement("td");
                }
                renderer.EndConditional("<![endif]-->");

                renderer.StartElement("table")
                    .Attr("align", Align)
                    .Attr("border", "0")
                    .Attr("cellpadding", "0")
                    .Attr("cellspacing", "0")
                    .Attr("role", "none")
                    .Style("float", "none")
                    .Style("display", "inline-table");

                child.Render(renderer, context);

                renderer.EndElement("table");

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
    }

    private void RenderVertical(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.StartElement("table") // Table-vertical
            .Attr("border", "0")
            .Attr("cellpadding", "0")
            .Attr("cellspacing", "0")
            .Attr("role", "none")
            .Style("margin", "0px");

        RenderChildren(renderer, context);

        renderer.EndElement("table");
    }

    public override void AddInheritingAttributes(Action<string, string?> add)
    {
        add("padding", Gutter);
        add("border", Border);
        add("border-radius", BorderRadius);
        add("color", Color);
        add("color--dark", ColorDark);
        add("font-family", FontFamily);
        add("font-size", FontSize);
        add("font-style", FontStyle);
        add("font-weight", FontWeight);
        add("icon-height", IconHeight);
        add("icon-padding", IconPadding);
        add("icon-size", IconSize);
        add("line-height", LineHeight);
        add("mode", Mode);
        add("text-decoration", TextDecoration);
        add("text-spacing", TextSpacing);
    }
}
