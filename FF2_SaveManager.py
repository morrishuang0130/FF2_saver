import os
import subprocess
import tkinter as tk
from datetime import datetime
from tkinter import messagebox, ttk

REG_ROOT = r"HKCU\SOFTWARE\GameHouse"


def find_ff2_reg_path():
    """尋找 HKCU\\SOFTWARE\\GameHouse 底下以 2 結尾的機碼"""
    try:
        output = subprocess.check_output(
            ["reg", "query", REG_ROOT],
            stderr=subprocess.DEVNULL,
            creationflags=subprocess.CREATE_NO_WINDOW,
        ).decode("utf-8", errors="ignore")
        for line in output.splitlines():
            line = line.strip()
            if line.startswith("HKEY_") and line.endswith("2"):
                return line
    except Exception:
        pass
    return None


class FF2SaveApp:
    def __init__(self, root):
        self.root = root
        self.root.title("FF2 Save Manager")
        self.root.geometry("360x280")
        self.root.resizable(False, False)
        self.lang = "zh"

        # 取得程式所在目錄（支援 PyInstaller 打包後的真實路徑）
        if getattr(os.sys, "frozen", False):
            self.base_dir = os.path.dirname(os.sys.executable)
        else:
            self.base_dir = os.path.dirname(os.path.abspath(__file__))
        self.backup_dir = os.path.join(self.base_dir, "regbackup")

        self.container = tk.Frame(self.root)
        self.container.pack(fill="both", expand=True, padx=20, pady=20)
        self.show_welcome()

    def clear_frame(self):
        for widget in self.container.winfo_children():
            widget.destroy()

    # === 畫面 1：語言選擇（對應草圖左側） ===
    def show_welcome(self):
        self.clear_frame()
        tk.Label(self.container, text="你好", font=("Microsoft JhengHei", 18, "bold")).pack(pady=(15, 2))
        tk.Label(self.container, text="WELCOME", font=("Segoe UI", 16, "bold")).pack(pady=(0, 35))

        btn_frame = tk.Frame(self.container)
        btn_frame.pack()

        tk.Button(
            btn_frame,
            text="中文",
            font=("Microsoft JhengHei", 12),
            width=10,
            height=2,
            command=lambda: self.show_main("zh"),
        ).pack(side="left", padx=10)

        tk.Button(
            btn_frame,
            text="English",
            font=("Segoe UI", 12),
            width=10,
            height=2,
            command=lambda: self.show_main("en"),
        ).pack(side="left", padx=10)

    # === 畫面 2：保存 / 復原主畫面（對應草圖右側） ===
    def show_main(self, lang):
        self.lang = lang
        self.clear_frame()

        txt_backup = "保存" if lang == "zh" else "backup"
        txt_restore = "復原" if lang == "zh" else "restore"
        txt_back = "← 切換語言" if lang == "zh" else "← Language"
        font_main = ("Microsoft JhengHei", 14, "bold") if lang == "zh" else ("Segoe UI", 14, "bold")

        tk.Button(
            self.container,
            text=txt_backup,
            font=font_main,
            width=14,
            height=2,
            command=self.do_backup,
        ).pack(pady=(15, 15))

        tk.Button(
            self.container,
            text=txt_restore,
            font=font_main,
            width=14,
            height=2,
            command=self.open_restore_dialog,
        ).pack(pady=(0, 20))

        tk.Button(
            self.container,
            text=txt_back,
            font=("Microsoft JhengHei", 9),
            relief="flat",
            fg="#555555",
            command=self.show_welcome,
        ).pack(side="bottom")

    # === 備份功能 ===
    def do_backup(self):
        title = "確認備份" if self.lang == "zh" else "Confirm Backup"
        msg = (
            "確定要備份《吞食魚 2》存檔嗎？\n（請確認遊戲已完全關閉）"
            if self.lang == "zh"
            else "Backup Feeding Frenzy 2 save now?\n(Please ensure the game is closed)"
        )
        if not messagebox.askyesno(title, msg):
            return

        reg_path = find_ff2_reg_path()
        if not reg_path:
            err = "找不到《吞食魚 2》登錄檔機碼！" if self.lang == "zh" else "GameHouse registry key not found!"
            messagebox.showerror("Error", err)
            return

        os.makedirs(self.backup_dir, exist_ok=True)
        ts = datetime.now().strftime("%Y%m%d_%H%M%S")
        filename = f"FF2_auto_{ts}.reg"
        out_path = os.path.join(self.backup_dir, filename)

        res = subprocess.run(
            ["reg", "export", reg_path, out_path, "/y"],
            creationflags=subprocess.CREATE_NO_WINDOW,
        )
        if res.returncode == 0:
            ok_msg = f"存檔已備份為：\n{filename}" if self.lang == "zh" else f"Saved to:\n{filename}"
            messagebox.showinfo("OK", ok_msg)
        else:
            fail_msg = "匯出登錄檔失敗！" if self.lang == "zh" else "Failed to export registry!"
            messagebox.showerror("Error", fail_msg)

    # === 還原選擇視窗 ===
    def open_restore_dialog(self):
        if not os.path.exists(self.backup_dir):
            err = "找不到 regbackup 資料夾！" if self.lang == "zh" else "regbackup folder not found!"
            messagebox.showerror("Error", err)
            return

        files = sorted(
            [f for f in os.listdir(self.backup_dir) if f.lower().endswith(".reg")],
            key=lambda x: os.path.getmtime(os.path.join(self.backup_dir, x)),
            reverse=True,
        )
        if not files:
            err = "regbackup 內沒有任何 .reg 備份檔！" if self.lang == "zh" else "No .reg backup files found!"
            messagebox.showwarning("Warning", err)
            return

        win = tk.Toplevel(self.root)
        win.title("選擇備份檔" if self.lang == "zh" else "Select Backup")
        win.geometry("340x260")
        win.resizable(False, False)
        win.grab_set()

        lbl_text = "請選擇要還原的存檔（由新到舊）：" if self.lang == "zh" else "Select a backup to restore (Newest first):"
        tk.Label(win, text=lbl_text, font=("Microsoft JhengHei", 10)).pack(pady=(12, 6))

        listbox = tk.Listbox(win, font=("Consolas", 10), height=8, width=38)
        listbox.pack(padx=15, pady=5)
        for f in files:
            listbox.insert(tk.END, f)
        listbox.select_set(0)

        def confirm_restore():
            sel = listbox.curselection()
            if not sel:
                return
            target_name = files[sel[0]]
            target_path = os.path.join(self.backup_dir, target_name)

            ask_title = "確認還原" if self.lang == "zh" else "Confirm Restore"
            ask_msg = (
                f"確定要用以下備份覆蓋目前存檔？\n{target_name}"
                if self.lang == "zh"
                else f"Overwrite current save with:\n{target_name}?"
            )
            if not messagebox.askyesno(ask_title, ask_msg, parent=win):
                return

            res = subprocess.run(
                ["reg", "import", target_path],
                creationflags=subprocess.CREATE_NO_WINDOW,
            )
            if res.returncode == 0:
                ok_msg = f"已完成還原：\n{target_name}" if self.lang == "zh" else f"Successfully restored:\n{target_name}"
                messagebox.showinfo("OK", ok_msg, parent=win)
                win.destroy()
            else:
                fail_msg = "匯入登錄檔失敗！" if self.lang == "zh" else "Failed to import registry file!"
                messagebox.showerror("Error", fail_msg, parent=win)

        btn_txt = "確定還原" if self.lang == "zh" else "Restore Selected"
        tk.Button(win, text=btn_txt, font=("Microsoft JhengHei", 10, "bold"), width=16, command=confirm_restore).pack(pady=10)


if __name__ == "__main__":
    root = tk.Tk()
    app = FF2SaveApp(root)
    root.mainloop()
