using System;
using System.Collections.Generic;
using UnityEngine;

namespace OnlyTheNow
{
    public sealed class PlayerStats : MonoBehaviour
    {
        [SerializeField] private WeaponConfig weaponConfig;
        [SerializeField] private PlayerConfig playerConfig;
        [SerializeField] private ProgressionConfig progressionConfig;

        private readonly Dictionary<CardConfig, int> stacks = new Dictionary<CardConfig, int>();
        private readonly float[] modifiers = new float[Enum.GetValues(typeof(CardEffectType)).Length];
        private float spreadBonus;
        private float orbSpeedBonus;
        private double parryMoveBoostUntil;

        public float FireInterval => weaponConfig.fireInterval / (1f + Modifier(CardEffectType.FireRatePercent));
        public int MagazineSize => weaponConfig.magazineSize + Mathf.RoundToInt(Modifier(CardEffectType.MagazineFlat));
        public float ReloadTime => weaponConfig.reloadTime / (1f + Modifier(CardEffectType.ReloadSpeedPercent));
        public bool ReloadDisabled { get; private set; }
        public bool AutoReload => weaponConfig.autoReload;
        public int BulletCount => weaponConfig.bulletCount + Mathf.RoundToInt(Modifier(CardEffectType.MultishotFlat));
        public float Spread => weaponConfig.spread + spreadBonus;
        internal int MaxHp => playerConfig.maxHp + Mathf.RoundToInt(Modifier(CardEffectType.MaxHpFlat));
        internal float MoveSpeed
        {
            get
            {
                float speed = playerConfig.moveSpeed * (1f + Modifier(CardEffectType.MoveSpeedPercent));
                if (Time.timeAsDouble < parryMoveBoostUntil)
                    speed *= 1f + playerConfig.parryMoveSpeedBonus;
                return speed;
            }
        }
        internal float ParryWindow => playerConfig.parryWindow + Modifier(CardEffectType.ParryWindowFlat);
        internal float ParryRecovery => playerConfig.parryRecovery * (1f - Modifier(CardEffectType.ParryRecoveryPercent));
        internal float MagnetRadius => progressionConfig.magnetRadius * (1f + Modifier(CardEffectType.MagnetPercent));
        internal float OrbFlySpeed => progressionConfig.orbFlySpeed * (1f + orbSpeedBonus);
        internal decimal XpMultiplier => 1m + (decimal)Modifier(CardEffectType.XpPercent);
        internal float DecoyDuration => Modifier(CardEffectType.DecoyDuration);
        internal IReadOnlyDictionary<CardConfig, int> CardStacks => stacks;

        internal event Action Changed;

        internal int GetStacks(CardConfig card) => stacks.TryGetValue(card, out int count) ? count : 0;

        internal void StartParryMoveBoost()
        {
            parryMoveBoostUntil = Time.timeAsDouble + playerConfig.parryMoveSpeedDuration;
        }

        internal int ApplyCard(CardConfig card)
        {
            int count = GetStacks(card);
            if (count >= card.maxStacks)
                return 0;

            bool hadInfiniteMagazine = ReloadDisabled;
            stacks[card] = count + 1;
            Recalculate();

            int replacementChoices = 0;
            if (!hadInfiniteMagazine && ReloadDisabled)
            {
                replacementChoices = RemoveMagazineStacks();
                if (replacementChoices > 0)
                    Recalculate();
            }

            Changed?.Invoke();
            return replacementChoices;
        }

        private int RemoveMagazineStacks()
        {
            var magazines = new List<CardConfig>();
            int removedStacks = 0;
            foreach (KeyValuePair<CardConfig, int> entry in stacks)
            {
                if (entry.Key.effectType != CardEffectType.MagazineFlat)
                    continue;

                magazines.Add(entry.Key);
                removedStacks += entry.Value;
            }

            foreach (CardConfig magazine in magazines)
                stacks.Remove(magazine);

            return removedStacks;
        }

        private void Recalculate()
        {
            Array.Clear(modifiers, 0, modifiers.Length);
            spreadBonus = 0f;
            orbSpeedBonus = 0f;
            ReloadDisabled = false;

            foreach (KeyValuePair<CardConfig, int> entry in stacks)
            {
                CardConfig card = entry.Key;
                int count = entry.Value;
                modifiers[(int)card.effectType] += card.valuePerStack * count;
                if (card.effectType == CardEffectType.MultishotFlat)
                    spreadBonus += card.spreadPerStack * count;
                if (card.effectType == CardEffectType.MagnetPercent)
                    orbSpeedBonus += card.orbSpeedPerStack * count;
                if (card.DisablesReloadAt(count))
                    ReloadDisabled = true;
            }
        }

        private float Modifier(CardEffectType effect) => modifiers[(int)effect];

        public BulletStats SnapshotBullet()
        {
            int damage = Mathf.RoundToInt(weaponConfig.damage * (1f + Modifier(CardEffectType.DamagePercent)));
            float size = weaponConfig.bulletSize * (1f + Modifier(CardEffectType.BulletSizePercent));
            int pierce = weaponConfig.pierce + Mathf.RoundToInt(Modifier(CardEffectType.PierceFlat));
            return new BulletStats(damage, weaponConfig.bulletSpeed, weaponConfig.bulletLifetime, size, pierce,
                (decimal)Modifier(CardEffectType.VampirismPercent));
        }
    }

    public readonly struct BulletStats
    {
        public int Damage { get; }
        public float Speed { get; }
        public float Lifetime { get; }
        public float Size { get; }
        public int Pierce { get; }
        public decimal Vampirism { get; }

        public BulletStats(int damage, float speed, float lifetime, float size, int pierce, decimal vampirism)
        {
            Damage = damage;
            Speed = speed;
            Lifetime = lifetime;
            Size = size;
            Pierce = pierce;
            Vampirism = vampirism;
        }
    }
}
