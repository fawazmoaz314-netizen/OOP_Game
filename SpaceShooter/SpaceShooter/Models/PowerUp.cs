using System.Drawing;
using System.Drawing.Drawing2D;
using SpaceShooter.Managers;

namespace SpaceShooter.Models
{
    public enum PowerUpType { ExtraLife, RapidFire }

    /// <summary>Items dropped by destroyed Destroyers. Collect them with the player ship.</summary>
    public class PowerUp : GameObject
    {
        public PowerUpType Type;
        private int age;

        public PowerUp(PowerUpType type, float cx, float cy)
        {
            Type = type;
            Width = Height = 30;
            X = cx - 15;
            Y = cy - 15;
        }

        public void Update() { Y += 2.5f; age++; }
        public bool IsOffScreen { get { return Y > Assets.ScreenH + 20; } }

        public override void Draw(Graphics g)
        {
            float pulse = 1f + (float)System.Math.Sin(age * 0.2) * 0.12f;
            float s = Width * pulse;
            float x = CenterX - s / 2, y = CenterY - s / 2;
            Color c = Type == PowerUpType.ExtraLife ? Color.LimeGreen : Color.Gold;

            using (var glow = new SolidBrush(Color.FromArgb(70, c)))
                g.FillEllipse(glow, x - 6, y - 6, s + 12, s + 12);
            using (var fill = new SolidBrush(Color.FromArgb(230, 20, 20, 40)))
                g.FillEllipse(fill, x, y, s, s);
            using (var pen = new Pen(c, 3))
                g.DrawEllipse(pen, x, y, s, s);

            using (var f = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var b = new SolidBrush(c))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(Type == PowerUpType.ExtraLife ? "+" : "R", f, b, new RectangleF(x, y, s, s), sf);
            }
        }
    }
}
