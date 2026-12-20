using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SpaceShooter.Managers;
using SpaceShooter.Models;

namespace SpaceShooter.Forms
{
    /// <summary>PAGE 3 - the score page (results + top 10 leaderboard).</summary>
    public class ScoreForm : Form
    {
        public bool PlayAgain { get; private set; }
        public bool ExitApp { get; private set; }

        private readonly string playerName;
        private readonly GameResult result;
        private readonly List<ScoreEntry> board;
        private readonly int rank;
        private readonly bool newHighScore;
        private readonly Timer timer = new Timer();
        private readonly Random rnd = new Random();
        private readonly List<Star> stars = new List<Star>();
        private int tick;

        private readonly Font bigFont = new Font("Segoe UI Black", 46f, FontStyle.Bold);
        private readonly Font scoreFont = new Font("Segoe UI Black", 34f, FontStyle.Bold);
        private readonly Font headFont = new Font("Segoe UI", 15f, FontStyle.Bold);
        private readonly Font bodyFont = new Font("Consolas", 14f, FontStyle.Bold);
        private readonly Font smallFont = new Font("Segoe UI", 12f);

        public ScoreForm(string name, GameResult r)
        {
            playerName = name;
            result = r;
            Ui.Setup(this);
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Text = "Space Shooter - Score";

            int previousBest = ScoreManager.HighScore();
            newHighScore = r.Score > previousBest && r.Score > 0;
            rank = ScoreManager.Add(name, r.Score, r.Level);       // save to file
            board = ScoreManager.Load();

            for (int i = 0; i < 90; i++) stars.Add(new Star(rnd, true));

            var again = Ui.MakeButton("PLAY AGAIN", 60, 600, 270, 54, Color.LimeGreen);
            again.Click += (s, e) => { PlayAgain = true; DialogResult = DialogResult.OK; Close(); };
            var menu = Ui.MakeButton("MAIN MENU", 365, 600, 270, 54, Color.DodgerBlue);
            menu.Click += (s, e) => { PlayAgain = false; DialogResult = DialogResult.OK; Close(); };
            var exit = Ui.MakeButton("EXIT", 670, 600, 270, 54, Color.IndianRed);
            exit.Click += (s, e) => { ExitApp = true; DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(again); Controls.Add(menu); Controls.Add(exit);
            AcceptButton = again;

            timer.Interval = 16;
            timer.Tick += (s, e) => { tick++; foreach (Star st in stars) st.Update(rnd); Invalidate(); };
            timer.Start();
            FormClosed += (s, e) => timer.Stop();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.DrawImageUnscaled(Assets.Background, 0, 0);
            using (var dark = new SolidBrush(Color.FromArgb(120, 0, 0, 12))) g.FillRectangle(dark, ClientRectangle);
            foreach (Star st in stars) st.Draw(g);

            float cx = Assets.ScreenW / 2f;
            Ui.CenterText(g, "GAME OVER", bigFont, Color.OrangeRed, cx, 8);

            // ---------- left: this game ----------
            var left = new RectangleF(40, 105, 430, 470);
            Ui.Panel(g, left, Color.Cyan);
            Ui.CenterText(g, playerName.ToUpper(), headFont, Color.Cyan, left.X + left.Width / 2, 118, false);
            Ui.CenterText(g, result.Score.ToString("N0"), scoreFont, Color.Gold, left.X + left.Width / 2, 150);
            Ui.CenterText(g, "FINAL SCORE", smallFont, Color.White, left.X + left.Width / 2, 213, false);

            if (newHighScore)
            {
                Color c = (tick / 15) % 2 == 0 ? Color.Gold : Color.OrangeRed;
                Ui.CenterText(g, "★ NEW HIGH SCORE! ★", headFont, c, left.X + left.Width / 2, 245);
            }
            else if (rank > 0)
                Ui.CenterText(g, "You ranked #" + rank + " on the leaderboard", headFont, Color.LimeGreen, left.X + left.Width / 2, 245, false);
            else
                Ui.CenterText(g, "Not in the top 10 - try again!", headFont, Color.LightGray, left.X + left.Width / 2, 245, false);

            double acc = result.ShotsFired == 0 ? 0 : 100.0 * result.ShotsHit / result.ShotsFired;
            string[,] stats =
            {
                { "Level reached",   result.Level.ToString() },
                { "Enemies destroyed", result.Kills.ToString() },
                { "Shots fired",     result.ShotsFired.ToString() },
                { "Accuracy",        acc.ToString("0.0") + " %" },
                { "Time survived",   (result.SecondsSurvived / 60) + "m " + (result.SecondsSurvived % 60).ToString("00") + "s" },
            };
            float y = 305;
            for (int i = 0; i < stats.GetLength(0); i++)
            {
                Ui.Text(g, stats[i, 0], bodyFont, Color.LightSkyBlue, left.X + 30, y, false);
                SizeF sz = g.MeasureString(stats[i, 1], bodyFont);
                Ui.Text(g, stats[i, 1], bodyFont, Color.White, left.Right - 30 - sz.Width, y, false);
                y += 46;
            }

            // ---------- right: leaderboard ----------
            var right = new RectangleF(500, 105, 460, 470);
            Ui.Panel(g, right, Color.Gold);
            Ui.CenterText(g, "TOP 10 PILOTS", headFont, Color.Gold, right.X + right.Width / 2, 118, false);
            Ui.Text(g, "#", smallFont, Color.Gray, right.X + 22, 160, false);
            Ui.Text(g, "NAME", smallFont, Color.Gray, right.X + 70, 160, false);
            Ui.Text(g, "SCORE", smallFont, Color.Gray, right.X + 250, 160, false);
            Ui.Text(g, "LVL", smallFont, Color.Gray, right.X + 380, 160, false);

            for (int i = 0; i < 10; i++)
            {
                float ry = 192 + i * 37;
                bool me = (i + 1 == rank);
                if (me)
                    using (var hl = new SolidBrush(Color.FromArgb(70, Color.Gold)))
                        g.FillRectangle(hl, right.X + 10, ry - 3, right.Width - 20, 33);
                Color c = me ? Color.Gold : (i == 0 ? Color.Yellow : Color.White);
                if (i < board.Count)
                {
                    Ui.Text(g, (i + 1).ToString(), bodyFont, c, right.X + 22, ry, false);
                    Ui.Text(g, board[i].Name, bodyFont, c, right.X + 70, ry, false);
                    Ui.Text(g, board[i].Score.ToString(), bodyFont, c, right.X + 250, ry, false);
                    Ui.Text(g, board[i].Level.ToString(), bodyFont, c, right.X + 385, ry, false);
                }
                else
                {
                    Ui.Text(g, (i + 1).ToString(), bodyFont, Color.DimGray, right.X + 22, ry, false);
                    Ui.Text(g, "---", bodyFont, Color.DimGray, right.X + 70, ry, false);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Dispose();
                bigFont.Dispose(); scoreFont.Dispose(); headFont.Dispose(); bodyFont.Dispose(); smallFont.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
