using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    public static class ItemQualityVisual
    {
        public static Color NameColor(int quality)
        {
            switch (quality)
            {
                case 2: return new Color32(36, 155, 48, 255);
                case 3: return new Color32(35, 98, 174, 255);
                case 4: return new Color32(135, 32, 151, 255);
                case 5: return new Color32(203, 91, 27, 255);
                case 6: return new Color32(190, 35, 35, 255);
                case 7: return new Color32(177, 117, 9, 255);
                default: return new Color32(132, 83, 61, 255);
            }
        }

        public static Sprite LoadRewardIcon(IUiResourceProvider resources, ProjectX.Data.RewardRecord reward) =>
            !string.IsNullOrEmpty(reward.FaBaoPicture)
                ? resources.LoadFaBaoIcon(reward.FaBaoPicture, out _)
                : resources.LoadItemIcon(reward.Picture);

        public static Sprite LoadTaskRewardIcon(IUiResourceProvider resources, ProjectX.Data.TaskRewardDefinition reward) =>
            reward.isFaBao
                ? resources.LoadFaBaoIcon(reward.pictureName, out _)
                : resources.LoadItemIcon(reward.picture, out _);

        public static void ApplyFrame(Image frame, int quality, IUiResourceProvider resources)
        {
            if (frame == null || resources == null) return;
            frame.sprite = resources.LoadFirst(
                $"Art/Hero/common_quality_{Mathf.Clamp(quality, 1, 7):00}");
            frame.enabled = frame.sprite != null;
            frame.preserveAspect = true;
            frame.color = Color.white;
            frame.raycastTarget = false;
        }

        public static Image EnsureIcon(Transform frame, string name = "Icon")
        {
            if (frame == null) return null;
            Transform existing = frame.Find(name);
            Image image = existing?.GetComponent<Image>();
            if (image != null) return image;

            var iconObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = iconObject.GetComponent<RectTransform>();
            rect.SetParent(frame, false);
            rect.anchorMin = new Vector2(0.08f, 0.08f);
            rect.anchorMax = new Vector2(0.92f, 0.92f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
            image = iconObject.GetComponent<Image>();
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }
    }
}
