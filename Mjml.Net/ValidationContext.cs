namespace Mjml.Net;

public struct ValidationContext
{
    public MjmlOptions Options { get; set; }

    public SourcePosition Position { get; set; }

    internal MjmlRenderer? Renderer { get; set; }
}
