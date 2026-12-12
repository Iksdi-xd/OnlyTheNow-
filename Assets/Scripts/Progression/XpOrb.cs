using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
    public sealed class XpOrb : MonoBehaviour
    {
        [SerializeField] private FeelConfig feel;
        [SerializeField] private TrailRenderer trail;

        private void Awake() => trail.time = feel.orbTrailTime;

        internal bool MoveAndCheckPickup(Vector2 target, float pickupRadius, float magnetRadius, float flySpeed,
            bool magnetized)
        {
            Vector2 position = transform.position;
            Vector2 offset = target - position;
            Vector2 previousPosition = position;
            if (magnetized || offset.sqrMagnitude <= magnetRadius * magnetRadius)
            {
                position = Vector2.MoveTowards(position, target, flySpeed * Time.deltaTime);
                transform.position = position;
            }

            trail.emitting = feel.orbTrailTime > 0f && position != previousPosition;
            return (target - position).sqrMagnitude <= pickupRadius * pickupRadius;
        }
    }
}
