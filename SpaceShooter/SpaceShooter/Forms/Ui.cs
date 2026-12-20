using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace SpaceShooter.Forms
{
    /// <summary>Small helpers so every screen has the same look.</summary>
    internal static class Ui
    {
        public static Button MakeButton(string text, int x, int y, int w, int h, Color accent)
        {
            var b = new Button();
            b.Text = text;
            b.SetBounds(x, y, w, h);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.BorderColor = accent;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, accent);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(120, accent);
            b.BackColor = Color.FromArgb(18, 22, 40);
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.TabStop = false;
            b.UseVisualStyleBackColor = false;
            return b;
        }

        public static void Setup(Form f)
        {
            f.ClientSize = new Size(SpaceShooter.Managers.Assets.ScreenW, SpaceShooter.Managers.Assets.ScreenH);
            f.FormBorderStyle = FormBorderStyle.FixedSingle;
            f.MaximizeBox = false;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.BackColor = Color.Black;
            f.Text = "Space Shooter";
        }

        public static void Text(Graphics g, string s, Font f, Color c, float x, float y, bool shadow = true)
        {
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            if (shadow)
                using (var sb = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                    g.DrawString(s, f, sb, x + 2, y + 2);
            using (var b = new SolidBrush(c))
                g.DrawString(s, f, b, x, y);
        }

        public static void CenterText(Graphics g, string s, Font f, Color c, float centerX, float y, bool shadow = true)
        {
            SizeF size = g.MeasureString(s, f);
            Text(g, s, f, c, centerX - size.Width / 2f, y, shadow);
        }

        public static void Panel(Graphics g, RectangleF r, Color border)
        {
            using (var path = RoundRect(r, 14))
            {
                using (var b = new SolidBrush(Color.FromArgb(170, 6, 10, 26))) g.FillPath(b, path);
                using (var p = new Pen(Color.FromArgb(200, border), 2)) g.DrawPath(p, path);
            }
        }

        public static GraphicsPath RoundRect(RectangleF r, float rad)
        {
            var p = new GraphicsPath();
            float d = rad * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
