using Mjml.Net;
using Mjml.Net.Validators;
using Tests.Internal;

namespace Tests;

public class IncludeTests
{
    [Theory]
    [MemberData(nameof(ComplexTests.VersionCases), MemberType = typeof(ComplexTests))]
    public void Should_render(MjmlVersion version)
    {
        var renderedNode = CompileWithNode(version);
        var renderedNet = CompileWithNet(version);

        AssertHelpers.HtmlAssert("include", renderedNet, renderedNode, true);
    }

    private static string CompileWithNet(MjmlVersion version)
    {
        var source = File.ReadAllText($"Templates/include/about.mjml");

        var files = new Dictionary<string, string>();

        foreach (var file in Directory.GetFiles("Templates/include", "*.mjml", SearchOption.TopDirectoryOnly).Select(x => new FileInfo(x)))
        {
            files.Add(file.Name, File.ReadAllText(file.FullName));
        }

        var options = new MjmlOptions
        {
            FileLoader = () => new InMemoryFileLoader(files),

            // Easier for debugging errors.
            Beautify = true,

            // Use validation, so that we also catch errors here.
            Validator = StrictValidator.Instance
        };

        var (html, errors) = new MjmlRenderer(version).Render(source, options);

        Assert.DoesNotContain(errors, x => x.Type != ValidationErrorType.UnknownAttribute);
        return html;
    }

    private static string CompileWithNode(MjmlVersion version)
    {
        return NodeMjml.Compile(Path.Combine(AppContext.BaseDirectory, "Templates", "include", "about.mjml"), version);
    }
}
