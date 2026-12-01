using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Mjml.Net.Benchmarking;

public static class BenchmarkComparison
{
    public const string Marker = "<!-- mjml-net-benchmark -->";

    private sealed record Result(string Method, double MeanNanoseconds, double ErrorNanoseconds, long AllocatedBytes, bool Failed);

    public static bool Write(string baseFile, string headFile, string outputFile)
    {
        var baseResults = Read(baseFile).ToDictionary(x => x.Method, StringComparer.Ordinal);
        var headResults = Read(headFile);

        var sb = new StringBuilder();
        sb.AppendLine(Marker);
        sb.AppendLine("## Benchmark");
        sb.AppendLine();
        sb.AppendLine("Comparison of this pull request with the base branch. Each operation renders all benchmark templates.");
        sb.AppendLine();
        sb.AppendLine("| Benchmark | Time (base) | Time (PR) | Time | Allocated (base) | Allocated (PR) | Allocated |");
        sb.AppendLine("|---|---:|---:|---:|---:|---:|---:|");

        foreach (var head in headResults)
        {
            baseResults.TryGetValue(head.Method, out var baseResult);

            // BenchmarkDotNet writes no statistics for a benchmark that threw.
            if (head.Failed || baseResult?.Failed == true)
            {
                var baseTime = baseResult == null ? "–" : baseResult.Failed ? "failed" : FormatTime(baseResult);
                var headTime = head.Failed ? "failed" : FormatTime(head);

                sb.AppendLine(CultureInfo.InvariantCulture, $"| {head.Method} | {baseTime} | {headTime} | – | – | – | – |");
                continue;
            }

            if (baseResult == null)
            {
                sb.AppendLine(CultureInfo.InvariantCulture, $"| {head.Method} | – | {FormatTime(head)} | – | – | {FormatBytes(head.AllocatedBytes)} | – |");
                continue;
            }

            sb.AppendLine(CultureInfo.InvariantCulture,
                $"| {head.Method} | {FormatTime(baseResult)} | {FormatTime(head)} | {FormatChange(baseResult.MeanNanoseconds, head.MeanNanoseconds)} | {FormatBytes(baseResult.AllocatedBytes)} | {FormatBytes(head.AllocatedBytes)} | {FormatChange(baseResult.AllocatedBytes, head.AllocatedBytes)} |");
        }

        var failed = headResults.Concat(baseResults.Values).Where(x => x.Failed).Select(x => x.Method).Distinct(StringComparer.Ordinal).ToList();

        sb.AppendLine();
        sb.AppendLine("Measured on a shared GitHub runner, so time differences of up to ~10% can be noise. Allocations are stable.");

        if (failed.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine(CultureInfo.InvariantCulture, $"**Failed to run:** {string.Join(", ", failed)}. See the benchmark logs of this job for the exception.");
        }

        File.WriteAllText(outputFile, sb.ToString());

        return failed.Count == 0;
    }

    private static List<Result> Read(string file)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(file));

        var results = new List<Result>();

        foreach (var benchmark in document.RootElement.GetProperty("Benchmarks").EnumerateArray())
        {
            var method = benchmark.GetProperty("Method").GetString()!;
            var statistics = benchmark.GetProperty("Statistics");

            if (statistics.ValueKind != JsonValueKind.Object)
            {
                results.Add(new Result(method, 0, 0, 0, true));
                continue;
            }

            results.Add(new Result(
                method,
                statistics.GetProperty("Mean").GetDouble(),
                statistics.GetProperty("StandardError").GetDouble(),
                benchmark.GetProperty("Memory").GetProperty("BytesAllocatedPerOperation").GetInt64(),
                false));
        }

        return results;
    }

    private static string FormatTime(Result result)
    {
        return string.Create(CultureInfo.InvariantCulture, $"{result.MeanNanoseconds / 1_000_000:0.00} ms ± {result.ErrorNanoseconds / 1_000_000:0.00}");
    }

    private static string FormatBytes(long bytes)
    {
        return string.Create(CultureInfo.InvariantCulture, $"{bytes / 1024.0 / 1024.0:0.00} MB");
    }

    private static string FormatChange(double baseValue, double headValue)
    {
        if (baseValue == 0)
        {
            return "–";
        }

        var change = (headValue - baseValue) / baseValue * 100;

        return string.Create(CultureInfo.InvariantCulture, $"{change:+0.0;-0.0;0.0}%");
    }
}
