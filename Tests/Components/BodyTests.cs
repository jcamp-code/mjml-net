using System.Text.RegularExpressions;
using Tests.Internal;

namespace Tests.Components;

public class BodyTests
{
    [Fact]
    public void Should_render_body_only()
    {
        var source = """
            <mjml>
                <mj-body>
                </mj-body>
             </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.Contains("</body>", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Should_add_background_to_body()
    {
        var source = """
            <mjml>
                <mj-body background-color="red">
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.Contains(@"<body style=""word-spacing:normal;background-color:red;"">", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Should_add_background_and_word_spacing_to_wrapper()
    {
        var source = """
            <mjml>
                <mj-body background-color="red">
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.Contains(@"role=""article"" style=""word-spacing:normal;background-color:red;"">", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Should_add_id_and_class_to_body()
    {
        var source = """
            <mjml>
                <mj-body id="main" css-class="email">
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.Contains(@"<body id=""main"" class=""email""", result, StringComparison.OrdinalIgnoreCase);
        Assert.Single(Regex.Matches(result, @"class=""email"""));
        Assert.Contains(@"role=""article"" style=""word-spacing:normal;"">", result, StringComparison.OrdinalIgnoreCase);
    }
}
