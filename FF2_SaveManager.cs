using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FF2SaveManager
{
    public class MainForm : Form
    {
        private readonly Panel container = new Panel();
        private readonly string baseDir;
        private readonly string backupDir;
        private string lang = "zh";

        public MainForm()
        {
            Text = "FF2 Save Manager";
            ClientSize = new Size(360, 280);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            baseDir = AppDomain.CurrentDomain.BaseDirectory;
            backupDir = Path.Combine(baseDir, "regbackup");

            container.Dock = DockStyle.Fill;
            container.Padding = new Padding(20);
            Controls.Add(container);

            ShowWelcome();
        }

        private void ClearContainer()
        {
            foreach (Control c in container.Controls.Cast<Control>().ToList())
            {
                container.Controls.Remove(c);
                c.Dispose();
            }
        }

        private void ShowWelcome()
        {
            ClearContainer();

            Label lblZh = new Label
            {
                Text = "你好",
                Font = new Font("Microsoft JhengHei", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 42
            };

            Label lblEn = new Label
            {
                Text = "WELCOME",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 36
            };

            Panel btnPanel = new Panel
            {
                Width = 280,
                Height = 56,
                Top = 135,
                Left = (container.ClientSize.Width - 280) / 2
            };

            Button btnZh = new Button
            {
                Text = "中文",
                Font = new Font("Microsoft JhengHei", 12, FontStyle.Bold),
                Width = 125,
                Height = 48,
                Left = 5,
                Top = 4
            };
            btnZh.Click += (s, e) => ShowMain("zh");

            Button btnEn = new Button
            {
                Text = "English",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Width = 125,
                Height = 48,
                Left = 150,
                Top = 4
            };
            btnEn.Click += (s, e) => ShowMain("en");

            btnPanel.Controls.Add(btnZh);
            btnPanel.Controls.Add(btnEn);

            container.Controls.Add(btnPanel);
            container.Controls.Add(lblEn);
            container.Controls.Add(lblZh);
        }

        private void ShowMain(string selectedLang)
        {
            lang = selectedLang;
            ClearContainer();

            string backupText = lang == "zh" ? "保存" : "backup";
            string restoreText = lang == "zh" ? "復原" : "restore";
            string backText = lang == "zh" ? "← 切換語言" : "← Language";
            Font actionFont = lang == "zh"
                ? new Font("Microsoft JhengHei", 14, FontStyle.Bold)
                : new Font("Segoe UI", 13, FontStyle.Bold);

            Button btnBackup = new Button
            {
                Text = backupText,
                Font = actionFont,
                Width = 180,
                Height = 52,
                Left = (container.ClientSize.Width - 180) / 2,
                Top = 32
            };
            btnBackup.Click += (s, e) => DoBackup();

            Button btnRestore = new Button
            {
                Text = restoreText,
                Font = actionFont,
                Width = 180,
                Height = 52,
                Left = (container.ClientSize.Width - 180) / 2,
                Top = 102
            };
            btnRestore.Click += (s, e) => OpenRestoreDialog();

            Button btnBack = new Button
            {
                Text = backText,
                Font = new Font("Microsoft JhengHei", 9),
                FlatStyle = FlatStyle.Flat,
                Width = 120,
                Height = 28,
                Left = (container.ClientSize.Width - 120) / 2,
                Top = 205
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => ShowWelcome();

            container.Controls.Add(btnBackup);
            container.Controls.Add(btnRestore);
            container.Controls.Add(btnBack);
        }

        private string FindFf2RegPath()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "reg.exe",
                    Arguments = "query \"HKCU\\SOFTWARE\\GameHouse\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };
                using (Process p = Process.Start(psi))
                {
                    string output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit();
                    foreach (string rawLine in output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        string line = rawLine.Trim();
                        if (line.StartsWith("HKEY_", StringComparison.OrdinalIgnoreCase) && line.EndsWith("2"))
                        {
                            return line;
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        private void DoBackup()
        {
            string title = lang == "zh" ? "確認備份" : "Confirm Backup";
            string prompt = lang == "zh"
                ? "確定要備份《吞食魚 2》存檔嗎？\n（請確認遊戲已完全關閉）"
                : "Backup Feeding Frenzy 2 save now?\n(Please ensure the game is closed)";

            if (MessageBox.Show(this, prompt, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string regPath = FindFf2RegPath();
            if (string.IsNullOrEmpty(regPath))
            {
                string err = lang == "zh" ? "找不到《吞食魚 2》登錄檔機碼！" : "GameHouse registry key not found!";
                MessageBox.Show(this, err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Directory.CreateDirectory(backupDir);
            string ts = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fileName = "FF2_auto_" + ts + ".reg";
            string outFile = Path.Combine(backupDir, fileName);

            int exitCode = RunReg("export \"" + regPath + "\" \"" + outFile + "\" /y");
            if (exitCode == 0)
            {
                string okMsg = lang == "zh" ? "存檔已備份為：\n" + fileName : "Saved to:\n" + fileName;
                MessageBox.Show(this, okMsg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string failMsg = lang == "zh" ? "匯出登錄檔失敗！" : "Failed to export registry!";
                MessageBox.Show(this, failMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenRestoreDialog()
        {
            if (!Directory.Exists(backupDir))
            {
                string err = lang == "zh" ? "找不到 regbackup 資料夾！" : "regbackup folder not found!";
                MessageBox.Show(this, err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] files = Directory.GetFiles(backupDir, "*.reg")
                .OrderByDescending(f => File.GetLastWriteTime(f))
                .ToArray();

            if (files.Length == 0)
            {
                string warn = lang == "zh" ? "regbackup 內沒有任何 .reg 備份檔！" : "No .reg backup files found!";
                MessageBox.Show(this, warn, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Form dlg = new Form())
            {
                dlg.Text = lang == "zh" ? "選擇備份檔" : "Select Backup";
                dlg.ClientSize = new Size(340, 260);
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.StartPosition = FormStartPosition.CenterParent;

                Label lbl = new Label
                {
                    Text = lang == "zh" ? "請選擇要還原的存檔（由新到舊）：" : "Select a backup to restore (Newest first):",
                    Font = new Font("Microsoft JhengHei", 10),
                    Left = 15,
                    Top = 12,
                    Width = 310,
                    Height = 24
                };

                ListBox listBox = new ListBox
                {
                    Font = new Font("Consolas", 10),
                    Left = 15,
                    Top = 42,
                    Width = 310,
                    Height = 155
                };
                foreach (string f in files)
                {
                    listBox.Items.Add(Path.GetFileName(f));
                }
                listBox.SelectedIndex = 0;

                Button btnConfirm = new Button
                {
                    Text = lang == "zh" ? "確定還原" : "Restore Selected",
                    Font = new Font("Microsoft JhengHei", 10, FontStyle.Bold),
                    Width = 150,
                    Height = 36,
                    Left = (dlg.ClientSize.Width - 150) / 2,
                    Top = 208
                };

                btnConfirm.Click += (s, e) =>
                {
                    if (listBox.SelectedIndex < 0) return;
                    string targetPath = files[listBox.SelectedIndex];
                    string targetName = Path.GetFileName(targetPath);

                    string askTitle = lang == "zh" ? "確認還原" : "Confirm Restore";
                    string askMsg = lang == "zh"
                        ? "確定要用以下備份覆蓋目前存檔？\n" + targetName
                        : "Overwrite current save with:\n" + targetName + "?";

                    if (MessageBox.Show(dlg, askMsg, askTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                        return;

                    int exitCode = RunReg("import \"" + targetPath + "\"");
                    if (exitCode == 0)
                    {
                        string okMsg = lang == "zh" ? "已完成還原：\n" + targetName : "Successfully restored:\n" + targetName;
                        MessageBox.Show(dlg, okMsg, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dlg.Close();
                    }
                    else
                    {
                        string failMsg = lang == "zh" ? "匯入登錄檔失敗！" : "Failed to import registry file!";
                        MessageBox.Show(dlg, failMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.Add(lbl);
                dlg.Controls.Add(listBox);
                dlg.Controls.Add(btnConfirm);
                dlg.ShowDialog(this);
            }
        }

        private int RunReg(string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "reg.exe",
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (Process p = Process.Start(psi))
            {
                p.WaitForExit();
                return p.ExitCode;
            }
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}