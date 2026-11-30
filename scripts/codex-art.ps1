<#
.SYNOPSIS
  Ask Codex to generate UI images from a spec file, using the design image as style reference.
.EXAMPLE
  .\scripts\codex-art.ps1 -Spec ArtSource\UI\_Specs\batch01_common.md
  .\scripts\codex-art.ps1 -Spec ArtSource\UI\_Specs\batch01_common.md -Only "btn_pill_blue.png,icon_gem.png" -Note "Wrong size, regenerate"
#>
param(
    [Parameter(Mandatory)] [string] $Spec,
    [string] $Design = 'ArtSource\UI\_Design\design_v1.png',
    [string] $Only = '',   # comma-separated file names to (re)generate; empty = all
    [string] $Note = ''    # extra feedback for a regeneration round
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
Set-Location $repo

$pkg = Get-AppxPackage OpenAI.Codex
if (-not $pkg) { throw 'Codex app (OpenAI.Codex) is not installed.' }
$cx = Join-Path $pkg.InstallLocation 'app\resources\codex.exe'

$specText = Get-Content $Spec -Raw -Encoding UTF8
$scope = if ($Only) { "Generate ONLY these files (overwrite them): $Only" } else { 'Generate ALL files listed in the spec.' }
$extra = if ($Note) { "Feedback from the reviewer for this round: $Note" } else { '' }

$prompt = @"
You are the image generator for a Unity mobile game UI. The attached image is the approved UI design; match its style (neon purple, glossy, rounded, soft glow) closely.

$scope
$extra

Rules:
- Use your built-in image generation tool for each element. Generate each element on its own (never crop elements out of the attached design; it is too low-resolution).
- After generating, post-process with Python (Pillow/numpy are installed; run python with -P) so that each file:
  * is PNG RGBA with real alpha (remove any solid/checkerboard background; full-screen backgrounds stay opaque),
  * has EXACTLY the pixel size from the spec (fit inside, keep aspect, then pad with transparency; never stretch),
  * contains only that one element, no stray pixels or neighbouring fragments.
- Write only inside the output folder(s) named in the spec. Do not touch anything else in the repo.
- When done, write/update manifest.json in each output folder: a list of {file, width, height, has_alpha, notes}.
- Finally print a short table: file, size, status (ok / problem + reason).

SPEC:
$specText
"@

$log = Join-Path $repo ("ArtSource\UI\_Specs\" + [IO.Path]::GetFileNameWithoutExtension($Spec) + '.log')
# PS 5.1 turns native stderr lines into error records; do not let them abort the run.
$ErrorActionPreference = 'Continue'
# PS 5.1 pipes text to native programs as ASCII by default; send UTF-8 (no BOM).
$OutputEncoding = New-Object System.Text.UTF8Encoding $false
[Console]::OutputEncoding = $OutputEncoding
# '--' ends the multi-value --image option so '-' is read as "prompt from stdin".
$prompt | & $cx exec -C $repo -s workspace-write --image (Join-Path $repo $Design) -- - 2>&1 |
    ForEach-Object { "$_" } | Tee-Object -FilePath $log
exit $LASTEXITCODE
