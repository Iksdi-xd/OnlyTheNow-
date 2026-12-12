using UnityEngine;

namespace OnlyTheNow
{
    public sealed class PlayerEffects : MonoBehaviour
    {
        [SerializeField] private FeelConfig feel;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private PlayerParry parry;
        [SerializeField] private SpriteRenderer playerSprite;
        [SerializeField] private ArenaCamera arenaCamera;
        [SerializeField] private AudioSystem audioSystem;
        [SerializeField] private DamagePopup damagePopup;

        private Color idleColor;
        private float flashRemaining;
        private int previousHp;

        private void OnEnable()
        {
            idleColor = playerSprite.color;
            previousHp = health.CurrentHp;
            health.HealthChanged += OnHealthChanged;
            parry.Resolved += OnParryResolved;
        }

        private void OnDisable()
        {
            health.HealthChanged -= OnHealthChanged;
            parry.Resolved -= OnParryResolved;
            if (playerSprite != null)
                playerSprite.color = idleColor;
            flashRemaining = 0f;
        }

        private void LateUpdate()
        {
            if (flashRemaining > 0f)
            {
                flashRemaining = Mathf.Max(0f, flashRemaining - Time.unscaledDeltaTime);
                playerSprite.color = Color.Lerp(idleColor, feel.playerHitColor, flashRemaining / feel.hitFlashTime);
            }
        }

        private void OnHealthChanged(int hp)
        {
            int damage = previousHp - hp;
            previousHp = hp;
            if (damage <= 0)
                return;

            audioSystem.Play(SfxId.PlayerHit);
            arenaCamera.Shake(feel.shakeMagnitude, feel.shakeDuration);
            flashRemaining = feel.hitFlashTime;
            if (flashRemaining > 0f)
                playerSprite.color = feel.playerHitColor;

            if (feel.damagePopupLifetime > 0f)
            {
                Bounds bounds = playerSprite.bounds;
                var position = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
                DamagePopup popup = Instantiate(damagePopup, position, Quaternion.identity);
                popup.Show(damage, feel.damagePopupLifetime, useUnscaledTime: true);
            }
        }

        private void OnParryResolved(bool success)
        {
            audioSystem.Play(success ? SfxId.ParrySuccess : SfxId.ParryFail);
            if (success)
                arenaCamera.Shake(feel.parryShakeMagnitude, feel.shakeDuration);
        }
    }
}
