// Titan Addon Updater: downloads the latest WoW-Forever-Addons.zip from GitHub, copies the
// Titan* folders into your AddOns folder (overwriting), and deletes the zip. That's all.
using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TitanAddonUpdater
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    class MainForm : Form
    {
        const string ZipUrl = "https://github.com/rogerstech/wow-forever-addons/releases/latest/download/WoW-Forever-Addons.zip";
        const string DefaultPath = @"C:\Program Files (x86)\World of Warcraft\_forever_\Interface\AddOns";

        // Saved next to the exe so the app stays portable.
        static readonly string SettingsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TitanAddonUpdater.txt");

        readonly TextBox path = new TextBox();
        readonly Button browse = new Button { Text = "Browse..." };
        readonly Button update = new Button { Text = "Update addons" };
        readonly Label status = new Label { AutoSize = false };

        public MainForm()
        {
            Text = "Titan Addon Updater";
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(560, 150);
            Font = new Font("Segoe UI", 9f);

            var label = new Label { Text = "WoW: Forever AddOns folder:", Location = new Point(12, 14), AutoSize = true };
            path.SetBounds(12, 36, 440, 24);
            browse.SetBounds(460, 35, 88, 26);
            update.SetBounds(12, 72, 160, 32);
            status.SetBounds(12, 112, 536, 34);
            Controls.AddRange(new Control[] { label, path, browse, update, status });

            path.Text = LoadPath();
            browse.Click += (s, e) => Browse();
            update.Click += async (s, e) => await Update();
            status.Text = "Click Update to download and install the latest Titan addons.";
        }

        static string LoadPath()
        {
            try
            {
                if (File.Exists(SettingsFile))
                {
                    var p = File.ReadAllText(SettingsFile).Trim();
                    if (p.Length > 0) return p;
                }
            }
            catch { }
            return DefaultPath;
        }

        void SavePath()
        {
            try { File.WriteAllText(SettingsFile, path.Text.Trim()); } catch { }
        }

        void Browse()
        {
            using (var dlg = new FolderBrowserDialog { Description = "Pick your WoW: Forever Interface\\AddOns folder", ShowNewFolderButton = true })
            {
                if (Directory.Exists(path.Text)) dlg.SelectedPath = path.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    path.Text = dlg.SelectedPath;
                    SavePath();
                }
            }
        }

        async Task Update()
        {
            string addons = path.Text.Trim();
            if (addons.Length == 0) { status.Text = "Pick your AddOns folder first."; return; }
            if (!Directory.Exists(addons))
            {
                var ask = MessageBox.Show(this, "This folder doesn't exist:\n\n" + addons + "\n\nCreate it?",
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (ask != DialogResult.Yes) return;
            }
            SavePath();
            update.Enabled = browse.Enabled = path.Enabled = false;
            string zip = Path.Combine(Path.GetTempPath(), "WoW-Forever-Addons-" + Guid.NewGuid().ToString("N") + ".zip");
            string temp = Path.Combine(Path.GetTempPath(), "TitanAddons-" + Guid.NewGuid().ToString("N"));
            try
            {
                status.Text = "Downloading the latest release...";
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                using (var wc = new WebClient())
                {
                    wc.Headers[HttpRequestHeader.UserAgent] = "TitanAddonUpdater";
                    await wc.DownloadFileTaskAsync(ZipUrl, zip);
                }

                status.Text = "Installing...";
                int count = await Task.Run(() =>
                {
                    ZipFile.ExtractToDirectory(zip, temp);
                    Directory.CreateDirectory(addons);
                    int n = 0;
                    foreach (var dir in Directory.GetDirectories(temp, "Titan*"))
                    {
                        CopyDir(dir, Path.Combine(addons, Path.GetFileName(dir)));
                        n++;
                    }
                    return n;
                });
                if (count == 0) throw new InvalidDataException("The download had no Titan addons in it.");
                status.Text = $"Done: {count} addons installed in {addons}. If the game is running, type /reload.";
            }
            catch (Exception ex)
            {
                status.Text = "Failed: " + ex.Message;
            }
            finally
            {
                try { if (File.Exists(zip)) File.Delete(zip); } catch { }
                try { if (Directory.Exists(temp)) Directory.Delete(temp, true); } catch { }
                update.Enabled = browse.Enabled = path.Enabled = true;
            }
        }

        // Copy and overwrite, like pasting the folder over the old one.
        static void CopyDir(string src, string dst)
        {
            Directory.CreateDirectory(dst);
            foreach (var f in Directory.GetFiles(src))
                File.Copy(f, Path.Combine(dst, Path.GetFileName(f)), true);
            foreach (var d in Directory.GetDirectories(src))
                CopyDir(d, Path.Combine(dst, Path.GetFileName(d)));
        }
    }
}
