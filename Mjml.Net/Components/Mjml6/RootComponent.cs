namespace Mjml.Net.Components.Mjml6;

public partial class RootComponent : Components.RootComponent
{
    [Bind("owa")]
    public string? Owa;

    [Bind("support-dark-mode")]
    public string? SupportDarkMode;

    [Bind("support-outlook-classic")]
    public string? SupportOutlookClassic;

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        // Like MJML, only the switches of the outermost root apply.
        if (Parent == null)
        {
            context.SupportDarkMode = string.Equals(SupportDarkMode, "true", StringComparison.OrdinalIgnoreCase);
            context.SupportOutlookClassic = !string.Equals(SupportOutlookClassic, "false", StringComparison.OrdinalIgnoreCase);
            context.ForceOwaDesktop = Owa == "desktop";
        }

        base.Render(renderer, context);
    }
}
