using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using erpeg.Classes;
namespace erpeg.Classes
{
    internal abstract class Entity
    {
        public string Id;
        public PointF position;
        public Dimensions dimensions = new(51, 51);
        public bool isAlive = true;
        public float speed;
        public ImageBrush[] skinFrames;
        public Entity()
        {
            Id = Guid.NewGuid().ToString();
        }
        public RectangleF GetBounds()
        {
            PointF origin = new(position.X, position.Y);
            SizeF size = new(dimensions.width, dimensions.height);
            return new RectangleF(origin, size);
        }
        public static ImageBrush LoadBrush(string path)
        {
            var brush = new ImageBrush(new BitmapImage(new Uri(path, UriKind.Relative)));
            brush.Freeze();
            return brush;
        }
        public virtual int GetAnimationFrame(int sharedAnimationFrame)
        {
            return sharedAnimationFrame % skinFrames.Length;
        }
    }
    internal abstract class Damageable : Entity
    {
        public event Action<Damageable> Died;
        public int health;
        public int maxHealth;

        public void TakeDamage()
        {
            if (!isAlive) return;
            health--;
            if (health <= 0) Die();
        }
        public void Die()
        {
            if (!isAlive) return;
            isAlive = false;
            Died?.Invoke(this);
        }
        public Damageable() : base() { }
    }
    internal abstract class Enemy : Damageable
    {
        public event Action ReachedEnd;
        protected void OnReachedEnd() => ReachedEnd?.Invoke();
        public static Random random = new();
        public int scoreValue;
        public double fireCooldownRemaining;
        public double fireInterval;
        public float projectileSpeed;
        public bool movingDown = false;
        public float dropStartY;
        public Enemy() : base() => dropStartY = position.Y;
        public virtual void Update(double dT, double canvasWidth, double canvasHeight)
        {
            
        }
    }
    internal class Kimi : Enemy {
        //Weak enemy
        public Kimi() : base() {
            health = 1;
            speed = random.Next(60, 72);
            skinFrames = [LoadBrush("Resources/Images/enemy1_0.png"), LoadBrush("Resources/Images/enemy1_1.png")];
            scoreValue = 35;
            projectileSpeed = 300;
            fireInterval = 5;
            fireCooldownRemaining = random.NextDouble() * fireInterval;
        }
    }
    internal class Enemy2 : Enemy {
        //strong enemy
        public Enemy2() : base()
        {
            health = 3;
            speed = random.Next(90, 108);
            skinFrames = [LoadBrush("Resources/Images/enemy2_0.png"), LoadBrush("Resources/Images/enemy2_1.png")];
            scoreValue = 100;
            projectileSpeed = 200;
            fireInterval = 4;
            fireCooldownRemaining = random.NextDouble() * fireInterval;
        }
    }
    internal class Enemy3 : Enemy {
        //special enemy
        public Enemy3() : base()
        {
            health = 1;
            speed = 50;
            skinFrames = [LoadBrush("Resources/Images/enemy3_0.png"), LoadBrush("Resources/Images/enemy3_1.png")];
            scoreValue = 150;
            projectileSpeed = 50;
            fireInterval = 8;
            fireCooldownRemaining = random.NextDouble() * fireInterval;
        }
    }
    internal class Tank : Enemy
    {
        //tank for special enemy
        public Tank() : base()
        {
            health = 3;
            speed = 50;
            skinFrames = [LoadBrush("Resources/Images/enemy4_0.png"), LoadBrush("Resources/Images/enemy4_1.png")];
            scoreValue = 150;
            projectileSpeed = 0;
            fireInterval = 0;
            fireCooldownRemaining = 0;
        }
    }
    internal class Boss : Enemy {
        public float sideFireInterval = 3;
        public float sideFireCooldown = 3;
        public Boss() : base()
        {
            health = 40;
            speed = 100;
            dimensions = new(306, 306);
            skinFrames = [LoadBrush("Resources/Images/boss_0.png"), LoadBrush("Resources/Images/boss_1.png"), LoadBrush("Resources/Images/boss_2.png"), LoadBrush("Resources/Images/boss_3.png")];
            scoreValue = 5000;
            projectileSpeed = 600;
            fireInterval = Math.Max(random.NextDouble() * 1.5f, 0.35f);
            fireCooldownRemaining = fireInterval;
        }
       
        public override void Update(double dT, double canvasWidth, double canvasHeight)
        {
           
        }
    }
    internal class Player : Damageable
    {
        public event Action Damaged;
        public Velocity velocity;
        public int flags;
        public int shield = 0;
        public int maxShield = 5;
        public float acceleration = 10f;
        public double fireCooldownRemaining = 0;
        public double fireInterval;
        public float projectileSpeed = 1000;

        public double fastShootTimer = 0;
        public bool invincible;
        public Player(int flags) : base()
        {
            health = 3;
            maxHealth = 5;
            skinFrames = [LoadBrush("Resources/Images/player.png")];
        }
        public void Update(double dT)
        {

        }
        public void Move(double dT, HashSet<Key> keysDown, double width, double height)
        {
            //get movement vector
            Movement movement = new();
            if (keysDown.Contains(Key.W)) movement.y += -1;
            if (keysDown.Contains(Key.S)) movement.y += 1;
            if (keysDown.Contains(Key.A)) movement.x += -1;
            if (keysDown.Contains(Key.D)) movement.x += 1;

            //normalize
            double len = Math.Sqrt(movement.x * movement.x + movement.y * movement.y);
            double targetVelX = len > 0 ? (movement.x / len) * speed : 0;
            double targetVelY = len > 0 ? (movement.y / len) * speed : 0;

            //lerp (we are in space)
            double t = Math.Clamp(acceleration * dT, 0, 1);
            velocity.x += (targetVelX - velocity.x) * t;
            velocity.y += (targetVelY - velocity.y) * t;

            position.X = (float)Math.Clamp(position.X + velocity.x * dT, 0, width - 51);
            position.Y = (float)Math.Clamp(position.Y + velocity.y * dT, 0, height - 51);
        }
        public void TakeDamage(int dmg)
        {
            if (invincible) return;
            Damaged?.Invoke();
            while (dmg != 0)
            {
                if (shield > 0) shield--;
                else health--;
                if (health == 0) Die();
                dmg--;
            }
        }
        public void Heal()
        {
            if (health >= maxHealth) return;
            health++;
        }
        public void AddShield()
        {
            if (shield >= maxShield) return;
            shield++;
        }
    }
}
