using UnityEngine;

namespace ShootEmUp
{
    public sealed class EnemyMoveAgent 
    {
        public bool IsReached { get; private set; }

        private readonly MoveComponent _moveComponent;
        private Vector2 _destination;

        public EnemyMoveAgent(MoveComponent moveComponent)
        {
            _moveComponent = moveComponent;
        }

        public void SetDestination(Vector2 endPoint)
        {
            _destination = endPoint;
            IsReached = false;
        }

        public void Move()
        {
            if (IsReached)
            {
                return;
            }
            
            var vector = _destination - (Vector2)_moveComponent.Position;
            if (vector.magnitude <= 0.25f)
            {
                IsReached = true;
                return;
            }

            var direction = vector.normalized * Time.fixedDeltaTime;
            _moveComponent.MoveByRigidbodyVelocity(direction);
        }
    }
}