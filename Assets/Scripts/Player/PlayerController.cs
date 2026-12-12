using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace OnlyTheNow
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(PlayerHealth))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;
        [SerializeField] private Arena arena;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Transform aimPivot;
        [SerializeField] private Weapon weapon;

        private Rigidbody2D body;
        private CircleCollider2D bodyCollider;
        private PlayerHealth health;
        private PlayerStats stats;
        private ContactFilter2D enemyFilter;
        private readonly List<Collider2D> contacts = new List<Collider2D>();
        private Vector2 moveInput;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<CircleCollider2D>();
            health = GetComponent<PlayerHealth>();
            stats = GetComponent<PlayerStats>();
            enemyFilter.SetLayerMask(LayerMask.GetMask("Enemy"));
        }

        internal void EnterArena(Arena activeArena)
        {
            arena = activeArena;
            moveInput = Vector2.zero;
            body.linearVelocity = Vector2.zero;
            body.position = arena.PlayerSpawnPosition;
            weapon.RefillMagazine();
        }

        private void Update()
        {
            var input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            moveInput = Vector2.ClampMagnitude(input, 1f);

            if (Input.GetKeyDown(KeyCode.R))
                weapon.TryReload();
        }

        private void FixedUpdate()
        {
            Vector2 position = ResolveEnemyContact(body.position);
            Vector2 nextPosition = position + moveInput * (stats.MoveSpeed * Time.fixedDeltaTime);
            body.MovePosition(arena.ClampPosition(nextPosition, bodyCollider.radius));
        }

        private Vector2 ResolveEnemyContact(Vector2 position)
        {
            int count = Physics2D.OverlapCircle(position, bodyCollider.radius, enemyFilter, contacts);
            for (int i = 0; i < count; i++)
            {
                if (contacts[i].TryGetComponent(out EnemyBase enemy) &&
                    enemy.TryHitPlayer(health, position, out Vector2 direction))
                {
                    return GetKnockbackPosition(position, direction * config.knockbackDistance);
                }
            }

            return position;
        }

        private Vector2 GetKnockbackPosition(Vector2 position, Vector2 knockback)
        {
            float radius = bodyCollider.radius;
            Vector2 destination = position + knockback;
            Vector2 clamped = arena.ClampPosition(destination, radius);
            if ((destination - clamped).sqrMagnitude <= (clamped - position).sqrMagnitude)
                return clamped;

            // Redirect blocked components inward when the wall would absorb most of the hit.
            if (destination.x != clamped.x)
                knockback.x = -knockback.x;
            if (destination.y != clamped.y)
                knockback.y = -knockback.y;

            return arena.ClampPosition(position + knockback, radius);
        }

        private void LateUpdate()
        {
            Ray mouseRay = aimCamera.ScreenPointToRay(Input.mousePosition);
            var aimPlane = new Plane(Vector3.forward, aimPivot.position);
            if (!aimPlane.Raycast(mouseRay, out float distance))
                return;

            Vector2 direction = mouseRay.GetPoint(distance) - aimPivot.position;
            if (direction.sqrMagnitude > 0f)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                aimPivot.rotation = Quaternion.Euler(0f, 0f, angle);
            }

            if (Input.GetMouseButton(0) && EventSystem.current?.IsPointerOverGameObject() != true)
                weapon.TryFire(aimPivot.right);
        }
    }
}
