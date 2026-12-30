using UnityEngine;

namespace ProjectX.UI
{
    // Pixel coordinates from the upper left of the authored window.
    // The native hit region and the transparent preview use this same outline.
    [DisallowMultipleComponent, RequireComponent(typeof(RectTransform))]
    public sealed class DesktopWindowOutline : MonoBehaviour
    {
        [SerializeField] private Vector2Int[] vertices;
        internal Vector2Int[] Vertices => vertices;
        internal Vector2 Size => ((RectTransform)transform).rect.size;
    }
}
