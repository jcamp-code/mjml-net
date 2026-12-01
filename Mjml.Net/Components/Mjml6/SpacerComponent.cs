using Mjml.Net.Components.Body;

namespace Mjml.Net.Components.Mjml6;

public partial class SpacerComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;
    private string? containerResponsiveClass;
    private string? divResponsiveClass;

    private static readonly AllowedParents Parents =
    [
        "mj-column",
        "mj-hero"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-spacer";

    [Bind("border")]
    public string? Border;

    [Bind("border-bottom")]
    public string? BorderBottom;

    [Bind("border-left")]
    public string? BorderLeft;

    [Bind("border-right")]
    public string? BorderRight;

    [Bind("border-top")]
    public string? BorderTop;

    [Bind("container-background-color", BindType.Color)]
    public string? ContainerBackgroundColor;

    [Bind("container-background-color--dark", BindType.Color)]
    public string? ContainerBackgroundColorDark;

    [Bind("container-border-radius")]
    public string? ContainerBorderRadius;

    [Bind("height", BindType.PixelsOrPercent)]
    public string Height = "20px";

    [Bind("height--responsive", BindType.PixelsOrPercent)]
    public string? HeightResponsive;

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

    [Bind("aria-hidden")]
    public string AriaHidden = "true";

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
        containerResponsiveClass = Modifiers.ResponsivePadding(context, PaddingResponsive, PaddingTopResponsive, PaddingRightResponsive, PaddingBottomResponsive, PaddingLeftResponsive);

        divResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("height", HeightResponsive),
            new ModifierDeclaration("line-height", HeightResponsive)
        ]);

        Modifiers.EmitDark(context);
        Modifiers.EmitResponsive(context);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        RegisterModifierClasses(context);

        renderer.StartElement("div")
            .Attr("aria-hidden", AriaHidden == "true" ? "true" : null)
            .Class(divResponsiveClass)
            .Style("height", Height)
            .Style("line-height", Height);

        renderer.Content("&#8202;");

        renderer.EndElement("div");
    }
}
