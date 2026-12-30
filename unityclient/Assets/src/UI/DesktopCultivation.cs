#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectX.UI
{
    internal sealed class DesktopCultivation
    {
        sealed class View
        {
            public readonly Button upgrade;
            public readonly GameObject lightning;
            public readonly Text gain;
            public readonly Vector2 origin;
            public readonly DesktopPointer pointer;

            public View(Transform root,EventSystem input,Action request)
            {
                pointer=new DesktopPointer(root,input);
                upgrade=root.Find("Upgrade").GetComponent<Button>();
                upgrade.onClick.AddListener(request.Invoke);
                lightning=root.Find("Lightning").gameObject;
                gain=root.Find("Experience").GetComponent<Text>();
                origin=gain.rectTransform.anchoredPosition;
                foreach(var group in new[]{upgrade.gameObject,lightning})
                foreach(var system in group.GetComponentsInChildren<ParticleSystem>(true))
                {
                    var main=system.main;
                    main.useUnscaledTime=true;
                }
            }
        }

        const float FloatSeconds=2f, StrikeSeconds=1.15f;
        readonly View view;
        string amount;
        float shownAt, nextStrike, stopAt;
        int remaining;
        float interval;
        Action complete;
        public bool Playing => complete!=null;

        public DesktopCultivation(Transform stage,EventSystem input,Action request)
        {
            view=new View(stage.Find("Meditation"),input,request);
        }

        public bool Click(Vector2 position)
        {
            if(!view.upgrade.isActiveAndEnabled || view.pointer.Hit(position)!=view.upgrade)return false;
            view.pointer.Click(view.upgrade);
            return true;
        }

        public void Gain(ulong value)
        {
            amount="+"+value.ToString(CultureInfo.InvariantCulture);
            shownAt=Time.unscaledTime;
        }

        public void Play(int strikes,float spacing,Action finished)
        {
            remaining=Math.Max(1,strikes);
            interval=spacing;
            nextStrike=Time.unscaledTime;
            complete=finished;
        }

        public void Tick(bool visible,bool eligible)
        {
            float now=Time.unscaledTime;
            if(Playing && remaining>0 && now>=nextStrike)
            {
                remaining--;
                nextStrike=now+interval;
                stopAt=now+StrikeSeconds;
                view.lightning.SetActive(false);
            }
            if(Playing && remaining==0 && now>=stopAt)
            {
                var finished=complete;
                complete=null;
                finished();
            }
            if(!visible)return;
            view.lightning.SetActive(Playing && now<stopAt);
            view.upgrade.gameObject.SetActive(eligible && !Playing);
            float elapsed=now-shownAt;
            if(elapsed>=FloatSeconds)amount=null;
            var label=view.gain;
            label.gameObject.SetActive(amount!=null);
            if(amount==null)return;
            if(label.text!=amount)label.text=amount;
            label.rectTransform.anchoredPosition=view.origin+Vector2.up*(elapsed*6f);
            label.canvasRenderer.SetAlpha(1f-Mathf.InverseLerp(1.6f,FloatSeconds,elapsed));
        }
    }
}
#endif
