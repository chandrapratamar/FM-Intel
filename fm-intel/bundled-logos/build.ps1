param(
    [Parameter(Mandatory)]
    [string] $GraphicsSourceRoot
)

$ErrorActionPreference = 'Stop'
$core = (Resolve-Path -LiteralPath (Join-Path $GraphicsSourceRoot 'crates/fmlibre-core')).Path
$repo = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
$build = Join-Path $repo '.artifacts/fmintel-bundled-logos'
$source = Join-Path $build 'src'
New-Item -Path $source -ItemType Directory -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'main.rs') -Destination (Join-Path $source 'main.rs')

$corePath = $core.Replace('\', '/').Replace('"', '\"')
$manifest = Join-Path $build 'Cargo.toml'
$upstreamLock = Join-Path $GraphicsSourceRoot 'Cargo.lock'
Copy-Item -LiteralPath $upstreamLock -Destination (Join-Path $build 'Cargo.lock')
@"
[package]
name = "fm-intel-bundled-logos"
version = "0.1.0"
edition = "2024"
license = "GPL-3.0-or-later"

[dependencies]
fmlibre-core = { path = "$corePath" }
"@ | Set-Content -LiteralPath $manifest -Encoding utf8NoBOM

cargo build --release --manifest-path $manifest --target-dir (Join-Path $build 'target')
if ($LASTEXITCODE -ne 0) {
    throw 'Building the bundled club crest reader failed.'
}
