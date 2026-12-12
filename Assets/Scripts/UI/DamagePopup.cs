using TMPro;
using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(TextMeshPro))]
    public sealed class DamagePopup : MonoBehaviour
    {
        [SerializeField] private float riseDistance;

        private TextMeshPro label;
        private float initialAlpha;
        private Vector3 origin;
        private float startedAt;
        private float lifetime;
        private bool useUnscaledTime;

        internal void Show(int damage, float duration, bool useUnscaledTime = false)
        {
            label = GetComponent<TextMeshPro>();
            label.text = damage.ToString();
            initialAlpha = label.alpha;
            origin = transform.position;
            this.useUnscaledTime = useUnscaledTime;
            startedAt = CurrentTime;
            lifetime = duration;
        }

        private float CurrentTime => useUnscaledTime ? Time.unscaledTime : Time.time;

        private void Update()
        {
            float progress = Mathf.Clamp01((CurrentTime - startedAt) / lifetime);
            transform.position = origin + Vector3.up * (riseDistance * progress);
            label.alpha = initialAlpha * (1f - progress);
            if (progress >= 1f)
                Destroy(gameObject);
        }
    }
}
