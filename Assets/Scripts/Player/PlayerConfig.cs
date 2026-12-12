using UnityEngine;

namespace OnlyTheNow
{
    public sealed class PlayerConfig : ScriptableObject
    {
        [Tooltip("Максимальное HP игрока.")]
        public int maxHp;

        [Tooltip("Скорость движения игрока в ю/с.")]
        public float moveSpeed;

        [Tooltip("Пауза между получениями урона в секундах.")]
        public float hitCooldown;

        [Tooltip("Длительность окна парирования в секундах.")]
        public float parryWindow;

        [Tooltip("Откат после промаха парирования в секундах.")]
        public float parryRecovery;

        [Tooltip("Угол парирования в градусах.")]
        public float parryAngle;

        [Tooltip("Радиус парирования в юнитах.")]
        public float parryRange;

        [Tooltip("Бонус скорости движения после успешного парирования, доля от текущей скорости.")]
        public float parryMoveSpeedBonus;

        [Tooltip("Длительность ускорения после успешного парирования в секундах.")]
        public float parryMoveSpeedDuration;

        [Tooltip("Расстояние отбрасывания от удара в юнитах.")]
        public float knockbackDistance;

        [Tooltip("Максимум HP в секунду от вампиризма.")]
        public float vampirismMaxHealPerSec;

        [Tooltip("Радиус мягкого расталкивания врагов в юнитах.")]
        public float separationRadius;

        [Tooltip("Скорость мягкого расталкивания врагов в ю/с.")]
        public float separationForce;
    }
}
