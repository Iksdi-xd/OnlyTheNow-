using UnityEngine;

namespace OnlyTheNow
{
    public sealed class RoomConfig : ScriptableObject
    {
        [Tooltip("Минимальное число комнат в забеге.")]
        public int roomCountMin;

        [Tooltip("Максимальное число комнат в забеге.")]
        public int roomCountMax;

        [Tooltip("Длина стороны арены в юнитах.")]
        public float arenaSize;

        [Tooltip("Половина видимой высоты ортографической камеры в юнитах.")]
        public float cameraOrthoSize;

        [Tooltip("Поле за внешней кромкой стены у края кадра, в юнитах.")]
        public float cameraWallMargin;

        [Tooltip("Время сглаживания движения камеры в секундах.")]
        public float cameraFollowSmoothTime;

        [Tooltip("Толщина стены арены в юнитах.")]
        public float wallThickness;

        [Tooltip("Пауза перед открытием двери в секундах.")]
        public float doorOpenDelay;

        [Tooltip("Смещение двери вдоль правой стены относительно её середины.")]
        public float doorOffsetAlongWall;

        [Tooltip("Префабы наборов декора по порядку использования.")]
        public GameObject[] decorSets;

        [Tooltip("Пауза перед экраном победы в секундах.")]
        public float victoryDelay;
    }
}
