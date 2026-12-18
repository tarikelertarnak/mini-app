using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace SpamApp
{
    public class SpamForm : Form
    {
        private const string Spam = "spam";

        private static readonly Color Bg = Color.FromArgb(28, 30, 38);
        private static readonly Color Panel = Color.FromArgb(38, 41, 52);
        private static readonly Color Yesil = Color.FromArgb(46, 139, 87);
        private static readonly Color Kirmizi = Color.FromArgb(200, 48, 48);
        private static readonly Color Muted = Color.FromArgb(150, 156, 170);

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

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE: tiklama hedef uygulamada kalsin
                return cp;
            }
        }

        public SpamForm()
        {
            this.Text = "Spam";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(1180, 720);
            this.Size = new Size(268, 80);
            this.BackColor = Bg;
            this.Font = new Font("Segoe UI", 9);

            // ponytail: exe'ye gomulmuz ikonu form baskligina da uygula (harici dosya yok)
            try
            {
                Icon ico = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (ico != null) this.Icon = ico;
            }
            catch { }

            tip = new ToolTip { UseFading = false, InitialDelay = 200 };

            toggle = new Button
            {
                Text = "START",
                Location = new Point(10, 8),
                Size = new Size(82, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Yesil,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            toggle.FlatAppearance.BorderSize = 0;
            toggle.FlatAppearance.MouseOverBackColor = Yesil;
            toggle.FlatAppearance.MouseDownBackColor = Yesil;
            toggle.Click += Toggle_Click;
            tip.SetToolTip(toggle, "Baslat / Durdur");
            this.Controls.Add(toggle);

            msBox = MakeBox("1000", 100);
            tip.SetToolTip(msBox, "Her gonderimden once beklenecek sure (ms)");
            this.Controls.Add(msBox);
            this.Controls.Add(MakeLabel("ms", 164, 16));

            countBox = MakeBox("1", 192, 40);
            tip.SetToolTip(countBox, "Kac kez gonderilecek");
            this.Controls.Add(countBox);
            this.Controls.Add(MakeLabel("kere", 234, 16));

            timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += Timer_Tick;
            timer.Stop();

            active = false;
            remaining = 0;
        }

        private TextBox MakeBox(string text, int x, int w = 60)
        {
            var box = new TextBox
            {
                Text = text,
                Location = new Point(x, 8),
                Size = new Size(w, 32),
                Font = new Font("Segoe UI", 10),
                TextAlign = HorizontalAlignment.Center,
                BackColor = Panel,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            return box;
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(34, 20),
                ForeColor = Muted,
                BackColor = Bg,
                Font = new Font("Segoe UI", 9)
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
            int bekle = ReadInt(msBox, 1000, 0);
            Clipboard.SetText(Spam);
            SendKeys.SendWait("^{V}");
            Thread.Sleep(bekle);
            SendKeys.SendWait("{ENTER}");
            remaining--;
            if (remaining <= 0) SetStart();
        }
    }
}
