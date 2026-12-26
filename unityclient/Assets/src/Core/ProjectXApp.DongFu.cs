using ProjectX.UI;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        private UnityUiView dongFuView;
        private DongFuHomeScreen dongFuScreen;
        private UnityUiView dongFuSubView;
        private int dongFuBuilding;
        private readonly System.Collections.Generic.Dictionary<int,UnityUiView> dongFuPages=new System.Collections.Generic.Dictionary<int,UnityUiView>();
        private static readonly string[] DongFuPageKeys={"DongFuGardenScene","DongFuSpirit","DongFuAlchemy","DongFuForge","DongFuLibrary"};
        private static readonly string[] DongFuPageTitles={"灵园","聚灵阵","炼丹房","炼器室","藏书阁"};
        public bool IsDongFuOpen => dongFuView?.GameObject.activeInHierarchy == true
            && services?.UiStack.Current == dongFuView
            || dongFuSubView?.GameObject.activeInHierarchy==true&&services?.UiStack.Current==dongFuSubView;

        private void BindDongFuEntry()
        {
            GameObject node = FindMainHudNode("Layer/Bg/btn_donfu");
            Button button = node != null ? node.GetComponent<Button>() : null;
            if (button == null) return;
            button.onClick.RemoveListener(ShowDongFu);
            button.onClick.AddListener(ShowDongFu);
        }

        public void ShowDongFu()
        {
            if (dongFuView == null || !dongFuView.IsAlive)
            {
                dongFuView = services.UiRouter.FindByKey("DongFuHome", true);
                dongFuScreen = dongFuView.GameObject.GetComponent<DongFuHomeScreen>();
                if (dongFuScreen == null) throw new System.InvalidOperationException("DongFu prefab has no screen binding.");
                dongFuScreen.CloseRequested += CloseDongFu;
                dongFuScreen.BuildingRequested += ShowDongFuBuilding;
                dongFuScreen.BecameVisible += RestoreDongFuFrame;
            }
            if (services.UiStack.Current != dongFuView) services.UiStack.Push(dongFuView);
            RestoreDongFuFrame();
            RenderDongFuRedDots();
        }

        private void CloseDongFu()
        {
            if(services.UiStack.Current==dongFuSubView)
            {
                services.UiStack.Pop();RestoreDongFuFrame();return;
            }
            if (services.UiStack.Current == dongFuView) services.UiStack.Pop();
            else dongFuView?.SetVisible(false);
            if(!IsGardenOpen && !IsDongFuOpen)SetOneLevelFrameVisible(false);
        }

        private void RestoreDongFuFrame()
        {
            ConfigureDongFuSharedFrame(dongFuView,dongFuScreen.Back,null);
            oneLevelFrameView.FindNode("Layer/Panel_12/Title/TitleName").GetComponent<Text>().text="洞府";
        }

        private void ShowDongFuBuilding(int building)
        {
            if(building==0){ShowGarden();return;}
            if(building==1){ShowSpirit();return;}
            if(building==2){ShowAlchemy();return;}
            if(building==4){ShowLibrary();return;}
            if(building<1||building>=DongFuPageKeys.Length)return;
            if(!dongFuPages.TryGetValue(building,out UnityUiView page)||!page.IsAlive)
            {
                page=services.UiRouter.FindByKey(DongFuPageKeys[building],true);dongFuPages[building]=page;
            }
            if(building==3) BindForge(page);
            dongFuSubView=page;dongFuBuilding=building;
            if(services.UiStack.Current!=page)services.UiStack.Push(page);
            RestoreDongFuSubFrame();
            if (building==3) RefreshForge();
        }

        // Use the same type-4 recipes and local composition command as the
        // equipment fragments tab. Each operation creates one equipment instance.
        private UnityUiView forgeView;
        private int forgeFragment;

        private void BindForge(UnityUiView page)
        {
            if (forgeView == page) return;
            forgeView = page;
            var catalog = services.EquipmentCatalog;
            var list = page.GameObject.GetComponent<GroupedTemplateList>();
            var template = page.FindNode("Sets/Scroll View/Viewport/Content/Set0");
            template.SetActive(false);
            string[] qualityNames = { "", "白色", "绿色", "蓝色", "紫色", "橙色", "红色", "金色" };
            var recipes = catalog.EquipmentFragmentIds.Where(i => catalog.GetEquipmentComposeCost(i)>0)
                .OrderBy(i => i).ToArray();
            foreach (var tier in recipes.GroupBy(i => catalog.GetEquipmentByFragment(i).Quality))
            {
                int key = tier.Key;
                var group = Instantiate(template, template.transform.parent, false);
                group.name = "ForgeTier_" + key;
                var name = group.transform.Find("Name").GetComponent<Text>();
                name.text = (key>0 && key<qualityNames.Length ? qualityNames[key] : "品质"+key) + "装备";
                list.RegisterGroup(key,group,_ => { forgeFragment=0; RefreshForge(); });
                var content = group.transform.Find("VirtualContent");
                var row = content.Find("VirtualRow_0").gameObject;
                row.SetActive(false);
                foreach (int id in tier)
                {
                    var entry = Instantiate(row,content,false);
                    entry.name = "ForgeRecipe_" + id;
                    entry.transform.Find("zhangjie").GetComponent<Text>().text = catalog.GetEquipmentByFragment(id).Name;
                    var btn = entry.GetComponent<Button>();
                    btn.targetGraphic = entry.GetComponent<Image>();
                    btn.targetGraphic.raycastTarget = true;
                    btn.interactable = true;
                    btn.onClick.AddListener(() => { forgeFragment=id; RefreshForge(); });
                    entry.SetActive(true);
                }
                group.SetActive(true);
            }
            page.FindNode("Sets/Empty").SetActive(recipes.Length==0);
            page.FindNode("Workbench/Panel_3").SetActive(false);
            page.FindNode("Workbench/Progress").SetActive(false);
            page.FindNode("Workbench/FurnaceArt/item/Text").SetActive(false);
            page.BindClick("Workbench/Start", () =>
            {
                int id = forgeFragment;
                if (id<=0 || equipmentDotPendingFragment!=0) return;
                int cost = catalog.GetEquipmentComposeCost(id);
                string product = catalog.GetEquipmentByFragment(id).Name;
                EnsureErrorPresenter();
                errorPresenter.ShowConfirmation("打造装备", $"消耗{catalog.GetItem(id)?.Name}×{cost}，打造{product}×1？", () =>
                {
                    if (services.UiStack.Current==page && id==forgeFragment && equipmentDotPendingFragment==0 &&
                        services.Bag.GetTotalQuantityByItemId(id)>=cost)
                        InvokeLuaOrFail(onHeroEquipmentCompose, "HeroEquipment.Compose", id);
                }, "打造", "取消", true);
            });
            services.Bag.Changed -= RefreshForge;
            services.Bag.Changed += RefreshForge;
            forgeFragment = recipes.FirstOrDefault(i =>
                services.Bag.GetTotalQuantityByItemId(i)>=catalog.GetEquipmentComposeCost(i));
            if (forgeFragment==0) forgeFragment=recipes.FirstOrDefault();
            if (forgeFragment!=0) list.InitializeSelection(catalog.GetEquipmentByFragment(forgeFragment).Quality);
        }

        private void RefreshForge()
        {
            if (forgeView==null || !forgeView.IsAlive || services.UiStack.Current!=forgeView) return;
            var work = forgeView.FindNode("Workbench").transform;
            var start = work.Find("Start").GetComponent<Button>();
            var output = work.Find("FurnaceArt/item");
            var material = work.Find("Materials/Material");
            bool selected = forgeFragment>0;
            output.gameObject.SetActive(selected);
            material.gameObject.SetActive(selected);
            start.gameObject.SetActive(selected);
            var title = work.Find("SelectedRecipe").GetComponent<Text>();
            var outcome = work.Find("Outcome").GetComponent<Text>();
            title.text="请选择配方";
            outcome.text="";
            if (!selected) return;
            var catalog = services.EquipmentCatalog;
            var product = catalog.GetEquipmentByFragment(forgeFragment);
            var item = catalog.GetItem(forgeFragment);
            int cost = catalog.GetEquipmentComposeCost(forgeFragment);
            int owned = services.Bag.GetTotalQuantityByItemId(forgeFragment);
            title.text = product.Name;
            ItemQualityVisual.ApplyFrame(output.GetComponent<Image>(),product.Quality,services.Resources);
            ItemQualityVisual.ApplyFrame(material.GetComponent<Image>(),item.Quality,services.Resources);
            output.Find("Icon").GetComponent<Image>().sprite = services.Resources.LoadEquipmentIcon(product.Picture);
            material.Find("Icon").GetComponent<Image>().sprite = services.Resources.LoadItemIcon(item.Picture);
            material.Find("Text").GetComponent<Text>().text = item.Name;
            material.Find("value").GetComponent<Text>().text = $"{owned}/{cost}";
            outcome.text = owned>=cost ? $"消耗{cost}个碎片，打造1件{product.Name}" : $"还需{cost-owned}个{item.Name}";
            start.interactable = equipmentDotPendingFragment==0 && owned>=cost;
        }

        private void RestoreDongFuSubFrame()
        {
            ConfigureDongFuSharedFrame(dongFuSubView,CloseDongFu,null);
            oneLevelFrameView.FindNode("Layer/Panel_12/Title/TitleName").GetComponent<Text>().text=DongFuPageTitles[dongFuBuilding];
        }

        // All DongFu subpages use the existing OneLevelLayer instance and currency binding.
        // This route changes visibility, text and callbacks only; authored geometry is retained.
        private void ConfigureDongFuSharedFrame(UnityUiView content, System.Action back, System.Action help,UnityUiView retainedContent=null)
        {
            var frame = EnsureOneLevelFrame();
            if(content!=gardenView)gardenView?.SetVisible(false);
            if(content!=dongFuView)dongFuView?.SetVisible(false);
            foreach(var page in dongFuPages.Values)if(content!=page&&retainedContent!=page)page.SetVisible(false);
            frame.AttachContent(content, keepSiblingOrder:true);
            bool library = content == libraryView;
            bool alchemy = content == alchemyView || content == alchemyShopView || content == forgeView;
            if(library || alchemy || retainedContent!=null)content.GameObject.transform.SetAsLastSibling();
            else content.GameObject.transform.SetAsFirstSibling();
            frame.Apply(library ? OneLevelFrameMode.DongFuLibrary : alchemy ? OneLevelFrameMode.DongFuAlchemy : OneLevelFrameMode.DongFu);
            oneLevelFrameView.GameObject.transform.SetAsLastSibling();
            oneLevelFrameView.BindClick("Layer/Panel_12/Title/CloseBtn", () => back(), true);
            var helpNode=oneLevelFrameView.FindNode("Layer/Panel_12/Title/TitleName/Button_1");
            helpNode.SetActive(help!=null);
            if(help!=null)oneLevelFrameView.BindClick("Layer/Panel_12/Title/TitleName/Button_1", () => help(), true);
            BindTaskFrameButton(oneLevelFrameView.FindNode("Layer/GoldCheck/GoldIcon1/AddBtn").transform,HandleBagClick,true);
            BindTaskFrameButton(oneLevelFrameView.FindNode("Layer/GoldCheck/GoldIcon3/AddBtn").transform,HandleShopClick,true);
            BindTaskFrameButton(oneLevelFrameView.FindNode("Layer/GoldCheck/GoldIcon4/AddBtn").transform,null,false);
            RefreshStandardCurrencyHeader(oneLevelFrameView,"Layer/GoldCheck");
        }
    }
}
