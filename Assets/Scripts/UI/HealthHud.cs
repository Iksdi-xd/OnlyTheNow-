using TMPro;
using UnityEngine;

namespace OnlyTheNow
{
    public sealed class HealthHud : MonoBehaviour
    {
        [SerializeField] private PlayerHealth player;
        [SerializeField] private RectTransform fill;
        [SerializeField] private TMP_Text label;

        private void OnEnable()
        {
            player.HealthChanged += ShowHealth;
            ShowHealth(player.CurrentHp);
        }

        private void OnDisable()
        {
            player.HealthChanged -= ShowHealth;
        }

        private void ShowHealth(int hp)
        {
            int maxHp = player.MaxHp;
            fill.anchorMax = new Vector2(maxHp > 0 ? (float)hp / maxHp : 0f, 1f);
            label.text = $"HP  {hp} / {maxHp}";
        }
    }
}
