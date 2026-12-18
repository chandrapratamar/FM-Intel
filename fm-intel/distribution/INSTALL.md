# FM Intel for Football Manager 27

FM Intel runs inside Football Manager 27 on Windows x64.

1. Install [BepInEx 6 for Windows x64 IL2CPP](https://builds.bepinex.dev/projects/bepinex_be/791) in the folder containing `fm.exe`. Start FM27 once and let BepInEx finish preparing the game, then close FM27. Install [Microsoft Edge WebView2 Evergreen Runtime](https://developer.microsoft.com/microsoft-edge/webview2/#download-section) if Setup prompts for it.
2. Run `FM-Intel-0.3.0-Windows-x64-Setup.exe` and select your FM27 folder. Steam users can find it under **Manage → Browse local files**.
3. Launch FM27, load your save, and press **F7**. The first open starts the bundled services. Press **F7** again to hide FM Intel.
4. To run an analysis, choose **Set up OpenUI** in the FM Intel header and enter your own [OpenUI Cloud](https://www.openui.com/) API key. Fixture and tactic reads are available before setup. Clicking an analysis button sends the relevant squad or fixture data to the OpenUI Gateway.

FM Intel uses the bundled Node.js and .NET runtimes. API keys are saved locally under `%LOCALAPPDATA%\FMIntel\openui.key` for your Windows account. If startup fails, select **Open logs** on the startup panel or open `%LOCALAPPDATA%\FMIntel\Logs`. The default local ports are 3190, 5120 and 5121. Builds of the MCPFM bridge already present in the standard plugin directory are preserved. FM Intel 0.3.0 ships with MCPFM Bridge 0.13.1.

Close FM27 before updating or uninstalling via Windows **Installed apps**. Your game, BepInEx, and per-user FM Intel settings are kept. The source for the separate GPL graphics reader is included in `BepInEx\FMIntel\graphics\source`. To rebuild it, run `cargo build --release` from that directory.
