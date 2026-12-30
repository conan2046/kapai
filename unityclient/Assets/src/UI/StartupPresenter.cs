using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    public sealed class StartupPresenter : IDisposable
    {
        private readonly StartupViewBindings bindings;
        private readonly GameObject root;
        private readonly Image background;
        private readonly Image tipBackground;
        private readonly Text tip;

        public StartupPresenter(UnityUiView view)
        {
            if (view == null) throw new ArgumentNullException(nameof(view));
            root = view.GameObject;
            bindings = root != null ? root.GetComponent<StartupViewBindings>() : null;
            if (bindings == null || bindings.Background == null || bindings.TipBackground == null
                || bindings.Tip == null || bindings.PreloadSprite == null
                || bindings.TipBackgroundSprite == null)
                throw new InvalidOperationException("Unity StartupLayer has incomplete serialized bindings or sprites.");
            background = bindings.Background;
            tipBackground = bindings.TipBackground;
            tip = bindings.Tip;
        }

        public void ShowSlotPreparation(string detail)
        {
            background.sprite = bindings.PreloadSprite;
            tipBackground.sprite = bindings.TipBackgroundSprite;
            tipBackground.gameObject.SetActive(true);
            tip.text = string.IsNullOrWhiteSpace(detail) ? "正在准备存档…" : detail;
            root.SetActive(true);
        }

        public void Dispose()
        {
            if (root != null) root.SetActive(false);
        }
    }
}
