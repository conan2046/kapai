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

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        // Render only the popup chrome into a temporary alpha mask. Using the live
        // uGUI meshes keeps sliced borders, mirrored sprites and atlas UVs intact.
        internal static Texture2D CapturePopup(Transform frame, int width, int height)
        {
            Canvas.ForceUpdateCanvases();
            var canvas = frame.GetComponentInParent<Canvas>().rootCanvas;
            // The editor popup loses its toolbar after its first layout. Work in
            // the centered game viewport, independent of the initial screen aspect.
            var viewport = (RectTransform)frame;
            while (viewport.parent && viewport.parent != canvas.transform)
                viewport = (RectTransform)viewport.parent;
            var design = viewport.rect;
            float scale = Mathf.Min(width / design.width, height / design.height);
            var size = new Vector2(width, height) / scale;
            var bounds = new Rect(design.center - size * .5f, size);
            var previous = RenderTexture.active;
            var target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            var material = new Material(UnityEngine.UI.Graphic.defaultGraphicMaterial);
            GL.PushMatrix();
            try
            {
                RenderTexture.active = target;
                GL.Clear(false, true, Color.clear);
                GL.LoadPixelMatrix(bounds.xMin, bounds.xMax, bounds.yMin, bounds.yMax);
                foreach (var image in frame.GetComponentsInChildren<UnityEngine.UI.Image>())
                {
                    if (!image.enabled || !image.sprite || image.canvasRenderer.cull) continue;
                    // Omit the full-screen input blocker behind the paper.
                    var rect = image.rectTransform.rect;
                    if (rect.width >= design.width && rect.height >= design.height) continue;
                    var mesh = image.canvasRenderer.GetMesh();
                    if (!mesh || mesh.vertexCount == 0) continue;
                    material.mainTexture = image.mainTexture;
                    if (!material.SetPass(0)) continue;
                    // CanvasRenderer exposes CPU geometry. Its internal mesh does not
                    // have a standalone vertex buffer for Graphics.DrawMeshNow.
                    var vertices = mesh.vertices;
                    var uv = mesh.uv;
                    var indices = mesh.triangles;
                    var local = viewport.worldToLocalMatrix * image.transform.localToWorldMatrix;
                    GL.Begin(GL.TRIANGLES);
                    GL.Color(image.color);
                    foreach (int i in indices)
                    {
                        GL.TexCoord2(uv[i].x, uv[i].y);
                        GL.Vertex(local.MultiplyPoint3x4(vertices[i]));
                    }
                    GL.End();
                }
                var mask = new Texture2D(width, height, TextureFormat.RGBA32, false);
                mask.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
                return mask;
            }
            finally
            {
                GL.PopMatrix();
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Destroy(material);
            }
        }
#endif
    }
}
