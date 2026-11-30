@echo off
chcp 65001 >nul
cd /d "%~dp0"

powershell -NoProfile -Command ^
  "$dir = Join-Path (Get-Location) 'regbackup';" ^
  "if (!(Test-Path $dir)) { Write-Host '[錯誤] 找不到 regbackup 資料夾！' -ForegroundColor Red; exit 1 };" ^
  "$files = @(Get-ChildItem -Path $dir -Filter '*.reg' | Sort-Object LastWriteTime -Descending);" ^
  "if ($files.Count -eq 0) { Write-Host '[錯誤] regbackup 資料夾內沒有任何 .reg 備份檔！' -ForegroundColor Yellow; exit 1 };" ^
  "Write-Host '=== 可還原的《吞食魚 2》存檔備份（由新到舊）===' -ForegroundColor Cyan;" ^
  "for ($i = 0; $i -lt $files.Count; $i++) {" ^
  "  $f = $files[$i];" ^
  "  Write-Host ('[{0}] {1}  (修改時間: {2})' -f ($i + 1), $f.Name, $f.LastWriteTime.ToString('yyyy/MM/dd HH:mm:ss'));" ^
  "};" ^
  "Write-Host '';" ^
  "$sel = Read-Host ('請輸入要還原的編號 (1-' + $files.Count + '，直接按 Enter 取消)');" ^
  "if ([string]::IsNullOrWhiteSpace($sel)) { Write-Host '已取消還原。'; exit 0 };" ^
  "$num = 0;" ^
  "if (![int]::TryParse($sel, [ref]$num) -or $num -lt 1 -or $num -gt $files.Count) { Write-Host '[錯誤] 輸入的編號無效，已取消還原。' -ForegroundColor Red; exit 1 };" ^
  "$target = $files[$num - 1];" ^
  "Write-Host '';" ^
  "Write-Host ('即將還原備份檔：' + $target.Name) -ForegroundColor Yellow;" ^
  "$confirm = Read-Host '確定要覆蓋目前的遊戲存檔嗎？(輸入 Y 確定，其他鍵取消)';" ^
  "if ($confirm -ne 'Y' -and $confirm -ne 'y') { Write-Host '已取消還原。'; exit 0 };" ^
  "reg import $target.FullName | Out-Null;" ^
  "if ($LASTEXITCODE -eq 0) { Write-Host ('[成功] 已完成還原：' + $target.Name) -ForegroundColor Green } else { Write-Host '[錯誤] 匯入登錄檔失敗，請確認檔案格式或權限。' -ForegroundColor Red }"

pause