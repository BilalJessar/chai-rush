$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root = Split-Path -Parent $PSScriptRoot
$dist = Join-Path $root 'dist'
$stage = Join-Path $dist ('publish-' + [guid]::NewGuid().ToString('N'))
$archive = Join-Path $dist 'ChaiRush-win-x64.zip'

Push-Location $root
try {
    # Use a fresh directory so a previous build cannot contribute obsolete DLLs.
    dotnet publish Game.Desktop/Game.Desktop.csproj -c Release -r win-x64 --self-contained true -o $stage
    if ($LASTEXITCODE) { throw 'Windows publish failed.' }

    Copy-Item -LiteralPath 'LICENSE','CREDITS.md' -Destination $stage
    Copy-Item -LiteralPath 'licenses' -Destination $stage -Recurse
    $assets = Get-Content Game.Desktop/obj/project.assets.json -Raw | ConvertFrom-Json
    $packages = @($assets.packageFolders.PSObject.Properties.Name)[0]
    $deps = Get-Content (Join-Path $stage 'Game.Desktop.deps.json') -Raw | ConvertFrom-Json
    $runtime = $deps.libraries.PSObject.Properties.Name |
        Where-Object { $_ -like 'runtimepack.Microsoft.NETCore.App.Runtime.win-x64/*' }
    $runtimePath = Join-Path $packages ($runtime -replace '^runtimepack\.', '')
    Copy-Item -LiteralPath (Join-Path $runtimePath 'LICENSE.TXT') -Destination (Join-Path $stage 'licenses/dotnet.txt')
    Copy-Item -LiteralPath (Join-Path $runtimePath 'THIRD-PARTY-NOTICES.TXT') -Destination (Join-Path $stage 'licenses')
    $notices = @{
        'monogame.library.sdl' = 'LICENSE.txt'
        'monogame.library.openal' = 'LICENSE'
        'nvorbis' = 'LICENSE'
    }
    foreach ($name in $notices.Keys) {
        $package = $assets.libraries.PSObject.Properties.Value.path |
            Where-Object { $_ -like "$name/*" }
        $source = Join-Path $packages "$package/$($notices[$name])"
        Copy-Item -LiteralPath $source -Destination (Join-Path $stage "licenses/$name.txt")
    }

    $tempZip = "$stage.zip"
    [IO.Compression.ZipFile]::CreateFromDirectory($stage, $tempZip)
    & (Join-Path $PSScriptRoot 'test-package.ps1') -Archive $tempZip -Published $stage
    Move-Item -LiteralPath $tempZip -Destination $archive -Force
    Write-Output "Created $archive"
}
finally {
    Pop-Location
    if (Test-Path -LiteralPath $stage) {
        $target = (Resolve-Path -LiteralPath $stage).Path
        if ((Split-Path -Parent $target) -eq $dist -and (Split-Path -Leaf $target) -match '^publish-[a-f0-9]{32}$') {
            Remove-Item -LiteralPath $target -Recurse -Force
        }
    }
}
