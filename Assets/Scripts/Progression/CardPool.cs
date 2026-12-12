using System.Collections.Generic;
using UnityEngine;

namespace OnlyTheNow
{
    public sealed class CardPool : MonoBehaviour
    {
        [SerializeField] private GameBalance balance;

        internal List<CardConfig> Deal(PlayerStats stats)
        {
            var available = new List<CardConfig>();
            var ids = new HashSet<string>();
            foreach (CardConfig card in balance.cards)
            {
                if (card == null || stats.GetStacks(card) >= card.maxStacks)
                    continue;
                if (card.effectType == CardEffectType.MagazineFlat && stats.ReloadDisabled)
                    continue;
                if (ids.Add(card.id))
                    available.Add(card);
            }

            int count = Mathf.Clamp(balance.progression.cardsPerChoice, 0, available.Count);
            for (int i = 0; i < count; i++)
            {
                int index = Random.Range(i, available.Count);
                (available[i], available[index]) = (available[index], available[i]);
            }

            available.RemoveRange(count, available.Count - count);
            return available;
        }
    }
}
