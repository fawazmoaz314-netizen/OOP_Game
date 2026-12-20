using System;
using System.Drawing;
using SpaceShooter.Managers;

namespace SpaceShooter.Models
{
    /// <summary>Parallax star: faster stars are bigger and brighter.</summary>
    public class Star
    {
        public float X, Y, Speed, Size;
        public int Alpha;

        public Star(Random r, bool randomY)
        {
            Reset(r, randomY);
        }

        private void Reset(Random r, bool randomY)
        {
            X = r.Next(Assets.ScreenW);
            Y = randomY ? r.Next(Assets.ScreenH) : -5;
            Speed = (float)(r.NextDouble() * 3.5 + 0.8);
            Size = Speed > 3 ? 3 : (Speed > 2 ? 2 : 1);
            Alpha = (int)(80 + Speed * 45);
            if (Alpha > 255) Alpha = 255;
        }

        public void Update(Random r)
        {
            Y += Speed;
            if (Y > Assets.ScreenH) Reset(r, false);
        }

        public void Draw(Graphics g)
        {
            using (var b = new SolidBrush(Color.FromArgb(Alpha, 255, 255, 255)))
                g.FillRectangle(b, X, Y, Size, Size);
        }
    }
}
