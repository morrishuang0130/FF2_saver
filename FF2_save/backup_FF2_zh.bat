@echo off
chcp 65001 >nul
cd /d "%~dp0"

choice /c YN /n /m "確定要備份《吞食魚 2》存檔嗎？(請按 Y 繼續，按 N 取消)："
if errorlevel 2 goto :cancel

powershell -NoProfile -Command "$ts = Get-Date -Format 'yyyyMMdd_HHmmss'; $sub = Get-ChildItem 'HKCU:\SOFTWARE\GameHouse' -ErrorAction SilentlyContinue | Where-Object { $_.PSChildName -like '*2' } | Select-Object -First 1; if ($sub) { $regPath = $sub.Name; $outDir = Join-Path (Get-Location) 'regbackup'; if (!(Test-Path $outDir)) { New-Item -ItemType Directory -Path $outDir | Out-Null }; $outFile = Join-Path $outDir ('FF2_auto_' + $ts + '.reg'); reg export $regPath $outFile /y | Out-Null; Write-Host ('[成功] 存檔已備份為：' + $outFile) -ForegroundColor Green } else { Write-Host '[錯誤] 找不到《吞食魚 2》登錄檔機碼！' -ForegroundColor Red }"
goto :end

:cancel
echo 已取消備份。

:end
pause