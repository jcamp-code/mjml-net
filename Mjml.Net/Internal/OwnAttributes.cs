namespace Mjml.Net.Internal;

internal sealed class OwnAttributes
{
    // The names of all elements in one list, so that adding a name does not need a hash lookup. Each element has one run
    // of names, which starts after a null separator, so that 0 never starts a run.
    private readonly List<string?> names = [];
    private int lastStart;

    public int Add(int start, string name)
    {
        // The reader sets the attributes of an element one after the other, so usually the run of the element is the last one.
        if (start == 0 || start != lastStart)
        {
            names.Add(null);

            var newStart = names.Count;

            if (start != 0)
            {
                // The run of the element is not the last one anymore, so move it to the end.
                for (var i = start; i < names.Count && names[i] != null; i++)
                {
                    names.Add(names[i]);
                }
            }

            start = newStart;
            lastStart = newStart;
        }

        names.Add(name);
        return start;
    }

    public bool Contains(int start, string name)
    {
        for (var i = start; i < names.Count; i++)
        {
            var current = names[i];

            if (current == null)
            {
                break;
            }

            if (string.Equals(current, name, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    public bool HasNameEndingWith(int start, string suffix)
    {
        for (var i = start; i < names.Count; i++)
        {
            var current = names[i];

            if (current == null)
            {
                break;
            }

            if (current.EndsWith(suffix, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    public void Clear()
    {
        names.Clear();
        lastStart = 0;
    }
}
