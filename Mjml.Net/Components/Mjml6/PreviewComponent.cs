using System.Globalization;
using System.Text;
using Mjml.Net.Helpers;

namespace Mjml.Net.Components.Mjml6;

public partial class PreviewComponent : Head.PreviewComponent
{
    private const string DefaultFillSpaceUnit = "&#847; ";

    [Bind("fill-space")]
    public string FillSpace = "0";

    [Bind("fill-space-unit")]
    public string FillSpaceUnit = DefaultFillSpaceUnit;

    public override void Render(IHtmlRenderer renderer, GlobalContext context)
    {
        // Like parseInt in JavaScript, invalid and negative values do not fill anything.
        var digits = FillSpace.AsSpan().Trim();
        var length = 0;

        while (length < digits.Length && char.IsAsciiDigit(digits[length]))
        {
            length++;
        }

        if (Text == null || !int.TryParse(digits[..length], NumberStyles.None, CultureInfo.InvariantCulture, out var repeat) || repeat <= 0)
        {
            base.Render(renderer, context);
            return;
        }

        var sb = new StringBuilder();

        Text.AppendTo(sb);

        // The fill space pushes the remaining text of the email out of the preview.
        var content = sb.ToString().Trim();

        sb.Clear().Append(content);

        for (var i = 0; i < repeat; i++)
        {
            sb.Append(' ').Append(FillSpaceUnit);
        }

        if (FillSpaceUnit == DefaultFillSpaceUnit)
        {
            for (var i = 0; i < repeat; i++)
            {
                sb.Append(" &shy;");
            }
        }

        context.AddGlobalData(new Preview(new InnerTextOrHtml(sb.ToString())));
    }
}
