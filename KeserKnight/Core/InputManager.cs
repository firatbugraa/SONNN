using System;
using System.Windows.Forms;
using KeserKnight.Entity;
using KeserKnight.Combat;

namespace KeserKnight.Core
{
    public class InputManager
    {
        public void HandleMenuInput(KeyEventArgs e, ref int menuSelection, bool hasSaveData, Action onStartGame, Action onContinueGame)
        {
            // Toplam menü seçeneği sayısını belirliyoruz (Kayıt varsa 3 buton, yoksa 2 buton)
            int totalOptions = hasSaveData ? 3 : 2;

            // Yukarı Ok veya W (Menüde yukarı çık)
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
            {
                menuSelection--;
                if (menuSelection < 0) menuSelection = totalOptions - 1;
            }

            // Aşağı Ok veya S (Menüde aşağı in)
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S)
            {
                menuSelection++;
                if (menuSelection >= totalOptions) menuSelection = 0;
            }

            // Enter veya Space ile Seçim Yapma
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                if (hasSaveData)
                {
                    // 3 Seçenekli Senaryo
                    if (menuSelection == 0) onContinueGame?.Invoke(); // DEVAM ET
                    else if (menuSelection == 1) onStartGame?.Invoke(); // YENİ OYUN
                    else if (menuSelection == 2) Application.Exit(); // ÇIKIŞ
                }
                else
                {
                    // 2 Seçenekli Senaryo (Sıfırdan başlama)
                    if (menuSelection == 0) onStartGame?.Invoke(); // YENİ OYUN
                    else if (menuSelection == 1) Application.Exit(); // ÇIKIŞ
                }
            }
        }

        public void HandleGameKeyDown(KeyEventArgs e, Player player, AttackSystem attackSystem, bool isGameOver, Action onResetGame)
        {
            if (isGameOver && e.KeyCode == Keys.R)
            {
                onResetGame?.Invoke();
                return;
            }

            if (isGameOver) return;

            if (e.KeyCode == Keys.A) player.MoveLeft = true;
            if (e.KeyCode == Keys.D) player.MoveRight = true;

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.W)
            {
                if (!player.IsJumping)
                {
                    player.VerticalVelocity = player.JumpPower;
                    player.IsJumping = true;
                }
            }

            if (e.KeyCode == Keys.L)
            {
                if (!player.IsAttacking)
                {

                    attackSystem.HandleAttackInput(player);

                    int lungeDistance = 12;

                    if (player.CurrentDirection == Player.Direction.Right)
                    {
                        player.X += lungeDistance;
                    }
                    else if (player.CurrentDirection == Player.Direction.Left)
                    {
                        player.X -= lungeDistance;
                    }
                }
            }
        }


        public void HandleGameKeyUp(KeyEventArgs e, Player player)
        {
            if (e.KeyCode == Keys.A) player.MoveLeft = false;
            if (e.KeyCode == Keys.D) player.MoveRight = false;


            // Oyuncu zıplama tuşunu bıraktığı an (Space veya W)
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.W)
            {
                // Karakter eğer hala yukarı doğru yükseliyorsa (VerticalVelocity negatifse)
                if (player.IsJumping && player.VerticalVelocity < 0)
                {

                    // Bu değer karakterin havada tık diye süzülüp erken düşmesini sağlar.
                    player.VerticalVelocity *= 0.4f;
                }
            }

        }

        // --- ENÜM DESTEKLİ HIZLANDIRILMIŞ METOT ---
        // 'string' yerine doğrudan Form1'in kendi GameState enum yapısını referans alarak 
        // metinsel gecikmeleri sıfıra indiriyoruz kanki.
        public bool HandleProcessCmdKey(Keys keyData, ref int pauseSelection, ref Form1.GameState gameState, Action resumeAction, Action mainMenuAction)
        {
            // 1. Oyun oynanırken ESC basılırsa oyunu durdur
            if (gameState == Form1.GameState.Playing && keyData == Keys.Escape)
            {
                gameState = Form1.GameState.Paused;
                pauseSelection = 0;
                return true;
            }

            // 2. Oyun zaten duraklatılmışsa (ESC Menüsündeyken)
            else if (gameState == Form1.GameState.Paused)
            {
                if (keyData == Keys.Escape)
                {
                    resumeAction?.Invoke();
                    gameState = Form1.GameState.Playing;
                    return true;
                }

                // Yukarı Taşıma (W veya Yukarı Ok)
                if (keyData == Keys.W || keyData == Keys.Up)
                {
                    pauseSelection = (pauseSelection - 1 + 3) % 3;
                    return true;
                }

                // Aşağı Taşıma (S veya Aşağı Ok)
                if (keyData == Keys.S || keyData == Keys.Down)
                {
                    pauseSelection = (pauseSelection + 1) % 3;
                    return true;
                }

                // --- ENTER VE SPACE TETİKLEME MOTORU ---
                if (keyData == Keys.Enter || keyData == Keys.Space)
                {
                    if (pauseSelection == 0) // DEVAM ET
                    {
                        resumeAction?.Invoke();
                        gameState = Form1.GameState.Playing;
                    }
                    else if (pauseSelection == 1) // KONTROLLER (Ayarlar yerine)
                    {
                        // Form1'deki mevcut Settings statü'sünü Kontroller ekranımız olarak kullanıyoruz
                        gameState = Form1.GameState.Settings;
                    }
                    else if (pauseSelection == 2) // ANA MENÜ
                    {
                        mainMenuAction?.Invoke();
                        gameState = Form1.GameState.MainMenu;
                    }
                    return true;
                }
            }
            // 3. Kontroller Ekranındayken Çıkış Yapma (Pause menüsüne geri döner)
            else if (gameState == Form1.GameState.Settings)
            {
                if (keyData == Keys.Escape || keyData == Keys.Enter || keyData == Keys.Space)
                {
                    gameState = Form1.GameState.Paused;
                    return true;
                }
            }

            return false;
        }
    }
}