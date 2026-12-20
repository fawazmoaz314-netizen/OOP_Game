using System.Drawing;

namespace SpaceShooter.Models
{
    /// <summary>Base class of everything that is drawn and moves on the screen.</summary>
    public abstract class GameObject
    {
        public float X, Y;
        public int Width, Height;
        public Bitmap Sprite;

        public RectangleF Bounds { get { return new RectangleF(X, Y, Width, Height); } }

        /// <summary>Smaller rectangle used for collisions, so hits feel fair.</summary>
        public RectangleF HitBox
        {
            get
            {
                float dx = Width * 0.2f, dy = Height * 0.2f;
                return new RectangleF(X + dx, Y + dy, Width - 2 * dx, Height - 2 * dy);
            }
        }

        public float CenterX { get { return X + Width / 2f; } }
        public float CenterY { get { return Y + Height / 2f; } }

        public bool Collides(GameObject other)
        {
            return HitBox.IntersectsWith(other.HitBox);
        }

        public virtual void Draw(Graphics g)
        {
            if (Sprite != null) g.DrawImage(Sprite, (int)X, (int)Y, Width, Height);
        }
    }
}
