using System;
using System.Drawing;
using System.Windows.Forms;

namespace screenblack
{
    public partial class Form1 : Form
    {
        private NotifyIcon notifyIcon;
        private ContextMenuStrip trayMenu;
        private Timer checkKeysTimer;
        private Form2 form2Instance = null; // یک نمونه فرم 2
        private bool keyPressedLast = false;  // برای جلوگیری از تکرار مداوم

        public Form1()
        {
            InitializeComponent();
            InitializeTray();
            InitializeKeyChecker();
        }

        private void InitializeTray()
        {
            trayMenu = new ContextMenuStrip();
            var miShow = new ToolStripMenuItem("نمایش / مخفی", null, (s, e) => ToggleVisible());
            var miExit = new ToolStripMenuItem("خروج", null, (s, e) => ExitApp());
            trayMenu.Items.Add(miShow);
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(miExit);

            notifyIcon = new NotifyIcon();
            notifyIcon.ContextMenuStrip = trayMenu;
            notifyIcon.Text = "ScreenBlack App";

            try
            {
                notifyIcon.Icon = new Icon("app.ico");
            }
            catch
            {
                notifyIcon.Icon = SystemIcons.Application;
            }

            notifyIcon.Visible = true;
            notifyIcon.MouseClick += (s, e) => { if (e.Button == MouseButtons.Left) ToggleVisible(); };

            this.Resize += Form1_Resize;
            this.FormClosing += Form1_FormClosing;
        }

        private void InitializeKeyChecker()
        {
            checkKeysTimer = new Timer();
            checkKeysTimer.Interval = 100; // هر 100 میلی‌ثانیه بررسی شود
            checkKeysTimer.Tick += CheckKeysTimer_Tick;
            checkKeysTimer.Start();
        }

        private void CheckKeysTimer_Tick(object sender, EventArgs e)
        {
            bool ctrlShiftPressed = Control.ModifierKeys == (Keys.Control | Keys.Shift);

            if (ctrlShiftPressed && !keyPressedLast)
            {
                // toggle فرم 2
                if (form2Instance == null || form2Instance.IsDisposed)
                {
                    form2Instance = new Form2();
                    form2Instance.Show();
                }
                else
                {
                    if (form2Instance.Visible)
                        form2Instance.Hide();
                    else
                    {
                        form2Instance.Show();
                        form2Instance.BringToFront();
                    }
                }

                keyPressedLast = true; // جلوگیری از تکرار
            }
            else if (!ctrlShiftPressed)
            {
                keyPressedLast = false; // آماده برای بار بعد
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HideToTray();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
                HideToTray();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            HideToTray();
        }

        private void HideToTray()
        {
            this.Hide();
            this.ShowInTaskbar = false;
            notifyIcon.Visible = true;
            notifyIcon.BalloonTipTitle = "برنامه در پس‌زمینه";
            notifyIcon.BalloonTipText = "برای بازکردن دوباره، روی آیکن کنار ساعت کلیک کنید.";
            notifyIcon.ShowBalloonTip(1500);
        }

        private void ShowFromTray()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
            this.BringToFront();
            this.Activate();
        }

        private void ToggleVisible()
        {
            if (this.Visible && this.WindowState != FormWindowState.Minimized)
                HideToTray();
            else
                ShowFromTray();
        }

        private void ExitApp()
        {
            notifyIcon.Visible = false;
            notifyIcon.Dispose();
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
