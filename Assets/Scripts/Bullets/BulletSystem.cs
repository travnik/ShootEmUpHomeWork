using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace ShootEmUp
{
    public sealed class BulletSystem : IGameListenerFixedUpdate, IBulletSystem
    {
        private LevelBounds _levelBounds;
        private BulletFactory _bulletFactory;

        private readonly HashSet<Bullet> _activeBullets = new();

        public BulletSystem(
            LevelBounds levelBounds,
            BulletFactory bulletFactory
        )
        {
            _levelBounds = levelBounds;
            _bulletFactory = bulletFactory;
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
            var bullet = _bulletFactory.Create(args);
            if (_activeBullets.Add(bullet))
            {
                bullet.OnDestroy += BulletOnOnDestroy;
            }
        }

        private void BulletOnOnDestroy(Bullet bullet)
        {
            RemoveBullet(bullet);
        }

        private void RemoveBullet(Bullet bullet)
        {
            if (_activeBullets.Remove(bullet))
            {
                bullet.OnDestroy -= BulletOnOnDestroy;
                _bulletFactory.Remove(bullet);
            }
        }
    }
}