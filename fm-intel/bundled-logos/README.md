# FM Intel bundled graphics

Build the standalone reader in PowerShell with a local [FMLibreEditor](https://github.com/tozmoz/FMLibreEditor) 0.5.7 source checkout.

```powershell
& ./fm-intel/bundled-logos/build.ps1 -GraphicsSourceRoot 'C:/Source/GraphicsReaderSource'
```

FM Intel checks installed graphics packs first. If a crest or player portrait is missing, the reader opens the installed game's Addressables catalog and returns the PNG on stdout. It runs as a separate GPL-3.0-or-later executable linked to FMLibreEditor's `fmlibre-core`. It needs neither the editor app nor a copy of the game's assets.

The development app finds the reader in `.artifacts/fmintel-bundled-logos/target/release`. Set `FM_INTEL_BUNDLED_LOGO_READER` to use another executable location or `FM_INTEL_GAME_DIR` to point to a custom FM27 installation when running the app outside the F7 host.

FM Intel searches the FM27 Documents graphics folder, including the OneDrive Documents location. Set `FM_INTEL_GRAPHICS_DIR` to a custom graphics folder containing the facepack's `config.xml` or its parent folder.
