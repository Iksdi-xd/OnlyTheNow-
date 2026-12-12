using UnityEngine;
using UnityEngine.UI;

namespace OnlyTheNow
{
    // Measure visibility after the camera has applied both follow and shake.
    [DefaultExecutionOrder(110)]
    [RequireComponent(typeof(Image))]
    public sealed class ExitIndicator : MonoBehaviour
    {
        [SerializeField] private RoomController room;
        [SerializeField] private Camera arenaCamera;
        [SerializeField] private Vector2 edgeInset = new Vector2(48f, 92f);

        private Image arrow;
        private Canvas canvas;

        private void Awake()
        {
            arrow = GetComponent<Image>();
            canvas = GetComponentInParent<Canvas>();
        }

        private void LateUpdate()
        {
            Door door = room.ExitDoor;
            if (door == null || !door.IsOpen)
            {
                arrow.enabled = false;
                return;
            }

            Bounds bounds = door.Bounds;
            Vector2 min = arenaCamera.WorldToScreenPoint(bounds.min);
            Vector2 max = arenaCamera.WorldToScreenPoint(bounds.max);
            Rect frame = arenaCamera.pixelRect;
            var doorRect = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            arrow.enabled = !frame.Overlaps(doorRect);
            if (!arrow.enabled)
                return;

            Vector2 halfFrame = Vector2.Max(Vector2.one, frame.size * 0.5f - edgeInset * canvas.scaleFactor);
            Vector2 direction = doorRect.center - frame.center;
            float scale = Mathf.Max(Mathf.Abs(direction.x) / halfFrame.x, Mathf.Abs(direction.y) / halfFrame.y);
            Vector2 point = frame.center + direction / scale;
            var parent = (RectTransform)arrow.rectTransform.parent;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, point, null, out Vector2 position);
            arrow.rectTransform.anchoredPosition = position - parent.rect.center;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle - 90f);
        }
    }
}
