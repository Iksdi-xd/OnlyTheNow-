using System;
using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(SpriteRenderer))]
    public abstract class EnemyBase : MonoBehaviour
    {
        [SerializeField] private FeelConfig feel;
        [SerializeField] private DamagePopup damagePopup;
        [SerializeField] protected RunStats runStats;
        [SerializeField] protected Rigidbody2D target;
        [SerializeField] protected Arena arena;

        private SpriteRenderer sprite;
        private Collider2D hitbox;
        private Color idleColor;
        private float flashUntil;
        private float deathStartedAt;
        private Vector3 deathScale;

        protected abstract int MaxHp { get; }
        protected virtual Color DisplayColor => idleColor;
        protected RoomController Room { get; private set; }
        protected Vector2 TargetPosition => Room != null ? Room.EnemyTargetPosition : target.position;
        public int CurrentHp { get; private set; }
        internal event Action<EnemyBase> Died;
        internal event Action Hit;

        protected virtual void OnDeath() { }

        protected virtual void Awake()
        {
            CurrentHp = MaxHp;
            sprite = GetComponent<SpriteRenderer>();
            hitbox = GetComponent<Collider2D>();
            idleColor = sprite.color;
        }

        internal void Initialize(Rigidbody2D player, Arena room, RunStats stats, RoomController controller, float hpMultiplier = 1f)
        {
            target = player;
            arena = room;
            runStats = stats;
            Room = controller;
            CurrentHp = Mathf.RoundToInt(MaxHp * hpMultiplier);
        }

        private void Update()
        {
            if (CurrentHp == 0 && feel.deathPopTime > 0f)
            {
                float progress = Mathf.Clamp01((Time.time - deathStartedAt) / feel.deathPopTime);
                transform.localScale = deathScale * Mathf.Lerp(feel.deathPopScale, 0f, progress);
                Color color = Color.Lerp(Color.white, DisplayColor, progress);
                color.a *= 1f - progress;
                sprite.color = color;
            }
            else if (Time.time >= flashUntil)
                sprite.color = DisplayColor;
        }

        public virtual bool TryHitPlayer(PlayerHealth player, Vector2 playerPosition, out Vector2 knockbackDirection)
        {
            knockbackDirection = Vector2.zero;
            return false;
        }

        public void TakeDamage(int damage)
        {
            if (CurrentHp == 0 || damage <= 0)
                return;

            CurrentHp = Mathf.Max(0, CurrentHp - damage);
            flashUntil = Time.time + feel.hitFlashTime;
            sprite.color = Color.white;

            if (damagePopup != null && feel.damagePopupLifetime > 0f)
            {
                Bounds bounds = hitbox.bounds;
                var position = new Vector3(bounds.center.x, bounds.max.y, transform.position.z);
                DamagePopup popup = Instantiate(damagePopup, position, Quaternion.identity, transform.parent);
                popup.Show(damage, feel.damagePopupLifetime);
            }

            if (CurrentHp > 0)
            {
                Hit?.Invoke();
                return;
            }

            hitbox.enabled = false;
            deathStartedAt = Time.time;
            deathScale = transform.localScale;
            Destroy(gameObject, feel.deathPopTime);
            OnDeath();
            runStats?.RecordKill();
            Died?.Invoke(this);
        }
    }
}
