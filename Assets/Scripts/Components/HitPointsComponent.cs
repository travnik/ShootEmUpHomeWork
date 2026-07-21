using System;
using UnityEngine;

namespace ShootEmUp
{
    public sealed class HitPointsComponent : MonoBehaviour, IHealth
    {
        public event Action<GameObject> OnHpEmpty;

        [SerializeField] 
        private int _hitPoints;

        private void Awake()
        {
        }

        public bool IsHitPointsExists()
        {
            return _hitPoints > 0;
        }

        public void TakeDamage(int damage)
        {
            _hitPoints -= damage;
            if (!IsHitPointsExists())
            {
                OnHpEmpty?.Invoke(gameObject);
            }
        }
    }
}