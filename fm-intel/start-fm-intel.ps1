$ErrorActionPreference = 'Stop'

$repo = Split-Path -Parent $PSScriptRoot
$localNode = Join-Path $repo '.artifacts/fmintel-phase1/runtime/node.exe'
$node = if (Test-Path -LiteralPath $localNode) { $localNode } else { (Get-Command node -ErrorAction Stop).Source }
& $node (Join-Path $PSScriptRoot 'start-fm-intel.mjs')
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
