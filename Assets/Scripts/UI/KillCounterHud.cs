using TMPro;
using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class KillCounterHud : MonoBehaviour
    {
        [SerializeField] private RunStats runStats;

        private TextMeshProUGUI label;

        private void Awake()
        {
            label = GetComponent<TextMeshProUGUI>();
        }

        private void OnEnable()
        {
            runStats.KillsChanged += UpdateLabel;
            UpdateLabel(runStats.Kills);
        }

        private void OnDisable()
        {
            runStats.KillsChanged -= UpdateLabel;
        }

        private void UpdateLabel(int kills)
        {
            label.text = $"Kills: {kills}";
        }
    }
}
