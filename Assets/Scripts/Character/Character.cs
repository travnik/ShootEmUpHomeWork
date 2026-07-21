using System;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.TextCore.Text;
using static ShootEmUp.EnemyAttackAgent;

namespace ShootEmUp
{
    public class Character : MonoBehaviour
    {
        public event Action<Character> OnDead;

        private PlayerHitPointsComponent _playerHitPointsComponent;

        private PlayerMovement _playerMovement;

        public Vector2 Position => transform.position;
        
        private void Awake()
        {
            _playerHitPointsComponent = GetComponent<PlayerHitPointsComponent>();
            
        }

        private void OnEnable()
        {
            _playerHitPointsComponent.OnHpEmpty += OnHpEmpty;
        }
        private void OnDisable()
        {
            _playerHitPointsComponent.OnHpEmpty -= OnHpEmpty;
        }

        private void OnHpEmpty(GameObject _)
        {
            OnDead?.Invoke(this);
        }
    }
}
