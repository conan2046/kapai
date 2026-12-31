using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    internal static class WorldNodeIds
    {
        private static readonly IReadOnlyDictionary<string, int> Tags = new Dictionary<string, int>
        {
            ["fuben/WorldMapNewLayer|Layer/Button_1"] = 2106960768,
            ["fuben/WorldMapNewLayer|Layer/Button_2"] = 1346206124,
            ["fuben/WorldMapNewLayer|Layer/chapterPage"] = 411150860,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/Image"] = 1837012271,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1"] = -930565265,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1/Finish"] = 132584775,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1/HeadBg"] = -1316938930,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1/HeadBg/Icon"] = -1586059452,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1/Label"] = -1670407296,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1/Label/Text"] = -1065416459,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1/Label/xuhao"] = -106180424,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1/Text_xing"] = 2004959446,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1/boxBg"] = 72941550,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1/perfect"] = 2138837287,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1/suo"] = -850196143,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_1/suo/lock"] = 1324395548,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2"] = -1830941504,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2/Finish"] = 707814837,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2/HeadBg"] = -1095851173,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2/HeadBg/Icon"] = -1366901774,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2/Label"] = 633396305,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2/Label/Text"] = 833807430,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2/Label/xuhao"] = 2103143803,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2/Text_xing"] = 180757990,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2/boxBg"] = 1204452512,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2/perfect"] = 984900064,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2/suo"] = 1346621254,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_2/suo/lock"] = -2099344792,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3"] = 1061533421,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3/Finish"] = -1992507388,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3/HeadBg"] = -1364763219,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3/HeadBg/Icon"] = -1064400310,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3/Label"] = 397275053,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3/Label/Text"] = -1986540584,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3/Label/xuhao"] = -1095695747,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3/Text_xing"] = 1054120911,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3/boxBg"] = -698932479,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3/perfect"] = 319992497,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3/suo"] = -1965789401,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_3/suo/lock"] = 1402782699,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4"] = -2008879673,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4/Finish"] = -467605153,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4/HeadBg"] = -1162653199,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4/HeadBg/Icon"] = 880615303,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4/Label"] = -1661505323,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4/Label/Text"] = 299131043,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4/Label/xuhao"] = -1649483615,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4/Text_xing"] = -1525359025,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4/boxBg"] = -1690783205,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4/perfect"] = 306518146,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4/suo"] = 2009998711,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_4/suo/lock"] = 289756508,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5"] = 1106364551,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5/Finish"] = 295074617,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5/HeadBg"] = -333865344,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5/HeadBg/Icon"] = 356199246,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5/Label"] = -51013817,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5/Label/Text"] = -2145148885,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5/Label/xuhao"] = 2020984049,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5/Text_xing"] = -696434811,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5/boxBg"] = -64089246,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5/perfect"] = 542625462,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5/suo"] = 382859922,
            ["fuben/WorldMapNewLayer|Layer/chapterPage/btn_5/suo/lock"] = -451794276,
            ["fuben/kapaiguaiwuLayer|Layer/Box"] = 2113996166,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel"] = 1356026164,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/MapPanel"] = -1859335617,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_1"] = -906634417,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_1/touchLayer"] = -158667403,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_10"] = -1767222439,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_10/touchLayer"] = 391146392,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_2"] = 265173634,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_2/touchLayer"] = -1311316899,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_3"] = 1214881801,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_3/touchLayer"] = 1960199495,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_4"] = -2111097417,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_4/touchLayer"] = 817170634,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_5"] = -862180324,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_5/touchLayer"] = -1297528491,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_6"] = 1815348865,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_6/touchLayer"] = -1886485858,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_7"] = -806163459,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_7/touchLayer"] = -58434626,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_8"] = 978750217,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_8/touchLayer"] = -30280193,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_9"] = -2047862607,
            ["fuben/kapaiguaiwuLayer|Layer/ScrollPanel/Node_9/touchLayer"] = 1476535361,
            ["fuben/DadituuiLayer|Layer/GoldCheck/GoldIcon1/GoldNumBg/Num"] = 679775487,
            ["fuben/DadituuiLayer|Layer/GoldCheck/GoldIcon3/GoldNumBg/Num"] = -797493968,
            ["fuben/DadituuiLayer|Layer/GoldCheck/GoldIcon4/GoldNumBg/Num"] = -798369061,
            ["fuben/DadituuiLayer|Layer/Panel_1"] = 1094530281,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box1"] = 1987012157,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box1/Button"] = -1232801992,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box1/Button1"] = 661910960,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box1/Button1/Image_1"] = -1859953625,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box1/effect_tuitu_1"] = 611156776,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box2"] = 780690924,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box2/Button"] = -368943738,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box2/Button1"] = -2116092853,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box2/Button1/Image_1"] = 1979119394,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box2/effect_tuitu_1"] = 2136509644,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box3"] = 1045936358,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box3/Button"] = -311649116,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box3/Button1"] = 275934951,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box3/Button1/Image_1"] = -482779574,
            ["fuben/DadituuiLayer|Layer/Panel_1/Box3/effect_tuitu_1"] = 1982322515,
            ["fuben/DadituuiLayer|Layer/Panel_1/Button_paihangbang"] = 1484662543,
            ["fuben/DadituuiLayer|Layer/Panel_1/btn_zhenrong"] = -2046694749,
            ["fuben/DadituuiLayer|Layer/Panel_1/duiwu"] = -300106902,
            ["fuben/DadituuiLayer|Layer/Panel_1/jindutiao"] = 511126325,
            ["fuben/DadituuiLayer|Layer/Panel_1/slider_bg"] = -362681914,
            ["fuben/DadituuiLayer|Layer/Panel_1/xing"] = -1859533521,
            ["fuben/DadituuiLayer|Layer/Panel_1/xing_0"] = -2117557305,
            ["fuben/DadituuiLayer|Layer/Panel_1/xingshu"] = 296853954,
            ["fuben/DadituuiLayer|Layer/Panel_youxia"] = 1923026199,
            ["fuben/DadituuiLayer|Layer/Panel_youxia/Button_fengshenshilian"] = 730966399,
            ["fuben/DadituuiLayer|Layer/Panel_youxia/Button_youlisanjie"] = -2054518334,
            ["fuben/DadituuiLayer|Layer/Panel_youxia/Button_zhuxianchengjiu"] = -1776716485,
            ["fuben/DadituuiLayer|Layer/Panel_zuoshang"] = -715380812,
            ["fuben/DadituuiLayer|Layer/Panel_zuoshang/Button_xiala"] = -369573921,
            ["fuben/DadituuiLayer|Layer/Panel_zuoshang/Image_bg2/guanqia"] = -87398976,
            ["fuben/DadituuiLayer|Layer/Popup"] = -807196924,
            ["fuben/DadituuiLayer|Layer/Popup/ListView"] = 1748670200,
            ["fuben/DadituuiLayer|Layer/Popup/ListView/Button_1"] = 1136875318,
            ["fuben/DadituuiLayer|Layer/Title/CloseBtn"] = -840168145,
            ["fuben/DadituuiLayer|Layer/Title/bg"] = -1583137771,
        };

        public static GameObject Get(UnityUiView view, string path)
        {
            if (view == null || string.IsNullOrWhiteSpace(path)) return null;
            if (path == "Layer") return view.GameObject;
            if (path.StartsWith("Layer/", StringComparison.Ordinal)) path = path.Substring("Layer/".Length);
            return view?.FindNode(path);
        }
    }

    public sealed partial class WorldPresenter : IDisposable
    {
        private static readonly Dictionary<string, Sprite> RuntimeSprites = new Dictionary<string, Sprite>();
        private readonly Dictionary<string, Button> interactionButtons = new Dictionary<string, Button>();
        private readonly UnityUiView worldView;
        private readonly UnityUiView stageView;
        private readonly UnityUiView mapView;
        private readonly WorldStore store;
        private readonly HeroStore heroes;
        private readonly FormationStore formation;
        private readonly PlayerStore player;
        private readonly IUiResourceProvider resources;
        private readonly CurrencyStore currencies;
        private readonly ShopCatalog itemCatalog;
        private readonly EquipmentCatalog equipmentCatalog;
        private readonly Action<uint> requestChapter;
        private readonly Action challenge;
        private readonly Action openFormation;
        private readonly Action openHeroFormation;
        private readonly Action openAchievement;
        private readonly Transform redDotTemplate;
        private readonly Action openYouLi;
        private readonly Action close;
        private readonly Action leaveCurrentChapter;
        private readonly Action<WorldStarBoxRecord> showStarBox;
        private readonly Action<RewardRecord> showRewardDetail;
        private readonly Action<string> feedback;
        private readonly GameObject chapterDropdown;
        private readonly Action<string> validationControl;
        // 龙崖副本模式（fuben_AB == 2）自动连战
        private readonly Action<bool> setChainAuto;
        // CheckBox_2「自动挑战下一章」
        private readonly Action<bool> setChainAutoNext;
        // 「自动挑战」控制失败重试与 Boss 胜利后的本章循环；普通关胜利后始终顺序续战。
        // 「自动挑战下一章」只控制 Boss 胜利结算后的下一章切换。
        private bool chainAuto;
        // 程序化同步勾选框时抑制回调，避免 isOn 与 setChainAuto 互相回灌
        private bool suppressChainAutoCallback;
        private Toggle chainAutoToggle;
        private bool chainAutoNext;
        private readonly ScrollRect stageMapScroll;
        private readonly RectTransform stageMapContent;
        private UnityNativeWorldStagePlayerAnimation stagePlayerModel;
        private readonly Dictionary<int, float> monsterPoseTops = new Dictionary<int, float>();
        // 最近一次渲染使用的地图视觉（走位需要按 role_coor 解析起终点）
        private WorldMapVisualDefinition stageMapVisual;
        // 连战走位进行中：Render 不再改写主角与镜头，改由 PlayStageWalk 逐帧接管。
        // 服务端结算（/320 op=8）会先把 CurrentStageId 推到新关，若不在结算时锁住，
        // 主角会在同一帧瞬移到终点，走位就没有起点可走了。
        private bool stageWalking;
        private Vector2 stageWalkFrom;
        private bool showChapters = true;
        private int chapterPageStart;
        // 章节选择页当前页（0 基，每页 5 章）。原版 NormalFuBenUI 用 PageView 的
        // currentPageIndex 表达同一件事：进入副本时定位到「当前章节」所在页
        // （ShowCurPage），随后由 Button_1 / Button_2（leftEvent / rightEvetn）
        // 以 ±1 页翻页，与「选中章节」无关。
        private int chapterPageIndex;
        // 龙崖模式 2：连战进行中（挑战发起后置位，控制布点层 kapaiguaiwuLayer 的显隐）
        private bool chainStageActive;

        // 视角以主角为中心：主角在视口内的纵向落点比例。
        // 0 = 主角脚底贴视口底边，0.5 = 主角居中（默认），1 = 主角贴视口顶边。
        private const float StageCameraVerticalAnchor = 0.5f;

        public WorldPresenter(UnityUiView worldView, UnityUiView stageView, UnityUiView mapView,
            WorldStore store, HeroStore heroes, FormationStore formation, PlayerStore player, IUiResourceProvider resources, CurrencyStore currencies,
            ShopCatalog itemCatalog,
            EquipmentCatalog equipmentCatalog,
            Action<uint> requestChapter, Action challenge,
            Action<WorldStarBoxRecord> showStarBox,
            Action openFormation, Action openHeroFormation, Action openAchievement, Action openYouLi, Action close,
            Action<string> validationControl = null,
            // 龙崖副本模式（fuben_AB == 2）
            Action<bool> setChainAuto = null,
            Action<bool> setChainAutoNext = null,
            Action leaveCurrentChapter = null,
            Action<RewardRecord> showRewardDetail = null,
            Action<string> feedback = null,
            Action goldAdd = null, Action staminaAdd = null, Transform redDotTemplate = null)
        {
            this.worldView = worldView ?? throw new ArgumentNullException(nameof(worldView));
            this.redDotTemplate = redDotTemplate;
            this.stageView = stageView ?? throw new ArgumentNullException(nameof(stageView));
            this.mapView = mapView ?? throw new ArgumentNullException(nameof(mapView));
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            this.heroes = heroes ?? throw new ArgumentNullException(nameof(heroes));
            this.formation = formation ?? throw new ArgumentNullException(nameof(formation));
            this.player = player ?? throw new ArgumentNullException(nameof(player));
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            this.currencies = currencies ?? throw new ArgumentNullException(nameof(currencies));
            this.itemCatalog = itemCatalog ?? throw new ArgumentNullException(nameof(itemCatalog));
            this.equipmentCatalog = equipmentCatalog ?? throw new ArgumentNullException(nameof(equipmentCatalog));
            this.requestChapter = requestChapter ?? throw new ArgumentNullException(nameof(requestChapter));
            this.challenge = challenge ?? throw new ArgumentNullException(nameof(challenge));
            this.showStarBox = showStarBox ?? throw new ArgumentNullException(nameof(showStarBox));
            this.openFormation = openFormation ?? throw new ArgumentNullException(nameof(openFormation));
            this.openHeroFormation = openHeroFormation ?? throw new ArgumentNullException(nameof(openHeroFormation));
            this.openAchievement = openAchievement ?? throw new ArgumentNullException(nameof(openAchievement));
            this.openYouLi = openYouLi ?? throw new ArgumentNullException(nameof(openYouLi));
            this.close = close ?? throw new ArgumentNullException(nameof(close));
            this.leaveCurrentChapter = leaveCurrentChapter;
            this.showRewardDetail = showRewardDetail;
            this.feedback = feedback;
            this.validationControl = validationControl;
            this.setChainAuto = setChainAuto;
            this.setChainAutoNext = setChainAutoNext;

            // 层级（恢复原版顺序）：WorldMapNewLayer（根，承载 chapterPage 章节选择）
            //   ← kapaiguaiwuLayer（布点） ← DadituuiLayer（大底图 + 新 bg，最后挂载=最上层，
            //   bg 通用条/挑战按钮天然可点）。WorldMapNewLayer 的旧 bg（无数据占位版）隐藏。
            ReparentOverlay(stageView, worldView.GameObject.transform, false);
            if (mapView.GameObject != worldView.GameObject)
                ReparentOverlay(mapView, worldView.GameObject.transform, true);
            SetActive(worldView, "bg", false);
            // Chapter navigation belongs to the root, which remains visible when map overlays close.
            Find(worldView, "ChapterNavigation")?.transform.SetAsLastSibling();
            Transform barTransform = mapView.GameObject.transform.Find("bg");
            if (barTransform != null)
            {
                // bg 整条装饰底图不拦射线，避免挡住布点层节点点击与横向拖拽
                Image barBackground = barTransform.GetComponent<Image>();
                if (barBackground != null) barBackground.raycastTarget = false;
            }
            (stageMapScroll, stageMapContent) = CreateStageMapScroll();
            chapterDropdown = Require(mapView, "Layer/Popup");
            chapterDropdown.SetActive(false);
            Bind(worldView, "ChapterNavigation/CloseBtn", () =>
            {
                leaveCurrentChapter?.Invoke();
                close();
                Mark("WORLD-CHAPTER-EXIT");
            });
            Bind(mapView, "Layer/Title/CloseBtn", () =>
            {
                leaveCurrentChapter?.Invoke();
                if (showChapters) close();
                else ShowChapterList();
                Mark("WORLD-08-STAGE-CLOSE");
            });
            // 用户口径：不再动态创建 RuntimeInteraction_Layer_Title_CloseBtn 画布代理，
            // 直接使用预制体原生 Title/CloseBtn 节点（mapView 已是最上层，无遮挡）。
            // 原版 NormalFuBenUI:InitControlUI —— `_leftBtn = Button_1` / `_rightBtn = Button_2`
            // 都是**翻页**键：leftEvent → ChangePage(currentPageIndex - 1, true)，
            // rightEvetn → ChangePage(currentPageIndex + 1, true)。它们只切换章节选择页
            // 的页码，不请求章节（请求章节是点章节节点 btn_N 的事）。
            Bind(worldView, "Layer/Button_1", () => { TurnChapterPage(-1); Mark("WORLD-02-CHAPTER-PREV"); });
            Bind(worldView, "Layer/Button_2", () => { TurnChapterPage(1); Mark("WORLD-03-CHAPTER-NEXT"); });
            // 龙崖副本模式：`bg/Button_1` = 挑战，`bg/CheckBox_1` = 自动挑战（C2）
            BindChainControls();
            if (goldAdd != null) Bind(mapView, "Layer/GoldCheck/GoldIcon1/AddBtn", goldAdd);
            SetActive(mapView, "Layer/GoldCheck/GoldIcon4", false);
            for (int index = 1; index <= 5; index++)
            {
                int slot = index - 1;
                Bind(worldView, $"Layer/chapterPage/btn_{index}", () => { OpenChapterSlot(slot); Mark("WORLD-06-CHAPTER-NODE"); });
                Bind(worldView, $"Layer/chapterPage/btn_{index}/HeadBg", () => OpenChapterSlot(slot));
            }
            for (int index = 1; index <= 3; index++)
            {
                int slot = index - 1;
                Bind(mapView, $"Layer/Panel_1/Box{index}/Button", () => ClaimBoxSlot(slot));
                Bind(mapView, $"Layer/Panel_1/Box{index}/Button1", () => ClaimBoxSlot(slot));
            }
            Bind(mapView, "Layer/Panel_1/duiwu", () => { openFormation(); Mark("WORLD-32-STAGE-FORMATION"); }, false, true);
            Bind(mapView, "Layer/Panel_1/btn_zhenrong", () => { openHeroFormation(); Mark("WORLD-33-STAGE-LINEUP"); }, false, true);
            // The formation hit surface overlaps the left star chest. Keep the chest later in
            // sibling order so its visible button receives EventSystem hits in the shared area.
            GameObject formationControl = Find(mapView, "Layer/Panel_1/duiwu");
            GameObject firstStarBox = Find(mapView, "Layer/Panel_1/Box1");
            if (formationControl != null && firstStarBox != null &&
                formationControl.transform.GetSiblingIndex() > firstStarBox.transform.GetSiblingIndex())
                formationControl.transform.SetSiblingIndex(firstStarBox.transform.GetSiblingIndex());
            Bind(mapView, "Layer/Panel_youxia/Button_zhuxianchengjiu", () => { openAchievement(); Mark("WORLD-25-MAIN-ACHIEVEMENT"); }, false, true);
            Bind(mapView, "Layer/Panel_youxia/Button_youlisanjie", () => { openYouLi(); Mark("WORLD-34-YOULI-ENTRY"); }, false, true);
            SetActive(mapView, "Layer/Panel_youxia/Button_zhuxianchengjiu", true);
            SetActive(mapView, "Layer/Panel_youxia/Button_fengshenshilian", false);
            SetActive(mapView, "Layer/Panel_youxia/Button_youlisanjie", true);
            SetActive(mapView, "Layer/Panel_1/Button_paihangbang", true);
            // The imported decorative title background overlaps Button_xiala.
            // Cocos does not treat that ImageView as an input surface, while a
            // Unity Image defaults to raycastTarget=true and blocks real clicks.
            Image titleBackground = Find(mapView, "Layer/Title/bg")?.GetComponent<Image>();
            if (titleBackground != null) titleBackground.raycastTarget = false;

            ApplyChainEntryVisibility();

            store.Changed += Render;
            heroes.Changed += Render;
            formation.Changed += Render;
            currencies.Changed += Render;
            Render();
        }

        public int RenderedCount => showChapters ? store.Chapters.Count : store.Stages.Count;
        public int RenderedRewardCount { get; private set; }
        public bool ChapterListVisible => showChapters;
        public bool IsCurrentChapterView => !showChapters;

        public Button FindInteractionButton(string path) =>
            interactionButtons.TryGetValue(path, out Button button) ? button : null;

        // preferredChapterId：进副本时要定位到的章节（＝上次挑战过的那一章）。
        // 为 0 时退回原版口径：定位到「进度章节」所在页。
        public void ShowWorld(uint preferredChapterId = 0)
        {
            // 回到章节选择页：任何残留的走位锁定都要释放
            stageWalking = false;
            // /320 op=1 → 章节选择页（chapterPage），选章节后进入大底图
            showChapters = true;
            // 原版 NormalFuBenUI:GotChapterList → ShowCurPage()：每次拿到章节列表
            // 都把页码定位到「当前章节」所在页（每页 5 章）。
            // The caller supplies authoritative current progress for a new entry.
            chapterPageIndex = ChapterPageIndexFor(preferredChapterId != 0
                ? preferredChapterId : store.CurrentChapterId);
            Render();
        }

        // 连战中止（中断/退出/本章结算）→ 回到大底图态，布点层收起
        public void EndChainStage()
        {
            chainStageActive = false;
            // 连战结束就不该再锁住主角。中途退出副本等异常路径不会走到
            // ReleaseStageWalkHold，漏了这一步下次进副本主角会停在旧点不渲染。
            stageWalking = false;
            Render();
        }

        // 自动挑战下一章：op=2 关卡列表就绪后由 ProjectXApp 调用，切到布点连战态
        public void BeginChainStage()
        {
            chainStageActive = true;
            // 连战要用到布点层做走位，而布点层在章节列表态是收起的 → 这里离开章节页
            showChapters = false;
            Render();
        }

        public void ShowStages()
        {
            showChapters = false;
            Render();
        }

        // 从神将/阵容等覆盖界面返回章节选择页：只恢复 UI 状态（不发协议、不动页码），
        // 用于「打开阵容前正停在章节页」的还原，替代无条件 ShowStages() 把
        // chapterPage 图标与翻页键藏掉的问题。
        public void ShowChapterPage()
        {
            showChapters = true;
            Render();
        }

        /// <summary>
        /// 同步「自动挑战」勾选框。只改内部字段与 UI，不再回调 setChainAuto ——
        /// 调用方（ProjectXApp.SetWorldChainAuto）已经负责把状态下发给 Lua，
        /// 这里再回调一次会形成 isOn ↔ setChainAuto 的回灌。
        /// </summary>
        public void SetChainAutoState(bool value)
        {
            chainAuto = value;
            if (chainAutoToggle == null || chainAutoToggle.isOn == value) return;
            suppressChainAutoCallback = true;
            chainAutoToggle.isOn = value;
            suppressChainAutoCallback = false;
        }

        public void SetChainAutoNextState(bool value)
        {
            chainAutoNext = value;
            Find(mapView, "bg/CheckBox_2")?.GetComponent<Toggle>()?.SetIsOnWithoutNotify(value);
        }

        private void BindChainControls()
        {
            BindLoot();
            if (Find(mapView, "bg/Button_1") != null)
            {
                Bind(mapView, "bg/Button_1", StartChapter);
                SetButtonLabel(mapView, "bg/Button_1", "挑战");
            }
            GameObject autoNode = Find(mapView, "bg/CheckBox_1");
            if (autoNode != null)
            {
                Toggle auto = autoNode.GetComponent<Toggle>() ?? autoNode.AddComponent<Toggle>();
                chainAutoToggle = auto;
                auto.onValueChanged.RemoveAllListeners();
                // 按逻辑态复位勾选框（程序化，不回调 setChainAuto）
                SetChainAutoState(chainAuto);
                auto.onValueChanged.AddListener(value =>
                {
                    if (suppressChainAutoCallback) return;
                    chainAuto = value;
                    setChainAuto?.Invoke(value);
                    Mark("WORLD-35-CHAIN-AUTO");
                });
            }
            // CheckBox_2「自动挑战下一章」：预制体加节点后自动接线（缺节点时静默跳过）
            GameObject autoNextNode = Find(mapView, "bg/CheckBox_2");
            if (autoNextNode != null)
            {
                Toggle autoNext = autoNextNode.GetComponent<Toggle>() ?? autoNextNode.AddComponent<Toggle>();
                autoNext.SetIsOnWithoutNotify(chainAutoNext);
                autoNext.onValueChanged.RemoveAllListeners();
                autoNext.onValueChanged.AddListener(value =>
                {
                    chainAutoNext = value;
                    setChainAutoNext?.Invoke(value);
                    Mark("WORLD-36-CHAIN-AUTO-NEXT");
                });
            }
        }

        private void ApplyChainEntryVisibility()
        {
            SetActive(mapView, "Layer/Panel_1/Box1", false);
            SetActive(mapView, "Layer/Panel_1/Box2", false);
            // Chain rewards are previewed in the bottom bar and granted by the boss result.
            SetActive(mapView, "Layer/Panel_1/Box3", false);
            SetActive(mapView, "Layer/Panel_1/xing_0", false);
            SetActive(mapView, "Layer/Panel_1/xingshu", false);
            SetActive(mapView, "Layer/Panel_1/xing", false);
            SetActive(mapView, "Layer/Panel_1/slider_bg", false);
            SetActive(mapView, "Layer/Panel_1/jindutiao", false);
            SetActive(mapView, "Layer/Panel_1/Button_paihangbang", false);
            SetActive(mapView, "Layer/Panel_youxia", false);
            SetActive(mapView, "Layer/Panel_zuoshang", true);
        }

        public bool Suspended { get; set; }

        public void Render()
        {
            if (Suspended) return;
            // 出征时展示行进地图，区域选择与奖励预览共用章节页。
            stageView.GameObject.SetActive(!showChapters && chainStageActive);
            // chapterPage 常驻显示（prefab 默认关闭，这里恒定激活）：自带全屏章节底图 +
            // 章节按钮，大底图/连战态由上层（kapaiguaiwu / Dadituui）覆盖
            SetActive(worldView, "chapterPage", true);
            SetActive(worldView, "ChapterNavigation", showChapters && !ShowingHunt);
            if(ShowingHunt) refreshHunt?.Invoke();
            worldView.GameObject.GetComponent<UiVisitMarker>()?.SetShown(ShowingChapterSelection);
            mapView.SetVisible(true);
            ApplyChainEntryVisibility();
            SetActive(mapView, "bg", true);
            RefreshInteractionButtons();
            // Panel_1（宝箱/星星/排行/队伍/阵容）默认打开：类型 2 由 ApplyChainEntryVisibility
            // 只收起其子节点（Box/星星/排行），根节点常开
            SetActive(mapView, "Layer/Panel_1", true);
            SetActive(mapView, "Layer/Panel_zuoshang/Button_xiala", false);
            RenderWorldChapters();
            RenderStageMap();
            RenderStarBoxes();
            RenderBossRewardPreview();
            RenderLootEntry();
            string chapterName = store.SelectedChapterName;
            if (string.IsNullOrWhiteSpace(chapterName)
                && WorldVisualCatalog.TryGetChapter(store.SelectedChapterId, out WorldChapterVisualDefinition selectedVisual))
                chapterName = selectedVisual.Name;
            SetText(mapView, "Layer/Panel_zuoshang/Image_bg2/guanqia",
                string.IsNullOrEmpty(chapterName) ? "关卡"
                    : $"{store.SelectedChapterId % 1000} {chapterName}");
            Text chapterTitle = Find(mapView, "Layer/Panel_zuoshang/Image_bg2/guanqia")?.GetComponent<Text>();
            if (chapterTitle != null)
            {
                chapterTitle.horizontalOverflow = HorizontalWrapMode.Overflow;
                RectTransform titleRect = chapterTitle.transform as RectTransform;
                if (titleRect != null) titleRect.sizeDelta = new Vector2(260f, titleRect.sizeDelta.y);
            }
            RenderCurrencies();
        }

        public void Dispose()
        {
            store.Changed -= Render;
            heroes.Changed -= Render;
            formation.Changed -= Render;
            currencies.Changed -= Render;
            interactionButtons.Clear();
        }

        private void ShowChapterList()
        {
            showChapters = true;
            Render();
        }

        // 章节选择页总页数（每页 5 章）。原版：_pageNum = ceil(getMapNumByType(1) / 5)。
        public int ChapterPageCount => Math.Max(1, (store.Chapters.Count + 4) / 5);

        // 当前章节选择页页码（0 基），供校验脚本断言。
        public int ChapterPageIndex => chapterPageIndex;

        // 是否正停在章节选择页（showChapters）。供 ProjectXApp 在打开阵容等覆盖
        // 界面前快照，关闭覆盖界面后按原状态还原。
        public bool ShowingChapters => showChapters;
        public bool ShowingChapterSelection => showChapters;
        public bool ShowingChallengeControls => showChapters && !Suspended && !chainStageActive && !ShowingHunt
            && mapView.GameObject.activeInHierarchy && chainAutoToggle && chainAutoToggle.isActiveAndEnabled
            && (!lootPanel || !lootPanel.gameObject.activeInHierarchy) && (!bossPanel || !bossPanel.gameObject.activeInHierarchy);

        // 当前页第一格在 Chapters 里的下标。
        public int ChapterPageStart => chapterPageStart;

        // 原版：_mapIndex = getPageNumByChapter(curChapterId) = ceil(chapter % 1000 / 5)，
        // 再 setCurrentPageIndex(_mapIndex - 1)。章节列表连续且自 1001 起时两者等价；
        // 这里改用「列表下标 / 5」以兼容列表稀疏的情形。
        private int ChapterPageIndexFor(uint chapterId)
        {
            int index = store.Chapters.ToList().FindIndex(value => value.Id == chapterId);
            return Math.Max(0, index) / 5;
        }

        // 原版 NormalFuBenUI:leftEvent / rightEvetn → ChangePage(curIndex ± 1, true)：
        // 只在 [0, pageNum - 1] 内翻页，越界即不动，并同步左/右键显隐（见 RenderWorldChapters）。
        private void TurnChapterPage(int delta)
        {
            int target = chapterPageIndex + delta;
            if (target < 0 || target >= ChapterPageCount) return;
            chapterPageIndex = target;
            Render();
        }

        private void OpenChapterSlot(int slot)
        {
            int chapterIndex = chapterPageStart + slot;
            if (chapterIndex < 0 || chapterIndex >= store.Chapters.Count) return;
            WorldChapterRecord chapter = store.Chapters[chapterIndex];
            if (!CanSelectChapter(chapter)) return;
            requestChapter(chapter.Id);
        }

        private bool CanSelectChapter(WorldChapterRecord chapter)
        {
            if (chapter.Id > store.CurrentChapterId)
            {
                feedback?.Invoke($"请先通关第{chapter.Id % 1000 - 1}章");
                return false;
            }
            if (player.Level < chapter.OpenLevel)
            {
                feedback?.Invoke($"达到{CultivationDisplay.Name(chapter.OpenLevel)}后开启");
                return false;
            }
            return true;
        }

        private void ClaimBoxSlot(int slot)
        {
            if (slot == 2 && store.BossRewardId > 0)
                showStarBox?.Invoke(new WorldStarBoxRecord { RewardId = store.BossRewardId });
            Mark("WORLD-12-STAR-BOX");
        }

        private void RenderWorldChapters()
        {
            // 页码只由 ShowWorld（进入副本）与 Button_1/Button_2（翻页）改变；
            // 这里只做越界收敛，绝不再按 CurrentChapterId 重置，否则翻页结果会被
            // 任意一次 Render（货币刷新、op=2 回包…）冲掉。
            chapterPageIndex = Math.Max(0, Math.Min(chapterPageIndex, ChapterPageCount - 1));
            chapterPageStart = chapterPageIndex * 5;
            WorldChapterVisualDefinition pageVisual = null;
            for (int index = 0; index < 5; index++)
            {
                int chapterIndex = chapterPageStart + index;
                WorldChapterRecord chapter = chapterIndex < store.Chapters.Count
                    ? store.Chapters[chapterIndex] : null;
                string root = $"Layer/chapterPage/btn_{index + 1}";
                // 章节图标只在章节选择页出现。非章节页（大底图 / 连战布点）时
                // `DynamicUi_kapaiguaiwuLayer/RuntimeStageMapViewport` 是一张
                // color.a = 0 但 raycastTarget = true 的全屏 viewport，
                // 正好压在 chapterPage 之上：玩家**看得见**图标（它是全透明的），
                // 点击却被它吃掉，表现就是「点节点图标无效」。
                // 原版 Cocos 里章节选择页与大底图/布点态互斥，这里保持同一口径。
                SetActive(worldView, root, showChapters && chapter != null);
                if (chapter == null) continue;

                WorldVisualCatalog.TryGetChapter(chapter.Id, out WorldChapterVisualDefinition visual);
                pageVisual = pageVisual ?? visual;
                // 非章节页：底图（chapterPage/Image）继续按当前页首章刷新，图标整体跳过
                if (!showChapters) continue;
                GameObject buttonObject = Find(worldView, root);
                if (buttonObject != null && visual != null)
                {
                    RectTransform rect = buttonObject.transform as RectTransform;
                    if (rect != null) rect.anchoredPosition = visual.Position;
                    Image image = buttonObject.GetComponent<Image>();
                    if (image != null)
                    {
                        image.sprite = LoadRuntimeSprite($"Art/World/Chapters/{visual.ButtonImage}");
                        image.enabled = image.sprite != null;
                        image.preserveAspect = true;
                    }
                }

                bool unlocked = chapter.Id <= store.CurrentChapterId;
                bool current = chapter.Id == store.CurrentChapterId;
                // 「选中章」= 玩家在章节选择页点过的那一章（没点过时退回进度章）。
                // 头像标记的是「我选了哪一章」，而不是「我的进度在哪一章」——
                // 用户口径：已通关章节也必须能被选中并显示头像，否则点了第 1 章
                // 回来头像还停在进度章（第 6 章），看起来像「点击无效」。
                bool selected = chapter.Id == (store.SelectedChapterId > 0
                    ? store.SelectedChapterId : store.CurrentChapterId);
                SetText(worldView, root + "/Label/Text", chapter.Name);
                SetText(worldView, root + "/Label/xuhao", (chapter.Id % 1000).ToString());
                SetText(worldView, root + "/Text_xing", $"{chapter.OwnedStars}/{chapter.MaximumStars}");
                SetText(worldView, root + "/suo/lock", string.Empty);
                SetActive(worldView, root + "/Label", unlocked);
                SetActive(worldView, root + "/Text_xing", false);
                SetActive(worldView, root + "/Label/Image_bg", false);
                SetActive(worldView, root + "/suo", !unlocked);
                SetActive(worldView, root + "/HeadBg", selected);
                Image portrait = Find(worldView, root + "/HeadBg/Icon")?.GetComponent<Image>();
                if (portrait != null && selected)
                {
                    portrait.sprite = resources.LoadPlayerRoundPortrait(player.Head);
                    portrait.enabled = portrait.sprite != null;
                    portrait.preserveAspect = true;
                }
                SetActive(worldView, root + "/Finish", false);
                SetActive(worldView, root + "/perfect", false);
                SetActive(worldView, root + "/boxBg", false);
                SetActive(worldView, root + "/boxBg/Prompt", false);
            }

            SetActive(worldView, "Image_qipao_L", false);
            SetActive(worldView, "Image_qipao_R", false);

            // 原版 ChangePage：self._leftBtn:setVisible(curIndex > 0) /
            // self._rightBtn:setVisible(curIndex < self._pageNum - 1) —— 首/末页各自收起。
            // 翻页键只在章节选择页有意义（大底图态原版整个 WorldMapNewLayer 都是隐藏的）。
            bool pageTurnAvailable = showChapters;
            SetActive(worldView, "Layer/Button_1", pageTurnAvailable && chapterPageIndex > 0);
            SetActive(worldView, "Layer/Button_2",
                pageTurnAvailable && chapterPageIndex < ChapterPageCount - 1);

            if (pageVisual != null)
            {
                Image background = Find(worldView, "Layer/chapterPage/Image")?.GetComponent<Image>();
                if (background != null)
                {
                    background.sprite = LoadRuntimeSprite($"Art/World/Chapters/{pageVisual.Background}");
                    background.enabled = background.sprite != null;
                    background.preserveAspect = false;
                }
            }
        }

        // 大底图「通关奖励」（ListView_1）：汇总本章节全部怪物（关卡）的胜利收益——
        // 相同资源（Type+Id）合并同一格子、数量累积，保持首次出现顺序。
        // BagIcon1 为第一格显示位，余量按 Reward_N 克隆；图标走 ResourceService.LoadItemIcon。
        private void RenderBossRewardPreview()
        {
            GameObject list = Find(mapView, "bg/Panel_2/ListView_1");
            if (list == null) return;
            Transform content = list.transform.Find("Content");
            if (content == null) return;
            Transform template = content.Find("BagIcon1");
            if (template == null) return;
            var merged = ChapterRewardPreview();
            // Reuse rows so ordinary refreshes retain the player's scroll position.
            for (int index = 0; index < content.childCount; index++)
                content.GetChild(index).gameObject.SetActive(false);
            for (int slot = 0; slot < merged.Count; slot++)
            {
                string rowName = slot == 0 ? "BagIcon1" : "Reward_" + (slot + 1);
                Transform row = content.Find(rowName);
                if (row == null)
                {
                    row = UnityEngine.Object.Instantiate(template, content);
                    row.name = rowName;
                }
                var reward = merged[slot];
                ApplyRewardRow(row, reward);
                Button button = row.GetComponent<Button>() ?? row.gameObject.AddComponent<Button>();
                button.targetGraphic = row.GetComponent<Image>();
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => showRewardDetail?.Invoke(reward));
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)content);
        }

        // BagIcon1 结构（用户预制体）：BagIcon1=品质底框，子节点 Icon=道具图标，子节点 Num=数量
        internal List<RewardRecord> ChapterRewardPreview()
        {
            List<RewardRecord> merged = new List<RewardRecord>();
            Dictionary<string, int> indexByReward = new Dictionary<string, int>();
            foreach (WorldStageRecord stage in store.Stages)
            {
                foreach (RewardRecord reward in stage.Rewards)
                {
                    if (reward.Amount == 0) continue;
                    string key = reward.Type + "_" + reward.Id;
                    if (indexByReward.TryGetValue(key, out int slot))
                    {
                        var item = merged[slot];
                        merged[slot] = new RewardRecord(item.Type, item.Id, item.Amount + reward.Amount,
                            item.Name, item.Picture, item.Quality, item.FaBaoPicture);
                        continue;
                    }
                    indexByReward[key] = merged.Count;
                    merged.Add(reward);
                }
            }
            return merged;
        }

        internal void ApplyRewardRow(Transform row, RewardRecord reward, ulong? total = null)
        {
            row.gameObject.SetActive(true);
            Image frame = row.GetComponent<Image>();
            if (frame != null)
            {
                frame.sprite = resources.LoadFirst($"Art/Hero/common_quality_{Mathf.Clamp(reward.Quality, 1, 7):00}");
                frame.enabled = frame.sprite != null;
                frame.raycastTarget = true;
            }
            Transform iconTransform = row.Find("Icon");
            if (iconTransform != null)
            {
                Image icon = iconTransform.GetComponent<Image>();
                if (icon != null)
                {
                    icon.sprite = reward.Type == 60002 ? resources.LoadHeroPortrait(reward.Picture)
                        : reward.Type == 60005 ? resources.LoadEquipmentIcon(equipmentCatalog.GetEquipment(checked((int)reward.Id)).Picture)
                        : reward.Picture > 0 ? resources.LoadItemIcon(reward.Picture) : null;
                    icon.enabled = icon.sprite != null;
                    icon.preserveAspect = true;
                }
            }
            Transform numTransform = row.Find("Num");
            Text num = numTransform != null ? numTransform.GetComponent<Text>() : null;
            if (num != null) num.text = FormatCompact(total ?? reward.Amount);
        }

        private void RenderCurrencies()
        {
            SetText(mapView, "Layer/GoldCheck/GoldIcon1/GoldNumBg/Num", FormatCompact(currencies.Gold));
            SetText(mapView, "Layer/GoldCheck/GoldIcon3/GoldNumBg/Num", currencies.Premium.ToString());
            SetActive(mapView, "Layer/GoldCheck/GoldIcon4", false);
        }

        private static string FormatCompact(long value) =>
            value < 0 ? value.ToString() : FormatCompact((ulong)value);

        private static string FormatCompact(ulong value)
        {
            if (value >= 10000) return (value / 10000) + "万";
            return value.ToString();
        }

        private void RenderStarBoxes()
        {
            SetActive(mapView, "Layer/Panel_1/Box3/Button", false);
            SetActive(mapView, "Layer/Panel_1/Box3/Button1", store.BossRewardId > 0);
        }

        private static void ReparentOverlay(UnityUiView view, Transform parent, bool active)
        {
            RectTransform rect = view.GameObject.transform as RectTransform;
            view.GameObject.transform.SetParent(parent, false);
            // Cocos Studio's runtime calls doLayout after adding these full-screen
            // layers.  Imported Prefabs do not receive that pass automatically;
            // normalize their roots to the 1334x750 parent before showing them.
            if (rect != null)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                rect.localScale = Vector3.one;
            }
            view.GameObject.SetActive(active);
        }

        private (ScrollRect scroll, RectTransform content) CreateStageMapScroll()
        {
            GameObject viewportObject = new GameObject("RuntimeStageMapViewport", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
            viewportObject.transform.SetParent(stageView.GameObject.transform, false);
            // This helper only provides the clipped horizontal drag extent.  It
            // must stay behind the imported nonlinear stage nodes; otherwise
            // its old equal-width buttons intercept a visual node and can send
            // the adjacent stage id (for example clicking 2-3 sent 10014).
            viewportObject.transform.SetAsFirstSibling();
            RectTransform viewport = viewportObject.GetComponent<RectTransform>();
            viewport.anchorMin = new Vector2(0.08f, 0.17f);
            viewport.anchorMax = new Vector2(0.92f, 0.78f);
            viewport.offsetMin = viewport.offsetMax = Vector2.zero;
            Image background = viewportObject.GetComponent<Image>();
            background.color = Color.clear;
            background.raycastTarget = true;
            GameObject contentObject = new GameObject("Content", typeof(RectTransform));
            contentObject.transform.SetParent(viewport, false);
            RectTransform content = contentObject.GetComponent<RectTransform>();
            content.anchorMin = new Vector2(0f, 0.5f);
            content.anchorMax = new Vector2(0f, 0.5f);
            content.pivot = new Vector2(0f, 0.5f);
            ScrollRect scroll = viewportObject.GetComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = true;
            scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.inertia = true;
            scroll.scrollSensitivity = 24f;
            viewportObject.SetActive(false);
            return (scroll, content);
        }

        private void RenderStageMap()
        {
            if (stageMapScroll == null || stageMapContent == null) return;
            // 详情弹出时隐藏；章节列表态不显示
            bool visible = !showChapters;
            stageMapScroll.gameObject.SetActive(visible);
            if (!visible) return;
            WorldChapterVisualDefinition chapterVisual = null;
            WorldMapVisualDefinition mapVisual = null;
            if (WorldVisualCatalog.TryGetChapter(store.SelectedChapterId, out chapterVisual))
                WorldVisualCatalog.TryGetMap(chapterVisual.BundleId, out mapVisual);
            stageMapVisual = mapVisual;
            RenderStageBackdrop(mapVisual);

            // FuBenDetailUI positions and fills these native Cocos nodes from
            // map_res/maplist/fight/monster data after loading the CSB. Mirror
            // that dynamic pass instead of exposing the design-time placeholders.
            for (int index = 0; index < 10; index++)
            {
                GameObject nativeNode = Find(stageView, $"Layer/ScrollPanel/Node_{index + 1}");
                WorldStageRecord stage = index < store.Stages.Count ? store.Stages[index] : null;
                if (nativeNode == null) continue;
                nativeNode.SetActive(stage != null);
                if (stage != null) RenderNativeStage(nativeNode, stage, index, mapVisual);
            }
            RenderStagePlayer(mapVisual);
            PositionStageCamera(mapVisual);
            foreach (Transform child in stageMapContent)
            {
                // Destroy is deferred until end-of-frame.  Chapter switching and
                // validation can happen in the same frame, so retire the old
                // controls synchronously before creating the new chapter nodes.
                child.gameObject.SetActive(false);
                child.name = "Retired_" + child.name;
                UnityEngine.Object.Destroy(child.gameObject);
            }
            float width = 184f;
            float backdropWidth = mapVisual != null ? mapVisual.Size.x * (750f / 1080f) : 0f;
            stageMapContent.sizeDelta = new Vector2(Math.Max(stageMapScroll.viewport.rect.width,
                Math.Max(store.Stages.Count * width + 16f, backdropWidth)), stageMapScroll.viewport.rect.height);
            stageMapScroll.horizontalNormalizedPosition = 0f;
        }

        private void RenderStageBackdrop(WorldMapVisualDefinition map)
        {
            Transform scroll = Find(stageView, "Layer/ScrollPanel")?.transform;
            Transform mapPanel = Find(stageView, "Layer/ScrollPanel/MapPanel")?.transform;
            if (scroll == null || mapPanel == null || map == null) return;
            RectTransform scrollRect = scroll as RectTransform;
            if (scrollRect != null && map.CameraCoordinates.Length > 0)
                scrollRect.anchoredPosition = -map.CameraCoordinates[0];
            RectTransform mapRect = mapPanel as RectTransform;
            if (mapRect != null)
            {
                mapRect.sizeDelta = map.Size;
                // FuBenDetailUI.lua scales only MapPanel by 750/1080. Stage nodes
                // remain direct ScrollPanel children and therefore stay unscaled.
                mapRect.localScale = Vector3.one * (750f / 1080f);
            }

            string marker = "RuntimeMap_" + map.Folder;
            if (mapPanel.Find(marker) != null) return;
            foreach (Transform child in mapPanel)
                if (child.name.StartsWith("RuntimeMap_", StringComparison.Ordinal))
                    UnityEngine.Object.Destroy(child.gameObject);
            GameObject root = new GameObject(marker, typeof(RectTransform));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.SetParent(mapPanel, false);
            rootRect.anchorMin = rootRect.anchorMax = Vector2.zero;
            rootRect.pivot = Vector2.zero;
            rootRect.anchoredPosition = Vector2.zero;
            rootRect.sizeDelta = map.Size;
            root.transform.SetAsFirstSibling();

            int columns = Mathf.CeilToInt(map.Size.x / 1024f);
            int rows = Mathf.CeilToInt(map.Size.y / 1024f);
            int tile = 1;
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++, tile++)
                {
                    Sprite sprite = LoadRuntimeSprite($"Art/World/Maps/{map.Folder}/map_{tile}");
                    if (sprite == null) continue;
                    GameObject imageObject = new GameObject("Tile_" + tile,
                        typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    RectTransform rect = imageObject.GetComponent<RectTransform>();
                    rect.SetParent(rootRect, false);
                    rect.anchorMin = rect.anchorMax = Vector2.zero;
                    rect.pivot = new Vector2(0f, 1f);
                    rect.anchoredPosition = new Vector2(column * 1024f, map.Size.y - row * 1024f);
                    rect.sizeDelta = sprite.rect.size;
                    Image image = imageObject.GetComponent<Image>();
                    image.sprite = sprite;
                    image.raycastTarget = false;
                }
            }
        }

        private void RenderNativeStage(GameObject node, WorldStageRecord stage, int index,
            WorldMapVisualDefinition map)
        {
            RectTransform rect = node.transform as RectTransform;
            if (rect != null && map != null && index < map.MonsterCoordinates.Length)
                rect.anchoredPosition = map.MonsterCoordinates[index] + new Vector2(0f, 100f);
            Text name = node.transform.Find("Text_name")?.GetComponent<Text>();
            if (name != null)
            {
                name.text = stage.Name;
                name.gameObject.SetActive(stage.IsUnlocked);
            }
            Transform speech = node.transform.Find("Image_qipao");
            bool currentStage = stage.Id == store.CurrentStageId;
            if (speech != null)
            {
                Text speechText = speech.Find("Text_1_4")?.GetComponent<Text>();
                string line = currentStage && WorldVisualCatalog.TryGetStage(stage.Id,
                    out WorldStageVisualDefinition currentVisual) ? currentVisual.Description : null;
                if (speechText != null) speechText.text = line ?? string.Empty;
                speech.gameObject.SetActive(speechText != null && !string.IsNullOrWhiteSpace(line));
            }
            Transform battle = node.transform.Find("zhandou");
            if (battle != null) battle.gameObject.SetActive(currentStage);
            for (int star = 0; star < 3; star++)
            {
                Transform bright = node.transform.Find("laingxing_" + star);
                Transform dark = node.transform.Find("anxing_" + star);
                if (bright != null) bright.gameObject.SetActive(stage.Stars != byte.MaxValue && stage.Stars > star);
                if (dark != null) dark.gameObject.SetActive(stage.Stars == byte.MaxValue || stage.Stars <= star);
            }

            Transform touch = node.transform.Find("touchLayer");
            if (touch != null) touch.gameObject.SetActive(false);
            RenderMonsterModel(node.transform, stage.Id);
        }

        private void EnsureStagePlayerModel(Transform scroll)
        {
            GameObject value = stagePlayerModel != null ? stagePlayerModel.gameObject
                : new GameObject("RuntimeStagePlayer", typeof(RectTransform));
            RectTransform rect = value.GetComponent<RectTransform>();
            rect.SetParent(scroll, false);
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = Vector2.zero;
            rect.localScale = Vector3.one;
            stagePlayerModel = value.GetComponent<UnityNativeWorldStagePlayerAnimation>()
                ?? value.AddComponent<UnityNativeWorldStagePlayerAnimation>();
        }

        private void ApplyStagePlayerPosition(Vector2 player)
        {
            RectTransform rect = stagePlayerModel != null
                ? stagePlayerModel.GetComponent<RectTransform>() : null;
            if (rect != null) rect.anchoredPosition = player;
        }

        private void RenderStagePlayer(WorldMapVisualDefinition map)
        {
            // 连战走位进行中：主角与镜头由 PlayStageWalk 逐帧接管
            if (stageWalking) return;
            Transform scroll = Find(stageView, "Layer/ScrollPanel")?.transform;
            if (scroll == null || map == null || map.RoleCoordinates.Length == 0)
            {
                if (stagePlayerModel != null) stagePlayerModel.gameObject.SetActive(false);
                return;
            }
            EnsureStagePlayerModel(scroll);
            if (stagePlayerModel == null) return;
            int currentIndex = store.Stages.ToList().FindIndex(value2 => value2.Id == store.CurrentStageId);
            if (currentIndex < 0) currentIndex = 0;
            currentIndex = Mathf.Clamp(currentIndex, 0, map.RoleCoordinates.Length - 1);
            ApplyStagePlayerPosition(map.RoleCoordinates[currentIndex] + new Vector2(0f, 33f));
            bool loaded = stagePlayerModel.Load(player.Model == 4, false, false);
            stagePlayerModel.gameObject.SetActive(loaded);
        }

        /// <summary>
        /// 连战走位起点锁定。服务端 /320 op=8 会先把 WorldStore.CurrentStageId 推到新关，
        /// 若不在结算回调里锁住，主角会在同一帧瞬移到终点，走位便没有起点可走。
        /// </summary>
        public void HoldStageWalkOrigin(uint fromStageId)
        {
            stageWalkFrom = ResolveStagePlayerPosition(fromStageId);
            // 起点不属于本章（异常/跨章残留）→ 不锁，走位整体跳过，主角维持原渲染位置
            if (stageWalkFrom == Vector2.zero)
            {
                stageWalking = false;
                return;
            }
            stageWalking = true;
            ApplyStagePlayerPosition(stageWalkFrom);
            ApplyStageCameraForPlayer(stageWalkFrom);
        }

        /// <summary>走位未启动就取消连战（异常/关模式）时释放锁定，恢复正常渲染。</summary>
        public void ReleaseStageWalkHold()
        {
            if (!stageWalking) return;
            stageWalking = false;
            Render();
        }

        // 只服务连战走位（RenderStagePlayer 有自己的落位逻辑，那里找不到回落 index 0
        // 是正确的——跨章时主角就应显示在本章第一关）。
        // 走位这里**不能**回落 index 0：那会把主角瞬移到「章节第一个点」再跑向下一关，
        // 玩家看到的就是「从章节初始位置跑过去」。起点不属于本章时直接放弃走位。
        private Vector2 ResolveStagePlayerPosition(uint stageId)
        {
            if (stageMapVisual == null || stageMapVisual.RoleCoordinates.Length == 0) return Vector2.zero;
            int index = store.Stages.ToList().FindIndex(value => value.Id == stageId);
            if (index < 0) return Vector2.zero;
            index = Mathf.Clamp(index, 0, stageMapVisual.RoleCoordinates.Length - 1);
            return stageMapVisual.RoleCoordinates[index] + new Vector2(0f, 33f);
        }

        /// <summary>
        /// 连战走位：对齐 Cocos FuBenDetailUI:ModelMove —— 播跑步动画 + MoveTo(2s) 到下一关点，
        /// 到位后切回站立动画。原版镜头是移动结束后以恒速 500px/s 追过去，这里改为逐帧跟随
        /// 主角（用户口径：镜头平滑跟随）。
        /// </summary>
        public IEnumerator PlayStageWalk(uint toStageId, float duration)
        {
            if (!stageWalking || stageMapVisual == null || stagePlayerModel == null)
            {
                stageWalking = false;
                yield break;
            }
            Vector2 to = ResolveStagePlayerPosition(toStageId);
            if (to == Vector2.zero)
            {
                stageWalking = false;
                yield break;
            }
            stagePlayerModel.gameObject.SetActive(true);
            bool loaded = stagePlayerModel.Load(player.Model == 4, true, to.x < stageWalkFrom.x);
            stagePlayerModel.gameObject.SetActive(loaded);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                Vector2 position = Vector2.Lerp(stageWalkFrom, to, Mathf.Clamp01(elapsed / duration));
                ApplyStagePlayerPosition(position);
                ApplyStageCameraForPlayer(position);
                yield return null;
            }
            ApplyStagePlayerPosition(to);
            ApplyStageCameraForPlayer(to);
            stageWalking = false;
            stagePlayerModel.gameObject.SetActive(stagePlayerModel.Load(player.Model == 4, false, false));
        }

        private void PositionStageCamera(WorldMapVisualDefinition map)
        {
            // 连战走位进行中：镜头由 PlayStageWalk 逐帧跟随主角
            if (stageWalking) return;
            if (Find(stageView, "Layer/ScrollPanel") == null) return;
            if (map == null || map.RoleCoordinates.Length == 0) return;
            int currentIndex = store.Stages.ToList().FindIndex(value => value.Id == store.CurrentStageId);
            if (currentIndex < 0) currentIndex = 0;
            currentIndex = Mathf.Clamp(currentIndex, 0, map.RoleCoordinates.Length - 1);
            // 视角机制：以主角为中心（不再使用 camera_coor 关键帧插值）。
            // 与 RenderStagePlayer 同一基准：_myNode:setPosition(x, y+33)。
            ApplyStageCameraForPlayer(map.RoleCoordinates[currentIndex] + new Vector2(0f, 33f));
        }

        private void ApplyStageCameraForPlayer(Vector2 playerPosition)
        {
            if (stageMapVisual == null) return;
            ApplyStageCameraScroll(ComputeStageCameraScroll(stageMapVisual, playerPosition));
        }

        private Vector2 ComputeStageCameraScroll(WorldMapVisualDefinition map, Vector2 playerPosition)
        {
            RectTransform root = stageView.GameObject.transform as RectTransform;
            float viewWidth = root != null && root.rect.width > 0f ? root.rect.width : 1334f;
            float viewHeight = root != null && root.rect.height > 0f ? root.rect.height : 750f;
            float contentWidth = map.Size.x * (750f / 1080f);
            float contentHeight = map.Size.y * (750f / 1080f);
            float scrollX = Mathf.Clamp(playerPosition.x - viewWidth * .5f, 0f, Mathf.Max(0f, contentWidth - viewWidth));
            float scrollY = Mathf.Clamp(playerPosition.y - viewHeight * StageCameraVerticalAnchor, 0f,
                Mathf.Max(0f, contentHeight - viewHeight));
            return new Vector2(scrollX, scrollY);
        }

        private void ApplyStageCameraScroll(Vector2 scroll)
        {
            RectTransform panel = Find(stageView, "Layer/ScrollPanel")?.GetComponent<RectTransform>();
            if (panel == null) return;
            panel.anchoredPosition = new Vector2(-scroll.x, -scroll.y);
        }

        // 旧的 camera_coor 关键帧插值：视角改为“以主角为中心”后不再被调用，保留便于回退。
        private static float FindStageCameraY(float x, IReadOnlyList<Vector2> coordinates)
        {
            if (coordinates == null || coordinates.Count == 0) return 0f;
            if (x <= coordinates[0].x) return coordinates[0].y;
            for (int index = 0; index < coordinates.Count - 1; index++)
            {
                Vector2 current = coordinates[index];
                Vector2 next = coordinates[index + 1];
                if (x < current.x || x > next.x) continue;
                float t = Mathf.InverseLerp(current.x, next.x, x);
                return Mathf.Lerp(current.y, next.y, t);
            }
            return coordinates[coordinates.Count - 1].y;
        }

        private void RenderMonsterModel(Transform host, uint stageId)
        {
            Transform old = host.Find("RuntimeMonster");
            if (!WorldVisualCatalog.TryGetStage(stageId, out WorldStageVisualDefinition visual)
                || visual.MonsterPicture <= 0)
            {
                if (old != null) old.gameObject.SetActive(false);
                return;
            }
            GameObject value = old != null ? old.gameObject
                : new GameObject("RuntimeMonster", typeof(RectTransform));
            RectTransform rect = value.GetComponent<RectTransform>();
            rect.SetParent(host, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, -85f);
            rect.sizeDelta = Vector2.zero;
            rect.localScale = Vector3.one * visual.MonsterScale;
            UnityNativeHeroPreviewAnimation player = value.GetComponent<UnityNativeHeroPreviewAnimation>()
                ?? value.AddComponent<UnityNativeHeroPreviewAnimation>();
            bool loaded = player.LoadFormationAction(visual.MonsterPicture, 0);
            value.SetActive(loaded);
            if (!loaded) return;
            rect.SetAsFirstSibling();
            // Use a stable upper bound for all idle frames, not the current frame.
            // Keep the star offsets authored in the prefab when moving the label.
            var label = host.Find("Text_name") as RectTransform;
            if (label == null) return;
            if (!monsterPoseTops.TryGetValue(visual.MonsterPicture, out float poseTop))
                monsterPoseTops.Add(visual.MonsterPicture, poseTop = player.MeasurePoseTop());
            float top = rect.localPosition.y + poseTop * rect.localScale.y;
            float shift = top + 9f - (label.localPosition.y + label.rect.yMin);
            label.localPosition += Vector3.up * shift;
            for (int i = 0; i < 3; i++)
            {
                Transform bright = host.Find("laingxing_" + i);
                Transform dark = host.Find("anxing_" + i);
                if (bright != null) bright.localPosition += Vector3.up * shift;
                if (dark != null) dark.localPosition += Vector3.up * shift;
            }
        }

        private void Bind(UnityUiView view, string path, Action action, bool createCanvasProxy = false,
            bool trackEmbeddedSurface = false)
        {
            GameObject target = Require(view, path);
            Button button = target.GetComponent<Button>() ?? target.AddComponent<Button>();
            Transform existingSurface = target.transform.Find("RuntimeHitSurface");
            Image surface;
            if (existingSurface == null)
            {
                GameObject surfaceObject = new GameObject("RuntimeHitSurface", typeof(RectTransform),
                    typeof(CanvasRenderer), typeof(Image), typeof(Button));
                RectTransform surfaceRect = surfaceObject.GetComponent<RectTransform>();
                surfaceRect.SetParent(target.transform, false);
                surfaceRect.anchorMin = Vector2.zero;
                surfaceRect.anchorMax = Vector2.one;
                surfaceRect.offsetMin = surfaceRect.offsetMax = Vector2.zero;
                surface = surfaceObject.GetComponent<Image>();
            }
            else surface = existingSurface.GetComponent<Image>();
            surface.color = new Color(1f, 1f, 1f, 0.001f);
            surface.enabled = false;
            surface.enabled = true;
            surface.canvasRenderer.cullTransparentMesh = false;
            surface.raycastTarget = true;
            surface.SetAllDirty();
            Canvas surfaceCanvas = surface.canvas;
            if (surfaceCanvas != null)
            {
                GraphicRegistry.RegisterGraphicForCanvas(surfaceCanvas, surface);
                GraphicRegistry.RegisterRaycastGraphicForCanvas(surfaceCanvas, surface);
            }
            surface.transform.SetAsLastSibling();
            button.targetGraphic = surface;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => action());
            Button surfaceButton = surface.GetComponent<Button>() ?? surface.gameObject.AddComponent<Button>();
            surfaceButton.targetGraphic = surface;
            surfaceButton.interactable = true;
            surfaceButton.onClick.RemoveAllListeners();
            surfaceButton.onClick.AddListener(() => action());
            if (createCanvasProxy)
                interactionButtons[path] = CreateCanvasProxy(view, target, path, action);
            else if (trackEmbeddedSurface)
            {
                interactionButtons[path] = surfaceButton;
                Transform staleProxy = view.GameObject.transform.Find(
                    "RuntimeInteraction_" + path.Replace('/', '_'));
                if (staleProxy != null) staleProxy.gameObject.SetActive(false);
            }
        }

        private static Button CreateCanvasProxy(UnityUiView view, GameObject target, string path, Action action)
        {
            Canvas.ForceUpdateCanvases();
            RectTransform targetRect = target.transform as RectTransform;
            RectTransform viewRect = view.GameObject.transform as RectTransform;
            if (targetRect == null || viewRect == null) return target.GetComponent<Button>();
            string name = "RuntimeInteraction_" + path.Replace('/', '_');
            Transform existing = view.GameObject.transform.Find(name);
            GameObject proxy = existing != null ? existing.gameObject
                : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            RectTransform rect = proxy.GetComponent<RectTransform>();
            rect.SetParent(viewRect, false);
            UpdateCanvasProxyRect(viewRect, targetRect, rect);
            Image image = proxy.GetComponent<Image>();
            image.color = new Color(1f, 1f, 1f, .001f);
            image.enabled = false;
            image.enabled = true;
            image.raycastTarget = true;
            image.canvasRenderer.cullTransparentMesh = false;
            image.SetAllDirty();
            Canvas canvas = image.canvas;
            if (canvas != null)
            {
                GraphicRegistry.RegisterGraphicForCanvas(canvas, image);
                GraphicRegistry.RegisterRaycastGraphicForCanvas(canvas, image);
            }
            Button proxyButton = proxy.GetComponent<Button>();
            proxyButton.targetGraphic = image;
            proxyButton.interactable = true;
            proxyButton.onClick.RemoveAllListeners();
            proxyButton.onClick.AddListener(() => action());
            proxy.transform.SetAsLastSibling();
            return proxyButton;
        }

        private static void UpdateCanvasProxyRect(RectTransform viewRect, RectTransform targetRect, RectTransform proxyRect)
        {
            Vector3[] corners = new Vector3[4];
            targetRect.GetWorldCorners(corners);
            Vector3 min = viewRect.InverseTransformPoint(corners[0]);
            Vector3 max = viewRect.InverseTransformPoint(corners[2]);
            proxyRect.anchorMin = proxyRect.anchorMax = proxyRect.pivot = new Vector2(.5f, .5f);
            proxyRect.anchoredPosition = new Vector2((min.x + max.x) * .5f, (min.y + max.y) * .5f);
            proxyRect.sizeDelta = new Vector2(Mathf.Abs(max.x - min.x), Mathf.Abs(max.y - min.y));
        }

        public void RefreshInteractionButtons()
        {
            if (!mapView.GameObject.activeInHierarchy) return;
            Canvas.ForceUpdateCanvases();
            RectTransform viewRect = mapView.GameObject.transform as RectTransform;
            foreach (KeyValuePair<string, Button> entry in interactionButtons)
            {
                Button button = entry.Value;
                Image image = button?.targetGraphic as Image;
                if (image == null) continue;
                RectTransform targetRect = Find(mapView, entry.Key)?.transform as RectTransform;
                RectTransform proxyRect = button.transform as RectTransform;
                if (targetRect != null && proxyRect != null)
                {
                    if (proxyRect.parent == targetRect)
                    {
                        // Embedded hit surfaces already inherit the visible button's
                        // transform. Converting their corners into map-root space a
                        // second time moves the real raycast point off screen.
                        proxyRect.anchorMin = Vector2.zero;
                        proxyRect.anchorMax = Vector2.one;
                        proxyRect.offsetMin = Vector2.zero;
                        proxyRect.offsetMax = Vector2.zero;
                        proxyRect.localScale = Vector3.one;
                    }
                    else if (viewRect != null)
                        UpdateCanvasProxyRect(viewRect, targetRect, proxyRect);
                }
                // Dynamic stage nodes and boxes are rebuilt after these proxies.
                // Keep the player-facing utility hit targets on top each frame.
                button.transform.SetAsLastSibling();
                image.enabled = false;
                image.enabled = true;
                image.raycastTarget = true;
                image.canvasRenderer.cullTransparentMesh = false;
                image.SetAllDirty();
                Canvas canvas = image.canvas;
                if (canvas == null) continue;
                GraphicRegistry.RegisterGraphicForCanvas(canvas, image);
                GraphicRegistry.RegisterRaycastGraphicForCanvas(canvas, image);
            }
        }

        private void Mark(string controlId) => validationControl?.Invoke(controlId);

        private static void SetButtonLabel(UnityUiView view, string path, string value)
        {
            Text label = Find(view, path + "/Text")?.GetComponent<Text>()
                ?? Find(view, path)?.GetComponentInChildren<Text>(true);
            if (label != null) label.text = value;
        }

        private static void SetText(UnityUiView view, string path, string value)
        {
            Text label = Find(view, path)?.GetComponent<Text>();
            if (label != null) label.text = value ?? string.Empty;
        }

        private static void SetActive(UnityUiView view, string path, bool active)
        {
            GameObject target = Find(view, path);
            if (target != null) target.SetActive(active);
        }

        private static Sprite LoadRuntimeSprite(string resourcePath)
        {
            if (string.IsNullOrEmpty(resourcePath)) return null;
            if (RuntimeSprites.TryGetValue(resourcePath, out Sprite cached)) return cached;
            Sprite sprite = ProjectX.Foundation.ResourceLoader.Load<Sprite>(resourcePath);
            if (sprite == null)
            {
                Texture2D texture = ProjectX.Foundation.ResourceLoader.Load<Texture2D>(resourcePath);
                if (texture != null)
                    sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                        new Vector2(0.5f, 0.5f), 100f);
            }
            RuntimeSprites[resourcePath] = sprite;
            return sprite;
        }

        private static GameObject Require(UnityUiView view, string path) => Find(view, path)
            ?? throw new InvalidOperationException($"World UI node was not found: {path}");

        private static GameObject Find(UnityUiView view, string path) => WorldNodeIds.Get(view, path);

        private static void SetNamedText(Transform root, string name, string value)
        {
            foreach (Text text in root.GetComponentsInChildren<Text>(true))
                if (text.gameObject.name == name) text.text = value ?? string.Empty;
        }


    }
}
