param(
    [string]$Base = 'upstream/main',
    [switch]$InstallHook
)

$ErrorActionPreference = 'Stop'

if ($InstallHook) {
    $hooksDir = (git rev-parse --git-path hooks).Trim()
    if (-not (Test-Path $hooksDir)) { New-Item -ItemType Directory -Path $hooksDir | Out-Null }
    $hookFile = Join-Path $hooksDir 'pre-push'
    $scriptPath = $PSCommandPath -replace '\\', '/'
    $hook = @"
#!/bin/sh
# Installed by check-no-squad-in-upstream.ps1
remote="`$1"
url="`$2"
case "`$remote" in
  upstream) ;;
  *) case "`$url" in
       *larrycaw/ServiceBusExplorer*) exit 0 ;;
     esac ;;
esac
powershell -NoProfile -ExecutionPolicy Bypass -File "$scriptPath"
"@
    [System.IO.File]::WriteAllText($hookFile, ($hook -replace "`r`n", "`n"), (New-Object System.Text.UTF8Encoding($false)))
    Write-Host "Installed pre-push hook: $hookFile"
    exit 0
}

$files = @(git diff "$Base...HEAD" --name-only)
if ($LASTEXITCODE -ne 0) {
    Write-Error "git diff against '$Base' failed (is the remote fetched?)"
    exit 2
}

$offenders = @($files | ForEach-Object { $_ -replace '\\', '/' } | Where-Object {
    $_ -like '.squad/*' -or
    $_ -like '.codex/*' -or
    ($_ -eq 'AGENTS.md' -and ((git show "HEAD:AGENTS.md" 2>$null) -join "`n") -match 'squad:begin') -or
    $_ -like '.github/agents/*' -or
    $_ -like '.github/skills/*' -or
    $_ -like '.github/workflows/squad-*.yml' -or
    $_ -eq '.github/workflows/sync-squad-labels.yml'
})

if ($offenders.Count -gt 0) {
    Write-Host "Squad files found in diff vs ${Base}:" -ForegroundColor Red
    $offenders | ForEach-Object { Write-Host "  $_" }
    exit 1
}

Write-Host "OK: no Squad files in diff vs $Base"
exit 0
