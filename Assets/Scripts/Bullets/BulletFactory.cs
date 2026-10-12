using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject.SpaceFighter;

namespace ShootEmUp
{
    public sealed partial class BulletFactory : MonoBehaviour, IGameListenerAwake
    {
        [SerializeField]
        private int _initialCount = 50;
        
        [SerializeField] 
        private Transform _container;

        [SerializeField] 
        private Bullet _prefab;

        [SerializeField] 
        private Transform _worldTransform;

        private readonly Queue<Bullet> _bulletPools = new();

        public void GameAwake()
        {
            for (var i = 0; i < _initialCount; i++)
            {
                CreateBulletInPool(_container);
            }
        }

        public Bullet Create(BulletArgs args)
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

            return bullet;
        }

        private Bullet CreateBulletInPool(Transform parent)
        {
            var bullet = Instantiate(_prefab, parent);
            _bulletPools.Enqueue(bullet);
            return bullet;
        }

        public void Remove(Bullet bullet)
        {
            bullet.transform.SetParent(_container);
            _bulletPools.Enqueue(bullet);
        }
    }
}