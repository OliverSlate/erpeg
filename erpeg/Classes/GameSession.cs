using NAudio.Wave;
using SpaceInvaders.Classes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;

namespace erpeg.Classes
{
    internal class GameSession
    {
        private readonly GameStateManager stateManager;
        private readonly CollisionSystem collisionSystem = new();
        private readonly CanvasRenderer canvasRenderer;
        private readonly Action<SFX> playSfx;
        private Player player;
        private readonly Random rnd = new();
        private double canvasWidth;
        private double canvasHeight;
        public double animationTimer = 0f;
        public int animationFrame = 0;

        public GameSession(
            GameStateManager stateManager,
            Canvas canvas,
            int highScore,
            Action<SFX> playSfx)
        {
            this.stateManager = stateManager;
            this.playSfx = playSfx;

            canvasRenderer = new CanvasRenderer(canvas);
            /*collisionSystem.PickedUp += pickup =>
            {
                playSfx(SFX.Pickup);
            };
            collisionSystem.PlayerHurt += () => playSfx(SFX.Hurt);*/
        }

        public void Start(double width, double height, int flags)
        {
            canvasWidth = width;
            canvasHeight = height;

            canvasRenderer.Clear();

            player = new Player(flags)
            {
                position = new PointF(
                    (float)((canvasWidth - 51) / 2),
                    (float)(canvasHeight - 51))
            };

            player.Died += OnPlayerDied;
            stateManager.SetState(State.Safe);

            //canvasRenderer.Synchronize(world, animationFrame);
        }

        public void Update(double deltaTime, HashSet<Key> keysDown)
        { 
            if (player == null || !player.isAlive) return;

            player.Update(deltaTime);
            player.Move(deltaTime, keysDown, canvasWidth, canvasHeight);

            animationTimer += deltaTime;
            if (animationTimer >= 0.5)
            {
                animationTimer -= 0.5;
                animationFrame++;
            }
        }

        private void OnPlayerDied(Damageable damageable)
        {
            EndGame();
            //playSfx(SFX.Explosion);
        }
        private void OnEnemyReachedEnd() => EndGame();
        private void OnEnemyDied(Enemy enemy)
        {
        
        }

        private void EndGame()
        {
            //stateManager.SetState(State.Loss);
        }
    }
}
