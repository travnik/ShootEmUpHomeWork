using System;
using UnityEngine;

namespace ShootEmUp
{
    public sealed class HitPointsComponent : MonoBehaviour, IEnemyHealth
    {
        public event Action<GameObject> OnHpEmpty;

        [SerializeField] private int _hitPoints;

        //private TeamComponent _team;

        private void Awake()
        {
            //_team = GetComponent<TeamComponent>();
        }

        public bool IsHitPointsExists()
        {
            return _hitPoints > 0;
        }

        public void TakeDamage(int damage)
        {
            //if (_team?.IsPlayer == team.IsPlayer)
            //{
            //    return;
            //}

            //if (other.TryGetComponent(out HitPointsComponent hitPoints))
            //{
            //    hitPoints.TakeDamage(bullet.Damage);
            //}
            _hitPoints -= damage;
            if (!IsHitPointsExists())
            {
                OnHpEmpty?.Invoke(gameObject);
            }
        }
    }
}