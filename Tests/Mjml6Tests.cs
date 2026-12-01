using Mjml.Net;
using Tests.Internal;

namespace Tests;

public class Mjml6Tests
{
    // The sources that need features that are not implemented yet.
    private static readonly HashSet<string> PendingSources =
    [
        "hero-fluid",
    ];

    public static IEnumerable<object[]> Sources()
    {
        // The expected outputs are rendered by the CLI of MJML 6.0.0-alpha.1 in Tests/node6, e.g.:
        // node node6/node_modules/mjml/bin/mjml Mjml6/button.mjml -o Mjml6/button.html
        foreach (var file in Directory.GetFiles("Mjml6", "*.mjml", SearchOption.TopDirectoryOnly))
        {
            var name = Path.GetFileNameWithoutExtension(file);

            if (!PendingSources.Contains(name))
            {
                yield return new object[] { name };
            }
        }
    }

    [Theory]
    [MemberData(nameof(Sources))]
    public void Should_render_like_mjml6(string name)
    {
        var source = File.ReadAllText($"Mjml6/{name}.mjml");
        var expected = File.ReadAllText($"Mjml6/{name}.html");

        var (html, _) = new MjmlRenderer(MjmlVersion.Mjml6).Render(source, new MjmlOptions { Beautify = true });

        AssertHelpers.HtmlAssert($"mjml6_{name}", html, expected, true);
    }
}
