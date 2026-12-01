using Mjml.Net.Components.Body;
using Mjml.Net.Internal;

namespace Mjml.Net.Components.Mjml6;

public partial class AccordionElementComponent : BodyComponentBase
{
    private static readonly AllowedParents Parents =
    [
        "mj-accordion"
    ];

    public override AllowedParents? AllowedParents => Parents;

    public override string ComponentName => "mj-accordion-element";

    [Bind("background-color", BindType.Color)]
    public string? BackgroundColor;

    [Bind("background-color--dark", BindType.Color)]
    public string? BackgroundColorDark;

    [Bind("border", BindType.String)]
    public string? Border;

    [Bind("border-color--dark", BindType.Color)]
    public string? BorderColorDark;

    [Bind("font-family", BindType.String)]
    public string? FontFamily;

    [Bind("icon-align", BindType.VerticalAlign)]
    public string? IconAlign;

    [Bind("icon-height", BindType.PixelsOrPercent)]
    public string? IconHeight;

    [Bind("icon-height--responsive", BindType.PixelsOrPercent)]
    public string? IconHeightResponsive;

    [Bind("icon-position", BindType.LeftRight)]
    public string? IconPosition;

    [Bind("icon-unwrapped-alt", BindType.String)]
    public string? IconUnwrappedAlt;

    [Bind("icon-unwrapped-url", BindType.String)]
    public string? IconUnwrappedUrl;

    [Bind("icon-unwrapped-url--dark", BindType.String)]
    public string? IconUnwrappedUrlDark;

    [Bind("icon-width", BindType.PixelsOrPercent)]
    public string? IconWidth;

    [Bind("icon-width--responsive", BindType.PixelsOrPercent)]
    public string? IconWidthResponsive;

    [Bind("icon-wrapped-alt", BindType.String)]
    public string? IconWrappedAlt;

    [Bind("icon-wrapped-url--dark", BindType.String)]
    public string? IconWrappedUrlDark;

    [Bind("icon-wrapped-url", BindType.String)]
    public string? IconWrappedUrl;

    public string? IconResponsiveClass { get; private set; }

    protected override void BeforeBind(GlobalContext context)
    {
        Binder binder;

        if (!ChildNodes.Any(x => x is AccordionTitleComponent))
        {
            var child = new AccordionTitleComponent();

            binder = DefaultPools.Binders.Get();
            binder.Setup(context, this, child.ComponentName);
            binder.InheritedOnly = true;
            child.SetBinder(binder);

            InsertChild(child, 0);
        }

        if (!ChildNodes.Any(x => x is AccordionTextComponent))
        {
            var child = new AccordionTextComponent();

            binder = DefaultPools.Binders.Get();
            binder.Setup(context, this, child.ComponentName);
            binder.InheritedOnly = true;
            child.SetBinder(binder);

            AddChild(child);
        }
    }

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        var backgroundDarkClass = Modifiers.Dark(context, "background-color", BackgroundColorDark);

        // The icons of the title use the class, which MJML registers before any child.
        IconResponsiveClass = Modifiers.Responsive(context,
        [
            new ModifierDeclaration("width", IconWidthResponsive),
            new ModifierDeclaration("height", IconHeightResponsive)
        ]);

        Modifiers.EmitDark(context);
        Modifiers.EmitResponsive(context);

        renderer.StartElement("tr")
            .Class(CssClass);

        renderer.StartElement("td") // Style td
            .Class(backgroundDarkClass)
            .Style("background-color", BackgroundColor);

        renderer.StartElement("label") // Style label
            .Class("mj-accordion-element")
            .Style("font-family", FontFamily);

        renderer.StartConditional("<!--[if !mso]><!-->");
        {
            renderer.StartElement("input", true) // Style input
                .Attr("type", "checkbox")
                .Class("mj-accordion-checkbox")
                .Style("display", "none");
        }
        renderer.EndConditional("<!--<![endif]-->");

        renderer.StartElement("div");

        foreach (var child in ChildNodes)
        {
            child.Render(renderer, context);
        }

        renderer.EndElement("div");
        renderer.EndElement("label");
        renderer.EndElement("td");
        renderer.EndElement("tr");
    }

    internal static string? ResolveFontFamily(IComponent child, string? fontFamily)
    {
        if (fontFamily != null)
        {
            return fontFamily;
        }

        // Titles and texts fall back to the element and then to the accordion, like MJML does.
        if (child.Parent is AccordionElementComponent element)
        {
            return element.FontFamily ?? (element.Parent as AccordionComponent)?.FontFamily;
        }

        return null;
    }

    public override void AddInheritingAttributes(Action<string, string?> add)
    {
        add("border", Border);
        add("border-color--dark", BorderColorDark);
        add("icon-align", IconAlign);
        add("icon-height", IconHeight);
        add("icon-height--responsive", IconHeightResponsive);
        add("icon-position", IconPosition);
        add("icon-width", IconWidth);
        add("icon-width--responsive", IconWidthResponsive);
        add("icon-unwrapped-url", IconUnwrappedUrl);
        add("icon-unwrapped-alt", IconUnwrappedAlt);
        add("icon-wrapped-url", IconWrappedUrl);
        add("icon-wrapped-alt", IconWrappedAlt);
    }
}
