param(
    [string]$Base = 'upstream/main',
    [string]$Target = 'HEAD',
    [switch]$InstallHook
)

$ErrorActionPreference = 'Stop'

if ($InstallHook) {
    $hooksDir = (git rev-parse --git-path hooks).Trim()
    if ($LASTEXITCODE -ne 0) { throw "Run the installer from a Git worktree." }
    if (-not (Test-Path $hooksDir)) { New-Item -ItemType Directory -Path $hooksDir | Out-Null }
    $hookFile = Join-Path $hooksDir 'pre-push'
    $installedScript = Join-Path $hooksDir 'sbe-check-no-squad-in-upstream.ps1'
    $marker = '# Installed by check-no-squad-in-upstream.ps1'
    if ((Test-Path -LiteralPath $hookFile) -and
        -not ((Get-Content -LiteralPath $hookFile -Raw).Contains($marker))) {
        throw "An existing pre-push hook is installed. Add the SBE guard to it manually."
    }
    # Keep the guard available when the working branch does not contain Squad files.
    Copy-Item -LiteralPath $PSCommandPath -Destination $installedScript -Force
    $hook = @'
#!/bin/sh
# Installed by check-no-squad-in-upstream.ps1
remote="$1"
url="$2"
case "$remote" in
  upstream) ;;
  *) case "$url" in
       *larrycaw/ServiceBusExplorer*) exit 0 ;;
     esac ;;
esac

guard=$(dirname "$0")/sbe-check-no-squad-in-upstream.ps1
while read -r local_ref local_oid remote_ref remote_oid; do
  # Deletions have no outgoing object to inspect.
  case "$local_oid" in
    *[!0]*) ;;
    *) continue ;;
  esac
  if command -v pwsh >/dev/null 2>&1; then
    shell=pwsh
  elif command -v powershell >/dev/null 2>&1; then
    shell=powershell
  else
    echo 'SBE pre-push guard requires pwsh or Windows PowerShell.' >&2
    exit 2
  fi
  # Isolate stdin so each invocation leaves the remaining ref lines for the hook.
  "$shell" -NoProfile -NonInteractive -File "$guard" -Target "$local_oid" </dev/null || exit "$?"
done
'@
    [System.IO.File]::WriteAllText($hookFile, ($hook -replace "`r`n", "`n"), (New-Object System.Text.UTF8Encoding($false)))
    if ([Environment]::OSVersion.Platform -ne [PlatformID]::Win32NT) {
        chmod +x -- $hookFile
        if ($LASTEXITCODE -ne 0) { throw "Could not mark the pre-push hook executable." }
    }
    Write-Host "Installed pre-push hook: $hookFile"
    exit 0
}

$baseCommit = git rev-parse --verify --end-of-options "${Base}^{commit}"
if ($LASTEXITCODE -ne 0) { throw "Cannot resolve base '$Base' (is the remote fetched?)" }
$targetCommit = git rev-parse --verify --end-of-options "${Target}^{commit}"
if ($LASTEXITCODE -ne 0) { throw "Cannot resolve target '$Target'" }
$files = @(git diff "$baseCommit...$targetCommit" --name-only)
if ($LASTEXITCODE -ne 0) {
    Write-Error "git diff against '$Base' failed (is the remote fetched?)"
    exit 2
}

$offenders = @($files | ForEach-Object { $_ -replace '\\', '/' } | Where-Object {
    $_ -like '.squad/*' -or
    $_ -like '.codex/*' -or
    ($_ -eq 'AGENTS.md' -and ((git show "${targetCommit}:AGENTS.md" 2>$null) -join "`n") -match 'squad:begin') -or
    $_ -like '.github/agents/*' -or
    $_ -like '.github/skills/*' -or
    $_ -like '.github/workflows/squad-*.yml' -or
    $_ -eq '.github/workflows/sync-squad-labels.yml'
})

if ($offenders.Count -gt 0) {
    Write-Host "Squad files found in $Target vs ${Base}:" -ForegroundColor Red
    $offenders | ForEach-Object { Write-Host "  $_" }
    exit 1
}

Write-Host "OK: no Squad files in diff vs $Base"
exit 0
