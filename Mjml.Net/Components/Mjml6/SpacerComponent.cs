using Mjml.Net.Components.Body;

namespace Mjml.Net.Components.Mjml6;

public partial class SpacerComponent : BodyComponentBase, IContainerClasses
{
    private bool hasModifierClasses;
    private string? containerDarkClass;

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

    [Bind("height", BindType.Pixels)]
    public string Height = "20px";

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

        renderer.StartElement("div")
            .Attr("aria-hidden", AriaHidden == "true" ? "true" : null)
            .Style("height", Height)
            .Style("line-height", Height);

        renderer.Content("&#8202;");

        renderer.EndElement("div");
    }
}
