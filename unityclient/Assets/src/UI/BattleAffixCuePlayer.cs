using System.Collections.Generic;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // The queue is for presentation only. Fast playback may coalesce hints,
    // but the settlement always uses the unabridged totals from the server.
    internal sealed class BattleAffixCuePlayer : MonoBehaviour
    {
        const string Preference = "ProjectX.Battle.HideAffixCues";
        internal static bool Hidden
        {
            get => PlayerPrefs.GetInt(Preference,0)!=0;
            set { PlayerPrefs.SetInt(Preference,value?1:0); PlayerPrefs.Save(); }
        }

        sealed class Bubble
        {
            public RectTransform Root;
            public CanvasGroup Canvas;
            public Transform Anchor;
            public float Start, Duration;
            public byte Owner, Line;
        }

        readonly List<Bubble> bubbles = new List<Bubble>();
        readonly Queue<BattleAffixCue> pending = new Queue<BattleAffixCue>();
        readonly Dictionary<int,List<BattleAffixCue>> schedule = new Dictionary<int,List<BattleAffixCue>>();
        BattleReport report;
        EquipmentCatalog equipment;
        IUiResourceProvider resources;
        EquipmentAffixIcons icons;
        System.Func<byte,Transform> resolve;
        bool fast;
        int round;

        public void Prepare(BattleReport source, EquipmentCatalog catalog, IUiResourceProvider art,
            System.Func<byte,Transform> anchor)
        {
            ResetPlayback();
            report=source;
            equipment=catalog;
            resources=art;
            icons=GetComponent<EquipmentAffixIcons>();
            resolve=anchor;
            if (source==null || Hidden) return;
            foreach (var cue in source.Cues)
            {
                int key=(cue.Round<<8)|cue.RoundAction;
                if(!schedule.TryGetValue(key,out var list))
                    schedule.Add(key,list=new List<BattleAffixCue>());
                list.Add(cue);
            }
        }

        public void ActionStarted(WorldBattleActionRecord action,int speed)
        {
            if(report==null || schedule.Count==0) return;
            fast=speed>=WorldBattlePlaybackPresenter.MaxPlayerSpeed;
            if(round!=action.Round)
            {
                round=action.Round;
                Enqueue(round<<8);
            }
            Enqueue((round<<8)|action.RoundAction);
        }

        void Enqueue(int key)
        {
            if(!schedule.TryGetValue(key,out var list))return;
            schedule.Remove(key);
            if(!isActiveAndEnabled || Hidden)return;
            foreach(var item in list)
            {
                if(pending.Count>=8)break;
                if(fast && bubbles.Exists(x=>x.Root.gameObject.activeSelf && x.Line==item.Line))continue;
                pending.Enqueue(item);
            }
        }

        static string Amount(ushort id,uint n)
        {
            switch(id)
            {
                case 1: case 9: case 19: case 34: case 62: case 64: case 65: return n>0?"伤害 "+n:"触发";
                case 2: case 5: case 14: case 51: case 52: return "护盾 +"+n;
                case 3: case 10: case 13: case 36: case 54: return "恢复 +"+n;
                case 4: case 24: case 28: case 31: case 45: case 46: case 49: case 53: case 55: case 56: case 57:
                    return "战意 +"+n;
                case 47: return "节省 "+n;
                case 15: case 20: case 61: case 63: return "冷却 -"+n;
                case 30: case 44: return "延长 "+n;
                default:return "生效";
            }
        }

        void Show(BattleAffixCue cue, BattleAffixLine line, Transform anchor)
        {
            string kind=fast?"Fast":"Normal";
            var bubble=bubbles.Find(x=>!x.Root.gameObject.activeSelf && x.Root.name==kind);
            if(bubble==null)
            {
                var copy=Instantiate((RectTransform)transform.Find(kind),transform,false);
                copy.name=kind;
                bubble=new Bubble {Root=copy,Canvas=copy.GetComponent<CanvasGroup>()};
                bubbles.Add(bubble);
            }
            var root=bubble.Root;
            bubble.Anchor=anchor;
            bubble.Owner=line.Owner;
            bubble.Line=cue.Line;
            bubble.Start=Time.unscaledTime;
            bubble.Duration=fast ? .52f:1.08f;
            bubble.Canvas.alpha=1;
            int quality=equipment.AffixQuality(line.Affix);
            LootView.Picture(root.Find("Frame"),icons.Get(line.Affix),quality,resources);
            if(!fast)
            {
                var label=root.Find("Name").GetComponent<Text>();
                label.text=equipment.ResolveLine(line.Affix,line.Tier,0,0).Name;
                label.color=Color.Lerp(ItemQualityVisual.NameColor(quality),Color.white,.39f);
            }
            root.Find("Amount").GetComponent<Text>().text=Amount(line.Affix,cue.Amount);
            root.gameObject.SetActive(true);
            transform.SetAsLastSibling();
        }

        void LateUpdate()
        {
            if(report==null)return;
            int active=0;
            foreach(var item in bubbles)
            {
                if(!item.Root.gameObject.activeSelf)continue;
                float progress=(Time.unscaledTime-item.Start)/item.Duration;
                if(progress>=1 || !item.Anchor || Hidden) item.Root.gameObject.SetActive(false);
                else
                {
                    item.Canvas.alpha=Mathf.Clamp01((1-progress)*4);
                    active++;
                }
            }
            int waits=pending.Count;
            while(waits-->0 && pending.Count>0 && active<(fast?2:3))
            {
                var cue=pending.Dequeue();
                var line=report.Lines[cue.Line];
                Transform anchor=resolve(line.Owner);
                if(!anchor || !anchor.gameObject.activeInHierarchy)continue;
                if(bubbles.Exists(x=>x.Root.gameObject.activeSelf && x.Owner==line.Owner))
                {
                    if(!fast)pending.Enqueue(cue);
                    continue;
                }
                Show(cue,line,anchor);
                ++active;
            }
            for(int i=0;i<bubbles.Count;i++)
            {
                var item=bubbles[i];
                if(!item.Root.gameObject.activeSelf)continue;
                var pos=transform.InverseTransformPoint(item.Anchor.position);
                float half=item.Root.rect.width*.5f;
                var bounds=((RectTransform)transform).rect;
                pos.x=Mathf.Clamp(pos.x,bounds.xMin+half,bounds.xMax-half);
                // The native status label occupies y=15..61 above the HP node.
                // Reserve that space below the cue, including the template's pivot offset.
                const float statusTop = 15f + 46f;
                float lift = 12f * (Time.unscaledTime - item.Start) / item.Duration;
                pos.y = Mathf.Min(bounds.yMax - 30f, pos.y + statusTop + 6f - item.Root.rect.yMin + lift);
                for(int j=0;j<i;j++)
                {
                    var prev=bubbles[j].Root;
                    if(!prev.gameObject.activeSelf)continue;
                    var delta=pos-prev.localPosition;
                    if(Mathf.Abs(delta.x)<half+prev.rect.width*.5f && Mathf.Abs(delta.y)<52)
                        pos.y=prev.localPosition.y+(prev.localPosition.y+82<bounds.yMax?52:-52);
                }
                item.Root.localPosition=new Vector3(pos.x,pos.y,0);
            }
        }

        void OnDisable()
        {
            pending.Clear();
            foreach(var b in bubbles) if(b.Root)b.Root.gameObject.SetActive(false);
        }

        public void ResetPlayback()
        {
            OnDisable();
            schedule.Clear();
            report=null;
            round=0;
        }
    }
}
