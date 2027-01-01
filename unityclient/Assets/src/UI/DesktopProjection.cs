using System;
using System.Collections.Generic;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ProjectX.UI
{
    internal struct DesktopFighter
    {
        public byte Position;
        public bool Enemy, Dead, Target;
        public float Health, Scale, Approach;
        public UnityNativeBattleModelAnimation Model;
        public Sprite Portrait;
        public RectTransform Number;
        public Vector2 HealthOffset;
    }

    internal struct DesktopBattleEffect
    {
        public int Id;
        public string Path;
        public byte Position;
        public bool Flip;
        public Vector2 Offset;
        public float Scale;
    }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    // The prefab owns the composition, the render targets follow its actual scaled size.
    internal sealed class DesktopProjection : IDisposable
    {
        const int Layer = 31;
        readonly RectTransform root;
        readonly Camera camera;
        int width;
        int height;
        public int Width => width;
        internal float ControlRight => battleSettings.anchoredPosition.x+battleSettings.rect.xMax;

        public void FitPanel(RectTransform frame)
        {
            // Crop to the authored frame. Resizing its parent would displace the
            // bottom-anchored frame relative to the centred content and top controls.
            var corners=new Vector3[4];
            frame.GetWorldCorners(corners);
            var bounds=new Bounds(root.InverseTransformPoint(corners[0]),Vector3.zero);
            for(int i=1;i<corners.Length;i++)bounds.Encapsulate(root.InverseTransformPoint(corners[i]));
            width=Mathf.Max(1,Mathf.CeilToInt(bounds.size.x));
            height=Mathf.Max(1,Mathf.CeilToInt(bounds.size.y));
            camera.transform.localPosition=new Vector3(bounds.center.x,bounds.center.y,camera.transform.localPosition.z);
            camera.orthographicSize=height*.5f;
            camera.aspect=width/(float)height;
        }

        public int Height => height;
        public float StandingHeight { get; }
        public float FootCenter => (height+rearHome.y+frontHome.y)*.5f;
        RenderTexture target;
        Texture2D readable;
        readonly List<DesktopFighter> units = new List<DesktopFighter>(18);
        readonly Dictionary<byte,FighterView> models = new Dictionary<byte,FighterView>();
        int lastStage;
        byte lastSex=255;
        RoleSpinePortrait role;
        Image gauge;
        readonly RectTransform taskDock, taskLink;
        Text label;
        float labelUntil;
        readonly RectTransform template, frontRow, strikeRow, effectRow, numberRow;
        readonly List<EffectView> effects=new List<EffectView>();
        sealed class EffectView
        {
            public RectTransform root;
            public UnityNativeBattleEffectPlayer player;
            public int id;
        }
        readonly Vector2 frontHome, rearHome;
        readonly float attackReach;
        UnityNativeWorldStagePlayerAnimation runner;
        int stamp;
        public string Name => root.name;
        public bool Active => root.gameObject.activeSelf;
        public Texture2D Frame => readable;
        public int LiveUnits {get;private set;}

        sealed class FighterView
        {
            public RectTransform root;
            public UnityNativeBattleModelAnimation model;
            public Image portrait,hit;
            public RectTransform number;
            public UnityNativeBattleModelAnimation source;
            public float lastHp=-1,flash;
            public int stamp;
        }

        readonly RectTransform battleSettings;
        public DesktopProjection(Transform layout,int lane)
        {
            root=(RectTransform)layout;
            width=Mathf.RoundToInt(root.sizeDelta.x);
            height=Mathf.RoundToInt(root.sizeDelta.y);
            if(root.Find("StandingLine") is RectTransform line)StandingHeight=line.anchoredPosition.y;
            root.position=new Vector3(20000f+lane*2500f,20000f,0);
            camera=root.GetComponentInChildren<Camera>(true);
            camera.enabled=false;
            camera.orthographic=true;
            camera.orthographicSize=height*.5f;
            camera.aspect=width/(float)height;
            camera.cullingMask=1<<Layer;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=Color.clear;
            camera.allowHDR=false;
            camera.allowMSAA=false;
            camera.useOcclusionCulling=false;
            root.GetComponent<Canvas>().worldCamera=camera;
            role=root.GetComponentInChildren<RoleSpinePortrait>(true);
            gauge=root.Find("Gauge/Fill")?.GetComponent<Image>();
            taskDock=root.Find("MainTask") as RectTransform;
            if(taskDock)taskLink=taskDock.Find("Row/Goal") as RectTransform;
            label=root.Find("Status")?.GetComponent<Text>();
            template=root.Find("Unit") as RectTransform;
            if(template)
            {
                frontRow=(RectTransform)root.Find("FrontRow");
                var rearRow=(RectTransform)root.Find("RearRow");
                strikeRow=(RectTransform)root.Find("StrikeRow");
                effectRow=(RectTransform)root.Find("EffectRow");
                numberRow=(RectTransform)root.Find("NumberRow");
                frontHome=((RectTransform)frontRow.Find("Home")).anchoredPosition;
                rearHome=((RectTransform)rearRow.Find("Home")).anchoredPosition;
                attackReach=((RectTransform)frontRow.Find("Contact")).anchoredPosition.x;
            }
            if(root.name=="BattleControl")battleSettings=(RectTransform)root.Find("Settings");
            root.gameObject.SetActive(false);
        }

        internal static void LayerTree(Transform parent)
        {
            parent.gameObject.layer=Layer;
            for(int i=0;i<parent.childCount;i++) LayerTree(parent.GetChild(i));
        }

        public void Show(bool show)
        {
            if(Active==show)return;
            root.gameObject.SetActive(show);
            if(!show) ReleaseFrame();
            else LayerTree(root);
        }

        public void State(JingJieViewState state,JingJieDefinition step,byte sex,bool quiet)
        {
            if(role==null || step==null)return;
            if(lastStage!=state.CurrentId || lastSex!=sex)
            {
                role.Show(step.Icon,sex);
                var aura=role.GetComponent<RoleCultivationAura>();
                if(aura!=null)aura.Show(step.VisualStage,JingJieRenderBridge.QualityColor(step.Quality));
                LayerTree(role.transform);
                lastStage=state.CurrentId;
                lastSex=sex;
            }
            bool ready=state.NextId!=0 && state.Experience>=state.RequiredExperience;
            if(gauge!=null)
            {
                // Use the same settlement clock as JingJieIncomeView, including when a breakthrough is ready.
                gauge.fillAmount=state.CycleProgress;
                gauge.color=ready?new Color(1f,.75f,.15f):new Color(.2f,.91f,.73f);
            }
            if(quiet)labelUntil=0;
        }

        public void Hint(string message,float seconds)
        {
            if(!label)return;
            if(label.text!=message)label.text=message;
            labelUntil=Time.unscaledTime+seconds;
        }

        FighterView Make(byte pos,RectTransform row)
        {
            var t=Object.Instantiate(template,row,false);
            t.name="Actor"+pos;
            t.gameObject.SetActive(true);
            var v=new FighterView {root=t,model=t.Find("Model").GetComponent<UnityNativeBattleModelAnimation>(),
                portrait=t.Find("Portrait").GetComponent<Image>(),
                hit=t.Find("Impact").GetComponent<Image>()};
            v.model.SetPlayOnEnable(false);
            models.Add(pos,v);
            return v;
        }

        // Layout is in prefab coordinates. Mirroring the anchors keeps the centre gap independent of casualties.
        internal static Vector2 FormationPoint(Vector2 front,Vector2 rear,int rank,float fit,bool enemy)
        {
            // Keep the authored front-line gap independent of the spacing within a team.
            float x=front.x+rank*(rear.x-front.x)*fit;
            return new Vector2(enemy?x:-x,(front.y+rear.y)*.5f);
        }

        internal static Vector2 AttackPoint(Vector2 home,Vector2 target,float reach,float progress)
        {
            // Only the attacker crosses the gap. Approach the near side of the target's actual row.
            target.x+=Mathf.Sign(home.x-target.x)*reach;
            return Vector2.Lerp(home,target,progress);
        }

        // Slide the small transparent window along the monitor. Near either edge the window
        // stops and the formation continues inside it, so no pixels spill onto another screen.
        float TrackParty(DesktopBattleRoute route,DesktopWindow output,RectInt area,float scale)
        {
            output.BattleLeft=null;
            if(route.Party==null)return 0;
            int span=Mathf.RoundToInt(width*scale);
            float center=area.xMin+route.Center(area.width,span*.5f);
            int left=DesktopWindow.SlideX(Mathf.RoundToInt(center-span*.5f),area,span);
            output.BattleLeft=left;
            return (center-left-span*.5f)/scale;
        }

        // The campaign map represents the party with the player's running character.
        // Use the same directional clip as WorldPresenter.PlayStageWalk for the journey.
        void RunToPoint(DesktopBattleRoute route,float offset,float scale)
        {
            if(!runner)
            {
                var go=new GameObject("StageRunner",typeof(RectTransform));
                go.transform.SetParent(frontRow,false);
                var rect=(RectTransform)go.transform;
                rect.sizeDelta=Vector2.zero;
                rect.localScale=template.localScale;
                runner=go.AddComponent<UnityNativeWorldStagePlayerAnimation>();
                if(!runner.Load(route.Female,true,false))
                    throw new InvalidOperationException("副本跑步动画加载失败");
                runner.GetComponent<Animator>().updateMode=AnimatorUpdateMode.UnscaledTime;
                LayerTree(go.transform);
            }
            if(!runner.gameObject.activeSelf)runner.gameObject.SetActive(true);
            var home=FormationPoint(frontHome,rearHome,0,1f,false);
            home.x+=offset;
            if(scale>1f)home.y=FootCenter/scale-height*.5f;
            ((RectTransform)runner.transform).anchoredPosition=home;
        }

        // NumberRoot holds the replay's atlas digits, colour, critical scale and fade.
        // Keep it separate from the model so a lethal hit can finish rising.
        void ProjectNumber(FighterView v,DesktopFighter unit)
        {
            var source=unit.Number;
            bool visible=source && source.gameObject.activeSelf;
            if(!visible)
            {
                if(v.number && v.number.gameObject.activeSelf)v.number.gameObject.SetActive(false);
                return;
            }
            if(!v.number)
            {
                v.number=Object.Instantiate(source,numberRow,false);
                v.number.name="Number"+unit.Position;
            }
            var number=v.number;
            WorldBattlePlaybackPresenter.EnsureBattleNumberCapacity(number,source.childCount);
            if(!number.gameObject.activeSelf)number.gameObject.SetActive(true);
            float size=v.root.localScale.x;
            number.localScale=source.localScale*size;
            number.anchoredPosition=v.root.anchoredPosition+(unit.HealthOffset+source.anchoredPosition)*size;
            for(int i=0;i<number.childCount;i++)
            {
                var glyph=(RectTransform)number.GetChild(i);
                var original=i<source.childCount?(RectTransform)source.GetChild(i):null;
                bool active=original && original.gameObject.activeSelf;
                if(glyph.gameObject.activeSelf!=active)glyph.gameObject.SetActive(active);
                if(!active)continue;
                glyph.gameObject.layer=Layer;
                glyph.anchoredPosition=original.anchoredPosition;
                glyph.sizeDelta=original.sizeDelta;
                var to=glyph.GetComponent<Image>();
                var from=original.GetComponent<Image>();
                to.sprite=from.sprite;
                to.color=from.color;
            }
        }

        void ProjectEffects(WorldBattlePlaybackPresenter playback,Vector2 center)
        {
            var cues=playback?.DesktopEffects;
            int count=cues?.Count??0;
            for(int i=0;i<count;i++)
            {
                var cue=cues[i];
                if(i==effects.Count)
                {
                    var go=new GameObject("Skill"+i,typeof(RectTransform));
                    go.transform.SetParent(effectRow,false);
                    effects.Add(new EffectView{root=(RectTransform)go.transform,
                        player=go.AddComponent<UnityNativeBattleEffectPlayer>()});
                }
                var fx=effects[i];
                var player=fx.player;
                if(!fx.root.gameObject.activeSelf || fx.id!=cue.Id)
                {
                    fx.root.gameObject.SetActive(true);
                    if(player.CurrentAnimationSource!=cue.Path && !player.LoadAnimation(cue.Path))
                    {
                        fx.root.gameObject.SetActive(false);
                        continue;
                    }
                    fx.id=cue.Id;
                    player.SetFlippedX(cue.Flip);
                    player.GetComponent<Animator>().updateMode=AnimatorUpdateMode.UnscaledTime;
                    player.Play();
                    LayerTree(fx.root);
                }
                player.SetSpeedScale(1f/Mathf.Max(1,playback.PlaybackSpeed));
                Vector2 point=models.TryGetValue(cue.Position,out var unit) && unit.stamp==stamp
                    ?unit.root.anchoredPosition:center;
                fx.root.anchoredPosition=point+cue.Offset*template.localScale.x;
                fx.root.localScale=template.localScale*cue.Scale;
            }
            for(int i=count;i<effects.Count;i++)
                if(effects[i].root.gameObject.activeSelf)effects[i].root.gameObject.SetActive(false);
        }

        public void Battle(WorldBattlePlaybackPresenter playback,DesktopBattleRoute route,
            DesktopWindow output,RectInt area,bool quiet,float scale)
        {
            float offset=TrackParty(route,output,area,scale);
            bool running=route.Travelling;
            units.Clear();
            if(running)RunToPoint(route,offset,scale);
            else
            {
                if(runner && runner.gameObject.activeSelf)runner.gameObject.SetActive(false);
                playback=playback??route.Party;
                playback?.CollectDesktopUnits(units);
            }
            // Protocol slots 1..9 and 10..18 run from the front out on each side.
            // Summon insertion order must not decide who stands closest to the centre.
            units.Sort((a,b)=>a.Position.CompareTo(b.Position));
            stamp++;
            // Retain fallen slots. Only overflow (summons beyond five) needs tighter spacing.
            int enemies=0,targetRank=-1;
            bool targetEnemy=false;
            for(int i=0;i<units.Count;i++)
            {
                var unit=units[i];
                if(unit.Target)
                {
                    targetRank=unit.Enemy?enemies:i-enemies;
                    targetEnemy=unit.Enemy;
                }
                if(unit.Enemy)enemies++;
            }
            int allies=running?1:units.Count-enemies;
            float allyFit=4f/Mathf.Max(4,allies-1);
            float enemyFit=4f/Mathf.Max(4,enemies-1);
            var target=targetRank<0?Vector2.zero:FormationPoint(frontHome,rearHome,targetRank,
                targetEnemy?enemyFit:allyFit,targetEnemy);
            int allyRank=0,enemyRank=0;
            LiveUnits=running?1:0;
            foreach(var u in units)
            {
                int rank=u.Enemy?enemyRank++:allyRank++;
                if(!u.Dead)LiveUnits++;
                bool lunging=u.Approach>0f && targetRank>=0 && u.Enemy!=targetEnemy;
                // A dedicated overlay keeps the attacker above the whole formation, even on the first frame.
                RectTransform row=lunging?strikeRow:frontRow;
                if(!models.TryGetValue(u.Position,out var v))v=Make(u.Position,row);
                if(v.root.parent!=row)v.root.SetParent(row,false);
                v.stamp=stamp;
                if(v.root.gameObject.activeSelf==u.Dead)v.root.gameObject.SetActive(!u.Dead);
                float fit=u.Enemy?enemyFit:allyFit;
                var home=FormationPoint(frontHome,rearHome,rank,fit,u.Enemy);
                var at=lunging?AttackPoint(home,target,attackReach,u.Approach):home;
                at.x+=offset;
                // At high zoom enlarge the models, not the depth of the fixed grass strip.
                if(scale>1)at.y=(at.y+height*.5f)/scale-height*.5f;
                v.root.anchoredPosition=at;
                v.root.localScale=template.localScale*fit;
                ProjectNumber(v,u);
                if(u.Dead)continue;
                if(v.source!=u.Model)v.flash=0;
                else if(v.lastHp>=0 && u.Health<v.lastHp)v.flash=Time.unscaledTime+.18f;
                v.lastHp=u.Health;
                v.hit.enabled=!quiet && Time.unscaledTime<v.flash;
                bool loaded=false;
                if(u.Model && !string.IsNullOrEmpty(u.Model.CurrentAnimationSource))
                {
                    var m=v.model;
                    // The side-on strip mirrors the same front-facing clip for both teams.
                    const int profile=0;
                    bool change=v.source!=u.Model || m.CurrentAction!=profile ||
                        !m.MatchesAnimation(u.Model.CurrentAnimationSource);
                    if(change)
                    {
                        m.gameObject.SetActive(true);
                        loaded=m.LoadAnimation(u.Model.CurrentAnimationSource,profile);
                        if(loaded)
                        {
                            m.SetFlippedX(u.Enemy);
                            m.SetVisualScale(u.Scale);
                            m.Play(profile);
                            LayerTree(m.transform);
                        }
                    }
                    else loaded=m.IsLoaded;
                    if(loaded)m.SetSpeedScale(1f/Mathf.Max(1,playback.PlaybackSpeed));
                    m.SetColor(v.hit.enabled?new Color(1,.48f,.41f):Color.white);
                }
                v.source=u.Model;
                if(v.model.gameObject.activeSelf!=loaded)v.model.gameObject.SetActive(loaded);
                v.portrait.enabled=!loaded && u.Portrait!=null;
                if(v.portrait.enabled)
                {
                    v.portrait.sprite=u.Portrait;
                    v.portrait.rectTransform.localScale=new Vector3(u.Enemy?-1f:1f,1f,1f);
                }
            }
            foreach(var v in models.Values)
            {
                if(v.stamp==stamp)continue;
                v.root.gameObject.SetActive(false);
                if(v.number)v.number.gameObject.SetActive(false);
            }
            ProjectEffects(running?null:playback,new Vector2(offset,FootCenter/Mathf.Max(1,scale)-height*.5f));
        }

        public void DrawGround(DesktopWindow output,RectInt work,byte opacity)
        {
            output.Dock(work,0);
            if(width!=work.width)
            {
                width=work.width;
                root.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,width);
                camera.aspect=width/(float)height;
            }
            Canvas.ForceUpdateCanvases();
            Draw(output,1,opacity);
        }

        public void AttachEntries(RectTransform entries)
        {
            entries.SetParent(root,false);
            LayerTree(entries);
        }

        public void Draw(DesktopWindow output,float scale,byte opacity,RectTransform entries=null,RectTransform story=null)
        {
            int w=Mathf.RoundToInt(width*scale),h=Mathf.RoundToInt(height*scale);
            // Keep the authored font readable when the character is scaled down. Reserve
            // the same width while a page is open so the avatar does not jump on close.
            if(taskDock && !story)
            {
                float gap=gauge.rectTransform.parent is RectTransform bar
                    ? bar.anchoredPosition.y+bar.rect.yMin-taskDock.anchoredPosition.y : 0;
                float fit=Mathf.Min(gap,height*.5f+taskDock.anchoredPosition.y);
                float zoom=Mathf.Clamp(1f/scale,1f,Mathf.Max(1f,fit*2f/taskDock.rect.height));
                taskDock.localScale=Vector3.one*zoom;
                w=Mathf.Max(w,Mathf.CeilToInt(taskDock.rect.width*zoom*scale));
            }
            // Extend to the left of the avatar. Keep small desktop text readable at low role zoom.
            int extra=0;
            if(story)
            {
                var uiScale=Mathf.Min(1f,(output.WorkArea().width-w-8)/story.rect.width);
                story.localScale=Vector3.one*(uiScale/scale);
                extra=Mathf.CeilToInt(story.rect.width*uiScale);
                w+=extra;
                h=Mathf.Max(h,Mathf.CeilToInt((height*.5f+story.anchoredPosition.y)*scale+story.rect.height*uiScale*.5f));
            }
            // Expand only the camera crop. Keep the character at the same scale and baseline.
            if(entries)
            {
                float menuScale=Mathf.Max(.75f,scale);
                entries.localScale=Vector3.one*(menuScale/scale);
                w=Mathf.Max(w,Mathf.CeilToInt(entries.rect.width*menuScale));
                h=Mathf.Max(h,Mathf.CeilToInt(entries.rect.height*menuScale));
            }
            if(!target || target.width!=w || target.height!=h)
            {
                ReleaseFrame();
                if(role)
                {
                    float span=entries||story?h/scale:height;
                    var pos=camera.transform.localPosition;
                    pos.x=-extra*.5f/scale;
                    pos.y=(span-height)*.5f;
                    camera.transform.localPosition=pos;
                    camera.orthographicSize=span*.5f;
                    camera.aspect=w/(float)h;
                }
                target=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
                target.name="Desktop."+Name;
                target.Create();
                camera.targetTexture=target;
                readable=new Texture2D(w,h,TextureFormat.RGBA32,false);
                readable.name=target.name+".Readback";
            }
            if(label)label.enabled=!entries && !story && Time.unscaledTime<labelUntil;
            var previous=RenderTexture.active;
            try
            {
                camera.Render();
                RenderTexture.active=target;
                readable.ReadPixels(new Rect(0,0,w,h),0,0,false);
            }
            finally {RenderTexture.active=previous;}
            RectInt hit=default;
            // Reuse the layered window's hit area so gaps between letters still receive clicks.
            var control=battleSettings?battleSettings:taskLink;
            if(control && control.gameObject.activeInHierarchy)
            {
                var a=RectTransformUtility.WorldToScreenPoint(camera,control.TransformPoint(control.rect.min));
                var b=RectTransformUtility.WorldToScreenPoint(camera,control.TransformPoint(control.rect.max));
                hit.SetMinMax(Vector2Int.FloorToInt(a),Vector2Int.CeilToInt(b));
            }
            output.Present(readable,opacity,entries!=null,extra,hit);
        }

        void ReleaseFrame()
        {
            if(camera)camera.targetTexture=null;
            if(target){target.Release();Object.Destroy(target);target=null;}
            if(readable){Object.Destroy(readable);readable=null;}
        }
        public void Dispose()=>ReleaseFrame();
    }
#endif
}
