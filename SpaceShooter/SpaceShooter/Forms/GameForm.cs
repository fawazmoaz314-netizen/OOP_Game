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
    /// <summary>PAGE 2 - the actual game.</summary>
    public class GameForm : Form
    {
        // ---------- game objects ----------
        private Player player;
        private readonly List<Bullet> playerBullets = new List<Bullet>();
        private readonly List<Bullet> enemyBullets = new List<Bullet>();
        private readonly List<Enemy> enemies = new List<Enemy>();
        private readonly List<Explosion> explosions = new List<Explosion>();
        private readonly List<PowerUp> powerUps = new List<PowerUp>();
        private readonly List<Star> stars = new List<Star>();

        // ---------- state ----------
        private readonly Random rnd = new Random();
        private readonly Timer timer = new Timer();
        private readonly Bitmap scrollBg = Assets.MakeScrollingBackground();
        private readonly string playerName;
        private bool left, right, up, down, fire;
        private bool paused;
        private bool gameOver;
        private int gameOverFrames;
        private int score, level = 1, kills, shotsFired, shotsHit, frames;
        private int spawnTimer = 60;
        private int bannerFrames = 140;
        private int lastBossLevel;
        private int shake;
        private float bgOffset;
        private readonly int highScore;

        private readonly Font hudFont = new Font("Consolas", 16f, FontStyle.Bold);
        private readonly Font bigFont = new Font("Segoe UI Black", 44f, FontStyle.Bold);
        private readonly Font midFont = new Font("Segoe UI", 18f, FontStyle.Bold);
        private readonly Font smallFont = new Font("Segoe UI", 11f);

        /// <summary>Filled when the game ends normally; null if the player quit with ESC.</summary>
        public GameResult Result { get; private set; }

        public GameForm(string name)
        {
            playerName = name;
            highScore = ScoreManager.HighScore();
            Ui.Setup(this);
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            KeyPreview = true;
            Text = "Space Shooter - " + name;

            for (int i = 0; i < 80; i++) stars.Add(new Star(rnd, true));
            player = new Player(Assets.ScreenW / 2f, Assets.ScreenH - 110);

            timer.Interval = 16;
            timer.Tick += GameLoop;

            Shown += (s, e) => { SoundManager.StartMusic(); timer.Start(); };
            FormClosed += (s, e) => { timer.Stop(); SoundManager.StopMusic(); };
        }

        // ======================================================= INPUT
        protected override void OnKeyDown(KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left: case Keys.A: left = true; break;
                case Keys.Right: case Keys.D: right = true; break;
                case Keys.Up: case Keys.W: up = true; break;
                case Keys.Down: case Keys.S: down = true; break;
                case Keys.Space: fire = true; e.SuppressKeyPress = true; break;
                case Keys.P: if (!gameOver) paused = !paused; break;
                case Keys.M: SoundManager.ToggleMute(); break;
                case Keys.Escape: Result = null; Close(); break;
            }
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left: case Keys.A: left = false; break;
                case Keys.Right: case Keys.D: right = false; break;
                case Keys.Up: case Keys.W: up = false; break;
                case Keys.Down: case Keys.S: down = false; break;
                case Keys.Space: fire = false; break;
            }
            base.OnKeyUp(e);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            if (!gameOver) paused = true;      // auto-pause when the window loses focus
            left = right = up = down = fire = false;
            base.OnDeactivate(e);
        }

        // ======================================================= GAME LOOP
        private void GameLoop(object sender, EventArgs e)
        {
            // background keeps scrolling even when paused is false only
            if (!paused)
            {
                Update();
            }
            Invalidate();
        }

        private new void Update()
        {
            frames++;
            bgOffset = (bgOffset + 0.7f) % (Assets.ScreenH * 2);
            foreach (Star s in stars) s.Update(rnd);
            if (shake > 0) shake--;
            if (bannerFrames > 0) bannerFrames--;

            if (gameOver)
            {
                gameOverFrames++;
                UpdateEffects();
                if (gameOverFrames > 110) FinishGame();
                return;
            }

            // ---- player ----
            player.Move(left, right, up, down);
            player.Tick();
            if (fire && player.CanShoot)
            {
                float nose = player.Y + 6;
                if (player.RapidFireFrames > 0)
                {
                    playerBullets.Add(Bullet.CreatePlayerBullet(player.CenterX - 16, nose + 12));
                    playerBullets.Add(Bullet.CreatePlayerBullet(player.CenterX + 16, nose + 12));
                    shotsFired += 2;
                }
                else
                {
                    playerBullets.Add(Bullet.CreatePlayerBullet(player.CenterX, nose));
                    shotsFired++;
                }
                player.ResetCooldown();
                SoundManager.Play("shoot");
            }

            // ---- level / spawning ----
            level = 1 + score / 250;
            if (level % 3 == 0 && lastBossLevel != level)
            {
                lastBossLevel = level;
                enemies.Add(new Enemy(EnemyType.Boss, Assets.ScreenW / 2f - 115, level, rnd));
                bannerFrames = 160;
            }
            if (level != lastAnnouncedLevel) { lastAnnouncedLevel = level; bannerFrames = 140; }

            bool bossAlive = enemies.Exists(en => en.Type == EnemyType.Boss);
            if (--spawnTimer <= 0)
            {
                int interval = Math.Max(16, 58 - level * 4);
                spawnTimer = bossAlive ? interval * 2 : interval;
                SpawnEnemy();
            }

            // ---- bullets ----
            for (int i = playerBullets.Count - 1; i >= 0; i--)
            {
                playerBullets[i].Update();
                if (playerBullets[i].IsOffScreen) playerBullets.RemoveAt(i);
            }
            for (int i = enemyBullets.Count - 1; i >= 0; i--)
            {
                enemyBullets[i].Update();
                if (enemyBullets[i].IsOffScreen) enemyBullets.RemoveAt(i);
            }

            // ---- enemies ----
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Enemy en = enemies[i];
                en.Update();
                enemyBullets.AddRange(en.TryShoot(player));
                if (en.IsOffScreen) { enemies.RemoveAt(i); continue; }

                // enemy rams player
                if (!gameOver && en.Collides(player))
                {
                    if (en.Type != EnemyType.Boss) DestroyEnemy(en, i, false);
                    HurtPlayer();
                }
            }

            // ---- player bullets hit enemies ----
            for (int b = playerBullets.Count - 1; b >= 0; b--)
            {
                for (int i = enemies.Count - 1; i >= 0; i--)
                {
                    Enemy en = enemies[i];
                    if (playerBullets[b].Collides(en))
                    {
                        playerBullets.RemoveAt(b);
                        shotsHit++;
                        en.Health--;
                        en.HitFlash = 5;
                        if (en.Health <= 0) DestroyEnemy(en, i, true);
                        else SoundManager.Play("hit");
                        break;
                    }
                }
            }

            // ---- enemy bullets hit player ----
            for (int i = enemyBullets.Count - 1; i >= 0; i--)
            {
                if (!gameOver && enemyBullets[i].Collides(player))
                {
                    enemyBullets.RemoveAt(i);
                    HurtPlayer();
                }
            }

            // ---- power-ups ----
            for (int i = powerUps.Count - 1; i >= 0; i--)
            {
                powerUps[i].Update();
                if (powerUps[i].Collides(player))
                {
                    if (powerUps[i].Type == PowerUpType.ExtraLife) player.Lives = Math.Min(Player.MaxLives, player.Lives + 1);
                    else player.RapidFireFrames = 60 * 8;
                    score += 20;
                    SoundManager.Play("powerup");
                    powerUps.RemoveAt(i);
                }
                else if (powerUps[i].IsOffScreen) powerUps.RemoveAt(i);
            }

            UpdateEffects();
        }

        private int lastAnnouncedLevel = 1;

        private void UpdateEffects()
        {
            for (int i = explosions.Count - 1; i >= 0; i--)
            {
                explosions[i].Update();
                if (explosions[i].IsDone) explosions.RemoveAt(i);
            }
        }

        private void SpawnEnemy()
        {
            bool destroyer = level >= 2 ? rnd.Next(100) < 30 : rnd.Next(100) < 12;
            EnemyType t = destroyer ? EnemyType.Destroyer : EnemyType.Scout;
            float x = rnd.Next(80, Assets.ScreenW - 160);
            enemies.Add(new Enemy(t, x, level, rnd));
        }

        private void DestroyEnemy(Enemy en, int index, bool byBullet)
        {
            if (byBullet)
            {
                score += en.ScoreValue;
                kills++;
            }
            explosions.Add(new Explosion(en.CenterX, en.CenterY, en.Type == EnemyType.Boss ? 3.2f : (en.Type == EnemyType.Destroyer ? 1.5f : 1f), rnd));
            SoundManager.Play("explosion");
            if (byBullet)
            {
                if (en.Type == EnemyType.Boss) powerUps.Add(new PowerUp(PowerUpType.ExtraLife, en.CenterX, en.CenterY));
                else if (en.Type == EnemyType.Destroyer && rnd.Next(100) < 28)
                    powerUps.Add(new PowerUp(rnd.Next(2) == 0 ? PowerUpType.ExtraLife : PowerUpType.RapidFire, en.CenterX, en.CenterY));
                else if (en.Type == EnemyType.Scout && rnd.Next(100) < 5)
                    powerUps.Add(new PowerUp(PowerUpType.RapidFire, en.CenterX, en.CenterY));
            }
            enemies.RemoveAt(index);
        }

        private void HurtPlayer()
        {
            if (player.IsInvincible || gameOver) return;
            player.Lives--;
            player.InvincibleFrames = 120;
            shake = 12;
            explosions.Add(new Explosion(player.CenterX, player.CenterY, 1f, rnd));
            if (player.Lives <= 0)
            {
                gameOver = true;
                explosions.Add(new Explosion(player.CenterX, player.CenterY, 3f, rnd));
                SoundManager.StopMusic();
                SoundManager.Play("gameover");
                SoundManager.Play("explosion");
            }
            else SoundManager.Play("hit");
        }

        private void FinishGame()
        {
            timer.Stop();
            Result = new GameResult
            {
                Score = score,
                Level = level,
                Kills = kills,
                ShotsFired = shotsFired,
                ShotsHit = shotsHit,
                SecondsSurvived = frames / 60
            };
            DialogResult = DialogResult.OK;
            Close();
        }

        // ======================================================= DRAWING
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.Bilinear;

            // background (scrolls forever because the picture is mirrored)
            int off = (int)bgOffset;
            g.DrawImageUnscaled(scrollBg, 0, -off);
            g.DrawImageUnscaled(scrollBg, 0, Assets.ScreenH * 2 - off);
            foreach (Star s in stars) s.Draw(g);

            GraphicsState state = g.Save();
            if (shake > 0) g.TranslateTransform(rnd.Next(-4, 5), rnd.Next(-4, 5));

            foreach (PowerUp p in powerUps) p.Draw(g);
            foreach (Enemy en in enemies) en.Draw(g);
            foreach (Bullet b in playerBullets) b.Draw(g);
            foreach (Bullet b in enemyBullets) b.Draw(g);
            if (!gameOver || gameOverFrames < 2) player.Draw(g);
            foreach (Explosion ex in explosions) ex.Draw(g);

            // shield ring while invincible
            if (player.IsInvincible && !gameOver)
                using (var pen = new Pen(Color.FromArgb(120, Color.Cyan), 2))
                    g.DrawEllipse(pen, player.CenterX - 48, player.CenterY - 48, 96, 96);

            g.Restore(state);
            DrawHud(g);
        }

        private void DrawHud(Graphics g)
        {
            using (var bar = new SolidBrush(Color.FromArgb(120, 0, 0, 20)))
                g.FillRectangle(bar, 0, 0, Assets.ScreenW, 44);

            Ui.Text(g, "SCORE " + score.ToString("D6"), hudFont, Color.White, 14, 9);
            Ui.Text(g, "LEVEL " + level, hudFont, Color.Cyan, 270, 9);
            Ui.Text(g, "BEST " + Math.Max(highScore, score).ToString("D6"), hudFont, Color.Gold, 430, 9);

            // lives as little ship icons
            Ui.Text(g, "LIVES", hudFont, Color.White, 700, 9);
            for (int i = 0; i < player.Lives; i++)
                g.DrawImage(Assets.PlayerIcon, 782 + i * 34, 9);

            if (player.RapidFireFrames > 0)
            {
                float w = 150f * player.RapidFireFrames / (60 * 8);
                g.FillRectangle(Brushes.DimGray, 14, 50, 150, 8);
                g.FillRectangle(Brushes.Gold, 14, 50, w, 8);
                Ui.Text(g, "RAPID FIRE", smallFont, Color.Gold, 170, 44, false);
            }
            if (SoundManager.Muted) Ui.Text(g, "MUTED", smallFont, Color.Gray, Assets.ScreenW - 70, 48, false);

            // boss health bar
            Enemy boss = enemies.Find(en => en.Type == EnemyType.Boss);
            if (boss != null)
            {
                float w = 400f * boss.Health / boss.MaxHealth;
                float x = Assets.ScreenW / 2f - 200;
                g.FillRectangle(Brushes.DarkRed, x, 56, 400, 12);
                g.FillRectangle(Brushes.OrangeRed, x, 56, w, 12);
                g.DrawRectangle(Pens.White, x, 56, 400, 12);
                Ui.CenterText(g, "BOSS", smallFont, Color.White, Assets.ScreenW / 2f, 66, false);
            }

            float cx = Assets.ScreenW / 2f;
            if (bannerFrames > 0 && !gameOver)
            {
                string t = (level % 3 == 0 && lastBossLevel == level) ? "LEVEL " + level + " - BOSS!" : "LEVEL " + level;
                Ui.CenterText(g, t, bigFont, Color.Gold, cx, 250);
                if (frames < 150) Ui.CenterText(g, "Get ready, " + playerName + "!", midFont, Color.White, cx, 330);
            }
            if (paused)
            {
                using (var shade = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
                    g.FillRectangle(shade, ClientRectangle);
                Ui.CenterText(g, "PAUSED", bigFont, Color.White, cx, 250);
                Ui.CenterText(g, "Press P to continue   |   ESC for menu", midFont, Color.LightSkyBlue, cx, 340);
            }
            if (gameOver)
                Ui.CenterText(g, "GAME OVER", bigFont, Color.OrangeRed, cx, 270);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Dispose(); scrollBg.Dispose();
                hudFont.Dispose(); bigFont.Dispose(); midFont.Dispose(); smallFont.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
