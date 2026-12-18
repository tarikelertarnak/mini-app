using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace SpamApp
{
    public class SpamForm : Form
    {
        private const string Spam = "Spam";

        private static readonly Color Yesil = Color.FromArgb(46, 139, 87);
        private static readonly Color Kirmizi = Color.FromArgb(200, 48, 48);

        private bool active;
        private System.Windows.Forms.Timer timer;
        private Button toggle;
        private TextBox msBox;
        private TextBox countBox;
        private ToolTip tip;

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SpamForm());
        }

        // ponytail: WinForms SystemColors dark modu takip etmez; registry'den gercek degeri oku
        private static bool IsDarkMode()
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    object v = key == null ? null : key.GetValue("AppsUseLightTheme");
                    return v != null && (int)v == 0;
                }
            }
            catch { return false; }
        }

        public SpamForm()
        {
            this.Text = "Spam";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(1180, 720);
            this.Size = new Size(300, 80);
            this.Font = SystemFonts.MessageBoxFont;

            try
            {
                Icon ico = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (ico != null) this.Icon = ico;
            }
            catch { }

            bool dark = IsDarkMode();
            Color bg = dark ? Color.FromArgb(32, 32, 32) : Color.FromArgb(250, 250, 250);
            Color fg = dark ? Color.FromArgb(240, 240, 240) : Color.FromArgb(20, 20, 20);
            this.BackColor = bg;
            this.ForeColor = fg;

            tip = new ToolTip { UseFading = false, InitialDelay = 200 };

            toggle = new Button
            {
                Text = "START",
                Location = new Point(10, 8),
                Size = new Size(82, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Yesil,
                ForeColor = Color.White,
                Font = new Font(this.Font, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            toggle.FlatAppearance.BorderSize = 0;
            toggle.FlatAppearance.MouseOverBackColor = Yesil;
            toggle.FlatAppearance.MouseDownBackColor = Yesil;
            toggle.Click += Toggle_Click;
            tip.SetToolTip(toggle, "Baslat / Durdur");
            this.Controls.Add(toggle);

            // ponytail: tum kontroller ayni y'de ve ayni 32px yukseklikte -- label'lar kutulari kesmiyor
            msBox = MakeBox("3000", 100, bg, fg);
            tip.SetToolTip(msBox, "Ctrl+V sonrasi bekleme (ms)");
            this.Controls.Add(msBox);
            this.Controls.Add(MakeLabel("ms", 153, 24, bg, fg));

            countBox = MakeBox("1", 180, bg, fg);
            tip.SetToolTip(countBox, "Spam kac kez tekrarlanacak");
            this.Controls.Add(countBox);
            this.Controls.Add(MakeLabel("kere", 235, 45, bg, fg));

            timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += Timer_Tick;
            timer.Stop();

            active = false;
        }

        private TextBox MakeBox(string text, int x, Color bg, Color fg)
        {
            // ponytail: start butonuyla birebir ayni dikey olcu (y=8, h=32), duzenlenebilir
            var box = new TextBox
            {
                Text = text,
                Location = new Point(x, 8),
                Size = new Size(52, 32),
                Font = this.Font,
                TextAlign = HorizontalAlignment.Center,
                BackColor = bg,
                ForeColor = fg,
                BorderStyle = BorderStyle.FixedSingle
            };
            return box;
        }

        private Label MakeLabel(string text, int x, int w, Color bg, Color fg)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, 16),
                Size = new Size(w, 20),
                ForeColor = fg,
                BackColor = bg,
                Font = this.Font
            };
        }

        private static int ReadInt(TextBox box, int fallback, int min)
        {
            int v;
            if (!int.TryParse(box.Text, out v) || v < min) return fallback;
            return v;
        }

        private void SetStart()
        {
            active = false;
            toggle.Text = "START";
            toggle.BackColor = Yesil;
            toggle.FlatAppearance.MouseOverBackColor = Yesil;
            toggle.FlatAppearance.MouseDownBackColor = Yesil;
            timer.Stop();
        }

        private void Toggle_Click(object sender, EventArgs e)
        {
            if (!active)
            {
                active = true;
                toggle.Text = "STOP";
                toggle.BackColor = Kirmizi;
                toggle.FlatAppearance.MouseOverBackColor = Kirmizi;
                toggle.FlatAppearance.MouseDownBackColor = Kirmizi;
                timer.Start();
            }
            else
            {
                SetStart();
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!active) return;
            // ponytail: her tick'te kutulari yeniden oku -- kaydetmeye gerek yok, calisirken degisebilir
            int kere = ReadInt(countBox, 1, 1);
            int bekle = ReadInt(msBox, 3000, 0);

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < kere; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(Spam);
            }

            Clipboard.SetText(sb.ToString());
            SendKeys.SendWait("^{V}");
            Thread.Sleep(bekle);
            SendKeys.SendWait("{ENTER}");
        }
    }
}
