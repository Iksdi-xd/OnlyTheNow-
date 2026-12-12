using System;
using System.Collections.Generic;
using UnityEngine;

namespace OnlyTheNow
{
    public sealed class EnemySlime : EnemySlimeBase
    {
        private static readonly Vector2[] SplitDirections =
        {
            Vector2.right, Vector2.left, Vector2.up, Vector2.down,
            new Vector2(1f, 1f).normalized, new Vector2(-1f, -1f).normalized,
            new Vector2(-1f, 1f).normalized, new Vector2(1f, -1f).normalized
        };

        [SerializeField] private EnemySlimeSmall smallPrefab;

        internal event Action<EnemyBase> SplitSpawned;

        protected override int MaxHp => config.maxHp;
        protected override float MoveSpeed => config.moveSpeed;
        protected override int ContactDamage => config.damage;

        protected override void OnDeath()
        {
            float step = config.splitSpawnOffset;
            if (arena == null || target == null || smallPrefab == null || step <= 0f || config.splitCount <= 0)
                return;

            float smallRadius = smallPrefab.GetComponent<CircleCollider2D>().radius * smallPrefab.transform.localScale.x;
            float playerClearance = target.GetComponent<CircleCollider2D>().bounds.extents.x + smallRadius;
            Vector2 playerPosition = target.position;
            Vector2 center = Position;
            Vector2 min = arena.ClampPosition(Vector2.negativeInfinity, smallRadius);
            Vector2 max = arena.ClampPosition(Vector2.positiveInfinity, smallRadius);
            float maxDistance = Vector2.Distance(min, max);

            var spawnPositions = new List<Vector2>(config.splitCount);
            for (float distance = step; distance <= maxDistance; distance += step)
            {
                foreach (Vector2 direction in SplitDirections)
                {
                    Vector2 candidate = center + direction * distance;
                    if (arena.ClampPosition(candidate, smallRadius) != candidate ||
                        (candidate - playerPosition).sqrMagnitude < playerClearance * playerClearance ||
                        OverlapsAnotherSpawn(candidate, spawnPositions, smallRadius * 2f))
                        continue;

                    EnemySlimeSmall small = Instantiate(smallPrefab, candidate, Quaternion.identity, transform.parent);
                    small.Initialize(target, arena, runStats, Room);
                    SplitSpawned?.Invoke(small);
                    spawnPositions.Add(candidate);
                    if (spawnPositions.Count == config.splitCount)
                        return;
                }
            }
        }

        private static bool OverlapsAnotherSpawn(Vector2 candidate, List<Vector2> positions, float diameter)
        {
            foreach (Vector2 position in positions)
            {
                if ((candidate - position).sqrMagnitude < diameter * diameter)
                    return true;
            }

            return false;
        }
    }
}
