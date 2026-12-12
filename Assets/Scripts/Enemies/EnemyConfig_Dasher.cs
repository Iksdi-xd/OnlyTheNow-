using UnityEngine;

namespace OnlyTheNow
{
    public sealed class EnemyConfig_Dasher : ScriptableObject
    {
        [Tooltip("Базовое максимальное HP Дэшера.")]
        public int maxHp;

        [Tooltip("Скорость движения Дэшера вне рывка в ю/с.")]
        public float moveSpeed;

        [Tooltip("Контактный урон во время рывка.")]
        public int damage;

        [Tooltip("Длительность замаха перед рывком в секундах.")]
        public float telegraphTime;

        [Tooltip("Скорость рывка в ю/с.")]
        public float dashSpeed;

        [Tooltip("Длительность рывка в секундах.")]
        public float dashDuration;

        [Tooltip("Пауза после рывка в секундах.")]
        public float restTime;

        [Tooltip("Дистанция до игрока для начала замаха перед рывком.")]
        public float triggerRange;
    }
}
