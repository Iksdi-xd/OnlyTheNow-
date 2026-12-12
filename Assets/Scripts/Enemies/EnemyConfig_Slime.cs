using UnityEngine;

namespace OnlyTheNow
{
    public sealed class EnemyConfig_Slime : ScriptableObject
    {
        [Tooltip("Базовое максимальное HP Слайма.")]
        public int maxHp;

        [Tooltip("Скорость движения Слайма в ю/с.")]
        public float moveSpeed;

        [Tooltip("Контактный урон Слайма.")]
        public int damage;

        [Tooltip("Количество мелких слаймов после распада.")]
        public int splitCount;

        [Tooltip("Фиксированное максимальное HP мелкого слайма.")]
        public int splitHp;

        [Tooltip("Скорость движения мелкого слайма в ю/с.")]
        public float splitSpeed;

        [Tooltip("Контактный урон мелкого слайма.")]
        public int splitDamage;

        [Tooltip("Начальное смещение мелких слаймов от места распада в юнитах.")]
        public float splitSpawnOffset;
    }
}
