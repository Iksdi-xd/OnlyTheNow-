using UnityEngine;

namespace OnlyTheNow
{
    public sealed class FeelConfig : ScriptableObject
    {
        [Tooltip("Длительность тряски камеры в секундах.")]
        public float shakeDuration;

        [Tooltip("Амплитуда тряски камеры при уроне по игроку.")]
        public float shakeMagnitude;

        [Tooltip("Амплитуда тряски камеры при успешном парировании.")]
        public float parryShakeMagnitude;

        [Tooltip("Длительность вспышки попадания в секундах.")]
        public float hitFlashTime;

        [Tooltip("Цвет вспышки при попадании по игроку.")]
        public Color playerHitColor;

        [Tooltip("Длительность эффекта смерти в секундах.")]
        public float deathPopTime;

        [Tooltip("Начальный масштаб вспышки смерти относительно спрайта врага.")]
        public float deathPopScale;

        [Tooltip("Длительность одной фазы затемнения в секундах.")]
        public float fadeTime;

        [Tooltip("Длительность показа числа урона в секундах.")]
        public float damagePopupLifetime;

        [Tooltip("Длительность вспышки парирования в секундах.")]
        public float parryFlashTime;

        [Tooltip("Цвет вспышки успешного парирования.")]
        public Color parrySuccessColor;

        [Tooltip("Цвет вспышки при промахе парирования.")]
        public Color parryFailColor;

        [Tooltip("Длительность вспышки выстрела в секундах.")]
        public float muzzleFlashTime;

        [Tooltip("Длительность следа орба в секундах.")]
        public float orbTrailTime;

        [Header("Громкость SFX")]
        [Tooltip("Общая громкость звуковых эффектов.")]
        [Range(0f, 1f)]
        public float sfxVolume = 0.3f;

        [Tooltip("Громкость выстрела.")]
        [Range(0f, 1f)]
        public float shotVolume;

        [Tooltip("Громкость перезарядки.")]
        [Range(0f, 1f)]
        public float reloadVolume;

        [Tooltip("Громкость попадания.")]
        [Range(0f, 1f)]
        public float hitVolume;

        [Tooltip("Громкость попадания по врагу.")]
        [Range(0f, 1f)]
        public float enemyHitVolume;

        [Tooltip("Громкость смерти врага.")]
        [Range(0f, 1f)]
        public float deathVolume;

        [Tooltip("Громкость успешного парирования.")]
        [Range(0f, 1f)]
        public float parrySuccessVolume;

        [Tooltip("Громкость промаха парирования.")]
        [Range(0f, 1f)]
        public float parryFailVolume;

        [Tooltip("Громкость нового уровня.")]
        [Range(0f, 1f)]
        public float levelUpVolume;

        [Tooltip("Громкость выбора карточки.")]
        [Range(0f, 1f)]
        public float cardPickVolume;

        [Tooltip("Громкость открытия двери.")]
        [Range(0f, 1f)]
        public float doorVolume;

        [Tooltip("Громкость победы.")]
        [Range(0f, 1f)]
        public float winVolume;

        [Tooltip("Громкость поражения.")]
        [Range(0f, 1f)]
        public float loseVolume;
    }
}
