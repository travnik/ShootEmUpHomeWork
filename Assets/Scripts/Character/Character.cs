using System;
using UnityEngine;
using Zenject;

namespace ShootEmUp
{
    public class Character : MonoBehaviour, IGameListenerAwake, IGameListenerUpdate, IGameListenerFixedUpdate
    {
        public event Action<Character> OnDead;

        private PlayerHitPointsComponent _playerHitPointsComponent;

        private PlayerMovement _playerMovement;

        private PlayerAttack _playerAttack;

        public Vector2 Position => transform.position;

        [Inject]
        public void Construct(
            IBulletSystem bulletSystem,
            IInputService inputService
        )
        {
            Debug.Log("Character construct");
            //_bulletSystem = bulletSystem;
            //_inputService = inputService;
        }

        public void GameAwake()
        {
            _playerHitPointsComponent = GetComponent<PlayerHitPointsComponent>();
            _playerMovement = GetComponent<PlayerMovement>();
            _playerAttack = GetComponent<PlayerAttack>();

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

        public void TickGame(float deltaTime)
        {
            _playerMovement.TickGame(deltaTime);
        }

        public void FixedTickGame(float fixedDeltaTime)
        {
            _playerMovement.FixedTickGame(fixedDeltaTime);
            _playerAttack.FixedTickGame(fixedDeltaTime);
        }
    }
}
