using System;
using System.Collections.Generic;

namespace erpeg.Classes
{
    internal class GameWorld
    {
        public event Action<Enemy> EnemyDied;
        public event Action EnemyReachedEnd;
        public Player player;
        public List<Enemy> Enemies = [];

        public void Reset()
        {
            player = null;
            Enemies.Clear();
        }

        public void SetPlayer(Player player)
        {
            this.player = player;
        }

        public void AddEnemy(Enemy enemy)
        {
            Enemies.Add(enemy);
            enemy.Died += OnDamageableDied;
            enemy.ReachedEnd += () => EnemyReachedEnd?.Invoke();
        }


        public void RemoveInactiveEntities()
        {
            Enemies.RemoveAll(enemy => !enemy.isAlive);
        }

        public IEnumerable<Entity> GetLiveEntities()
        {
            if (player != null && player.isAlive)
                yield return player;

            foreach (Enemy enemy in Enemies)
            {
                if (enemy.isAlive)
                    yield return enemy;
            }
        }

        private void OnDamageableDied(Damageable damageable)
        {
            if (damageable is Enemy enemy)
                EnemyDied?.Invoke(enemy);
        }
    }
}
