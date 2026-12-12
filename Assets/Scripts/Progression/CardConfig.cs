using UnityEngine;

namespace OnlyTheNow
{
    [CreateAssetMenu(menuName = "Only the Now/Card Config", fileName = "CardConfig")]
    public sealed class CardConfig : ScriptableObject
    {
        [Tooltip("Уникальный идентификатор карточки.")]
        public string id;

        [Tooltip("Название карточки в интерфейсе.")]
        public string title;

        [Tooltip("Эффект, который даёт один выбор карточки.")]
        [TextArea]
        public string description;

        [Tooltip("Описание последнего выбора, если его эффект отличается.")]
        [TextArea]
        public string descriptionAtMaxStacks;

        [Tooltip("Иконка карточки.")]
        public Sprite icon;

        [Tooltip("Тип модификатора карточки.")]
        public CardEffectType effectType;

        [Tooltip("Изменение за один стак. Проценты задаются долей от единицы.")]
        public float valuePerStack;

        [Tooltip("Дополнительный разброс за стак в градусах.")]
        public float spreadPerStack;

        [Tooltip("Прибавка скорости полёта орбов за стак, доля от базовой скорости.")]
        public float orbSpeedPerStack;

        [Tooltip("Максимальное число стаков карточки.")]
        public int maxStacks;

        [Tooltip("Особый эффект при достижении предела стаков.")]
        public CardSpecialEffect specialAtMaxStacks;

        internal bool DisablesReloadAt(int stacks) =>
            specialAtMaxStacks == CardSpecialEffect.DisableReload && stacks >= maxStacks;
    }

    public enum CardEffectType
    {
        DamagePercent,
        FireRatePercent,
        MagazineFlat,
        MultishotFlat,
        PierceFlat,
        BulletSizePercent,
        MaxHpFlat,
        MoveSpeedPercent,
        ParryWindowFlat,
        ParryRecoveryPercent,
        MagnetPercent,
        XpPercent,
        VampirismPercent,
        ReloadSpeedPercent,
        DecoyDuration
    }

    public enum CardSpecialEffect
    {
        None,
        DisableReload
    }
}
