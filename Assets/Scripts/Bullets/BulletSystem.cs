using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShootEmUp
{
    public sealed class BulletSystem : MonoBehaviour, IGameListenerAwake, IGameListenerFixedUpdate
    {
        [SerializeField]
        private int _initialCount = 50;
        
        [SerializeField] 
        private Transform _container;

        [SerializeField] 
        private Bullet _prefab;

        [SerializeField] 
        private Transform _worldTransform;

        [SerializeField] 
        private LevelBounds _levelBounds;

        private readonly Queue<Bullet> _bulletPools = new();
        private readonly HashSet<Bullet> _activeBullets = new();

        public void GameAwake()
        {
            for (var i = 0; i < _initialCount; i++)
            {
                CreateBulletInPool(_container);
            }
        }

        public void FixedTickGame(float fixedDeltaTime)
        {
            var cacheBullets = _activeBullets.ToArray();

            for (int i = 0, count = cacheBullets.Length; i < count; i++)
            {
                var bullet = cacheBullets[i];
                if (!_levelBounds.InBounds(bullet.transform.position))
                {
                    RemoveBullet(bullet);
                }
            }
        }

        public void FlyBulletByArgs(BulletArgs args)
        {
            if (_bulletPools.TryDequeue(out var bullet))
            {
                bullet.transform.SetParent(_worldTransform);
            }
            else
            {
                bullet = CreateBulletInPool(_worldTransform);
            }

            bullet.SetPosition(args.Position);
            bullet.SetColor(args.Color);
            bullet.SetPhysicsLayer(args.PhysicsLayer);
            bullet.Damage = args.Damage;
            bullet.IsPlayer = args.IsPlayer;
            bullet.SetVelocity(args.Velocity);
            
            if (_activeBullets.Add(bullet))
            {
                bullet.OnDestroy += BulletOnOnDestroy;
            }
        }

        private void BulletOnOnDestroy(Bullet bullet)
        {
            RemoveBullet(bullet);
        }

        private Bullet CreateBulletInPool(Transform parent)
        {
            var bullet = Instantiate(_prefab, parent);
            _bulletPools.Enqueue(bullet);
            return bullet;
        }

        private void RemoveBullet(Bullet bullet)
        {
            if (_activeBullets.Remove(bullet))
            {
                bullet.OnDestroy -= BulletOnOnDestroy;
                bullet.transform.SetParent(_container);
                _bulletPools.Enqueue(bullet);
            }
        }
        
        public struct BulletArgs
        {
            public Vector2 Position { get; set; }

            public Vector2 Velocity { get; set; }

            public Color Color { get; set; }

            public int PhysicsLayer { get; set; }

            public int Damage { get; set; }

            public bool IsPlayer { get; set; }
        }
    }
}