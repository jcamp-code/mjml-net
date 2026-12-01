namespace Mjml.Net.AotSmoke;

public static class Program
{
    public static async Task<int> Main()
    {
        var failed = await RenderAsync("MJML 5", new MjmlRenderer(), "Austin.mjml");

        // The opt-in MJML 6 mode, with dark mode, responsive attributes and inline styles.
        failed |= await RenderAsync("MJML 6", new MjmlRenderer(MjmlVersion.Mjml6), "TailwindCard.mjml");

        return failed ? 1 : 0;
    }

    private static async Task<bool> RenderAsync(string version, MjmlRenderer renderer, string resource)
    {
        string mjml;
        using (var stream = typeof(Program).Assembly.GetManifestResourceStream(resource)!)
        using (var reader = new StreamReader(stream))
        {
            mjml = await reader.ReadToEndAsync();
        }

        var sync = renderer.Render(mjml);
        var postProcessed = await renderer.RenderAsync(mjml, new MjmlOptions
        {
            PostProcessors = [AngleSharpPostProcessor.Default],
        });

        var failed = Check($"{version} Render", sync) | Check($"{version} RenderAsync", postProcessed);

        // The template has inline styles, so the post processor must have changed the output.
        if (postProcessed.Html == sync.Html)
        {
            Console.Error.WriteLine($"{version} RenderAsync: the post processor did not change the HTML.");
            failed = true;
        }

        return failed;
    }

    private static bool Check(string name, RenderResult result)
    {
        foreach (var error in result.Errors)
        {
            Console.Error.WriteLine($"{name}: {error.Error} at {error.Position.LineNumber}:{error.Position.LinePosition}");
        }

        if (string.IsNullOrWhiteSpace(result.Html))
        {
            Console.Error.WriteLine($"{name}: the HTML is empty.");
            return true;
        }

        Console.WriteLine($"{name}: {result.Html.Length} characters, {result.Errors.Count} errors.");
        return result.Errors.Count > 0;
    }
}
