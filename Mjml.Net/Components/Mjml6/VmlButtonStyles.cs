using Mjml.Net.Components.Body;

namespace Mjml.Net.Components.Mjml6;

internal sealed record VmlButtonStyles : GlobalData
{
    public List<string> Rules { get; } = [];

    public static void Add(GlobalContext context, string className, string leftPadding)
    {
        if (!context.GlobalData.TryGetValue((typeof(VmlButtonStyles), string.Empty), out var existing) || existing is not VmlButtonStyles styles)
        {
            styles = new VmlButtonStyles();

            context.SetGlobalData(string.Empty, styles);
            context.SetGlobalData("vml-button", new HeadRaw(styles.Render));
        }

        styles.Rules.Add($".vml .{className} td {{ mso-para-margin-left:{leftPadding}; }}");
        styles.Rules.Add($".vml .{className} td td {{ mso-para-margin-left:0; }}");
    }

    private void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.Content("<!--[if mso]>");
        renderer.Content("<style>");

        foreach (var rule in Rules)
        {
            renderer.Content(rule);
        }

        renderer.Content("</style>");
        renderer.Content("<![endif]-->");
    }
}
