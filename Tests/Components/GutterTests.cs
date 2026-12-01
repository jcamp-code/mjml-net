using Tests.Internal;

namespace Tests.Components;

public class GutterTests
{
    [Fact]
    public void Should_render_gutter_between_columns()
    {
        // The expected values in these tests are taken from MJML 5.4.1.
        var source = """
            <mjml>
                <mj-body>
                    <mj-section gutter="20px">
                        <mj-column><mj-text>A</mj-text></mj-column>
                        <mj-column><mj-text>B</mj-text></mj-column>
                        <mj-column><mj-text>C</mj-text></mj-column>
                    </mj-section>
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        // The desktop width is reduced by the share of the gutter.
        Assert.Contains("mj-column-per-31-111111 mj-column-gutter-3-1-per-3-333333 mj-outlook-group-fix", result, StringComparison.Ordinal);
        Assert.Contains("width:31.111111% !important;", result, StringComparison.Ordinal);

        // Desktop: the gutter is split between neighbors.
        Assert.Contains(".mj-column-gutter-3-2-per-3-333333 {", result, StringComparison.Ordinal);
        Assert.Contains("padding: 0% 1.666667% 0% 1.666667% !important;", result, StringComparison.Ordinal);

        // Mobile: stacked columns are separated vertically.
        Assert.Contains("width:100%;padding:0% 0% 1.666667% 0%;", result, StringComparison.Ordinal);
        Assert.Contains("width:100%;padding:1.666667% 0% 1.666667% 0%;", result, StringComparison.Ordinal);
        Assert.Contains("width:100%;padding:1.666667% 0% 0% 0%;", result, StringComparison.Ordinal);

        // Outlook: the full width with the gutter as padding.
        Assert.Contains("vertical-align:top;width:200px;padding:0px 10px 0px 0px;", result, StringComparison.Ordinal);
        Assert.Contains("vertical-align:top;width:200px;padding:0px 10px 0px 10px;", result, StringComparison.Ordinal);
        Assert.Contains("vertical-align:top;width:200px;padding:0px 0px 0px 10px;", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Should_distribute_pixels_of_pixel_columns()
    {
        var source = """
            <mjml>
                <mj-body>
                    <mj-section gutter="15px">
                        <mj-column width="200px"><mj-text>A</mj-text></mj-column>
                        <mj-column width="400px"><mj-text>B</mj-text></mj-column>
                    </mj-section>
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.Contains("mj-column-px-193 mj-column-gutter-2-1-px-15 mj-outlook-group-fix", result, StringComparison.Ordinal);
        Assert.Contains("mj-column-px-392 mj-column-gutter-2-2-px-15 mj-outlook-group-fix", result, StringComparison.Ordinal);
        Assert.Contains("padding: 0px 8px 0px 0px !important;", result, StringComparison.Ordinal);
        Assert.Contains("padding: 0px 0px 0px 7px !important;", result, StringComparison.Ordinal);
        Assert.Contains("width:100%;padding:0% 0% 1.25% 0%;", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Should_reverse_gutter_for_right_to_left()
    {
        var source = """
            <mjml>
                <mj-body>
                    <mj-section gutter="4%" direction="rtl">
                        <mj-column width="40%"><mj-text>A</mj-text></mj-column>
                        <mj-column width="60%"><mj-text>B</mj-text></mj-column>
                    </mj-section>
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.Contains("mj-column-per-38 mj-column-gutter-2-1-per-4-rtl mj-outlook-group-fix", result, StringComparison.Ordinal);
        Assert.Contains("mj-column-per-58 mj-column-gutter-2-2-per-4-rtl mj-outlook-group-fix", result, StringComparison.Ordinal);
        Assert.Contains("padding: 0% 0% 0% 2% !important;", result, StringComparison.Ordinal);
        Assert.Contains("padding: 0% 2% 0% 0% !important;", result, StringComparison.Ordinal);
        Assert.Contains("vertical-align:top;width:240px;padding:0px 0px 0px 12px;", result, StringComparison.Ordinal);
        Assert.Contains("vertical-align:top;width:360px;padding:0px 12px 0px 0px;", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Should_keep_gutter_inline_in_groups()
    {
        var source = """
            <mjml>
                <mj-body>
                    <mj-section gutter="10px">
                        <mj-group>
                            <mj-column><mj-text>A</mj-text></mj-column>
                            <mj-column><mj-text>B</mj-text></mj-column>
                        </mj-group>
                    </mj-section>
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        // Grouped columns are not stacked on mobile, so they keep the reduced width and the desktop padding.
        Assert.Contains("mj-column-per-49-166667 mj-column-gutter-2-1-per-1-666667 mj-outlook-group-fix", result, StringComparison.Ordinal);
        Assert.Contains("width:49.166667%;padding:0% 0.833333% 0% 0%;", result, StringComparison.Ordinal);
        Assert.Contains("width:49.166667%;padding:0% 0% 0% 0.833333%;", result, StringComparison.Ordinal);
        Assert.DoesNotContain(".mj-column-gutter-2-1-per-1-666667 {", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Should_count_raw_siblings()
    {
        var source = """
            <mjml>
                <mj-body>
                    <mj-section gutter="3%">
                        <mj-column><mj-text>A</mj-text></mj-column>
                        <mj-raw><p>Raw</p></mj-raw>
                        <mj-column><mj-text>B</mj-text></mj-column>
                        <mj-column><mj-text>C</mj-text></mj-column>
                    </mj-section>
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.Contains("mj-column-per-31-083333 mj-column-gutter-4-1-per-3 mj-outlook-group-fix", result, StringComparison.Ordinal);
        Assert.Contains("mj-column-per-31-083333 mj-column-gutter-4-3-per-3 mj-outlook-group-fix", result, StringComparison.Ordinal);
        Assert.Contains("mj-column-per-31-083333 mj-column-gutter-4-4-per-3 mj-outlook-group-fix", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Should_group_columns_with_same_media_query()
    {
        var source = """
            <mjml>
                <mj-body>
                    <mj-section gutter="11px">
                        <mj-column><mj-text>A</mj-text></mj-column>
                        <mj-column><mj-text>B</mj-text></mj-column>
                        <mj-column><mj-text>C</mj-text></mj-column>
                        <mj-column><mj-text>D</mj-text></mj-column>
                    </mj-section>
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.Contains("  .mj-column-gutter-4-2-per-1-833333, .mj-column-gutter-4-3-per-1-833333 {", result, StringComparison.Ordinal);
        Assert.Contains("  .moz-text-html .mj-column-gutter-4-2-per-1-833333, .moz-text-html .mj-column-gutter-4-3-per-1-833333 {", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Should_not_render_gutter_without_attribute()
    {
        var source = """
            <mjml>
                <mj-body>
                    <mj-section>
                        <mj-column><mj-text>A</mj-text></mj-column>
                        <mj-column><mj-text>B</mj-text></mj-column>
                    </mj-section>
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.DoesNotContain("mj-column-gutter", result, StringComparison.Ordinal);
        Assert.Contains("vertical-align:top;width:300px;\"", result, StringComparison.Ordinal);
    }
}
