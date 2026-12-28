$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
Push-Location $PSScriptRoot
try {
    dotnet build --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Falha na compilação.' }

    $valid = @(dotnet run --no-build -- exemplos/conferido.csv)
    if ($LASTEXITCODE -ne 0 -or ($valid -join ' ') -notmatch '2 de 2') {
        throw 'O exemplo válido não passou.'
    }

    $invalid = @(dotnet run --no-build -- exemplos/divergencias.csv)
    if ($LASTEXITCODE -ne 1 -or $invalid.Count -ne 4 -or
        ($invalid -join ' ') -notmatch '2\.619,25|2619,25') {
        throw 'As divergências esperadas não apareceram.'
    }

    $malformed = @(dotnet run --no-build -- exemplos/inexistente.csv 2>&1)
    if ($LASTEXITCODE -ne 2 -or ($malformed -join ' ') -notmatch 'CSV') {
        throw 'Arquivo inexistente não foi identificado.'
    }

    Write-Output 'Validador verificado: sucesso, divergências e erro de entrada.'
}
finally {
    Pop-Location
}
exit 0
