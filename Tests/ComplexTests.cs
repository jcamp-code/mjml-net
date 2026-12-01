using System.Collections.Concurrent;
using Mjml.Net;
using Mjml.Net.Validators;
using Tests.Internal;

namespace Tests;

public class ComplexTests
{
    private static readonly ConcurrentDictionary<MjmlVersion, Lazy<ConcurrentDictionary<string, string>>> Cache = new ConcurrentDictionary<MjmlVersion, Lazy<ConcurrentDictionary<string, string>>>();

    private static readonly MjmlOptions Options = new MjmlOptions
    {
        // Easier for debugging errors.
        Beautify = true,

        // Use validation, so that we also catch errors here.
        Validator = StrictValidator.Instance
    };

    // MJML always inlines the inline styles, which needs the post processor.
    private static readonly MjmlOptions InlineOptions = Options with
    {
        PostProcessors = [AngleSharpPostProcessor.Default]
    };

    public static IEnumerable<string> Cultures()
    {
        yield return "en-US";
        yield return "de-DE";
        yield return "es-ES";
        yield return string.Empty;
    }

    public static IEnumerable<MjmlVersion> Versions()
    {
        yield return MjmlVersion.Mjml5;
        yield return MjmlVersion.Mjml6;
    }

    public static IEnumerable<object[]> VersionCases()
    {
        return Versions().Select(x => new object[] { x });
    }

    public static IEnumerable<string> Templates(MjmlVersion version)
    {
        foreach (var file in Directory.GetFiles("Templates", "*.mjml", SearchOption.TopDirectoryOnly).Select(x => new FileInfo(x)))
        {
            yield return file.Name;
        }

        // The templates for the new features of MJML 6.
        if (version == MjmlVersion.Mjml6)
        {
            foreach (var file in Directory.GetFiles(Path.Combine("Templates", "mjml6"), "*.mjml", SearchOption.TopDirectoryOnly).Select(x => new FileInfo(x)))
            {
                yield return $"mjml6/{file.Name}";
            }
        }
    }

    public static IEnumerable<object[]> TestCases()
    {
        foreach (var version in Versions())
        {
            foreach (var file in Templates(version))
            {
                foreach (var culture in Cultures())
                {
                    yield return new object[] { file, culture, version };
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(TestCases))]
    public void Should_render_template(string template, string culture, MjmlVersion version)
    {
        TestHelper.TestWithCulture(culture, () =>
        {
            var renderedNode = CompileWithNode(template, version);
            var renderedNet = CompileWithNet(template, version);

            AssertHelpers.HtmlAssert(template.Replace('/', '_'), renderedNet, renderedNode, true);
        });
    }

    private static string CompileWithNet(string template, MjmlVersion version)
    {
        var source = File.ReadAllText($"Templates/{template}");

        var renderer = new MjmlRenderer(version);

        var (html, errors) = source.Contains("inline=\"inline\"", StringComparison.Ordinal)
            ? renderer.RenderAsync(source, InlineOptions).AsTask().GetAwaiter().GetResult()
            : renderer.Render(source, Options);

        Assert.DoesNotContain(errors, x => x.Type != ValidationErrorType.UnknownAttribute);
        return html;
    }

    private static string CompileWithNode(string template, MjmlVersion version)
    {
        return Cache.GetOrAdd(version, v => new Lazy<ConcurrentDictionary<string, string>>(() => CompileAllWithNode(v))).Value[template];
    }

    private static ConcurrentDictionary<string, string> CompileAllWithNode(MjmlVersion version)
    {
        var results = new ConcurrentDictionary<string, string>();

        // Starting Node is slow, so compile all templates of a version at once.
        Parallel.ForEach(Templates(version), new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, template =>
        {
            results[template] = NodeMjml.Compile(Path.Combine(AppContext.BaseDirectory, "Templates", template), version);
        });

        return results;
    }
}
