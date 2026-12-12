using System;
using System.Collections.Generic;
using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerParry : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;
        [SerializeField] private Transform aimPivot;
        [SerializeField] private SpriteRenderer rangeIndicator;
        [SerializeField] private FeelConfig feel;

        private readonly List<Collider2D> candidates = new List<Collider2D>();
        private ContactFilter2D bulletFilter;
        private Rigidbody2D body;
        private PlayerStats stats;
        private bool windowOpen;
        private bool parriedProjectile;
        private float windowEndsAt;
        private float recoveryEndsAt;
        private float recoveryDuration;
        private Color rangeColor;
        private Color flashColor;
        private float flashEndsAt;

        internal event Action<bool> Resolved;

        public float RecoveryProgress
        {
            get
            {
                if (recoveryDuration <= 0f)
                    return 1f;

                return Mathf.Clamp01(1f - (recoveryEndsAt - Time.time) / recoveryDuration);
            }
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            stats = GetComponent<PlayerStats>();
            bulletFilter.SetLayerMask(LayerMask.GetMask("EnemyBullet"));

            float diameter = config.parryRange * 2f;
            rangeIndicator.transform.localScale = new Vector3(diameter, diameter, 1f);
            rangeColor = rangeIndicator.color;
            rangeIndicator.enabled = false;
        }

        private void OnDisable()
        {
            windowOpen = false;
            flashEndsAt = 0f;
            rangeIndicator.enabled = false;
        }

        private void Update()
        {
            UpdateWindow(Time.time);

            float remaining = flashEndsAt - Time.time;
            rangeIndicator.enabled = windowOpen || remaining > 0f;
            rangeIndicator.color = remaining > 0f
                ? Color.Lerp(windowOpen ? rangeColor : Color.clear, flashColor, remaining / feel.parryFlashTime)
                : rangeColor;
        }

        private void UpdateWindow(float now)
        {
            if (Input.GetKeyDown(KeyCode.Space) && !windowOpen && now >= recoveryEndsAt)
            {
                windowOpen = true;
                parriedProjectile = false;
                windowEndsAt = now + stats.ParryWindow;
                Debug.Log("Парирование: окно", this);
            }

            if (!windowOpen)
                return;

            // Check the final frame of the window before resolving the outcome.
            bool hadSuccess = parriedProjectile;
            ParryProjectiles();
            if (!hadSuccess && parriedProjectile)
                ShowOutcome(success: true);

            if (now < windowEndsAt)
                return;

            windowOpen = false;
            if (parriedProjectile)
            {
                Debug.Log("Парирование: успех, готово", this);
                return;
            }

            recoveryDuration = stats.ParryRecovery;
            recoveryEndsAt = now + recoveryDuration;
            Debug.Log("Парирование: промах, откат", this);
            ShowOutcome(success: false);
        }

        private void ShowOutcome(bool success)
        {
            flashColor = success ? feel.parrySuccessColor : feel.parryFailColor;
            flashEndsAt = Time.time + feel.parryFlashTime;
            Resolved?.Invoke(success);
        }

        private void ParryProjectiles()
        {
            Vector2 origin = body.position;
            float range = config.parryRange;
            int count = Physics2D.OverlapCircle(origin, range, bulletFilter, candidates);
            for (int i = 0; i < count; i++)
            {
                if (!candidates[i].TryGetComponent(out EnemyBullet bullet))
                    continue;

                Vector2 offset = bullet.Position - origin;
                if (offset.sqrMagnitude > range * range)
                    continue;
                if (config.parryAngle < 360f && Vector2.Angle(aimPivot.right, offset) > config.parryAngle * 0.5f)
                    continue;

                bullet.Despawn();
                if (!parriedProjectile)
                {
                    parriedProjectile = true;
                    stats.StartParryMoveBoost();
                }
            }
        }
    }
}
