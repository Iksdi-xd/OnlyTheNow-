using UnityEngine;

namespace OnlyTheNow
{
    public sealed class ProgressionConfig : ScriptableObject
    {
        [Tooltip("Количество опыта в одном орбе.")]
        public int xpPerOrb;

        [Tooltip("Количество орбов за обычного врага.")]
        public int orbsPerEnemy;

        [Tooltip("Количество орбов за мелкого слайма.")]
        public int orbsPerSmallEnemy;

        [Tooltip("Количество опыта для перехода с первого уровня на второй.")]
        public int levelBaseCost;

        [Tooltip("Прирост стоимости следующего уровня.")]
        public int levelStep;

        [Tooltip("Количество карточек на одном экране выбора.")]
        public int cardsPerChoice;

        [Tooltip("Радиус притяжения орбов в юнитах.")]
        public float magnetRadius;

        [Tooltip("Радиус подбора орбов в юнитах.")]
        public float pickupRadius;

        [Tooltip("Скорость полёта орбов к игроку в ю/с.")]
        public float orbFlySpeed;

        [Tooltip("Притягивать оставшиеся орбы после зачистки комнаты.")]
        public bool autoCollectOnRoomClear;
    }
}
