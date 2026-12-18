#requires -Version 5.1
param(
    [string]$Iscc = "ISCC.exe",
    [string]$Runtime = '8.0.34'
)
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    $compiler = (Get-Command $Iscc -CommandType Application).Source
    $out = Join-Path (Get-Location) 'dist'
    $app = Join-Path $out 'TrayLoom'
    if (Test-Path -LiteralPath $app) {
        throw 'Move the existing dist\TrayLoom folder before building to avoid packaging stale files.'
    }
    dotnet publish App/App.csproj -c Release -r win-x64 --self-contained true -o $app `
        -p:RuntimeFrameworkVersion=$Runtime -p:DebugType=None -p:DebugSymbols=false
    if ($LASTEXITCODE) { throw 'dotnet publish failed' }

    $packages = (dotnet nuget locals global-packages --list) -replace '^global-packages:\s*',''
    $runtimePath = Join-Path $packages "microsoft.netcore.app.runtime.win-x64\$Runtime"
    Copy-Item "$runtimePath\LICENSE.TXT" "$app\DOTNET-LICENSE.txt"
    Copy-Item "$runtimePath\THIRD-PARTY-NOTICES.TXT" $app
    Copy-Item "$packages\microsoft.windowsdesktop.app.runtime.win-x64\$Runtime\LICENSE" "$app\WINDOWSDESKTOP-LICENSE.txt"
    Copy-Item README.md $app
    Copy-Item LICENSE.md,CONTRIBUTING.md,CODE_OF_CONDUCT.md,SECURITY.md,CHECKS.md $app
    Copy-Item docs/guide.ru.md -Destination (New-Item -ItemType Directory -Path "$app/docs").FullName
    Copy-Item installer/Privacy.*.txt -Destination (New-Item -ItemType Directory -Path "$app/installer").FullName
    & $compiler /Q installer/TrayLoom.iss
    if ($LASTEXITCODE) { throw 'Inno Setup compilation failed' }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip = Join-Path $out 'TrayLoom-x64.zip'
    [IO.Compression.ZipFile]::CreateFromDirectory($app,$zip,[IO.Compression.CompressionLevel]::Optimal,$true)
    $hashes = Get-FileHash "$out\TrayLoom-Setup-x64.exe",$zip -Algorithm SHA256
    $hashes | ForEach-Object { $_.Hash.ToLowerInvariant() + '  ' + (Split-Path $_.Path -Leaf) } |
        Set-Content "$out\SHA256SUMS.txt" -Encoding ascii
    Get-Content "$out\SHA256SUMS.txt"
}
finally { Pop-Location }
