using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class PlayerBullet : MonoBehaviour
    {
        private Rigidbody2D body;
        private CircleCollider2D hitbox;
        private BulletStats stats;
        private PlayerHealth shooter;
        private Vector2 velocity;
        private int remainingPierce;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            hitbox = GetComponent<CircleCollider2D>();
        }

        public void Launch(Vector2 direction, BulletStats shotStats, PlayerHealth owner)
        {
            stats = shotStats;
            shooter = owner;
            remainingPierce = stats.Pierce;
            transform.localScale *= stats.Size;
            velocity = direction * stats.Speed;
            body.linearVelocity = velocity;
            Destroy(gameObject, stats.Lifetime);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!body.simulated)
                return;

            Collider2D other = collision.collider;
            bool hitEnemy = other.TryGetComponent(out EnemyBase enemy);
            bool hitDebugTarget = other.TryGetComponent(out DebugTarget target);
            if (remainingPierce > 0 && (hitEnemy || hitDebugTarget))
            {
                remainingPierce--;
                Physics2D.IgnoreCollision(hitbox, other);
                body.linearVelocity = velocity;
            }
            else
            {
                body.simulated = false;
                Destroy(gameObject);
            }

            if (hitEnemy)
            {
                int previousHp = enemy.CurrentHp;
                enemy.TakeDamage(stats.Damage);
                shooter.HealFromDamage(previousHp - enemy.CurrentHp, stats.Vampirism);
            }
            else if (hitDebugTarget)
                target.TakeDamage(stats.Damage);
        }
    }
}
