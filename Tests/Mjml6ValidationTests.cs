using Mjml.Net;
using Mjml.Net.Validators;

namespace Tests;

public class Mjml6ValidationTests
{
    private const string Source = """
        <mjml>
          <mj-head>
            <mj-attributes>
              <mj-text color--dark="#fff" />
            </mj-attributes>
          </mj-head>
          <mj-body background-color--dark="#000">
            <mj-section>
              <mj-column border-color--dark="#111" inner-background-color--dark="#222" background-color--dark="#333">
                <mj-text>From mj-attributes only</mj-text>
                <mj-image src="a.png" src--dark="b.png" />
              </mj-column>
            </mj-section>
          </mj-body>
        </mjml>
        """;

    [Fact]
    public void Should_require_dark_mode_support_for_dark_attributes()
    {
        var (_, errors) = new MjmlRenderer(MjmlVersion.Mjml6).Render(Source, new MjmlOptions { Validator = SoftValidator.Instance });

        // The same errors as MJML 6.0.0-alpha.1 reports.
        var darkErrors = errors.Where(x => x.Type == ValidationErrorType.Other).Select(x => (x.Position.LineNumber, x.Error)).ToList();

        Assert.Equal(
        [
            (4, "Attribute color--dark requires support-dark-mode=\"true\" on the root <mjml> element to work reliably across supported email clients."),
            (7, "Attribute background-color--dark requires support-dark-mode=\"true\" on the root <mjml> element to work reliably across supported email clients."),
            (9, "Attributes background-color--dark, border-color--dark and inner-background-color--dark require support-dark-mode=\"true\" on the root <mjml> element to work reliably across supported email clients."),
            (11, "Attribute src--dark requires support-dark-mode=\"true\" on the root <mjml> element to work reliably across supported email clients."),
        ], darkErrors);
    }

    [Fact]
    public void Should_not_require_dark_mode_support_if_enabled()
    {
        var source = Source.Replace("<mjml>", "<mjml support-dark-mode=\"true\">", StringComparison.Ordinal);

        var (_, errors) = new MjmlRenderer(MjmlVersion.Mjml6).Render(source, new MjmlOptions { Validator = SoftValidator.Instance });

        Assert.Empty(errors);
    }

    [Fact]
    public void Should_treat_dark_attributes_as_unknown_in_mjml5()
    {
        var (_, errors) = new MjmlRenderer().Render(Source, new MjmlOptions { Validator = SoftValidator.Instance });

        Assert.NotEmpty(errors);
        Assert.All(errors, x => Assert.Equal(ValidationErrorType.UnknownAttribute, x.Type));
    }
}
