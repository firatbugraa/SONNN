using System.Drawing;

namespace KeserKnight.Entity
{
    public class BreakableBlock
    {
        public Rectangle Hitbox { get; set; }
        public int Health { get; set; } = 3;

        // Hasar aldıktan sonra üst üste darbe almasını engelleyecek sayaç
        public int InvincibilityFrames { get; set; } = 0;

        public bool IsBroken
        {
            get { return Health <= 0; }
        }

        public Image State1Asset { get; set; }
        public Image State2Asset { get; set; }
        public Image State3Asset { get; set; }

        public BreakableBlock(int x, int y, int width, int height, Image state1 = null, Image state2 = null, Image state3 = null)
        {
            Hitbox = new Rectangle(x, y, width, height);
            State1Asset = state1;
            State2Asset = state2;
            State3Asset = state3;
        }

        public void TakeDamage(int damage)
        {
            if (InvincibilityFrames > 0) return;

            Health -= damage;

            InvincibilityFrames = 20;
        }

        public void Draw(Graphics g)
        {
            // EĞER CANI BİTTİYSE HİÇBİR ŞEY ÇİZME (Yeşil kutu engellendi!)
            if (Health <= 0) return;

            // Hasar alma bekleme süresini azalt
            if (InvincibilityFrames > 0)
            {
                InvincibilityFrames--;
            }

            Image currentImage = null;

            if (Health >= 3) currentImage = State1Asset;
            else if (Health == 2) currentImage = State2Asset;
            else if (Health == 1) currentImage = State3Asset;

            if (currentImage != null)
            {
                g.DrawImage(currentImage, Hitbox);
            }
        }
    }
}