param(
    [ValidateRange(1, 100)][int]$Bodies = 100,
    [ValidateRange(1, 120)][int]$Warmup = 10,
    [ValidateRange(1, 600)][int]$Seconds = 60,
    [string]$Output = "benchmarks",
    [ValidateSet('fixed', 'sweep')][string]$Camera = 'fixed',
    [ValidateSet('boxes', 'world', 'vehicles')][string]$Scene = 'boxes',
    [ValidateRange(1, 50)][int]$Vehicles = 20
)

$ErrorActionPreference = 'Stop'
if (-not $IsWindows -and $env:OS -ne 'Windows_NT') { throw 'Windows 11 required.' }
Push-Location "$PSScriptRoot/.."
try {
    $sdk = dotnet --version
    if ($LASTEXITCODE -ne 0 -or $sdk -ne '10.0.405') { throw 'SDK 10.0.405 required.' }
    $os = Get-CimInstance Win32_OperatingSystem
    if ($os.Caption -notlike '*Windows 11*') { throw 'Run this benchmark on Windows 11.' }
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'MGCB restore failed.' }
    dotnet restore StrataEngine.slnx --locked-mode
    if ($LASTEXITCODE -ne 0) { throw 'Package restore failed.' }
    dotnet build StrataEngine.slnx -c Release --no-restore
    if ($LASTEXITCODE -ne 0) { throw 'Release build failed.' }
    $runDirectory = Join-Path $Output ("run-{0}-{1}" -f (Get-Date -Format 'yyyyMMdd-HHmmss'), [guid]::NewGuid().ToString('N'))
    $runDirectory = (New-Item -ItemType Directory -Path $runDirectory -Force).FullName
    $commit = git rev-parse HEAD
    if ($LASTEXITCODE -ne 0) { throw 'Could not identify repository commit.' }
    $worktree = @(git status --porcelain)
    if ($LASTEXITCODE -ne 0) { throw 'Could not identify worktree status.' }
    $powerPlan = powercfg /getactivescheme
    if ($LASTEXITCODE -ne 0) { throw 'Could not identify power plan.' }
    [ordered]@{
        timestamp = (Get-Date).ToString('o')
        commit = $commit
        worktree = $worktree
        sdk = $sdk
        scene = $Scene
        cameraMode = if ($Scene -eq 'world') { 'world-route' } elseif ($Scene -eq 'vehicles') { 'vehicle-route' } else { $Camera }
        os = $os | Select-Object Caption, Version, BuildNumber
        cpu = @(Get-CimInstance Win32_Processor | Select-Object Name, NumberOfCores, NumberOfLogicalProcessors)
        graphics = @(Get-CimInstance Win32_VideoController | Select-Object Name, DriverVersion, PNPDeviceID)
        ramBytes = (Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory
        powerPlan = $powerPlan
    } | ConvertTo-Json -Depth 5 | Set-Content -Encoding utf8 -Path (Join-Path $runDirectory 'environment.json')
    if ($Scene -eq 'world') {
        dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --world default --benchmark $runDirectory --warmup $Warmup --seconds $Seconds
    } elseif ($Scene -eq 'vehicles') {
        dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --vehicles $Vehicles --benchmark $runDirectory --warmup $Warmup --seconds $Seconds
    } else {
        dotnet run --project src/Strata.Sandbox/Strata.Sandbox.csproj -c Release --no-build -- --benchmark $runDirectory --bodies $Bodies --warmup $Warmup --seconds $Seconds --camera $Camera
    }
    if ($LASTEXITCODE -ne 0) { throw "Sandbox benchmark failed ($LASTEXITCODE)." }
    if (@(Get-ChildItem -Path $runDirectory -Filter '*.csv').Count -ne 1 -or
        @(Get-ChildItem -Path $runDirectory -Filter '*.json').Count -ne 2) { throw 'Benchmark output incomplete.' }
    Write-Host "Benchmark results: $runDirectory"
} finally {
    Pop-Location
}
