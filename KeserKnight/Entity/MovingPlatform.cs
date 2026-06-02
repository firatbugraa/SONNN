using System;
using System.Drawing;

namespace KeserKnight.Entity
{
    public class MovingPlatform
    {
        public Rectangle Hitbox { get; private set; }

        // Hareket tipi kontrolcüsü
        public enum MovementType { Horizontal, Vertical }
        public MovementType Type { get; private set; }

        private int startCoord;
        private int endCoord;
        private int speed = 4;
        private int direction = 1;

        public MovingPlatform(int x, int y, int width, int height, int travelDistance, MovementType type)
        {
            Hitbox = new Rectangle(x, y, width, height);
            this.Type = type;

            if (type == MovementType.Horizontal)
            {
                startCoord = x;
                endCoord = x + travelDistance;
            }
            else
            {
                startCoord = y;
                endCoord = y + travelDistance;
            }
        }

        public void Update(Player player)
        {
            int dx = 0;
            int dy = 0;

            if (Type == MovementType.Horizontal)
            {
                int nextX = Hitbox.X + (speed * direction);
                if (nextX >= endCoord) { nextX = endCoord; direction = -1; }
                else if (nextX <= startCoord) { nextX = startCoord; direction = 1; }

                dx = nextX - Hitbox.X;
                Hitbox = new Rectangle(nextX, Hitbox.Y, Hitbox.Width, Hitbox.Height);
            }
            else // Vertical (Dikey asansör hareketi)
            {
                int nextY = Hitbox.Y + (speed * direction);
                // Dikey eksende aşağı/yukarı sınır kontrolü
                if (nextY >= endCoord) { nextY = endCoord; direction = -1; }
                else if (nextY <= startCoord) { nextY = startCoord; direction = 1; }

                dy = nextY - Hitbox.Y;
                Hitbox = new Rectangle(Hitbox.X, nextY, Hitbox.Width, Hitbox.Height);
            }

            // Oyuncu platformun üstünde mi kontrolü
            bool isPlayerOnTop = player.Hitbox.X + player.Hitbox.Width > Hitbox.X &&
                                 player.Hitbox.X < Hitbox.Right &&
                                 Math.Abs(player.Hitbox.Bottom - Hitbox.Y) < 8 &&
                                 player.VerticalVelocity >= 0;

            if (isPlayerOnTop)
            {
                // Yatayda hareket ettir
                player.X += dx;
                // Dikeyde asansörle birlikte yukarı/aşağı taşı usta
                player.Y += dy;

                // Karakteri platformun tam üst çizgisine mühürle
                player.Y = Hitbox.Y - player.Hitbox.Height;
            }
        }

        public void Draw(Graphics g, int currentRoom)
        {
            // Sadece orman odalarındaysa (1-7 arası) yosunlu dokuyu çiz
            if (currentRoom <= 7)
            {
                // Zemin rengi
                using (SolidBrush dirtBrush = new SolidBrush(Color.FromArgb(14, 28, 28)))
                {
                    g.FillRectangle(dirtBrush, Hitbox);
                }

                Image tileImg = KeserKnight.Properties.Resources.mist_forest_background_tiles;
                if (tileImg != null)
                {
                    int srcStartX = 48;
                    int srcStartY = 16;
                    int yVisualOffset = 40;
                    int srcWidth = (tileImg.Width / 2) - srcStartX;
                    int srcHeight = tileImg.Height - srcStartY;
                    float scale = 2.5f;
                    int destWidth = (int)(srcWidth * scale);
                    int destHeight = (int)(srcHeight * scale);

                    for (int x = Hitbox.X; x < Hitbox.Right; x += destWidth)
                    {
                        int currentDestWidth = Math.Min(destWidth, Hitbox.Right - x);
                        int currentSrcWidth = (int)(currentDestWidth / scale);
                        int currentDestHeight = Math.Min(destHeight, Hitbox.Height + yVisualOffset);
                        int currentSrcHeight = (int)(currentDestHeight / scale);

                        Rectangle destRect = new Rectangle(x, Hitbox.Y - yVisualOffset, currentDestWidth, currentDestHeight);
                        Rectangle srcRect = new Rectangle(srcStartX, srcStartY, currentSrcWidth, currentSrcHeight);

                        g.DrawImage(tileImg, destRect, srcRect, GraphicsUnit.Pixel);
                    }
                }
            }
            else if (currentRoom >= 13)
            {
                // Şehir/Kale temasına uygun hareketli platform
                using (SolidBrush cityBrush = new SolidBrush(Color.FromArgb(20, 25, 35)))
                using (Pen metalPen = new Pen(Color.FromArgb(80, 95, 115), 3f))
                {
                    g.FillRectangle(cityBrush, Hitbox);
                    g.DrawRectangle(metalPen, Hitbox.X, Hitbox.Y, Hitbox.Width, Hitbox.Height);
                    g.DrawLine(metalPen, Hitbox.X + 4, Hitbox.Y + 4, Hitbox.Right - 4, Hitbox.Y + 4);
                }
            }
            else
            {
                // Geriye kalan tanımlanmamış her yer için yedek kahverengi (Hata önleyici)
                g.FillRectangle(Brushes.SaddleBrown, Hitbox);
            }
        }
    }
}