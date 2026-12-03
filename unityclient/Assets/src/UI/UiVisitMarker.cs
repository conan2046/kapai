using System;
using UnityEngine;

namespace ProjectX.UI
{
    // Runtime-only marker; it does not change prefab routing or serialized assets.
    public sealed class UiVisitMarker : MonoBehaviour
    {
        public static event Action<UiVisitMarker> Activated;
        public string Key { get; private set; }
        public bool ExplicitlyShown { get; private set; }

        public void Initialize(string key)
        {
            Key = key;
        }

        public void SetShown(bool shown)
        {
            ExplicitlyShown = shown;
            if (shown && isActiveAndEnabled && gameObject.scene.IsValid()) Activated?.Invoke(this);
        }

        private void OnEnable()
        {
            if (ExplicitlyShown && !string.IsNullOrEmpty(Key) && gameObject.scene.IsValid()) Activated?.Invoke(this);
        }
    }
}
