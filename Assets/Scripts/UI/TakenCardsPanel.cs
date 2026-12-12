using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OnlyTheNow
{
    public sealed class TakenCardsPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text list;
        [SerializeField] private ScrollRect scroll;

        private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

        internal void Show(IReadOnlyDictionary<CardConfig, int> stacks)
        {
            var text = new StringBuilder();
            foreach (var entry in stacks.OrderBy(entry => entry.Key.effectType))
            {
                if (text.Length > 0)
                    text.Append("\n\n");

                CardConfig card = entry.Key;
                int count = entry.Value;
                text.Append($"<b><size=28><color=#E8EEF6>{card.title} {count}</color></size></b>\n");
                text.Append(DescribeEffect(card, count));
            }

            list.text = text.Length == 0 ? "Карточек пока нет" : text.ToString();
            scroll.StopMovement();
            scroll.content.anchoredPosition = Vector2.zero;
        }

        private static string DescribeEffect(CardConfig card, int count)
        {
            if (card.DisablesReloadAt(count))
                return "Бесконечный магазин";

            float value = card.valuePerStack * count;
            return card.effectType switch
            {
                CardEffectType.DamagePercent => $"+{Percent(value)} к урону пули",
                CardEffectType.FireRatePercent => $"+{Percent(value)} к скорострельности",
                CardEffectType.MagazineFlat => $"+{Mathf.RoundToInt(value)} к ёмкости магазина",
                CardEffectType.MultishotFlat => $"+{Mathf.RoundToInt(value)} к числу пуль, +{Number(card.spreadPerStack * count)}° к разбросу",
                CardEffectType.PierceFlat => $"+{Mathf.RoundToInt(value)} к пробитию",
                CardEffectType.BulletSizePercent => $"+{Percent(value)} к размеру пули",
                CardEffectType.MaxHpFlat => $"+{Mathf.RoundToInt(value)} к максимуму HP",
                CardEffectType.MoveSpeedPercent => $"+{Percent(value)} к скорости движения",
                CardEffectType.ParryWindowFlat => $"+{Number(value)} с к окну парирования",
                CardEffectType.ParryRecoveryPercent => $"−{Percent(value)} к откату парирования",
                CardEffectType.MagnetPercent => $"+{Percent(value)} к радиусу притяжения, +{Percent(card.orbSpeedPerStack * count)} к скорости орбов",
                CardEffectType.XpPercent => $"+{Percent(value)} к получаемому опыту",
                CardEffectType.VampirismPercent => $"{Percent(value)} нанесённого урона возвращается в HP",
                CardEffectType.ReloadSpeedPercent => $"+{Percent(value)} к скорости перезарядки",
                CardEffectType.DecoyDuration => $"Приманка на {Number(value)} с после первого пережитого удара за волну",
                _ => card.description
            };
        }

        private static string Percent(float value) => $"{Number(value * 100f)}%";
        private static string Number(float value) => value.ToString("0.##", Russian);
    }
}
