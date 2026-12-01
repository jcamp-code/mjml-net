using Mjml.Net.Components;
using Mjml.Net.Components.Body;
using Mjml.Net.Components.Head;
using Mjml.Net.Helpers;
using Mjml.Net.Internal;
using Mjml6 = Mjml.Net.Components.Mjml6;

namespace Mjml.Net;

/// <summary>
/// Default implementation of the <see cref="IMjmlRenderer"/> interface.
/// </summary>
public sealed partial class MjmlRenderer : IMjmlRenderer
{
    private readonly Dictionary<string, Func<IComponent>> components = [];
    private readonly List<IHelper> helpers = [];

    /// <inheritdoc />
    public IReadOnlyCollection<Func<IComponent>> Components => components.Values;

    /// <inheritdoc />
    public IReadOnlyCollection<IHelper> Helpers => helpers;

    /// <summary>
    /// Initializes a new instance of the <see cref="MjmlRenderer"/> class.
    /// </summary>
    public MjmlRenderer()
        : this(MjmlVersion.Mjml5)
    {
    }

    public MjmlRenderer(MjmlVersion version)
    {
        Version = version;

        // Use direct factories, because new T() in a generic method uses Activator.CreateInstance.
        AddFactory(() => new BreakpointComponent());
        AddFactory(() => new FontComponent());
        AddFactory(() => new HeadComponent());
        AddFactory(() => new IncludeComponent());
        AddFactory(() => new RawComponent());
        AddFactory(() => new StyleComponent());
        AddFactory(() => new TitleComponent());

        if (version == MjmlVersion.Mjml6)
        {
            AddMjml6Components();
        }
        else
        {
            AddMjml5Components();
        }

        Add(new FontHelper());
        Add(new PreviewHelper());
        Add(new StyleHelper());
        Add(new TitleHelper());
    }

    public MjmlVersion Version { get; }

    private void AddMjml5Components()
    {
        AddFactory(() => new AttributesComponent());
        AddFactory(() => new PreviewComponent());
        AddFactory(() => new RootComponent());
        AddFactory(() => new AccordionComponent());
        AddFactory(() => new AccordionElementComponent());
        AddFactory(() => new AccordionTextComponent());
        AddFactory(() => new AccordionTitleComponent());
        AddFactory(() => new BodyComponent());
        AddFactory(() => new ButtonComponent());
        AddFactory(() => new CarouselComponent());
        AddFactory(() => new CarouselImageComponent());
        AddFactory(() => new ColumnComponent());
        AddFactory(() => new DividerComponent());
        AddFactory(() => new GroupComponent());
        AddFactory(() => new HeroComponent());
        AddFactory(() => new ImageComponent());
        AddFactory(() => new MsoButtonComponent());
        AddFactory(() => new NavbarComponent());
        AddFactory(() => new NavbarLinkComponent());
        AddFactory(() => new SectionComponent());
        AddFactory(() => new SocialComponent());
        AddFactory(() => new SocialElementComponent());
        AddFactory(() => new SpacerComponent());
        AddFactory(() => new TableComponent());
        AddFactory(() => new TextComponent());
        AddFactory(() => new WrapperComponent());
    }

    private void AddMjml6Components()
    {
        AddFactory(() => new Mjml6.AttributesComponent());
        AddFactory(() => new Mjml6.PreviewComponent());
        AddFactory(() => new Mjml6.RootComponent());
        AddFactory(() => new Mjml6.AccordionComponent());
        AddFactory(() => new Mjml6.AccordionElementComponent());
        AddFactory(() => new Mjml6.AccordionTextComponent());
        AddFactory(() => new Mjml6.AccordionTitleComponent());
        AddFactory(() => new Mjml6.BodyComponent());
        AddFactory(() => new Mjml6.ButtonComponent());
        AddFactory(() => new Mjml6.CarouselComponent());
        AddFactory(() => new Mjml6.CarouselImageComponent());
        AddFactory(() => new Mjml6.ColumnComponent());
        AddFactory(() => new Mjml6.DividerComponent());
        AddFactory(() => new Mjml6.GroupComponent());
        AddFactory(() => new Mjml6.HeroComponent());
        AddFactory(() => new Mjml6.ImageComponent());
        AddFactory(() => new Mjml6.MsoButtonComponent());
        AddFactory(() => new Mjml6.NavbarComponent());
        AddFactory(() => new Mjml6.NavbarLinkComponent());
        AddFactory(() => new Mjml6.SectionComponent());
        AddFactory(() => new Mjml6.SocialComponent());
        AddFactory(() => new Mjml6.SocialElementComponent());
        AddFactory(() => new Mjml6.SpacerComponent());
        AddFactory(() => new Mjml6.TableComponent());
        AddFactory(() => new Mjml6.TextComponent());
        AddFactory(() => new Mjml6.WrapperComponent());
    }

    /// <inheritdoc />
    public IMjmlRenderer Add<T>() where T : IComponent, new()
    {
        components[new T().ComponentName] = () => new T();

        return this;
    }

    /// <inheritdoc />
    public IMjmlRenderer Add(IHelper helper)
    {
        helpers.Add(helper);

        return this;
    }

    /// <inheritdoc />
    public IMjmlRenderer ClearComponents()
    {
        components.Clear();

        return this;
    }

    /// <inheritdoc />
    public IMjmlRenderer ClearHelpers()
    {
        helpers.Clear();

        return this;
    }

    private void AddFactory(Func<IComponent> factory)
    {
        components[factory().ComponentName] = factory;
    }

    internal IComponent? CreateComponent(ReadOnlySpan<char> name)
    {
#if NET9_0_OR_GREATER
        return components.GetAlternateLookup<ReadOnlySpan<char>>().TryGetValue(name, out var factory) ? factory() : null;
#else
        return components.GetValueOrDefault(name.ToString())?.Invoke();
#endif
    }

    /// <inheritdoc />
    public RenderResult Render(string mjml, MjmlOptions? options = null)
    {
        return RenderCore(mjml, false, options).Result;
    }

    /// <inheritdoc />
    public ValidationErrors Render(string mjml, TextWriter output, MjmlOptions? options = null)
    {
        return RenderCore(mjml, false, options, output).Result.Errors;
    }

    /// <inheritdoc />
    public RenderResult Render(Stream mjml, MjmlOptions? options = null)
    {
        return Render(new StreamReader(mjml), options);
    }

    /// <inheritdoc />
    public RenderResult Render(TextReader mjml, MjmlOptions? options = null)
    {
        return RenderCore(mjml.ReadToEnd(), false, options).Result;
    }

    public async ValueTask<RenderResult> RenderAsync(string mjml, MjmlOptions? options = null,
        CancellationToken ct = default)
    {
        return await RenderCoreAsync(mjml, options, ct);
    }

    public async ValueTask<RenderResult> RenderAsync(Stream mjml, MjmlOptions? options = null,
        CancellationToken ct = default)
    {
        return await RenderAsync(new StreamReader(mjml), options, ct);
    }

    public async ValueTask<RenderResult> RenderAsync(TextReader mjml, MjmlOptions? options = null,
        CancellationToken ct = default)
    {
        return await RenderCoreAsync(await mjml.ReadToEndAsync(ct), options, ct);
    }

    private async ValueTask<RenderResult> RenderCoreAsync(string mjml, MjmlOptions? options,
        CancellationToken ct)
    {
#pragma warning disable MA0042 // Do not use blocking calls in an async method
        var (result, actualOptions) = RenderCore(mjml, true, options);
#pragma warning restore MA0042 // Do not use blocking calls in an async method

        if (actualOptions?.PostProcessors?.Length > 0 && !string.IsNullOrWhiteSpace(result.Html))
        {
            var html = result.Html;

            foreach (var processor in actualOptions.PostProcessors)
            {
                html = await processor.PostProcessAsync(html, actualOptions, ct);
            }

            result = new RenderResult(html, result.Errors);
        }

        return result;
    }

    private (RenderResult Result, MjmlOptions Options) RenderCore(string mjml, bool isAsync, MjmlOptions? options, TextWriter? output = null)
    {
        options ??= new MjmlOptions();

        var reader = HtmlReaderWrapper.Rent(mjml);
        var context = DefaultPools.RenderContexts.Get();
        try
        {
            context.Setup(this, isAsync, options);
            context.StartBuffer();
            context.Read(reader, null, null);

            using var buffer = context.EndBuffer();

            if (output != null)
            {
                // Avoid the result string, which is usually large enough for the large object heap.
                ((RenderBuffer)buffer).WriteToAndDispose(output);

                return (new RenderResult(string.Empty, context.Validate()), options);
            }

            return (new RenderResult(buffer.ToText(), context.Validate()), options);
        }
        finally
        {
            DefaultPools.RenderContexts.Return(context);

            reader.Return();
        }
    }
}
