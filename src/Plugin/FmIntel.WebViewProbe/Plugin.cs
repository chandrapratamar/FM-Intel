using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace FmIntel.WebViewProbe;

[BepInPlugin("fmintel.webview.probe", "FM Intel", "0.3.0")]
public sealed class Plugin : BasePlugin
{
    private WebViewOverlay? _overlay;

    public override void Load()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var workspace = Config.Bind("Local services", "WorkspacePath", "",
            "Repository folder containing fm-intel and the FM API and MCP builds.");
        var node = Config.Bind("Local services", "NodeExecutable", "node.exe",
            "Path to the Node.js executable used to start the FM Intel workspace.");
        _overlay = new WebViewOverlay(Log, new LocalServices(workspace.Value, node.Value));
        Log.LogInfo("FM Intel is ready. Press F7 in the Football Manager window.");
    }

    public override bool Unload()
    {
        _overlay?.Dispose();
        return true;
    }
}
