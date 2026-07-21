using System;
using UnityEngine;

namespace ShootEmUp
{
    public sealed class Bullet : MonoBehaviour
    {
        public event Action<Bullet> OnDestroy;

        [SerializeField] 
        private Rigidbody2D _rigidbody2D;

        [SerializeField] 
        private SpriteRenderer _spriteRenderer;

        public bool IsPlayer { get; set; }
        public int Damage { get; set; }
        
        private void OnCollisionEnter2D(Collision2D collision)
        {
            var healComponent = collision.gameObject.GetComponent<IHealth>();
            if (healComponent != null)
            {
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