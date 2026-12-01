using Mjml.Net.Components.Body;
using Mjml.Net.Helpers;

namespace Mjml.Net.Components.Mjml6;

public partial class BodyComponent : Component
{
    private static readonly AllowedParents Parents =
    [
        "mjml"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-body";

    [Bind("css-class")]
    public string? CssClass;

    [Bind("background-color--dark", BindType.Color)]
    public string? BackgroundColorDark;

    [Bind("id")]
    public string? Id;

    [Bind("background-color")]
    public string? BackgroundColor;

    [Bind("width", BindType.Pixels)]
    public string Width = "600px";

    public override void Measure(GlobalContext context, double parentWidth, int numSiblings, int numNonRawSiblings)
    {
        ActualWidth = (int)UnitParser.Parse(Width).Value;

        MeasureChildren(context, ActualWidth);
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        var darkClass = Modifiers.Dark(context, "background-color", BackgroundColorDark);

        if (darkClass != null)
        {
            Modifiers.EmitDark(context);
        }

        if (Id != null || CssClass != null || BackgroundColor != null || darkClass != null)
        {
            var cssClass = CssClass != null && darkClass != null ? $"{CssClass} {darkClass}" : CssClass ?? darkClass;

            // The body element itself is rendered by the root component.
            context.SetGlobalData("default", new BodyAttributes(Id, cssClass, BackgroundColor));
        }

        var title = context.GlobalData.Values.OfType<Title>().FirstOrDefault()?.Value;

        renderer.StartBuffer();

        renderer.StartElement("div")
            .Attr("aria-label", context.GlobalData.Values.OfType<Title>().FirstOrDefault()?.Value.SinglePart())
            .Attr("aria-roledescription", "email")
            .Attr("dir", context.GlobalData.Values.OfType<Direction>().FirstOrDefault()?.Value)
            .Attr("lang", context.GlobalData.Values.OfType<Language>().FirstOrDefault()?.Value)
            .Attr("role", "article")
            .Class(darkClass)
            .Style("word-spacing", "normal")
            .Style("background-color", BackgroundColor)
            .Style("font-size", "medium")
            .Style("font-size", "max(16px, 1rem)");

        RenderChildren(renderer, context);

        renderer.EndElement("div");

        context.AddGlobalData(new BodyBuffer(renderer.EndBuffer()));
    }
}
