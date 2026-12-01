namespace Mjml.Net.Components.Mjml6;

public partial class AttributesComponent : Head.AttributesComponent
{
    internal List<(string TagName, List<string> AttributeNames, SourcePosition Position)>? Elements { get; private set; }

    protected override void ReadElement(IHtmlReader htmlReader, string tagName)
    {
        // MJML 6 validates the attributes of these elements as well.
        var names = new List<string>(htmlReader.AttributeCount);

        for (var i = 0; i < htmlReader.AttributeCount; i++)
        {
            names.Add(htmlReader.GetAttributeName(i));
        }

        (Elements ??= []).Add((tagName, names, new SourcePosition(htmlReader.LineNumber, htmlReader.LinePosition, null)));
    }
}
