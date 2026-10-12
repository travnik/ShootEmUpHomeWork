using UnityEngine;
using Zenject;

namespace ShootEmUp
{
    public class PlayerAttack : MonoBehaviour
    {
        private IBulletSystem _bulletSystem;

        [SerializeField]
        private BulletConfig _bulletConfig;

        [SerializeField]
        private Transform _firePoint;

        private IInputService _inputService;

        private Vector2 FirePointPosition => _firePoint.position;

        private Quaternion FirePointRotation => _firePoint.rotation;

        [Inject]
        public void Construct(
            IBulletSystem bulletSystem,
            IInputService inputService
        )
        {
            Debug.Log("PlayerAttack constructor");
            _bulletSystem = bulletSystem;
            _inputService = inputService;
        }

        public void FixedTickGame(
            float fixedDeltaTime
        )
        {
            if (_inputService.OnShoot())
            {
                Shoot();
            }
        }

        private void Shoot()
        {
            _bulletSystem.FlyBulletByArgs(
                new BulletArgs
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
