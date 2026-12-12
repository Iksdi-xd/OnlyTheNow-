using UnityEngine;

namespace OnlyTheNow
{
    public sealed class Arena : MonoBehaviour
    {
        [SerializeField] private RoomConfig config;
        [SerializeField] private Transform floor;
        [SerializeField] private Transform northWall;
        [SerializeField] private Transform southWall;
        [SerializeField] private Transform westWall;
        [SerializeField] private Transform eastWall;
        [SerializeField] private Transform doorPoint;
        [SerializeField] private Transform playerSpawn;

        public Vector2 PlayerSpawnPosition => playerSpawn.position;
        internal Vector2 Center => transform.position;
        internal float InnerHalfSize => (config.arenaSize - config.wallThickness) * 0.5f;
        internal float OuterHalfSize => (config.arenaSize + config.wallThickness) * 0.5f;

        internal Door PlaceDoor(Door prefab)
        {
            Door door = Instantiate(prefab, doorPoint, false);
            door.AlignToWall(Center.x + InnerHalfSize);
            return door;
        }

        internal void PlaceDecor(int roomIndex)
        {
            if (config.decorSets == null || config.decorSets.Length == 0)
                return;

            GameObject prefab = config.decorSets[(roomIndex - 1) % config.decorSets.Length];
            if (prefab != null)
                Instantiate(prefab, transform, false);
        }

        public Vector2 ClampPosition(Vector2 position, float radius)
        {
            Vector2 center = Center;
            float limit = Mathf.Max(0f, InnerHalfSize - radius);

            return new Vector2(
                Mathf.Clamp(position.x, center.x - limit, center.x + limit),
                Mathf.Clamp(position.y, center.y - limit, center.y + limit));
        }

        private void Awake()
        {
            float size = config.arenaSize;
            float halfSize = size * 0.5f;
            float thickness = config.wallThickness;

            floor.localScale = new Vector3(size, size, 1f);

            northWall.localPosition = new Vector3(0f, halfSize, 0f);
            southWall.localPosition = new Vector3(0f, -halfSize, 0f);
            northWall.localScale = southWall.localScale = new Vector3(size + thickness, thickness, 1f);

            westWall.localPosition = new Vector3(-halfSize, 0f, 0f);
            eastWall.localPosition = new Vector3(halfSize, 0f, 0f);
            westWall.localScale = eastWall.localScale = new Vector3(thickness, size - thickness, 1f);

            doorPoint.localPosition = new Vector3(InnerHalfSize, config.doorOffsetAlongWall, 0f);
        }
    }
}
