using UnityEngine;

namespace ShootEmUp
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] 
        private float _speed = 5.0f;

        private Rigidbody2D _rigidbody2D;
        private InputService _inputService;

        private float _horizontalDirection;

        private void Awake()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _inputService = GetComponent<InputService>();
        }

        public void TickGame(float deltaTime)
        {
            _horizontalDirection = _inputService.GetHorizontalAxis();
        }

        public void FixedTickGame(float fixedDeltaTime)
        {
            MoveByRigidbodyVelocity(fixedDeltaTime);
        }

        public void MoveByRigidbodyVelocity(float fixedDeltaTime)
        {
            var moveVector = new Vector2(x: _horizontalDirection, y: 0) * fixedDeltaTime;
            var nextPosition = _rigidbody2D.position + moveVector * _speed;
            _rigidbody2D.MovePosition(nextPosition);
        }
    }
}