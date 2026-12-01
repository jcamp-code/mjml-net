using System.Text;
using System.Text.RegularExpressions;

namespace Mjml.Net.Components.Mjml6;

[Flags]
internal enum ListElements
{
    None = 0,
    Ul = 1,
    Ol = 2
}

internal static partial class ListNormalizer
{
    public static ListElements ParseElements(string? value)
    {
        var result = ListElements.None;

        if (string.IsNullOrWhiteSpace(value))
        {
            return result;
        }

        foreach (var element in value.Split(','))
        {
            var name = element.Trim();

            if (name.Equals("ul", StringComparison.OrdinalIgnoreCase))
            {
                result |= ListElements.Ul;
            }
            else if (name.Equals("ol", StringComparison.OrdinalIgnoreCase))
            {
                result |= ListElements.Ol;
            }
        }

        return result;
    }

    public static void RenderHeadStyle(IHtmlRenderer renderer, GlobalContext context)
    {
        renderer.Content("<!--[if mso]>");
        renderer.Content("<style type=\"text/css\">");
        renderer.Content("  .normalize ul, .normalize ol { margin-left: -20px !important; }");
        renderer.Content("  .normalize li { margin-left: 0 !important; padding-left: 0 !important; }");
        renderer.Content("  .normalize ol ul { margin-left: -30px !important; }");
        renderer.Content("</style>");
        renderer.Content("<![endif]-->");
    }

    public static string Normalize(string html, ListElements elements)
    {
        // Port of normalizeListContent of MJML 6: The selected lists and their items get inline margins and paddings.
        var tags = FindTags(html);

        var lists = new Stack<(string Tag, bool Selected, List<ListItem> Items)>();
        var patches = new List<(int Start, int End, string Content)>();
        var items = new List<ListItem>();

        foreach (var tag in tags)
        {
            var isList = tag.Name is "ul" or "ol";

            if (!tag.IsClose && isList)
            {
                var selected = elements.HasFlag(tag.Name == "ul" ? ListElements.Ul : ListElements.Ol);

                if (selected)
                {
                    var existingStyle = ExtractStyle(tag.Attributes);
                    var injected = new List<string>();

                    if (!HasStyleProperty(existingStyle, "padding"))
                    {
                        injected.Add("padding: 0");
                    }

                    if (!HasStyleProperty(existingStyle, "margin"))
                    {
                        injected.Add("margin: 0");
                    }

                    var attributes = tag.Attributes;

                    if (injected.Count > 0)
                    {
                        var current = TrimStyle(existingStyle);
                        var newStyle = current.Length > 0 ? $"{string.Join("; ", injected)}; {current}" : string.Join("; ", injected);

                        attributes = SetStyle(tag.Attributes, newStyle);
                    }

                    patches.Add((tag.Start, tag.End, $"<{tag.Name}{attributes}>"));
                }

                // Unselected lists shield their own items from an outer selected list.
                lists.Push((tag.Name, selected, []));
            }
            else if (tag.IsClose && isList && lists.Count > 0)
            {
                var list = lists.Pop();

                if (list.Selected)
                {
                    for (var i = 0; i < list.Items.Count; i++)
                    {
                        items.Add(list.Items[i] with { IsFirst = i == 0, IsLast = i == list.Items.Count - 1 });
                    }
                }
            }
            else if (!tag.IsClose && tag.Name == "li" && lists.Count > 0)
            {
                var list = lists.Peek();

                list.Items.Add(new ListItem(tag.Start, tag.End, tag.Attributes, list.Tag, false, false));
            }
        }

        foreach (var item in items)
        {
            var attributes = item.Attributes;

            if (!HasStyleProperty(ExtractStyle(attributes), "margin"))
            {
                var existingStyle = TrimStyle(ExtractStyle(attributes));
                var margin = $"margin: {(item.IsFirst ? "10px" : "0")} 0 {(item.IsLast ? "10px" : "5px")} {(item.ListTag == "ol" ? "21px" : "18px")}";

                attributes = SetStyle(attributes, existingStyle.Length > 0 ? $"{margin}; {existingStyle}" : margin);
            }

            patches.Add((item.Start, item.End, $"<li{attributes}>"));
        }

        // Apply the patches from the end, so that the positions stay valid.
        patches.Sort((x, y) => y.Start.CompareTo(x.Start));

        var sb = new StringBuilder(html);

        foreach (var (start, end, content) in patches)
        {
            sb.Remove(start, end - start);
            sb.Insert(start, content);
        }

        return sb.ToString();
    }

    private static List<Tag> FindTags(string html)
    {
        var tags = new List<Tag>();

        var i = 0;
        while (i < html.Length)
        {
            var matched = false;

            if (html[i] == '<')
            {
                var match = TagStart().Match(html, i);

                if (match.Success && match.Index == i)
                {
                    // A '>' in a quoted attribute value does not end the tag.
                    var j = i + match.Length;
                    var quote = '\0';

                    while (j < html.Length)
                    {
                        var c = html[j];

                        if (quote != '\0')
                        {
                            if (c == quote)
                            {
                                quote = '\0';
                            }
                        }
                        else if (c is '"' or '\'')
                        {
                            quote = c;
                        }
                        else if (c == '>')
                        {
                            break;
                        }

                        j++;
                    }

                    if (j < html.Length)
                    {
                        tags.Add(new Tag(
                            i,
                            j + 1,
                            match.Groups[1].Value == "/",
                            match.Groups[2].Value.ToLowerInvariant(),
                            html[(i + match.Length)..j]));

                        i = j + 1;
                        matched = true;
                    }
                }
            }

            if (!matched)
            {
                i++;
            }
        }

        return tags;
    }

    private static string ExtractStyle(string attributes)
    {
        var doubleQuoted = DoubleQuotedStyle().Match(attributes);

        if (doubleQuoted.Success)
        {
            return doubleQuoted.Groups["value"].Value;
        }

        var singleQuoted = SingleQuotedStyle().Match(attributes);

        return singleQuoted.Success ? singleQuoted.Groups["value"].Value : string.Empty;
    }

    private static string TrimStyle(string style)
    {
        return TrailingSemicolon().Replace(style.Trim(), string.Empty).Trim();
    }

    private static bool HasStyleProperty(string style, string property)
    {
        return property == "margin" ? MarginProperty().IsMatch(style) : PaddingProperty().IsMatch(style);
    }

    private static string SetStyle(string attributes, string style)
    {
        var replacement = $"style=\"{style}\"";

        if (DoubleQuotedStyle().IsMatch(attributes))
        {
            return DoubleQuotedStyle().Replace(attributes, replacement.Replace("$", "$$", StringComparison.Ordinal), 1);
        }

        if (SingleQuotedStyle().IsMatch(attributes))
        {
            return SingleQuotedStyle().Replace(attributes, replacement.Replace("$", "$$", StringComparison.Ordinal), 1);
        }

        return $"{attributes} {replacement}";
    }

    [GeneratedRegex(@"\G<(\/?)([a-zA-Z][a-zA-Z0-9]*)")]
    private static partial Regex TagStart();

    [GeneratedRegex("style\\s*=\\s*\"(?<value>[^\"]*)\"", RegexOptions.IgnoreCase)]
    private static partial Regex DoubleQuotedStyle();

    [GeneratedRegex("style\\s*=\\s*'(?<value>[^']*)'", RegexOptions.IgnoreCase)]
    private static partial Regex SingleQuotedStyle();

    [GeneratedRegex(@"(?:^|;)\s*margin\s*:", RegexOptions.IgnoreCase)]
    private static partial Regex MarginProperty();

    [GeneratedRegex(@"(?:^|;)\s*padding\s*:", RegexOptions.IgnoreCase)]
    private static partial Regex PaddingProperty();

    [GeneratedRegex(";\\s*$")]
    private static partial Regex TrailingSemicolon();

    private sealed record Tag(int Start, int End, bool IsClose, string Name, string Attributes);

    private sealed record ListItem(int Start, int End, string Attributes, string ListTag, bool IsFirst, bool IsLast);
}
