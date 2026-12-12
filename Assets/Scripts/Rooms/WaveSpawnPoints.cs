using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace OnlyTheNow
{
    internal static class WaveSpawnPoints
    {
        private const int AttemptsPerPoint = 128;

        internal static Vector2[] Choose(Arena arena, Vector2 player, int count, WaveConfig config)
        {
            float innerHalfSize = arena.InnerHalfSize;
            float alongLimit = innerHalfSize - config.minSpawnWallDistance;
            float maxInset = Mathf.Min(config.maxSpawnWallDistance, innerHalfSize + alongLimit);
            if (alongLimit < 0f || maxInset < config.minSpawnWallDistance || count <= 0)
                return Array.Empty<Vector2>();

            var positions = new Vector2[count];
            float playerClearanceSquared = config.minSpawnDistance * config.minSpawnDistance;
            float spacingSquared = config.minSpawnSpacing * config.minSpawnSpacing;

            for (int i = 0; i < count; i++)
            {
                int attempt = 0;
                for (; attempt < AttemptsPerPoint; attempt++)
                {
                    int side = Random.Range(0, 4);
                    float along = Random.Range(-alongLimit, alongLimit);
                    float normal = innerHalfSize - Random.Range(config.minSpawnWallDistance, maxInset);
                    Vector2 offset = side switch
                    {
                        0 => new Vector2(along, normal),
                        1 => new Vector2(normal, along),
                        2 => new Vector2(along, -normal),
                        _ => new Vector2(-normal, along)
                    };
                    Vector2 candidate = arena.Center + offset;
                    if ((candidate - player).sqrMagnitude < playerClearanceSquared ||
                        !HasClearance(candidate, positions, i, spacingSquared))
                        continue;

                    positions[i] = candidate;
                    break;
                }

                if (attempt == AttemptsPerPoint)
                    return Array.Empty<Vector2>();
            }

            return positions;
        }

        private static bool HasClearance(Vector2 candidate, Vector2[] positions, int count, float spacingSquared)
        {
            for (int i = 0; i < count; i++)
            {
                if ((candidate - positions[i]).sqrMagnitude < spacingSquared)
                    return false;
            }

            return true;
        }
    }
}
