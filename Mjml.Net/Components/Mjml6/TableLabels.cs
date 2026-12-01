using System.Text.RegularExpressions;

namespace Mjml.Net.Components.Mjml6;

internal static partial class TableLabels
{
    public static string Inject(string html)
    {
        // Port of injectDataLabels of MJML 6: The labels of the first row with header cells of the outer table are added to its cells.
        var labels = new List<string>();
        var tableDepth = 0;
        var foundLabelRow = false;
        var inLabelRow = false;
        var collecting = false;
        var labelStart = 0;

        foreach (Match match in Tag().Matches(html))
        {
            var tag = match.Value;

            if (StartsWith(tag, "<table"))
            {
                tableDepth++;
            }
            else if (StartsWith(tag, "</table"))
            {
                tableDepth = Math.Max(0, tableDepth - 1);
            }
            else if (tableDepth == 0 && StartsWith(tag, "</tr"))
            {
                if (inLabelRow)
                {
                    foundLabelRow = true;
                }

                inLabelRow = false;
            }
            else if (tableDepth == 0 && StartsWith(tag, "<th") && !foundLabelRow)
            {
                collecting = true;
                inLabelRow = true;
                labelStart = match.Index + tag.Length;
            }
            else if (tableDepth == 0 && StartsWith(tag, "</th") && collecting)
            {
                labels.Add(HtmlTag().Replace(html[labelStart..match.Index], string.Empty).Trim());
                collecting = false;
            }
        }

        if (labels.Count == 0)
        {
            return html;
        }

        tableDepth = 0;

        var column = 0;

        return Tag().Replace(html, match =>
        {
            var tag = match.Value;

            if (StartsWith(tag, "<table"))
            {
                tableDepth++;
                return tag;
            }

            if (StartsWith(tag, "</table"))
            {
                tableDepth = Math.Max(0, tableDepth - 1);
                return tag;
            }

            if (tableDepth != 0)
            {
                return tag;
            }

            if (StartsWith(tag, "<tr"))
            {
                column = 0;
                return tag;
            }

            if (StartsWith(tag, "</tr") || StartsWith(tag, "</th"))
            {
                return tag;
            }

            if (StartsWith(tag, "<th"))
            {
                column++;
                return tag;
            }

            // A cell of the outer table.
            if (DataLabel().IsMatch(tag))
            {
                column++;
                return tag;
            }

            var label = column < labels.Count ? labels[column] : string.Empty;

            column++;

            if (label.Length == 0)
            {
                return tag;
            }

            return $"{tag[..^1]} data-label=\"{label.Replace("\"", "&quot;", StringComparison.Ordinal)}\">";
        });
    }

    private static bool StartsWith(string tag, string value)
    {
        return tag.StartsWith(value, StringComparison.OrdinalIgnoreCase);
    }

    [GeneratedRegex(@"<table(?:\s[^>]*)?>|<\/table\s*>|<tr(?:\s[^>]*)?>|<\/tr\s*>|<th(?:\s[^>]*)?>|<\/th\s*>|<td(?:\s[^>]*)?>", RegexOptions.IgnoreCase)]
    private static partial Regex Tag();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex HtmlTag();

    [GeneratedRegex(@"\bdata-label\b", RegexOptions.IgnoreCase)]
    private static partial Regex DataLabel();
}
