#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

namespace Mjml.Net.Components;

public sealed record BodyBuffer(IBuffer? Buffer) : GlobalData;

public sealed record BodyAttributes(string? Id, string? CssClass, string? BackgroundColor) : GlobalData;

public sealed record HeadBuffer(IBuffer? Buffer) : GlobalData;

public sealed record HeadRaw(Action<IHtmlRenderer, GlobalContext> Renderer) : GlobalData;

public sealed record DeferredHeadRaw(Action<IHtmlRenderer, GlobalContext> Renderer) : GlobalData;

public sealed record Language(string Value) : GlobalData;

public sealed record Direction(string Value) : GlobalData;

public sealed record ForceOWADesktop(bool Value) : GlobalData;
