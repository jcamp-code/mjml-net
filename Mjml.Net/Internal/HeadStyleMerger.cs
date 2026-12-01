using System.Text;

namespace Mjml.Net.Internal;

internal static class HeadStyleMerger
{
    private const string PlainStyleStart = "<style>";
    private const string InlineStyleStart = "<style inline=\"inline\">";
    private const string StyleEnd = "</style>";
    private const string ConditionalStart = "<!--[if mso]>";
    private const string ConditionalEnd = "<![endif]-->";
    private const string NegatedConditionalEnd = "<!--<![endif]-->";

    public static void Merge(IBuffer buffer, IHtmlRenderer renderer)
    {
        var head = buffer.ToText();

        renderer.StartText();
        Merge(head, renderer.StringBuilder);
    }

    public static void Merge(string head, StringBuilder output)
    {
        // Port of mergeHeadStyleBlocks and mergeOutlookConditionnals of MJML: Adjacent style elements without attributes are
        // merged into one element, and adjacent Outlook conditionals are merged into one block.
        var inGroup = false;
        var pendingWhitespace = ReadOnlySpan<char>.Empty;

        // MJML never adds the inline styles to the head, so they do not separate other styles. They are kept for the
        // post processor that inlines and removes them.
        List<(int Start, int Length)>? inlineStyles = null;

        var pos = 0;
        while (pos < head.Length)
        {
            var span = head.AsSpan(pos);

            if (span.StartsWith("<!--", StringComparison.Ordinal))
            {
                var end = head.IndexOf("-->", pos + 4, StringComparison.Ordinal);
                var tokenEnd = end != -1 ? end + 3 : head.Length;

                CloseGroup(output, ref inGroup, ref pendingWhitespace);
                AppendComment(output, head.AsSpan(pos, tokenEnd - pos));

                pos = tokenEnd;
            }
            else if (span.StartsWith(PlainStyleStart, StringComparison.Ordinal))
            {
                var end = head.IndexOf(StyleEnd, pos + PlainStyleStart.Length, StringComparison.Ordinal);

                if (end == -1)
                {
                    CloseGroup(output, ref inGroup, ref pendingWhitespace);
                    output.Append(span);
                    break;
                }

                var css = head.AsSpan(pos + PlainStyleStart.Length, end - pos - PlainStyleStart.Length);

                if (inGroup && !StartsWithImport(css))
                {
                    output.Append('\n');
                    output.Append(css);

                    pendingWhitespace = ReadOnlySpan<char>.Empty;
                }
                else
                {
                    CloseGroup(output, ref inGroup, ref pendingWhitespace);

                    output.Append(PlainStyleStart);
                    output.Append(css);

                    inGroup = true;
                }

                pos = end + StyleEnd.Length;
            }
            else if (span.StartsWith("<style", StringComparison.Ordinal))
            {
                // A style element with attributes, which is never merged.
                var tagEnd = head.IndexOf('>', pos + 6);
                var bodyEnd = tagEnd != -1 ? head.IndexOf(StyleEnd, tagEnd + 1, StringComparison.Ordinal) : -1;
                var tokenEnd = bodyEnd != -1 ? bodyEnd + StyleEnd.Length : head.Length;

                if (span.StartsWith(InlineStyleStart, StringComparison.Ordinal))
                {
                    (inlineStyles ??= []).Add((pos, tokenEnd - pos));
                }
                else
                {
                    CloseGroup(output, ref inGroup, ref pendingWhitespace);
                    output.Append(head.AsSpan(pos, tokenEnd - pos));
                }

                pos = tokenEnd;
            }
            else if (span[0] != '<')
            {
                var nextTag = head.IndexOf('<', pos);
                var tokenEnd = nextTag == -1 ? head.Length : nextTag;

                var text = head.AsSpan(pos, tokenEnd - pos);

                if (text.IsWhiteSpace())
                {
                    if (inGroup)
                    {
                        pendingWhitespace = text;
                    }
                    else
                    {
                        output.Append(text);
                    }
                }
                else
                {
                    CloseGroup(output, ref inGroup, ref pendingWhitespace);
                    output.Append(text);
                }

                pos = tokenEnd;
            }
            else
            {
                var tagEnd = head.IndexOf('>', pos);
                var tokenEnd = tagEnd == -1 ? head.Length : tagEnd + 1;

                CloseGroup(output, ref inGroup, ref pendingWhitespace);
                output.Append(head.AsSpan(pos, tokenEnd - pos));

                pos = tokenEnd;
            }
        }

        CloseGroup(output, ref inGroup, ref pendingWhitespace);

        if (inlineStyles != null)
        {
            foreach (var (start, length) in inlineStyles)
            {
                output.Append(head.AsSpan(start, length));
            }
        }
    }

    private static void CloseGroup(StringBuilder output, ref bool inGroup, ref ReadOnlySpan<char> pendingWhitespace)
    {
        if (!inGroup)
        {
            return;
        }

        output.Append(StyleEnd);
        output.Append(pendingWhitespace);

        inGroup = false;
        pendingWhitespace = ReadOnlySpan<char>.Empty;
    }

    private static void AppendComment(StringBuilder output, ReadOnlySpan<char> comment)
    {
        if (comment.StartsWith(ConditionalStart, StringComparison.Ordinal))
        {
            // Remove the end of the previous Outlook block, unless it closes a negated block.
            var end = output.Length;

            while (end > 0 && char.IsWhiteSpace(output[end - 1]))
            {
                end--;
            }

            if (EndsWith(output, end, ConditionalEnd) && !EndsWith(output, end, NegatedConditionalEnd))
            {
                output.Length = end - ConditionalEnd.Length;
                output.Append(comment[ConditionalStart.Length..]);
                return;
            }
        }

        output.Append(comment);
    }

    private static bool EndsWith(StringBuilder output, int end, string value)
    {
        if (end < value.Length)
        {
            return false;
        }

        for (var i = 0; i < value.Length; i++)
        {
            if (output[end - value.Length + i] != value[i])
            {
                return false;
            }
        }

        return true;
    }

    private static bool StartsWithImport(ReadOnlySpan<char> css)
    {
        css = css.TrimStart();

        return IsAtRule(css, "@charset") || IsAtRule(css, "@import");
    }

    private static bool IsAtRule(ReadOnlySpan<char> css, string name)
    {
        if (!css.StartsWith(name, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        // Like the word boundary of the regular expression in MJML.
        return css.Length == name.Length || !(char.IsLetterOrDigit(css[name.Length]) || css[name.Length] == '_');
    }
}
