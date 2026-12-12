using UnityEngine;

namespace OnlyTheNow
{
    // Apply the final camera pose before the player's LateUpdate projects the cursor.
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(Camera))]
    public sealed class ArenaCamera : MonoBehaviour
    {
        [SerializeField] private RoomConfig config;

        private Camera arenaCamera;
        private Arena arena;
        private PlayerController player;
        private Vector2 followPosition;
        private Vector2 followVelocity;
        private float shakeDuration;
        private float shakeRemaining;
        private float shakeMagnitude;

        private void Awake()
        {
            arenaCamera = GetComponent<Camera>();
        }

        internal void EnterArena(Arena activeArena, PlayerController target)
        {
            arena = activeArena;
            player = target;
            followVelocity = Vector2.zero;
            shakeRemaining = 0f;
            Vector2 limits = UpdateFraming();
            followPosition = ClampToFrame(arena.PlayerSpawnPosition, limits);
            ApplyPosition(Vector2.zero);
        }

        internal void Shake(float magnitude, float duration)
        {
            shakeMagnitude = magnitude;
            shakeDuration = duration;
            shakeRemaining = duration;
        }

        private void LateUpdate()
        {
            if (arena == null)
                return;

            Vector2 limits = UpdateFraming();
            // During a room fade, the interpolated player transform may still be at the old position.
            if (player.isActiveAndEnabled && Time.deltaTime > 0f)
            {
                Vector2 desired = ClampToFrame(player.transform.position, limits);
                followPosition = Vector2.SmoothDamp(
                    followPosition, desired, ref followVelocity, config.cameraFollowSmoothTime);
            }

            followPosition = ClampToFrame(followPosition, limits);
            ApplyPosition(ShakeOffset());
        }

        private Vector2 UpdateFraming()
        {
            float aspect = arenaCamera.aspect;
            float halfHeight = config.cameraOrthoSize / Mathf.Min(1f, aspect);
            arenaCamera.orthographicSize = halfHeight;
            float framedHalfSize = arena.OuterHalfSize + config.cameraWallMargin;
            return new Vector2(
                Mathf.Max(0f, framedHalfSize - halfHeight * aspect),
                Mathf.Max(0f, framedHalfSize - halfHeight));
        }

        private Vector2 ClampToFrame(Vector2 position, Vector2 limits)
        {
            Vector2 offset = position - arena.Center;
            return arena.Center + new Vector2(
                Mathf.Clamp(offset.x, -limits.x, limits.x),
                Mathf.Clamp(offset.y, -limits.y, limits.y));
        }

        private void ApplyPosition(Vector2 offset)
        {
            Vector2 position = followPosition + offset;
            transform.position = new Vector3(position.x, position.y, transform.position.z);
        }

        private Vector2 ShakeOffset()
        {
            if (shakeRemaining <= 0f)
                return Vector2.zero;

            shakeRemaining = Mathf.Max(0f, shakeRemaining - Time.unscaledDeltaTime);
            float strength = shakeRemaining / shakeDuration;
            float phase = (1f - strength) * (4f * Mathf.PI);
            return new Vector2(Mathf.Cos(phase), Mathf.Sin(phase)) * (shakeMagnitude * strength);
        }
    }
}
