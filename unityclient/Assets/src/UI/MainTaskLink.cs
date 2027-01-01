using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // Handle link clicks only. Dragging or scrolling a name still belongs to the parent ScrollRect.
    public sealed class MainTaskLink : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        Text label;
        Image underline;
        Color normal;
        Action navigate;

        public void Bind(Text text, Action open)
        {
            label = text;
            underline = text.transform.Find("Underline").GetComponent<Image>();
            normal = text.color;
            navigate = open;
        }

        void Restore()
        {
            if (label && underline) label.color = underline.color = normal;
        }

        void OnDisable() => Restore();
        public void OnPointerEnter(PointerEventData data) => label.color = underline.color = Color.white;
        public void OnPointerExit(PointerEventData data) => Restore();
        public void OnPointerClick(PointerEventData data)
        {
            if (data.button != PointerEventData.InputButton.Left || data.dragging) return;
            Restore();
            navigate?.Invoke();
        }
    }
}
