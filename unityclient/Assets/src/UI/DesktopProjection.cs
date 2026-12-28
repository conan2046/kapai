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
    }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    // The prefab owns the composition, the render targets follow its actual scaled size.
    internal sealed class DesktopProjection : IDisposable
    {
        const int Layer = 31;
        readonly RectTransform root;
        readonly Camera camera;
        readonly int width,height;
        RenderTexture target;
        Texture2D readable;
        readonly List<DesktopFighter> units = new List<DesktopFighter>(18);
        readonly Dictionary<byte,FighterView> models = new Dictionary<byte,FighterView>();
        int lastStage;
        byte lastSex=255;
        RoleSpinePortrait role;
        Image gauge;
        Text label;
        float labelUntil;
        readonly RectTransform template, frontRow, rearRow, strikeRow;
        readonly Vector2 frontHome, rearHome;
        readonly float attackReach;
        int stamp;
        int allyPicture=-1, currentScene=-1;
        UnityNativeBattleModelAnimation ally;
        RectTransform[] clouds, flakes;
        Vector2[] cloudOrigin, flakeOrigin;
        GameObject snow;
        RectTransform treasure;
        float treasureUntil;
        public string Name => root.name;
        public bool Active => root.gameObject.activeSelf;
        public Texture2D Frame => readable;
        public int LiveUnits {get;private set;}

        sealed class FighterView
        {
            public RectTransform root;
            public UnityNativeBattleModelAnimation model;
            public Image portrait,hit;
            public UnityNativeBattleModelAnimation source;
            public float lastHp=-1,flash;
            public int stamp;
        }

        public DesktopProjection(Transform layout,int lane)
        {
            root=(RectTransform)layout;
            width=Mathf.RoundToInt(root.sizeDelta.x);
            height=Mathf.RoundToInt(root.sizeDelta.y);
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
            label=root.Find("Status")?.GetComponent<Text>();
            template=root.Find("Unit") as RectTransform;
            if(template)
            {
                frontRow=(RectTransform)root.Find("FrontRow");
                rearRow=(RectTransform)root.Find("RearRow");
                strikeRow=(RectTransform)root.Find("StrikeRow");
                frontHome=((RectTransform)frontRow.Find("Home")).anchoredPosition;
                rearHome=((RectTransform)rearRow.Find("Home")).anchoredPosition;
                attackReach=((RectTransform)frontRow.Find("Contact")).anchoredPosition.x;
            }
            treasure=root.Find("Treasure") as RectTransform;
            ally=root.Find("Companion/Model")?.GetComponent<UnityNativeBattleModelAnimation>();
            var mist=root.Find("Clouds");
            if(mist!=null)
            {
                clouds=new RectTransform[mist.childCount];
                cloudOrigin=new Vector2[clouds.Length];
                for(int i=0;i<clouds.Length;i++)
                {
                    clouds[i]=(RectTransform)mist.GetChild(i);
                    cloudOrigin[i]=clouds[i].anchoredPosition;
                }
                snow=root.Find("Snow").gameObject;
                flakes=new RectTransform[snow.transform.childCount];
                flakeOrigin=new Vector2[flakes.Length];
                for(int i=0;i<flakes.Length;i++)
                {
                    flakes[i]=(RectTransform)snow.transform.GetChild(i);
                    flakeOrigin[i]=flakes[i].anchoredPosition;
                }
            }
            root.gameObject.SetActive(false);
        }

        static void LayerTree(Transform parent)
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
                gauge.fillAmount=state.NextId==0?1f:Mathf.Clamp01((float)(state.Experience/(double)Math.Max(1UL,state.RequiredExperience)));
                gauge.color=ready?new Color(1f,.75f,.15f):new Color(.2f,.91f,.73f);
            }
            if(!quiet && ready) Hint(step.IsBreakthrough?"可渡劫":"可突破",.5f);
            if(quiet)labelUntil=0;
        }

        public void Home(GardenEnvelope garden, AlchemyEnvelope alchemy,bool herbs,bool pills)
        {
            int k=0;
            if(garden?.Plots!=null)
            {
                foreach(var p in garden.Plots)
                {
                    if(p==null || !p.Unlocked || p.CropId<=0)continue;
                    var slot=root.Find("Plot"+k);
                    slot.gameObject.SetActive(true);
                    for(int j=0;j<slot.childCount;j++)
                    {
                        var t=slot.GetChild(j);
                        bool visible=t.name==p.CropId+"_"+Mathf.Clamp(p.Stage,1,3);
                        if(t.gameObject.activeSelf!=visible)t.gameObject.SetActive(visible);
                    }
                    if(++k==2)break;
                }
            }
            for(;k<2;k++)root.Find("Plot"+k).gameObject.SetActive(false);
            root.Find("HerbsReady").gameObject.SetActive(herbs);
            root.Find("PillsReady").gameObject.SetActive(pills);
            var furnace=root.Find("Furnace").GetComponent<Image>();
            furnace.color=alchemy?.Recipe>0 ? Color.white : new Color(.78f,.81f,.92f);
        }

        public void Decorate(int scene, int weather, int companion)
        {
            if(currentScene!=scene)
            {
                currentScene=scene;
                root.Find("Palace").gameObject.SetActive(scene==0);
                root.Find("Gate").gameObject.SetActive(scene==1);
            }
            if(ally && allyPicture!=companion)
            {
                allyPicture=companion;
                ally.gameObject.SetActive(companion>0);
                if(companion>0)
                {
                    if(ally.LoadAnimation("Monster/btm"+companion+"_zd",1))
                    {
                        ally.SetFlippedX(true);
                        ally.Play(1,true);
                        LayerTree(ally.transform);
                    }
                    else ally.gameObject.SetActive(false);
                }
            }
            if(clouds==null)return;
            float time=Time.unscaledTime;
            for(int i=0;i<clouds.Length;i++)
            {
                var rect=clouds[i];
                if(rect.gameObject.activeSelf!=(weather>0))rect.gameObject.SetActive(weather>0);
                if(weather>0)rect.anchoredPosition=cloudOrigin[i]+new Vector2(18*Mathf.Sin(time*.24f+3*i),4*Mathf.Cos(time*.55f+i));
            }
            if(snow.activeSelf!=(weather==2))snow.SetActive(weather==2);
            if(weather!=2)return;
            for(int i=0;i<flakes.Length;i++)
            {
                var p=flakeOrigin[i];
                flakes[i].anchoredPosition=new Vector2(p.x+Mathf.Sin(time*.71f+i)*12,147-Mathf.Repeat(p.y+time*(15+i%6),290));
            }
        }

        public void Treasure()
        {
            treasureUntil=Time.unscaledTime+2.5f;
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
            float x=front.x+rank*(rear.x-front.x)*fit;
            return new Vector2(enemy?-x:x,(rank&1)!=0?rear.y:front.y);
        }

        internal static Vector2 AttackPoint(Vector2 home,Vector2 target,float reach,float progress)
        {
            // Only the attacker crosses the gap. Approach the near side of the target's actual row.
            target.x+=Mathf.Sign(home.x-target.x)*reach;
            return Vector2.Lerp(home,target,progress);
        }

        public void Battle(WorldBattlePlaybackPresenter playback,bool quiet)
        {
            units.Clear();
            playback?.CollectDesktopUnits(units);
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
            float leftFit=4f/Mathf.Max(4,enemies-1);
            float rightFit=4f/Mathf.Max(4,units.Count-enemies-1);
            var target=targetRank<0?Vector2.zero:FormationPoint(frontHome,rearHome,targetRank,
                targetEnemy?leftFit:rightFit,targetEnemy);
            int left=0,right=0;
            LiveUnits=0;
            foreach(var u in units)
            {
                int rank=u.Enemy?left++:right++;
                if(u.Dead)continue;
                LiveUnits++;
                bool rear=(rank&1)!=0;
                bool lunging=u.Approach>0f && targetRank>=0 && u.Enemy!=targetEnemy;
                // A dedicated overlay keeps the attacker above the whole formation, even on the first frame.
                RectTransform row=lunging?strikeRow:(rear?rearRow:frontRow);
                if(!models.TryGetValue(u.Position,out var v))v=Make(u.Position,row);
                if(v.root.parent!=row)v.root.SetParent(row,false);
                v.stamp=stamp;
                if(!v.root.gameObject.activeSelf)v.root.gameObject.SetActive(true);
                float fit=u.Enemy?leftFit:rightFit;
                var home=FormationPoint(frontHome,rearHome,rank,fit,u.Enemy);
                v.root.anchoredPosition=lunging?AttackPoint(home,target,attackReach,u.Approach):home;
                v.root.localScale=template.localScale*fit;
                if(v.lastHp>=0 && u.Health<v.lastHp && v.source==u.Model)v.flash=Time.unscaledTime+.18f;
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
                            m.SetFlippedX(!u.Enemy);
                            m.SetVisualScale(Mathf.Clamp(u.Scale,.7f,1.25f)*.78f);
                            m.SetSpeedScale(1f/Mathf.Max(1,playback.PlaybackSpeed));
                            m.Play(profile);
                            LayerTree(m.transform);
                        }
                    }
                    else loaded=m.IsLoaded;
                    m.SetColor(v.hit.enabled?new Color(1,.48f,.41f):Color.white);
                }
                v.source=u.Model;
                if(v.model.gameObject.activeSelf!=loaded)v.model.gameObject.SetActive(loaded);
                v.portrait.enabled=!loaded && u.Portrait!=null;
                if(v.portrait.enabled)v.portrait.sprite=u.Portrait;
            }
            foreach(var pair in models)if(pair.Value.stamp!=stamp)pair.Value.root.gameObject.SetActive(false);
            if(treasure)
            {
                bool visible=!quiet&&Time.unscaledTime<treasureUntil;
                if(treasure.gameObject.activeSelf!=visible)treasure.gameObject.SetActive(visible);
                if(visible)treasure.localScale=Vector3.one*(1f+.08f*Mathf.Sin(9f*Time.unscaledTime));
            }
        }

        public void Draw(DesktopWindow output,float scale,byte opacity)
        {
            int w=Mathf.RoundToInt(width*scale),h=Mathf.RoundToInt(height*scale);
            if(!target || target.width!=w || target.height!=h)
            {
                ReleaseFrame();
                target=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
                target.name="Desktop."+Name;
                target.Create();
                camera.targetTexture=target;
                readable=new Texture2D(w,h,TextureFormat.RGBA32,false);
                readable.name=target.name+".Readback";
            }
            if(label)label.enabled=Time.unscaledTime<labelUntil;
            var previous=RenderTexture.active;
            try
            {
                camera.Render();
                RenderTexture.active=target;
                readable.ReadPixels(new Rect(0,0,w,h),0,0,false);
            }
            finally {RenderTexture.active=previous;}
            output.Present(readable,opacity);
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
