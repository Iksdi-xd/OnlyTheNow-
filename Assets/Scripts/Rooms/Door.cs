using UnityEngine;

namespace OnlyTheNow
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class Door : MonoBehaviour
    {
        [SerializeField] private Color openColor;

        private SpriteRenderer sprite;

        public bool IsOpen { get; private set; }
        internal Bounds Bounds => sprite.bounds;

        private void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
        }

        internal void AlignToWall(float innerEdge)
        {
            transform.position += Vector3.right * (innerEdge - Bounds.max.x);
        }

        internal bool CanEnter(Vector2 position)
        {
            if (!IsOpen)
                return false;

            Bounds zone = Bounds;
            Vector2 offset = position - (Vector2)zone.center;
            return Mathf.Abs(offset.x) <= zone.extents.x && Mathf.Abs(offset.y) <= zone.extents.y;
        }

        internal void Open()
        {
            IsOpen = true;
            sprite.color = openColor;
        }
    }
}
