using System;
using System.Drawing;
using System.Windows.Forms;

namespace KeserKnight.UI
{
    public static class ControlsUI
    {
        public static void Draw(Graphics g, int screenWidth, int screenHeight)
        {
            // 1. Yarı saydam siyah arka plan (oyunu gölgelemesi için)
            using (SolidBrush darkBg = new SolidBrush(Color.FromArgb(200, 10, 14, 25)))
            {
                g.FillRectangle(darkBg, 0, 0, screenWidth, screenHeight);
            }

            // 2. Ortaya çerçeveli menü kutusu (Fiziksel boyutları koruyoruz, fontları küçülttük)
            int boxWidth = 800;
            int boxHeight = 720;
            int boxX = (screenWidth - boxWidth) / 2;
            int boxY = (screenHeight - boxHeight) / 2;
            Rectangle boxRect = new Rectangle(boxX, boxY, boxWidth, boxHeight);

            using (SolidBrush boxBrush = new SolidBrush(Color.FromArgb(255, 20, 25, 35)))
            using (Pen borderPen = new Pen(Color.Cyan, 4f))
            using (Pen innerPen = new Pen(Color.FromArgb(100, 255, 255, 255), 2f))
            {
                g.FillRectangle(boxBrush, boxRect);
                g.DrawRectangle(borderPen, boxRect);
                g.DrawRectangle(innerPen, boxRect.X + 10, boxRect.Y + 10, boxRect.Width - 20, boxRect.Height - 20);
            }

            // --- FONT VE RENK TANIMLARI (Tasarım Tutarlılığı İçin) ---
            using (Font titleFont = new Font("Impact", 44, FontStyle.Bold)) // Başlık fontu biraz küçültüldü
            using (Font labelFont = new Font("Arial", 16, FontStyle.Bold)) // Label fontu küçültüldü
            using (Font keyFont = new Font("Impact", 20)) // Tuş fontu küçültüldü
            using (Font cheatFont = new Font("Arial", 12, FontStyle.Italic)) // Hile başlığı fontu küçültüldü
            using (Font infoFont = new Font("Arial", 12, FontStyle.Italic)) // Çıkış bilgisi fontu
            {
                // 3. "KONTROLLER" Başlığını Tam Ortalama
                string titleText = "KONTROLLER";
                int titleTextWidth = TextRenderer.MeasureText(titleText, titleFont).Width;
                int titleX = boxX + (boxWidth - titleTextWidth) / 2;
                g.DrawString(titleText, titleFont, Brushes.Gold, titleX, boxY + 30);

                // --- KONTROL LİSTESİ (Düzeltilmiş Kolon Yapısı) ---
                int startY = boxY + 130;
                int spacing = 45;
                int col1 = boxX + 60;  // Etiketlerin X konumu
                int col2 = boxX + 350; // Tuşların X konumu

                // Temel Hareketler
                g.DrawString("Hareket Et:", labelFont, Brushes.LightGray, col1, startY);
                // image_17.png'deki karmaşık SOL/SAĞ OK yazısını image_18.png'deki gibi netleştirdik
                g.DrawString("A / D  (VEYA  SOL / SAĞ OK)", keyFont, Brushes.Cyan, col2, startY - 3);

                g.DrawString("Zıplama:", labelFont, Brushes.LightGray, col1, startY + spacing);
                g.DrawString("W / SPACE / Z / J", keyFont, Brushes.Cyan, col2, startY + spacing - 3);

                g.DrawString("Eğilme:", labelFont, Brushes.LightGray, col1, startY + spacing * 2);
                g.DrawString("S / AŞAĞI OK", keyFont, Brushes.Cyan, col2, startY + spacing * 2 - 3);

                g.DrawString("Kılıç Saldırısı:", labelFont, Brushes.LightGray, col1, startY + spacing * 3);
                g.DrawString("L", keyFont, Brushes.Tomato, col2, startY + spacing * 3 - 3);

                g.DrawString("Satın Alma:", labelFont, Brushes.LightGray, col1, startY + spacing * 4);
                g.DrawString("YUKARI OK", keyFont, Brushes.Gold, col2, startY + spacing * 4 - 3);

                // 4. "System Tuşları" Ara Başlığını Tam Ortalama
                string systemTitleText = "--- System Tuşları ---";
                g.DrawLine(Pens.Gray, boxX + 40, startY + spacing * 5 + 10, boxX + boxWidth - 40, startY + spacing * 5 + 10);

                using (Font subHeaderFont = new Font("Arial", 14, FontStyle.Italic))
                {
                    int systemTitleTextWidth = TextRenderer.MeasureText(systemTitleText, subHeaderFont).Width;
                    int systemTitleX = boxX + (boxWidth - systemTitleTextWidth) / 2;
                    g.DrawString(systemTitleText, subHeaderFont, Brushes.Gray, systemTitleX, startY + spacing * 5 + 15);
                }

                // Sistem Tuşları Listesi
                g.DrawString("Duraklat (Pause):", labelFont, Brushes.LightGray, col1, startY + spacing * 6);
                g.DrawString("ESC", keyFont, Brushes.White, col2, startY + spacing * 6 - 3);

                g.DrawString("Yeniden Başla:", labelFont, Brushes.LightGray, col1, startY + spacing * 7);
                g.DrawString("R  (Öldükten Sonra)", keyFont, Brushes.White, col2, startY + spacing * 7 - 3);

                g.DrawString("Tam Ekran:", labelFont, Brushes.LightGray, col1, startY + spacing * 8);
                g.DrawString("F11", keyFont, Brushes.White, col2, startY + spacing * 8 - 3);

                // 5. "Hileler" Ara Başlığını Tam Ortalama
                string cheatsTitleText = "--- Gizli Hileler ---";
                g.DrawLine(Pens.DarkRed, boxX + 40, startY + spacing * 9 + 10, boxX + boxWidth - 40, startY + spacing * 9 + 10);

                int cheatsTitleTextWidth = TextRenderer.MeasureText(cheatsTitleText, cheatFont).Width;
                int cheatsTitleX = boxX + (boxWidth - cheatsTitleTextWidth) / 2;
                g.DrawString(cheatsTitleText, cheatFont, Brushes.Tomato, cheatsTitleX, startY + spacing * 9 + 15);

                // Hileler Listesi
                g.DrawString("Ölümsüzlük (God Mode):", labelFont, Brushes.DarkGray, col1, startY + spacing * 10);
                g.DrawString("G", keyFont, Brushes.Magenta, col2, startY + spacing * 10 - 3);

                g.DrawString("Uçma Modu (Fly Mode):", labelFont, Brushes.DarkGray, col1, startY + spacing * 11);
                g.DrawString("H", keyFont, Brushes.LimeGreen, col2, startY + spacing * 11 - 3);

                // 6. Çıkış Bilgisini Tam Ortalama
                string exitInfoText = "Geri dönmek için ESC veya ENTER'a bas";
                int exitInfoTextWidth = TextRenderer.MeasureText(exitInfoText, infoFont).Width;
                int exitInfoX = boxX + (boxWidth - exitInfoTextWidth) / 2;
                g.DrawString(exitInfoText, infoFont, Brushes.Gray, exitInfoX, boxY + boxHeight - 40);
            }
        }
    }
}