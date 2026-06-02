using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace KeserKnight.Entity
{
    public class CrimsonKnight
    {
        private Random rand = new Random();

        public Rectangle Hitbox { get; private set; }
        public int MaxHealth { get; private set; } = 200;
        public int CurrentHealth { get; private set; } = 200;
        public bool IsDead { get; private set; } = false;
        public int HurtTimer { get; private set; } = 0;

        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public bool FacingLeft { get; private set; } = true;

        private int normalSpeed = 5;
        private int chargeSpeed = 16;
        private float verticalVelocity = 0;
        private const float gravity = 1.8f;
        private int groundY = 870;

        public enum BossState { WalkTowardPlayer, ChargePrep, DashAttack, JumpSlash, FallingSlash, PhaseTransition, Recovery, Dead }
        public BossState CurrentState { get; private set; } = BossState.WalkTowardPlayer;

        private int stateTimer = 0;
        private int cooldownTimer = 30;
        private bool isPhase2 = false;

        public bool IsPhase3 { get; private set; } = false;
        private bool transitionTriggered = false;
        private bool phase3TransitionTriggered = false;

        private int comboStep = 0;
        private int maxCombo = 2;

        public bool SequenceFinished { get; private set; } = false;
        private int explosionCounter = 0;

        public Rectangle AttackHitbox { get; private set; }
        public bool IsAttacking { get; private set; } = false;

        private Image imgIdleP1 = Properties.Resources.crimson_p1_idle;
        private Image imgIdleP2 = Properties.Resources.crimson_p2_idle;
        private Image imgWalkP1 = Properties.Resources.crimson_p1_walk;
        private Image imgWalkP2 = Properties.Resources.crimson_p2_walk;
        private Image imgDashP1 = Properties.Resources.crimson_p1_dash;
        private Image imgDashP2 = Properties.Resources.crimson_p2_attack_dash;
        private Image imgSlashP1 = Properties.Resources.crimson_p1_attack_slash;
        private Image imgSlashP2 = Properties.Resources.crimson_p2_attack_slash;
        private Image imgJump = Properties.Resources.crimson_p2_attack_jumping;
        private Image imgDeathP1 = Properties.Resources.crimson_p1_death;
        private Image imgDeathP2 = Properties.Resources.crimson_p2_death;
        private Image imgStab = Properties.Resources.crimson_p1_attack_stab;
        private Image imgSpear = Properties.Resources.crimson_p2_attack_spear;

        public CrimsonKnight(int x, int y, int width, int height)
        {
            this.X = x;
            this.Y = y;
            this.Width = width;
            this.Height = height;

            UpdateHitbox();
        }

        private void UpdateHitbox()
        {
            this.Hitbox = new Rectangle(X, Y, Width, Height);
        }

        public void Update(Player player)
        {
            if (SequenceFinished) return;

            if (CurrentState == BossState.Dead)
            {
                stateTimer++;
                IsAttacking = false;
                AttackHitbox = Rectangle.Empty;
                verticalVelocity = 0;

                if (stateTimer >= 120)
                {
                    SequenceFinished = true;
                }
                return;
            }

            if (HurtTimer > 0) HurtTimer--;

            // Evre 2 Tetikleme (%50 Can)
            if (!transitionTriggered && CurrentHealth <= MaxHealth / 2)
            {
                transitionTriggered = true;
                stateTimer = 0;
                CurrentState = BossState.PhaseTransition;
            }

            // Evre 3 Tetikleme (%20 Can)
            if (transitionTriggered && !phase3TransitionTriggered && CurrentHealth <= 40)
            {
                phase3TransitionTriggered = true;
                IsPhase3 = true;

                normalSpeed = 13;
                chargeSpeed = 27;
                maxCombo = 4;
                cooldownTimer = 0;
            }

            stateTimer++;

            if (CurrentState != BossState.PhaseTransition && (Y + Height < groundY || verticalVelocity < 0))
            {
                verticalVelocity += gravity;
                Y += (int)verticalVelocity;
                if (Y + Height >= groundY)
                {
                    Y = groundY - Height;
                    verticalVelocity = 0;
                }
            }

            bool hitEdge = false;
            if (transitionTriggered)
            {
                if (X <= 305 && FacingLeft) hitEdge = true;
                if (X + Width >= 1615 && !FacingLeft) hitEdge = true;
            }

            if (hitEdge && (CurrentState == BossState.WalkTowardPlayer || CurrentState == BossState.DashAttack))
            {
                stateTimer = 0;
                IsAttacking = false;
                AttackHitbox = Rectangle.Empty;
                FacingLeft = !FacingLeft;
                comboStep = maxCombo;
                CurrentState = BossState.Recovery;
            }

            switch (CurrentState)
            {
                case BossState.PhaseTransition:
                    IsAttacking = false;
                    AttackHitbox = Rectangle.Empty;
                    verticalVelocity = 0;
                    if (stateTimer >= 60)
                    {
                        isPhase2 = true;
                        normalSpeed = 9;
                        chargeSpeed = 22;
                        maxCombo = 3;
                        stateTimer = 0;
                        cooldownTimer = 0;
                        CurrentState = BossState.WalkTowardPlayer;
                    }
                    break;

                case BossState.WalkTowardPlayer:
                    IsAttacking = false;
                    AttackHitbox = Rectangle.Empty;
                    FacingLeft = (player.Hitbox.X + player.Hitbox.Width / 2) < (X + Width / 2);

                    if (cooldownTimer > 0) cooldownTimer--;
                    else
                    {
                        X += FacingLeft ? -normalSpeed : normalSpeed;

                        int requiredWalkTime = IsPhase3 ? 15 : 40;
                        if (stateTimer >= requiredWalkTime)
                        {
                            stateTimer = 0;
                            comboStep = 1;
                            if (rand.Next(100) < 60) CurrentState = BossState.ChargePrep;
                            else CurrentState = BossState.JumpSlash;
                        }
                    }
                    break;

                case BossState.ChargePrep:
                    IsAttacking = false;
                    AttackHitbox = Rectangle.Empty;

                    int prepDuration = IsPhase3 ? 6 : (isPhase2 ? 12 : 20);
                    if (stateTimer >= prepDuration)
                    {
                        stateTimer = 0;
                        CurrentState = BossState.DashAttack;
                    }
                    break;

                case BossState.DashAttack:
                    IsAttacking = true;
                    X += FacingLeft ? -chargeSpeed : chargeSpeed;

                    int currentAttackRange = IsPhase3 ? 130 : 80;
                    AttackHitbox = new Rectangle(FacingLeft ? X - currentAttackRange : X + Width, Y + 30, currentAttackRange, Height - 40);

                    int dashDuration = IsPhase3 ? 14 : 22;
                    if (stateTimer >= dashDuration)
                    {
                        stateTimer = 0;
                        if (comboStep < maxCombo)
                        {
                            comboStep++;
                            CurrentState = BossState.JumpSlash;
                        }
                        else
                        {
                            CurrentState = BossState.Recovery;
                        }
                    }
                    break;

                case BossState.JumpSlash:
                    IsAttacking = false;
                    AttackHitbox = Rectangle.Empty;

                    if (stateTimer == 1) verticalVelocity = IsPhase3 ? -38 : -32;

                    if (transitionTriggered)
                    {
                        if (FacingLeft && X > 310) X -= 4;
                        else if (!FacingLeft && X + Width < 1610) X += 4;
                    }
                    else
                    {
                        X += FacingLeft ? -4 : 4;
                    }

                    if (verticalVelocity > 0)
                    {
                        stateTimer = 0;
                        CurrentState = BossState.FallingSlash;
                    }
                    break;

                case BossState.FallingSlash:
                    IsAttacking = true;
                    verticalVelocity = IsPhase3 ? 36 : (isPhase2 ? 28 : 22);
                    AttackHitbox = new Rectangle(X - 20, Y + Height - 10, Width + 40, 50);

                    if (Y + Height >= groundY - 5)
                    {
                        stateTimer = 0;
                        AttackHitbox = Rectangle.Empty;

                        if (comboStep < maxCombo)
                        {
                            comboStep++;
                            FacingLeft = (player.Hitbox.X + player.Hitbox.Width / 2) < (X + Width / 2);
                            CurrentState = BossState.DashAttack;
                        }
                        else
                        {
                            CurrentState = BossState.Recovery;
                        }
                    }
                    break;

                case BossState.Recovery:
                    IsAttacking = false;
                    AttackHitbox = Rectangle.Empty;

                    int requiredRecovery = IsPhase3 ? 5 : (isPhase2 ? 18 : 45);
                    if (stateTimer >= requiredRecovery)
                    {
                        stateTimer = 0;
                        cooldownTimer = IsPhase3 ? 0 : (isPhase2 ? 8 : 35);
                        CurrentState = BossState.WalkTowardPlayer;
                    }
                    break;
            }

            if (transitionTriggered)
            {
                if (X < 300) X = 300;
                if (X + Width > 1620) X = 1620 - Width;
            }
            else
            {
                if (X < 10) X = 10;
                if (X + Width > 1910) X = 1910 - Width;
            }

            UpdateHitbox();
        }

        public void TakeDamage(int amount)
        {
            if (IsDead || HurtTimer > 0 || CurrentState == BossState.PhaseTransition) return;

            CurrentHealth -= amount;
            HurtTimer = 15;

            if (CurrentHealth <= 0)
            {
                CurrentHealth = 0;
                IsDead = true;
                stateTimer = 0;
                CurrentState = BossState.Dead;
            }
        }

        public void Draw(Graphics g)
        {
            if (SequenceFinished) return;

            // 2.0 Kat Çizim Ölçeklendirme Alanı
            float scaleFactor = 2.0f;
            int renderWidth = (int)(Width * scaleFactor);
            int renderHeight = (int)(Height * scaleFactor);

            int offsetX = X - (renderWidth - Width) / 2;
            int offsetY = Y - (renderHeight - Height) + 12;

            Rectangle destRect = new Rectangle(offsetX, offsetY, renderWidth, renderHeight);

            // Yenilgi Sekansı ve Ölüm Efektleri
            if (CurrentState == BossState.Dead)
            {
                Image activeDeathImg = IsPhase3 ? imgDeathP2 : imgDeathP1;

                if (activeDeathImg != null)
                {
                    if (FacingLeft)
                    {
                        GraphicsState state = g.Save();
                        g.TranslateTransform(destRect.X + destRect.Width, destRect.Y);
                        g.ScaleTransform(-1, 1);
                        g.DrawImage(activeDeathImg, 0, 0, destRect.Width, destRect.Height);
                        g.Restore(state);
                    }
                    else
                    {
                        g.DrawImage(activeDeathImg, destRect);
                    }
                }

                explosionCounter++;
                if (explosionCounter % 6 == 0)
                {
                    int exX = offsetX + rand.Next(-15, renderWidth);
                    int exY = offsetY + rand.Next(-15, renderHeight);
                    int exSize = rand.Next(20, 45);
                    g.FillRectangle(Brushes.Gold, exX, exY, exSize, exSize);
                    g.FillRectangle(Brushes.Orange, exX + 4, exY + 4, exSize - 8, exSize - 8);
                }
                return;
            }

            if (HurtTimer > 0 && (HurtTimer % 4 < 2)) return;

            // Evreye Uygun Doğru Görsel Seçimi
            Image currentBaseIdle = isPhase2 ? imgIdleP2 : imgIdleP1;
            Image currentBaseWalk = isPhase2 ? imgWalkP2 : imgWalkP1;
            Image activeSheet = currentBaseIdle;

            switch (CurrentState)
            {
                case BossState.WalkTowardPlayer:
                    activeSheet = (cooldownTimer == 0) ? currentBaseWalk : currentBaseIdle;
                    break;
                case BossState.ChargePrep:
                    activeSheet = isPhase2 ? imgSpear : imgStab;
                    break;
                case BossState.DashAttack:
                    if (isPhase2)
                    {
                        activeSheet = (stateTimer % 2 == 0) ? imgDashP2 : imgSlashP2;
                    }
                    else
                    {
                        activeSheet = imgSlashP1;
                    }
                    break;
                case BossState.JumpSlash:
                case BossState.FallingSlash:
                    activeSheet = imgJump;
                    break;
                case BossState.PhaseTransition:
                case BossState.Recovery:
                    activeSheet = currentBaseIdle;
                    break;
            }

            if (activeSheet != null)
            {
                if (FacingLeft)
                {
                    GraphicsState state = g.Save();
                    g.TranslateTransform(destRect.X + destRect.Width, destRect.Y);
                    g.ScaleTransform(-1, 1);
                    g.DrawImage(activeSheet, 0, 0, destRect.Width, destRect.Height);
                    g.Restore(state);
                }
                else
                {
                    g.DrawImage(activeSheet, destRect);
                }
            }

            // Sağlık Barı ve Başlık Arayüzü Çizimi
            int barWidth = 800; int barHeight = 28; int barX = (1920 - barWidth) / 2; int barY = 120;
            g.FillRectangle(Brushes.Black, barX, barY, barWidth, barHeight);

            float healthRatio = (float)CurrentHealth / MaxHealth;
            int currentBarWidth = (int)(barWidth * healthRatio);

            Color barColor = IsPhase3 ? Color.FromArgb(180, 0, 0) : (isPhase2 ? Color.FromArgb(255, 0, 50) : Color.FromArgb(230, 20, 20));
            using (SolidBrush healthBrush = new SolidBrush(barColor))
                g.FillRectangle(healthBrush, barX, barY, currentBarWidth, barHeight);

            using (Pen borderPen = new Pen(Color.Goldenrod, 4f))
                g.DrawRectangle(borderPen, barX, barY, barWidth, barHeight);

            using (Font font = new Font("Impact", 20, FontStyle.Regular))
            {
                string label = "CRIMSON KNIGHT - THE RIVAL";
                if (IsPhase3) label = "CRIMSON KNIGHT - DESPERATE LAST STAND (PHASE 3)";
                else if (isPhase2) label = "CRIMSON KNIGHT - UNLEASHED RIVAL (PHASE 2)";

                g.DrawString(label, font, IsPhase3 ? Brushes.Red : (isPhase2 ? Brushes.Tomato : Brushes.White), barX, barY - 38);
            }
        }
    }
}