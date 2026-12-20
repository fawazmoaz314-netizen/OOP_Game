using System;
using System.Collections.Generic;
using System.Drawing;
using SpaceShooter.Managers;

namespace SpaceShooter.Models
{
    public enum EnemyType { Scout, Destroyer, Boss }

    public class Enemy : GameObject
    {
        public EnemyType Type;
        public int Health, MaxHealth;
        public int ScoreValue;
        public int HitFlash;

        private float baseX, speed;
        private int age;
        private int shootTimer;
        private int shootInterval;
        private float dir = 1;
        private readonly Random rnd;

        public Enemy(EnemyType type, float x, int level, Random random)
        {
            rnd = random;
            Type = type;
            float levelBoost = Math.Min(level - 1, 12) * 0.25f;

            switch (type)
            {
                case EnemyType.Scout:                 // blue ship: fast, fragile
                    Sprite = Assets.EnemyBlue;
                    Health = 1;
                    ScoreValue = 10;
                    speed = 2.6f + levelBoost;
                    shootInterval = 0;                // scouts only ram
                    break;
                case EnemyType.Destroyer:             // gold ship: slower, tough, shoots aimed bullets
                    Sprite = Assets.EnemyGold;
                    Health = 3 + level / 4;
                    ScoreValue = 30;
                    speed = 1.5f + levelBoost * 0.6f;
                    shootInterval = Math.Max(45, 110 - level * 6);
                    break;
                default:                              // boss: big gold ship
                    Sprite = Assets.Boss;
                    Health = 30 + level * 5;
                    ScoreValue = 300;
                    speed = 2f;
                    shootInterval = Math.Max(35, 70 - level * 2);
                    break;
            }

            MaxHealth = Health;
            Width = Sprite.Width;
            Height = Sprite.Height;
            X = baseX = Math.Max(0, Math.Min(Assets.ScreenW - Width, x));
            Y = -Height;
            shootTimer = rnd.Next(30, 90);
            dir = rnd.Next(2) == 0 ? -1 : 1;
        }

        public void Update()
        {
            age++;
            if (HitFlash > 0) HitFlash--;

            switch (Type)
            {
                case EnemyType.Scout:
                    Y += speed;
                    X = baseX + (float)Math.Sin(age * 0.06) * 70f;
                    break;
                case EnemyType.Destroyer:
                    Y += speed;
                    X = baseX + (float)Math.Sin(age * 0.03) * 40f;
                    break;
                case EnemyType.Boss:
                    if (Y < 30) Y += 1.5f;              // fly in, then patrol left <-> right
                    else
                    {
                        X += dir * speed;
                        if (X < 10) dir = 1;
                        if (X > Assets.ScreenW - Width - 10) dir = -1;
                    }
                    break;
            }
            X = Math.Max(-20, Math.Min(Assets.ScreenW - Width + 20, X));
        }

        public bool IsOffScreen { get { return Y > Assets.ScreenH + 10; } }

        /// <summary>Returns the bullets this enemy fires this frame (empty most of the time).</summary>
        public List<Bullet> TryShoot(Player target)
        {
            var list = new List<Bullet>();
            if (shootInterval == 0 || Y < 0) return list;
            if (--shootTimer > 0) return list;
            shootTimer = shootInterval + rnd.Next(0, 25);

            float sx = CenterX, sy = Y + Height * 0.75f;
            float dx = target.CenterX - sx, dy = target.CenterY - sy;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 1) len = 1;
            float spd = Type == EnemyType.Boss ? 6f : 5f;
            float vx = dx / len * spd, vy = dy / len * spd;

            list.Add(Bullet.CreateEnemyBullet(sx, sy, vx, vy));
            if (Type == EnemyType.Boss)       // boss fires a 3-way spread
            {
                double a = Math.Atan2(vy, vx);
                for (int i = -1; i <= 1; i += 2)
                {
                    double na = a + i * 0.3;
                    list.Add(Bullet.CreateEnemyBullet(sx, sy, (float)Math.Cos(na) * spd, (float)Math.Sin(na) * spd));
                }
            }
            return list;
        }

        public override void Draw(Graphics g)
        {
            base.Draw(g);
            if (HitFlash > 0)
                using (var b = new SolidBrush(Color.FromArgb(90, 255, 255, 255)))
                    g.FillEllipse(b, X + Width * 0.15f, Y + Height * 0.15f, Width * 0.7f, Height * 0.7f);

            if (MaxHealth > 1)   // small health bar
            {
                float w = Width * 0.8f, x = X + Width * 0.1f, y = Y - 8;
                g.FillRectangle(Brushes.DarkRed, x, y, w, 5);
                g.FillRectangle(Brushes.LimeGreen, x, y, w * Health / MaxHealth, 5);
            }
        }
    }
}
