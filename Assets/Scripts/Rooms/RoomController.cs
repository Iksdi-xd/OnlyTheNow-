using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace OnlyTheNow
{
    public sealed class RoomController : MonoBehaviour
    {
        [SerializeField] private WaveConfig config;
        [SerializeField] private RoomConfig roomConfig;
        [SerializeField] private Arena arena;
        [SerializeField] private Arena arenaPrefab;
        [SerializeField] private Door doorPrefab;
        [SerializeField] private Rigidbody2D player;
        [SerializeField] private RunStats runStats;
        [SerializeField] private XpSystem xp;
        [SerializeField] private SpawnMarker markerPrefab;
        [SerializeField] private EnemyShooter shooterPrefab;
        [SerializeField] private EnemyDasher dasherPrefab;
        [SerializeField] private EnemySlime slimePrefab;
        [SerializeField] private GameObject decoyPrefab;

        private PlayerHealth playerHealth;
        private PlayerStats playerStats;
        private bool wavesRunning;
        private int livingEnemies;
        private Door door;
        private bool canSpawnDecoy;
        private GameObject activeDecoy;

        public int RoomIndex { get; private set; }
        public int TotalRooms { get; private set; }
        public int WaveNumber { get; private set; }
        public int WaveCount => IsLastRoom ? config.wavesLast : config.wavesNormal;
        public bool IsLastRoom => RoomIndex == TotalRooms;
        public bool CanExit => door != null && door.CanEnter(player.position);
        public float VictoryDelay => roomConfig.victoryDelay;
        internal Door ExitDoor => door;
        internal Vector2 EnemyTargetPosition => activeDecoy != null ? (Vector2)activeDecoy.transform.position : player.position;

        public event Action RoomCleared;
        public event Action ProgressChanged;
        internal event Action DoorOpened;
        internal event Action EnemyHit;

        private void Awake()
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            playerStats = player.GetComponent<PlayerStats>();
        }

        private void OnEnable() => playerHealth.Damaged += OnPlayerDamaged;

        private void OnDisable()
        {
            playerHealth.Damaged -= OnPlayerDamaged;
            ClearDecoy();
        }

        internal Arena CreateNextRoom()
        {
            if (RoomIndex == 0)
            {
                TotalRooms = Random.Range(roomConfig.roomCountMin, roomConfig.roomCountMax + 1);
            }
            else
            {
                foreach (PlayerBullet bullet in FindObjectsByType<PlayerBullet>())
                    Destroy(bullet.gameObject);

                Vector3 center = arena.transform.position;
                arena.gameObject.SetActive(false);
                Destroy(arena.gameObject);
                arena = Instantiate(arenaPrefab, center, Quaternion.identity);
            }

            RoomIndex++;
            WaveNumber = 0;
            arena.PlaceDecor(RoomIndex);
            door = IsLastRoom ? null : arena.PlaceDoor(doorPrefab);
            ProgressChanged?.Invoke();
            return arena;
        }

        internal void StartWaves()
        {
            if (wavesRunning)
                return;

            wavesRunning = true;
            StartCoroutine(PlayWaves(WaveCount));
        }

        private IEnumerator PlayWaves(int waveCount)
        {
            float hpMultiplier = 1f + config.enemyHpPerRoom * (RoomIndex - 1);
            for (int wave = 0; wave < waveCount; wave++)
            {
                int count = Random.Range(config.minEnemiesPerWave, config.maxEnemiesPerWave + 1);
                Vector2[] positions = WaveSpawnPoints.Choose(arena, player.position, count, config);
                if (positions.Length == 0)
                {
                    Debug.LogError("Could not place all spawn markers with the configured clearances.", this);
                    wavesRunning = false;
                    yield break;
                }

                WaveNumber = wave + 1;
                ProgressChanged?.Invoke();

                EnemyBase[] enemies = ChooseEnemies(count);
                float warningDuration = Random.Range(config.spawnMarkerTimeMin, config.spawnMarkerTimeMax);
                var markers = new SpawnMarker[count];
                for (int i = 0; i < count; i++)
                {
                    markers[i] = Instantiate(markerPrefab, positions[i], Quaternion.identity, arena.transform);
                    markers[i].Prepare(enemies[i], warningDuration);
                }

                yield return new WaitForSeconds(warningDuration);

                foreach (SpawnMarker marker in markers)
                {
                    EnemyBase enemy = marker.Spawn();
                    enemy.Initialize(player, arena, runStats, this, hpMultiplier);
                    TrackEnemy(enemy);
                    if (enemy is EnemySlime slime)
                        slime.SplitSpawned += TrackEnemy;
                }

                canSpawnDecoy = true;
                yield return new WaitUntil(() => livingEnemies == 0);
                ClearDecoy();
                if (wave + 1 < waveCount)
                    yield return new WaitForSeconds(config.waveDelay);
            }

            foreach (EnemyBullet bullet in FindObjectsByType<EnemyBullet>())
                bullet.Despawn();

            wavesRunning = false;
            RoomCleared?.Invoke();

            if (door != null)
            {
                yield return new WaitForSeconds(roomConfig.doorOpenDelay);
                door.Open();
                DoorOpened?.Invoke();
            }
        }

        private void OnPlayerDamaged()
        {
            if (playerHealth.CurrentHp == 0)
            {
                ClearDecoy();
                return;
            }

            float duration = playerStats.DecoyDuration;
            if (!canSpawnDecoy || livingEnemies == 0 || duration <= 0f)
                return;

            canSpawnDecoy = false;
            activeDecoy = Instantiate(decoyPrefab, player.position, Quaternion.identity, arena.transform);
            Destroy(activeDecoy, duration);
        }

        private void ClearDecoy()
        {
            canSpawnDecoy = false;
            if (activeDecoy != null)
                Destroy(activeDecoy);
            activeDecoy = null;
        }

        private EnemyBase[] ChooseEnemies(int count)
        {
            var enemies = new EnemyBase[count];
            float shooterThreshold = config.shooterWeight;
            float dasherThreshold = shooterThreshold + config.dasherWeight;
            float totalWeight = dasherThreshold + config.slimeWeight;
            int shooters = 0;

            for (int i = 0; i < count; i++)
            {
                float roll = Random.value * totalWeight;
                if (shooterThreshold > 0f && roll <= shooterThreshold)
                {
                    enemies[i] = shooterPrefab;
                    shooters++;
                }
                else if (config.dasherWeight > 0f && roll <= dasherThreshold)
                {
                    enemies[i] = dasherPrefab;
                }
                else
                {
                    enemies[i] = slimePrefab;
                }
            }

            int requiredShooters = Mathf.Min(config.minShootersPerWave, count);
            for (int i = 0; shooters < requiredShooters; i++)
            {
                if (enemies[i] != shooterPrefab)
                {
                    enemies[i] = shooterPrefab;
                    shooters++;
                }
            }

            return enemies;
        }

        private void TrackEnemy(EnemyBase enemy)
        {
            livingEnemies++;
            enemy.Died += OnEnemyDied;
            enemy.Hit += OnEnemyHit;
        }

        private void OnEnemyHit() => EnemyHit?.Invoke();

        private void OnEnemyDied(EnemyBase enemy)
        {
            enemy.Died -= OnEnemyDied;
            enemy.Hit -= OnEnemyHit;
            if (enemy is EnemySlime slime)
                slime.SplitSpawned -= TrackEnemy;
            xp.DropOrbs(enemy, arena);
            livingEnemies--;
        }
    }
}
