param(
    [Parameter(Mandatory)] [string] $GamePath,
    [string] $GodotPath,
    [string] $DotnetPath,
    [string] $BaseLibPath
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$toolRoot = Join-Path $projectRoot '.sts2-tools'
$manifest = Join-Path $projectRoot 'RudeusGreyrat.json'
$version = (Get-Content -LiteralPath $manifest -Raw | ConvertFrom-Json).version
$buildRoot = Join-Path $toolRoot "builds\$version"
$output = Join-Path $buildRoot 'RudeusGreyrat'
$dotnetRoot = Join-Path $toolRoot 'dotnet'
$localDotnet = Join-Path $dotnetRoot 'dotnet.exe'
$localGodot = Join-Path $toolRoot 'godot-official-mirror'
$modDirectory = Join-Path $GamePath 'mods'

if (-not $DotnetPath) {
    $DotnetPath = if (Test-Path -LiteralPath $localDotnet) { $localDotnet } else { (Get-Command dotnet).Source }
}
if (-not $GodotPath -and (Test-Path -LiteralPath $localGodot)) {
    $GodotPath = Get-ChildItem -LiteralPath $localGodot -Recurse -File -Filter '*console.exe' |
        Select-Object -First 1 -ExpandProperty FullName
}
if (-not $GodotPath -or -not (Test-Path -LiteralPath $GodotPath -PathType Leaf)) {
    throw 'Pass the Godot 4.5.1 .NET console executable with -GodotPath.'
}
if (-not $BaseLibPath) {
    $localBaseLib = Join-Path $toolRoot 'baselib-runtime'
    $BaseLibPath = if (Test-Path -LiteralPath (Join-Path $localBaseLib 'BaseLib.dll')) {
        $localBaseLib
    } else {
        Join-Path $modDirectory 'BaseLib'
    }
}
$GamePath = (Resolve-Path -LiteralPath $GamePath).Path
$BaseLibPath = (Resolve-Path -LiteralPath $BaseLibPath).Path
$DotnetPath = (Resolve-Path -LiteralPath $DotnetPath).Path
$GodotPath = (Resolve-Path -LiteralPath $GodotPath).Path
$env:DOTNET_ROOT = Split-Path -Parent $DotnetPath
$env:PATH = "$env:DOTNET_ROOT;$env:PATH"
$env:DOTNET_CLI_HOME = $toolRoot
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
$env:NUGET_PACKAGES = Join-Path $toolRoot 'nuget-packages'

& $DotnetPath build (Join-Path $projectRoot 'RudeusGreyrat.csproj') -c Release "-p:Sts2GameDir=$GamePath" "-p:BaseLibDir=$BaseLibPath" -p:NuGetAudit=false --ignore-failed-sources
if ($LASTEXITCODE -ne 0) { throw 'C# build failed' }

New-Item -ItemType Directory -Path $output -Force | Out-Null
$pack = Join-Path $output 'RudeusGreyrat.pck'
$resources = Join-Path $projectRoot 'Resources'
$packProject = Join-Path $PSScriptRoot 'pack'
$importProject = Join-Path $buildRoot 'asset-import'
$importInput = Join-Path $importProject 'sprites'
$packedArt = Join-Path $buildRoot 'packed-art'
New-Item -ItemType Directory -Path $importInput, $packedArt -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $packProject 'project.godot') -Destination $importProject
$images = Get-ChildItem -LiteralPath (Join-Path $resources 'art') -Filter '*.png' -File
foreach ($image in $images) { Copy-Item -LiteralPath $image.FullName -Destination $importInput }
& $GodotPath --headless --editor --import --path $importProject --log-file (Join-Path $buildRoot 'asset-import.log')
if ($LASTEXITCODE -ne 0) { throw 'Godot texture import failed' }
foreach ($image in $images) {
    $importFile = Join-Path $importInput ($image.Name + '.import')
    $imported = Select-String -LiteralPath $importFile -Pattern '^path="res://(?<resource>[^\"]+\.ctex)"$' | Select-Object -First 1
    if (-not $imported) { throw "Missing Godot texture import for $($image.Name)" }
    $texture = Join-Path $importProject $imported.Matches[0].Groups['resource'].Value
    Copy-Item -LiteralPath $texture -Destination (Join-Path $packedArt ($image.BaseName + '.ctex'))
}
& $GodotPath --headless --path $packProject --log-file (Join-Path $buildRoot 'pack.log') --script res://pack.gd -- $resources $pack $packedArt
if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $pack -PathType Leaf)) { throw 'Resource packaging failed' }

Copy-Item -LiteralPath (Join-Path $projectRoot 'bin\Release\net9.0\RudeusGreyrat.dll'), $manifest -Destination $output
Get-ChildItem -LiteralPath $output -File | Select-Object Name, Length
