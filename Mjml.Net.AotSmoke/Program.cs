namespace Mjml.Net.AotSmoke;

public static class Program
{
    public static async Task<int> Main()
    {
        string mjml;
        using (var stream = typeof(Program).Assembly.GetManifestResourceStream("Austin.mjml")!)
        using (var reader = new StreamReader(stream))
        {
            mjml = await reader.ReadToEndAsync();
        }

        var renderer = new MjmlRenderer();

        var sync = renderer.Render(mjml);
        var postProcessed = await renderer.RenderAsync(mjml, new MjmlOptions
        {
            PostProcessors = [AngleSharpPostProcessor.Default],
        });

        var failed = Check("Render", sync) | Check("RenderAsync", postProcessed);

        // The template has inline styles, so the post processor must have changed the output.
        if (postProcessed.Html == sync.Html)
        {
            Console.Error.WriteLine("RenderAsync: the post processor did not change the HTML.");
            failed = true;
        }

        return failed ? 1 : 0;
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
