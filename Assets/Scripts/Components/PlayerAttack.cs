using ShootEmUp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ShootEmUp
{
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] 
        private BulletSystem _bulletSystem;

        [SerializeField] 
        private BulletConfig _bulletConfig;

        [SerializeField]
        private Transform _firePoint;

        private InputService _inputService;

        private Vector2 FirePointPosition => _firePoint.position;

        private Quaternion FirePointRotation => _firePoint.rotation;

        private void Awake()
        {
            _inputService = GetComponent<InputService>();
        }

        private void FixedUpdate()
        {
            if (_inputService.OnShoot())
            {
                Shoot();
            }
        }

        private void Shoot()
        {
            _bulletSystem.FlyBulletByArgs(
                new BulletSystem.BulletArgs
                {
                    IsPlayer = true,
                    PhysicsLayer = (int)_bulletConfig.PhysicsLayer,
                    Color = _bulletConfig.Color,
                    Damage = _bulletConfig.Damage,
                    Position = FirePointPosition,
                    Velocity = FirePointRotation * Vector3.up * _bulletConfig.Speed
                }
            );
        }
    }
}
