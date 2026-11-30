@echo off
cd /d "%~dp0"

choice /c YN /n /m "Backup Feeding Frenzy 2 save now? (Press Y to continue, N to cancel): "
if errorlevel 2 goto :cancel

powershell -NoProfile -Command "$ts = Get-Date -Format 'yyyyMMdd_HHmmss'; $sub = Get-ChildItem 'HKCU:\SOFTWARE\GameHouse' -ErrorAction SilentlyContinue | Where-Object { $_.PSChildName -like '*2' } | Select-Object -First 1; if ($sub) { $regPath = $sub.Name; $outDir = Join-Path (Get-Location) 'regbackup'; if (!(Test-Path $outDir)) { New-Item -ItemType Directory -Path $outDir | Out-Null }; $outFile = Join-Path $outDir ('FF2_auto_' + $ts + '.reg'); reg export $regPath $outFile /y | Out-Null; Write-Host ('[OK] Saved to: ' + $outFile) -ForegroundColor Green } else { Write-Host '[ERROR] GameHouse registry key not found!' -ForegroundColor Red }"
goto :end

:cancel
echo Backup cancelled.

:end
pause