using Mjml.Net;
using Tests.Internal;

namespace Tests.Components;

public class MediaQueryTests
{
    [Fact]
    public void Should_not_render_media_queries_without_columns()
    {
        var source = """
            <mjml>
                <mj-body>
                    <mj-hero>
                    </mj-hero>
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.DoesNotContain("@media only screen and (min-width:480px)", result, StringComparison.Ordinal);
        Assert.DoesNotContain(@"<style media=""screen and (min-width:480px)"">", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Should_render_media_queries_for_columns()
    {
        var source = """
            <mjml>
                <mj-body>
                    <mj-section>
                        <mj-column>
                        </mj-column>
                    </mj-section>
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.Contains("@media only screen and (min-width:480px)", result, StringComparison.Ordinal);
        Assert.Contains("  .moz-text-html .mj-column-per-100 {", result, StringComparison.Ordinal);
        Assert.DoesNotContain("[owa]", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Should_render_owa_media_queries_with_selector()
    {
        var source = """
            <mjml>
                <mj-body>
                    <mj-section>
                        <mj-column>
                        </mj-column>
                    </mj-section>
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source, new MjmlOptions { ForceOWAQueries = true });

        Assert.Contains("  [owa] .mj-column-per-100 {", result, StringComparison.Ordinal);
    }
}
