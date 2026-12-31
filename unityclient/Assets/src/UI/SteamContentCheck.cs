#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using ProjectX.Data;
using UnityEngine;

namespace ProjectX.UI
{
    public static class SteamContentCheck
    {
        // Deserialize the Windows bundles in a disposable Player, never inside the authoring Editor.
        public static void Run()
        {
            var version = UnityEngine.Object.FindObjectsOfType<UnityEngine.UI.Text>()
                .FirstOrDefault(t => t.name == "Versions" && t.text.StartsWith("V" + Application.version, StringComparison.Ordinal));
            if (!version || version.cachedTextGenerator.characterCountVisible < version.text.Length)
                throw new InvalidDataException("Title version label is missing or clipped.");
            Debug.Log($"[ContentCheck] title={version.text} bounds={version.rectTransform.rect.size} size={version.cachedTextGenerator.fontSizeUsedForBestFit}");
            string path = Path.Combine(Application.streamingAssetsPath, PlayerContent.DirectoryName,
                PlayerContent.IndexName);
            var index = JsonUtility.FromJson<PlayerContent.Index>(File.ReadAllText(path));
            int keys = 0, texts = 0, sprites = 0, packed = 0, ui = 0, spine = 0;
            const string prefix = "AssetReferences/";
            foreach (var pack in index.packs)
            {
                if (pack.keys.Length == 0) continue;
                Debug.Log("[ContentCheck] loading " + pack.name);
                foreach (string address in pack.keys)
                {
                    keys++;
                    if (!address.StartsWith(prefix, StringComparison.Ordinal))
                    {
                        var data = PlayerContent.Load<TextAsset>(address);
                        if (!data) throw new InvalidDataException(address);
                        texts++;
                        continue;
                    }

                    string key = address.Substring(prefix.Length);
                    var obj = UnityAssetReference.LoadAsset<UnityEngine.Object>(key);
                    if (!obj) throw new InvalidDataException(address);
                    if (obj is UiPrefabReference view)
                    {
                        if (!view.Prefab) throw new InvalidDataException("Missing prefab " + key);
                        ui++;
                    }
                    if (key.StartsWith("Prefabs/Spine/", StringComparison.Ordinal))
                    {
                        if (!(obj is GameObject go) || !go.GetComponentsInChildren<global::Spine.Unity.SkeletonGraphic>(true)
                            .Any(s => s.skeletonDataAsset && s.skeletonDataAsset.GetSkeletonData(false) != null))
                            throw new InvalidDataException("Missing skeleton " + key);
                        spine++;
                    }
                    var sprite = UnityAssetReference.Load(key, typeof(Sprite)) as Sprite;
                    if (!sprite) continue;
                    if (!sprite.texture) throw new InvalidDataException("Missing sprite texture " + key);
                    sprites++;
                    if (sprite.packed) packed++;
                }
            }
            if (spine == 0 || packed == 0 || ui == 0 || texts == 0) throw new InvalidDataException("Incomplete content test");
            Debug.Log($"[ContentCheck] PASS keys={keys} data={texts} ui={ui} spine={spine} sprites={sprites} packed={packed}");
        }
    }
}
#endif
