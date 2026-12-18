# FM Intel

FM Intel is an in-game assistant for Football Manager 27. Press **F7** to open it over your live save. OpenUI streams analysis into interactive formations, opponent briefings, and recruitment profiles.

Built for the **Burn The Chat Wildcard** track. OpenUI renders inside FM27's game window.

## What you can do

- **Tactic Builder** — build around your available squad or improve the active tactic. Compare in-possession and out-of-possession shapes, then review the target slot and changes before applying.
- **Next Opponent** — see the next fixture, analyse the opposition, and choose which adjustments to apply. Preview the expected XI and see the verified result of your changes.
- **Transfer Room** — find gaps in the squad, edit recruitment filters before searching, compare players, and review shortlist additions before confirming.

Opening FM Intel refreshes the fixture and tactic slots. AI analysis runs when you press an analysis button. Pressing F7 again hides the workspace and preserves your draft.

## Install on Windows

1. Install BepInEx 6 for Windows x64 IL2CPP in the FM27 folder. Launch FM27 once so BepInEx can prepare the game, then close it. See the [installation guide](fm-intel/distribution/INSTALL.md) for WebView2 and troubleshooting.
2. Download the Windows x64 setup executable from the **Releases** tab and choose the game folder containing `fm.exe`. The installer bundles the Node.js and .NET runtimes.
3. Launch FM27, load a save, and press **F7**. Select **Set up OpenUI** and enter your own OpenUI API key when you want to run analysis.

Analysis sends the relevant squad or fixture data to the OpenUI Gateway. The key is stored for your Windows user account.

## How it works

The BepInEx companion embeds the OpenUI workspace in WebView2. On first open, the plugin starts the private Next.js server and the FootballManagerMCP services. MCP reads the game and executes actions after confirmation. OpenUI Lang describes each generated workspace while the application validates target slots, allowed settings, and readback from FM.

- [OpenUI workspace and MCP client](fm-intel/starter/src/app/fm-intel)
- [F7 WebView2 companion](src/Plugin/FmIntel.WebViewProbe)
- [Release build and installer](fm-intel/distribution)

## Build and test

The existing FootballManagerMCP setup is documented in the [upstream project guide](MCPFM-README.md). For the FM Intel Windows installer, use .NET SDK 10, Rust, Inno Setup 6, the official Node.js 24.22.3 Windows x64 binary with its `LICENSE`, and the [graphics reader build dependency](fm-intel/bundled-logos/README.md). The plugin build also needs an FM27 installation that has run with BepInEx.

Run `npm ci` in `fm-intel/starter`, then run this from the repo root in PowerShell:

```powershell
& .\fm-intel\distribution\Build-Release.ps1 `
  -FM27Dir 'C:\Games\Football Manager 27' `
  -GraphicsSourceRoot 'C:\Source\GraphicsReaderSource' `
  -NodeExe 'C:\Tools\Node\node.exe' `
  -InnoCompiler 'C:\Tools\Inno Setup 6\ISCC.exe'
```

The installer and SHA-256 checksum are written under `.artifacts/fmintel-dist`. The build uses a placeholder OpenUI key and excludes local environment files from the package.

Run the backend tests with `dotnet test tests/FootballManager.Tests` and the launcher test with `node --test fm-intel/start-fm-intel.test.mjs`.

## Credits

FM Intel builds on [FootballManagerMCP](https://github.com/FootballManagerMCP/FootballManagerMCP) and [OpenUI](https://www.openui.com/). See the [MIT license](LICENSE) for the MCPFM code.
