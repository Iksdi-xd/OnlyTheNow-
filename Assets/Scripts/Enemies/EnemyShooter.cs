using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class EnemyShooter : EnemyBase
    {
        [SerializeField] private EnemyConfig_Shooter config;
        [SerializeField] private EnemyBullet bulletPrefab;

        private Rigidbody2D body;
        private float radius;
        private double nextPreparationAt;
        private double? shotAt;

        protected override int MaxHp => config.maxHp;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<Rigidbody2D>();
            Vector3 extents = GetComponent<BoxCollider2D>().bounds.extents;
            radius = Mathf.Max(extents.x, extents.y);
        }

        private void OnEnable()
        {
            nextPreparationAt = Time.fixedTimeAsDouble + config.attackInterval - config.shootStopTime;
            shotAt = null;
        }

        private void FixedUpdate()
        {
            if (CurrentHp == 0 || target == null || arena == null)
                return;

            Vector2 offset = TargetPosition - body.position;
            float distance = offset.magnitude;
            Vector2 direction = distance > 0f ? offset / distance : Vector2.right;
            double now = Time.fixedTimeAsDouble;

            if (distance > config.preferredRangeMax)
            {
                shotAt = null;
                Move(direction);
                return;
            }

            if (now >= nextPreparationAt)
            {
                shotAt ??= now + config.shootStopTime;
                if (now >= shotAt.Value)
                {
                    EnemyBullet bullet = Instantiate(bulletPrefab, body.position, Quaternion.identity);
                    bullet.Launch(direction, config.projectileSpeed, config.damage);
                    nextPreparationAt = now + config.attackInterval - config.shootStopTime;
                    shotAt = null;
                }

                return;
            }

            if (distance < config.preferredRangeMin)
                Move(-direction);
        }

        private void Move(Vector2 direction)
        {
            Vector2 nextPosition = body.position + direction * (config.moveSpeed * Time.fixedDeltaTime);
            body.MovePosition(arena.ClampPosition(nextPosition, radius));
        }
    }
}
