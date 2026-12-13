using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using NumLockUtility.Resources;

namespace NumLockUtility
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            bool createdNew;
            using (var mutex = new Mutex(true, "Global\\NumLockUtility_SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show(Strings.AlreadyRunning, Strings.AppName,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new TrayApplicationContext());

                GC.KeepAlive(mutex);
            }
        }
    }

    internal sealed class TrayApplicationContext : ApplicationContext
    {
        private const string RunKeyPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
        private const string RunValueName = "NumLockUtility";
        private const string SettingsKeyPath = "Software\\NumLockUtility";
        private const int MonitorIntervalMs = 1500;
        private const byte VK_NUMLOCK = 0x90;
        private const byte NUMLOCK_SCAN_CODE = 0x45;
        private const uint KEYEVENTF_EXTENDEDKEY = 0x1;
        private const uint KEYEVENTF_KEYUP = 0x2;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr handle);

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        private readonly NotifyIcon _trayIcon;
        private readonly System.Windows.Forms.Timer _monitorTimer;
        private readonly ToolStripMenuItem _statusMenuItem;
        private readonly ToolStripMenuItem _monitorMenuItem;
        private readonly ToolStripMenuItem _autostartMenuItem;
        private IntPtr _iconHandle = IntPtr.Zero;
        private bool _monitoringEnabled;

        public TrayApplicationContext()
        {
            _monitoringEnabled = LoadMonitoringSetting();

            var menu = new ContextMenuStrip();

            _statusMenuItem = new ToolStripMenuItem() { Enabled = false };
            menu.Items.Add(_statusMenuItem);
            menu.Items.Add(new ToolStripSeparator());

            _monitorMenuItem = new ToolStripMenuItem(Strings.MenuMonitor, null, OnToggleMonitoring)
            {
                Checked = _monitoringEnabled
            };
            menu.Items.Add(_monitorMenuItem);

            _autostartMenuItem = new ToolStripMenuItem(Strings.MenuAutostart, null, OnToggleAutostart)
            {
                Checked = IsAutostartEnabled()
            };
            menu.Items.Add(_autostartMenuItem);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem(Strings.MenuTurnOnNow, null, (s, e) => ForceNumLockOn()));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem(Strings.MenuExit, null, OnExit));

            menu.Opening += (s, e) => UpdateStatus();

            _trayIcon = new NotifyIcon
            {
                Icon = LoadAppIcon(),
                ContextMenuStrip = menu,
                Visible = true,
                Text = Strings.AppName
            };
            _trayIcon.DoubleClick += (s, e) => ForceNumLockOn();

            _monitorTimer = new System.Windows.Forms.Timer { Interval = MonitorIntervalMs };
            _monitorTimer.Tick += (s, e) =>
            {
                if (_monitoringEnabled)
                {
                    ForceNumLockOn();
                }
                UpdateStatus();
            };
            _monitorTimer.Start();

            ForceNumLockOn();
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            bool isOn = Control.IsKeyLocked(Keys.NumLock);
            string lockText = isOn ? Strings.NumLockOn : Strings.NumLockOff;
            string monitorText = _monitoringEnabled ? Strings.MonitoringActive : Strings.MonitoringOff;

            _statusMenuItem.Text = string.Format(Strings.MenuStatus, lockText, monitorText);
            _trayIcon.Text = string.Format(Strings.TrayTooltip, lockText, monitorText);
        }

        private void ForceNumLockOn()
        {
            for (int attempt = 0; attempt < 3 && !Control.IsKeyLocked(Keys.NumLock); attempt++)
            {
                keybd_event(VK_NUMLOCK, NUMLOCK_SCAN_CODE, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
                keybd_event(VK_NUMLOCK, NUMLOCK_SCAN_CODE, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, UIntPtr.Zero);
                Thread.Sleep(15);
            }
        }

        private Icon LoadAppIcon()
        {
            try
            {
                var extracted = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (extracted != null)
                {
                    return extracted;
                }
            }
            catch (Exception)
            {
            }

            return CreateFallbackTrayIcon();
        }

        private Icon CreateFallbackTrayIcon()
        {
            using (var bmp = new Bitmap(32, 32))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                    g.Clear(Color.Transparent);

                    using (var bg = new SolidBrush(Color.FromArgb(255, 30, 90, 200)))
                    {
                        g.FillEllipse(bg, 1, 1, 29, 29);
                    }

                    using (var font = new Font("Segoe UI", 15, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (var textBrush = new SolidBrush(Color.White))
                    {
                        var size = g.MeasureString("N", font);
                        g.DrawString("N", font, textBrush, (32 - size.Width) / 2, (32 - size.Height) / 2);
                    }
                }

                _iconHandle = bmp.GetHicon();
                return Icon.FromHandle(_iconHandle);
            }
        }

        private static bool IsAutostartEnabled()
        {
            using (var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
            {
                var value = key != null ? key.GetValue(RunValueName) as string : null;
                return !string.IsNullOrEmpty(value);
            }
        }

        private static void SetAutostart(bool enabled)
        {
            using (var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
            {
                if (key == null)
                {
                    return;
                }

                if (enabled)
                {
                    key.SetValue(RunValueName, "\"" + Application.ExecutablePath + "\"");
                }
                else if (key.GetValue(RunValueName) != null)
                {
                    key.DeleteValue(RunValueName, false);
                }
            }
        }

        private static bool LoadMonitoringSetting()
        {
            using (var key = Registry.CurrentUser.OpenSubKey(SettingsKeyPath, false))
            {
                var value = key != null ? key.GetValue("Monitoring") : null;
                if (value is int)
                {
                    return (int)value != 0;
                }
                return true;
            }
        }

        private static void SaveMonitoringSetting(bool enabled)
        {
            using (var key = Registry.CurrentUser.CreateSubKey(SettingsKeyPath))
            {
                key.SetValue("Monitoring", enabled ? 1 : 0, RegistryValueKind.DWord);
            }
        }

        private void OnToggleMonitoring(object sender, EventArgs e)
        {
            _monitoringEnabled = !_monitoringEnabled;
            _monitorMenuItem.Checked = _monitoringEnabled;
            SaveMonitoringSetting(_monitoringEnabled);
            UpdateStatus();
        }

        private void OnToggleAutostart(object sender, EventArgs e)
        {
            bool newState = !_autostartMenuItem.Checked;
            SetAutostart(newState);
            _autostartMenuItem.Checked = newState;
        }

        private void OnExit(object sender, EventArgs e)
        {
            _monitorTimer.Stop();
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            if (_iconHandle != IntPtr.Zero)
            {
                DestroyIcon(_iconHandle);
                _iconHandle = IntPtr.Zero;
            }
            Application.Exit();
        }
    }
}
