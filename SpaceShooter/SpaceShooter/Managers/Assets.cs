using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace SpaceShooter.Managers
{
    /// <summary>Loads every image once and keeps pre-scaled copies for fast drawing.</summary>
    public static class Assets
    {
        public const int ScreenW = 1000;
        public const int ScreenH = 700;

        public static Bitmap Background;      // scaled to screen size
        public static Bitmap Player;
        public static Bitmap EnemyBlue;       // rotated to face downwards
        public static Bitmap EnemyGold;
        public static Bitmap Boss;
        public static Bitmap Bullet;
        public static Bitmap PlayerIcon;      // small icon used for lives in the HUD

        private static string Dir
        {
            get { return Path.Combine(AppContext.BaseDirectory, "Assets", "Images"); }
        }

        public static void Load()
        {
            Background = CoverScale(Read("background.jpg"), ScreenW, ScreenH);
            Player = ScaleToWidth(Read("player.png"), 74);
            PlayerIcon = ScaleToWidth(Read("player.png"), 26);

            Bitmap blue = Read("enemy_blue.png");
            blue.RotateFlip(RotateFlipType.Rotate180FlipNone);
            EnemyBlue = ScaleToWidth(blue, 70);

            Bitmap gold = Read("enemy_gold.png");
            gold.RotateFlip(RotateFlipType.Rotate180FlipNone);
            EnemyGold = ScaleToWidth(gold, 92);
            Boss = ScaleToWidth(gold, 230);

            Bullet = ScaleToWidth(Read("bullet.png"), 12);
        }

        private static Bitmap Read(string file)
        {
            // copy so the file is not locked
            using (var tmp = new Bitmap(Path.Combine(Dir, file)))
                return new Bitmap(tmp);
        }

        public static Bitmap ScaleToWidth(Bitmap src, int width)
        {
            int h = (int)Math.Round(src.Height * (width / (double)src.Width));
            var bmp = new Bitmap(width, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(src, 0, 0, width, h);
            }
            return bmp;
        }

        /// <summary>Scales the image so it fully covers w x h (crops the overflow).</summary>
        private static Bitmap CoverScale(Bitmap src, int w, int h)
        {
            double s = Math.Max(w / (double)src.Width, h / (double)src.Height);
            int sw = (int)Math.Ceiling(src.Width * s), sh = (int)Math.Ceiling(src.Height * s);
            var bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(src, (w - sw) / 2, (h - sh) / 2, sw, sh);
            }
            return bmp;
        }

        /// <summary>Background twice as tall (original + mirrored copy) so it scrolls without a visible seam.</summary>
        public static Bitmap MakeScrollingBackground()
        {
            var tall = new Bitmap(ScreenW, ScreenH * 2);
            using (Graphics g = Graphics.FromImage(tall))
            {
                g.DrawImageUnscaled(Background, 0, 0);
                using (Bitmap flipped = new Bitmap(Background))
                {
                    flipped.RotateFlip(RotateFlipType.RotateNoneFlipY);
                    g.DrawImageUnscaled(flipped, 0, ScreenH);
                }
            }
            return tall;
        }
    }
}
