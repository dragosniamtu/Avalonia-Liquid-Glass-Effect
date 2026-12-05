param([switch]$CheckOnly, [switch]$SkipGpu)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path $PSScriptRoot -Parent
Push-Location $root
try {
    $shader = 'DemoApp/Shaders/LiquidGlassSample.glsl'
    $expected = '948FCE85F89CADA2BC4CFE2B309ACD5FE6021760CFD6CAC431CB379698AB838A'
    if (!(Test-Path $shader)) { throw 'The original WPF shader is missing.' }
    if ((Get-FileHash $shader -Algorithm SHA256).Hash -ne $expected) { throw 'The shader differs from the original WPF sample.' }
    [xml]$project = Get-Content 'DemoApp/DemoApp.csproj' -Raw
    if ($project.SelectNodes('//ProjectReference|//Reference|//Import').Count -ne 0) { throw 'Only public NuGet dependencies are allowed.' }
    $refs = @($project.SelectNodes('//PackageReference'))
    $required = @{ 'Avalonia.Desktop' = '12.1.6'; 'Avalonia.Themes.Fluent' = '12.1.6'; 'XamlTemplates.FX.Avalonia' = '1.0.0-preview.1' }
    if ($refs.Count -ne $required.Count) { throw 'Unexpected package references.' }
    foreach ($ref in $refs) {
        if ($required[$ref.Include] -ne $ref.Version) { throw "Unexpected dependency: $($ref.Include) $($ref.Version)" }
    }
    [xml]$config = Get-Content 'NuGet.Config' -Raw
    $feeds = @($config.configuration.packageSources.add)
    if ($feeds.Count -ne 1 -or $feeds[0].value -ne 'https://api.nuget.org/v3/index.json') { throw 'NuGet.org must be the only feed.' }
    Write-Output 'PASS: original shader identity and public-package contract.'
    if ($CheckOnly) { return }
    dotnet restore Avalonia-Liquid-Glass-Effect.slnx --configfile NuGet.Config --locked-mode
    if ($LASTEXITCODE -ne 0) { throw 'Restore failed.' }
    dotnet build Avalonia-Liquid-Glass-Effect.slnx -c Release --no-restore
    if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
    $exe = Join-Path $root 'DemoApp/bin/Release/net10.0-windows10.0.19041.0/DemoApp.exe'
    New-Item artifacts -ItemType Directory -Force | Out-Null
    function Invoke-Check([string]$mode, [string]$name) {
        $report = Join-Path $root "artifacts/$name.json"
        # Clear only the exact report being regenerated; an old pass must not count.
        if (Test-Path -LiteralPath $report) { Remove-Item -LiteralPath $report }
        $arguments = "$mode --report `"$report`""
        $process = Start-Process $exe -ArgumentList $arguments -WorkingDirectory $root -PassThru -WindowStyle Hidden
        if (!$process.WaitForExit(60000)) { $process.Kill(); throw "$name timed out." }
        if (!(Test-Path -LiteralPath $report)) { throw "$name produced no report (exit $($process.ExitCode))." }
        $result = Get-Content -LiteralPath $report -Raw | ConvertFrom-Json
        if ($process.ExitCode -ne 0 -or !$result.passed -or $result.checks.Count -eq 0) { throw "$name failed: $(Get-Content $report -Raw)" }
        Write-Output "PASS: $name ($($result.checks.Count) checks)."
    }
    Invoke-Check '--check-model' 'model'
    if (!$SkipGpu) {
        Invoke-Check '--smoke-test --static' 'gpu'
        Invoke-Check '--smoke-test --static --software' 'software'
    }
} finally { Pop-Location }
