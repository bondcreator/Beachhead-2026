$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    & $compiler /nologo /target:winexe /optimize+ /platform:x64 /codepage:65001 /win32icon:Beachhead.ico /resource:data.gz /out:Beachhead2026.exe Window.cs View.cs Play.cs Menu.cs Rotors.cs
    if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
} finally {
    Pop-Location
}
