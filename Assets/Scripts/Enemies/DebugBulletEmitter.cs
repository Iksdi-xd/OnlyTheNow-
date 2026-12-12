using UnityEngine;

namespace OnlyTheNow
{
    public sealed class DebugBulletEmitter : MonoBehaviour
    {
        [SerializeField] private EnemyConfig_Shooter config;
        [SerializeField] private EnemyBullet bulletPrefab;
        [SerializeField] private Transform target;

        private float nextShotTime;

        private void OnEnable()
        {
            nextShotTime = Time.time + config.attackInterval;
        }

        private void Update()
        {
            float now = Time.time;
            if (now < nextShotTime)
                return;

            nextShotTime = now + config.attackInterval;
            Vector2 direction = target.position - transform.position;
            if (direction.sqrMagnitude == 0f)
                return;

            EnemyBullet bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            bullet.Launch(direction.normalized, config.projectileSpeed);
        }
    }
}
