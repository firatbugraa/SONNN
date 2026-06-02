using System.Drawing;

namespace KeserKnight.Entity
{
    public class CheckpointTorch
    {
        public Rectangle Hitbox { get; private set; }

        // Artık tek bir resim değil, 4 resmi tutacak bir dizi (Array) kullanıyoruz
        public Image[] Frames { get; set; }

        private int currentFrame = 0;
        private int animationTimer = 0;
        private int animationSpeed = 8; // Ateşin yanma hızı (Ne kadar düşük o kadar hızlı)

        // Constructor artık Image dizisi bekliyor
        public CheckpointTorch(int x, int y, int width, int height, Image[] frames = null)
        {
            Hitbox = new Rectangle(x, y, width, height);
            Frames = frames;
        }

        public void Update()
        {
            if (Frames == null || Frames.Length == 0) return;

            // Ateşin sürekli yanma animasyonu
            animationTimer++;
            if (animationTimer >= animationSpeed)
            {
                currentFrame++;
                if (currentFrame >= Frames.Length)
                {
                    currentFrame = 0; // Son kareye gelince başa sar
                }
                animationTimer = 0;
            }
        }

        public void Draw(Graphics g)
        {
            if (Frames != null && Frames.Length > 0 && Frames[currentFrame] != null)
            {
                // Doğrudan o anki sıradaki resmi Hitbox boyutunda ekrana çiz
                g.DrawImage(Frames[currentFrame], Hitbox);
            }
            else
            {
                // Görseller yüklenmezse hata vermesin diye geçici çizim
                g.FillRectangle(Brushes.Goldenrod, Hitbox.X + (Hitbox.Width / 3), Hitbox.Y + (Hitbox.Height / 2), Hitbox.Width / 3, Hitbox.Height / 2);
                g.FillEllipse(Brushes.OrangeRed, Hitbox.X, Hitbox.Y - 10, Hitbox.Width, (Hitbox.Height / 2) + 10);
            }
        }
    }
}