using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using Mjml.Net;

namespace Tests.Internal;

public static class NodeMjml
{
    private static readonly ConcurrentDictionary<MjmlVersion, Lazy<string>> ScriptPaths = new ConcurrentDictionary<MjmlVersion, Lazy<string>>();

    public static string Compile(string templateFile, MjmlVersion version)
    {
        var scriptPath = ScriptPaths.GetOrAdd(version, v => new Lazy<string>(() => ResolveScriptPath(v))).Value;

        var tempFile = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.html");

        try
        {
            var process = new Process();
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.FileName = "node";
            process.StartInfo.ArgumentList.Add(scriptPath);
            process.StartInfo.ArgumentList.Add(templateFile);
            process.StartInfo.ArgumentList.Add("-o");
            process.StartInfo.ArgumentList.Add(tempFile);

            // Includes are ignored by default since MJML 5.
            process.StartInfo.ArgumentList.Add("--config.allowIncludes");
            process.StartInfo.ArgumentList.Add("true");
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.Start();

            var stderrTask = process.StandardError.ReadToEndAsync();
            var stdout = process.StandardOutput.ReadToEnd();
            var stderr = stderrTask.Result;

            process.WaitForExit();

            if (process.ExitCode != 0 || !File.Exists(tempFile))
            {
                throw new InvalidOperationException(
                    $"mjml failed for '{templateFile}' (exit code {process.ExitCode}).\nstdout: {stdout}\nstderr: {stderr}");
            }

            return File.ReadAllText(tempFile);
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    private static string ResolveScriptPath(MjmlVersion version)
    {
        // Each version has its own pinned installation.
        var nodeDirectory = FindNodeDirectory(version == MjmlVersion.Mjml6 ? "node6" : "node5");

        var expectedVersion = ReadJson(Path.Combine(nodeDirectory, "package.json"))
            .GetProperty("dependencies")
            .GetProperty("mjml")
            .GetString();

        var installedPackage = Path.Combine(nodeDirectory, "node_modules", "mjml", "package.json");

        if (!File.Exists(installedPackage))
        {
            throw new InvalidOperationException(
                $"mjml {expectedVersion} is not installed. Run 'npm ci' in '{nodeDirectory}'.");
        }

        var installedVersion = ReadJson(installedPackage).GetProperty("version").GetString();

        if (!string.Equals(installedVersion, expectedVersion, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"mjml {installedVersion} is installed, but the tests compare with mjml {expectedVersion}. Run 'npm ci' in '{nodeDirectory}'.");
        }

        return Path.Combine(nodeDirectory, "node_modules", "mjml", "bin", "mjml");
    }

    private static string FindNodeDirectory(string name)
    {
        // The tests run from the output folder, so search upwards for the project folder.
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory != null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, name);

            if (File.Exists(Path.Combine(directory.FullName, "Tests.csproj")) && File.Exists(Path.Combine(candidate, "package.json")))
            {
                return candidate;
            }
        }

        throw new InvalidOperationException(
            $"Cannot find 'Tests/{name}/package.json' above '{AppContext.BaseDirectory}'.");
    }

    private static JsonElement ReadJson(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(path));

        return document.RootElement.Clone();
    }
}
