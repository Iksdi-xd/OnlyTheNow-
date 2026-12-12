using UnityEngine;

namespace OnlyTheNow
{
    public sealed class WaveConfig : ScriptableObject
    {
        [Tooltip("Число волн в обычной комнате.")]
        public int wavesNormal;

        [Tooltip("Число волн в последней комнате.")]
        public int wavesLast;

        [Tooltip("Минимум базовых врагов в волне.")]
        public int minEnemiesPerWave;

        [Tooltip("Максимум базовых врагов в волне.")]
        public int maxEnemiesPerWave;

        [Tooltip("Пауза после зачистки волны в секундах.")]
        public float waveDelay;

        [Tooltip("Минимальная длительность маркера спавна в секундах.")]
        public float spawnMarkerTimeMin;

        [Tooltip("Максимальная длительность маркера спавна в секундах.")]
        public float spawnMarkerTimeMax;

        [Tooltip("Минимальная дистанция от игрока при выборе точки спавна.")]
        public float minSpawnDistance;

        [Tooltip("Минимум юнитов между центрами печатей.")]
        public float minSpawnSpacing;

        [Tooltip("Минимальный отступ точки спавна от любой внутренней кромки стены.")]
        public float minSpawnWallDistance;

        [Tooltip("Максимальный отступ точки спавна от выбранной стены.")]
        public float maxSpawnWallDistance;

        [Tooltip("Вес Стрелка в случайном составе волны.")]
        public float shooterWeight;

        [Tooltip("Вес Дэшера в случайном составе волны.")]
        public float dasherWeight;

        [Tooltip("Вес Слайма в случайном составе волны.")]
        public float slimeWeight;

        [Tooltip("Гарантированное число Стрелков в волне.")]
        public int minShootersPerWave;

        [Tooltip("Доля базового HP, добавляемая врагам за каждую следующую комнату.")]
        public float enemyHpPerRoom;
    }
}
