using TMPro;
using UnityEngine;

namespace OnlyTheNow
{
    public sealed class XpHud : MonoBehaviour
    {
        [SerializeField] private XpSystem xp;
        [SerializeField] private RectTransform fill;
        [SerializeField] private TMP_Text label;

        private void OnEnable()
        {
            xp.ProgressChanged += ShowProgress;
            ShowProgress();
        }

        private void OnDisable()
        {
            xp.ProgressChanged -= ShowProgress;
        }

        private void ShowProgress()
        {
            long cost = xp.NextLevelCost;
            fill.anchorMax = new Vector2((float)((double)xp.Experience / cost), 1f);
            label.text = $"LVL {xp.Level}     XP  {xp.Experience} / {cost}";
        }
    }
}
