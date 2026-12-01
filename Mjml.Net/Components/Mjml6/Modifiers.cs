using System.Globalization;
using System.Text;

namespace Mjml.Net.Components.Mjml6;

internal readonly record struct ModifierDeclaration(string Property, string? Value, string[]? Suffixes = null);

internal sealed record OutlookImage(string ClassName, string DarkSrc, bool FluidOnMobile, bool ChildDiv);

internal sealed record ModifierRule(string? ClassName, string? Selector, string Property, string Value, string[]? Suffixes, bool SupportModifierSelector);

internal sealed record Modifiers : GlobalData
{
    private const string DarkMediaQuery = "(prefers-color-scheme: dark)";
    private const string OutlookSelectorPrefix = "[data-ogsb] ";

    // Most components add the blocks, so they are only allocated once.
    private static readonly DeferredHeadRaw DarkHeadRaw = new DeferredHeadRaw(RenderDark);
    private static readonly DeferredHeadRaw ResponsiveHeadRaw = new DeferredHeadRaw(RenderResponsive);

    private int darkCount;
    private int responsiveCount;
    private int outlookImageCount;
    private int outlookBackgroundCount;

    public bool HasScrollTable { get; set; }

    public bool HasStackTable { get; set; }

    public bool HasSocialStack { get; set; }

    public int NavbarStackCount { get; set; }

    public List<ModifierRule> DarkRules { get; } = [];

    public List<ModifierRule> ResponsiveRules { get; } = [];

    public List<OutlookImage> OutlookImages { get; } = [];

    public Dictionary<string, string> OutlookImageClasses { get; } = [];

    public List<(string ClassName, string BackgroundColor)> OutlookBackgrounds { get; } = [];

    public static Modifiers Get(GlobalContext context)
    {
        if (context.GlobalData.TryGetValue((typeof(Modifiers), string.Empty), out var existing) && existing is Modifiers modifiers)
        {
            return modifiers;
        }

        modifiers = new Modifiers();

        context.SetGlobalData(string.Empty, modifiers);

        return modifiers;
    }

    public static Modifiers? Find(GlobalContext context)
    {
        return context.GlobalData.TryGetValue((typeof(Modifiers), string.Empty), out var existing) ? existing as Modifiers : null;
    }

    public static string? Dark(GlobalContext context, string property, string? value, bool supportModifierSelector = false)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        return Get(context).AddDark([new ModifierDeclaration(property, value)], supportModifierSelector);
    }

    public static string? Dark(GlobalContext context, ReadOnlySpan<ModifierDeclaration> declarations)
    {
        if (!HasValue(declarations))
        {
            return null;
        }

        return Get(context).AddDark(declarations, false);
    }

    public static void DarkSelector(GlobalContext context, string selector, string property, string? value, bool supportModifierSelector = false)
    {
        if (string.IsNullOrEmpty(value))
        {
            return;
        }

        Get(context).DarkRules.Add(new ModifierRule(null, selector, property, value, null, supportModifierSelector));
    }

    public static string? Responsive(GlobalContext context, ReadOnlySpan<ModifierDeclaration> declarations, string[]? suffixes = null)
    {
        if (!HasValue(declarations))
        {
            return null;
        }

        var modifiers = Get(context);

        // Like MJML, all declarations of a group share one class.
        var className = $"mj-responsive-{++modifiers.responsiveCount}";

        foreach (var declaration in declarations)
        {
            if (!string.IsNullOrEmpty(declaration.Value))
            {
                modifiers.ResponsiveRules.Add(new ModifierRule(className, null, declaration.Property, declaration.Value, declaration.Suffixes ?? suffixes, false));
            }
        }

        return className;
    }

    public static string? ResponsivePadding(GlobalContext context, string? padding, string? top, string? right, string? bottom, string? left)
    {
        return Responsive(context,
        [
            new ModifierDeclaration("padding", padding),
            new ModifierDeclaration("padding-top", top),
            new ModifierDeclaration("padding-right", right),
            new ModifierDeclaration("padding-bottom", bottom),
            new ModifierDeclaration("padding-left", left)
        ]);
    }

    public static void EmitDark(GlobalContext context)
    {
        context.SetGlobalData("dark-mode", DarkHeadRaw, true);
    }

    public static void EmitResponsive(GlobalContext context)
    {
        context.SetGlobalData("responsive-mode", ResponsiveHeadRaw, true);
    }

    private string AddDark(ReadOnlySpan<ModifierDeclaration> declarations, bool supportModifierSelector)
    {
        var className = $"mj-dark-{++darkCount}";

        foreach (var declaration in declarations)
        {
            if (!string.IsNullOrEmpty(declaration.Value))
            {
                DarkRules.Add(new ModifierRule(className, null, declaration.Property, declaration.Value, declaration.Suffixes, supportModifierSelector));
            }
        }

        return className;
    }

    public static string? OutlookImage(GlobalContext context, string? darkSrc, string? cacheKey = null, bool fluidOnMobile = false, bool childDiv = false)
    {
        if (string.IsNullOrEmpty(darkSrc))
        {
            return null;
        }

        var modifiers = Get(context);

        if (cacheKey != null && modifiers.OutlookImageClasses.TryGetValue(cacheKey, out var cached))
        {
            return cached;
        }

        var className = $"mj-dark-image-{++modifiers.outlookImageCount}";

        modifiers.OutlookImages.Add(new OutlookImage(className, darkSrc, fluidOnMobile, childDiv));

        if (cacheKey != null)
        {
            modifiers.OutlookImageClasses[cacheKey] = className;
        }

        return className;
    }

    public static string OutlookBackgroundClass(GlobalContext context)
    {
        return $"mj-dark-image-bg-{++Get(context).outlookBackgroundCount}";
    }

    public static void OutlookBackground(GlobalContext context, string className, string? backgroundColor)
    {
        if (string.IsNullOrEmpty(backgroundColor))
        {
            return;
        }

        var rules = Get(context).OutlookBackgrounds;

        if (!rules.Contains((className, backgroundColor)))
        {
            rules.Add((className, backgroundColor));
        }
    }

    public static bool HasOutlookFluidImage(GlobalContext context)
    {
        return Find(context)?.OutlookImages.Exists(x => x.FluidOnMobile) == true;
    }

    public static void EmitOutlookDarkMode(GlobalContext context)
    {
        // The media query is part of the styles of the components, the rules for Outlook.com are added to the head.
        context.SetGlobalData("outlook-dark-mode", new Helpers.Style(RenderOutlookMediaQuery), true);
        context.SetGlobalData("outlook-dark-mode", new DeferredHeadRaw(RenderOutlook), true);
    }

    private static void RenderOutlook(IHtmlRenderer renderer, GlobalContext context)
    {
        var modifiers = Find(context);

        if (modifiers == null || modifiers.OutlookImages.Count == 0)
        {
            return;
        }

        renderer.Content("<style id=\"css-dark-mode-outlook-com\">");
        renderer.Content("[data-ogsb] { color:#fff !important; background-color:#1c1c1c !important; }");

        foreach (var image in modifiers.OutlookImages)
        {
            var selector = image.ChildDiv ? $"[data-ogsb] .{image.ClassName} > div" : $"[data-ogsb] .{image.ClassName}";

            renderer.Content($"{selector} {{ background:url({JsonString(image.DarkSrc)}) no-repeat center; background-size: 100% 100%; }}");
        }

        foreach (var (backgroundColor, classNames) in GroupBackgrounds(modifiers))
        {
            renderer.Content($"{string.Join(",\n", classNames.Select(x => $"[data-ogsb] .{x}"))} {{ background-color: {backgroundColor} !important; }}");
        }

        renderer.Content("[data-ogsb] .mj-dark-image img { visibility:hidden; }");
        renderer.Content("</style>");
    }

    private static void RenderOutlookMediaQuery(IHtmlRenderer renderer, GlobalContext context)
    {
        var modifiers = Find(context);

        if (modifiers == null)
        {
            return;
        }

        renderer.Content("@media (prefers-color-scheme:dark) {");
        renderer.Content(".mj-dark-image-bg:not([class^=\"x_\"]) { color:#fff !important; background-color:#1c1c1c !important; }");
        renderer.Content(".mj-dark-image:not([class^=\"x_\"]) img { color:#fff !important; }");

        foreach (var (backgroundColor, classNames) in GroupBackgrounds(modifiers))
        {
            renderer.Content($"{string.Join(",\n", classNames.Select(x => $".mj-dark-image-bg.{x}:not([class^=\"x_\"])"))} {{ background-color: {backgroundColor} !important; }}");
        }

        renderer.Content("}");
    }

    private static List<(string BackgroundColor, List<string> ClassNames)> GroupBackgrounds(Modifiers modifiers)
    {
        var result = new List<(string BackgroundColor, List<string> ClassNames)>();

        foreach (var (className, backgroundColor) in modifiers.OutlookBackgrounds)
        {
            var index = result.FindIndex(x => x.BackgroundColor == backgroundColor);

            if (index < 0)
            {
                result.Add((backgroundColor, [className]));
            }
            else
            {
                result[index].ClassNames.Add(className);
            }
        }

        return result;
    }

    public static string JsonString(string value)
    {
        // Like JSON.stringify in JavaScript, which only escapes quotes, backslashes and control characters.
        var sb = new StringBuilder(value.Length + 2);

        sb.Append('"');

        foreach (var c in value)
        {
            switch (c)
            {
                case '"':
                    sb.Append("\\\"");
                    break;
                case '\\':
                    sb.Append("\\\\");
                    break;
                case '\b':
                    sb.Append("\\b");
                    break;
                case '\f':
                    sb.Append("\\f");
                    break;
                case '\n':
                    sb.Append("\\n");
                    break;
                case '\r':
                    sb.Append("\\r");
                    break;
                case '\t':
                    sb.Append("\\t");
                    break;
                case < ' ':
                    sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    break;
                default:
                    sb.Append(c);
                    break;
            }
        }

        return sb.Append('"').ToString();
    }

    private static bool HasValue(ReadOnlySpan<ModifierDeclaration> declarations)
    {
        foreach (var declaration in declarations)
        {
            if (!string.IsNullOrEmpty(declaration.Value))
            {
                return true;
            }
        }

        return false;
    }

    private static void RenderDark(IHtmlRenderer renderer, GlobalContext context)
    {
        var rules = Find(context)?.DarkRules;

        if (rules == null || rules.Count == 0)
        {
            return;
        }

        renderer.Content("<style>");
        renderer.Content($"@media {DarkMediaQuery} {{");
        renderer.Content(FormatGroupedRules(rules, string.Empty, false));
        renderer.Content("}");

        // Outlook.com marks dark mode with an attribute instead of the media query.
        var outlookRules = FormatGroupedRules(rules, OutlookSelectorPrefix, true);

        if (outlookRules.Length > 0)
        {
            renderer.Content(outlookRules);
        }

        renderer.Content("</style>");
    }

    private static void RenderResponsive(IHtmlRenderer renderer, GlobalContext context)
    {
        var rules = Find(context)?.ResponsiveRules;

        if (rules == null || rules.Count == 0)
        {
            return;
        }

        renderer.Content("<style>");
        renderer.Content($"@media only screen and (max-width:{BindingHelper.MakeLowerEndpoint(context.Breakpoint)}) {{");
        renderer.Content(FormatGroupedRules(rules, string.Empty, false));
        renderer.Content("}");
        renderer.Content("</style>");
    }

    private static string FormatGroupedRules(List<ModifierRule> rules, string selectorPrefix, bool onlyModifierSelectors)
    {
        // Port of formatGroupedRules of MJML 6: Selectors with the same declaration are grouped, and then declarations
        // with the same selectors.
        var selectorsByDeclaration = new Dictionary<string, List<string>>();

        foreach (var rule in rules)
        {
            if (onlyModifierSelectors && !rule.SupportModifierSelector)
            {
                continue;
            }

            var declaration = $"{rule.Property}: {rule.Value} !important;";

            if (!selectorsByDeclaration.TryGetValue(declaration, out var selectors))
            {
                selectors = [];
                selectorsByDeclaration[declaration] = selectors;
            }

            if (rule.Selector != null)
            {
                AddDistinct(selectors, $"{selectorPrefix}{rule.Selector}");
            }
            else if (rule.Suffixes == null)
            {
                AddDistinct(selectors, $"{selectorPrefix}.{rule.ClassName}");
            }
            else
            {
                foreach (var suffix in rule.Suffixes)
                {
                    AddDistinct(selectors, $"{selectorPrefix}.{rule.ClassName}{suffix}");
                }
            }
        }

        var groups = new List<(List<string> Selectors, List<string> Declarations)>();
        var groupsBySelectors = new Dictionary<string, int>();

        foreach (var (declaration, selectors) in selectorsByDeclaration)
        {
            var key = string.Join('\0', selectors);

            if (!groupsBySelectors.TryGetValue(key, out var index))
            {
                index = groups.Count;
                groups.Add((selectors, []));
                groupsBySelectors[key] = index;
            }

            groups[index].Declarations.Add(declaration);
        }

        var sb = new StringBuilder();

        foreach (var (selectors, declarations) in groups)
        {
            if (sb.Length > 0)
            {
                sb.Append('\n');
            }

            sb.Append("  ").AppendJoin(",\n  ", selectors).Append(" { ").AppendJoin(' ', declarations).Append(" }");
        }

        return sb.ToString();
    }

    private static void AddDistinct(List<string> selectors, string selector)
    {
        if (!selectors.Contains(selector))
        {
            selectors.Add(selector);
        }
    }
}
