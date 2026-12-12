using UnityEngine;

namespace OnlyTheNow
{
    public sealed class WeaponConfig : ScriptableObject
    {
        [Tooltip("Базовый урон пули.")]
        public int damage;

        [Tooltip("Интервал между выстрелами в секундах.")]
        public float fireInterval;

        [Tooltip("Скорость пули в ю/с.")]
        public float bulletSpeed;

        [Tooltip("Число патронов в магазине.")]
        public int magazineSize;

        [Tooltip("Длительность перезарядки в секундах.")]
        public float reloadTime;

        [Tooltip("Перезаряжать оружие автоматически при пустом магазине.")]
        public bool autoReload;

        [Tooltip("Максимальное время жизни пули в секундах.")]
        public float bulletLifetime;

        [Tooltip("Базовый разброс выстрела в градусах.")]
        public float spread;

        [Tooltip("Количество пуль за один выстрел.")]
        public int bulletCount;

        [Tooltip("Количество дополнительных целей, которые может пробить пуля.")]
        public int pierce;

        [Tooltip("Базовый множитель размера пули.")]
        public float bulletSize;
    }
}
