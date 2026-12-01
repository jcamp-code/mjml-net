using Mjml.Net.Components.Body;

namespace Mjml.Net.Components.Mjml6;

public partial class SocialComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;
    private string? containerResponsiveClass;

    private static readonly DeferredHeadRaw StackHeadRaw = new DeferredHeadRaw(RenderStackStyle);

    private static readonly AllowedParents Parents =
    [
        "mj-column",
        "mj-hero"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-social";

    [Bind("align", BindType.Align)]
    public string Align = "center";

    [Bind("align--responsive", BindType.Align)]
    public string? AlignResponsive;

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

    [Bind("font-size", BindType.PixelsOrRem)]
    public string FontSize = "16px";

    [Bind("font-size--responsive", BindType.PixelsOrRem)]
    public string? FontSizeResponsive;

    [Bind("font-style")]
    public string? FontStyle;

    [Bind("font-weight")]
    public string? FontWeight;

    [Bind("icon-height", BindType.PixelsOrPercent)]
    public string? IconHeight;

    [Bind("icon-height--responsive", BindType.PixelsOrPercent)]
    public string? IconHeightResponsive;

    [Bind("icon-padding", BindType.FourPixelsOrPercent)]
    public string? IconPadding;

    [Bind("icon-padding--responsive", BindType.FourPixelsOrPercent)]
    public string? IconPaddingResponsive;

    [Bind("icon-size", BindType.PixelsOrPercent)]
    public string IconSize = "20px";

    [Bind("icon-size--responsive", BindType.PixelsOrPercent)]
    public string? IconSizeResponsive;

    [Bind("gutter", BindType.FourPixels)]
    public string Gutter = "10px";

    [Bind("gutter--responsive", BindType.FourPixels)]
    public string? GutterResponsive;

    [Bind("layout--responsive", BindType.Stack)]
    public string? LayoutResponsive;

    [Bind("line-height", BindType.PixelsOrPercentOrEmOrRem)]
    public string LineHeight = "150%";

    [Bind("line-height--responsive", BindType.PixelsOrPercentOrEmOrRem)]
    public string? LineHeightResponsive;

    [Bind("mode", BindType.SocialMode)]
    public string Mode = "horizontal";

    [Bind("padding", BindType.FourPixelsOrPercent)]
    public string Padding = "10px 25px";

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

    [Bind("table-layout", BindType.SocialTableLayout)]
    public string? TableLayout;

    [Bind("text-decoration")]
    public string TextDecoration = "none";

    [Bind("text-spacing", BindType.Pixels)]
    public string TextSpacing = "10px";

    [Bind("text-spacing--responsive", BindType.Pixels)]
    public string? TextSpacingResponsive;

    [Bind("vertical-align", BindType.VerticalAlign)]
    public string? VerticalAlign;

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

        // Like MJML, the responsive classes are registered after the dark classes.
        containerResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("padding", PaddingResponsive),
            new ModifierDeclaration("padding-top", PaddingTopResponsive),
            new ModifierDeclaration("padding-right", PaddingRightResponsive),
            new ModifierDeclaration("padding-bottom", PaddingBottomResponsive),
            new ModifierDeclaration("padding-left", PaddingLeftResponsive),
            new ModifierDeclaration("text-align", AlignResponsive)
        ]);

        Modifiers.EmitDark(context);
        Modifiers.EmitResponsive(context);

        // The stacked layout of any social element enables the style, even of a later one.
        context.SetGlobalData("social-stack", StackHeadRaw, true);
    }

    private static void RenderStackStyle(IHtmlRenderer renderer, GlobalContext context)
    {
        if (Modifiers.Find(context)?.HasSocialStack != true)
        {
            return;
        }

        renderer.Content("<style>");
        renderer.Content("  @media only screen and (max-width:479px) {");
        renderer.Content("    .mj-social-stack {");
        renderer.Content("      display: table !important;");
        renderer.Content("      float: none !important;");
        renderer.Content("    }");
        renderer.Content("  }");
        renderer.Content("</style>");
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
        var isStack = LayoutResponsive == "stack";

        if (isStack)
        {
            Modifiers.Get(context).HasSocialStack = true;
        }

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
                    .Class(isStack ? "mj-social-stack" : null)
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
        add("padding--responsive", GutterResponsive);
        add("align--responsive", AlignResponsive);
        add("border", Border);
        add("border-radius", BorderRadius);
        add("color", Color);
        add("color--dark", ColorDark);
        add("font-family", FontFamily);
        add("font-size", FontSize);
        add("font-size--responsive", FontSizeResponsive);
        add("font-style", FontStyle);
        add("font-weight", FontWeight);
        add("icon-height", IconHeight);
        add("icon-height--responsive", IconHeightResponsive);
        add("icon-padding", IconPadding);
        add("icon-padding--responsive", IconPaddingResponsive);
        add("icon-size", IconSize);
        add("icon-size--responsive", IconSizeResponsive);
        add("line-height", LineHeight);
        add("line-height--responsive", LineHeightResponsive);
        add("mode", Mode);
        add("text-decoration", TextDecoration);
        add("text-spacing", TextSpacing);
        add("text-spacing--responsive", TextSpacingResponsive);
    }
}
