@echo off
cd /d "%~dp0"

powershell -NoProfile -Command ^
  "$dir = Join-Path (Get-Location) 'regbackup';" ^
  "if (!(Test-Path $dir)) { Write-Host '[ERROR] regbackup folder not found!' -ForegroundColor Red; exit 1 };" ^
  "$files = @(Get-ChildItem -Path $dir -Filter '*.reg' | Sort-Object LastWriteTime -Descending);" ^
  "if ($files.Count -eq 0) { Write-Host '[ERROR] No .reg backup files found in regbackup!' -ForegroundColor Yellow; exit 1 };" ^
  "Write-Host '=== Available Feeding Frenzy 2 Backups (Newest First) ===' -ForegroundColor Cyan;" ^
  "for ($i = 0; $i -lt $files.Count; $i++) {" ^
  "  $f = $files[$i];" ^
  "  Write-Host ('[{0}] {1}  (Modified: {2})' -f ($i + 1), $f.Name, $f.LastWriteTime.ToString('yyyy/MM/dd HH:mm:ss'));" ^
  "};" ^
  "Write-Host '';" ^
  "$sel = Read-Host ('Enter backup number to restore (1-' + $files.Count + ', or press Enter to cancel)');" ^
  "if ([string]::IsNullOrWhiteSpace($sel)) { Write-Host 'Restore cancelled.'; exit 0 };" ^
  "$num = 0;" ^
  "if (![int]::TryParse($sel, [ref]$num) -or $num -lt 1 -or $num -gt $files.Count) { Write-Host '[ERROR] Invalid number. Restore cancelled.' -ForegroundColor Red; exit 1 };" ^
  "$target = $files[$num - 1];" ^
  "Write-Host '';" ^
  "Write-Host ('Selected backup: ' + $target.Name) -ForegroundColor Yellow;" ^
  "$confirm = Read-Host 'Overwrite current game save with this backup? (Type Y to confirm, any other key to cancel)';" ^
  "if ($confirm -ne 'Y' -and $confirm -ne 'y') { Write-Host 'Restore cancelled.'; exit 0 };" ^
  "reg import $target.FullName | Out-Null;" ^
  "if ($LASTEXITCODE -eq 0) { Write-Host ('[OK] Successfully restored: ' + $target.Name) -ForegroundColor Green } else { Write-Host '[ERROR] Failed to import registry file. Check permissions or file format.' -ForegroundColor Red }"

pause