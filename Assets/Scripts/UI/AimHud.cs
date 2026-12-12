using UnityEngine;
using UnityEngine.UI;

namespace OnlyTheNow
{
    [RequireComponent(typeof(Image))]
    public sealed class AimHud : MonoBehaviour
    {
        [SerializeField] private PlayerParry parry;
        [SerializeField] private Image recoveryFill;
        [SerializeField] private Color recoveringColor;

        private RectTransform canvasRect;
        private Image crosshair;
        private Color readyColor;

        private void Awake()
        {
            crosshair = GetComponent<Image>();
            readyColor = crosshair.color;
            canvasRect = (RectTransform)transform.parent;
        }

        private void LateUpdate()
        {
            if (!parry.isActiveAndEnabled ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect, Input.mousePosition, null, out Vector2 cursor) ||
                !canvasRect.rect.Contains(cursor))
            {
                crosshair.enabled = false;
                recoveryFill.enabled = false;
                return;
            }

            crosshair.enabled = true;
            crosshair.rectTransform.anchoredPosition = cursor - canvasRect.rect.center;
            float progress = parry.RecoveryProgress;
            bool recovering = progress < 1f;
            crosshair.color = recovering ? recoveringColor : readyColor;
            recoveryFill.enabled = recovering;
            if (recovering)
                recoveryFill.fillAmount = progress;
        }
    }
}
