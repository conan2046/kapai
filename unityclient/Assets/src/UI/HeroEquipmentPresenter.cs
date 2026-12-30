using System;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    internal static class HeroEquipmentNodeIds
    {
        public static GameObject Get(UnityUiView view, string path) => view?.FindNode(path);
    }

    public sealed partial class HeroEquipmentPresenter : IDisposable
    {
        private readonly struct DisplayRecord
        {
            public DisplayRecord(HeroEquipmentRecord equipment)
            {
                Kind = HeroEquipmentKind.Equipment; Equipment = equipment; FaBao = default;
            }
            public DisplayRecord(FaBaoRecord faBao)
            {
                Kind = HeroEquipmentKind.FaBao; Equipment = default; FaBao = faBao;
            }
            public HeroEquipmentKind Kind { get; }
            public HeroEquipmentRecord Equipment { get; }
            public FaBaoRecord FaBao { get; }
            public uint Uid => Kind == HeroEquipmentKind.Equipment ? Equipment.Uid : FaBao.Uid;
            public int FormationPosition => Kind == HeroEquipmentKind.Equipment ? Equipment.FormationPosition : FaBao.FormationPosition;
            public int Slot => Kind == HeroEquipmentKind.Equipment ? Equipment.Slot : FaBao.Slot;
            public uint Experience => Kind == HeroEquipmentKind.Equipment ? Equipment.Experience : FaBao.Experience;
            public EquipmentDefinition Definition => Kind == HeroEquipmentKind.Equipment ? Equipment.Definition : FaBao.Definition;
            public int StrengthLevel => Kind == HeroEquipmentKind.Equipment ? Equipment.GetLevel(1) : FaBao.GetLevel(5);
            public int RefineLevel => Kind == HeroEquipmentKind.Equipment ? Equipment.GetLevel(2) : FaBao.GetLevel(6);
            public long StrengthBonus(int attribute)
            {
                if (Kind == HeroEquipmentKind.Equipment) return Equipment.StrengthAttributeValue;
                int[] pair = Definition.GetPrimaryStrengthAttribute();
                return pair.Length >= 2 && pair[0] == attribute ? (long)pair[1] * StrengthLevel : 0;
            }
        }

        private readonly struct DisplayPair
        {
            public DisplayPair(DisplayRecord first, DisplayRecord second, bool hasSecond)
            { First = first; Second = second; HasSecond = hasSecond; }
            public DisplayRecord First { get; }
            public DisplayRecord Second { get; }
            public bool HasSecond { get; }
        }

        private readonly UnityUiView listView;
        private readonly UnityUiView detailView;
        private readonly UnityUiView changeView;
        private readonly UnityUiView cultivateView;
        private readonly UnityUiView strengthView;
        private readonly UnityUiView refineView;
        private readonly UnityUiView awakenView;
        private readonly UnityUiView divineView;
        private readonly UnityUiView autoRefineView;
        private readonly UnityUiView exchangeView;
        private readonly UnityUiView autoStarView;
        private readonly UnityUiView autoDivineView;
        private readonly UnityUiView divineEffectView;
        private readonly UnityUiView faBaoStrengthView;
        private readonly UnityUiView faBaoRefineView;
        private readonly UnityUiView faBaoMaterialChooserView;
        private readonly HeroEquipmentStore equipment;
        private readonly FaBaoStore faBao;
        private readonly BagStore bag;
        private readonly EquipmentCatalog catalog;
        private readonly CurrencyStore currencies;
        private readonly IUiResourceProvider resources;
        private readonly Action<uint, int> wearEquipment;
        private readonly Action<uint, int> takeOffEquipment;
        private readonly Action<uint> toggleAffixLock;
        private readonly Action<uint, int, uint, uint> rerollAffix;
        private readonly Action<uint> strengthEquipment;
        private readonly Action<uint> strengthFiveEquipment;
        private readonly Action<int> strengthAllEquipment;
        private readonly Action<uint, int, int> refineEquipment;
        private readonly Action<uint, int[], int[]> autoRefineEquipment;
        private readonly Action<uint> awakenEquipment;
        private readonly Action<uint> divineEquipment;
        private readonly Action<uint, int> wearFaBao;
        private readonly Action<uint> takeOffFaBao;
        private readonly Action<uint, uint[]> strengthFaBao;
        private readonly Action<uint, int> refineFaBao;
        private readonly Action<int, HeroEquipmentKind> showCultivationFrame;
        private readonly Func<int> getPlayerLevel;
        private readonly Func<uint, HeroEquipmentKind, int, bool> canCultivate;
        private readonly Transform redDotTemplate;
        public uint SelectedUid => selected.Uid;
        public HeroEquipmentKind SelectedKind => selected.Kind;
        private readonly Dictionary<Transform, DisplayRecord> boundListCells = new Dictionary<Transform, DisplayRecord>();
        public void ApplyRedDots()
        {
            foreach (var entry in boundListCells)
            {
                if (entry.Key == null || !entry.Key.gameObject.activeInHierarchy) continue;
                ApplyListCellRedDot(entry.Key, entry.Value);
            }
            Button[] actions = { strengthOnceButton, refineOnceButton, awakenOnceButton, divineOnceButton };
            for (int mode = 0; mode < 4; mode++) RedDotVisual.Set(actions[mode]?.transform,
                canCultivate?.Invoke(selected.Uid, selected.Kind, mode) == true, redDotTemplate);
            RedDotVisual.Set(HeroEquipmentNodeIds.Get(faBaoStrengthView, "Layer/fabaoqianghuaUI/qianghua/qianghuaxiaohao/qianghuaBtn")?.transform,
                canCultivate?.Invoke(selected.Uid, HeroEquipmentKind.FaBao, 0) == true, redDotTemplate);
            RedDotVisual.Set(HeroEquipmentNodeIds.Get(faBaoRefineView, "Layer/fabaojuexing_layer/juexing/jinglianxiaohao/Btn_shenzhu")?.transform,
                canCultivate?.Invoke(selected.Uid, HeroEquipmentKind.FaBao, 1) == true, redDotTemplate);
        }
        private readonly Func<int, int> getHeroAtDisplayPosition;
        private Text buildRecommendationText;
        private readonly Action<string> showFeedback;
        private readonly VirtualList<DisplayPair> list;
        private readonly VirtualList<DisplayPair> changeList;
        private VirtualList<string> divineEffects;
        private readonly Text number;
        private readonly GameObject emptyState;
        private readonly GameObject recycleButton;
        private readonly HashSet<uint> dismantleSelection = new HashSet<uint>();
        private bool dismantling;
        public Action<uint[]> PreviewDismantle { get; set; }

        public void FinishDismantle()
        {
            dismantling = false;
            dismantleSelection.Clear();
        }

        private void OnRecycle()
        {
            if (dismantling && dismantleSelection.Count != 0)
            {
                PreviewDismantle?.Invoke(dismantleSelection.OrderBy(uid => uid).ToArray());
                return;
            }
            dismantling = !dismantling;
            if (dismantling) showFeedback("请选择至多5件未穿戴、未锁定的装备");
            Render();
        }

        private void ToggleDismantle(DisplayRecord item)
        {
            if (item.FormationPosition != 0 || item.Equipment.Protected)
            {
                showFeedback(item.Equipment.Favorite ? "已收藏，请先在装备详情取消收藏" :
                    item.Equipment.PendingSlot != 0 ? "请先在词条页选择重铸结果" : "请先卸下装备并解除词条锁定");
                return;
            }
            if (!dismantleSelection.Remove(item.Uid))
            {
                if (dismantleSelection.Count >= 5) { showFeedback("每次最多分解5件装备"); return; }
                dismantleSelection.Add(item.Uid);
            }
            Render();
        }

        private readonly GameObject hideWornToggle;
        private readonly Text detailName;
        private readonly Text detailDescription;
        private readonly Text detailBaseAttribute;
        private readonly Text detailStrength;
        private readonly Text detailRefine;
        private readonly Image detailIcon;
        private readonly Image detailQualityFrame;
        private readonly Button wearButton;
        private readonly Button takeOffButton;
        private readonly Button strengthButton;
        private readonly Button strengthOnceButton;
        private readonly Button refineOnceButton;
        private readonly Button awakenOnceButton;
        private readonly Button divineOnceButton;
        private readonly List<DisplayRecord> items = new List<DisplayRecord>();
        private readonly List<DisplayPair> rows = new List<DisplayPair>();
        private readonly List<CultivationEffect> cultivationEffects = new List<CultivationEffect>();
        private DisplayRecord selected;
        private DisplayRecord changeCurrent;
        private bool returnToListOnDetailClose = true;
        private bool detailFromHeroSlot;
        private HeroEquipmentKind activeKind = HeroEquipmentKind.Equipment;
        private int formationPosition = 1;
        private int missingIconCount;
        private bool hideWorn;
        private bool changeHideWorn;
        private bool changeHasCurrentEquipped;
        private int autoRefineLevels = 1;
        private int activeCultivationMode = -1;

        public HeroEquipmentKind ActiveKind => activeKind;
        public int ActiveFormationPosition => formationPosition;
        public int ActiveCultivationFormationPosition => selected.Kind == HeroEquipmentKind.Equipment
            ? selected.FormationPosition : formationPosition;
        private readonly List<FaBaoRecord> selectedFaBaoMaterials = new List<FaBaoRecord>();
        private readonly bool cultivationOnly;

        public HeroEquipmentPresenter(UnityUiView listView, UnityUiView detailView, UnityUiView changeView,
            UnityUiView cultivateView, UnityUiView strengthView, UnityUiView refineView,
            UnityUiView awakenView, UnityUiView divineView,
            UnityUiView autoRefineView, UnityUiView exchangeView, UnityUiView autoStarView,
            UnityUiView autoDivineView, UnityUiView divineEffectView,
            UnityUiView faBaoStrengthView, UnityUiView faBaoRefineView, UnityUiView faBaoMaterialChooserView,
            HeroEquipmentStore equipment, FaBaoStore faBao, BagStore bag,
            EquipmentCatalog catalog, CurrencyStore currencies, IUiResourceProvider resources,
            Action<uint, int> wearEquipment, Action<uint, int> takeOffEquipment,
            Action<uint> toggleAffixLock, Action<uint, int, uint, uint> rerollAffix,
            Action<uint> strengthEquipment, Action<uint> strengthFiveEquipment, Action<int> strengthAllEquipment,
            Action<uint, int, int> refineEquipment, Action<uint, int[], int[]> autoRefineEquipment,
            Action<uint> awakenEquipment, Action<uint> divineEquipment,
            Action<uint, int> wearFaBao, Action<uint> takeOffFaBao,
            Action<uint, uint[]> strengthFaBao, Action<uint, int> refineFaBao,
            Action<int, HeroEquipmentKind> showCultivationFrame,
            Func<int> getPlayerLevel, Func<int, int> getHeroAtDisplayPosition, Action<string> showFeedback,
            bool cultivationOnly = false, Func<uint, HeroEquipmentKind, int, bool> canCultivate = null, Transform redDotTemplate = null)
        {
            this.cultivationOnly = cultivationOnly;
            this.canCultivate = canCultivate;
            this.redDotTemplate = redDotTemplate;
            this.listView = listView;
            this.detailView = detailView;
            this.changeView = changeView;
            this.cultivateView = cultivateView ?? throw new ArgumentNullException(nameof(cultivateView));
            this.strengthView = strengthView ?? throw new ArgumentNullException(nameof(strengthView));
            this.refineView = refineView ?? throw new ArgumentNullException(nameof(refineView));
            this.awakenView = awakenView ?? throw new ArgumentNullException(nameof(awakenView));
            this.divineView = divineView ?? throw new ArgumentNullException(nameof(divineView));
            this.autoRefineView = autoRefineView;
            this.exchangeView = exchangeView;
            this.autoStarView = autoStarView;
            this.autoDivineView = autoDivineView;
            this.divineEffectView = divineEffectView;
            this.faBaoStrengthView = faBaoStrengthView ?? throw new ArgumentNullException(nameof(faBaoStrengthView));
            this.faBaoRefineView = faBaoRefineView ?? throw new ArgumentNullException(nameof(faBaoRefineView));
            this.faBaoMaterialChooserView = faBaoMaterialChooserView;
            this.equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
            this.faBao = faBao ?? throw new ArgumentNullException(nameof(faBao));
            this.bag = bag ?? throw new ArgumentNullException(nameof(bag));
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            this.currencies = currencies ?? throw new ArgumentNullException(nameof(currencies));
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            this.wearEquipment = wearEquipment;
            this.takeOffEquipment = takeOffEquipment;
            this.toggleAffixLock = toggleAffixLock;
            this.rerollAffix = rerollAffix;
            this.getHeroAtDisplayPosition = getHeroAtDisplayPosition;
            this.strengthEquipment = strengthEquipment;
            this.strengthFiveEquipment = strengthFiveEquipment;
            this.strengthAllEquipment = strengthAllEquipment;
            this.refineEquipment = refineEquipment;
            this.autoRefineEquipment = autoRefineEquipment;
            this.awakenEquipment = awakenEquipment;
            this.divineEquipment = divineEquipment;
            this.wearFaBao = wearFaBao;
            this.takeOffFaBao = takeOffFaBao;
            this.strengthFaBao = strengthFaBao;
            this.refineFaBao = refineFaBao;
            this.showCultivationFrame = showCultivationFrame;
            this.getPlayerLevel = getPlayerLevel ?? throw new ArgumentNullException(nameof(getPlayerLevel));
            this.showFeedback = showFeedback;

            if (!cultivationOnly)
            {
                GameObject viewport = Require(listView, "Layer/zhuangbeibeibaoUI/TableView");
                GameObject template = Require(listView, "Layer/zhuangbeibeibaoUI/ItemList");
                float height = Mathf.Max(120f, template.GetComponent<RectTransform>().rect.height);
                list = new VirtualList<DisplayPair>(viewport, template, height, BindRow);
                GameObject changeViewport = Require(changeView, "Layer/Popup/TableView");
                GameObject changeTemplate = Require(changeView, "Layer/ItemList");
                float changeHeight = Mathf.Max(120f, changeTemplate.GetComponent<RectTransform>().rect.height);
                changeList = new VirtualList<DisplayPair>(changeViewport, changeTemplate, changeHeight, BindChangeRow);
                RequireButton(changeView, "Layer/Popup/Btn_close").onClick.AddListener(() => changeView.SetVisible(false));
                number = RequireText(listView, "Layer/zhuangbeibeibaoUI/Number");
                emptyState = Require(listView, "Layer/zhuangbeibeibaoUI/Point");
                recycleButton = Require(listView, "Layer/zhuangbeibeibaoUI/recycle");
                EnsureClickable(recycleButton.transform).onClick.AddListener(OnRecycle);
                Require(listView, "Layer/zhuangbeibeibaoUI/cell").SetActive(false);
                hideWornToggle = Require(listView, "Layer/zhuangbeibeibaoUI/CheckBox");
                Toggle hideWorn = hideWornToggle.GetComponent<Toggle>();
                if (hideWorn != null)
                {
                    hideWorn.isOn = false;
                    hideWorn.onValueChanged.RemoveAllListeners();
                    hideWorn.onValueChanged.AddListener(value =>
                    {
                        this.hideWorn = value;
                        Render();
                    });
                }
                Toggle changeFilter = Require(changeView, "Layer/Popup/CheckBox").GetComponent<Toggle>();
                if (changeFilter != null)
                {
                    changeFilter.isOn = false;
                    changeFilter.onValueChanged.RemoveAllListeners();
                    changeFilter.onValueChanged.AddListener(value =>
                    {
                        changeHideWorn = value;
                        RenderChange();
                    });
                }
            }
            if (!cultivationOnly)
            {
                detailName = RequireText(detailView, "Layer/zhuangbeiInfoUI/zhuangbei/Namebg/Name");
            detailDescription = RequireText(detailView, "Layer/zhuangbeiInfoUI/zhuangbei/zhuangbeimiaoshu/Content");
            detailBaseAttribute = RequireText(detailView, "Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/jichushuxing/Atrribute_1/Value");
            detailStrength = RequireText(detailView, "Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/qianghuashuxing/Level/Value");
            detailRefine = RequireText(detailView, "Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/jinglianshuxing/Level/Value");
            Transform detailIconHost = Require(detailView, "Layer/zhuangbeiInfoUI/zhuangbei/Node").transform;
            detailQualityFrame = EnsureDetailQualityFrame(detailIconHost);
            detailIcon = EnsureDetailIcon(detailIconHost);
            wearButton = RequireButton(detailView, "Layer/zhuangbeiInfoUI/zhuangbei/caozuo/Btn_genghuan");
                takeOffButton = RequireButton(detailView, "Layer/zhuangbeiInfoUI/zhuangbei/caozuo/Btn_xiexia");
                strengthButton = RequireButton(detailView, "Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/qianghuashuxing/Btn_qianghua");
            }
            strengthOnceButton = RequireButton(strengthView, "Layer/zhuangbeiqianghuaUI/qianghua/qianghuaxiaohao/qianghuaBtn");
            refineOnceButton = RequireButton(refineView, "Layer/zhuangbeijinglianUI/jinglian/jinglianxiaohao/jinglianyijiBtn");
            awakenOnceButton = RequireButton(awakenView, "Layer/zhuangbeijuexingUI/juexing/juexingxiaohao/yijianjinglianBtn");
            divineOnceButton = RequireButton(divineView, "Layer/zhuangbeijuexingUI/shenzhu/juexingxiaohao/Btn_shenzhu");
            GameObject strengthFive = HeroEquipmentNodeIds.Get(strengthView, "Layer/zhuangbeiqianghuaUI/qianghua/qianghuaxiaohao/qianghua5Btn");
            if (strengthFive != null) strengthFive.SetActive(true);
            cultivateView.SetVisible(false);
            strengthView.SetVisible(false);
            refineView.SetVisible(false);
            awakenView.SetVisible(false);
            divineView.SetVisible(false);
            autoRefineView?.SetVisible(false);
            exchangeView?.SetVisible(false);
            autoStarView?.SetVisible(false);
            autoDivineView?.SetVisible(false);
            divineEffectView?.SetVisible(false);
            changeView?.SetVisible(false);
            Button close = cultivationOnly ? null : RequireButton(detailView, "Layer/zhuangbeiInfoUI/Popup/Btn_close");
            if (close != null) close.onClick.RemoveAllListeners();
            if (close != null) close.onClick.AddListener(() =>
            {
                HideDetails();
                listView?.SetVisible(returnToListOnDetailClose);
            });
            ConfigureCultivationButtons();
            if (!cultivationOnly)
            {
                ConfigureDetailListLayout();
                ConfigureBuildRecommendation();
                ConfigureSecondaryControls();
            }
            ConfigureAutoRefineControls();
            ConfigureCultivationEffects();

            equipment.Changed += Render;
            faBao.Changed += Render;
            bag.Changed += Render;
            currencies.Changed += Render;
            if (!cultivationOnly) Render();
        }

        public int ItemCount => items.Count;
        public int MissingIconCount => missingIconCount;
        public bool IsDetailVisible => detailView?.GameObject.activeSelf == true;
        public bool ReturnsToListOnDetailClose => returnToListOnDetailClose;
        public bool CultivationEffectsReady => cultivationEffects.Count == 9
            && cultivationEffects.All(value => value != null && value.Animator.runtimeAnimatorController != null
                && value.Visual != null);
        public bool HasActiveCultivationEffect => cultivationEffects.Any(value => value != null
            && value.Host.activeSelf && value.Visual.enabled);
        public bool IsCultivationSubviewExclusive(int mode)
        {
            if (!cultivateView.GameObject.activeSelf || activeCultivationMode != mode || mode < 0 || mode > 4)
                return false;
            bool[] active =
            {
                strengthView.GameObject.activeSelf,
                refineView.GameObject.activeSelf,
                awakenView.GameObject.activeSelf,
                divineView.GameObject.activeSelf,
                AffixPage.gameObject.activeSelf
            };
            return active.Count(value => value) == 1 && active[mode];
        }
        public bool IsStrengthAllVisible => HeroEquipmentNodeIds.Get(cultivateView,
            "Layer/zhuangbeiyangchengUI/zhuangbei/Btn_yijianqianghua")?.activeSelf == true;

        public bool AreCultivationAttributesBound(int mode)
        {
            UnityUiView view = mode == 1 ? refineView : mode == 2 ? awakenView : mode == 3 ? divineView : null;
            string templatePath = mode == 1
                ? "Layer/zhuangbeijinglianUI/jinglian/jichushuxing/ListView/Panel_1"
                : mode == 2
                    ? "Layer/zhuangbeijuexingUI/juexing/jichushuxing/ListView/Panel_1"
                    : "Layer/zhuangbeijuexingUI/shenzhu/jichushuxing/ListView/Panel_1";
            Transform template = HeroEquipmentNodeIds.Get(view, templatePath)?.transform;
            if (template?.parent == null) return false;
            Transform[] rows = template.parent.Cast<Transform>()
                .Where(value => value.gameObject.activeInHierarchy
                    && (value == template || value.name.StartsWith("RuntimeCultivationAttribute_", StringComparison.Ordinal)))
                .ToArray();
            return rows.Length > 0 && rows.All(row =>
            {
                string name = row.Find("Value_0")?.GetComponent<Text>()?.text;
                string current = row.Find("Value_1")?.GetComponent<Text>()?.text;
                return !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(current)
                    && current != "123456789";
            });
        }

        public Button GetListItemAction(uint uid)
        {
            Transform cell = listView.GameObject.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(value => value.name == $"EquipmentCell_{uid}" || value.name == $"FaBaoCell_{uid}");
            return cell?.GetComponent<Button>();
        }

        public Button GetListCultivateAction(uint uid)
            => GetListItemAction(uid)?.transform.Find("Btn_yangcheng")?.GetComponent<Button>();

        public Button GetCultivationTargetAction(uint uid)
        {
            Transform marker = cultivateView.GameObject.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(value => value.name == $"StrengthTargetUid_{uid}");
            return marker?.parent?.GetComponent<Button>();
        }

        public void Show(int selectedFormationPosition, HeroEquipmentKind kind = HeroEquipmentKind.Equipment)
        {
            formationPosition = Mathf.Clamp(selectedFormationPosition, 1, 5);
            activeKind = kind;
            FinishDismantle();
            selected = default;
            returnToListOnDetailClose = true;
            detailFromHeroSlot = false;
            HideDetails();
            Render();
            listView.SetVisible(true);
        }

        public bool ShowSlot(int selectedFormationPosition, int slot, uint candidate = 0)
        {
            formationPosition = Mathf.Clamp(selectedFormationPosition, 1, 5);
            activeKind = slot <= 4 ? HeroEquipmentKind.Equipment : HeroEquipmentKind.FaBao;
            returnToListOnDetailClose = false;
            detailFromHeroSlot = true;
            Render();
            DisplayRecord item = items.FirstOrDefault(value =>
                value.FormationPosition == formationPosition && value.Slot == slot);
            bool equipped = item.Uid != 0;
            if (!equipped)
                item = activeKind == HeroEquipmentKind.Equipment
                    ? items.FirstOrDefault(value => value.FormationPosition == 0 && value.Slot == slot
                        && (candidate == 0 || value.Uid == candidate))
                    : items.FirstOrDefault(value => value.FormationPosition == 0);
            if (item.Uid == 0) return false;
            listView.SetVisible(false);
            if (equipped) ShowDetails(item);
            else ShowChange(item, false);
            return true;
        }

        public int RenderKind(HeroEquipmentKind kind)
        {
            activeKind = kind;
            detailFromHeroSlot = false;
            selected = default;
            HideDetails();
            Render();
            return items.Count;
        }

        public void HideDetails()
        {
            activeCultivationMode = -1;
            detailView?.SetVisible(false);
            changeView?.SetVisible(false);
            strengthView.SetVisible(false);
            refineView.SetVisible(false);
            awakenView.SetVisible(false);
            divineView.SetVisible(false);
            autoRefineView?.SetVisible(false);
            exchangeView?.SetVisible(false);
            autoStarView?.SetVisible(false);
            autoDivineView?.SetVisible(false);
            divineEffectView?.SetVisible(false);
            faBaoStrengthView.SetVisible(false);
            faBaoRefineView.SetVisible(false);
            faBaoMaterialChooserView?.SetVisible(false);
            SetAffixPageVisible(false);
            cultivateView.SetVisible(false);
        }

        public void ShowCultivationTab(int mode)
        {
            ShowCultivationTab(selected, mode);
        }

        private void ShowCultivationTab(DisplayRecord item, int mode)
        {
            if (item.Uid == 0) return;
            if (item.Kind == HeroEquipmentKind.FaBao)
            {
                if (mode == 1) ShowFaBaoRefine(item);
                else ShowFaBaoStrength(item);
                return;
            }
            if (mode == 4) ShowAffixPage(item);
            else if (mode == 1) ShowRefine(item);
            else if (mode == 2) ShowAwaken(item);
            else if (mode == 3) ShowDivine(item);
            else ShowStrength(item);
        }

        public void PlayCultivationSuccess(int operation)
        {
            int mode = operation == 13 ? 1 : operation == 14 ? 2 : operation == 15 ? 3 : 0;
            if (!cultivateView.GameObject.activeSelf || activeCultivationMode != mode) return;
            int effectIndex = mode + 1;
            if (mode == 3)
            {
                int currentLevel = selected.Equipment.GetLevel(4);
                effectIndex = currentLevel <= 0 ? 4 : 4 + ((currentLevel - 1) % 5);
            }
            ShowCultivationEffect(effectIndex);
        }

        public void Render()
        {
            if (cultivationOnly)
            {
                RefreshCultivationTarget();
                ApplyRedDots();
                return;
            }
            uint selectedUid = selected.Uid;
            HeroEquipmentKind selectedKind = selected.Kind;
            bool detailWasVisible = detailView.GameObject.activeSelf;
            int preservedCultivationMode = activeCultivationMode;
            items.Clear();
            if (activeKind == HeroEquipmentKind.Equipment)
                items.AddRange(equipment.Items
                    .Where(value => !hideWorn || value.FormationPosition == 0)
                    .Select(value => new DisplayRecord(value)));
            else
                items.AddRange(faBao.Items.Select(value => new DisplayRecord(value)));
            number.text = activeKind == HeroEquipmentKind.Equipment
                ? $"数量：{equipment.Count}/1000" : $"数量：{faBao.Count}/999";
            recycleButton.SetActive(activeKind == HeroEquipmentKind.Equipment);
            BindSalvageMenu();
            dismantleSelection.RemoveWhere(uid => !equipment.TryGet(uid, out var e) ||
                e.FormationPosition != 0 || e.Protected);
            recycleButton.GetComponentInChildren<Text>(true).text = !dismantling ? "分解"
                : dismantleSelection.Count == 0 ? "取消" : $"分解({dismantleSelection.Count})";
            hideWornToggle.SetActive(activeKind == HeroEquipmentKind.Equipment);
            emptyState.SetActive(items.Count == 0);
            missingIconCount = items.Count(IsMissing);
            Text emptyText = emptyState.GetComponentInChildren<Text>(true);
            if (emptyText != null) emptyText.text = activeKind == HeroEquipmentKind.Equipment
                ? "背包中还没有装备哦！" : "背包中还没有法宝哦！";
            rows.Clear();
            for (int index = 0; index < items.Count; index += 2)
                rows.Add(new DisplayPair(items[index], index + 1 < items.Count ? items[index + 1] : default,
                    index + 1 < items.Count));
            list.SetItems(rows);
            if (selectedUid > 0)
            {
                // An open formation detail follows its slot when a replacement arrives.
                bool followSlot = detailFromHeroSlot && detailWasVisible && preservedCultivationMode < 0;
                int index = followSlot
                    ? items.FindIndex(item => item.Kind == selectedKind && item.Slot == selected.Slot
                        && item.FormationPosition == formationPosition)
                    : items.FindIndex(item => item.Uid == selectedUid && item.Kind == selectedKind);
                if (followSlot && index < 0) HideDetails();
                // The bag can hide worn items while the enhancement panel still uses one.
                else if (index < 0 && preservedCultivationMode >= 0) RefreshCultivationTarget();
                if (index >= 0)
                {
                    bool preservedReturnTarget = returnToListOnDetailClose;
                    if (items[index].Kind == HeroEquipmentKind.FaBao && preservedCultivationMode >= 0)
                    {
                        selected = items[index];
                        ShowCultivationTab(preservedCultivationMode);
                    }
                    else if (preservedCultivationMode == 4) ShowAffixPage(items[index]);
                    else if (preservedCultivationMode == 3) ShowDivine(items[index]);
                    else if (preservedCultivationMode == 2) ShowAwaken(items[index]);
                    else if (preservedCultivationMode == 1) ShowRefine(items[index]);
                    else if (preservedCultivationMode == 0) ShowStrength(items[index]);
                    else if (detailWasVisible) ShowDetails(items[index]);
                    returnToListOnDetailClose = preservedReturnTarget;
                }
            }
            ApplyRedDots();
        }

        private void RefreshCultivationTarget()
        {
            if (activeCultivationMode < 0 || !cultivateView.GameObject.activeInHierarchy) return;
            if (TryResolveTarget(selected.Uid, selected.Kind, out var current))
                ShowCultivationTab(current, activeCultivationMode);
        }

        public void Dispose()
        {
            boundListCells.Clear();
            bag.Changed -= Render;
            currencies.Changed -= Render;
            if (equipment != null) equipment.Changed -= Render;
            if (faBao != null) faBao.Changed -= Render;
            list?.Dispose();
            changeList?.Dispose();
            divineEffects?.Dispose();
        }

        private void BindRow(RectTransform row, DisplayPair pair, int index)
        {
            Transform[] directChildren = row.Cast<Transform>().ToArray();
            Transform first = row.Find("Item1") ?? row.Find("Item_1")
                ?? directChildren.FirstOrDefault(IsBoundListCell);
            Transform second = row.Find("Item2") ?? row.Find("Item_2")
                ?? directChildren.Where(IsBoundListCell).Skip(1).FirstOrDefault();
            if (first == null)
            {
                string children = string.Join(",", row.Cast<Transform>().Select(value => value.name));
                string rowPath = row.name;
                for (Transform parent = row.parent; parent != null; parent = parent.parent)
                    rowPath = parent.name + "/" + rowPath;
                throw new InvalidOperationException(
                    $"Equipment list template Item1/Item_1 was not found; root={row.name}; children={children}; transformPath={rowPath}.");
            }
            BindCell(first, pair.First);
            if (second != null)
            {
                second.gameObject.SetActive(pair.HasSecond);
                if (pair.HasSecond) BindCell(second, pair.Second);
            }
            row.gameObject.name = $"{activeKind}_Row_{index}";
        }

        private static bool IsBoundListCell(Transform value) => value != null
            && (value.name.StartsWith("EquipmentCell_", StringComparison.Ordinal)
                || value.name.StartsWith("FaBaoCell_", StringComparison.Ordinal));

        private void BindCell(Transform cell, DisplayRecord item)
        {
            boundListCells[cell] = item;
            cell.gameObject.SetActive(true);
            cell.gameObject.name = $"{item.Kind}Cell_{item.Uid}";
            SetText(cell, "Name_1", item.StrengthLevel > 0 ? $"{item.Definition.Name}+{item.StrengthLevel}" : item.Definition.Name);
            var itemName = cell.Find("Name_1")?.GetComponent<Text>();
            if (itemName != null) itemName.color = ItemQualityVisual.NameColor(item.Definition.Quality);
            SetText(cell, "Name_2", string.Empty);
            int attrType = item.Kind == HeroEquipmentKind.Equipment ? item.Equipment.BaseAttributeType
                : item.Definition.BaseAttribute != null && item.Definition.BaseAttribute.Length > 0 ? item.Definition.BaseAttribute[0] : 0;
            uint attrValue = item.Kind == HeroEquipmentKind.Equipment ? item.Equipment.BaseAttributeValue
                : item.Definition.BaseAttribute != null && item.Definition.BaseAttribute.Length > 1
                    ? unchecked((uint)item.Definition.BaseAttribute[1]) : 0;
            bool material = item.Kind == HeroEquipmentKind.FaBao && !item.FaBao.CanEquip;
            SetText(cell, "Atrribute_1", material ? $"经验+{item.Definition.ExperienceValue}" : $"{AttributeName(attrType)} +{attrValue + item.StrengthBonus(attrType)}");
            SetText(cell, "Atrribute_2", string.Empty);
            Transform worn = cell.Find("yichuandai");
            if (worn != null) worn.gameObject.SetActive(item.FormationPosition > 0);
            ApplyQualityFrame(cell.Find("Icon_bg")?.GetComponent<Image>(), item.Definition.Quality);
            ApplyIcon(cell.Find("Icon")?.GetComponent<Image>(), item);
            Button button = EnsureClickable(cell);
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                if (material) { showFeedback?.Invoke("法宝经验书可在法宝强化时添加"); return; }
                if (dismantling) { ToggleDismantle(item); return; }
                returnToListOnDetailClose = true;
                detailFromHeroSlot = false;
                ShowDetails(item);
            });
            Transform cultivateTransform = cell.Find("Btn_yangcheng");
            if (cultivateTransform != null)
            {
                Button cultivate = EnsureClickable(cultivateTransform);
                cultivate.gameObject.SetActive(!material);
                cultivate.onClick.RemoveAllListeners();
                var label = cultivate.GetComponentInChildren<Text>(true);
                if (label != null) label.text = !dismantling ? "养  成"
                    : item.Equipment.Favorite ? "收藏"
                    : item.FormationPosition != 0 || item.Equipment.Protected ? "保护"
                    : dismantleSelection.Contains(item.Uid) ? "已选" : "选择";
                cultivate.onClick.AddListener(() =>
                {
                    if (dismantling) ToggleDismantle(item);
                    else ShowStrength(item);
                });
                ApplyListCellRedDot(cell, item);
            }
        }

        private void ApplyListCellRedDot(Transform cell, DisplayRecord item)
        {
            RedDotVisual.Set(cell.Find("Btn_yangcheng"),
                !dismantling && Enumerable.Range(0, item.Kind == HeroEquipmentKind.Equipment ? 4 : 2)
                    .Any(mode => canCultivate?.Invoke(item.Uid, item.Kind, mode) == true), redDotTemplate);
        }

        private void ShowDetails(DisplayRecord item)
        {
            bool canOperate = detailFromHeroSlot && item.FormationPosition > 0
                && item.FormationPosition == formationPosition;
            bool refreshSameItem = detailView.GameObject.activeSelf && selected.Uid == item.Uid && selected.Kind == item.Kind;
            var scrollPositions = new Dictionary<ScrollRect, float>();
            if (refreshSameItem)
                foreach (ScrollRect scroll in detailView.GameObject.GetComponentsInChildren<ScrollRect>(true))
                    // A locked item can fit the viewport. Zero then means no scrolling, not the bottom.
                    if (scroll.content != null && scroll.viewport != null && scroll.content.rect.height > scroll.viewport.rect.height)
                        scrollPositions[scroll] = Mathf.Clamp01(scroll.verticalNormalizedPosition);
            activeCultivationMode = -1;
            selected = item;
            Button activeClose = RequireButton(detailView, "Layer/zhuangbeiInfoUI/Popup/Btn_close");
            activeClose.onClick.RemoveAllListeners();
            activeClose.onClick.AddListener(() =>
            {
                HideDetails();
                listView.SetVisible(returnToListOnDetailClose);
            });
            Text popupTitle = detailView.GameObject.GetComponentsInChildren<Text>(true)
                .FirstOrDefault(text => text.text == "装备信息" || text.text == "法宝信息");
            if (popupTitle != null)
                popupTitle.text = item.Kind == HeroEquipmentKind.FaBao ? "法宝信息" : "装备信息";
            detailName.text = item.Definition.Name;
            bool gear = item.Kind == HeroEquipmentKind.Equipment;
            detailDescription.transform.parent.gameObject.SetActive(!gear);
            var area=Require(detailView,"Layer/zhuangbeiInfoUI/zhuangbei").transform;
            Visible(area,"Favorite",gear);
            Visible(area,"FavoriteNote",gear);
            if(gear)
            {
                var current=item.Equipment;
                Visible(area,"Favorite/Tick",current.Favorite);
                ActionButton(area,"Favorite",()=>rerollAffix(current.Uid,65,current.Favorite?0u:1u,(uint)current.TemplateId));
            }
            if (!gear)
            {
                SetDetailText("Layer/zhuangbeiInfoUI/zhuangbei/zhuangbeimiaoshu/Title/Title", "法宝机制");
                detailDescription.text = catalog.GetArtifactDescription(item.FaBao, faBao.Items);
            }
            BindSpecialDetails(item);
            int attrType = item.Kind == HeroEquipmentKind.Equipment
                ? item.Equipment.BaseAttributeType
                : item.Definition.BaseAttribute != null && item.Definition.BaseAttribute.Length > 0 ? item.Definition.BaseAttribute[0] : 0;
            uint attrValue = item.Kind == HeroEquipmentKind.Equipment
                ? item.Equipment.BaseAttributeValue
                : item.Definition.BaseAttribute != null && item.Definition.BaseAttribute.Length > 1
                    ? unchecked((uint)item.Definition.BaseAttribute[1]) : 0;
            SetDetailText("Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/jichushuxing/Atrribute_1",
                AttributeName(attrType));
            detailBaseAttribute.text = $"+{attrValue}";
            detailStrength.text = item.Kind == HeroEquipmentKind.Equipment
                ? $"{item.StrengthLevel}/240" : $"{item.StrengthLevel}/{catalog.MaxFaBaoStrengthLevel}";
            detailRefine.text = item.Kind == HeroEquipmentKind.Equipment
                ? $"{item.RefineLevel}/{catalog.MaxRefineLevel}" : $"{item.RefineLevel}/{catalog.MaxFaBaoRefineLevel}";
            int[] bonus = item.Kind == HeroEquipmentKind.FaBao ? item.Definition.GetPrimaryStrengthAttribute() : Array.Empty<int>();
            int strengthType = bonus.Length >= 2 ? bonus[0] : attrType;
            SetDetailText("Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/qianghuashuxing/Atrribute_1",
                AttributeName(strengthType));
            SetDetailText("Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/qianghuashuxing/Atrribute_1/Value",
                $"+{item.StrengthBonus(strengthType)}");
            bool hasRefine = BindDetailCultivationAttributes("jinglianshuxing", item.Definition.RefineAttributes, item.RefineLevel);
            int awakenLevel = item.Kind == HeroEquipmentKind.Equipment ? item.Equipment.GetLevel(3) : 0;
            int divineLevel = item.Kind == HeroEquipmentKind.Equipment ? item.Equipment.GetLevel(4) : 0;
            SetDetailText("Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/juexingshuxing/Level/Value",
                catalog.GetAwaken(awakenLevel)?.Name ?? "0星0品");
            SetDetailText("Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/shenzhushuxing/Level/Value",
                catalog.GetDivine(divineLevel)?.Name ?? "0阶0层");
            bool hasAwaken = BindDetailCultivationAttributes("juexingshuxing", item.Definition.AwakenAttributes, awakenLevel,
                item.Kind == HeroEquipmentKind.Equipment
                    ? catalog.GetAwakenAdditionalAttributes(item.Slot, awakenLevel) : null);
            bool hasDivine = BindDetailCultivationAttributes("shenzhushuxing", item.Definition.DivineAttributes, divineLevel);
            ApplyIcon(detailIcon, item);
            wearButton.gameObject.SetActive(canOperate);
            takeOffButton.gameObject.SetActive(canOperate);
            wearButton.onClick.RemoveAllListeners();
            takeOffButton.onClick.RemoveAllListeners();
            strengthButton.onClick.RemoveAllListeners();
            strengthButton.gameObject.SetActive(canOperate);
            var cultivate = detailBaseAttribute.transform.parent.parent.parent.Find("Cultivate");
            bool shortcut = gear && canOperate && item.StrengthLevel == 0 && item.StrengthBonus(strengthType) == 0;
            cultivate.gameObject.SetActive(shortcut);
            ActionButton(cultivate.parent, cultivate.name, () => ShowStrength(item), shortcut);
            SetSectionVisible("jichushuxing", !gear || attrValue > 0);
            SetSectionVisible("qianghuashuxing", !gear || item.StrengthLevel > 0 || item.StrengthBonus(strengthType) != 0);
            SetSectionVisible("jinglianshuxing", !gear || item.RefineLevel > 0 || hasRefine);
            SetSectionVisible("juexingshuxing", gear && item.Definition.Quality >= 5 && (awakenLevel > 0 || hasAwaken));
            SetSectionVisible("shenzhushuxing", gear && item.Definition.Quality >= 6 && (divineLevel > 0 || hasDivine));
            SetSectionVisible("zhuangbeitaozhuang", false);
            SetSectionVisible("zhuangbeimiaoshu", false);
            if (item.Kind == HeroEquipmentKind.Equipment)
            {
                if (canOperate)
                {
                    wearButton.onClick.AddListener(() => ShowChange(item));
                    takeOffButton.onClick.AddListener(() => takeOffEquipment?.Invoke(item.Uid, item.FormationPosition));
                    strengthButton.onClick.AddListener(() => ShowStrength(item));
                }
                BindDetailCultivationButton("Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/jinglianshuxing/Btn_jinglian", canOperate,
                    () => ShowRefine(item));
                BindDetailCultivationButton("Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/juexingshuxing/Btn_juexing",
                    canOperate && item.Definition.Quality >= 5, () => ShowAwaken(item));
                BindDetailCultivationButton("Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/shenzhushuxing/Btn_shenzhu",
                    canOperate && item.Definition.Quality >= 6, () => ShowDivine(item));
            }
            else
            {
                if (canOperate)
                {
                    wearButton.onClick.AddListener(() => ShowChange(item));
                    takeOffButton.onClick.AddListener(() => takeOffFaBao?.Invoke(item.Uid));
                    strengthButton.onClick.AddListener(() => ShowFaBaoStrength(item));
                }
                BindDetailCultivationButton("Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/jinglianshuxing/Btn_jinglian", canOperate,
                    () => ShowFaBaoRefine(item));
                BindDetailCultivationButton("Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/juexingshuxing/Btn_juexing", false, null);
                BindDetailCultivationButton("Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/shenzhushuxing/Btn_shenzhu", false, null);
            }
            listView.SetVisible(false);
            detailView.SetVisible(true);
            detailView.GameObject.transform.SetAsLastSibling();
            Canvas.ForceUpdateCanvases();
            foreach (ScrollRect scroll in detailView.GameObject.GetComponentsInChildren<ScrollRect>(true))
            {
                if (scroll.content == null)
                {
                    continue;
                }

                EnsureScrollViewportHitSurface(scroll);
                scroll.StopMovement();
                scroll.verticalNormalizedPosition = scrollPositions.TryGetValue(scroll, out float previousPosition)
                    ? previousPosition : 1f;
            }
        }

        private static void EnsureScrollViewportHitSurface(ScrollRect scroll)
        {
            RectTransform viewport = scroll != null ? scroll.viewport : null;
            if (viewport == null) return;

            Graphic hitSurface = viewport.GetComponent<Graphic>();
            if (hitSurface == null)
            {
                Image image = viewport.gameObject.AddComponent<Image>();
                image.color = Color.clear;
                image.canvasRenderer.cullTransparentMesh = false;
                hitSurface = image;
            }
            hitSurface.raycastTarget = true;
        }

        private void ShowChange(DisplayRecord current, bool hasCurrentEquipped = true)
        {
            SetCompareVisible(false);
            changeCurrent = current;
            changeHasCurrentEquipped = hasCurrentEquipped;
            changeHideWorn = false;
            Transform changeViewport = HeroEquipmentNodeIds.Get(changeView, "Layer/Popup/TableView")?.transform;
            Transform changeBackground = HeroEquipmentNodeIds.Get(changeView, "Layer/Popup/bg")?.transform;
            if (changeViewport != null && changeBackground != null)
                changeViewport.SetSiblingIndex(changeBackground.GetSiblingIndex() + 1);
            Toggle filter = HeroEquipmentNodeIds.Get(changeView, "Layer/Popup/CheckBox")?.GetComponent<Toggle>();
            if (filter != null) filter.SetIsOnWithoutNotify(false);
            RenderChange();
            Text title = RequireText(changeView, "Layer/Popup/Title/Title");
            title.text = current.Kind == HeroEquipmentKind.Equipment ? "装备更换" : "法宝更换";
            changeView.SetVisible(true);
            changeView.GameObject.transform.SetAsLastSibling();
        }

        private void RenderChange()
        {
            if (changeCurrent.Uid == 0) return;
            List<DisplayRecord> candidates = changeCurrent.Kind == HeroEquipmentKind.Equipment
                ? equipment.Items.Where(value => value.Slot == changeCurrent.Slot
                    && (!changeHideWorn || value.FormationPosition == 0))
                    .Select(value => new DisplayRecord(value)).ToList()
                : faBao.Items.Where(value => value.CanEquip && (!changeHideWorn || value.FormationPosition == 0))
                    .Select(value => new DisplayRecord(value)).ToList();
            // For a vacant slot put the exact drop selected in the guide first.
            if (!changeHasCurrentEquipped && changeCurrent.Kind == HeroEquipmentKind.Equipment)
            {
                int focused = candidates.FindIndex(x => x.Uid == changeCurrent.Uid);
                if (focused > 0)
                {
                    var drop = candidates[focused];
                    candidates.RemoveAt(focused);
                    candidates.Insert(0, drop);
                }
            }
            List<DisplayPair> candidateRows = new List<DisplayPair>();
            for (int index = 0; index < candidates.Count; index += 2)
                candidateRows.Add(new DisplayPair(candidates[index], index + 1 < candidates.Count ? candidates[index + 1] : default,
                    index + 1 < candidates.Count));
            changeList.SetItems(candidateRows);
        }

        private void BindChangeRow(RectTransform row, DisplayPair pair, int index)
        {
            Transform[] directChildren = row.Cast<Transform>().ToArray();
            Transform first = row.Find("Item1") ?? row.Find("Item_1")
                ?? directChildren.FirstOrDefault(IsChangeListCell);
            Transform second = row.Find("Item2") ?? row.Find("Item_2")
                ?? directChildren.Where(IsChangeListCell).Skip(1).FirstOrDefault();
            if (first == null) throw new InvalidOperationException("Equipment change template first cell was not found.");
            BindChangeCell(first, pair.First);
            if (second != null)
            {
                second.gameObject.SetActive(pair.HasSecond);
                if (pair.HasSecond) BindChangeCell(second, pair.Second);
            }
        }

        private void BindChangeCell(Transform cell, DisplayRecord item)
        {
            BindCell(cell, item);
            cell.gameObject.name = $"ChangeCandidate_{item.Uid}";
            Transform actionTransform = cell.Find("Btn_yangcheng");
            if (actionTransform == null) return;
            Button action = EnsureClickable(actionTransform);
            action.gameObject.SetActive(true);
            Text label = action.GetComponentInChildren<Text>(true);
            if (label != null)
            {
                label.text = changeHasCurrentEquipped && item.Uid == changeCurrent.Uid ? "已穿戴" : "穿戴";
                RectTransform labelRect = label.rectTransform;
                labelRect.anchorMin = Vector2.zero;
                labelRect.anchorMax = Vector2.one;
                labelRect.anchoredPosition = Vector2.zero;
                labelRect.sizeDelta = Vector2.zero;
                label.alignment = TextAnchor.MiddleCenter;
                label.horizontalOverflow = HorizontalWrapMode.Overflow;
                label.verticalOverflow = VerticalWrapMode.Overflow;
            }
            action.interactable = !changeHasCurrentEquipped || item.Uid != changeCurrent.Uid;
            BindCompareButton(cell, item);
            action.onClick.RemoveAllListeners();
            action.onClick.AddListener(() =>
            {
                if (item.Kind == HeroEquipmentKind.Equipment) wearEquipment?.Invoke(item.Uid, formationPosition);
                else wearFaBao?.Invoke(item.Uid, formationPosition);
                changeView.SetVisible(false);
            });
        }

        private void ShowStrength(DisplayRecord item)
        {
            if (item.Kind == HeroEquipmentKind.FaBao)
            {
                ShowFaBaoStrength(item);
                return;
            }
            if (!CanOpenCultivation(item, 0)) return;
            HideCultivationEffects();
            activeCultivationMode = 0;
            selected = item;
            if (item.FormationPosition > 0) formationPosition = item.FormationPosition;
            showCultivationFrame?.Invoke(0, item.Kind);
            int currentLevel = item.StrengthLevel;
            // The same realm cap is enforced by pet_equip_manage for single and batch strengthening.
            int cap = Mathf.Min(catalog.MaxStrengthLevel, getPlayerLevel() * 2);
            int nextLevel = currentLevel < cap ? currentLevel + 1 : currentLevel;
            bool canAdvance = nextLevel > currentLevel;
            SetBoundText(strengthView, "Layer/zhuangbeiqianghuaUI/qianghua/jichushuxing/Level_1", $"{currentLevel}级");
            SetBoundText(strengthView, "Layer/zhuangbeiqianghuaUI/qianghua/jichushuxing/Level_2", $"{nextLevel}级");
            int[] strengthAttribute = item.Definition.GetPrimaryStrengthAttribute();
            int attrType = strengthAttribute.Length >= 2 ? strengthAttribute[0] : item.Equipment.BaseAttributeType;
            int perLevel = strengthAttribute.Length >= 2 ? strengthAttribute[1] : 0;
            Transform panel = Require(strengthView, "Layer/zhuangbeiqianghuaUI/qianghua/jichushuxing/ListView/Panel_1").transform;
            SetText(panel, "Value_0", AttributeName(attrType));
            SetText(panel, "Value_1", (perLevel * currentLevel).ToString());
            SetText(panel, "Value_2", (perLevel * nextLevel).ToString());
            SetText(panel, "Value_3", canAdvance ? perLevel.ToString() : "0");
            SetBoundText(strengthView, "Layer/zhuangbeiqianghuaUI/qianghua/qianghuaxiaohao/ConsumeBg/Value",
                canAdvance ? catalog.GetStrengthCost(nextLevel, item.Definition.Quality).ToString() : "—");
            SetBoundText(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/Name", item.Definition.Name);
            SetBoundText(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/Name/addnum", $"+{currentLevel}");
            SetBoundText(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/level_text", "等级：");
            SetBoundText(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/level_text/levelnum",
                GameLanguage.Current == GameLanguage.English ? currentLevel.ToString() : $"{currentLevel}级");
            GameObject cultivateIconObject = HeroEquipmentNodeIds.Get(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/equip");
            ApplyIcon(cultivateIconObject?.GetComponent<Image>(), item);
            if (cultivateIconObject != null)
            {
                cultivateIconObject.SetActive(true);
                RectTransform iconRect = cultivateIconObject.GetComponent<RectTransform>();
                if (iconRect != null) iconRect.sizeDelta = new Vector2(180f, 180f);
            }
            SetBoundText(strengthView,
                "Layer/zhuangbeiqianghuaUI/qianghua/qianghuaxiaohao/qianghuaBtn/Text", canAdvance ? "强化" : "已达上限");
            Text strengthActionLabel = HeroEquipmentNodeIds.Get(strengthView,
                "Layer/zhuangbeiqianghuaUI/qianghua/qianghuaxiaohao/qianghuaBtn/Text")?.GetComponent<Text>();
            if (strengthActionLabel != null)
            {
                RectTransform labelRect = strengthActionLabel.rectTransform;
                labelRect.anchorMin = Vector2.zero;
                labelRect.anchorMax = Vector2.one;
                labelRect.anchoredPosition = Vector2.zero;
                labelRect.sizeDelta = Vector2.zero;
                strengthActionLabel.alignment = TextAnchor.MiddleCenter;
                strengthActionLabel.horizontalOverflow = HorizontalWrapMode.Overflow;
                strengthActionLabel.verticalOverflow = VerticalWrapMode.Overflow;
            }
            foreach (string hiddenPath in new[]
            {
                "Layer/zhuangbeiyangchengUI/zhuangbei/juexing",
                "Layer/zhuangbeiyangchengUI/zhuangbei/shenzhu"
            })
                HeroEquipmentNodeIds.Get(cultivateView, hiddenPath)?.SetActive(false);
            GameObject strengthAllObject = HeroEquipmentNodeIds.Get(cultivateView,
                "Layer/zhuangbeiyangchengUI/zhuangbei/Btn_yijianqianghua");
            if (strengthAllObject != null)
            {
                Button strengthAll = EnsureClickable(strengthAllObject.transform);
                strengthAll.gameObject.SetActive(item.FormationPosition > 0);
                strengthAll.onClick.RemoveAllListeners();
                strengthAll.onClick.AddListener(() => strengthAllEquipment?.Invoke(formationPosition));
            }
            strengthOnceButton.onClick.RemoveAllListeners();
            strengthOnceButton.interactable = canAdvance;
            strengthOnceButton.onClick.AddListener(() => strengthEquipment?.Invoke(item.Uid));
            Button strengthFive = HeroEquipmentNodeIds.Get(strengthView,
                "Layer/zhuangbeiqianghuaUI/qianghua/qianghuaxiaohao/qianghua5Btn")?.GetComponent<Button>();
            if (strengthFive != null)
            {
                strengthFive.gameObject.SetActive(true);
                strengthFive.interactable = canAdvance;
                Text batchText = strengthFive.GetComponentInChildren<Text>(true);
                if (batchText != null) batchText.text = canAdvance ? $"强化{Math.Min(5, cap - currentLevel)}次" : "已达上限";
                strengthFive.onClick.RemoveAllListeners();
                strengthFive.onClick.AddListener(() => strengthFiveEquipment?.Invoke(item.Uid));
            }
            BindStrengthTargets(item);
            listView?.SetVisible(false);
            detailView?.SetVisible(false);
            changeView?.SetVisible(false);
            cultivateView.SetVisible(true);
            SetEquipmentCultivationSubview(0);
        }

        public bool PrepareDetails(uint uid, int selectedFormationPosition)
        {
            formationPosition = Mathf.Clamp(selectedFormationPosition, 1, 5);
            detailFromHeroSlot = true;
            if (!equipment.TryGet(uid, out HeroEquipmentRecord value)) return false;
            activeKind = HeroEquipmentKind.Equipment;
            Render();
            ShowDetails(new DisplayRecord(value));
            return true;
        }

        public bool CanPrepareCultivation(uint uid, HeroEquipmentKind kind, int mode)
        {
            return TryGetCultivationTarget(uid, kind, mode, out _);
        }

        private bool TryGetCultivationTarget(uint uid, HeroEquipmentKind kind, int mode, out DisplayRecord target)
        {
            target = default;
            if (mode < 0 || mode > (kind == HeroEquipmentKind.FaBao ? 1 : 3))
            {
                showFeedback?.Invoke("该养成方式不适用于当前对象");
                return false;
            }
            if (!TryResolveTarget(uid, kind, out target))
            {
                showFeedback?.Invoke("未找到对应养成对象");
                return false;
            }
            return CanOpenCultivation(target, mode);
        }

        private bool TryResolveTarget(uint uid, HeroEquipmentKind kind, out DisplayRecord target)
        {
            target = default;
            if (kind == HeroEquipmentKind.Equipment && equipment.TryGet(uid, out var gear))
                target = new DisplayRecord(gear);
            else if (kind == HeroEquipmentKind.FaBao && faBao.TryGet(uid, out var treasure))
                target = new DisplayRecord(treasure);
            return target.Uid != 0;
        }

        public bool PrepareCultivation(uint uid, int selectedFormationPosition, HeroEquipmentKind kind, int mode)
        {
            if (!TryGetCultivationTarget(uid, kind, mode, out DisplayRecord target)) return false;
            formationPosition = Mathf.Clamp(selectedFormationPosition, 1, 5);
            activeKind = kind;
            selected = target;
            ShowCultivationTab(mode);
            return true;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public bool OpenAutoRefineForValidation()
        {
            if (selected.Uid == 0 || selected.Kind != HeroEquipmentKind.Equipment) return false;
            OpenAutoRefine();
            return autoRefineView.GameObject.activeSelf;
        }
#endif

        private void ShowFaBaoStrength(DisplayRecord item)
        {
            SetAffixPageVisible(false);
            if (!CanOpenCultivation(item, 0)) return;
            HideCultivationEffects();
            activeCultivationMode = 0;
            selected = item;
            showCultivationFrame?.Invoke(0, HeroEquipmentKind.FaBao);
            int currentLevel = item.StrengthLevel;
            int nextLevel = Mathf.Min(currentLevel + 1, catalog.MaxFaBaoStrengthLevel);
            if (currentLevel >= catalog.MaxFaBaoStrengthLevel) selectedFaBaoMaterials.Clear();
            if (selectedFaBaoMaterials.Count > 0)
            {
                var available = new HashSet<uint>(GetEligibleFaBaoMaterials().Select(value => value.Uid));
                selectedFaBaoMaterials.RemoveAll(value => !available.Contains(value.Uid));
            }
            int selectedExperience = selectedFaBaoMaterials.Sum(value => Mathf.Max(0, value.Definition.ExperienceValue));
            if (selectedExperience > 0)
            {
                long remaining = (long)item.Experience + selectedExperience;
                nextLevel = currentLevel;
                while (nextLevel < catalog.MaxFaBaoStrengthLevel)
                {
                    int cost = catalog.GetFaBaoStrengthExperience(nextLevel + 1, item.Definition.Quality);
                    if (remaining < cost || (cost == 0 && nextLevel + 1 < catalog.MaxFaBaoStrengthLevel)) break;
                    remaining -= cost;
                    nextLevel++;
                }
            }
            SetBoundText(faBaoStrengthView,
                "Layer/fabaoqianghuaUI/qianghua/qianghuaxiaohao/Tips",
                $"（法宝强化上限为{catalog.MaxFaBaoStrengthLevel}级）");
            SetBoundText(faBaoStrengthView, "Layer/fabaoqianghuaUI/qianghua/jichushuxing/Level_1", $"{currentLevel}级");
            SetBoundText(faBaoStrengthView, "Layer/fabaoqianghuaUI/qianghua/jichushuxing/Level_2", $"{nextLevel}级");
            int[] strengthAttribute = item.Definition.GetPrimaryStrengthAttribute();
            int attrType = strengthAttribute.Length >= 2 ? strengthAttribute[0] : 1;
            int perLevel = strengthAttribute.Length >= 2 ? strengthAttribute[1] : 0;
            int baseValue = item.Definition.BaseAttribute != null && item.Definition.BaseAttribute.Length >= 2
                && item.Definition.BaseAttribute[0] == attrType ? item.Definition.BaseAttribute[1] : 0;
            Transform panel = Require(faBaoStrengthView,
                "Layer/fabaoqianghuaUI/qianghua/jichushuxing/ListView/Panel_1").transform;
            SetText(panel, "Value_0", AttributeName(attrType));
            SetText(panel, "Value_1", (baseValue + perLevel * currentLevel).ToString());
            SetText(panel, "Value_2", (baseValue + perLevel * nextLevel).ToString());
            SetText(panel, "Value_3", (perLevel * (nextLevel - currentLevel)).ToString());
            int required = catalog.GetFaBaoStrengthExperience(currentLevel + 1, item.Definition.Quality);
            BindExperience(faBaoStrengthView, "Layer/fabaoqianghuaUI/qianghua/qianghuaxiaohao/Slider_Bg",
                item.Experience, required);
            SetBoundText(faBaoStrengthView,
                "Layer/fabaoqianghuaUI/qianghua/qianghuaxiaohao/Slider_Bg/Value/Value_up",
                selectedExperience > 0 ? $"+{selectedExperience}" : string.Empty);
            SetBoundText(faBaoStrengthView,
                "Layer/fabaoqianghuaUI/qianghua/qianghuaxiaohao/Level", $"{currentLevel}级");
            SetBoundText(faBaoStrengthView,
                "Layer/fabaoqianghuaUI/qianghua/qianghuaxiaohao/Level/Levelup", $"+{Mathf.Max(0, nextLevel - currentLevel)}");
            SetBoundText(faBaoStrengthView,
                "Layer/fabaoqianghuaUI/qianghua/qianghuaxiaohao/ConsumeBg/Value", selectedExperience.ToString());
            BindCultivationShell(item);
            BindFaBaoMaterialSlots();
            Button autoAdd = RequireButton(faBaoStrengthView,
                "Layer/fabaoqianghuaUI/qianghua/qianghuaxiaohao/yijiantianjiaBtn");
            autoAdd.onClick.RemoveAllListeners();
            autoAdd.interactable = currentLevel < catalog.MaxFaBaoStrengthLevel;
            autoAdd.onClick.AddListener(() =>
            {
                selectedFaBaoMaterials.Clear();
                selectedFaBaoMaterials.AddRange(GetEligibleFaBaoMaterials().Take(8));
                if (selectedFaBaoMaterials.Count == 0) showFeedback?.Invoke("没有可用于强化的闲置法宝");
                ShowFaBaoStrength(selected);
            });
            Button action = RequireButton(faBaoStrengthView,
                "Layer/fabaoqianghuaUI/qianghua/qianghuaxiaohao/qianghuaBtn");
            action.interactable = currentLevel < catalog.MaxFaBaoStrengthLevel;
            action.onClick.RemoveAllListeners();
            action.onClick.AddListener(() => strengthFaBao?.Invoke(item.Uid,
                selectedFaBaoMaterials.Select(value => value.Uid).ToArray()));
            listView?.SetVisible(false);
            detailView?.SetVisible(false);
            cultivateView.SetVisible(true);
            strengthView.SetVisible(false);
            refineView.SetVisible(false);
            awakenView.SetVisible(false);
            divineView.SetVisible(false);
            faBaoRefineView.SetVisible(false);
            faBaoStrengthView.SetVisible(true);
        }

        private void ShowFaBaoRefine(DisplayRecord item)
        {
            SetAffixPageVisible(false);
            if (!CanOpenCultivation(item, 1)) return;
            HideCultivationEffects();
            activeCultivationMode = 1;
            selected = item;
            showCultivationFrame?.Invoke(1, HeroEquipmentKind.FaBao);
            int currentLevel = item.RefineLevel;
            SetBoundText(faBaoRefineView, "Layer/fabaojuexing_layer/juexing/jinglianxiaohao/Tips",
                $"（法宝精炼上限为{catalog.MaxFaBaoRefineLevel}级）");
            FaBaoRefineDefinition next = catalog.GetFaBaoRefine(currentLevel + 1);
            int nextLevel = next != null && next.Cost != null && next.Cost.Length > 0 ? currentLevel + 1 : currentLevel;
            SetBoundText(faBaoRefineView, "Layer/fabaojuexing_layer/juexing/juexingshuxing/Level_1", $"{currentLevel}级");
            SetBoundText(faBaoRefineView, "Layer/fabaojuexing_layer/juexing/juexingshuxing/Level_2", $"{nextLevel}级");
            BindCultivationAttributes(faBaoRefineView,
                "Layer/fabaojuexing_layer/juexing/juexingshuxing/ListView/Panel_1",
                item.Definition.RefineAttributes, currentLevel, nextLevel);
            int[] itemCost = next?.Cost?.FirstOrDefault(value => value != null && value.Length >= 3
                && value[0] != 60000);
            int essenceItemId = itemCost != null ? itemCost[0] : 0;
            int essence = itemCost != null ? itemCost[2] : 0;
            int gold = next?.Cost?.FirstOrDefault(value => value != null && value.Length >= 3 && value[0] == 60000)?[2] ?? 0;
            EquipmentMaterialDefinition essenceDefinition = catalog.GetItem(essenceItemId);
            SetBoundText(faBaoRefineView, "Layer/fabaojuexing_layer/juexing/jinglianxiaohao/Name",
                essenceDefinition?.Name ?? "法宝精华");
            SetBoundText(faBaoRefineView, "Layer/fabaojuexing_layer/juexing/jinglianxiaohao/Value",
                nextLevel > currentLevel ? $"{bag.GetTotalQuantityByItemId(essenceItemId)}/{essence}" : "已满级");
            ApplyMaterialIcon(HeroEquipmentNodeIds.Get(faBaoRefineView,
                "Layer/fabaojuexing_layer/juexing/jinglianxiaohao/Item")?.GetComponent<Image>(), essenceDefinition);
            Image essenceFrame = HeroEquipmentNodeIds.Get(faBaoRefineView,
                "Layer/fabaojuexing_layer/juexing/jinglianxiaohao/ItemQualityFrame")?.GetComponent<Image>();
            ApplyQualityFrame(essenceFrame, essenceDefinition?.Quality ?? 1);
            if (essenceFrame != null) essenceFrame.enabled = essenceDefinition != null;
            SetBoundText(faBaoRefineView, "Layer/fabaojuexing_layer/juexing/jinglianxiaohao/ConsumeBg/Value", gold.ToString());
            Button action = RequireButton(faBaoRefineView,
                "Layer/fabaojuexing_layer/juexing/jinglianxiaohao/Btn_shenzhu");
            action.interactable = nextLevel > currentLevel;
            action.onClick.RemoveAllListeners();
            if (action.interactable) action.onClick.AddListener(() => refineFaBao?.Invoke(item.Uid, nextLevel));
            BindCultivationShell(item);
            listView?.SetVisible(false);
            detailView?.SetVisible(false);
            cultivateView.SetVisible(true);
            strengthView.SetVisible(false);
            refineView.SetVisible(false);
            awakenView.SetVisible(false);
            divineView.SetVisible(false);
            faBaoStrengthView.SetVisible(false);
            faBaoRefineView.SetVisible(true);
        }

        private void BindCultivationShell(DisplayRecord item)
        {
            SetBoundText(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/Name", item.Definition.Name);
            SetBoundText(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/Name/addnum", $"+{item.RefineLevel}");
            SetBoundText(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/level_text", "等级：");
            SetBoundText(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/level_text/levelnum",
                GameLanguage.Current == GameLanguage.English ? item.StrengthLevel.ToString() : $"{item.StrengthLevel}级");
            GameObject mainIconObject = HeroEquipmentNodeIds.Get(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/equip");
            ApplyIcon(mainIconObject?.GetComponent<Image>(), item);
            if (mainIconObject != null)
            {
                mainIconObject.SetActive(true);
                RectTransform iconRect = mainIconObject.GetComponent<RectTransform>();
                if (iconRect != null) iconRect.sizeDelta = new Vector2(150f, 150f);
            }
            BindFaBaoCultivationList(item);
            SetStrengthAllVisible(false);
            HeroEquipmentNodeIds.Get(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/juexing")?.SetActive(false);
            HeroEquipmentNodeIds.Get(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/shenzhu")?.SetActive(false);
        }

        private IEnumerable<FaBaoRecord> GetEligibleFaBaoMaterials()
        {
            return faBao.Items.Where(value => value.Uid != selected.Uid && value.FormationPosition == 0
                && value.GetLevel(5) == 0 && value.GetLevel(6) == 0 && value.Definition.ExperienceValue > 0)
                .OrderBy(value => value.Definition.Quality).ThenBy(value => value.Uid);
        }

        private void BindFaBaoCultivationList(DisplayRecord current)
        {
            Transform listRoot = HeroEquipmentNodeIds.Get(cultivateView,
                "Layer/zhuangbeiyangchengUI/zhuangbei/List")?.transform;
            Transform template = listRoot?.Find("item_layer");
            if (template == null) return;
            ClearRuntimeCultivationTargets(listRoot);
            listRoot.gameObject.SetActive(true);

            FaBaoRecord[] values = faBao.Items
                .Where(value => value.CanEquip && value.FormationPosition == current.FormationPosition)
                .OrderBy(value => value.Slot)
                .ToArray();
            RectTransform templateRect = template as RectTransform;
            Vector2 start = templateRect != null ? templateRect.anchoredPosition : Vector2.zero;
            for (int index = 0; index < values.Length; index++)
            {
                FaBaoRecord value = values[index];
                Transform cell = index == 0 ? template
                    : UnityEngine.Object.Instantiate(template, listRoot, false);
                cell.name = index == 0 ? "item_layer" : $"RuntimeFaBaoCultivationItem_{index}";
                RectTransform cellRect = cell as RectTransform;
                if (cellRect != null) cellRect.anchoredPosition = start + new Vector2(90f * index, 0f);
                cell.gameObject.SetActive(true);
                BindCultivationTargetMarker(cell, value.Uid);
                Transform equipmentQualityFrame = cell.Find("icon");
                if (equipmentQualityFrame != null) equipmentQualityFrame.gameObject.SetActive(false);
                Transform iconHost = cell.Find("zhuangbeiIcon");
                BindFaBaoQualityIcon(iconHost, value);
                Transform choose = cell.Find("Choose");
                if (choose != null) choose.gameObject.SetActive(value.Uid == current.Uid);
                Button button = EnsureClickable(cell);
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() =>
                {
                    selected = new DisplayRecord(value);
                    selectedFaBaoMaterials.Clear();
                    ShowCultivationTab(activeCultivationMode);
                });
            }
            if (values.Length == 0) template.gameObject.SetActive(false);
        }

        private void BindFaBaoQualityIcon(Transform host, FaBaoRecord value)
        {
            if (host == null) return;
            Image frame = host.GetComponent<Image>();
            if (frame != null)
            {
                frame.sprite = resources.LoadFirst(
                    $"Art/Hero/common_quality_{Mathf.Clamp(value.Definition.Quality, 1, 7):00}");
                frame.enabled = frame.sprite != null;
                frame.preserveAspect = false;
            }
            Transform old = host.Find("RuntimeFaBaoCultivationIcon");
            GameObject iconObject = old != null ? old.gameObject
                : new GameObject("RuntimeFaBaoCultivationIcon",
                    typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            iconObject.SetActive(true);
            RectTransform rect = iconObject.GetComponent<RectTransform>();
            rect.SetParent(host, false);
            rect.anchorMin = new Vector2(0.1f, 0.1f);
            rect.anchorMax = new Vector2(0.9f, 0.9f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Image icon = iconObject.GetComponent<Image>();
            icon.sprite = resources.LoadFaBaoIcon(value.Definition.Picture, out _);
            icon.enabled = icon.sprite != null;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            iconObject.transform.SetAsLastSibling();
        }

        private void BindFaBaoMaterialSlots()
        {
            for (int index = 0; index < 8; index++)
            {
                string root = $"Layer/fabaoqianghuaUI/qianghua/qianghuaxiaohao/suipian_layer/suipianicon{index + 1}";
                GameObject slot = HeroEquipmentNodeIds.Get(faBaoStrengthView, root);
                if (slot == null) continue;
                bool populated = index < selectedFaBaoMaterials.Count;
                GameObject iconObject = HeroEquipmentNodeIds.Get(faBaoStrengthView, root + "/IconBase");
                GameObject addObject = HeroEquipmentNodeIds.Get(faBaoStrengthView, root + "/AddIcon");
                if (iconObject != null)
                {
                    iconObject.SetActive(populated);
                    if (populated) ApplyIcon(iconObject.GetComponent<Image>(),
                        new DisplayRecord(selectedFaBaoMaterials[index]), preserveLayout: true);
                }
                if (addObject != null) addObject.SetActive(!populated);
                Button button = EnsureClickable(slot.transform);
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(OpenFaBaoMaterialChooser);
            }
        }

        private void OpenFaBaoMaterialChooser()
        {
            List<FaBaoRecord> candidates = GetEligibleFaBaoMaterials().ToList();
            if (candidates.Count == 0) { showFeedback?.Invoke("没有可用于强化的闲置法宝"); return; }
            GameObject viewportObject = Require(faBaoMaterialChooserView, "Layer/ChooseUI/Popup/TableView");
            GameObject template = Require(faBaoMaterialChooserView, "Layer/ChooseUI/Popup/ItemList");
            Transform oldContent = viewportObject.transform.Find("RuntimeFaBaoMaterialContent");
            if (oldContent != null) UnityEngine.Object.Destroy(oldContent.gameObject);
            GameObject contentObject = new GameObject("RuntimeFaBaoMaterialContent", typeof(RectTransform),
                typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            RectTransform content = contentObject.GetComponent<RectTransform>();
            content.SetParent(viewportObject.transform, false);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            VerticalLayoutGroup layout = contentObject.GetComponent<VerticalLayoutGroup>();
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            ContentSizeFitter fitter = contentObject.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            for (int index = 0; index < candidates.Count; index += 2)
            {
                Transform row = UnityEngine.Object.Instantiate(template, content).transform;
                row.name = $"FaBaoMaterialRow_{index / 2}";
                // The imported row is a list template. Only the outer list should handle input.
                var nestedScroll = row.GetComponent<ScrollRect>();
                if (nestedScroll != null) nestedScroll.enabled = false;
                row.gameObject.SetActive(true);
                BindFaBaoMaterialCell(row.Find("Item1"), candidates[index]);
                Transform second = row.Find("Item2");
                if (index + 1 < candidates.Count) BindFaBaoMaterialCell(second, candidates[index + 1]);
                else if (second != null) second.gameObject.SetActive(false);
            }
            template.SetActive(false);
            var input = viewportObject.GetComponent<Image>() ?? viewportObject.AddComponent<Image>();
            if (input.sprite == null) input.color = Color.clear;
            input.raycastTarget = true;
            ScrollRect scroll = viewportObject.GetComponent<ScrollRect>() ?? viewportObject.AddComponent<ScrollRect>();
            scroll.scrollSensitivity = 36f;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.viewport = viewportObject.GetComponent<RectTransform>();
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            if (viewportObject.GetComponent<RectMask2D>() == null) viewportObject.AddComponent<RectMask2D>();
            SetBoundText(faBaoMaterialChooserView, "Layer/ChooseUI/Popup/Number/Value", $"{selectedFaBaoMaterials.Count}/8");
            SetBoundText(faBaoMaterialChooserView, "Layer/ChooseUI/Popup/Btn_Choose/Text", "确定");
            Button confirm = RequireButton(faBaoMaterialChooserView, "Layer/ChooseUI/Popup/Btn_Choose");
            confirm.onClick.RemoveAllListeners();
            confirm.onClick.AddListener(() =>
            {
                faBaoMaterialChooserView.SetVisible(false);
                ShowFaBaoStrength(selected);
            });
            faBaoMaterialChooserView.ShowPopup();
        }

        private void BindFaBaoMaterialCell(Transform cell, FaBaoRecord value)
        {
            if (cell == null) return;
            cell.gameObject.SetActive(true);
            SetText(cell, "Name", value.Definition.Name);
            SetText(cell, "Text_1", $"强化：{value.GetLevel(5)}级");
            SetText(cell, "Text_2", $"精炼：{value.GetLevel(6)}级");
            SetText(cell, "Text_3", $"提供经验：{Mathf.Max(0, value.Definition.ExperienceValue)}");
            ApplyIcon(cell.Find("Icon")?.GetComponent<Image>(), new DisplayRecord(value));
            Toggle toggle = cell.Find("CheckBox")?.GetComponent<Toggle>();
            if (toggle != null)
            {
                toggle.onValueChanged.RemoveAllListeners();
                toggle.isOn = selectedFaBaoMaterials.Any(item => item.Uid == value.Uid);
                toggle.onValueChanged.AddListener(isOn =>
                {
                    selectedFaBaoMaterials.RemoveAll(item => item.Uid == value.Uid);
                    if (isOn && selectedFaBaoMaterials.Count >= 8)
                    {
                        toggle.SetIsOnWithoutNotify(false);
                        showFeedback?.Invoke("最多选择8件强化材料");
                        return;
                    }
                    if (isOn) selectedFaBaoMaterials.Add(value);
                    SetBoundText(faBaoMaterialChooserView, "Layer/ChooseUI/Popup/Number/Value",
                        $"{selectedFaBaoMaterials.Count}/8");
                });
            }
        }

        public Button GetChangeCandidateAction(uint uid)
        {
            Transform candidate = changeView.GameObject.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(value => value.name == $"ChangeCandidate_{uid}");
            return candidate?.Find("Btn_yangcheng")?.GetComponent<Button>();
        }

        private void ShowRefine(DisplayRecord item)
        {
            if (!CanOpenCultivation(item, 1)) return;
            ShowStrength(item);
            activeCultivationMode = 1;
            showCultivationFrame?.Invoke(1, item.Kind);
            int currentLevel = item.RefineLevel;
            SetBoundText(refineView, "Layer/zhuangbeijinglianUI/jinglian/jinglianxiaohao/Tips",
                $"（精炼上限{catalog.MaxRefineLevel}阶）");
            EquipmentRefineDefinition config = catalog.GetRefine(currentLevel);
            int nextLevel = catalog.GetRefine(currentLevel + 1) != null ? currentLevel + 1 : currentLevel;
            SetBoundText(refineView, "Layer/zhuangbeijinglianUI/jinglian/jichushuxing/Level_1", $"{currentLevel}级");
            SetBoundText(refineView, "Layer/zhuangbeijinglianUI/jinglian/jichushuxing/Level_2", $"{nextLevel}级");
            BindCultivationAttributes(refineView,
                "Layer/zhuangbeijinglianUI/jinglian/jichushuxing/ListView/Panel_1",
                item.Definition.RefineAttributes, currentLevel, nextLevel);
            int requiredExperience = catalog.GetRefineExperience(currentLevel, item.Definition.Quality);
            BindExperience(refineView, "Layer/zhuangbeijinglianUI/jinglian/jinglianxiaohao/Slider_Bg",
                item.Experience, requiredExperience);
            SetBoundText(refineView, "Layer/zhuangbeijinglianUI/jinglian/jinglianxiaohao/Level", $"当前：{currentLevel}阶");
            IReadOnlyList<int> materialIds = catalog.GetRefineMaterialIds();
            BagItemRecord material = bag.Items.FirstOrDefault(value => catalog.GetRefineMaterialExperience(value.ItemId) > 0
                && value.Quantity > 0);
            int materialId = material.ItemId > 0 ? material.ItemId : materialIds.FirstOrDefault();
            int perItem = Mathf.Max(1, catalog.GetRefineMaterialExperience(materialId));
            int remaining = Mathf.Max(1, (requiredExperience > 0 ? requiredExperience : config?.Experience ?? perItem) - (int)item.Experience);
            int requested = Mathf.Max(1, Mathf.CeilToInt(remaining / (float)perItem));
            int count = Mathf.Min(material.Quantity, requested);
            BindRefineMaterials(materialIds);
            SetButtonLabel(refineView,
                "Layer/zhuangbeijinglianUI/jinglian/jinglianxiaohao/yijianjinglianBtn", "一键精炼");
            SetButtonLabel(refineView,
                "Layer/zhuangbeijinglianUI/jinglian/jinglianxiaohao/jinglianyijiBtn", "精炼一级");
            refineOnceButton.onClick.RemoveAllListeners();
            refineOnceButton.interactable = requiredExperience > 0;
            RequireButton(refineView, "Layer/zhuangbeijinglianUI/jinglian/jinglianxiaohao/yijianjinglianBtn")
                .interactable = requiredExperience > 0;
            refineOnceButton.onClick.AddListener(() =>
            {
                if (requiredExperience <= 0) { showFeedback?.Invoke("精炼已达上限"); return; }
                if (count < requested) { SubmitRefine(item, 1); return; }
                refineEquipment?.Invoke(item.Uid, materialId, count);
            });
            SetStrengthAllVisible(false);
            SetEquipmentCultivationSubview(1);
        }

        private void ShowAwaken(DisplayRecord item)
        {
            if (!CanOpenCultivation(item, 2)) return;
            ShowStrength(item);
            activeCultivationMode = 2;
            showCultivationFrame?.Invoke(2, item.Kind);
            HeroEquipmentNodeIds.Get(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/juexing")?.SetActive(true);
            HeroEquipmentNodeIds.Get(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/shenzhu")?.SetActive(false);
            int currentLevel = item.Equipment.GetLevel(3);
            EquipmentAwakenDefinition config = catalog.GetAwaken(currentLevel + 1);
            int nextLevel = config != null ? currentLevel + 1 : currentLevel;
            EquipmentAwakenDefinition currentConfig = catalog.GetAwaken(currentLevel);
            SetBoundText(awakenView, "Layer/zhuangbeijuexingUI/juexing/jichushuxing/Level_1",
                currentConfig?.Name ?? "0星0品");
            SetBoundText(awakenView, "Layer/zhuangbeijuexingUI/juexing/jichushuxing/Level_2",
                config?.Name ?? currentConfig?.Name ?? "0星0品");
            BindCultivationAttributes(awakenView,
                "Layer/zhuangbeijuexingUI/juexing/jichushuxing/ListView/Panel_1",
                item.Definition.AwakenAttributes, currentLevel, nextLevel);
            int gold = config?.Cost?.FirstOrDefault(value => value != null && value.Length >= 3 && value[0] == 60000)?[2] ?? 0;
            BindAwakenMaterialCosts(config);
            var bonuses = catalog.GetAwakenAdditionalAttributes(item.Slot, currentLevel);
            SetBoundText(awakenView, "Layer/zhuangbeijuexingUI/juexing/fujiashuxing/Text_1", "累计加成");
            SetBoundText(awakenView, "Layer/zhuangbeijuexingUI/juexing/fujiashuxing/Text_2",
                bonuses.Count == 0 ? "当前未激活附加属性" : string.Join("  ", bonuses.Select(row =>
                    $"{AttributeName(row[0])} +{row[1] / 100d:0.##}%")));
            SetBoundText(awakenView, "Layer/zhuangbeijuexingUI/juexing/juexingxiaohao/ConsumeBg/Value", gold.ToString());
            awakenOnceButton.onClick.RemoveAllListeners();
            awakenOnceButton.interactable = config != null;
            awakenOnceButton.onClick.AddListener(() => awakenEquipment?.Invoke(item.Uid));
            SetButtonLabel(awakenView,
                "Layer/zhuangbeijuexingUI/juexing/juexingxiaohao/yijianjinglianBtn", config == null ? "已满级" : "觉醒");
            SetStrengthAllVisible(false);
            SetEquipmentCultivationSubview(2);
        }

        private void BindAwakenMaterialCosts(EquipmentAwakenDefinition config)
        {
            const string root = "Layer/zhuangbeijuexingUI/juexing/juexingxiaohao/";
            int[][] materials = (config?.Cost ?? Array.Empty<int[]>()).Where(c => c != null && c.Length == 3 && c[0] < 60000).ToArray();
            Transform template = HeroEquipmentNodeIds.Get(awakenView, root + "Item")?.transform;
            if (template == null) throw new InvalidOperationException("Awaken material template is missing.");
            Transform parent = template.parent;
            RectTransform layout = (RectTransform)template;
            Text sample = template.Find("Value").GetComponent<Text>();
            float spacing = Mathf.Clamp(((RectTransform)parent).rect.width / Mathf.Max(1, materials.Length),
                sample.rectTransform.rect.width, 110f);
            foreach (Transform child in parent)
                if (child.name.StartsWith("RuntimeAwakenCost_", StringComparison.Ordinal)) child.gameObject.SetActive(false);
            for (int i = 0; i < materials.Length; i++)
            {
                int[] cost = materials[i];
                string nodeName = "RuntimeAwakenCost_" + cost[0];
                Transform item = parent.Find(nodeName);
                if (item == null) { item = UnityEngine.Object.Instantiate(template.gameObject, parent, false).transform; item.name = nodeName; }
                item.gameObject.SetActive(true);
                RectTransform rect = (RectTransform)item;
                rect.anchoredPosition = layout.anchoredPosition +
                    Vector2.right * ((i - (materials.Length - 1) * .5f) * spacing);
                EquipmentMaterialDefinition definition = catalog.GetItem(cost[0]);
                ApplyMaterialIcon(item.GetComponent<Image>(), definition);
                Text value = item.Find("Value")?.GetComponent<Text>();
                if (value != null)
                {
                    int owned = bag.GetTotalQuantityByItemId(cost[0]);
                    value.text = $"{definition?.Name ?? cost[0].ToString()}\n{owned}/{cost[2]}";
                    value.color = owned >= cost[2] ? sample.color
                        : new Color(.72f,.12f,.08f,1f);
                }
            }
            template.gameObject.SetActive(false);
            SetBoundText(awakenView, root + "Name", string.Empty);
        }

        private void ShowDivine(DisplayRecord item)
        {
            if (!CanOpenCultivation(item, 3)) return;
            ShowStrength(item);
            activeCultivationMode = 3;
            showCultivationFrame?.Invoke(3, item.Kind);
            HeroEquipmentNodeIds.Get(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/juexing")?.SetActive(false);
            HeroEquipmentNodeIds.Get(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/shenzhu")?.SetActive(true);
            int currentLevel = item.Equipment.GetLevel(4);
            EquipmentDivineDefinition config = catalog.GetDivine(currentLevel + 1);
            int nextLevel = config != null ? currentLevel + 1 : currentLevel;
            EquipmentDivineDefinition currentConfig = catalog.GetDivine(currentLevel);
            SetBoundText(divineView, "Layer/zhuangbeijuexingUI/shenzhu/jichushuxing/Level_1",
                currentConfig?.Name ?? "0阶0层");
            SetBoundText(divineView, "Layer/zhuangbeijuexingUI/shenzhu/jichushuxing/Level_2",
                config?.Name ?? currentConfig?.Name ?? "0阶0层");
            BindCultivationAttributes(divineView,
                "Layer/zhuangbeijuexingUI/shenzhu/jichushuxing/ListView/Panel_1",
                item.Definition.DivineAttributes, currentLevel, nextLevel);
            int divineItemId = item.Definition.DivineCostItemId;
            EquipmentMaterialDefinition divineItem = catalog.GetItem(divineItemId);
            int divineOwned = bag.GetTotalQuantityByItemId(divineItemId);
            int divineRequired = config?.FragmentCount ?? 0;
            string divineItemPath = "Layer/zhuangbeijuexingUI/shenzhu/juexingxiaohao/Item";
            string divineNamePath = "Layer/zhuangbeijuexingUI/shenzhu/juexingxiaohao/Name";
            string divineValuePath = "Layer/zhuangbeijuexingUI/shenzhu/juexingxiaohao/Value";
            Image divineItemIcon = HeroEquipmentNodeIds.Get(divineView, divineItemPath)?.GetComponent<Image>();
            Image divineItemQualityFrame = HeroEquipmentNodeIds.Get(divineView, divineItemPath + "_bg")?.GetComponent<Image>();
            bool showDivineMaterial = divineItemId > 0 && divineItem != null && divineRequired > 0
                && ApplyMaterialIcon(divineItemIcon, divineItem);
            if (showDivineMaterial) ApplyQualityFrame(divineItemQualityFrame, divineItem.Quality);
            else if (divineItemQualityFrame != null) divineItemQualityFrame.gameObject.SetActive(false);
            HeroEquipmentNodeIds.Get(divineView, divineItemPath)?.SetActive(showDivineMaterial);
            HeroEquipmentNodeIds.Get(divineView, divineNamePath)?.SetActive(showDivineMaterial);
            HeroEquipmentNodeIds.Get(divineView, divineValuePath)?.SetActive(showDivineMaterial);
            SetBoundText(divineView, "Layer/zhuangbeijuexingUI/shenzhu/juexingxiaohao/Name",
                divineItem?.Name ?? string.Empty);
            SetBoundText(divineView, "Layer/zhuangbeijuexingUI/shenzhu/juexingxiaohao/Value",
                $"{divineOwned}/{divineRequired}");
            int gold = config?.Money?.FirstOrDefault(value => value != null && value.Length >= 3 && value[0] == 60000)?[2] ?? 0;
            SetBoundText(divineView, "Layer/zhuangbeijuexingUI/shenzhu/juexingxiaohao/ConsumeBg/Value", gold.ToString());
            divineOnceButton.onClick.RemoveAllListeners();
            divineOnceButton.interactable = config != null;
            int[] skill = currentConfig?.PartSkills?.FirstOrDefault(row => row?.Length == 3 && row[0] == item.Slot);
            string effect = skill == null ? "当前神铸等级无特效" : HeroCatalog.DescribeSkill(skill[1], skill[2]);
            SetBoundText(divineView, "Layer/zhuangbeijuexingUI/shenzhu/fujiashuxing/Text_1", effect);
            divineOnceButton.onClick.AddListener(() =>
            {
                if (config == null)
                {
                    showFeedback?.Invoke("神铸已达上限");
                    return;
                }
                if (divineItemId <= 0 || divineItem == null || divineRequired <= 0)
                {
                    showFeedback?.Invoke("该装备没有有效的神铸消耗配置");
                    return;
                }
                if (divineOwned < divineRequired)
                {
                    showFeedback?.Invoke($"{divineItem.Name}不足");
                    return;
                }
                if (currencies.Gold < gold)
                {
                    showFeedback?.Invoke("金币不足");
                    return;
                }
                divineEquipment?.Invoke(item.Uid);
            });
            SetButtonLabel(divineView,
                "Layer/zhuangbeijuexingUI/shenzhu/juexingxiaohao/Btn_shenzhu", config == null ? "已满级" : "神铸");
            SetStrengthAllVisible(false);
            UnityEngine.Events.UnityAction showEffects = () => ShowDivineEffects(item);
            BindButton(divineView, "Layer/zhuangbeijuexingUI/shenzhu/fujiashuxing/Btn_xiangxi", showEffects);
            BindButton(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/shenzhu/Btn_shenzhutexiao", showEffects);
            SetEquipmentCultivationSubview(3);
        }

        private void ShowDivineEffects(DisplayRecord item)
        {
            if (divineEffects == null)
            {
                var template = Require(divineEffectView, "Layer/Popup/Item");
                divineEffects = new VirtualList<string>(Require(divineEffectView, "Layer/Popup/ListView"),
                    template, template.GetComponent<RectTransform>().rect.height,
                    (row, text, index) => SetText(row, "Content", text));
            }
            int currentLevel = item.Equipment.GetLevel(4);
            var rows = new List<string>();
            foreach (var level in catalog.DivineLevels)
            {
                var skill = level.PartSkills?.FirstOrDefault(x => x?.Length == 3 && x[0] == item.Slot);
                if (skill == null) continue;
                string status = level.Level == currentLevel ? "当前" : level.Level < currentLevel ? "已达成" : "未达成";
                rows.Add($"{level.Name} · {status}\n{HeroCatalog.DescribeSkill(skill[1], skill[2])}");
            }
            if (rows.Count == 0) rows.Add("该部位暂无神铸特效");
            BindButton(divineEffectView, "Layer/Popup/Btn_close", () => divineEffectView.SetVisible(false));
            ShowPopup(divineEffectView);
            divineEffects.SetItems(rows);
        }

        private void SetEquipmentCultivationSubview(int mode)
        {
            SetAffixPageVisible(mode == 4);
            strengthView.SetVisible(mode == 0);
            refineView.SetVisible(mode == 1);
            awakenView.SetVisible(mode == 2);
            divineView.SetVisible(mode == 3);
            faBaoStrengthView.SetVisible(false);
            faBaoRefineView.SetVisible(false);
        }

        private void ConfigureSecondaryControls()
        {
            BindButton(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/juexing/Btn_yijianduihuan",
                () => { BindPopupDismiss(exchangeView, false); ShowPopup(exchangeView); });
            BindButton(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/juexing/Btn_yijianshengxing",
                () => { BindPopupDismiss(autoStarView, false); ShowPopup(autoStarView); });
            BindButton(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/shenzhu/Btn_yijianshengjie",
                () => { BindPopupDismiss(autoDivineView, false); ShowPopup(autoDivineView); });
            BindButton(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/shenzhu/Btn_yijianshengceng",
                () => { BindPopupDismiss(autoDivineView, false); ShowPopup(autoDivineView); });
            BindButton(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/Panel_zhujue/Button_L",
                () => CycleFormation(-1));
            BindButton(cultivateView, "Layer/zhuangbeiyangchengUI/zhuangbei/Panel_zhujue/Button_R",
                () => CycleFormation(1));

            BindPopupDismiss(exchangeView, false);
            BindPopupDismiss(autoStarView, false);
            BindPopupDismiss(autoDivineView, false);
            BindButton(divineEffectView, "Layer/Popup/Btn_close", () => divineEffectView.SetVisible(false));
        }

        private void ConfigureAutoRefineControls()
        {
            if (autoRefineView == null) return;
            BindButton(refineView, "Layer/zhuangbeijinglianUI/jinglian/jinglianxiaohao/yijianjinglianBtn",
                OpenAutoRefine);
            BindButton(autoRefineView, "Layer/Popup/Panel_1/Btn_Plus", () => SetAutoRefineLevels(autoRefineLevels + 1));
            BindButton(autoRefineView, "Layer/Popup/Panel_1/Btn_Plus10", () => SetAutoRefineLevels(autoRefineLevels + 10));
            BindButton(autoRefineView, "Layer/Popup/Panel_1/Btn_Minus", () => SetAutoRefineLevels(autoRefineLevels - 1));
            BindButton(autoRefineView, "Layer/Popup/Panel_1/Btn_Minus10", () => SetAutoRefineLevels(autoRefineLevels - 10));
            BindButton(autoRefineView, "Layer/Popup/Btn_Cancel", () => autoRefineView.SetVisible(false));
            BindButton(autoRefineView, "Layer/Popup/Btn_close", () => autoRefineView.SetVisible(false));
            BindButton(autoRefineView, "Layer/Popup/Btn_Confirm", ConfirmAutoRefine);
        }

        private void ConfigureCultivationEffects()
        {
            cultivationEffects.Clear();
            for (int index = 1; index <= 9; index++)
            {
                GameObject host = HeroEquipmentNodeIds.Get(cultivateView,
                    $"Layer/zhuangbeiyangchengUI/zhuangbei/effect_zhuangbeiyangcheng_{index}");
                if (host == null) continue;
                RuntimeAnimatorController controller = ProjectX.UI.UnityAssetReference.LoadAsset<RuntimeAnimatorController>(
                    $"Animations/HeroEquipment/EquipmentCultivation_{index}");
                if (controller == null)
                    throw new InvalidOperationException($"Unity-native equipment cultivation animation {index} is missing.");

                Transform visualTransform = host.transform.Find("RuntimeUnityNativeCultivationEffect");
                if (visualTransform == null)
                {
                    GameObject visualObject = new GameObject("RuntimeUnityNativeCultivationEffect",
                        typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    visualTransform = visualObject.transform;
                    visualTransform.SetParent(host.transform, false);
                    RectTransform visualRect = (RectTransform)visualTransform;
                    visualRect.anchorMin = visualRect.anchorMax = new Vector2(0.5f, 0.5f);
                    visualRect.pivot = new Vector2(0.5f, 0.5f);
                }
                Image visual = visualTransform.GetComponent<Image>();
                if (visual == null) visual = visualTransform.gameObject.AddComponent<Image>();
                visual.raycastTarget = false;
                visual.preserveAspect = true;
                visual.enabled = false;

                Animator animator = host.GetComponent<Animator>();
                if (animator == null) animator = host.AddComponent<Animator>();
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
                animator.enabled = false;
                host.SetActive(false);
                cultivationEffects.Add(new CultivationEffect(host, animator, visual));
            }
        }

        private static bool IsChangeListCell(Transform value) => value != null
            && (IsBoundListCell(value) || value.name.StartsWith("ChangeCandidate_", StringComparison.Ordinal));

        private void ShowCultivationEffect(int index)
        {
            for (int offset = 0; offset < cultivationEffects.Count; offset++)
            {
                CultivationEffect effect = cultivationEffects[offset];
                bool selectedEffect = offset + 1 == index;
                effect.Host.SetActive(selectedEffect);
                effect.Animator.enabled = selectedEffect;
                if (!selectedEffect) continue;
                effect.Visual.enabled = true;
                effect.Animator.Rebind();
                effect.Animator.Play(0, 0, 0f);
                effect.Animator.Update(0f);
            }
        }

        private void HideCultivationEffects()
        {
            foreach (CultivationEffect effect in cultivationEffects)
            {
                effect.Animator.enabled = false;
                effect.Host.SetActive(false);
            }
        }

        private sealed class CultivationEffect
        {
            public readonly GameObject Host;
            public readonly Animator Animator;
            public readonly Image Visual;

            public CultivationEffect(GameObject host, Animator animator, Image visual)
            {
                Host = host;
                Animator = animator;
                Visual = visual;
            }
        }

        private bool CanOpenCultivation(DisplayRecord item, int mode)
        {
            int[] functionIds = { 1120, 1130, 1140, 1150 };
            int minimumLevel = FunctionUnlockCatalog.Resolve(functionIds[Mathf.Clamp(mode, 0, functionIds.Length - 1)]).OpenLevel;
            if (getPlayerLevel() < minimumLevel)
            {
                showFeedback?.Invoke($"{CultivationDisplay.Name(minimumLevel)}开启");
                return false;
            }
            if (mode == 2 && item.Definition.Quality < 5)
            {
                showFeedback?.Invoke("需要橙色以上装备");
                return false;
            }
            if (mode == 3 && item.Definition.Quality < 6)
            {
                showFeedback?.Invoke("需要红色以上装备");
                return false;
            }
            if (mode == 3 && (item.Definition.DivineCostItemId <= 0
                || item.Definition.DivineAttributes == null || item.Definition.DivineAttributes.Length == 0))
            {
                showFeedback?.Invoke("该装备没有有效的神铸配置");
                return false;
            }
            return true;
        }

        private void SetStrengthAllVisible(bool visible)
        {
            GameObject strengthAll = HeroEquipmentNodeIds.Get(cultivateView,
                "Layer/zhuangbeiyangchengUI/zhuangbei/Btn_yijianqianghua");
            if (strengthAll != null) strengthAll.SetActive(visible);
        }

        private void OpenAutoRefine()
        {
            if (selected.Uid == 0 || selected.Kind != HeroEquipmentKind.Equipment) return;
            SetBoundText(autoRefineView, "Layer/Popup/Panel_1/Name", selected.Definition.Name);
            ApplyIcon(HeroEquipmentNodeIds.Get(autoRefineView, "Layer/Popup/Panel_1/Item")?.GetComponent<Image>(), selected);
            GameObject autoRefinePanel = HeroEquipmentNodeIds.Get(autoRefineView, "Layer/Popup/Panel_1");
            ApplyQualityFrame(autoRefinePanel?.transform.Find("Item_bg")?.GetComponent<Image>(),
                selected.Definition.Quality);
            SetButtonLabel(autoRefineView, "Layer/Popup/Btn_Cancel", "取消");
            SetButtonLabel(autoRefineView, "Layer/Popup/Btn_Confirm", "确定");
            SetButtonLabel(autoRefineView, "Layer/Popup/Panel_1/Btn_Minus", "-1");
            SetButtonLabel(autoRefineView, "Layer/Popup/Panel_1/Btn_Minus10", "-10");
            SetButtonLabel(autoRefineView, "Layer/Popup/Panel_1/Btn_Plus", "+1");
            SetButtonLabel(autoRefineView, "Layer/Popup/Panel_1/Btn_Plus10", "+10");
            IReadOnlyList<int> materialIds = catalog.GetRefineMaterialIds();
            for (int index = 0; index < 4; index++)
            {
                string path = $"Layer/Popup/Panel_2/Item_{index + 1}";
                GameObject slot = HeroEquipmentNodeIds.Get(autoRefineView, path);
                if (slot == null) continue;
                EquipmentMaterialDefinition material = index < materialIds.Count
                    ? catalog.GetItem(materialIds[index]) : null;
                slot.SetActive(material != null);
                Image materialQualityFrame = slot.transform.parent
                    ?.Find(slot.name + "_bg")?.GetComponent<Image>();
                if (material == null)
                {
                    if (materialQualityFrame != null) materialQualityFrame.gameObject.SetActive(false);
                    continue;
                }
                ApplyQualityFrame(materialQualityFrame, material.Quality);
                SetBoundText(autoRefineView, path + "/Value",
                    bag.GetTotalQuantityByItemId(material.Id).ToString());
                ApplyMaterialIcon(slot.GetComponent<Image>(), material);
            }
            autoRefineLevels = 1;
            SetAutoRefineLevels(1);
            ShowPopup(autoRefineView);
        }

        private void SetAutoRefineLevels(int value)
        {
            autoRefineLevels = Mathf.Clamp(value, 1, Mathf.Max(1, catalog.MaxRefineLevel - selected.RefineLevel));
            SetBoundText(autoRefineView, "Layer/Popup/Panel_1/Count/Value", autoRefineLevels.ToString());
        }

        private void ConfirmAutoRefine()
        {
            if (selected.Uid == 0 || selected.Kind != HeroEquipmentKind.Equipment) return;
            SubmitRefine(selected, autoRefineLevels);
        }

        private void SubmitRefine(DisplayRecord item, int levels)
        {
            int need = -unchecked((int)item.Experience);
            for (int level = item.RefineLevel; level < item.RefineLevel + levels; level++)
            {
                int cost = catalog.GetRefineExperience(level, item.Definition.Quality);
                if (cost <= 0) { showFeedback?.Invoke("超过精炼上限"); return; }
                need += cost;
            }
            int remaining = Mathf.Max(1, need);
            int[] itemIds = new int[4];
            int[] itemCounts = new int[4];
            int materialIndex = 0;
            foreach (BagItemRecord material in bag.GetItemsByType(4)
                .Where(value => catalog.GetRefineMaterialExperience(value.ItemId) > 0 && value.Quantity > 0)
                .OrderByDescending(value => catalog.GetRefineMaterialExperience(value.ItemId))
                .ThenBy(value => value.ItemId))
            {
                if (materialIndex >= itemIds.Length || remaining <= 0) break;
                int perItem = catalog.GetRefineMaterialExperience(material.ItemId);
                int count = Mathf.Clamp(Mathf.CeilToInt(remaining / (float)perItem), 1, material.Quantity);
                itemIds[materialIndex] = material.ItemId;
                itemCounts[materialIndex] = count;
                remaining -= count * perItem;
                materialIndex++;
            }
            if (remaining > 0) { showFeedback?.Invoke("精炼石不足"); return; }
            autoRefineView.SetVisible(false);
            autoRefineEquipment?.Invoke(item.Uid, itemIds, itemCounts);
        }

        private void CycleFormation(int delta)
        {
            HeroEquipmentKind kind = selected.Kind;
            int slot = selected.Slot;
            int mode = Mathf.Max(0, activeCultivationMode);
            int next = formationPosition;
            for (int attempt = 0; attempt < 5; attempt++)
            {
                next = (next - 1 + delta + 5) % 5 + 1;
                DisplayRecord[] candidates = kind == HeroEquipmentKind.FaBao
                    ? faBao.Items.Where(item => item.CanEquip && item.FormationPosition == next)
                        .OrderBy(item => item.Slot).Select(item => new DisplayRecord(item)).ToArray()
                    : equipment.Items.Where(item => item.FormationPosition == next)
                        .OrderBy(item => item.Slot).Select(item => new DisplayRecord(item)).ToArray();
                DisplayRecord target = candidates.FirstOrDefault(item => item.Slot == slot);
                if (target.Uid == 0) target = candidates.FirstOrDefault();
                if (target.Uid == 0) continue;
                if (!CanOpenCultivation(target, mode)) return;
                formationPosition = next;
                activeKind = kind;
                selectedFaBaoMaterials.Clear();
                ShowCultivationTab(target, mode);
                return;
            }
        }

        private static void BindButton(UnityUiView view, string path, UnityEngine.Events.UnityAction action)
        {
            GameObject target = HeroEquipmentNodeIds.Get(view, path);
            if (target == null) return;
            Button button = EnsureClickable(target.transform);
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
        }

        private static void BindPopupDismiss(UnityUiView view, bool confirmWrites)
        {
            if (view == null) return;
            BindButton(view, "Layer/Popup/Btn_close", () => view.SetVisible(false));
            BindButton(view, "Layer/Popup/Btn_Cancel", () => view.SetVisible(false));
            if (!confirmWrites) BindButton(view, "Layer/Popup/Btn_Confirm", () => view.SetVisible(false));
        }

        private static void ShowPopup(UnityUiView view)
        {
            if (view == null) return;
            view.ShowPopup();
        }

        private void BindStrengthTargets(DisplayRecord current)
        {
            GameObject template = HeroEquipmentNodeIds.Get(cultivateView,
                "Layer/zhuangbeiyangchengUI/zhuangbei/List/item_layer");
            if (template == null) return;
            Transform parent = template.transform.parent;
            ClearRuntimeCultivationTargets(parent);
            bool hasWearer = current.FormationPosition > 0;
            parent.gameObject.SetActive(hasWearer);
            if (!hasWearer)
            {
                template.SetActive(false);
                return;
            }
            DisplayRecord[] targets = equipment.Items
                .Select(value => new DisplayRecord(value))
                .Where(value => value.FormationPosition == current.FormationPosition)
                .OrderBy(value => value.Slot)
                .Take(4)
                .ToArray();
            if (targets.Length == 0)
            {
                template.SetActive(false);
                return;
            }
            RectTransform templateRect = template.GetComponent<RectTransform>();
            Vector2 start = templateRect != null ? templateRect.anchoredPosition : Vector2.zero;
            for (int index = 0; index < targets.Length; index++)
            {
                Transform slot = index == 0 ? template.transform
                    : UnityEngine.Object.Instantiate(template, parent, false).transform;
                DisplayRecord target = targets[index];
                slot.name = index == 0 ? "item_layer" : $"RuntimeStrengthTarget_{index}";
                BindCultivationTargetMarker(slot, target.Uid);
                RectTransform rect = slot as RectTransform;
                if (rect != null) rect.anchoredPosition = start + new Vector2(index * 88f, 0f);
                slot.gameObject.SetActive(true);
                BindEquipmentCultivationQualityFrame(slot.Find("icon"), target.Definition.Quality);
                Transform equipmentIcon = slot.Find("zhuangbeiIcon");
                Transform faBaoIcon = equipmentIcon?.Find("RuntimeFaBaoCultivationIcon");
                if (faBaoIcon != null) faBaoIcon.gameObject.SetActive(false);
                ApplyIcon(equipmentIcon?.GetComponent<Image>(), target);
                RectTransform equipmentIconRect = equipmentIcon as RectTransform;
                if (equipmentIconRect != null) equipmentIconRect.sizeDelta = new Vector2(80f, 80f);
                Transform choose = slot.Find("Choose");
                if (choose != null) choose.gameObject.SetActive(target.Uid == current.Uid);
                Button button = EnsureClickable(slot);
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => ShowCultivationTab(target, activeCultivationMode));
            }
        }

        private static void BindCultivationTargetMarker(Transform cell, uint uid)
        {
            foreach (Transform marker in cell.Cast<Transform>()
                .Where(value => value.name.StartsWith("StrengthTargetUid_", StringComparison.Ordinal)).ToArray())
            {
                marker.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(marker.gameObject);
            }
            var markerObject = new GameObject($"StrengthTargetUid_{uid}", typeof(RectTransform));
            markerObject.transform.SetParent(cell, false);
        }

        private static void ClearRuntimeCultivationTargets(Transform listRoot)
        {
            foreach (Transform child in listRoot.Cast<Transform>()
                .Where(value => value.name.StartsWith("RuntimeStrengthTarget_", StringComparison.Ordinal)
                    || value.name.StartsWith("RuntimeFaBaoCultivationItem_", StringComparison.Ordinal))
                .ToArray())
            {
                child.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(child.gameObject);
            }
        }

        private void BindEquipmentCultivationQualityFrame(Transform target, int quality)
        {
            if (target == null) return;
            Image image = target.GetComponent<Image>();
            Sprite sprite = resources.LoadFirst(
                $"Art/Hero/common_quality_{Mathf.Clamp(quality, 1, 7):00}");
            target.gameObject.SetActive(sprite != null);
            if (image == null) return;
            image.sprite = sprite;
            image.enabled = sprite != null;
            image.preserveAspect = true;
            image.raycastTarget = false;
            Button button = target.GetComponent<Button>();
            if (button != null) button.enabled = false;
        }

        private void BindRefineMaterials(IReadOnlyList<int> materialIds)
        {
            for (int index = 0; index < 4; index++)
            {
                string path = $"Layer/zhuangbeijinglianUI/jinglian/jinglianxiaohao/Item_{index + 1}";
                GameObject slot = HeroEquipmentNodeIds.Get(refineView, path);
                if (slot == null) continue;
                EquipmentMaterialDefinition material = index < materialIds.Count
                    ? catalog.GetItem(materialIds[index]) : null;
                slot.SetActive(material != null);
                if (material == null) continue;
                SetBoundText(refineView, path + "/Value",
                    bag.GetTotalQuantityByItemId(material.Id).ToString());
                SetBoundText(refineView, path + "/Text", $"经验+{material.RefineExperience}");
                ApplyMaterialIcon(EnsureMaterialIcon(slot.transform), material);
            }
        }

        private static void BindCultivationAttributes(UnityUiView view, string templatePath,
            IReadOnlyList<int[]> attributes, int currentLevel, int nextLevel)
        {
            GameObject templateObject = HeroEquipmentNodeIds.Get(view, templatePath);
            if (templateObject == null) return;
            Transform template = templateObject.transform;
            Transform parent = template.parent;
            foreach (Transform child in parent.Cast<Transform>()
                .Where(value => value.name.StartsWith("RuntimeCultivationAttribute_", StringComparison.Ordinal))
                .ToArray())
            {
                child.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(child.gameObject);
            }

            int[][] validAttributes = attributes == null
                ? Array.Empty<int[]>()
                : attributes.Where(value => value != null && value.Length >= 2).ToArray();
            templateObject.SetActive(validAttributes.Length > 0);
            if (validAttributes.Length == 0) return;

            RectTransform templateRect = template.GetComponent<RectTransform>();
            Vector2 start = templateRect != null ? templateRect.anchoredPosition : Vector2.zero;
            float rowHeight = templateRect != null ? Mathf.Max(1f, templateRect.rect.height) : 35f;
            bool isMax = nextLevel <= currentLevel;
            for (int index = 0; index < validAttributes.Length; index++)
            {
                Transform row = index == 0 ? template
                    : UnityEngine.Object.Instantiate(template, parent, false);
                row.name = index == 0 ? template.name : $"RuntimeCultivationAttribute_{index}";
                RectTransform rowRect = row.GetComponent<RectTransform>();
                if (rowRect != null) rowRect.anchoredPosition = start + new Vector2(0f, -rowHeight * index);
                row.gameObject.SetActive(true);

                int type = validAttributes[index][0];
                int perLevel = validAttributes[index][1];
                SetText(row, "Value_0", AttributeName(type));
                SetText(row, "Value_1", checked(perLevel * currentLevel).ToString());
                SetText(row, "Value_2", checked(perLevel * nextLevel).ToString());
                SetText(row, "Value_3", perLevel.ToString());
                SetActive(row, "Image", !isMax);
                SetActive(row, "To", !isMax);
                SetActive(row, "Value_2", !isMax);
                SetActive(row, "Value_3", !isMax);
            }
        }

        private static Image EnsureMaterialIcon(Transform slot)
        {
            Transform existing = slot.Find("RuntimeMaterialIcon");
            GameObject value = existing != null ? existing.gameObject
                : new GameObject("RuntimeMaterialIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = value.GetComponent<RectTransform>();
            rect.SetParent(slot, false);
            rect.anchorMin = new Vector2(0.08f, 0.08f);
            rect.anchorMax = new Vector2(0.92f, 0.92f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
            rect.SetAsFirstSibling();
            Image image = value.GetComponent<Image>();
            image.raycastTarget = false;
            return image;
        }

        private bool ApplyMaterialIcon(Image image, EquipmentMaterialDefinition material)
        {
            if (image == null) return false;
            bool usedPlaceholder = false;
            Sprite sprite = material != null && material.Picture > 0
                ? resources.LoadItemIcon(material.Picture, out usedPlaceholder) : null;
            image.sprite = sprite;
            image.enabled = sprite != null;
            image.preserveAspect = true;
            return image.enabled;
        }

        private static void SetButtonLabel(UnityUiView view, string path, string value)
        {
            GameObject target = HeroEquipmentNodeIds.Get(view, path);
            if (target == null) return;
            Text label = target.GetComponentsInChildren<Text>(true).FirstOrDefault();
            if (label == null)
            {
                GameObject labelObject = new GameObject("RuntimeLabel",
                    typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LocalizedLabel));
                RectTransform rect = labelObject.GetComponent<RectTransform>();
                rect.SetParent(target.transform, false);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                label = labelObject.GetComponent<Text>();
                label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                label.fontSize = 24;
                label.color = new Color(0.55f, 0.18f, 0.04f, 1f);
            }
            label.text = value;
            label.alignment = TextAnchor.MiddleCenter;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            label.gameObject.SetActive(true);
        }

        private bool IsMissing(DisplayRecord item)
        {
            bool placeholder;
            if (item.Kind == HeroEquipmentKind.FaBao)
                resources.LoadFaBaoIcon(item.Definition.Picture, out placeholder);
            else
                resources.LoadEquipmentIcon(item.Definition.Picture, out placeholder);
            return placeholder;
        }

        private void ApplyIcon(Image image, DisplayRecord item, bool preserveLayout = false)
        {
            if (image == null) return;
            image.sprite = item.Kind == HeroEquipmentKind.FaBao
                ? resources.LoadFaBaoIcon(item.Definition.Picture, out _)
                : resources.LoadEquipmentIcon(item.Definition.Picture);
            image.enabled = image.sprite != null;
            if (preserveLayout) return;
            image.preserveAspect = true;
            RectTransform rect = image.rectTransform;
            bool isDetail = image == detailIcon;
            if (isDetail)
            {
                ApplyQualityFrame(detailQualityFrame, item.Definition.Quality);
                return;
            }
            const float size = 100f;
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
        }

        private void ApplyQualityFrame(Image image, int quality)
        {
            if (image == null) return;
            image.sprite = resources.LoadFirst(
                $"Art/Hero/common_quality_{Mathf.Clamp(quality, 1, 7):00}");
            image.enabled = image.sprite != null;
            image.gameObject.SetActive(image.enabled);
        }

        private static Image EnsureDetailQualityFrame(Transform host)
            => host.Find("RuntimeEquipmentDetailQualityFrame").GetComponent<Image>();

        private static Image EnsureDetailIcon(Transform host)
            => host.Find("RuntimeEquipmentDetailIcon").GetComponent<Image>();

        private void ConfigureDetailListLayout()
        {
            GameObject viewportObject = Require(detailView, "Layer/zhuangbeiInfoUI/Info/ListView");
            ScrollRect scroll = viewportObject.GetComponent<ScrollRect>();
            if (scroll == null || scroll.content == null || scroll.content.name != "DetailContent")
                throw new InvalidOperationException("Equipment detail prefab scroll bindings are incomplete.");
        }

        private void ConfigureBuildRecommendation()
        {
            buildRecommendationText = detailView.GameObject.GetComponentsInChildren<Text>(true)
                .FirstOrDefault(value => value.name == "BuildRecommendation");
            if (buildRecommendationText == null)
                throw new InvalidOperationException("Equipment detail prefab recommendation is missing.");
            buildRecommendationText.gameObject.SetActive(false);
        }

        private void ConfigureCultivationButtons()
        {
            if (cultivationOnly || detailView == null) return;
            foreach (string path in new[]
            {
                "Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/jinglianshuxing/Btn_jinglian",
                "Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/juexingshuxing/Btn_juexing",
                "Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/shenzhushuxing/Btn_shenzhu",
            })
            {
                GameObject button = HeroEquipmentNodeIds.Get(detailView, path);
                if (button != null) button.SetActive(true);
            }
        }

        private void BindDetailCultivationButton(string path, bool visible, UnityEngine.Events.UnityAction action)
        {
            Button button = HeroEquipmentNodeIds.Get(detailView, path)?.GetComponent<Button>();
            if (button == null) return;
            button.gameObject.SetActive(visible);
            button.onClick.RemoveAllListeners();
            if (visible) button.onClick.AddListener(action);
        }

        private void SetSectionVisible(string section, bool visible)
        {
            HeroEquipmentNodeIds.Get(detailView, $"Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/{section}")?.SetActive(visible);
        }

        private void SetDetailText(string path, string value)
        {
            Text text = HeroEquipmentNodeIds.Get(detailView, path)?.GetComponent<Text>();
            if (text != null) text.text = value;
        }

        private bool BindDetailCultivationAttributes(string section, IReadOnlyList<int[]> attributes, int level,
            IReadOnlyList<int[]> additionalAttributes = null)
        {
            GameObject sectionObject = HeroEquipmentNodeIds.Get(detailView,
                $"Layer/zhuangbeiInfoUI/Info/ListView/DetailContent/{section}");
            if (sectionObject == null) return false;
            KeyValuePair<int, long>[] values = CultivationTotals(attributes, level, additionalAttributes).ToArray();
            return RenderDetailValues(sectionObject, section, values);
        }

        private static SortedDictionary<int, long> CultivationTotals(IReadOnlyList<int[]> attributes, int level,
            IReadOnlyList<int[]> additionalAttributes = null)
        {
            var totals = new SortedDictionary<int, long>();
            foreach (int[] attribute in attributes ?? Array.Empty<int[]>())
            {
                if (attribute == null || attribute.Length < 2) continue;
                totals.TryGetValue(attribute[0], out long current);
                totals[attribute[0]] = checked(current + (long)attribute[1] * level);
            }
            foreach (int[] attribute in additionalAttributes ?? Array.Empty<int[]>())
            {
                if (attribute == null || attribute.Length < 2) continue;
                totals.TryGetValue(attribute[0], out long current);
                totals[attribute[0]] = checked(current + attribute[1]);
            }
            return totals;
        }

        private bool RenderDetailValues(GameObject sectionObject, string section, KeyValuePair<int, long>[] values)
        {
            Transform[] rows = sectionObject.transform.Cast<Transform>()
                .Where(value => value.name.StartsWith("Atrribute_", StringComparison.Ordinal))
                .OrderBy(value => value.GetSiblingIndex()).ToArray();
            if (values.Length > rows.Length)
                throw new InvalidOperationException($"Equipment detail {section} has too few authored attribute rows.");
            for (int index = 0; index < rows.Length; index++)
            {
                rows[index].gameObject.SetActive(index < values.Length);
                if (index >= values.Length) continue;
                Text label = rows[index].GetComponent<Text>();
                if (label != null) label.text = AttributeName(values[index].Key);
                long amount = values[index].Value;
                string number = values[index].Key >= 10
                    ? (amount / 100d).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "%"
                    : amount.ToString(System.Globalization.CultureInfo.InvariantCulture);
                SetText(rows[index], "Value", (amount >= 0 ? "+" : string.Empty) + number);
            }
            return values.Any(pair => pair.Value != 0);
        }

        internal static string AttributeName(int type)
        {
            switch (type)
            {
                case 1: return "攻击";
                case 2: return "物防";
                case 3: return "法防";
                case 4: return "生命";
                case 5: return "速度";
                case 6: return "命中";
                case 7: return "闪避";
                case 8: return "暴击";
                case 9: return "抗暴";
                case 10: return "攻击加成";
                case 11: return "物防加成";
                case 12: return "法防加成";
                case 13: return "生命加成";
                case 14: return "速度加成";
                case 15: return "命中率";
                case 16: return "闪避率";
                case 17: return "暴击率";
                case 18: return "抗暴率";
                default: return "基础属性";
            }
        }

        private static void SetActive(Transform root, string path, bool value)
        {
            Transform target = root.Find(path);
            if (target != null) target.gameObject.SetActive(value);
        }

        private static void SetText(Transform root, string path, string value)
        {
            Text text = root.Find(path)?.GetComponent<Text>();
            if (text != null) text.text = value;
        }

        private static void BindExperience(UnityUiView view, string path, uint current, int required)
        {
            SetBoundText(view, path + "/Value", required > 0 ? $"{current}/{required}" : "已满级");
            var bar = Require(view, path + "/LoadingBar").GetComponent<Image>();
            bar.fillAmount = required > 0 ? Mathf.Clamp01(current / (float)required) : 1f;
        }

        private static void SetBoundText(UnityUiView view, string path, string value)
        {
            Text text = HeroEquipmentNodeIds.Get(view, path)?.GetComponent<Text>();
            if (text != null) text.text = value;
        }

        private static GameObject Require(UnityUiView view, string path)
            => HeroEquipmentNodeIds.Get(view, path) ?? throw new InvalidOperationException($"Hero equipment UI node was not found: {path}");
        private static Text RequireText(UnityUiView view, string path)
            => Require(view, path).GetComponent<Text>() ?? throw new InvalidOperationException($"Hero equipment UI text was not found: {path}");
        private static Button RequireButton(UnityUiView view, string path)
            => EnsureClickable(Require(view, path).transform);

        private static Button EnsureClickable(Transform target)
        {
            Graphic graphic = target.GetComponent<Graphic>();
            if (graphic == null)
            {
                Image image = target.gameObject.AddComponent<Image>();
                image.color = new Color(1f, 1f, 1f, 0.01f);
                graphic = image;
            }
            graphic.enabled = true;
            graphic.raycastTarget = true;
            if (graphic is Image imageGraphic && imageGraphic.color.a <= 0.001f)
                imageGraphic.color = new Color(imageGraphic.color.r, imageGraphic.color.g, imageGraphic.color.b, 0.01f);
            CanvasGroup canvasGroup = target.GetComponent<CanvasGroup>();
            if (canvasGroup != null) canvasGroup.blocksRaycasts = true;
            Button button = target.GetComponent<Button>() ?? target.gameObject.AddComponent<Button>();
            button.enabled = true;
            button.targetGraphic = graphic;
            return button;
        }

    }
}
