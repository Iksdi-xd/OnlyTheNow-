using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OnlyTheNow
{
    public sealed class CardView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text description;
        [SerializeField] private TMP_Text stacks;
        [SerializeField] private TMP_Text shortcut;
        [SerializeField] private Outline selectionOutline;

        internal Button Button => button;

        internal void SetSelected(bool selected) => selectionOutline.enabled = selected;

        internal void Bind(CardConfig card, int currentStacks, int number)
        {
            icon.sprite = card.icon;
            icon.enabled = card.icon != null;
            title.text = card.title;
            bool hasFinalDescription = currentStacks + 1 == card.maxStacks &&
                !string.IsNullOrWhiteSpace(card.descriptionAtMaxStacks);
            description.text = hasFinalDescription ? card.descriptionAtMaxStacks : card.description;
            stacks.text = $"Стаки  {currentStacks} / {card.maxStacks}";
            shortcut.text = number <= 3 ? number.ToString() : string.Empty;
        }
    }
}
