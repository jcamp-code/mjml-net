using Mjml.Net.Components.Mjml6;
using Mjml.Net.Internal;

namespace Mjml.Net.Validators;

internal static class DarkModeValidator
{
    private const string DarkSuffix = "--dark";

    private static readonly string[] DarkModeAttributes =
    [
        "background-color--dark",
        "background-url--dark",
        "border-color--dark",
        "border-bottom-color--dark",
        "border-left-color--dark",
        "border-right-color--dark",
        "border-top-color--dark",
        "color--dark",
        "container-background-color--dark",
        "inner-background-color--dark",
        "inner-border-color--dark",
        "inner-border-bottom-color--dark",
        "inner-border-left-color--dark",
        "inner-border-right-color--dark",
        "inner-border-top-color--dark",
        "ico-color--dark",
        "icon-wrapped-url--dark",
        "icon-unwrapped-url--dark",
        "left-icon--dark",
        "right-icon--dark",
        "src--dark",
        "tb-border-color--dark",
        "tb-hover-border-color--dark",
        "tb-selected-border-color--dark",
        "thumbnails-src--dark",
    ];

    public static void Validate(IComponent component, MjmlRenderer? renderer, ValidationErrors errors)
    {
        // Like MJML 6, the dark attributes need support-dark-mode on the root to work in all clients.
        if (component is AttributesComponent attributes && attributes.Elements != null)
        {
            foreach (var (tagName, names, position) in attributes.Elements)
            {
                // All dark attributes end with the suffix, so most elements do not need a component to check them.
                if (!HasDarkName(names))
                {
                    continue;
                }

                var prototype = renderer?.CreateComponent(tagName);

                if (prototype != null)
                {
                    AddError(prototype.AllowedFields, names.Contains, position, errors);
                }
            }
        }

        var binder = component.Binder;

        if (binder != null && (binder is not Binder typed || typed.HasOwnAttributeEndingWith(DarkSuffix)))
        {
            AddError(component.AllowedFields, binder.IsOwnAttribute, component.Position, errors);
        }

        // Avoid the boxed enumerator of the interface.
        if (component is Component typedComponent)
        {
            foreach (var child in typedComponent.ChildNodes)
            {
                Validate(child, renderer, errors);
            }
        }
        else
        {
            foreach (var child in component.ChildNodes)
            {
                Validate(child, renderer, errors);
            }
        }
    }

    private static bool HasDarkName(List<string> names)
    {
        foreach (var name in names)
        {
            if (name.EndsWith(DarkSuffix, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static void AddError(AllowedAttributes? allowedFields, Func<string, bool> isSet, SourcePosition position, ValidationErrors errors)
    {
        if (allowedFields == null)
        {
            return;
        }

        List<string>? found = null;

        foreach (var name in DarkModeAttributes)
        {
            if (allowedFields.ContainsKey(name) && isSet(name))
            {
                (found ??= []).Add(name);
            }
        }

        if (found == null)
        {
            return;
        }

        var noun = found.Count == 1 ? "Attribute" : "Attributes";
        var verb = found.Count == 1 ? "requires" : "require";

        errors.Add(
            $"{noun} {FormatList(found)} {verb} support-dark-mode=\"true\" on the root <mjml> element to work reliably across supported email clients.",
            ValidationErrorType.Other,
            position);
    }

    private static string FormatList(List<string> names)
    {
        if (names.Count == 1)
        {
            return names[0];
        }

        return $"{string.Join(", ", names.Take(names.Count - 1))} and {names[^1]}";
    }
}
