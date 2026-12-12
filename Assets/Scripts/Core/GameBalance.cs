using UnityEngine;

namespace OnlyTheNow
{
    public sealed class GameBalance : ScriptableObject
    {
        [Tooltip("Базовые параметры игрока.")]
        public PlayerConfig player;

        [Tooltip("Параметры пистолета.")]
        public WeaponConfig weapon;

        [Tooltip("Параметры опыта, орбов и уровней.")]
        public ProgressionConfig progression;

        [Tooltip("Параметры волн и спавна врагов.")]
        public WaveConfig wave;

        [Tooltip("Параметры арены и комнат забега.")]
        public RoomConfig room;

        [Tooltip("Тайминги визуальных эффектов и громкости звука.")]
        public FeelConfig feel;

        [Tooltip("Параметры Стрелка.")]
        public EnemyConfig_Shooter shooter;

        [Tooltip("Параметры Дэшера.")]
        public EnemyConfig_Dasher dasher;

        [Tooltip("Параметры Слайма и мелких слаймов.")]
        public EnemyConfig_Slime slime;

        [Tooltip("Все карточки, доступные в забеге.")]
        public CardConfig[] cards;
    }
}
