using System;
using UnityEngine;

namespace OnlyTheNow
{
    public sealed class Weapon : MonoBehaviour
    {
        [SerializeField] private PlayerStats stats;
        [SerializeField] private PlayerBullet bulletPrefab;
        [SerializeField] private SpriteRenderer muzzleFlash;
        [SerializeField] private FeelConfig feel;

        private float nextShotTime;
        private float muzzleFlashUntil;
        private PlayerHealth player;
        private int lastMagazineSize;
        private float reloadStartTime;
        private float? reloadEndTime;

        public int RoundsInMagazine { get; private set; }
        public int MagazineSize => stats.MagazineSize;
        public bool ReloadDisabled => stats.ReloadDisabled;
        public bool IsReloading => reloadEndTime.HasValue;
        public float ReloadProgress => reloadEndTime is float endTime
            ? Mathf.InverseLerp(reloadStartTime, endTime, Time.time)
            : 0f;

        public event Action AmmoChanged;
        internal event Action<SfxId> SoundPlayed;

        private void Awake()
        {
            player = stats.GetComponent<PlayerHealth>();
            lastMagazineSize = MagazineSize;
            RoundsInMagazine = lastMagazineSize;
        }

        private void OnEnable() => stats.Changed += OnStatsChanged;
        private void OnDisable() => stats.Changed -= OnStatsChanged;

        private void Update()
        {
            if (reloadEndTime is float endTime && Time.time >= endTime)
                FinishReload();

            if (muzzleFlash.enabled && Time.time >= muzzleFlashUntil)
                muzzleFlash.enabled = false;
        }

        public void TryReload()
        {
            if (ReloadDisabled || IsReloading || RoundsInMagazine >= MagazineSize)
                return;

            SoundPlayed?.Invoke(SfxId.ReloadStart);
            if (stats.ReloadTime <= 0f)
                FinishReload();
            else
            {
                reloadStartTime = Time.time;
                reloadEndTime = reloadStartTime + stats.ReloadTime;
            }
        }

        private void OnStatsChanged()
        {
            int capacityChange = MagazineSize - lastMagazineSize;
            lastMagazineSize = MagazineSize;

            if (ReloadDisabled)
            {
                RefillMagazine();
                return;
            }

            if (reloadEndTime is float endTime && !Mathf.Approximately(endTime - reloadStartTime, stats.ReloadTime))
            {
                reloadStartTime = Time.time - ReloadProgress * stats.ReloadTime;
                reloadEndTime = reloadStartTime + stats.ReloadTime;
            }

            if (capacityChange != 0)
            {
                RoundsInMagazine = Mathf.Clamp(RoundsInMagazine + capacityChange, 0, MagazineSize);
                AmmoChanged?.Invoke();
            }
        }

        internal void RefillMagazine()
        {
            reloadEndTime = null;
            RoundsInMagazine = MagazineSize;
            AmmoChanged?.Invoke();
        }

        private void FinishReload()
        {
            RefillMagazine();
            SoundPlayed?.Invoke(SfxId.ReloadEnd);
        }

        public void TryFire(Vector2 direction)
        {
            if (IsReloading || (!ReloadDisabled && RoundsInMagazine <= 0) || Time.time < nextShotTime)
                return;

            nextShotTime = Time.time + stats.FireInterval;
            BulletStats bulletStats = stats.SnapshotBullet();
            int bulletCount = stats.BulletCount;
            float angleStep = bulletCount > 1 ? stats.Spread / (bulletCount - 1) : 0f;
            float center = (bulletCount - 1) * 0.5f;

            for (int i = 0; i < bulletCount; i++)
            {
                Quaternion rotation = Quaternion.Euler(0f, 0f, (i - center) * angleStep);
                PlayerBullet bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
                bullet.Launch(rotation * direction, bulletStats, player);
            }

            muzzleFlashUntil = Time.time + feel.muzzleFlashTime;
            muzzleFlash.enabled = feel.muzzleFlashTime > 0f;
            SoundPlayed?.Invoke(SfxId.Shot);

            if (ReloadDisabled)
                return;

            RoundsInMagazine--;
            AmmoChanged?.Invoke();

            if (RoundsInMagazine == 0 && stats.AutoReload)
                TryReload();
        }
    }
}
