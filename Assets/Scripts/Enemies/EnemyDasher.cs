using UnityEngine;

namespace OnlyTheNow
{
    // Let the player check contacts from the previous physics step before advancing the dash.
    [DefaultExecutionOrder(1)]
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class EnemyDasher : EnemyBase
    {
        private enum State { Chasing, Telegraphing, Dashing, Resting }

        [SerializeField] private EnemyConfig_Dasher config;
        [SerializeField] private Color telegraphColor;

        private Rigidbody2D body;
        private float radius;
        private State state;
        private double stateStartedAt;
        private Vector2 dashDirection;
        private bool stopAfterDashStep;
        private bool hitPlayer;

        protected override int MaxHp => config.maxHp;
        protected override Color DisplayColor => state == State.Telegraphing ? telegraphColor : base.DisplayColor;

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

            double now = Time.fixedTimeAsDouble;
            switch (state)
            {
                case State.Chasing:
                    Chase(now);
                    break;
                case State.Telegraphing:
                    if (HasElapsed(now, config.telegraphTime))
                    {
                        state = State.Dashing;
                        stateStartedAt = now;
                        hitPlayer = false;
                        MoveDash(now);
                    }
                    break;
                case State.Dashing:
                    if (stopAfterDashStep)
                    {
                        state = State.Resting;
                        stateStartedAt = now;
                    }
                    else
                    {
                        MoveDash(now);
                    }
                    break;
                case State.Resting:
                    if (HasElapsed(now, config.restTime))
                    {
                        state = State.Chasing;
                        Chase(now);
                    }
                    break;
            }
        }

        public override bool TryHitPlayer(PlayerHealth player, Vector2 playerPosition, out Vector2 knockbackDirection)
        {
            knockbackDirection = Vector2.zero;
            if (CurrentHp == 0 || state != State.Dashing || hitPlayer || player.CurrentHp == 0)
                return false;

            hitPlayer = true;
            // The damage cooldown protects HP while the impact still knocks the player back.
            player.TakeDamage(config.damage);
            knockbackDirection = (playerPosition - body.position).normalized;
            if (knockbackDirection == Vector2.zero)
                knockbackDirection = dashDirection;

            return true;
        }

        private void Chase(double now)
        {
            Vector2 position = body.position;
            Vector2 targetPosition = TargetPosition;
            Vector2 offset = targetPosition - position;
            if (offset.sqrMagnitude < config.triggerRange * config.triggerRange)
            {
                Vector2 aimPoint = arena.ClampPosition(targetPosition, radius);
                dashDirection = (aimPoint - position).normalized;
                if (dashDirection == Vector2.zero)
                    dashDirection = offset == Vector2.zero ? Vector2.right : offset.normalized;

                state = State.Telegraphing;
                stateStartedAt = now;
                return;
            }

            Vector2 nextPosition = position + offset.normalized * (config.moveSpeed * Time.fixedDeltaTime);
            body.MovePosition(arena.ClampPosition(nextPosition, radius));
        }

        private bool HasElapsed(double now, float duration)
        {
            float elapsed = (float)(now - stateStartedAt);
            return elapsed >= duration || Mathf.Approximately(elapsed, duration);
        }

        private void MoveDash(double now)
        {
            float timeRemaining = config.dashDuration - (float)(now - stateStartedAt);
            float stepTime = Mathf.Min(timeRemaining, Time.fixedDeltaTime);
            Vector2 position = body.position;
            Vector2 step = dashDirection * (config.dashSpeed * stepTime);
            Vector2 nextPosition = position + step;
            Vector2 clamped = arena.ClampPosition(nextPosition, radius);

            // End at the first wall along the dash path, without sliding on either axis.
            float fraction = 1f;
            if (clamped.x != nextPosition.x)
                fraction = Mathf.Min(fraction, (clamped.x - position.x) / step.x);
            if (clamped.y != nextPosition.y)
                fraction = Mathf.Min(fraction, (clamped.y - position.y) / step.y);

            body.MovePosition(position + step * Mathf.Clamp01(fraction));
            stopAfterDashStep = fraction < 1f || Mathf.Approximately(timeRemaining, stepTime);
        }
    }
}
