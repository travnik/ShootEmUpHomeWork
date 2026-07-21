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

        private void Update()
        {
            _horizontalDirection = _inputService.GetHorizontalAxis();
        }

        private void FixedUpdate()
        {
            MoveByRigidbodyVelocity();
        }

        public void MoveByRigidbodyVelocity()
        {
            var moveVector = new Vector2(x: _horizontalDirection, y: 0) * Time.fixedDeltaTime;
            var nextPosition = _rigidbody2D.position + moveVector * _speed;
            _rigidbody2D.MovePosition(nextPosition);
        }
    }
}