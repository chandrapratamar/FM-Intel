param(
    [Parameter(Mandatory)] [string] $FM27Dir,
    [Parameter(Mandatory)] [string] $GraphicsSourceRoot,
    [Parameter(Mandatory)] [string] $NodeExe,
    [Parameter(Mandatory)] [string] $InnoCompiler
)

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
$starter = Join-Path $repo 'fm-intel/starter'
$node = (Resolve-Path -LiteralPath $NodeExe).Path
$nodeLicense = Join-Path (Split-Path -Parent $node) 'LICENSE'
$inno = (Resolve-Path -LiteralPath $InnoCompiler).Path
$game = (Resolve-Path -LiteralPath $FM27Dir).Path
$graphicsUpstream = (Resolve-Path -LiteralPath $GraphicsSourceRoot).Path
if ((Get-FileHash -LiteralPath $node).Hash -ne '86fc4785327db5f5c7558dc6156c543b433c313e813a222e088086222ab4afa6') {
    throw 'The release expects the official Node.js 24.22.3 Windows x64 node.exe.'
}
if (!(Test-Path -LiteralPath $nodeLicense -PathType Leaf)) { throw 'Place the Node.js LICENSE next to node.exe.' }

$output = (New-Item -ItemType Directory -Path (Join-Path $repo '.artifacts/fmintel-dist') -Force).FullName
$work = (New-Item -ItemType Directory -Path (Join-Path $output ('release-' + [Guid]::NewGuid()))).FullName
$payload = Join-Path $work 'payload'
$build = Join-Path $work 'build'
$runtime = Join-Path $payload 'BepInEx/FMIntel'
$overlay = Join-Path $payload 'BepInEx/plugins/FMIntel.WebViewProbe'
$bridge = Join-Path $payload 'BepInEx/plugins/MCPFM'
foreach ($folder in @($runtime, $overlay, $bridge, (Join-Path $runtime 'node'), (Join-Path $runtime 'graphics'))) {
    New-Item -ItemType Directory -Path $folder -Force | Out-Null
}

function Invoke-BuildCommand([string] $Command, [string[]] $Flags) {
    & $Command @Flags
    if ($LASTEXITCODE -ne 0) { throw "$Command failed with exit code $LASTEXITCODE." }
}

function Copy-ReleaseTree([string] $Source, [string] $Destination) {
    robocopy $Source $Destination /E /XJ /XF '.env*' /NFL /NDL /NJH /NJS /NP /R:1 /W:1 | Out-Host
    if ($LASTEXITCODE -ge 8) { throw "Could not copy $Source." }
}

Invoke-BuildCommand dotnet @('publish', (Join-Path $repo 'src/FootballManager/FootballManager.Api'), '-c', 'Release',
    '-r', 'win-x64', '--self-contained', 'true', '-p:DebugType=None', '-o', (Join-Path $runtime 'api'))
Invoke-BuildCommand dotnet @('publish', (Join-Path $repo 'src/McpServer'), '-c', 'Release',
    '-r', 'win-x64', '--self-contained', 'true', '-p:DebugType=None', '-o', (Join-Path $runtime 'mcp'))
foreach ($plugin in @('FootballManager.Plugin', 'FmIntel.WebViewProbe')) {
    Invoke-BuildCommand dotnet @('build', (Join-Path $repo "src/Plugin/$plugin"), '-c', 'Release',
        '-p:SkipDeploy=true', "-p:FM27Dir=$game", '--artifacts-path', $build)
}
Copy-Item -LiteralPath (Join-Path $build 'bin/FootballManager.Plugin/release/FootballManager.Plugin.dll') -Destination $bridge
foreach ($file in @('FmIntel.WebViewProbe.dll', 'Microsoft.Web.WebView2.Core.dll', 'WebView2Loader.dll')) {
    Copy-Item -LiteralPath (Join-Path $build "bin/FmIntel.WebViewProbe/release/$file") -Destination $overlay
}
Copy-Item -LiteralPath $node,$nodeLicense -Destination (Join-Path $runtime 'node')
Copy-Item -LiteralPath (Join-Path $repo 'fm-intel/start-fm-intel.mjs') -Destination $runtime
Copy-Item -LiteralPath (Join-Path $repo 'LICENSE'),(Join-Path $PSScriptRoot 'INSTALL.md') -Destination $runtime

$notices = Join-Path $runtime 'notices'
$nuget = (dotnet nuget locals global-packages --list) -replace '^[^:]+:\s*', ''
foreach ($service in @('api/FootballManager.Api', 'mcp/McpServer')) {
    $configuration = Get-Content -LiteralPath (Join-Path $runtime "$service.runtimeconfig.json") -Raw | ConvertFrom-Json
    foreach ($framework in $configuration.runtimeOptions.includedFrameworks) {
        $package = "$($framework.name.ToLowerInvariant()).runtime.win-x64"
        $destination = (New-Item -ItemType Directory -Path (Join-Path $notices "$package/$($framework.version)") -Force).FullName
        Get-ChildItem -LiteralPath (Join-Path $nuget "$package/$($framework.version)") -File |
            Where-Object Name -Match '^(LICENSE|THIRD-PARTY-NOTICES)' |
            Copy-Item -Destination $destination
    }
}
$overlayProject = [xml](Get-Content -LiteralPath (Join-Path $repo 'src/Plugin/FmIntel.WebViewProbe/FmIntel.WebViewProbe.csproj') -Raw)
$webview = $overlayProject.SelectSingleNode("//PackageReference[@Include='Microsoft.Web.WebView2']").Version
$destination = (New-Item -ItemType Directory -Path (Join-Path $notices 'WebView2') -Force).FullName
Get-ChildItem -LiteralPath (Join-Path $nuget "microsoft.web.webview2/$webview") -File |
    Where-Object Name -Match '^(LICENSE|NOTICE)' |
    Copy-Item -Destination $destination

# Build with a placeholder and omit all environment files from the traced server.
$buildEnvironment = @{
    FM_INTEL_RELEASE_BUILD = '1'; NEXT_TELEMETRY_DISABLED = '1'; THESYS_API_KEY = 'release-build-placeholder'
    APP_ID = 'fm-intel'; DEMO_USER_ID = 'demo-user'; VERCEL = $null
}
$previousEnvironment = @{}
Push-Location $starter
try {
    foreach ($name in $buildEnvironment.Keys) {
        $previousEnvironment[$name] = [Environment]::GetEnvironmentVariable($name)
        [Environment]::SetEnvironmentVariable($name, $buildEnvironment[$name])
    }
    Invoke-BuildCommand $node @('node_modules/next/dist/bin/next', 'build')
} finally {
    foreach ($name in $previousEnvironment.Keys) {
        [Environment]::SetEnvironmentVariable($name, $previousEnvironment[$name])
    }
    Pop-Location
}
$web = Join-Path $runtime 'web'
$nextOutput = Join-Path $starter '.next-release'
Copy-ReleaseTree (Join-Path $nextOutput 'standalone') $web
Copy-ReleaseTree (Join-Path $nextOutput 'static') (Join-Path $web '.next-release/static')
Copy-ReleaseTree (Join-Path $starter 'public') (Join-Path $web 'public')
if (!(Test-Path -LiteralPath (Join-Path $web 'server.js'))) { throw 'Next standalone server was not built.' }
$webModules = Join-Path $web 'node_modules'
Get-ChildItem -LiteralPath $webModules -Filter 'package.json' -File -Recurse | ForEach-Object {
    $relative = [IO.Path]::GetRelativePath($webModules, $_.DirectoryName)
    $dependency = Join-Path $starter "node_modules/$relative"
    if (Test-Path -LiteralPath $dependency -PathType Container) {
        Get-ChildItem -LiteralPath $dependency -File |
            Where-Object Name -Match '^(LICENSE|LICENCE|COPYING|NOTICE)(\.|$)' |
            ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $webModules "$relative/$($_.Name)") }
    }
}

# The graphics reader is a separate GPL program. Build it from the corresponding source we ship.
$graphicsSource = Join-Path $runtime 'graphics/source'
$graphicsCrates = Join-Path $graphicsSource 'crates'
$reader = Join-Path $graphicsSource 'reader/src'
New-Item -ItemType Directory -Path $graphicsCrates,$reader -Force | Out-Null
foreach ($crate in @('fmlibre-core', 'fmlibre-mem')) {
    Copy-ReleaseTree (Join-Path $graphicsUpstream "crates/$crate") (Join-Path $graphicsCrates $crate)
}
Copy-ReleaseTree (Join-Path $graphicsUpstream 'profiles/fm27') (Join-Path $graphicsSource 'profiles/fm27')
Copy-Item -LiteralPath (Join-Path $graphicsUpstream 'LICENSE'),(Join-Path $graphicsUpstream 'Cargo.lock') -Destination $graphicsSource
$upstreamManifest = Get-Content -LiteralPath (Join-Path $graphicsUpstream 'Cargo.toml') -Raw
$upstreamManifest -replace '(?m)^members = .*$', 'members = ["crates/fmlibre-core", "crates/fmlibre-mem", "reader"]' |
    Set-Content -LiteralPath (Join-Path $graphicsSource 'Cargo.toml') -Encoding utf8
@'
[package]
name = "fm-intel-bundled-logos"
version = "0.1.0"
edition.workspace = true
license.workspace = true

[dependencies]
fmlibre-core.workspace = true
'@ | Set-Content -LiteralPath (Join-Path $graphicsSource 'reader/Cargo.toml') -Encoding utf8
Copy-Item -LiteralPath (Join-Path $repo 'fm-intel/bundled-logos/main.rs') -Destination $reader
Invoke-BuildCommand cargo @('build', '--release', '--manifest-path', (Join-Path $graphicsSource 'Cargo.toml'),
    '--target-dir', (Join-Path $build 'graphics'))
Copy-Item -LiteralPath (Join-Path $build 'graphics/release/fm-intel-bundled-logos.exe') -Destination (Join-Path $runtime 'graphics')

# Next's generated filenames can exceed Inno Setup's source path limit in a nested checkout.
$usedDrives = [IO.DriveInfo]::GetDrives().Name
$payloadDrive = 90..68 | ForEach-Object { '{0}:' -f [char]$_ } |
    Where-Object { "$_\" -notin $usedDrives } | Select-Object -First 1
if (!$payloadDrive) { throw 'An unused drive letter is required to compile the installer.' }
Invoke-BuildCommand subst.exe @($payloadDrive, $payload)
try {
    Invoke-BuildCommand $inno @("/DPayload=$payloadDrive", "/DReleaseOutput=$output", (Join-Path $PSScriptRoot 'FM-Intel.iss'))
} finally {
    Invoke-BuildCommand subst.exe @($payloadDrive, '/d')
}
$installer = Join-Path $output 'FM-Intel-0.3.0-Windows-x64-Setup.exe'
if (!(Test-Path -LiteralPath $installer)) { throw 'Inno Setup did not produce the installer.' }
(Get-FileHash -LiteralPath $installer -Algorithm SHA256).Hash.ToLowerInvariant() + '  ' + (Split-Path -Leaf $installer) |
    Set-Content -LiteralPath (Join-Path $output 'FM-Intel-0.3.0-Windows-x64-Setup.sha256') -Encoding ascii
Write-Host "Installer: $installer"
Write-Host "Payload: $payload"
