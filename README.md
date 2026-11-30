============================================================
# Feeding Frenzy 2 Save Manager - README /《吞食魚 2》存檔備份與還原工具說明
============================================================

## [Overview / 簡介]
EN: Manage, back up, and restore Feeding Frenzy 2 registry saves stored
    under HKCU\SOFTWARE\GameHouse.\
ZH: 管理、備份與還原《吞食魚 2》位於登錄檔
    HKCU\SOFTWARE\GameHouse 下的遊戲存檔進度。

## [Game Install / 遊戲安裝]
Don't have Feeding Frenzy 2 yet? Get it [here](https://mega.nz/file/MqxAUC5I#mfhA47RXYx0Ffsd7tp0YBCX7DvtmNM2wNBr7-IoXXEo)!\
你沒有《吞食魚 2》嗎？它就在[這裡](https://mega.nz/file/MqxAUC5I#mfhA47RXYx0Ffsd7tp0YBCX7DvtmNM2wNBr7-IoXXEo)！

## [Folder Structure / 資料夾結構]
- backup_FF2_en.bat   : Backup script (English UI) / 自動備份腳本（英文介面）
- backup_FF2_zh.bat   : Backup script (Chinese UI) / 自動備份腳本（中文介面）
- restore_FF2_en.bat  : Restore script (English UI) / 還原腳本（英文介面）
- restore_FF2_zh.bat  : Restore script (Chinese UI) / 還原腳本（中文介面）
- regbackup\          : Stores .reg backup files / 存放所有 .reg 備份檔

## [How to Back Up / 備份步驟]
1. Close Feeding Frenzy 2 completely.\
   請先完全關閉《吞食魚 2》遊戲。
2. Double-click backup_FF2_en.bat or backup_FF2_zh.bat.\
   雙擊執行 backup_FF2_en.bat 或 backup_FF2_zh.bat
3. Press Y to confirm (or N to cancel).\
   按下 Y 確認備份（或按 N 取消）。
4. Auto backups are saved to regbackup\ as FF2_auto_YYYYMMDD_HHMMSS.reg.\
   自動備份會存至 regbackup\，檔名為 FF2_auto_年月日_時分秒.reg。

## [How to Restore / 還原步驟]
1. Close Feeding Frenzy 2 completely before restoring.\
   還原前請務必完全關閉《吞食魚 2》。
2. Double-click restore_FF2_en.bat or restore_FF2_zh.bat.\
   雙擊執行 restore_FF2_en.bat 或 restore_FF2_zh.bat。
3. Enter the number of the backup file you want to restore.\
   輸入想還原的備份檔編號並按 Enter。
4. Type Y and press Enter to confirm overwriting the current save.\
   輸入 Y 並按 Enter 確認覆蓋目前存檔。

## [Important Notes / 注意事項]
- Always close the game before backing up or restoring so unsaved
  in-memory progress does not overwrite your registry changes.\
  備份與還原時皆須關閉遊戲，避免遊戲結束時回寫覆蓋進度。
- Manual .reg exports placed in regbackup\ will also appear in the
  restore list.\
  手動匯出並放進 regbackup\ 的 .reg 檔，同樣會出現在還原清單中。
