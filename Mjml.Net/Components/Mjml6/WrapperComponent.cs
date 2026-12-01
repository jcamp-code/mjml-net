using Mjml.Net.Components.Body;
using Mjml.Net.Extensions;

namespace Mjml.Net.Components.Mjml6;

public partial class WrapperComponent : SectionComponent
{
    private static readonly AllowedParents Parents =
    [
        "mj-body"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-wrapper";

    [Bind("gap", BindType.Pixels)]
    public string? Gap;

    [Bind("gap--responsive", BindType.Pixels)]
    public string? GapResponsive;

    protected override void RenderWrappedChildren(IHtmlRenderer renderer, GlobalContext context)
    {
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
                    renderer.StartElement("tr");
                    renderer.StartElement("td")
                        .Attr("align", child.GetAttribute("align"))
                        .Attr("width", $"{ActualWidth}px")
                        .Classes(child.GetAttribute("css-class"), "outlook");
                }
                renderer.EndConditional("<![endif]-->");

                child.Render(renderer, context);

                renderer.StartConditional("<!--[if mso]>");
                {
                    renderer.EndElement("td");
                    renderer.EndElement("tr");
                }
                renderer.EndConditional("<![endif]-->");
            }
        }
    }
}
