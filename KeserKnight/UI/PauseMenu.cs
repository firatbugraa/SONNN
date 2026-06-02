using System.Drawing;
using System.Windows.Forms;

namespace KeserKnight.UI
{
    public static class PauseMenuUI
    {
        public static void Draw(Graphics g, int pauseSelection, Rectangle resumeBtn, Rectangle controlsBtn, Rectangle menuBtn)
        {
            // Yarı saydam karanlık arka plan
            using (SolidBrush darkBg = new SolidBrush(Color.FromArgb(150, 10, 14, 25)))
            {
                // Ekranı tamamen kaplayacak dev bir dikdörtgen
                g.FillRectangle(darkBg, 0, 0, 3000, 2000);
            }

            // Başlık
            using (Font titleFont = new Font("Impact", 68, FontStyle.Bold))
            {
                string titleText = "OYUN DURAKLATILDI";
                int titleX = (1920 - TextRenderer.MeasureText(titleText, titleFont).Width) / 2;
                g.DrawString(titleText, titleFont, Brushes.Gold, titleX, 150);
            }

            using (Font btnFont = new Font("Arial", 18, FontStyle.Bold))
            using (Pen selectPen = new Pen(Color.White, 5))
            using (Pen cyanPen = new Pen(Color.Cyan, 1))
            using (Pen redPen = new Pen(Color.Red, 1))
            {
                // DEVAM ET Butonu
                g.FillRectangle(Brushes.DarkBlue, resumeBtn);
                g.DrawRectangle(pauseSelection == 0 ? selectPen : cyanPen, resumeBtn);
                DrawCenteredText(g, "DEVAM ET", btnFont, Brushes.White, resumeBtn);

                // KONTROLLER Butonu
                g.FillRectangle(Brushes.DarkSlateGray, controlsBtn);
                g.DrawRectangle(pauseSelection == 1 ? selectPen : cyanPen, controlsBtn);
                DrawCenteredText(g, "KONTROLLER", btnFont, Brushes.White, controlsBtn);

                // ANA MENÜ Butonu
                g.FillRectangle(Brushes.DarkRed, menuBtn);
                g.DrawRectangle(pauseSelection == 2 ? selectPen : redPen, menuBtn);
                DrawCenteredText(g, "ANA MENÜ", btnFont, Brushes.White, menuBtn);
            }
        }

        // --- YAZILARI KUTU İÇİNE KUSURSUZ ORTALAYAN YARDIMCI METOT ---
        private static void DrawCenteredText(Graphics g, string text, Font font, Brush brush, Rectangle rect)
        {
            // Yazının genişliğini ve yüksekliğini ölç
            int textWidth = TextRenderer.MeasureText(text, font).Width;
            int textHeight = TextRenderer.MeasureText(text, font).Height;

            // Kutunun merkezini bulup yazıyı oraya hizala
            int x = rect.X + (rect.Width - textWidth) / 2;
            int y = rect.Y + (rect.Height - textHeight) / 2;

            g.DrawString(text, font, brush, x, y);
        }
    }
}