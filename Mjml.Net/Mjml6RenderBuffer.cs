using System.Text;

namespace Mjml.Net;

internal sealed class Mjml6RenderBuffer(bool beautify, bool supportOutlookClassic) : RenderBuffer(beautify)
{
    private StringBuilder? suppressed;

    public override void StartConditional(string content)
    {
        FlushElement();

        if (!supportOutlookClassic)
        {
            StartWithoutOutlook(content);
            return;
        }

        // Like MJML 6, merge an Outlook block with the previous one, but never across the end of a negated block.
        if (pendingConditionalEnd == "<![endif]-->" && content == "<!--[if mso]>")
        {
            pendingConditionalEnd = null;
        }
        else
        {
            FlushConditionalEnd();
            pendingConditionalStart = content;
        }
    }

    public override void EndConditional(string content)
    {
        FlushElement();

        if (!supportOutlookClassic)
        {
            EndWithoutOutlook();
            return;
        }

        pendingConditionalEnd = content;
    }

    private void StartWithoutOutlook(string content)
    {
        // Without Outlook, MJML 6 removes the Outlook blocks and keeps the content of the negated blocks without the comments.
        if (content.StartsWith("<!--[if mso", StringComparison.Ordinal) && suppressed == null)
        {
            suppressed = sb;
            sb = DefaultPools.StringBuilders.Get();
        }
    }

    private void EndWithoutOutlook()
    {
        if (suppressed != null)
        {
            DefaultPools.StringBuilders.Return(sb);

            sb = suppressed;
            suppressed = null;
        }
    }
}
