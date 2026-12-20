using System;
using System.Collections.Generic;
using System.Drawing;

namespace SpaceShooter.Models
{
    /// <summary>Particle explosion drawn with simple circles.</summary>
    public class Explosion
    {
        private class Particle { public float X, Y, VX, VY, Life, Size; public Color Color; }

        private readonly List<Particle> parts = new List<Particle>();
        private const float MaxLife = 28f;

        public Explosion(float cx, float cy, float scale, Random rnd)
        {
            int n = (int)(26 * scale);
            Color[] palette = { Color.OrangeRed, Color.Orange, Color.Gold, Color.Yellow, Color.White };
            for (int i = 0; i < n; i++)
            {
                double a = rnd.NextDouble() * Math.PI * 2;
                float sp = (float)(rnd.NextDouble() * 5 + 1) * scale;
                parts.Add(new Particle
                {
                    X = cx, Y = cy,
                    VX = (float)Math.Cos(a) * sp,
                    VY = (float)Math.Sin(a) * sp,
                    Life = MaxLife * (0.5f + (float)rnd.NextDouble() * 0.5f),
                    Size = (float)(rnd.NextDouble() * 6 + 3) * scale,
                    Color = palette[rnd.Next(palette.Length)]
                });
            }
        }

        public bool IsDone { get { return parts.Count == 0; } }

        public void Update()
        {
            for (int i = parts.Count - 1; i >= 0; i--)
            {
                Particle p = parts[i];
                p.X += p.VX; p.Y += p.VY;
                p.VX *= 0.94f; p.VY *= 0.94f;
                p.Life--;
                if (p.Life <= 0) parts.RemoveAt(i);
            }
        }

        public void Draw(Graphics g)
        {
            foreach (Particle p in parts)
            {
                int alpha = (int)Math.Max(0, Math.Min(255, p.Life / MaxLife * 255));
                float s = p.Size * Math.Max(0.3f, p.Life / MaxLife);
                using (var b = new SolidBrush(Color.FromArgb(alpha, p.Color)))
                    g.FillEllipse(b, p.X - s / 2, p.Y - s / 2, s, s);
            }
        }
    }
}
