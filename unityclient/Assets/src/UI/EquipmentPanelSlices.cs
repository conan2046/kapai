using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // Wider dialogs share the original sprite with shorter popups. Protect the entire
    // corner motif without changing the shared importer or duplicating the sprite.
    [RequireComponent(typeof(Image))]
    public sealed class EquipmentPanelSlices : BaseMeshEffect
    {
        [SerializeField] private Vector4 border;
        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!IsActive()) return;
            var image = (Image)graphic;
            var sprite = image.overrideSprite;
            if (!sprite || sprite.packed && sprite.packingRotation != SpritePackingRotation.None) return;
            Rect r = image.GetPixelAdjustedRect();
            if (r.width < border.x + border.z || r.height < border.y + border.w) return;
            Vector4 uv = UnityEngine.Sprites.DataUtility.GetOuterUV(sprite);
            float du = (uv.z - uv.x) / sprite.rect.width;
            float dv = (uv.w - uv.y) / sprite.rect.height;
            mesh.Clear();
            for (int y = 0; y < 4; ++y)
                for (int x = 0; x < 4; ++x)
                {
                    float dx = x == 1 ? border.x : x == 2 ? -border.z : 0;
                    float dy = y == 1 ? border.y : y == 2 ? -border.w : 0;
                    mesh.AddVert(new Vector3((x < 2 ? r.xMin : r.xMax) + dx, (y < 2 ? r.yMin : r.yMax) + dy),
                        image.color, new Vector2((x < 2 ? uv.x : uv.z) + dx * du, (y < 2 ? uv.y : uv.w) + dy * dv));
                    if (x == 0 || y == 0) continue;
                    int i = 4*y+x;
                    mesh.AddTriangle(i-5, i-1, i);
                    mesh.AddTriangle(i, i-4, i-5);
                }
        }
    }
}
