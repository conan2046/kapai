#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // Desktop windows supply client pixels while the game's normal input module is suspended.
    internal sealed class DesktopPointer
    {
        readonly GraphicRaycaster raycaster;
        readonly PointerEventData pointer;
        readonly List<RaycastResult> hits=new List<RaycastResult>();

        public DesktopPointer(Transform root,EventSystem input)
        {
            raycaster=root.GetComponent<GraphicRaycaster>();
            pointer=new PointerEventData(input);
        }

        public Button Hit(Vector2 pos) => HitControl(pos) as Button;

        GameObject HitObject(Vector2 pos)
        {
            pointer.position=pos;
            hits.Clear();
            raycaster.Raycast(pointer,hits);
            return hits.Count==0?null:hits[0].gameObject;
        }

        // A hyperlink has no Selectable. Deliver the native window's tap to its actual raycast hit.
        public bool ClickLink(Vector2 pos, GameObject link)
        {
            if(!link.activeInHierarchy || HitObject(pos)!=link)return false;
            pointer.button=PointerEventData.InputButton.Left;
            return ExecuteEvents.Execute(link,pointer,ExecuteEvents.pointerClickHandler);
        }

        public Selectable HitControl(Vector2 pos)
        {
            var hit=HitObject(pos);
            if(!hit)return null;
            var b=hit.GetComponentInParent<Selectable>();
            return b && b.IsInteractable()?b:null;
        }

        public void Hover(Button previous,Button next)
        {
            if(previous)ExecuteEvents.Execute(previous.gameObject,pointer,ExecuteEvents.pointerExitHandler);
            if(next)ExecuteEvents.Execute(next.gameObject,pointer,ExecuteEvents.pointerEnterHandler);
        }

        public void Click(Selectable b)
        {
            pointer.button=PointerEventData.InputButton.Left;
            ExecuteEvents.Execute(b.gameObject,pointer,ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(b.gameObject,pointer,ExecuteEvents.pointerUpHandler);
            ExecuteEvents.Execute(b.gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }
    }
}
#endif
