# Feeding Frenzy 2 Save Manager / 《吞食魚 2》存檔備份與還原工具

## [Overview / 簡介]
EN: Manage, back up, and restore Feeding Frenzy 2 registry saves stored under `HKCU\SOFTWARE\GameHouse` via a standalone GUI app (`FF2_SaveManager.exe`) or lightweight batch scripts.\
ZH: 透過獨立圖形介面程式（`FF2_SaveManager.exe`）或輕量級批次檔，管理、備份與還原《吞食魚 2》位於登錄檔 `HKCU\SOFTWARE\GameHouse` 下的遊戲存檔進度。

## [Game Install / 遊戲安裝]
Don't have Feeding Frenzy 2 yet? Get it [here](https://mega.nz/file/MqxAUC5I#mfhA47RXYx0Ffsd7tp0YBCX7DvtmNM2wNBr7-IoXXEo)!

你沒有《吞食魚 2》嗎？它就在[這裡](https://mega.nz/file/MqxAUC5I#mfhA47RXYx0Ffsd7tp0YBCX7DvtmNM2wNBr7-IoXXEo)！

## [Folder Structure / 資料夾結構]
- `FF2_SaveManager.exe` : Standalone GUI Save Manager (Bilingual: EN / ZH) / 獨立視窗版存檔管理器（內建中英雙語切換）
- `FF2_SaveManager.cs` : C# source code for building the GUI app / 視窗版程式的 C# 原始碼
- `backup_FF2_en.bat` : CLI Backup script (English UI) / 命令列自動備份腳本（英文介面）
- `backup_FF2_zh.bat` : CLI Backup script (Chinese UI) / 命令列自動備份腳本（中文介面）
- `restore_FF2_en.bat` : CLI Restore script (English UI) / 命令列還原腳本（英文介面）
- `restore_FF2_zh.bat` : CLI Restore script (Chinese UI) / 命令列還原腳本（中文介面）
- `regbackup\` : Stores `.reg` backup files / 存放所有 `.reg` 備份檔

## [GUI App Usage / 桌面應用程式使用方式]
1. Keep `FF2_SaveManager.exe` in the same folder as `regbackup\`.\
   請將 `FF2_SaveManager.exe` 與 `regbackup\` 資料夾放在同一層目錄中。
2. Close Feeding Frenzy 2 completely before backing up or restoring.\
   執行備份或還原前，請先完全關閉《吞食魚 2》遊戲。
3. Double-click `FF2_SaveManager.exe` and choose **中文** or **English**.\
   雙擊執行 `FF2_SaveManager.exe`，點選 **中文** 或 **English** 進入操作介面。
4. Click **保存 / backup** to export a timestamped `.reg` file (`FF2_auto_YYYYMMDD_HHMMSS.reg`) into `regbackup\`.\
   點擊 **保存**（或 **backup**），系統會自動將存檔匯出至 `regbackup\`，檔名為 `FF2_auto_年月日_時分秒.reg`。
5. Click **復原 / restore**, select a backup file from the list (sorted newest first), and confirm to overwrite the current save.\
   點擊 **復原**（或 **restore**），從清單（依時間由新到舊排序）中選擇要還原的檔案並確認覆蓋目前存檔。

## [Build from Source / 自行編譯方式]
You can compile `FF2_SaveManager.cs` directly on Windows without installing Python or third-party SDKs using the built-in .NET Framework C# compiler (`csc.exe`):\
無需安裝 Python 或任何額外開發套件，直接使用 Windows 內建的 .NET Framework C# 編譯器（`csc.exe`）即可將原始碼編譯為 `.exe`：

```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /out:FF2_SaveManager.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll FF2_SaveManager.cs
