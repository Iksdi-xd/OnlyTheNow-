using System;
using System.Collections.Generic;
using UnityEngine;

namespace OnlyTheNow
{
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;

        private float nextHitAt;
        private PlayerStats stats;
        private decimal pendingVampirism;
        private readonly Queue<(double Time, int Amount)> recentHeals = new Queue<(double, int)>();
        private int recentlyHealed;

        public int MaxHp { get; private set; }
        public int CurrentHp { get; private set; }
        public event Action<int> HealthChanged;
        internal event Action Damaged;

        private void Awake()
        {
            stats = GetComponent<PlayerStats>();
            MaxHp = stats.MaxHp;
            CurrentHp = MaxHp;
            HealthChanged?.Invoke(CurrentHp);
        }

        private void OnEnable() => stats.Changed += UpdateMaxHp;
        private void OnDisable() => stats.Changed -= UpdateMaxHp;

        public void TakeDamage(int damage)
        {
            if (damage <= 0 || CurrentHp == 0 || Time.time < nextHitAt)
                return;

            CurrentHp = Mathf.Max(0, CurrentHp - damage);
            nextHitAt = Time.time + config.hitCooldown;
            HealthChanged?.Invoke(CurrentHp);
            Damaged?.Invoke();
        }

        private void UpdateMaxHp()
        {
            int increase = stats.MaxHp - MaxHp;
            if (increase == 0)
                return;

            MaxHp = stats.MaxHp;
            if (CurrentHp > 0)
                CurrentHp = Mathf.Clamp(CurrentHp + increase, 0, MaxHp);
            HealthChanged?.Invoke(CurrentHp);
        }

        internal void HealFromDamage(int damage, decimal vampirism)
        {
            if (vampirism <= 0m || damage <= 0 || CurrentHp <= 0 || CurrentHp >= MaxHp)
                return;

            pendingVampirism += damage * vampirism;
            int wholeHp = (int)pendingVampirism;
            if (wholeHp == 0)
                return;

            pendingVampirism -= wholeHp;
            double now = Time.timeAsDouble;
            while (recentHeals.Count > 0 && now - recentHeals.Peek().Time >= 1d)
                recentlyHealed -= recentHeals.Dequeue().Amount;

            int budget = Mathf.FloorToInt(config.vampirismMaxHealPerSec) - recentlyHealed;
            int healed = Mathf.Min(wholeHp, Mathf.Min(budget, MaxHp - CurrentHp));
            if (healed <= 0)
                return;

            recentHeals.Enqueue((now, healed));
            recentlyHealed += healed;
            CurrentHp += healed;
            HealthChanged?.Invoke(CurrentHp);
        }
    }
}
