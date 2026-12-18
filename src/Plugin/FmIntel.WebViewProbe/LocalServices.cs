using System.Diagnostics;

namespace FmIntel.WebViewProbe;

internal sealed class LocalServices(string workspacePath, string nodeExecutable)
{
    internal static string LogDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FMIntel", "Logs");

    internal async Task StartAsync(CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(LogDirectory);
        var gameDirectory = Path.GetDirectoryName(Environment.ProcessPath);
        var release = gameDirectory is null ? null : Path.Combine(gameDirectory, "BepInEx", "FMIntel");
        var installedLauncher = release is null ? null : Path.Combine(release, "start-fm-intel.mjs");
        var installed = File.Exists(installedLauncher);
        var launcher = installed ? installedLauncher! : FindLauncher();
        var node = installed ? Path.Combine(release!, "node", "node.exe") : nodeExecutable;
        var start = new ProcessStartInfo(node)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = Path.GetDirectoryName(launcher)!
        };
        start.ArgumentList.Add(launcher);
        start.Environment["FM_INTEL_LOG_DIR"] = LogDirectory;
        if (gameDirectory is not null)
        {
            start.Environment["FM_INTEL_GAME_DIR"] = gameDirectory;
        }
        if (installed)
        {
            start.Environment["FM_INTEL_GAME_PID"] = Environment.ProcessId.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        using var process = Process.Start(start) ?? throw new InvalidOperationException("Could not launch Node.js.");
        if (installed)
        {
            // The installed launcher stays alive to stop the services when FM exits.
            var startupError = process.StandardError.ReadToEndAsync();
            if (await process.StandardOutput.ReadLineAsync().WaitAsync(cancellationToken).ConfigureAwait(false) == "FM Intel is available at http://127.0.0.1:3190/fm-intel.")
            {
                return;
            }
            var failure = (await startupError.ConfigureAwait(false)).Trim();
            throw new InvalidOperationException(string.IsNullOrEmpty(failure)
                ? "The local services stopped before FM Intel was ready. See startup.log."
                : failure);
        }
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        await output.ConfigureAwait(false);
        var message = (await error.ConfigureAwait(false)).Trim();
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(string.IsNullOrEmpty(message)
                ? "The local services stopped before FM Intel was ready. See startup.log."
                : message);
        }
    }

    private string FindLauncher()
    {
        const string launcherName = "start-fm-intel.mjs";
        if (!string.IsNullOrWhiteSpace(workspacePath))
        {
            var configured = Path.GetFullPath(Path.Combine(workspacePath, "fm-intel", launcherName));
            return File.Exists(configured) ? configured
                : throw new FileNotFoundException($"FM Intel startup was not found at {configured}. Check WorkspacePath in the BepInEx config.");
        }

        var assemblyDirectory = Path.GetDirectoryName(typeof(LocalServices).Assembly.Location)!;
        for (var directory = new DirectoryInfo(assemblyDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, "fm-intel", launcherName);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new FileNotFoundException("Set WorkspacePath in BepInEx/config/fmintel.webview.probe.cfg to the FM Intel repository folder.");
    }
}
