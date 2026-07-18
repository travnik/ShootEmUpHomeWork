using System;
using UnityEngine;

namespace ShootEmUp
{
    public sealed class Bullet : MonoBehaviour
    {
        public event Action<Bullet> OnDestroy;

        public bool IsPlayer { get; set; }

        public int Damage { get; set; }

        [SerializeField] private Rigidbody2D _rigidbody2D;

        [SerializeField] private SpriteRenderer _spriteRenderer;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var healComponent = collision.gameObject.GetComponent<IEnemyHealth>();
            Debug.Log("OnCollisionEnter2D " + healComponent?.ToString());
            if (healComponent != null)
            {
                Debug.Log("OnCollisionEnter2D damage");
                healComponent.TakeDamage(Damage);
            }
            OnDestroy?.Invoke(this);
        }

        public void SetVelocity(Vector2 velocity)
        {
            _rigidbody2D.linearVelocity = velocity;
        }

        public void SetPhysicsLayer(int physicsLayer)
        {
            gameObject.layer = physicsLayer;
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void SetColor(Color color)
        {
            _spriteRenderer.color = color;
        }
    }
}