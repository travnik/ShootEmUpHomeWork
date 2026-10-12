using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace ShootEmUp
{
    public sealed class EnemyManager : MonoBehaviour, IGameStartListener, IGameListenerFixedUpdate
    {
        public event Action<Enemy> OnEnemyDead;

        [SerializeField]
        private EnemySpawner _enemySpawner;

        [SerializeField] 
        private Character _character;
        
        private IBulletSystem _bulletSystem;
        private readonly HashSet<Enemy> _activeEnemies = new();

        [Inject]
        public void Construct(
            IBulletSystem bulletSystem
        )
        {
            _bulletSystem = bulletSystem;
        }

        private void OnDestroyed(Enemy enemy)
        {
            if (_activeEnemies.Remove(enemy))
            {
                enemy.OnHpEmpty -= OnDestroyed;
                enemy.OnFire -= OnFire;

                _enemySpawner.UnspawnEnemy(enemy);
            }
            OnEnemyDead?.Invoke(enemy);
        }

        private void OnFire(Vector2 position, Vector2 direction)
        {
            _bulletSystem.FlyBulletByArgs(
                new BulletArgs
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
            InitEnemyAsync(this.GetCancellationTokenOnDestroy())
                .Forget();
        }

        private async UniTask InitEnemyAsync(
            CancellationToken cancellationToken
        )
        {
            while (true)
            {
                await UniTask.Delay(
                    delayTimeSpan: TimeSpan.FromSeconds(1),
                    cancellationToken: cancellationToken
                );

                if (_enemySpawner.TrySpawnEnemy(out var enemy)
                    && _activeEnemies.Add(enemy))
                {
                    enemy.SetTarget(_character);
                    enemy.OnHpEmpty += OnDestroyed;
                    enemy.OnFire += OnFire;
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