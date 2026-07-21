using UnityEngine;

namespace ShootEmUp
{
    public sealed class EnemyAttackAgent 
    {
        public delegate void FireHandler(Vector2 position, Vector2 direction);

        public event FireHandler OnFire;

        private readonly WeaponComponent _weaponComponent;
        [SerializeField] private float _countdown = 1;

        private Character _target;
        private float _currentTime;

        public EnemyAttackAgent(WeaponComponent weaponComponent)
        {
            _weaponComponent = weaponComponent;
        }

        public void SetTarget(Character target)
        {
            _target = target;
        }

        public void Reset()
        {
            _currentTime = _countdown;
        }

        public void TryFire()
        {
            _currentTime -= Time.fixedDeltaTime;
            if (_currentTime <= 0)
            {
                Fire();
                _currentTime += _countdown;
            }
        }

        private void Fire()
        {
            var startPosition = _weaponComponent.Position;
            var vector = (Vector2) _target.Position - startPosition;
            var direction = vector.normalized;
            OnFire?.Invoke(startPosition, direction);
        }
    }
}