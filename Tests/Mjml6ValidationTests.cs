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

    private const string UnitSource = """
        <mjml>
          <mj-body>
            <mj-section>
              <mj-column>
                <mj-text font-size="1.2rem" line-height="1.5em" font-size--responsive="1rem" padding--responsive="4px">Text</mj-text>
                <mj-button line-height="2rem" text-align="justify">Button</mj-button>
                <mj-spacer height="10%" />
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

    [Fact]
    public void Should_validate_units_like_mjml6()
    {
        var (_, errors) = new MjmlRenderer(MjmlVersion.Mjml6).Render(UnitSource, new MjmlOptions { Validator = StrictValidator.Instance });

        // MJML 6.0.0-alpha.1 accepts rem and em units and only rejects the justified button.
        var error = Assert.Single(errors);

        Assert.Equal((6, ValidationErrorType.InvalidAttribute), (error.Position.LineNumber, error.Type));
    }

    [Fact]
    public void Should_validate_units_like_mjml5()
    {
        var (_, errors) = new MjmlRenderer().Render(UnitSource, new MjmlOptions { Validator = StrictValidator.Instance });

        // MJML 5.4.1 rejects the units of the text and does not know the responsive attributes.
        var textErrors = errors.Where(x => x.Position.LineNumber == 5).Select(x => x.Type).Order().ToList();

        Assert.Equal(
        [
            ValidationErrorType.InvalidAttribute,
            ValidationErrorType.InvalidAttribute,
            ValidationErrorType.UnknownAttribute,
            ValidationErrorType.UnknownAttribute,
        ], textErrors);
    }
}
