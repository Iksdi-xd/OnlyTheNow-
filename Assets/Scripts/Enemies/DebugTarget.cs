using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public sealed class DebugTarget : MonoBehaviour
    {
        [SerializeField] private int maxHp;
        [SerializeField] private FeelConfig feel;

        private SpriteRenderer sprite;
        private BoxCollider2D hitbox;
        private Color idleColor;
        private float flashUntil;

        public int CurrentHp { get; private set; }

        private void Awake()
        {
            CurrentHp = maxHp;
            sprite = GetComponent<SpriteRenderer>();
            hitbox = GetComponent<BoxCollider2D>();
            idleColor = sprite.color;
        }

        private void Update()
        {
            if (Time.time >= flashUntil)
                sprite.color = idleColor;
        }

        public void TakeDamage(int damage)
        {
            if (CurrentHp == 0)
                return;

            CurrentHp = Mathf.Max(0, CurrentHp - damage);
            flashUntil = Time.time + feel.hitFlashTime;
            sprite.color = Color.white;

            if (CurrentHp == 0)
            {
                hitbox.enabled = false;
                Destroy(gameObject, feel.hitFlashTime);
            }
        }
    }
}
