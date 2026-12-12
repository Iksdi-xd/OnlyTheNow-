using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class EnemyBullet : MonoBehaviour
    {
        private Rigidbody2D body;
        private bool impactPending;
        private PlayerHealth hitPlayer;
        private int damage;

        public Vector2 Position => body.position;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        public void Launch(Vector2 direction, float speed, int damage = 0)
        {
            this.damage = damage;
            body.linearVelocity = direction * speed;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (impactPending || !body.simulated)
                return;

            collision.collider.TryGetComponent(out hitPlayer);
            impactPending = true;
            body.linearVelocity = Vector2.zero;
        }

        private void LateUpdate()
        {
            // Resolve the impact after the player's parry check in Update.
            if (!impactPending || !body.simulated)
                return;

            if (hitPlayer != null)
                hitPlayer.TakeDamage(damage);
            Despawn();
        }

        public void Despawn()
        {
            body.simulated = false;
            Destroy(gameObject);
        }
    }
}
