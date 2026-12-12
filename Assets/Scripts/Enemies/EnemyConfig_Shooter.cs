using UnityEngine;

namespace OnlyTheNow
{
    public sealed class EnemyConfig_Shooter : ScriptableObject
    {
        [Tooltip("Базовое максимальное HP Стрелка.")]
        public int maxHp;

        [Tooltip("Скорость движения Стрелка в ю/с.")]
        public float moveSpeed;

        [Tooltip("Урон вражеского снаряда.")]
        public int damage;

        [Tooltip("Интервал между выстрелами в секундах.")]
        public float attackInterval;

        [Tooltip("Скорость вражеского снаряда в ю/с.")]
        public float projectileSpeed;

        [Tooltip("Дистанция до цели, ближе которой Стрелок отходит.")]
        public float preferredRangeMin;

        [Tooltip("Максимальная дистанция выстрела до цели. Издалека Стрелок подходит.")]
        public float preferredRangeMax;

        [Tooltip("Сколько секунд Стрелок стоит перед выстрелом.")]
        public float shootStopTime;
    }
}
