using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using SpaceShooter.Managers;

namespace SpaceShooter.Models
{
    public class Bullet : GameObject
    {
        public float VX, VY;
        public bool FromPlayer;
        public int Damage = 1;

        /// <summary>Player bullet: uses the supplied bullet image and flies upwards.</summary>
        public static Bullet CreatePlayerBullet(float centerX, float topY, float vx = 0)
        {
            var b = new Bullet();
            b.FromPlayer = true;
            b.Sprite = Assets.Bullet;
            b.Width = b.Sprite.Width;
            b.Height = b.Sprite.Height;
            b.X = centerX - b.Width / 2f;
            b.Y = topY;
            b.VX = vx;
            b.VY = -13f;
            return b;
        }

        /// <summary>Enemy bullet: glowing orb drawn with GDI+.</summary>
        public static Bullet CreateEnemyBullet(float centerX, float centerY, float vx, float vy)
        {
            var b = new Bullet();
            b.FromPlayer = false;
            b.Width = 14;
            b.Height = 14;
            b.X = centerX - 7;
            b.Y = centerY - 7;
            b.VX = vx;
            b.VY = vy;
            return b;
        }

        public void Update()
        {
            X += VX;
            Y += VY;
        }

        public bool IsOffScreen
        {
            get { return Y < -40 || Y > Assets.ScreenH + 40 || X < -40 || X > Assets.ScreenW + 40; }
        }

        public override void Draw(Graphics g)
        {
            if (FromPlayer) { base.Draw(g); return; }

            using (var glow = new SolidBrush(Color.FromArgb(70, 255, 60, 120)))
                g.FillEllipse(glow, X - 5, Y - 5, Width + 10, Height + 10);
            using (var core = new SolidBrush(Color.FromArgb(255, 255, 90, 140)))
                g.FillEllipse(core, X, Y, Width, Height);
            using (var center = new SolidBrush(Color.White))
                g.FillEllipse(center, X + 4, Y + 4, Width - 8, Height - 8);
        }
    }
}
