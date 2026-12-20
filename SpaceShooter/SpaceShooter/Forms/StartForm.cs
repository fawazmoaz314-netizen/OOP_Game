using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using SpaceShooter.Managers;
using SpaceShooter.Models;

namespace SpaceShooter.Forms
{
    /// <summary>PAGE 1 - the starting page / main menu.</summary>
    public class StartForm : Form
    {
        private readonly Timer timer = new Timer();
        private readonly Random rnd = new Random();
        private readonly List<Star> stars = new List<Star>();
        private readonly TextBox txtName;
        private readonly Button btnPlay, btnExit;
        private readonly int highScore;
        private int tick;

        private readonly Font titleFont = new Font("Segoe UI Black", 62f, FontStyle.Bold);
        private readonly Font subFont = new Font("Segoe UI", 15f, FontStyle.Italic);
        private readonly Font headFont = new Font("Segoe UI", 13f, FontStyle.Bold);
        private readonly Font bodyFont = new Font("Segoe UI", 11f);
        private readonly Font smallFont = new Font("Segoe UI", 12f, FontStyle.Bold);

        public string PlayerName { get { return string.IsNullOrWhiteSpace(txtName.Text) ? "Pilot" : txtName.Text.Trim(); } }

        public StartForm()
        {
            Ui.Setup(this);
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            highScore = ScoreManager.HighScore();
            for (int i = 0; i < 90; i++) stars.Add(new Star(rnd, true));

            txtName = new TextBox();
            txtName.SetBounds(370, 318, 260, 34);
            txtName.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            txtName.TextAlign = HorizontalAlignment.Center;
            txtName.BackColor = Color.FromArgb(18, 22, 40);
            txtName.ForeColor = Color.Cyan;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.MaxLength = 12;
            txtName.Text = "Pilot";
            Controls.Add(txtName);

            btnPlay = Ui.MakeButton("▶  PLAY", 370, 372, 260, 56, Color.LimeGreen);
            btnPlay.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            Controls.Add(btnPlay);

            btnExit = Ui.MakeButton("EXIT", 370, 440, 260, 46, Color.IndianRed);
            btnExit.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnExit);

            AcceptButton = btnPlay;
            CancelButton = btnExit;

            timer.Interval = 16;
            timer.Tick += (s, e) =>
            {
                tick++;
                foreach (Star st in stars) st.Update(rnd);
                Invalidate();
            };
            timer.Start();

            Shown += (s, e) => { SoundManager.StartMusic(); txtName.Focus(); txtName.SelectAll(); };
            FormClosed += (s, e) => timer.Stop();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.DrawImageUnscaled(Assets.Background, 0, 0);
            using (var dark = new SolidBrush(Color.FromArgb(110, 0, 0, 12))) g.FillRectangle(dark, ClientRectangle);
            foreach (Star st in stars) st.Draw(g);

            float cx = Assets.ScreenW / 2f;

            // floating ships either side of the title
            float bob = (float)Math.Sin(tick * 0.05) * 10f;
            g.DrawImage(Assets.EnemyBlue, 90, 70 + bob);
            g.DrawImage(Assets.EnemyGold, 800, 60 - bob);
            g.DrawImage(Assets.Player, cx - Assets.Player.Width / 2f, 175 + bob * 0.6f);

            // title with gradient + shadow
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            string title = "SPACE SHOOTER";
            SizeF ts = g.MeasureString(title, titleFont);
            float tx = cx - ts.Width / 2f, ty = 12;
            using (var sb = new SolidBrush(Color.FromArgb(160, 0, 0, 0))) g.DrawString(title, titleFont, sb, tx + 4, ty + 5);
            using (var lg = new LinearGradientBrush(new RectangleF(tx, ty, ts.Width, ts.Height), Color.Cyan, Color.DodgerBlue, 90f))
                g.DrawString(title, titleFont, lg, tx, ty);
            Ui.CenterText(g, "Defend the galaxy – destroy the invaders!", subFont, Color.Gold, cx, 118);

            Ui.CenterText(g, "ENTER YOUR PILOT NAME", smallFont, Color.LightSkyBlue, cx, 288);

            // instruction panel
            var panel = new RectangleF(60, 505, Assets.ScreenW - 120, 150);
            Ui.Panel(g, panel, Color.DodgerBlue);
            float col = panel.Width / 3f;
            DrawColumn(g, panel.X + 18, panel.Y + 10, "CONTROLS",
                "Arrows / W A S D  -  Move\nSPACE (hold)  -  Shoot\nP  -  Pause     M  -  Mute\nESC  -  Back to menu");
            DrawColumn(g, panel.X + col + 10, panel.Y + 10, "ENEMIES",
                "Blue Scout  -  10 pts, fast\nGold Destroyer  -  30 pts, shoots\nBOSS (every 3rd level)  -  300 pts\nEvery 250 pts = next level");
            DrawColumn(g, panel.X + col * 2 + 10, panel.Y + 10, "POWER-UPS",
                "Green  +  :  extra life\nGold  R  :  rapid fire (8 sec)\nYou have 3 lives (max 5)\nAvoid enemy bullets!");

            Ui.CenterText(g, "HIGH SCORE:  " + highScore, headFont, Color.Gold, cx, 664);
        }

        private void DrawColumn(Graphics g, float x, float y, string head, string body)
        {
            Ui.Text(g, head, headFont, Color.Cyan, x, y, false);
            Ui.Text(g, body, bodyFont, Color.White, x, y + 28, false);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Dispose();
                titleFont.Dispose(); subFont.Dispose(); headFont.Dispose(); bodyFont.Dispose(); smallFont.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
