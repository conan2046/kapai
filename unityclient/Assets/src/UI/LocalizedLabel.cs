using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // Preserve original strings when pooled labels are reused or cloned.
    [DisallowMultipleComponent]
    public sealed class LocalizedLabel : MonoBehaviour
    {
        [SerializeField, HideInInspector] private string source;
        [SerializeField, HideInInspector] private string rendered;
        [SerializeField, HideInInspector] private bool adjusted;
        [SerializeField, HideInInspector] private int oldMin, oldMax;
        [SerializeField, HideInInspector] private bool oldFit;
        [SerializeField, HideInInspector] private HorizontalWrapMode oldWrap;
        [SerializeField, HideInInspector] private VerticalWrapMode oldOverflow;
        private Text label;
        private bool applying;
        private bool fixedControl;
        private static HashSet<LocalizedLabel> pending = new HashSet<LocalizedLabel>();
        private static HashSet<LocalizedLabel> processing = new HashSet<LocalizedLabel>();

        internal static void Bind(GameObject root)
        {
            if (!Application.isPlaying) return;
            foreach (var text in root.GetComponentsInChildren<Text>(true))
            {
                if (text.TryGetComponent<LocalizedLabel>(out _) || text.name == "RoleName" ||
                    (text.transform.parent?.name == "GuideBg" && text.transform.parent.parent?.name == "StoryGuide") ||
                    (text.name == "Content" && text.transform.parent?.name == "DialogUI") ||
                    (text.name == "Name" && text.transform.parent?.name == "bg_Name" && text.transform.parent.parent?.name == "DialogUI") ||
                    (text.name == "name" && text.transform.parent?.name == "name_bg") ||
                    (text.GetComponentInParent<InputField>(true) is InputField input && input.textComponent == text) ||
                    text.GetComponentInParent<Dropdown>(true) != null) continue;
                text.gameObject.AddComponent<LocalizedLabel>();
            }
        }

        private void OnEnable()
        {
            if (!TryGetComponent(out label)) return;
            fixedControl = UiTextFit.IsControl(label);
            label.RegisterDirtyVerticesCallback(Dirty);
            GameLanguage.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            GameLanguage.Changed -= Refresh;
            pending.Remove(this);
            if (label != null) label.UnregisterDirtyVerticesCallback(Dirty);
        }

        internal static void ResetPending()
        {
            Canvas.preWillRenderCanvases -= Flush;
            pending.Clear();
            processing.Clear();
        }

        private void Dirty()
        {
            if (applying || label == null) return;
            if (fixedControl && (!label.resizeTextForBestFit || label.horizontalOverflow != HorizontalWrapMode.Wrap || label.verticalOverflow != VerticalWrapMode.Truncate))
            {
                QueueUpdate();
                return;
            }
            if (label.text == rendered) return;
            if (GameLanguage.Current == GameLanguage.Simplified && (fixedControl || adjusted) && !UiTextFit.IsPlaque(label)) return;
            QueueUpdate();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (isActiveAndEnabled && label != null && !applying &&
                GameLanguage.Current == GameLanguage.English) QueueUpdate();
        }

        private void OnTransformParentChanged()
        {
            if (!isActiveAndEnabled || label == null) return;
            fixedControl = UiTextFit.IsControl(label);
            QueueUpdate();
        }

        private void QueueUpdate()
        {
            if (pending.Count == 0)
            {
                Canvas.preWillRenderCanvases -= Flush;
                Canvas.preWillRenderCanvases += Flush;
            }
            pending.Add(this);
        }

        private static void Flush()
        {
            Canvas.preWillRenderCanvases -= Flush;
            var batch = processing;
            processing = pending;
            pending = batch;
            foreach (var item in processing)
                if (item != null && item.isActiveAndEnabled) item.Refresh();
            processing.Clear();
        }

        private void Refresh()
        {
            if (label == null || applying) return;
            if (label.GetComponentInParent<InputField>(true) is InputField input && input.textComponent == label) return;
            string value = label.text;
            if (value != rendered || source == null) source = value;
            string translated = GameLanguage.Translate(source);
            if (fixedControl || adjusted || UiTextFit.IsFixedCaption(label,translated))
                translated = UiTextFit.Compact(label, translated, GameLanguage.Current == GameLanguage.English, fixedControl);
            applying = true;
            try
            {
                if (fixedControl)
                {
                    adjusted = false;
                    UiTextFit.FitControl(label);
                }
                bool fit = !fixedControl && UiTextFit.IsFixedCaption(label, translated) &&
                    (!adjusted || oldOverflow == VerticalWrapMode.Truncate || UiTextFit.IsShortCaption(label, translated) || UiTextFit.IsPlaque(label));
                if (adjusted && !fit && !fixedControl)
                {
                    label.resizeTextForBestFit = oldFit;
                    label.horizontalOverflow = oldWrap;
                    label.verticalOverflow = oldOverflow;
                    label.resizeTextMinSize = oldMin;
                    label.resizeTextMaxSize = oldMax;
                    adjusted = false;
                }
                if (fit && !adjusted)
                {
                    oldMin = label.resizeTextMinSize;
                    oldMax = label.resizeTextMaxSize;
                    oldFit = label.resizeTextForBestFit;
                    oldWrap = label.horizontalOverflow;
                    oldOverflow = label.verticalOverflow;
                    adjusted = true;
                }
                if (fit)
                {
                    int max = UiTextFit.CaptionMax(label);
                    if (oldFit && oldMax > 0) max = Mathf.Min(oldMax, max);
                    label.resizeTextMaxSize = max;
                    label.resizeTextMinSize = Mathf.Min(10, max);
                    label.resizeTextForBestFit = true;
                    label.horizontalOverflow = HorizontalWrapMode.Wrap;
                    label.verticalOverflow = VerticalWrapMode.Truncate;
                }
                rendered = translated;
                if (value != rendered) label.text = rendered;
            }
            finally { applying = false; }
        }
    }
}
