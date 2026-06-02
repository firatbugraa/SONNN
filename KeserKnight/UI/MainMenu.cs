using System.Drawing;
using System.Windows.Forms;

namespace KeserKnight.UI
{
    public static class MainMenuUI
    {
        // continueBtn boş (Rectangle.Empty) gelebilir, onu kontrol edip çiziyoruz
        public static void Draw(Graphics g, int menuSelection, Rectangle startBtn, Rectangle exitBtn, Rectangle continueBtn, bool hasSaveData)
        {
            g.Clear(Color.FromArgb(11, 11, 26));

            // Yeni ve Özgün Oyun Başlığı
            using (Font titleFont = new Font("Impact", 68, FontStyle.Bold))
            {
                string titleText = "KESER KNIGHT";
                int titleX = (1920 - TextRenderer.MeasureText(titleText, titleFont).Width) / 2;
                g.DrawString(titleText, titleFont, Brushes.Gold, titleX, 220);

                // Altındaki o "C# REMAKE" yazısı tamamen silindi!
            }

            using (Font buttonFont = new Font("Arial", 18, FontStyle.Bold))
            using (Pen selectPen = new Pen(Color.White, 5))
            using (Pen cyanPen = new Pen(Color.Cyan, 1))
            using (Pen redPen = new Pen(Color.Red, 1))
            {
                // Eğer "Devam Et" butonu aktifse (Kayıtlı oyun varsa)
                if (hasSaveData && continueBtn != Rectangle.Empty)
                {
                    g.FillRectangle(Brushes.DarkSlateGray, continueBtn);

                    // Menüde 0. index her zaman en üstteki butondur
                    if (menuSelection == 0) g.DrawRectangle(selectPen, continueBtn);
                    else g.DrawRectangle(cyanPen, continueBtn);

                    g.DrawString("DEVAM ET", buttonFont, Brushes.White, continueBtn.X + 85, continueBtn.Y + 15);
                }

                // Oyuna Başla Butonu (Kayıt varsa index 1, yoksa index 0 olur)
                int startIndex = hasSaveData ? 1 : 0;

                g.FillRectangle(Brushes.DarkBlue, startBtn);
                if (menuSelection == startIndex) g.DrawRectangle(selectPen, startBtn);
                else g.DrawRectangle(cyanPen, startBtn);
                g.DrawString("YENİ OYUN", buttonFont, Brushes.White, startBtn.X + 75, startBtn.Y + 15);

                // Çıkış Yap Butonu (Kayıt varsa index 2, yoksa index 1 olur)
                int exitIndex = hasSaveData ? 2 : 1;

                g.FillRectangle(Brushes.DarkRed, exitBtn);
                if (menuSelection == exitIndex) g.DrawRectangle(selectPen, exitBtn);
                else g.DrawRectangle(redPen, exitBtn);
                g.DrawString("ÇIKIŞ YAP", buttonFont, Brushes.White, exitBtn.X + 85, exitBtn.Y + 15);
            }
        }
    }
}