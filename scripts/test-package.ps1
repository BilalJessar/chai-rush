param(
    [Parameter(Mandatory)][string]$Archive,
    [Parameter(Mandatory)][string]$Published
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [IO.Compression.ZipFile]::OpenRead($Archive)
try {
    $entries = @{}
    foreach ($file in $zip.Entries) {
        $name = $file.FullName.Replace('\', '/')
        if ($name -match '(^|/)(bin|obj|\.git|\.env|secrets)(/|\.|$)|\.(pdf|key|pem|pfx)$') {
            throw "Unexpected package entry $name"
        }
        $entries[$name] = $file.Length
    }
    foreach ($name in 'Game.Desktop.exe','Game.Desktop.dll','Game.Core.dll','Game.Desktop.deps.json',
        'Game.Desktop.runtimeconfig.json','MonoGame.Framework.dll','SDL2.dll','openal.dll',
        'coreclr.dll','hostfxr.dll','System.Private.CoreLib.dll','LICENSE','CREDITS.md',
        'licenses/MonoGame.txt','licenses/OpenAL-Soft.txt','licenses/nvorbis.txt',
        'licenses/monogame.library.sdl.txt','licenses/monogame.library.openal.txt',
        'licenses/dotnet.txt','licenses/THIRD-PARTY-NOTICES.TXT') {
        if (!$entries[$name]) { throw "Missing or empty file $name" }
    }
    $files = Get-ChildItem -LiteralPath $Published -File -Recurse -Force
    if ($entries.Count -ne $files.Count) { throw 'Publish and ZIP counts differ.' }
    foreach ($file in $files) {
        $name = $file.FullName.Substring($Published.Length + 1).Replace('\', '/')
        if ($entries[$name] -ne $file.Length) { throw "Package mismatch for $name" }
    }
    Write-Output "Verified $($entries.Count) files in the Windows x64 package."
}
finally {
    $zip.Dispose()
}
