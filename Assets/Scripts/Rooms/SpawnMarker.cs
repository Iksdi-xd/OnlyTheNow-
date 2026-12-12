using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpawnMarker : MonoBehaviour
    {
        [SerializeField] private Sprite[] frames = System.Array.Empty<Sprite>();

        private SpriteRenderer spriteRenderer;
        private EnemyBase enemyPrefab;
        private double shownAt;
        private float duration;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        internal void Prepare(EnemyBase enemy, float warningDuration)
        {
            enemyPrefab = enemy;
            shownAt = Time.timeAsDouble;
            duration = warningDuration;
            if (frames.Length > 0)
                spriteRenderer.sprite = frames[0];
        }

        private void Update()
        {
            if (duration <= 0f || frames.Length <= 1)
                return;

            double elapsed = Time.timeAsDouble - shownAt;
            int index = Mathf.Min((int)(elapsed * frames.Length / duration), frames.Length - 1);
            Sprite frame = frames[index];
            if (spriteRenderer.sprite != frame)
                spriteRenderer.sprite = frame;
        }

        internal EnemyBase Spawn()
        {
            EnemyBase enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity, transform.parent);
            Destroy(gameObject);
            return enemy;
        }
    }
}
