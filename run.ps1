# Starts the app inside the .NET 10 container at http://localhost:5100
# Usage:  .\run.ps1          (press Ctrl+C to stop)
#         .\run.ps1 -Detach  (runs in the background; stop with: docker stop forecourt)
param([switch]$Detach)
. "$PSScriptRoot\docker-dev.ps1"
Assert-DockerRunning

docker rm -f forecourt *> $null
$mode = if ($Detach) { '-d' } else { '--init' }

docker run --rm $mode --name forecourt `
    -p 127.0.0.1:5100:5100 `
    -e ASPNETCORE_ENVIRONMENT=Development `
    -v "${Root}:/repo:ro" `
    -v forecourt-nuget:/root/.nuget/packages `
    $Image bash -c "$(Get-CopySourceCommand) && dotnet run --project QueueSimulator.Api -c Release --no-launch-profile -- --urls http://0.0.0.0:5100"

if ($Detach) { Write-Host 'Starting at http://localhost:5100 (first start takes about a minute). Stop with: docker stop forecourt' }
exit $LASTEXITCODE
