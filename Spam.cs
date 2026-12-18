using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace SpamApp
{
    public class SpamForm : Form
    {
        // ponytail: metin kisa tutuldu; bosluklu iki kopya
        private const string Spam = "Spam Spam";

        private static readonly Color Yesil = Color.FromArgb(46, 139, 87);
        private static readonly Color Kirmizi = Color.FromArgb(200, 48, 48);

        private bool active;
        private int remaining;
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

        public SpamForm()
        {
            this.Text = "Spam";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(1180, 720);
            this.Size = new Size(292, 80);
            this.Font = SystemFonts.MessageBoxFont;

            // ponytail: exe'ye gomulu ikonu form baskligina da uygula (harici dosya yok)
            try
            {
                Icon ico = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (ico != null) this.Icon = ico;
            }
            catch { }

            // sistem/baski temasindan renkler
            Color sysBg = SystemColors.Window;
            Color sysFg = SystemColors.ControlText;
            this.BackColor = sysBg;
            this.ForeColor = sysFg;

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

            msBox = MakeBox("3000", 100, 60, sysBg, sysFg);
            tip.SetToolTip(msBox, "Ctrl+V sonrasi bekleme (ms)");
            this.Controls.Add(msBox);
            this.Controls.Add(MakeLabel("ms", 164, sysBg, sysFg));

            countBox = MakeBox("1", 192, 60, sysBg, sysFg);
            tip.SetToolTip(countBox, "Kac kez gonderilecek");
            this.Controls.Add(countBox);
            this.Controls.Add(MakeLabel("kere", 256, sysBg, sysFg));

            timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += Timer_Tick;
            timer.Stop();

            active = false;
            remaining = 0;
        }

        private TextBox MakeBox(string text, int x, int w, Color bg, Color fg)
        {
            // ponytail: butonla ayni yukseklik (32), varsayilan sistem textbox gorunumu -- tiklanabilir
            return new TextBox
            {
                Text = text,
                Location = new Point(x, 8),
                Size = new Size(w, 32),
                Font = this.Font,
                TextAlign = HorizontalAlignment.Center,
                BackColor = bg,
                ForeColor = fg,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private Label MakeLabel(string text, int x, Color bg, Color fg)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, 16),
                Size = new Size(34, 20),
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
                remaining = ReadInt(countBox, 1, 1);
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
            int bekle = ReadInt(msBox, 3000, 0);
            Clipboard.SetText(Spam);
            SendKeys.SendWait("^{V}");
            Thread.Sleep(bekle);
            SendKeys.SendWait("{ENTER}");
            remaining--;
            if (remaining <= 0) SetStart();
        }
    }
}
