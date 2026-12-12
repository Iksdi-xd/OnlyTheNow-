using TMPro;
using UnityEngine;

namespace OnlyTheNow
{
    public sealed class AmmoHud : MonoBehaviour
    {
        [SerializeField] private Weapon weapon;
        [SerializeField] private RectTransform panel;
        [SerializeField] private TMP_Text ammoText;
        [SerializeField] private GameObject reloadTrack;
        [SerializeField] private RectTransform reloadFill;
        [SerializeField] private Vector2 cursorOffset;

        private RectTransform canvasRect;

        private void Awake()
        {
            canvasRect = (RectTransform)transform;
        }

        private void OnEnable()
        {
            weapon.AmmoChanged += UpdateAmmo;
            UpdateAmmo();
        }

        private void OnDisable()
        {
            weapon.AmmoChanged -= UpdateAmmo;
        }

        private void Start()
        {
            UpdateAmmo();
        }

        private void LateUpdate()
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, Input.mousePosition, null, out Vector2 cursor))
            {
                Rect bounds = canvasRect.rect;
                Rect panelBounds = panel.rect;
                Vector2 position = cursor + cursorOffset;

                if (position.x + panelBounds.width > bounds.xMax)
                    position.x = cursor.x - cursorOffset.x - panelBounds.width;
                if (position.y - panelBounds.height < bounds.yMin)
                    position.y = cursor.y - cursorOffset.y + panelBounds.height;

                panel.anchoredPosition = new Vector2(
                    Mathf.Clamp(position.x, bounds.xMin, bounds.xMax - panelBounds.width),
                    Mathf.Clamp(position.y, bounds.yMin + panelBounds.height, bounds.yMax));
            }

            reloadTrack.SetActive(weapon.IsReloading);
            if (weapon.IsReloading)
                reloadFill.anchorMax = new Vector2(weapon.ReloadProgress, 1f);
        }

        private void UpdateAmmo()
        {
            ammoText.text = weapon.ReloadDisabled ? "∞" : $"{weapon.RoundsInMagazine} / {weapon.MagazineSize}";
        }
    }
}
