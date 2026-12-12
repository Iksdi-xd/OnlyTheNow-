using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace OnlyTheNow
{
    [RequireComponent(typeof(Image))]
    public sealed class FadeOverlay : MonoBehaviour
    {
        [SerializeField] private FeelConfig config;

        private Image screen;

        private void Awake()
        {
            screen = GetComponent<Image>();
        }

        internal void SetOpacity(float opacity)
        {
            screen.color = new Color(0f, 0f, 0f, opacity);
        }

        internal IEnumerator FadeTo(float opacity)
        {
            float startOpacity = screen.color.a;
            double startedAt = Time.timeAsDouble;
            while (Time.timeAsDouble - startedAt < config.fadeTime)
            {
                float fraction = (float)(Time.timeAsDouble - startedAt) / config.fadeTime;
                SetOpacity(Mathf.Lerp(startOpacity, opacity, fraction));
                yield return null;
            }

            SetOpacity(opacity);
        }
    }
}
