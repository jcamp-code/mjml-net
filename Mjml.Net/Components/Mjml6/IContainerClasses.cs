namespace Mjml.Net.Components.Mjml6;

internal interface IContainerClasses
{
    // The classes of the cell in which the parent renders the component, which MJML 6 registers before the component is rendered.
    IHtmlClassRenderer RenderContainerClasses(IHtmlClassRenderer element, GlobalContext context);
}
