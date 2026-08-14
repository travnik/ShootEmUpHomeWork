using System.Collections.Generic;
using UnityEngine;

namespace ShootEmUp
{
    public sealed class EnemySpawner : MonoBehaviour, IGameListenerAwake
    {
        private const int CountEnemy = 7;

        [Header("Spawn")]
        [SerializeField]
        private EnemyPositions _enemyPositions;

        [SerializeField]
        private Transform _worldTransform;

        [Header("Pool")]
        [SerializeField]
        private Transform _container;

        [SerializeField]
        private Enemy _enemyPrefab;

        private readonly Queue<Enemy> _enemyPool = new();
        
        public void GameAwake()
        {
            for (var i = 0; i < CountEnemy; i++)
            {
                var enemy = Instantiate(_enemyPrefab, _container);
                _enemyPool.Enqueue(enemy);
            }
        }

        public bool TrySpawnEnemy(out Enemy enemy)
        {
            if (!_enemyPool.TryDequeue(out enemy))
            {
                return false;
            }

            enemy.SetParent(_worldTransform);

            var spawnPosition = _enemyPositions.RandomSpawnPosition();
            enemy.SetPosition(spawnPosition.position);
            
            var attackPosition = _enemyPositions.RandomAttackPosition();
            enemy.SetAttackPosition(attackPosition.position);

            return true;
        }

        public void UnspawnEnemy(Enemy enemy)
        {
            enemy.SetParent(_container);
            _enemyPool.Enqueue(enemy);
        }
    }
}