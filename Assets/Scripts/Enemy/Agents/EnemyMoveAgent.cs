using UnityEngine;

namespace ShootEmUp
{
    public sealed class EnemyMoveAgent 
    {
        private const float VectorMagnitude = 0.25f;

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

        public void Move(float fixedDeltaTime)
        {
            if (IsReached)
            {
                return;
            }
            
            var vector = _destination - (Vector2)_moveComponent.Position;
            if (vector.magnitude <= VectorMagnitude)
            {
                IsReached = true;
                return;
            }

            var direction = vector.normalized * fixedDeltaTime;
            _moveComponent.MoveByRigidbodyVelocity(direction);
        }
    }
}