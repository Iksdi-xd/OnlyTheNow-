using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public abstract class EnemySlimeBase : EnemyBase
    {
        [SerializeField] protected EnemyConfig_Slime config;

        private Rigidbody2D body;
        private float radius;

        protected abstract float MoveSpeed { get; }
        protected abstract int ContactDamage { get; }
        protected Vector2 Position => body.position;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<Rigidbody2D>();
            radius = GetComponent<CircleCollider2D>().bounds.extents.x;
        }

        private void FixedUpdate()
        {
            if (CurrentHp == 0 || target == null || arena == null)
                return;

            Vector2 nextPosition = Vector2.MoveTowards(Position, TargetPosition, MoveSpeed * Time.fixedDeltaTime);
            body.MovePosition(arena.ClampPosition(nextPosition, radius));
        }

        public override bool TryHitPlayer(PlayerHealth player, Vector2 playerPosition, out Vector2 knockbackDirection)
        {
            knockbackDirection = Vector2.zero;
            if (CurrentHp == 0)
                return false;

            int previousHp = player.CurrentHp;
            player.TakeDamage(ContactDamage);
            if (player.CurrentHp == previousHp)
                return false;

            knockbackDirection = (playerPosition - Position).normalized;
            if (knockbackDirection == Vector2.zero)
                knockbackDirection = Vector2.right;

            return true;
        }
    }
}
