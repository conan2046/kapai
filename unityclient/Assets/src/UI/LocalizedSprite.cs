using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    [DisallowMultipleComponent, RequireComponent(typeof(Image))]
    public sealed class LocalizedSprite : MonoBehaviour
    {
        [SerializeField] private Sprite englishSprite;
        [SerializeField] private GameObject englishCaption;
        private Image target;

        private void OnEnable()
        {
            target = GetComponent<Image>();
            GameLanguage.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            GameLanguage.Changed -= Refresh;
            if (target != null) target.overrideSprite = null;
            if (englishCaption != null) englishCaption.SetActive(false);
        }

        private void Refresh()
        {
            // Keep the prefab's original sprite for both Chinese variants.
            bool english = GameLanguage.Current == GameLanguage.English;
            target.overrideSprite = english ? englishSprite : null;
            if (englishCaption != null) englishCaption.SetActive(english);
        }
    }
}
