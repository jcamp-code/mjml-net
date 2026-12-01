using Tests.Internal;

namespace Tests.Components;

public class AccordionTests
{
    [Fact]
    public void Should_render_accordion()
    {
        var source = """
            <mj-accordion>
            
                <mj-accordion-element>
                    <mj-accordion-title>Why use an accordion?</mj-accordion-title>
                    <mj-accordion-text>
                        <span style="line-height:20px">
                            Element1
                        </span>
                    </mj-accordion-text>
                </mj-accordion-element>
                <mj-accordion-element>
                    <mj-accordion-title>How it works</mj-accordion-title>
                    <mj-accordion-text>
                        <span style="line-height:20px">
                            Element2
                        </span>
                    </mj-accordion-text>
                </mj-accordion-element>
            </mj-accordion>
            """;

        var (result, _) = TestHelper.Render(source);

        AssertHelpers.HtmlFileAssert("Components.Outputs.Accordion.html", result);
    }

    [Fact]
    public void Should_render_accordion_with_empty_elements()
    {
        var source = """
            <mj-accordion>
                <mj-accordion-element>
                </mj-accordion-element>
                <mj-accordion-element>
                </mj-accordion-element>
            </mj-accordion>
            """;

        var (result, _) = TestHelper.Render(source);

        AssertHelpers.HtmlFileAssert("Components.Outputs.AccordionEmptyElements.html", result);
    }

    [Fact]
    public void Should_render_accordion_head_style()
    {
        var source = """
            <mjml>
                <mj-body>
                    <mj-section>
                        <mj-column>
                            <mj-accordion>
                                <mj-accordion-element>
                                    <mj-accordion-title>Title</mj-accordion-title>
                                    <mj-accordion-text>Text</mj-accordion-text>
                                </mj-accordion-element>
                            </mj-accordion>
                        </mj-column>
                    </mj-section>
                </mj-body>
            </mjml>
            """;

        var (result, _) = TestHelper.Render(source);

        Assert.Contains(@".mj-accordion-checkbox[type=""checkbox""], .mj-accordion-less { display:none!important; }", result, StringComparison.Ordinal);
        Assert.Contains(".mj-accordion-checkbox:checked + * .mj-accordion-content { display:block; }", result, StringComparison.Ordinal);
        Assert.DoesNotContain("input.mj-accordion-checkbox:checked", result, StringComparison.Ordinal);

        // The media query is closed before the Thunderbird rules.
        var mediaEnd = result.IndexOf(".mj-accordion-checkbox:checked + * .mj-accordion-less", StringComparison.Ordinal);
        var thunderbird = result.IndexOf(".moz-text-html input.mj-accordion-checkbox", StringComparison.Ordinal);

        Assert.Equal(2, result[mediaEnd..thunderbird].Count(x => x == '}'));
    }

    [Fact]
    public void Should_inherit_font_family_in_accordion()
    {
        var source = """
            <mj-accordion font-family="Arial">
                <mj-accordion-element font-family="Georgia">
                    <mj-accordion-title>Title</mj-accordion-title>
                    <mj-accordion-text font-family="Courier">Text</mj-accordion-text>
                </mj-accordion-element>
                <mj-accordion-element>
                    <mj-accordion-title>Title</mj-accordion-title>
                    <mj-accordion-text>Text</mj-accordion-text>
                </mj-accordion-element>
            </mj-accordion>
            """;

        var (result, _) = TestHelper.Render(source);

        // Titles and texts use their own font-family, then the element's, then the accordion's.
        Assert.Contains("font-size:13px;font-family:Georgia;padding:16px;", result, StringComparison.Ordinal);
        Assert.Contains("font-family:Courier;font-size:13px;line-height:1;", result, StringComparison.Ordinal);
        Assert.Contains("font-size:13px;font-family:Arial;padding:16px;", result, StringComparison.Ordinal);
        Assert.Contains("font-family:Arial;font-size:13px;line-height:1;", result, StringComparison.Ordinal);
    }
}
