using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace KeserKnight.Entity
{
    public class Enemy
    {
        private int _x;
        private int _y;
        private int _width;
        private int _height;

        public int X
        {
            get => _x;
            set { _x = value; UpdateHitbox(); }
        }

        public int Y
        {
            get => _y;
            set { _y = value; UpdateHitbox(); }
        }

        public int Width => _width;
        public int Height => _height;

        public Rectangle Hitbox => IsDead ? Rectangle.Empty : _hitbox;
        private Rectangle _hitbox;

        private int speed = 4;
        private int direction = 1;
        private int leftBound;
        private int rightBound;

        // --- 🎥 ROYALSHIELD MİMARİSİ DOSYA BAĞLANTILARI ---
        private Image imgIdle = KeserKnight.Properties.Resources.Idle_enemy;
        private Image imgWalk = KeserKnight.Properties.Resources.Walk_enemy;
        private Image imgAttack = KeserKnight.Properties.Resources.Attack_enemy;

        public enum EnemyState { Idle, Walk, Attack, Hurt }
        public EnemyState CurrentState { get; set; } = EnemyState.Idle;
        public bool IsFacingLeft { get; set; } = true;

        private int detectionRange = 400;
        private int attackRange = 120;
        private int attackCooldown = 0;
        public bool IsEnemyAttacking = false;
        public Rectangle EnemyAttackHitbox { get; set; }
        public int EnemyAttackTimer = 0;

        public int Health { get; set; } = 20;
        public bool IsHurt { get; set; } = false;
        public int HurtTimer { get; set; } = 0;
        public bool IsDead { get; set; } = false;
        public bool IsGrounded { get; set; } = false;
        public float DeathRotation { get; set; } = 0f;

        private float velocityX;
        private float velocityY;

        public Enemy(int x, int y, int width, int height, int patrolRange, Image texture = null)
        {
            _x = x;
            _y = y;
            _width = width;
            _height = height;
            leftBound = x - patrolRange;
            rightBound = x + patrolRange;
            this.Health = 20;

            UpdateHitbox();
        }

        private void UpdateHitbox()
        {
            int paddingX = 14;
            int topOffset = 12;
            _hitbox = new Rectangle(_x + paddingX, _y + topOffset, _width - (paddingX * 2), _height - topOffset);
        }

        public void TakeDamage(int damage, int hitDirection)
        {
            // EĞER DÜŞMAN ÖLÜYSE VEYA ZATEN HASAR YEME (SERSEMLEME) SÜRESİNDEYSE YENİ HASARI İPTAL ET!
            if (IsDead || HurtTimer > 0) return;

            Health -= damage;
            IsHurt = true;

            // Bu 15 karelik süre boyunca düşman başka hasar alamaz (Multi-hit bug'ı engellendi)
            HurtTimer = 15;

            velocityX = hitDirection * 12;
            velocityY = 0;

            if (Health <= 0)
            {
                IsDead = true;
                IsHurt = false;
                velocityY = -22;
                velocityX = hitDirection * 5;
                DeathRotation = 90f;
            }
        }

        public void Update(List<Rectangle> platforms, Player player)
        {
            if (IsDead)
            {
                if (!IsGrounded)
                {
                    velocityY += 1.2f;
                    _x += (int)velocityX;
                    _y += (int)velocityY;
                    UpdateHitbox();

                    if (Form1.GlobalPlatforms != null)
                    {
                        foreach (var platform in Form1.GlobalPlatforms)
                        {
                            if (this._hitbox.IntersectsWith(platform) && velocityY > 0)
                            {
                                _y = platform.Top - _height + 14;
                                velocityY = 0;
                                velocityX = 0;
                                IsGrounded = true;
                                UpdateHitbox();
                                break;
                            }
                        }
                    }
                }
                else
                {
                    HurtTimer++;
                }
                return;
            }

            if (IsHurt)
            {
                HurtTimer--;
                _x += (int)velocityX;
                UpdateHitbox();
                velocityX *= 0.80f;

                CurrentState = EnemyState.Hurt;

                if (HurtTimer <= 0) IsHurt = false;
                return;
            }

            if (attackCooldown > 0) attackCooldown--;

            bool isSamePlatform = Math.Abs((_y + _height) - (player.Y + player.Height)) < 60;
            int distanceToPlayer = Math.Abs((_x + _width / 2) - (player.X + player.Width / 2));

            if (isSamePlatform && distanceToPlayer <= detectionRange)
            {
                if (distanceToPlayer <= attackRange)
                {
                    if (attackCooldown == 0 && !IsEnemyAttacking)
                    {
                        IsEnemyAttacking = true;
                        EnemyAttackTimer = 12;
                        attackCooldown = 60;

                        if (player.X + player.Width / 2 > _x + _width / 2) direction = 1;
                        else direction = -1;

                        if (direction == 1)
                            EnemyAttackHitbox = new Rectangle(_x + _width, _y + 20, attackRange, _height - 40);
                        else
                            EnemyAttackHitbox = new Rectangle(_x - attackRange, _y + 20, attackRange, _height - 40);
                    }
                }
                else
                {
                    IsEnemyAttacking = false;
                    CurrentState = EnemyState.Walk;
                    if (player.X + player.Width / 2 > _x + _width / 2)
                    {
                        _x += speed;
                        direction = 1;
                    }
                    else
                    {
                        _x -= speed;
                        direction = -1;
                    }
                }
            }
            else
            {
                IsEnemyAttacking = false;
                _x += speed * direction;

                if (_x >= rightBound) direction = -1;
                else if (_x <= leftBound) direction = 1;

                CurrentState = EnemyState.Walk;
            }

            if (IsEnemyAttacking)
            {
                CurrentState = EnemyState.Attack;
                EnemyAttackTimer--;
                if (EnemyAttackTimer <= 0)
                {
                    IsEnemyAttacking = false;
                    EnemyAttackHitbox = Rectangle.Empty;
                }
            }

            UpdateHitbox();
        }

        public void Update(List<Rectangle> platforms)
        {
        }

        public void Draw(Graphics g)
        {
            // Orijinal ölüm savrulma/dönme lojiği tamamen korundu
            if (IsDead)
            {
                var state = g.Save();
                g.TranslateTransform(_x + _width / 2, _y + _height / 2);
                g.RotateTransform(DeathRotation);

                int alpha = 255 - (HurtTimer * 3);
                if (alpha < 0) alpha = 0;

                if (imgIdle != null)
                {
                    using (System.Drawing.Imaging.ImageAttributes ia = new System.Drawing.Imaging.ImageAttributes())
                    {
                        float[][] ptsArray = {
                            new float[] {1, 0, 0, 0, 0},
                            new float[] {0, 1, 0, 0, 0},
                            new float[] {0, 0, 1, 0, 0},
                            new float[] {0, 0, 0, (float)alpha/255f, 0},
                            new float[] {0, 0, 0, 0, 1}
                        };
                        ia.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix(ptsArray));
                        g.DrawImage(imgIdle, new Rectangle(-_width / 2, -_height / 2, _width, _height), 0, 0, imgIdle.Width, imgIdle.Height, GraphicsUnit.Pixel, ia);
                    }
                }
                g.Restore(state);
                return;
            }

            // --- 🎥 ROYALSHIELD SÜRÜMÜ RENDER HATTI ---
            Image activeSheet = imgIdle;
            switch (CurrentState)
            {
                case EnemyState.Idle: activeSheet = imgIdle; break;
                case EnemyState.Walk: activeSheet = imgWalk; break;
                case EnemyState.Attack: activeSheet = imgAttack; break;
                case EnemyState.Hurt: activeSheet = imgIdle; break;
            }

            if (activeSheet != null)
            {
                // Çarpışma kutularının boyutunu asla bozmayan mutlak kilitli hedef alan
                Rectangle drawRect = new Rectangle(_x, _y, _width, _height);

                IsFacingLeft = direction == -1;

                if (IsFacingLeft)
                {
                    GraphicsState state = g.Save();
                    g.TranslateTransform(drawRect.X + drawRect.Width, drawRect.Y);
                    g.ScaleTransform(-1, 1);
                    // RoyalShield gibi resmi direkt bölmeden basıyoruz, böylece şerit gibi akma ihtimali imkansızlaşıyor!
                    g.DrawImage(activeSheet, 0, 0, drawRect.Width, drawRect.Height);
                    g.Restore(state);
                }
                else
                {
                    g.DrawImage(activeSheet, drawRect);
                }

                if (IsHurt && HurtTimer % 4 < 2)
                {
                    using (SolidBrush flashBrush = new SolidBrush(Color.FromArgb(150, Color.Red)))
                    {
                        g.FillRectangle(flashBrush, drawRect);
                    }
                }
            }
            else
            {
                g.FillRectangle(IsHurt ? Brushes.Red : Brushes.Crimson, Hitbox);
            }
        }
    }
}