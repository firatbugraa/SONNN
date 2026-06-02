using System;
using System.Drawing;

namespace KeserKnight.Entity
{
    public class TimedBlock
    {
        public Rectangle Hitbox { get; private set; }
        public bool IsActive { get; private set; } = true;

        private int globalTimer = 0;
        private int switchInterval = 75; // Ritm hızı - ideal usta!
        private bool startInverted = false; // Başlangıçta kapalı mı başlayacak?

        public TimedBlock(int x, int y, int width, int height, int offsetTicks = 0)
        {
            Hitbox = new Rectangle(x, y, width, height);

            // Eğer offset varsa, bu bloğu ikinci gruptan sayıyoruz usta
            if (offsetTicks > 0)
            {
                this.startInverted = true;
                IsActive = false;
            }
        }

        public void Update(Player player)
        {
            globalTimer++;

            // Modulo (%) matematiği ile sonsuz ve pürüzsüz bir git-gel ritmi kuruyoruz
            int currentPhase = (globalTimer / switchInterval) % 2;

            if (!startInverted)
            {
                // 1. Grup Bloklar (Görseldeki 1. ve 3. Bloklar gibi): İlk fazda aktif, ikinci fazda pasif
                IsActive = (currentPhase == 0);
            }
            else
            {
                // 2. Grup Bloklar (Yeni işaretlediğin 2. Blok ve 4. Blok): İlk fazda pasif, ikinci fazda aktif
                IsActive = (currentPhase == 1);
            }
        }

        public void Draw(Graphics g, int currentRoom)
        {
            if (!IsActive)
            {
                // Hayalet (pasif) blok çizimi - Odalara göre hayalet rengi
                Color ghostColor = (currentRoom == 9 || currentRoom == 10) ? Color.FromArgb(80, 100, 160, 190) : Color.FromArgb(40, Color.Cyan);
                using (Pen ghostPen = new Pen(ghostColor, 2f))
                {
                    g.DrawRectangle(ghostPen, Hitbox);
                }
                return;
            }

            // --- AKTİF BLOK ÇİZİMLERİ ---

            if (currentRoom == 9 || currentRoom == 10)
            {
                // Dağ / Gece Biome Teması (Koyu lacivert zemin, buz mavisi kenarlık)
                using (SolidBrush darkStoneBrush = new SolidBrush(Color.FromArgb(30, 45, 60)))
                using (Pen frostBorderPen = new Pen(Color.FromArgb(100, 160, 190), 3f))
                {
                    g.FillRectangle(darkStoneBrush, Hitbox);
                    g.DrawRectangle(frostBorderPen, Hitbox.X, Hitbox.Y, Hitbox.Width, Hitbox.Height);

                    // Üst kısma hafif bir buzlanma/yansıma detayı
                    g.DrawLine(frostBorderPen, Hitbox.X + 6, Hitbox.Y + 6, Hitbox.Right - 6, Hitbox.Y + 6);
                }
            }
            else if (currentRoom <= 8)
            {
                // Orman Biome Teması (Koyu yeşil/kahverengi zemin)
                using (SolidBrush dirtBrush = new SolidBrush(Color.FromArgb(14, 28, 28)))
                using (Pen mossPen = new Pen(Color.FromArgb(40, 120, 60), 3f))
                {
                    g.FillRectangle(dirtBrush, Hitbox);
                    g.DrawRectangle(mossPen, Hitbox.X, Hitbox.Y, Hitbox.Width, Hitbox.Height);
                }
            }
            else
            {
                // Genel Tema (Şehir vs. için eski görünüm)
                using (SolidBrush blockBrush = new SolidBrush(Color.FromArgb(140, 180, 230)))
                using (Pen borderPen = new Pen(Color.White, 3f))
                {
                    g.FillRectangle(blockBrush, Hitbox);
                    g.DrawRectangle(borderPen, Hitbox.X, Hitbox.Y, Hitbox.Width, Hitbox.Height);
                }
            }
        }
    }
}