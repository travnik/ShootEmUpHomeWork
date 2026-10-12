using UnityEngine;

namespace ShootEmUp
{
    public struct BulletArgs
    {
        public Vector2 Position { get; set; }

        public Vector2 Velocity { get; set; }

        public Color Color { get; set; }

        public int PhysicsLayer { get; set; }

        public int Damage { get; set; }

        public bool IsPlayer { get; set; }
    }
}