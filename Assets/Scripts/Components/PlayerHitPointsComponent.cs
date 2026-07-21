using System;
using UnityEngine;

namespace ShootEmUp
{
    public sealed class PlayerHitPointsComponent : MonoBehaviour, IHealth
    {
        public event Action<GameObject> OnHpEmpty;

        [SerializeField] 
        private int _hitPoints;

        public bool IsHitPointsExists()
        {
            return _hitPoints > 0;
        }

        public void TakeDamage(int damage)
        {
            _hitPoints -= damage;
            Debug.Log($"Player damage {damage}. Heal: {_hitPoints}");
            if (!IsHitPointsExists())
            {
                Debug.Log("hit points is empty");
                OnHpEmpty?.Invoke(gameObject);
            }
        }
    }
}