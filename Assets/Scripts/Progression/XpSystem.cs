using System;
using System.Collections.Generic;
using UnityEngine;

namespace OnlyTheNow
{
    public sealed class XpSystem : MonoBehaviour
    {
        [SerializeField] private ProgressionConfig config;
        [SerializeField] private XpOrb orbPrefab;
        [SerializeField] private Rigidbody2D player;

        private readonly List<XpOrb> orbs = new List<XpOrb>();
        private PlayerStats stats;
        private decimal fractionalExperience;
        private bool attractAll;

        public long Level { get; private set; } = 1;
        public long Experience { get; private set; }
        public long NextLevelCost => Math.Max(1L, config.levelBaseCost + config.levelStep * (Level - 1));
        internal long PendingCardChoices { get; private set; }

        public event Action ProgressChanged;

        private void Awake() => stats = player.GetComponent<PlayerStats>();

        internal void DropOrbs(EnemyBase enemy, Arena arena)
        {
            int count = enemy is EnemySlimeSmall ? config.orbsPerSmallEnemy : config.orbsPerEnemy;
            Vector2 center = enemy.transform.position;
            float radius = orbPrefab.GetComponent<CircleCollider2D>().radius * orbPrefab.transform.localScale.x;
            for (int i = 0; i < count; i++)
            {
                float angle = 2f * Mathf.PI * i / count;
                Vector2 offset = count == 1 ? Vector2.zero : new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (2f * radius);
                Vector2 position = arena.ClampPosition(center + offset, radius);
                orbs.Add(Instantiate(orbPrefab, position, Quaternion.identity, transform));
            }
        }

        internal void OnRoomCleared(bool isLastRoom)
        {
            if (isLastRoom)
                CollectRemainingOrbs();
            else
                attractAll = config.autoCollectOnRoomClear;
        }

        internal void CollectRemainingOrbs()
        {
            int count = orbs.Count;
            ClearOrbs();
            AddExperience((long)count * config.xpPerOrb);
        }

        internal void CompleteCardChoice(int replacementChoices)
        {
            PendingCardChoices += replacementChoices - 1;
        }

        internal void ClearPendingCardChoices()
        {
            PendingCardChoices = 0;
        }

        private void Update()
        {
            if (Time.deltaTime <= 0f)
                return;

            int collected = 0;
            Vector2 target = player.position;
            float magnetRadius = stats.MagnetRadius;
            float flySpeed = stats.OrbFlySpeed;
            for (int i = orbs.Count - 1; i >= 0; i--)
            {
                XpOrb orb = orbs[i];
                if (!orb.MoveAndCheckPickup(target, config.pickupRadius, magnetRadius, flySpeed, attractAll))
                    continue;

                orbs.RemoveAt(i);
                Destroy(orb.gameObject);
                collected++;
            }

            AddExperience((long)collected * config.xpPerOrb);
        }

        private void AddExperience(long amount)
        {
            if (amount <= 0)
                return;

            fractionalExperience += amount * stats.XpMultiplier;
            long wholeExperience = (long)fractionalExperience;
            fractionalExperience -= wholeExperience;
            Experience += wholeExperience;
            long cost = NextLevelCost;
            while (Experience >= cost)
            {
                Experience -= cost;
                Level++;
                PendingCardChoices++;
                cost = NextLevelCost;
            }

            ProgressChanged?.Invoke();
        }

        private void ClearOrbs()
        {
            foreach (XpOrb orb in orbs)
                Destroy(orb.gameObject);

            orbs.Clear();
            attractAll = false;
        }
    }
}
