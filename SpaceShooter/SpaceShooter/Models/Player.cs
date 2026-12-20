using System;
using SpaceShooter.Managers;

namespace SpaceShooter.Models
{
    public class Player : GameObject
    {
        public const int MaxLives = 5;
        public float Speed = 7f;
        public int Lives = 3;
        public int InvincibleFrames;     // after being hit the ship blinks and can't be hurt
        public int Cooldown;             // frames until the next shot
        public int RapidFireFrames;      // power-up timer

        public Player(float x, float y)
        {
            Sprite = Assets.Player;
            Width = Sprite.Width;
            Height = Sprite.Height;
            X = x - Width / 2f;
            Y = y;
        }

        public bool IsInvincible { get { return InvincibleFrames > 0; } }

        public void Move(bool left, bool right, bool up, bool down)
        {
            if (left) X -= Speed;
            if (right) X += Speed;
            if (up) Y -= Speed;
            if (down) Y += Speed;

            X = Math.Max(0, Math.Min(Assets.ScreenW - Width, X));
            Y = Math.Max(120, Math.Min(Assets.ScreenH - Height - 5, Y));
        }

        public void Tick()
        {
            if (Cooldown > 0) Cooldown--;
            if (InvincibleFrames > 0) InvincibleFrames--;
            if (RapidFireFrames > 0) RapidFireFrames--;
        }

        public bool CanShoot { get { return Cooldown == 0; } }

        public void ResetCooldown()
        {
            Cooldown = RapidFireFrames > 0 ? 5 : 11;
        }

        public override void Draw(System.Drawing.Graphics g)
        {
            // blink while invincible
            if (InvincibleFrames > 0 && (InvincibleFrames / 4) % 2 == 0) return;
            base.Draw(g);
        }
    }
}
