using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using ProjectX.Core;
using ProjectX.Data;
using ProjectX.Foundation;
using ProjectX.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
namespace ProjectX.Editor
{
    public static class StoryConfigurationChecks
    {
        static void Check(bool value,string text){if(!value)throw new InvalidOperationException("Story: "+text);}
        public static string CheckDialoguePortraits()
        {
            ResourceLoader.Configure(new UnityResourceLoader());
            CheckDialogueBindings(ResourceLoader.Load<GameObject>("UI/StoryDialog"));
            foreach (var visual in RoleVisualCatalog.Current.Items)
            {
                for (byte sex = 0; sex < 2; ++sex)
                {
                    string key = RoleSpinePortrait.ResolvePrefabName(visual.Template, sex);
                    var role = UnityAssetReference.LoadAsset<GameObject>("Prefabs/Spine/UI/Role/" + key);
                    Check(role != null && role.GetComponent<Spine.Unity.SkeletonGraphic>() != null, key);
                }
            }
            return $"PASS: dialogue bindings and {RoleVisualCatalog.Current.Items.Count * 2} player portraits.";
        }

        private static void CheckDialogueBindings(GameObject dialog)
        {
            Check(dialog != null, "registered dialogue prefab");
            Check(dialog.transform.Find("DialogUI").GetComponent<Button>()!=null,"dialogue click area");
            Check(dialog.transform.Find("DialogUI/SpineAnchor")?.GetComponent<RoleSpinePortrait>()!=null,"player meditation portrait");
            Check(dialog.transform.Find("DialogUI/NPC")?.GetComponent<Image>()!=null,"hero portrait");
            Check(dialog.transform.Find("DialogUI/Image_1/btn_Skip").GetComponent<Button>()!=null,"skip binding");
            Check(dialog.transform.Find("DialogUI/Content").GetComponent<Text>()!=null,"dialogue body binding");
        }

        public static string Run()
        {
            ResourceLoader.Configure(new UnityResourceLoader());
            var events=new GlobalEventCatalog();
            var rows=JArray.Parse(ResourceLoader.Load<TextAsset>("ProjectXData/Configs/story_event").text).Cast<JObject>().ToArray();
            var dialogs=JArray.Parse(ResourceLoader.Load<TextAsset>("ProjectXData/Configs/story_dialog").text).Cast<JObject>().ToArray();
            Check(rows.Length==16&&dialogs.Length==3,"formal opening rows");
            var steps=rows.ToDictionary(r=>r.Value<int>("id"));
            Check(steps[15].Value<int>("pre_id")==5&&steps[6].Value<int>("pre_id")==15&&steps[15].Value<int>("force_click")==1&&steps[15].Value<string>("target_node")=="OneLevelLayer/Panel_12/Title/CloseBtn","realm return requires explicit click");
            Check(steps[6].Value<int>("force_click")==1&&steps[13].Value<int>("force_click")==1,"world entry and challenge require explicit click");
            Check(steps[17].Value<int>("pre_id")==2&&steps[3].Value<int>("pre_id")==17&&steps[17].Value<int>("force_click")==1,"realm breakthrough requires click");
            Check(steps[16].Value<int>("pre_id")==9&&steps[10].Value<int>("pre_id")==16&&steps[10].Value<int>("force_click")==1,"hero entry and equipment require clicks");
            foreach(var s in rows){events.Get(s.Value<int>("trigger_event_id"));events.Get(s.Value<int>("complete_event_id"));Check(s.Value<int>("once")==1,"one-time state");}
            var opening=rows.Single(s=>s.Value<int>("pre_id")==0);
            Check(events.Get(opening.Value<int>("trigger_event_id")).Type==1002,"main interface trigger");
            var partner=rows.Single(s=>events.Get(s.Value<int>("trigger_event_id")).Type==30);
            Check(events.Get(partner.Value<int>("trigger_event_id")).Target==2&&partner.Value<int>("dialogid")>0,"first small realm breakthrough");
            var heroReward=rows.Single(s=>s.Value<int>("pre_id")==partner.Value<int>("id"));
            Check(heroReward.Value<int>("action_type")==3&&heroReward.Value<int>("trigger_event_id")==partner.Value<int>("complete_event_id"),"hero grant follows completed partner dialogue");
            var challenge=rows.Single(s=>s.Value<int>("action_type")==7);
            var entry=steps[challenge.Value<int>("pre_id")];
            Check(events.Get(entry.Value<int>("complete_event_id")).Type==1011,"chapter entry records a first UI visit");
            Check(events.Get(challenge.Value<int>("complete_event_id")).Type==1010&&challenge.Value<string>("parent_node")=="DadituuiLayer/bg/Button_1","challenge follows first visit");
            var bossWait=rows.Single(s=>s.Value<int>("pre_id")==challenge.Value<int>("id"));
            Check(bossWait.Value<int>("action_type")==8&&events.Get(bossWait.Value<int>("complete_event_id")).Type==40,"reward waits for the boss");
            var equip=rows.Single(s=>s.Value<int>("action_type")==6);
            Check(equip.Value<int>("param1")==57&&equip.Value<int>("param2")==1,"hero and weapon slot");
            var second=rows.Single(s=>s.Value<int>("pre_id")==equip.Value<int>("id"));
            Check(second.Value<int>("action_type")==2&&second.Value<int>("action_id")==1002,"second chapter follows actual equip");
            foreach(var d in dialogs){Check(!string.IsNullOrWhiteSpace(d.Value<string>("dialog"))&&d.Value<int>("enabled")==1,"dialogue enabled");if(d.Value<int>("actor_type")==3){Check(HeroCatalog.TryGet(d.Value<int>("actor_id"),out var h),"portrait actor");using(var r=new ResourceService()){var sprite=r.LoadHeroBodyPortrait(h.Picture,out bool missing);Check(sprite!=null&&!missing,"portrait asset");}}}
            var dialog=ResourceLoader.Load<GameObject>("UI/StoryDialog");
            var guide=ResourceLoader.Load<GameObject>("UI/StoryGuide");
            Check(dialog!=null&&guide!=null,"registered native prefab references");
            CheckDialogueBindings(dialog);
            Check(guide.transform.Find("GuideBg").GetComponent<Button>()!=null,"guide entry button");
            Check(guide.transform.Find("SelectImage")?.GetComponent<RectTransform>()!=null,"guide effect node");
            foreach(var name in new[]{"Image_1","Text_1","Image_2","Text_2"})Check(guide.transform.Find("GuideBg/"+name)!=null,"guide side binding "+name);
            foreach(var row in rows){Check(row.Value<int>("select_visible")==0||row.Value<int>("select_visible")==1,"guide effect flag");Check(row.Value<int>("hint_side")==1||row.Value<int>("hint_side")==2,"guide side flag");}
            Check(dialog.GetComponent<PrefabAuthoredLayout>()!=null&&guide.GetComponent<PrefabAuthoredLayout>()!=null,"authored layout");
            return "PASS: 16 linked steps, forced realm, return, chapter and equipment targets, native guide bindings.";
        }
    }
}
