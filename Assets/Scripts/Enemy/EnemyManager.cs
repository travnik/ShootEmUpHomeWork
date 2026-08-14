using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ShootEmUp
{
    public sealed class EnemyManager : MonoBehaviour, IGameStartListener, IGameListenerFixedUpdate
    {
        [SerializeField]
        private EnemySpawner _enemySpawner;

        [SerializeField]
        private BulletSystem _bulletSystem;

        [SerializeField] 
        private Character _character;
        
        private readonly HashSet<Enemy> _activeEnemies = new();

        private void OnDestroyed(Enemy enemy)
        {
            if (_activeEnemies.Remove(enemy))
            {
                enemy.OnHpEmpty -= OnDestroyed;
                enemy.OnFire -= OnFire;

                _enemySpawner.UnspawnEnemy(enemy);
            }
        }

        private void OnFire(Vector2 position, Vector2 direction)
        {
            _bulletSystem.FlyBulletByArgs(
                new BulletSystem.BulletArgs
                {
                    IsPlayer = false,
                    PhysicsLayer = (int)PhysicsLayer.EnemyBullet,
                    Color = Color.red,
                    Damage = 1,
                    Position = position,
                    Velocity = direction * 2.0f
                });
        }

        public void StartGame()
        {
            StartCoroutine(InitEnemy());
        }

        private IEnumerator InitEnemy()
        {
            while (true)
            {
                yield return new WaitForSeconds(1);
                if (_enemySpawner.TrySpawnEnemy(out var enemy))
                {
                    if (_activeEnemies.Add(enemy))
                    {
                        enemy.SetTarget(_character);
                        enemy.OnHpEmpty += OnDestroyed;
                        enemy.OnFire += OnFire;
                    }
                }
            }
        }

        public void FixedTickGame(float fixedDeltaTime)
        {
            foreach (var enemy in _activeEnemies)
            {
                enemy.FixedTickGame(fixedDeltaTime);
            }
        }
    }
}