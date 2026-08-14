using System;
using UnityEngine;

namespace ShootEmUp
{
    public class Enemy : MonoBehaviour, IGameListenerFixedUpdate
    {
        public event Action<Enemy> OnHpEmpty;
        public event EnemyAttackAgent.FireHandler OnFire;

        private EnemyMoveAgent _enemyMoveAgent;
        private EnemyAttackAgent _enemyAttackAgent;
        private HitPointsComponent _hitPointsComponent;

        public void SetParent(Transform parent)
        {
            transform.SetParent(parent);
        }

        public void SetPosition(Vector2 position)
        {
            transform.position = position;
        }

        public void SetAttackPosition(Vector2 position)
        {
            _enemyMoveAgent.SetDestination(position);
        }

        public void SetTarget(Character character)
        {
            _enemyAttackAgent.SetTarget(character);
        }

        private void OnDestroy()
        {
            _hitPointsComponent.OnHpEmpty -= HitPointsComponentOnHpEmpty;
            _enemyAttackAgent.OnFire -= EnemyAttackAgentOnOnFire;
        }

        private void EnemyAttackAgentOnOnFire(Vector2 position, Vector2 direction)
        {
            OnFire?.Invoke(position, direction);
        }

        private void HitPointsComponentOnHpEmpty(GameObject obj)
        {
            OnHpEmpty?.Invoke(this);
        }

        private void Awake()
        {
            var moveComponent = GetComponent<MoveComponent>();
            var weaponComponent = GetComponent<WeaponComponent>();
            _enemyMoveAgent = new EnemyMoveAgent(moveComponent);
            _enemyAttackAgent = new EnemyAttackAgent(weaponComponent);
            _hitPointsComponent = GetComponent<HitPointsComponent>();

            _hitPointsComponent.OnHpEmpty += HitPointsComponentOnHpEmpty;
            _enemyAttackAgent.OnFire += EnemyAttackAgentOnOnFire;
        }

        public void FixedTickGame(float fixedDeltaTime)
        {
            _enemyMoveAgent.Move(fixedDeltaTime);
            if (_enemyMoveAgent.IsReached)
            {
                _enemyAttackAgent.TryFire(fixedDeltaTime);
            }
        }
    }
}
