using System;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace ProjectX.UI
{
    internal static class DrawNodeIds
    {
        public static GameObject Get(UnityUiView view, string path)
        {
            if (view == null) throw new ArgumentNullException(nameof(view));
            return view.FindNode(path)
                ?? throw new InvalidOperationException($"Unity Draw node is missing: {path}");
        }
    }

    public sealed class DrawPresenter : IDisposable
    {
        private readonly UnityUiView view;
        private readonly UnityUiView singleResultView;
        private readonly UnityUiView tenResultView;
        private readonly UnityUiView previewView;
        private readonly GameObject previewFrame;
        private readonly Transform previewTabTemplate;
        private readonly DrawStore store;
        private readonly IServerTimeProvider serverTime;
        private readonly Action<byte, byte> draw;
        private readonly Action close;
        private readonly IUiResourceProvider resources;
        private readonly ShopCatalog itemCatalog;
        private readonly CurrencyStore currencies;
        private readonly BagStore bag;
        private readonly Text statusText;
        private readonly Text resultText;
        private UnityNativeHeroPreviewAnimation resultModel;
        private Image duplicateResultIcon;
        private GameObject duplicateOverlay;
        private Image duplicateOverlayBackdrop;
        private Image duplicateOverlayTitle;
        private Image duplicateOverlayPlatform;
        private Image duplicateOverlaySkillIcon;
        private Text duplicateOverlaySkillName;
        private Image duplicateOverlayPortraitFrame;
        private Image duplicateOverlayPortrait;
        private Text duplicateOverlayAmount;
        private Text duplicateOverlaySoulName;
        private Text duplicateOverlayConversion;
        private Image resultQualityImage;
        private Animator singleResultAnimator;
        private Animator tenResultAnimator;
        private bool singleResultAnimationPlaying;
        private bool tenResultAnimationPlaying;
        private float tenResultDeadline;
        private readonly GameObject furnaceEffect;
        private readonly Action<byte, byte> requestDraw;
        private ScrollRect previewScroll;
        private RectTransform previewContent;
        private Transform previewNativeList;
        private GameObject previewNativeTemplate;
        private ScrollRect previewNativeScroll;
        private RectTransform previewNativeContent;
        private readonly GameObject heroPreviewFrame;
        private readonly UnityUiView heroPreviewView;
        private ScrollRect heroPreviewInfoScroll;
        private RectTransform heroPreviewInfoContent;
        private UnityNativeHeroPreviewAnimation heroPreviewModel;
        private Image heroPreviewFallback;
        private Text heroPreviewSkillDescription;
        private Text heroPreviewTalentDescription;
        private GameObject transformedResultVisual;
        private Image transformedResultFrame;
        private Image transformedResultIcon;
        private Text transformedResultAmount;
        private byte previewPoolKind;
        private DrawResultRecord displayedResult;
        private string previewWishKey;
        private byte lastPendingKind;

        public DrawPresenter(UnityUiView view, UnityUiView singleResultView, UnityUiView tenResultView,
            UnityUiView previewView, UnityUiView previewFrameView, UnityUiView heroPreviewTemplate,
            DrawStore store, IServerTimeProvider serverTime, IUiResourceProvider resources, ShopCatalog itemCatalog,
            CurrencyStore currencies, BagStore bag, Action<byte, byte> draw, Action close)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.singleResultView = singleResultView ?? throw new ArgumentNullException(nameof(singleResultView));
            this.tenResultView = tenResultView ?? throw new ArgumentNullException(nameof(tenResultView));
            this.previewView = previewView ?? throw new ArgumentNullException(nameof(previewView));
            if (previewFrameView == null) throw new ArgumentNullException(nameof(previewFrameView));
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            this.serverTime = serverTime ?? throw new ArgumentNullException(nameof(serverTime));
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            this.itemCatalog = itemCatalog ?? throw new ArgumentNullException(nameof(itemCatalog));
            this.currencies = currencies ?? throw new ArgumentNullException(nameof(currencies));
            this.bag = bag ?? throw new ArgumentNullException(nameof(bag));
            this.draw = draw ?? throw new ArgumentNullException(nameof(draw));
            requestDraw = this.draw;
            this.close = close ?? throw new ArgumentNullException(nameof(close));
            if (heroPreviewTemplate == null) throw new ArgumentNullException(nameof(heroPreviewTemplate));

            Reparent(singleResultView, view.GameObject.transform);
            Reparent(tenResultView, view.GameObject.transform);
            previewFrame = UnityEngine.Object.Instantiate(previewFrameView.GameObject, view.GameObject.transform);
            previewFrame.name = "DrawRewardPreviewFrame";
            previewTabTemplate = previewFrame.transform.Find(
                "Panel_12/Bg/Btn_ListView/Panel_10/Button1");
            Reparent(previewView, previewFrame.transform);
            heroPreviewFrame = UnityEngine.Object.Instantiate(previewFrameView.GameObject, view.GameObject.transform);
            heroPreviewFrame.name = "DrawHeroPreviewFrame";
            GameObject heroPreviewObject = UnityEngine.Object.Instantiate(heroPreviewTemplate.GameObject,
                heroPreviewFrame.transform);
            heroPreviewObject.name = "DrawHeroPreview";
            heroPreviewView = new UnityUiView(heroPreviewObject);
            Normalize(singleResultView.GameObject);
            Normalize(tenResultView.GameObject);
            Normalize(previewFrame);
            Normalize(previewView.GameObject);
            Normalize(heroPreviewFrame);
            Normalize(heroPreviewView.GameObject);
            ConfigureHeroPreviewInfoScroll();
            singleResultView.GameObject.SetActive(false);
            tenResultView.GameObject.SetActive(false);
            previewView.GameObject.SetActive(false);
            previewFrame.SetActive(false);
            heroPreviewFrame.SetActive(false);
            BindFirst(view.GameObject.transform, close, "CloseBtn", "Btn_Close");
            BindDrawButtons();
            view.BindClick("Layer/RewardPreview", ShowPreview, true);
            BindFirst(previewView.GameObject.transform, HidePreview, "CloseBtn", "Btn_Close", "Background");
            BindFirst(previewFrame.transform, HidePreview, "CloseBtn", "Btn_Close");
            BindFirst(heroPreviewFrame.transform, HidePreviewHeroDetail, "CloseBtn", "Btn_Close");
            CreatePreviewUi();
            // The imported Cocos screen already owns the lower decorative band. Do not
            // overlay a diagnostic status label there: it covered original Draw art.
            statusText = null;
            resultText = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/shenjiang/Name").GetComponent<Text>();
            BindResultControls(singleResultView.GameObject.transform);
            BindResultControls(tenResultView.GameObject.transform);
            furnaceEffect = CreateFurnaceEffect(view.GameObject.transform);
            CreateDuplicateOverlay();
            CreateTransformedResultVisual();
            singleResultAnimator = singleResultView.GameObject.GetComponent<Animator>();
            tenResultAnimator = tenResultView.GameObject.GetComponent<Animator>();
            if (singleResultAnimator == null || tenResultAnimator == null)
                throw new InvalidOperationException("Unity Draw result Prefabs require native Animator components.");
            singleResultAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            tenResultAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            store.Changed += Render;
            currencies.Changed += RenderPools;
            bag.Changed += RenderPools;
            Render();
        }

        public int PoolCount => store.Count;
        public int ResultCount => store.LastResult?.Rewards.Count ?? 0;
        public bool IsSingleResultVisible => singleResultView.GameObject.activeSelf;
        public bool IsResultVisible => singleResultView.GameObject.activeSelf || tenResultView.GameObject.activeSelf;
        public bool FurnaceEffectLoaded => furnaceEffect != null;
        public int PreviewRenderedCount => previewContent == null ? 0 : previewContent.childCount;
        public byte PreviewPoolKind => previewPoolKind;
        public bool IsPreviewHeroDetailVisible => heroPreviewFrame != null && heroPreviewFrame.activeSelf;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        public Transform DesktopPreviewFrame => IsPreviewHeroDetailVisible ? heroPreviewFrame.transform
            : previewFrame && previewFrame.activeSelf ? previewFrame.transform : null;
        public Transform DesktopPreviewContent => IsPreviewHeroDetailVisible
            ? heroPreviewView.GameObject.transform : previewView.GameObject.transform;
#endif
        public bool ScrollPreviewToEnd()
        {
            ScrollRect scroll = previewNativeScroll ?? previewScroll;
            RectTransform content = previewNativeContent ?? previewContent;
            if (scroll == null || content == null || scroll.viewport == null) return false;
            Canvas.ForceUpdateCanvases();
            if (content.rect.height <= scroll.viewport.rect.height) return false;
            scroll.verticalNormalizedPosition = 0f;
            return true;
        }

        public void Tick()
        {
            if (singleResultAnimationPlaying && IsAnimationComplete(singleResultAnimator))
            {
                singleResultAnimationPlaying = false;
                HandleSingleResultAnimationCompleted();
            }
            if (tenResultAnimationPlaying && (IsAnimationComplete(tenResultAnimator) || Time.unscaledTime >= tenResultDeadline))
            {
                if (!IsAnimationComplete(tenResultAnimator)) PlayResultAnimation(tenResultAnimator, "DrawTenResult", 1f);
                tenResultAnimationPlaying = false;
            }
            if (view.GameObject.activeInHierarchy && !IsResultVisible && lastPendingKind != store.PendingKind) RenderPools();
        }

        public void Render()
        {
            RenderPools();
            DrawResultRecord result = store.LastResult;
            if (result != null && ReferenceEquals(displayedResult, result) && IsResultVisible) return;
            displayedResult = result;
            singleResultAnimationPlaying = false;
            tenResultAnimationPlaying = false;
            if (result == null)
            {
                SetMainDrawContentVisible(true);
                return;
            }
            SetMainDrawContentVisible(false);
            bool single = result.DrawType == 1;
            DrawRewardRecord duplicateConversion = !single && result.Rewards.Count == 1
                ? result.GuaranteedRewards.Concat(result.Rewards).FirstOrDefault(value =>
                    value.TransformItemId > 0 || value.TransformAmount > 0)
                : null;
            // Only a one-entry conversion response uses the single composition.
            // Multi-entry ten-draw rewards must remain visible in the ten native slots.
            bool showDuplicateConversion = duplicateConversion != null;
            SetOriginalResultGraphicsVisible(!showDuplicateConversion);
            if (duplicateOverlay != null) duplicateOverlay.SetActive(showDuplicateConversion);
            singleResultView.GameObject.SetActive(single || showDuplicateConversion);
            tenResultView.GameObject.SetActive(!single);
            // Result prefabs carry their own Canvas. In a ten-draw duplicate
            // conversion, keep the ten view active for its original continuation
            // controller but make its canvas transparent so it cannot cover the
            // single-result conversion composition rendered above it.
            SetCanvasOpacity(tenResultView.GameObject, showDuplicateConversion ? 0f : 1f);
            SetCanvasOpacity(singleResultView.GameObject, 1f);
            if (single || showDuplicateConversion)
            {
                DrawRewardRecord reward = showDuplicateConversion
                    ? duplicateConversion
                    : result.Rewards.FirstOrDefault();
                if (showDuplicateConversion)
                {
                    RenderDuplicateConversion(reward);
                }
                else if (resultText != null)
                    resultText.text = reward == null ? "招募成功" : RewardName(reward);
                if (!showDuplicateConversion)
                {
                    RenderSingleRewardVisual(reward);
                    RenderResultHeroMetadata(reward);
                }
                if (single) RenderSingleResultControls();
                PlayResultAnimation(singleResultAnimator, "DrawSingleResult", showDuplicateConversion ? 1f : 0f);
                singleResultAnimationPlaying = !showDuplicateConversion;
                if (showDuplicateConversion) RenderDuplicateConversion(reward);
                if (showDuplicateConversion) singleResultView.GameObject.transform.SetAsLastSibling();
            }
            if (!single)
            {
                RenderTenResult(result);
                tenResultAnimationPlaying = PlayResultAnimation(tenResultAnimator, "DrawTenResult", 0f);
                tenResultDeadline = Time.unscaledTime + Mathf.Max(2f, tenResultAnimator.GetCurrentAnimatorStateInfo(0).length + .25f);
            }
        }

        public void Dispose()
        {
            store.Changed -= Render;
            currencies.Changed -= RenderPools;
            bag.Changed -= RenderPools;
            singleResultAnimationPlaying = false;
            tenResultAnimationPlaying = false;
        }

        private void BindDrawButtons()
        {
            foreach (byte kind in new byte[] { 2 })
            {
                Transform popup = FindNamed(view.GameObject.transform, "Popup" + kind);
                if (popup == null) continue;
                byte captured = kind;
                Bind(FindNamed(popup, "Btn_Recruit_2"), () => draw(captured, 1));
                Bind(FindNamed(popup, "Btn_Recruit_1"), () => draw(captured, 2));
            }
        }

        private void BindResultControls(Transform root)
        {
            // The single-draw result exposes its skip target as an ImageView named
            // "Bg" rather than a Button. Bind() upgrades it to a Unity button so the
            // result can keep its tap-to-skip behavior.
            Bind(FindNamed(root, "Bg"), SkipResultAnimation);
            Bind(FindNamed(root, "bg"), SkipResultAnimation);
            Bind(FindNamed(root, "bg_0"), SkipResultAnimation);
            BindFirst(root, HideResult, "CloseBtn", "Btn_Close", "btn_Close", "ReturnBtn", "Background");
            BindFirst(root, ContinueLastPool, "Btn_Continue", "btn_Continue", "ContinueBtn");
            // Skill is intentionally a no-op interaction here: it dismisses the result only after the authoritative
            // result has already been rendered, matching Cocos's skip/confirm lifecycle without predicting rewards.
            BindFirst(root, HideResult, "Skill_1", "Btn_Skill");
        }

        private void ContinueLastPool()
        {
            DrawResultRecord result = store.LastResult;
            HideResult();
            if (result != null) requestDraw(result.Kind, result.DrawType);
        }

        private void RenderTenResult(DrawResultRecord result)
        {
            var all = result.Rewards.Take(10).ToArray();
            for (int index = 0; index < 10; index++)
            {
                DrawRewardRecord reward = index < all.Length ? all[index] : null;
                // The clip keys the slot roots (including Item_1.active). Toggle their contents independently.
                Transform item = FindNamed(tenResultView.GameObject.transform, "Item_" + (index + 1))?.Find("QualityFrame");
                Transform hero = FindNamed(tenResultView.GameObject.transform, "shenjiang_" + (index + 1))?.Find("QualityFrame");
                bool showHero = reward != null && reward.Type == 60002 && reward.TransformItemId == 0;
                if (item != null) item.gameObject.SetActive(reward != null && !showHero);
                if (hero != null) hero.gameObject.SetActive(showHero);
                if (reward == null) continue;
                Transform slot = showHero ? hero : item;
                if (slot == null) continue;
                Image icon = slot.Find("Image").GetComponent<Image>();
                Image frame = slot.GetComponent<Image>();
                if (showHero)
                {
                    if (!HeroCatalog.TryGet((int)reward.Id, out HeroDefinition definition))
                    {
                        slot.gameObject.SetActive(false);
                        continue;
                    }
                    ItemQualityVisual.ApplyFrame(frame, definition.Quality, resources);
                    icon.sprite = resources.LoadHeroPortrait(definition.Picture, out _);
                    SetNamedText(slot, "Name", ToVerticalText(definition.Name));
                    Image grade = slot.Find("bg_Level/Level")?.GetComponent<Image>();
                    string score = definition.Quality <= 4 ? "A" : definition.Quality == 5 ? "S"
                        : definition.Quality == 6 ? "SS" : definition.Quality == 7 ? "SSS" : "SSSS";
                    if (grade != null) grade.sprite = resources.LoadFirst("Art/Hero/quality_score_" + score);
                }
                else
                {
                    bool converted = reward.TransformItemId > 0;
                    int itemId = converted ? reward.TransformItemId : reward.Type;
                    uint amount = converted ? reward.TransformAmount : reward.Amount;
                    RewardRecord displayed = itemCatalog.DescribeServerReward(itemId, 0, amount);
                    ItemQualityVisual.ApplyFrame(frame, displayed.Quality, resources);
                    icon.sprite = ItemQualityVisual.LoadRewardIcon(resources, displayed);
                    SetNamedText(slot, "Name", ToVerticalText(displayed.Name));
                    SetNamedText(slot, "Num", "×" + amount);
                    SetNamedVisible(slot, "auto", converted);
                    SetNamedText(slot, "auto", converted ? "自动转化为碎片" : string.Empty);
                }
                icon.enabled = icon.sprite != null;
            }
            Transform continuation = FindNamed(tenResultView.GameObject.transform, "btn_Continue");
            SetTicketIcon(continuation, result.Kind);
            int ticketId = 1001;
            int requiredTickets = TicketCost(result.Kind) * 10;
            SetNamedText(continuation, "Value", $"{bag.GetTotalQuantityByItemId(ticketId)}/{requiredTickets}");
            Transform congratulations = FindNamed(tenResultView.GameObject.transform, "Congratulations");
            SetNamedVisible(congratulations, "shenhun", result.GuaranteedRewards.Count > 0);
            SetNamedText(congratulations, "shenhun", string.Join("，", result.GuaranteedRewards.Select(
                reward => $"额外获得{RewardName(reward)}×{reward.Amount}")));
        }

        private void RenderDuplicateConversion(DrawRewardRecord reward)
        {
            Transform root = singleResultView.GameObject.transform;
            Transform hero = root.Find("Layer/dancichoukaUI/shenjiang");
            Transform item = root.Find("Layer/dancichoukaUI/Item");
            if (hero != null) hero.gameObject.SetActive(false);
            if (item != null)
            {
                item.gameObject.SetActive(false);
                item.localScale = Vector3.one;
                Text itemName = item.Find("Name")?.GetComponent<Text>();
                if (itemName != null) itemName.text = RewardName(reward);
                Text auto = item.Find("auto")?.GetComponent<Text>();
                if (auto != null) auto.text = "自动转化为碎片";
                Text amount = item.Find("auto/Num")?.GetComponent<Text>();
                if (amount != null) amount.text = reward.TransformAmount.ToString();
                if (duplicateResultIcon == null)
                {
                    // LDCellUI creates its card directly in this native 94x94 Item slot.
                    // Fill that slot instead of anchoring inside the screen, so the imported
                    // Cocos coordinates stay authoritative.
                    duplicateResultIcon = CreateImage(item, "RuntimeDuplicateIcon", Vector2.zero, Vector2.one);
                    duplicateResultIcon.preserveAspect = true;
                    duplicateResultIcon.transform.SetAsFirstSibling();
                }
                bool placeholder;
                duplicateResultIcon.sprite = LoadConfiguredItemSprite(reward.TransformItemId, out placeholder);
                duplicateResultIcon.enabled = duplicateResultIcon.sprite != null;
            }
            if (duplicateOverlay != null)
            {
                duplicateOverlay.SetActive(true);
                duplicateOverlay.transform.SetAsLastSibling();
                bool placeholder;
                duplicateOverlayPortrait.sprite = LoadConfiguredItemSprite(reward.TransformItemId, out placeholder);
                duplicateOverlayPortrait.enabled = duplicateOverlayPortrait.sprite != null;
                duplicateOverlaySoulName.text = ToVerticalText(RewardName(reward));
                duplicateOverlayConversion.text = $"自动转化为碎片 {reward.TransformAmount}";
                bool hasHero = reward.Type == 60002
                    && HeroCatalog.TryGet((int)reward.Id, out _);
                HeroCatalog.TryGet((int)reward.Id, out HeroDefinition definition);
                duplicateOverlaySkillName.text = hasHero ? definition.SkillName : string.Empty;
                duplicateOverlaySkillName.gameObject.SetActive(hasHero);
                duplicateOverlayAmount.text = reward.TransformAmount.ToString();
                RewardRecord soul = itemCatalog.DescribeServerReward(reward.TransformItemId, 0, reward.TransformAmount);
                duplicateOverlayPortraitFrame.sprite = resources.LoadFirst(
                    $"Art/Hero/common_quality_{Mathf.Clamp(soul.Quality, 1, 7):00}");
                duplicateOverlaySkillIcon.gameObject.SetActive(hasHero);
                duplicateOverlaySkillIcon.sprite = hasHero
                    ? resources.LoadFirst($"Art/Hero/skill_{definition.SkillId}") : null;
            }
            // The single-result animation ends on this composition. Re-assert exact paths after
            // jumping to its final frame because it also changes visibility and scale.
            SetVisibleAtPath(root, "Layer/dancichoukaUI/Panel_1", true);
            SetVisibleAtPath(root, "Layer/dancichoukaUI/Congratulations", true);
            SetVisibleAtPath(root, "Layer/dancichoukaUI/Congratulations/shenhun", true);
            SetVisibleAtPath(root, "Layer/dancichoukaUI/Congratulations/Teaser", false);
            SetVisibleAtPath(root, "Layer/dancichoukaUI/Skill_1", true);
            SetGraphicVisibleAtPath(root, "Layer/dancichoukaUI/btn_Close", false);
            SetVisibleAtPath(root, "Layer/dancichoukaUI/btn_Continue", false);
            SetNamedText(root.Find("Layer/dancichoukaUI/Congratulations/shenhun"), "shenhun", RewardName(reward));
            if (reward.Type == 60002 && HeroCatalog.TryGet((int)reward.Id, out HeroDefinition originalHero))
                SetNamedText(root.Find("Layer/dancichoukaUI/Skill_1"), "Name", originalHero.SkillName);
        }

        private void SetOriginalResultGraphicsVisible(bool visible)
        {
            Transform root = singleResultView.GameObject.transform;
            foreach (Graphic graphic in root.GetComponentsInChildren<Graphic>(true))
            {
                if (duplicateOverlay != null && graphic.transform.IsChildOf(duplicateOverlay.transform)) continue;
                graphic.enabled = visible;
            }
            if (visible) return;
            // Keep only the original title and skill flourish. All reward/result content
            // is supplied by the conversion overlay from the authoritative /224 record.
            SetGraphicVisibleAtPath(root, "Layer/dancichoukaUI/Congratulations", true);
            SetGraphicVisibleAtPath(root, "Layer/dancichoukaUI/Congratulations/shenhun", false);
            SetGraphicVisibleAtPath(root, "Layer/dancichoukaUI/Skill_1", true);
        }

        private void CreateDuplicateOverlay()
        {
            duplicateOverlay = new GameObject("RuntimeDuplicateResultOverlay", typeof(RectTransform));
            RectTransform root = duplicateOverlay.GetComponent<RectTransform>();
            root.SetParent(singleResultView.GameObject.transform, false);
            root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one;
            root.offsetMin = root.offsetMax = Vector2.zero;
            duplicateOverlayBackdrop = CreateImage(root, "Backdrop", Vector2.zero, Vector2.one);
            Image sourceBackdrop = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/Bg").GetComponent<Image>();
            if (sourceBackdrop != null)
            {
                duplicateOverlayBackdrop.sprite = sourceBackdrop.sprite;
                duplicateOverlayBackdrop.type = sourceBackdrop.type;
                duplicateOverlayBackdrop.preserveAspect = sourceBackdrop.preserveAspect;
            }
            duplicateOverlayBackdrop.color = Color.white;
            duplicateOverlayTitle = CreateImage(root, "Title", new Vector2(.34f, .80f), new Vector2(.66f, .96f));
            Image sourceTitle = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/Congratulations/Image").GetComponent<Image>();
            if (sourceTitle != null)
            {
                duplicateOverlayTitle.sprite = sourceTitle.sprite;
                duplicateOverlayTitle.preserveAspect = true;
            }
            duplicateOverlayPlatform = CreateImage(root, "Platform", new Vector2(.27f, .06f), new Vector2(.73f, .43f));
            Image sourcePlatform = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/Panel_1/Taizi").GetComponent<Image>();
            if (sourcePlatform != null)
            {
                duplicateOverlayPlatform.sprite = sourcePlatform.sprite;
                duplicateOverlayPlatform.preserveAspect = true;
            }
            duplicateOverlayPortraitFrame = CreateImage(root, "PortraitFrame", new Vector2(.46f, .39f), new Vector2(.54f, .53f));
            duplicateOverlayPortraitFrame.preserveAspect = true;
            duplicateOverlayPortrait = CreateImage(root, "Portrait", new Vector2(.467f, .40f), new Vector2(.533f, .52f));
            duplicateOverlayPortrait.preserveAspect = true;
            duplicateOverlayAmount = CreateText(root, "Amount", new Vector2(.505f, .405f), new Vector2(.535f, .445f), 20, TextAnchor.LowerRight);
            duplicateOverlayAmount.color = new Color(1f, .88f, .18f, 1f);
            duplicateOverlaySoulName = CreateText(root, "SoulName", new Vector2(.16f, .30f), new Vector2(.25f, .73f), 38, TextAnchor.MiddleCenter);
            duplicateOverlaySoulName.color = new Color(1f, .92f, .2f, 1f);
            duplicateOverlaySkillIcon = CreateImage(root, "SkillIcon", new Vector2(.66f, .56f), new Vector2(.74f, .70f));
            Image sourceSkill = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/Skill_1/Icon").GetComponent<Image>();
            if (sourceSkill != null)
            {
                duplicateOverlaySkillIcon.sprite = sourceSkill.sprite;
                duplicateOverlaySkillIcon.preserveAspect = true;
            }
            duplicateOverlaySkillName = CreateText(root, "SkillName", new Vector2(.64f, .50f), new Vector2(.77f, .57f), 24, TextAnchor.MiddleCenter);
            duplicateOverlaySkillName.color = Color.white;
            duplicateOverlayConversion = CreateText(root, "Conversion", new Vector2(.33f, .055f), new Vector2(.67f, .105f), 24, TextAnchor.MiddleCenter);
            duplicateOverlayConversion.color = new Color(1f, .9f, .2f, 1f);
            Image closeImage = CreateImage(root, "Close", new Vector2(.44f, .105f), new Vector2(.56f, .18f));
            Image sourceClose = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/btn_Close").GetComponent<Image>();
            if (sourceClose != null)
            {
                closeImage.sprite = sourceClose.sprite;
                closeImage.type = sourceClose.type;
            }
            RectTransform close = closeImage.rectTransform;
            CreateText(close, "Label", Vector2.zero, Vector2.one, 26, TextAnchor.MiddleCenter).text = "关闭";
            Bind(close, HideResult);
            duplicateOverlay.SetActive(false);
        }

        private static string ToVerticalText(string value) => string.IsNullOrWhiteSpace(value) ? string.Empty : string.Join("\n", value.ToCharArray());

        private static bool PlayResultAnimation(Animator animator, string stateName, float normalizedTime)
        {
            if (animator == null || animator.runtimeAnimatorController == null) return false;
            animator.Play(stateName, 0, Mathf.Clamp01(normalizedTime));
            animator.Update(0f);
            return normalizedTime < 1f;
        }

        private static bool IsAnimationComplete(Animator animator)
        {
            return animator != null && animator.isActiveAndEnabled
                && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
        }

        private void HandleSingleResultAnimationCompleted()
        {
            if (duplicateOverlay?.activeSelf == true) return;
            DrawRewardRecord reward = store.LastResult?.Rewards.FirstOrDefault();
            StabilizeSingleResultLayout();
            // Reassert runtime-owned result visuals after the native clip's last frame.
            RenderResultHeroMetadata(reward);
            RenderSingleRewardVisual(reward);
            RenderSingleResultControls();
        }

        private void CreateTransformedResultVisual()
        {
            transformedResultVisual = new GameObject("RuntimeSingleTransformedReward", typeof(RectTransform));
            RectTransform root = transformedResultVisual.GetComponent<RectTransform>();
            // Keep the authoritative fragment card outside dancichoukaUI: that animated
            // subtree is controlled by the result Animator and its settled frame can
            // occlude runtime children. The normalized single-result root is stable.
            root.SetParent(singleResultView.GameObject.transform, false);
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;
            transformedResultFrame = CreateImage(root, "QualityFrame",
                new Vector2(.455f, .385f), new Vector2(.545f, .545f));
            transformedResultFrame.preserveAspect = true;
            transformedResultFrame.raycastTarget = false;
            transformedResultIcon = CreateImage(root, "FragmentIcon",
                new Vector2(.462f, .397f), new Vector2(.538f, .533f));
            transformedResultIcon.preserveAspect = true;
            transformedResultIcon.raycastTarget = false;
            transformedResultAmount = CreateText(root, "Amount",
                new Vector2(.505f, .397f), new Vector2(.538f, .435f), 22, TextAnchor.LowerRight);
            transformedResultAmount.color = new Color(1f, .90f, .18f, 1f);
            transformedResultVisual.SetActive(false);
        }

        private void RenderSingleRewardVisual(DrawRewardRecord reward)
        {
            Transform root = singleResultView.GameObject.transform;
            Transform hero = root.Find("Layer/dancichoukaUI/shenjiang");
            Transform item = root.Find("Layer/dancichoukaUI/Item");
            bool transformed = reward != null && reward.TransformItemId > 0;
            bool directItem = reward != null && reward.Type != 60002;
            if (hero != null) hero.gameObject.SetActive(reward != null && !transformed && reward.Type == 60002);
            if (item != null)
            {
                item.gameObject.SetActive(directItem);
                if (directItem)
                {
                    SetNamedText(item, "Name", RewardName(reward));
                    SetNamedText(item, "Num", reward.Amount.ToString());
                    SetNamedVisible(item, "auto", false);
                }
            }
            int displayItemId = transformed ? reward.TransformItemId : directItem ? reward.Type : 0;
            uint displayAmount = transformed ? reward.TransformAmount : directItem ? reward.Amount : 0;
            if (displayItemId > 0)
            {
                RewardRecord itemReward = itemCatalog.DescribeServerReward(displayItemId, 0, displayAmount);
                transformedResultVisual.SetActive(true);
                transformedResultVisual.transform.SetAsLastSibling();
                transformedResultIcon.sprite = LoadConfiguredItemSprite(displayItemId, out _);
                transformedResultIcon.enabled = transformedResultIcon.sprite != null;
                transformedResultFrame.sprite = resources.LoadFirst(
                    $"Art/Hero/common_quality_{Mathf.Clamp(itemReward.Quality, 1, 7):00}");
                transformedResultFrame.enabled = transformedResultFrame.sprite != null;
                transformedResultAmount.text = displayAmount.ToString();
            }
            else if (transformedResultVisual != null)
            {
                transformedResultVisual.SetActive(false);
            }
            RenderResultHeroModel(transformed ? null : reward);
        }

        private void StabilizeSingleResultLayout()
        {
            GameObject platformObject = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/Panel_1/Taizi");
            RectTransform platform = platformObject?.GetComponent<RectTransform>();
            if (platform != null)
            {
                platform.anchorMin = platform.anchorMax = new Vector2(.5f, .5f);
                platform.pivot = new Vector2(.5f, .5f);
                platform.anchoredPosition = new Vector2(0f, -205f);
                platform.sizeDelta = new Vector2(614f, 238f);
                platform.localScale = Vector3.one;
                platformObject.SetActive(true);
                Image image = platformObject.GetComponent<Image>();
                if (image != null)
                {
                    Color color = image.color;
                    color.a = 1f;
                    image.color = color;
                    image.enabled = true;
                }
                CanvasGroup group = platformObject.GetComponent<CanvasGroup>();
                if (group != null) group.alpha = 1f;
            }
        }

        private void RenderResultHeroMetadata(DrawRewardRecord reward)
        {
            GameObject skillObject = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/Skill_1");
            GameObject qualityObject = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/shenjiang/bg_Level/Level");
            Image qualityImage = qualityObject?.GetComponent<Image>();
            if (qualityImage != null) qualityImage.enabled = false;
            if (reward == null || reward.Type != 60002
                || !HeroCatalog.TryGet((int)reward.Id, out HeroDefinition definition))
            {
                skillObject.SetActive(false);
                if (resultQualityImage != null) resultQualityImage.enabled = false;
                return;
            }
            Transform qualityParent = singleResultView.GameObject.transform;
            if (qualityParent != null)
            {
                if (resultQualityImage == null)
                {
                    GameObject grade = new GameObject("RuntimeQualityGrade", typeof(RectTransform), typeof(Image));
                    RectTransform gradeRect = grade.GetComponent<RectTransform>();
                    gradeRect.SetParent(qualityParent, false);
                    gradeRect.anchorMin = new Vector2(.24f, .63f);
                    gradeRect.anchorMax = new Vector2(.34f, .82f);
                    gradeRect.offsetMin = gradeRect.offsetMax = Vector2.zero;
                    resultQualityImage = grade.GetComponent<Image>();
                    resultQualityImage.preserveAspect = true;
                }
                string score = definition.Quality <= 4 ? "A"
                    : definition.Quality == 5 ? "S"
                    : definition.Quality == 6 ? "SS"
                    : definition.Quality == 7 ? "SSS" : "SSSS";
                resultQualityImage.sprite = resources.LoadFirst("Art/Hero/quality_score_" + score);
                resultQualityImage.enabled = resultQualityImage.sprite != null;
            }
            if (skillObject != null)
            {
                skillObject.SetActive(true);
                SetNamedText(skillObject.transform, "Name", definition.SkillName);
                Image icon = skillObject.transform.Find("Icon")?.GetComponent<Image>();
                Sprite skillSprite = resources.LoadFirst($"Art/Hero/skill_{definition.SkillId}");
                if (icon != null && skillSprite != null)
                {
                    icon.sprite = skillSprite;
                    icon.preserveAspect = true;
                }
            }
        }

        private void RenderSingleResultControls()
        {
            DrawResultRecord result = store.LastResult;
            if (result == null) return;
            Transform button = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/btn_Continue").transform;
            if (button != null)
            {
                SetNamedVisible(button, "Text_2", false);
                SetNamedVisible(button, "free", false);
                Transform panel = button.Find("Panel_3");
                if (panel != null)
                {
                    panel.gameObject.SetActive(true);
                    Image icon = panel.Find("Icon")?.GetComponent<Image>();
                    if (icon != null)
                    {
                        icon.sprite = resources.LoadItemIcon(TicketPicture(result.Kind));
                        icon.preserveAspect = true;
                        icon.enabled = icon.sprite != null;
                    }
                    SetNamedText(panel, "Value",
                        $"{bag.GetTotalQuantityByItemId(1001)}/{TicketCost(result.Kind)}");
                    SetNamedText(panel, "Text", "继续召唤");
                    SetNamedVisible(panel, "Text", true);
                }
            }
            GameObject teaserObject = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/Congratulations/Teaser");
            Text teaser = teaserObject?.GetComponent<Text>();
            if (teaser != null)
            {
                teaserObject.SetActive(true);
                DrawPoolRecord pool = store.Pools.FirstOrDefault(value => value.Kind == result.Kind);
                teaser.text = pool == null ? string.Empty : GuaranteeText(pool);
            }
        }

        private void RenderPools()
        {
            lastPendingKind = store.PendingKind;
            foreach (DrawPoolRecord pool in store.Pools)
            {
                Transform popup = FindNamed(view.GameObject.transform, "Popup" + pool.Kind);
                if (popup == null) continue;
                uint cd = store.RemainingCooldown(pool.Kind, serverTime.UnixSeconds);
                Transform single = FindNamed(popup, "Btn_Recruit_2");
                Transform ten = FindNamed(popup, "Btn_Recruit_1");
                bool isFree = pool.FreeTimes > 0 && cd == 0;
                RenderPoolButton(pool, single, ten, isFree, cd);
                SetNamedText(popup, "Description1", GameLanguage.ById("TXT_006863", GiftSoul(pool.Kind), GameLanguage.Translate(SoulName)));
                SetNamedText(popup, "Description2", GuaranteeText(pool));
                string next = pool.Chapter < 2 ? "" : pool.Chapter < 5 ? "通关第5章开启心愿" : pool.Chapter < 15 ? "通关第15章解锁红将" :
                    pool.Chapter < 37 ? "通关第37章解锁金将" : pool.Chapter < 73 ? "通关第73章提升金将概率" : pool.Chapter < 100 ? "通关第100章提升金将概率" : "全部神将已开放";
                string quality = string.Join("  ", Enumerable.Range(4,4).Where(q => pool.Weight[q] > 0)
                    .Select(q => GameLanguage.Translate("紫橙红金"[q-4].ToString()) + (GameLanguage.Current == GameLanguage.English ? " " : "") + pool.Weight[q] + "%"));
                SetNamedText(popup, "RecruitRates", GameLanguage.ById("TXT_007412", quality, GameLanguage.Translate(next)).TrimEnd());
                if (previewFrame.activeSelf && previewPoolKind == 2 && pool.Chapter >= 5 &&
                    previewWishKey != string.Join(",", pool.Wish))
                    SelectPreviewPool(2);
            }
            RenderHeaderResources();
            if (statusText != null)
                statusText.text = store.Count == 0 ? "正在加载招募信息…" : string.Empty;
        }

        private void RenderPoolButton(DrawPoolRecord pool, Transform single, Transform ten, bool isFree, uint cooldown)
        {
            SetNamedText(ten, "Text", "招募x10");
            SetNamedVisible(ten, "Icon", true);
            SetTicketIcon(ten, pool.Kind);
            bool hasFreeTimes = pool.FreeTimes > 0;
            bool isInCooldown = hasFreeTimes && cooldown > 0;
            SetNamedText(single, "Text_1", "招募x1");
            SetNamedVisible(single, "Text_1", !hasFreeTimes);
            SetNamedVisible(single, "Text_2", hasFreeTimes && !isInCooldown);
            SetNamedVisible(single, "Text_3", isInCooldown);
            if (hasFreeTimes && !isInCooldown)
            {
                SetNamedText(single, "Num", $"{pool.FreeTimes}/{FreeLimit(pool.Kind)}");
            }
            else if (isInCooldown)
            {
                Transform countdown = FindNamed(single, "Text_3");
                SetNamedText(countdown, "Num", $"{cooldown / 60:00}:{cooldown % 60:00}");
            }
            SetNamedVisible(single, "Icon", !hasFreeTimes || isInCooldown);
            SetTicketIcon(single, pool.Kind);
            SetNamedVisible(single, "Prompt", store.CanFreeDraw(pool.Kind, serverTime.UnixSeconds));
            Button singleButton = single?.GetComponent<Button>();
            Button tenButton = ten?.GetComponent<Button>();
            if (singleButton != null) singleButton.interactable = store.PendingKind == 0;
            if (tenButton != null) tenButton.interactable = store.PendingKind == 0;
        }

        private void RenderHeaderResources()
        {
            Transform header = FindNamed(view.GameObject.transform, "GoldCheck");
            if (header == null) return;
            int[] itemIds = { 0, 1001 };
            for (int index = 1; index < itemIds.Length; index++)
            {
                Transform icon = FindNamed(header, "GoldIcon" + (index + 1));
                SetNamedText(icon, "Num", bag.GetTotalQuantityByItemId(itemIds[index]).ToString());
            }
            // HappyDrawUI's fourth header value is GetTongBao(), which is the
            // second monetary field of /1004 and therefore CurrencyIds.Premium.
            SetNamedText(FindNamed(header, "GoldIcon4"), "Num", currencies.Premium.ToString());
        }

        private void SetTicketIcon(Transform button, byte kind)
        {
            Transform node = FindNamed(button, "Icon");
            Image icon = node == null ? null : node.GetComponent<Image>();
            if (icon == null) return;
            bool placeholder;
            icon.sprite = resources.LoadItemIcon(TicketPicture(kind), out placeholder);
            icon.enabled = icon.sprite != null;
            icon.preserveAspect = true;
        }

        private static int TicketPicture(byte kind) => 3028;
        private static int FreeLimit(byte kind) => 1;
        private static int GiftSoul(byte kind) => 100;
        private string SoulName => itemCatalog.DescribeServerReward(CurrencyIds.Soul, 0, 1).Name;
        private static int TicketCost(byte kind) => 1;
        private static string GuaranteeText(DrawPoolRecord pool)
        {
            if (pool.Chapter < 2) return "通关第2章解锁橙将";
            return GameLanguage.Translate("保底") + "  " + string.Join("  ", Enumerable.Range(5, 3).Where(q => pool.Weight[q] > 0)
                .Select(q => GameLanguage.ById("TXT_000776", GameLanguage.Translate("紫橙红金"[q-4].ToString()), pool.Remaining[q])));
        }

        public bool CampaignResultReady => IsSingleResultVisible && !singleResultAnimationPlaying;
        public void CloseCampaignResult() => HideResult();
        public bool PreviewOpen => previewFrame && previewFrame.activeInHierarchy;
        public bool CampaignPreviewVisible => PreviewOpen && previewPoolKind == 1 && PreviewRenderedCount > 0;
        public GameObject FreeSingleButton => FindNamed(FindNamed(view.GameObject.transform, "Popup2"), "Btn_Recruit_2")?.gameObject;
        public GameObject CampaignClose => (FindNamed(view.GameObject.transform, "CloseBtn") ??
            FindNamed(view.GameObject.transform, "Btn_Close"))?.gameObject;
        public void OpenCampaignPreview(bool wish)
        {
            previewPoolKind = wish ? (byte)2 : (byte)1;
            ShowPreview();
        }

        private void HideResult()
        {
            singleResultAnimationPlaying = false;
            tenResultAnimationPlaying = false;
            singleResultView.GameObject.SetActive(false);
            tenResultView.GameObject.SetActive(false);
            store.ClearResult();
        }

        private void SkipResultAnimation()
        {
            if (singleResultAnimationPlaying)
            {
                PlayResultAnimation(singleResultAnimator, "DrawSingleResult", 1f);
                singleResultAnimationPlaying = false;
                HandleSingleResultAnimationCompleted();
            }
            if (tenResultAnimationPlaying)
            {
                PlayResultAnimation(tenResultAnimator, "DrawTenResult", 1f);
                tenResultAnimationPlaying = false;
            }
        }

        private void SetMainDrawContentVisible(bool visible)
        {
            Transform root = view.GameObject.transform;
            foreach (string path in new[]
            {
                "Layer/GoldCheck", "Layer/Popup2",
                "Layer/Shop", "Layer/RewardPreview", "Layer/Title"
            })
                SetVisibleAtPath(root, path, visible);
        }

        private static GameObject CreateFurnaceEffect(Transform parent)
        {
            var effect = new GameObject("RuntimeDrawFurnace", typeof(RectTransform));
            RectTransform rect = effect.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(420f, 420f);
            rect.anchoredPosition = new Vector2(-25f, -65f);
            RuntimeAnimatorController controller = ProjectX.UI.UnityAssetReference.LoadAsset<RuntimeAnimatorController>(
                "Animations/Draw/FurnaceDraw");
            if (controller == null)
            {
                UnityEngine.Object.Destroy(effect);
                return null;
            }
            var spriteObject = new GameObject("FurnaceSprite", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            RectTransform spriteRect = spriteObject.GetComponent<RectTransform>();
            spriteRect.SetParent(effect.transform, false);
            spriteRect.anchorMin = spriteRect.anchorMax = new Vector2(0.5f, 0.5f);
            spriteRect.sizeDelta = new Vector2(352f, 378f);
            spriteRect.anchoredPosition = new Vector2(0f, 20f);
            Image image = spriteObject.GetComponent<Image>();
            image.raycastTarget = false;
            image.preserveAspect = true;
            Animator animator = effect.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            // Construction can happen while the Draw page is hidden.
            AnimationClip firstClip = controller.animationClips.FirstOrDefault(clip => clip != null
                && clip.name == "FurnaceDraw");
            if (firstClip != null) firstClip.SampleAnimation(effect, 0f);
            effect.SetActive(false);
            return effect;
        }

        private static string KindName(byte kind) => "封神台";
        private Sprite LoadConfiguredItemSprite(int itemId, out bool usedPlaceholder)
        {
            RewardRecord item = itemCatalog.DescribeServerReward(itemId, 0, 1);
            if (item.Picture > 0)
                return resources.LoadItemIcon(item.Picture, out usedPlaceholder);
            usedPlaceholder = true;
            return null;
        }

        private string RewardName(DrawRewardRecord reward)
        {
            if (reward.TransformItemId > 0)
                return itemCatalog.DescribeServerReward(reward.TransformItemId, 0, reward.TransformAmount).Name;
            if (reward.Type == 60002 && HeroCatalog.TryGet((int)reward.Id, out HeroDefinition hero)
                && !string.IsNullOrEmpty(hero.Name))
                return hero.Name;
            if (reward.Type > 0 && reward.Type < 60000)
                return itemCatalog.DescribeServerReward(reward.Type, 0, reward.Amount).Name;
            if (!string.IsNullOrEmpty(reward.Name)) return reward.Name;
            if (reward.Type == 60002) return reward.TransformItemId == 0 ? $"神将#{reward.Id}" : $"神将碎片#{reward.TransformItemId}";
            if (reward.Type == CurrencyIds.Soul) return SoulName;
            return reward.Id == 0 ? $"奖励#{reward.Type}" : $"奖励#{reward.Type}/{reward.Id}";
        }

        private static void Reparent(UnityUiView child, Transform parent) => child.GameObject.transform.SetParent(parent, false);
        private static void Normalize(GameObject value)
        {
            RectTransform rect = value.GetComponent<RectTransform>();
            if (rect == null) return;
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void Bind(Transform target, Action action)
        {
            if (target == null) return;
            Button button = target.GetComponent<Button>() ?? target.gameObject.AddComponent<Button>();
            button.interactable = true;
            button.targetGraphic = target.GetComponent<Graphic>() ?? target.GetComponentInChildren<Graphic>(true);
            if (button.targetGraphic != null) button.targetGraphic.raycastTarget = true;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => action());
        }

        private void RenderResultHeroModel(DrawRewardRecord reward)
        {
            HeroDefinition definition = default;
            bool loaded = reward != null && reward.Type == 60002
                && HeroCatalog.TryGet((int)reward.Id, out definition);
            if (loaded)
            {
                Transform host = DrawNodeIds.Get(singleResultView, "Layer/dancichoukaUI/shenjiang/Node").transform;
                if (host != null)
                {
                    GameObject modelObject = resultModel != null ? resultModel.gameObject
                        : new GameObject("RuntimeDrawResultModel", typeof(RectTransform));
                    RectTransform rect = modelObject.GetComponent<RectTransform>();
                    rect.SetParent(host, false);
                    rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                    rect.anchoredPosition = Vector2.zero;
                    rect.sizeDelta = Vector2.zero;
                    resultModel = modelObject.GetComponent<UnityNativeHeroPreviewAnimation>()
                        ?? modelObject.AddComponent<UnityNativeHeroPreviewAnimation>();
                    loaded = resultModel.LoadStand(definition.Picture);
                    modelObject.SetActive(loaded);
                }
            }
            if (!loaded && resultModel != null) resultModel.gameObject.SetActive(false);
        }

        private void ShowPreview()
        {
            previewFrame.SetActive(true);
            previewView.GameObject.SetActive(true);
            previewFrame.transform.SetAsLastSibling();
            previewView.GameObject.transform.SetAsLastSibling();
            SetNamedText(previewFrame.transform, "TitleName", "神将预览");
            RenderPreviewHeader(previewFrame.transform);
            ConfigurePreviewTabs();
            SetNamedText(previewView.GameObject.transform, "Text", "奖励预览");
            SelectPreviewPool(previewPoolKind == 0 ? (byte)1 : previewPoolKind);
        }

        private void RenderPreviewHeader(Transform frame)
        {
            Transform header = FindNamed(frame, "GoldCheck");
            if (header == null) return;
            SetNamedVisible(header, "GoldIcon1", false);
            SetNamedText(FindNamed(header, "GoldIcon3"), "Num", FormatCompact(currencies.Gold));
            SetNamedText(FindNamed(header, "GoldIcon4"), "Num", currencies.Premium.ToString());
        }

        private void ConfigurePreviewTabs()
        {
            Transform button = previewTabTemplate
                ?? FindNamed(previewFrame.transform, "Button1")
                ?? FindNamed(previewFrame.transform, "RuntimeDrawPreviewTab1");
            if (button == null) return;
            Transform parent = button.parent;
            for (int index = parent.childCount - 1; index >= 0; index--)
            {
                Transform child = parent.GetChild(index);
                if (child != button && child.name.StartsWith("RuntimeDrawPreviewTab", StringComparison.Ordinal))
                    UnityEngine.Object.Destroy(child.gameObject);
            }
            string[] labels = { "神将\n预览", "招募\n心愿" };
            RectTransform sourceRect = button.GetComponent<RectTransform>();
            Vector2 sourcePosition = sourceRect == null ? Vector2.zero : sourceRect.anchoredPosition;
            float spacing = sourceRect == null ? 100f : sourceRect.sizeDelta.y;
            for (byte kind = 1; kind <= 2; kind++)
            {
                Transform tab = kind == 1 ? button
                    : UnityEngine.Object.Instantiate(button.gameObject, parent).transform;
                tab.name = kind == 1 ? "Button1" : "RuntimeDrawPreviewTab" + kind;
                RectTransform rect = tab.GetComponent<RectTransform>();
                if (rect != null)
                    rect.anchoredPosition = sourcePosition + new Vector2(0f, -(kind - 1) * spacing);
                SetNamedText(tab, "BtnName", labels[kind - 1]);
                SetNamedText(tab.Find("ChooseBg"), "BtnName", labels[kind - 1]);
                Transform prompt = tab.Find("Prompt");
                if (prompt != null) prompt.gameObject.SetActive(false);
                byte captured = kind;
                BindPreviewTab(tab, () => SelectPreviewPool(captured));
                tab.gameObject.SetActive(true);
            }
        }

        private static void BindPreviewTab(Transform tab, Action action)
        {
            Transform existing = tab.Find("RuntimePreviewTabRaycast");
            Image hitTarget;
            if (existing == null)
            {
                hitTarget = CreateImage(tab, "RuntimePreviewTabRaycast", Vector2.zero, Vector2.one);
                hitTarget.color = new Color(1f, 1f, 1f, .001f);
            }
            else
            {
                hitTarget = existing.GetComponent<Image>();
            }
            hitTarget.enabled = true;
            hitTarget.raycastTarget = true;
            hitTarget.transform.SetAsLastSibling();
            Button button = tab.GetComponent<Button>() ?? tab.gameObject.AddComponent<Button>();
            button.interactable = true;
            button.targetGraphic = hitTarget;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => action());
        }

        private void HidePreview()
        {
            HidePreviewHeroDetail();
            previewView.GameObject.SetActive(false);
            previewFrame.SetActive(false);
        }

        private void CreatePreviewUi()
        {
            Transform parent = previewView.GameObject.transform;
            // The imported reward page sits above the shared first-class frame. Its
            // decorative full-screen graphics must not intercept the visible frame
            // tabs; re-enable raycasts only on the real list viewport and cards.
            foreach (Graphic graphic in previewView.GameObject.GetComponentsInChildren<Graphic>(true))
                graphic.raycastTarget = false;
            RectTransform tabs = CreatePanel(parent, "FirstClassBg", new Vector2(0.20f, 0.81f), new Vector2(0.80f, 0.90f), new Color(0.05f, 0.10f, 0.22f, 0.72f));
            string[] labels = { "神将预览", "招募心愿" };
            for (byte kind = 1; kind <= 2; kind++)
            {
                byte captured = kind;
                RectTransform tab = CreatePanel(tabs, "Tab" + kind, new Vector2((kind - 1) / 3f, 0f), new Vector2(kind / 3f, 1f), new Color(0.16f, 0.31f, 0.56f, 0.96f));
                CreateText(tab, "Label", Vector2.zero, Vector2.one, 22, TextAnchor.MiddleCenter).text = labels[kind - 1];
                Bind(tab, () => SelectPreviewPool(captured));
            }
            RectTransform close = CreatePanel(parent, "RuntimePreviewClose", new Vector2(0.76f, 0.90f), new Vector2(0.80f, 0.95f), new Color(0.55f, 0.16f, 0.20f, 0.96f));
            CreateText(close, "Label", Vector2.zero, Vector2.one, 18, TextAnchor.MiddleCenter).text = "关闭";
            Bind(close, HidePreview);
            var viewportGo = new GameObject("PreviewViewport", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
            RectTransform viewport = viewportGo.GetComponent<RectTransform>();
            viewport.SetParent(parent, false);
            viewport.anchorMin = new Vector2(0.20f, 0.14f); viewport.anchorMax = new Vector2(0.80f, 0.79f);
            viewport.offsetMin = viewport.offsetMax = Vector2.zero;
            viewportGo.GetComponent<Image>().color = new Color(0.02f, 0.05f, 0.12f, 0.70f);
            var contentGo = new GameObject("IllustrationsList", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            previewContent = contentGo.GetComponent<RectTransform>();
            previewContent.SetParent(viewport, false);
            previewContent.anchorMin = new Vector2(0f, 1f); previewContent.anchorMax = new Vector2(1f, 1f);
            previewContent.pivot = new Vector2(0.5f, 1f); previewContent.anchoredPosition = Vector2.zero;
            VerticalLayoutGroup layout = contentGo.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(12, 12, 8, 8); layout.spacing = 6; layout.childControlWidth = true; layout.childForceExpandWidth = true;
            contentGo.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            previewScroll = viewportGo.AddComponent<ScrollRect>();
            previewScroll.viewport = viewport; previewScroll.content = previewContent;
            previewScroll.horizontal = false; previewScroll.vertical = true; previewScroll.movementType = ScrollRect.MovementType.Clamped;
            // Keep the deterministic automation targets, but render the visible reward
            // grid from the imported Cocos card template below instead of diagnostic rows.
            tabs.GetComponent<Image>().color = Color.clear;
            close.GetComponent<Image>().color = Color.clear;
            viewportGo.GetComponent<Image>().color = Color.clear;
            foreach (Image image in tabs.GetComponentsInChildren<Image>(true)) image.color = Color.clear;
            foreach (Text text in tabs.GetComponentsInChildren<Text>(true)) text.color = Color.clear;
            foreach (Text text in close.GetComponentsInChildren<Text>(true)) text.color = Color.clear;
            tabs.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
            close.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
            viewportGo.AddComponent<CanvasGroup>().blocksRaycasts = false;
            GameObject nativeList = DrawNodeIds.Get(previewView, "Layer/Panel/IllustrationsBg/IllustrationsList");
            previewNativeList = nativeList != null ? nativeList.transform : null;
            GameObject nativeTemplate = DrawNodeIds.Get(previewView, "Layer/Panel/IllustrationsBg/Image1");
            Transform template = nativeTemplate != null ? nativeTemplate.transform : null;
            if (previewNativeList != null && template != null)
            {
                previewNativeTemplate = template.gameObject;
                previewNativeTemplate.SetActive(false);
                ConfigureNativePreviewScroll();
            }
        }

        private void ConfigureNativePreviewScroll()
        {
            RectTransform viewport = previewNativeList as RectTransform;
            if (viewport == null) return;
            if (previewNativeList.GetComponent<RectMask2D>() == null)
                previewNativeList.gameObject.AddComponent<RectMask2D>();
            Graphic viewportGraphic = previewNativeList.GetComponent<Graphic>();
            if (viewportGraphic == null) viewportGraphic = previewNativeList.gameObject.AddComponent<Image>();
            if (viewportGraphic is Image hitArea && hitArea.sprite == null)
                hitArea.color = Color.clear;
            viewportGraphic.raycastTarget = true;
            previewNativeScroll = previewNativeList.GetComponent<ScrollRect>()
                ?? previewNativeList.gameObject.AddComponent<ScrollRect>();
            previewNativeScroll.viewport = viewport;
            previewNativeScroll.horizontal = false;
            previewNativeScroll.vertical = true;
            previewNativeScroll.movementType = ScrollRect.MovementType.Clamped;
            previewNativeScroll.scrollSensitivity = 32f;
            Transform existing = previewNativeList.Find("RuntimeNativePreviewContent");
            if (existing == null)
            {
                var contentObject = new GameObject("RuntimeNativePreviewContent", typeof(RectTransform));
                existing = contentObject.transform;
                existing.SetParent(previewNativeList, false);
            }
            previewNativeContent = existing as RectTransform;
            previewNativeContent.anchorMin = new Vector2(0f, 1f);
            previewNativeContent.anchorMax = new Vector2(1f, 1f);
            previewNativeContent.pivot = new Vector2(.5f, 1f);
            previewNativeContent.anchoredPosition = Vector2.zero;
            previewNativeContent.sizeDelta = new Vector2(0f, viewport.rect.height);
            previewNativeScroll.content = previewNativeContent;
        }

        private void PreviewChoice(int id)
        {
            var pool = store.Pools.FirstOrDefault();
            if (previewPoolKind != 2) { ShowPreviewHeroDetail(id); return; }
            if (pool == null || pool.Chapter < 5) { SetNamedText(previewFrame.transform, "TitleName", "第5章后可许愿"); return; }
            draw(4, checked((byte)id));
        }

        private void SelectPreviewPool(byte kind)
        {
            previewPoolKind = kind;
            UpdatePreviewTabSelection(kind);
            if (previewContent == null) return;
            foreach (Transform child in previewContent) UnityEngine.Object.Destroy(child.gameObject);
            var pool = store.Pools.FirstOrDefault();
            if (pool == null) return;
            previewWishKey = string.Join(",", pool.Wish);
            SetNamedText(previewFrame.transform, "TitleName", kind == 1 ? "可招募神将" :
                pool.Chapter < 5 ? "第5章后可许愿" : "点击选择心愿");
            IEnumerable<int> heroIds = HeroCatalog.GetDrawPreviewHeroes(2)
                .Where(id => HeroCatalog.TryGet(id, out var h) && h.Quality >= 4 && h.Quality <= 7 && pool.Weight[h.Quality] > 0)
                .OrderByDescending(id => { HeroCatalog.TryGet(id, out HeroDefinition definition); return definition.Quality; });
            foreach (int heroId in heroIds)
            {
                HeroCatalog.TryGet(heroId, out HeroDefinition definition);
                RectTransform row = CreatePanel(previewContent, "Hero_" + heroId, Vector2.zero, Vector2.one, Color.clear);
                row.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;
                Image portrait = CreateImage(row, "Portrait", new Vector2(0.02f, 0.08f), new Vector2(0.10f, 0.92f));
                portrait.enabled = false;
                string title = $"神将 {heroId}    品质 {definition.Quality}";
                if (!string.IsNullOrWhiteSpace(definition.Feature)) title += $"    {definition.Feature}";
                Text rowText = CreateText(row, "Name", new Vector2(0.12f, 0f), new Vector2(0.98f, 1f), 21, TextAnchor.MiddleLeft);
                rowText.text = title; rowText.color = Color.clear;
                int captured = heroId;
                Bind(row, () => PreviewChoice(captured));
            }
            RenderNativePreview(heroIds.ToArray());
            if (previewScroll != null) previewScroll.verticalNormalizedPosition = 1f;
        }

        private void UpdatePreviewTabSelection(byte selectedKind)
        {
            for (byte kind = 1; kind <= 2; kind++)
            {
                Transform tab = FindNamed(previewFrame.transform,
                    kind == 1 ? "Button1" : "RuntimeDrawPreviewTab" + kind);
                if (tab == null) continue;
                Transform selected = tab.Find("ChooseBg");
                if (selected != null) selected.gameObject.SetActive(kind == selectedKind);
                Text normal = tab.Find("BtnName")?.GetComponent<Text>();
                if (normal != null) normal.gameObject.SetActive(kind != selectedKind);
            }
        }

        private void RenderNativePreview(int[] heroIds)
        {
            if (previewNativeContent == null || previewNativeTemplate == null) return;
            // Image1 is the imported Cocos card-row template.  It remains an
            // inactive child of the native list and must survive refreshes.
            foreach (Transform child in previewNativeContent)
                UnityEngine.Object.Destroy(child.gameObject);
            const int cardsPerLine = 8;
            const float rowHeight = 180f;
            int rowIndex = 0;
            foreach (IGrouping<int, int> qualityGroup in heroIds.GroupBy(id =>
            {
                HeroCatalog.TryGet(id, out HeroDefinition definition);
                return definition.Quality;
            }).OrderByDescending(group => group.Key))
            {
                int[] ids = qualityGroup.ToArray();
                for (int start = 0; start < ids.Length; start += cardsPerLine)
                {
                    GameObject row = UnityEngine.Object.Instantiate(previewNativeTemplate, previewNativeContent);
                    row.name = "NativePreviewQuality" + qualityGroup.Key + "_" + rowIndex;
                    // Empty nested scroll views otherwise consume wheel and drag events on the cards.
                    foreach (ScrollRect nested in row.GetComponentsInChildren<ScrollRect>(true))
                        if (nested.content == null) nested.enabled = false;
                    row.SetActive(true);
                    RectTransform rect = row.GetComponent<RectTransform>();
                    if (rect != null)
                    {
                        // Cocos Image1 is a sibling of its ListView and starts at
                        // a scroll-content Y coordinate.  Once cloned beneath the
                        // Unity viewport, place its top at the viewport top.
                        rect.anchorMin = new Vector2(0f, 1f);
                        rect.anchorMax = new Vector2(1f, 1f);
                        rect.pivot = new Vector2(.5f, 1f);
                        rect.anchoredPosition = new Vector2(0f, -rowIndex * rowHeight);
                        // Under horizontal stretch, x sizeDelta must be zero. Keeping
                        // Image1's imported -960 width turns into Left/Right=-480 and
                        // moves all visible hero cards outside the ScrollRect viewport.
                        rect.sizeDelta = new Vector2(0f, rowHeight);
                    }
                    Transform title = row.transform.Find("TitleBg/Text");
                    if (title != null) SetNamedText(title.parent, "Text", QualityTitle(qualityGroup.Key));
                    for (int slot = 1; slot <= cardsPerLine; slot++)
                    {
                        Transform card = row.transform.Find("IconList/IconBg_" + slot);
                        int heroOffset = start + slot - 1;
                        bool visible = card != null && heroOffset < ids.Length;
                        if (card == null) continue;
                        card.gameObject.SetActive(visible);
                        if (!visible) continue;
                        int heroId = ids[heroOffset];
                        HeroCatalog.TryGet(heroId, out HeroDefinition definition);
                        Image icon = card.Find("Bg/Icon")?.GetComponent<Image>();
                        if (icon != null)
                        {
                            icon.sprite = resources.LoadHeroPortrait(definition.Picture);
                            icon.enabled = icon.sprite != null;
                            icon.preserveAspect = true;
                        }
                        Image frame = card.Find("Bg")?.GetComponent<Image>();
                        if (frame != null)
                            frame.sprite = resources.LoadFirst($"Art/Hero/common_quality_{Mathf.Clamp(definition.Quality, 1, 7):00}");
                        var pool = store.Pools.FirstOrDefault();
                        bool wanted = pool != null && pool.Wish[definition.Quality] == heroId;
                        SetNamedText(card, "Name", (wanted ? "★" : "") + definition.Name);
                        Text name = card.Find("Bg/Name")?.GetComponent<Text>();
                        if (name != null) name.color = QualityColor(definition.Quality);
                        int captured = heroId;
                        Bind(card, () => PreviewChoice(captured));
                    }
                    rowIndex++;
                }
            }
            float viewportHeight = (previewNativeList as RectTransform)?.rect.height ?? 530f;
            previewNativeContent.sizeDelta = new Vector2(0f, Mathf.Max(viewportHeight, rowIndex * rowHeight));
            if (previewNativeScroll != null) previewNativeScroll.verticalNormalizedPosition = 1f;
        }

        private static string QualityTitle(int quality)
            => quality >= 7 ? "金色神将" : quality == 6 ? "红色神将"
                : quality == 5 ? "橙色神将" : quality == 4 ? "紫色神将" : "蓝色神将";

        private static Color QualityColor(int quality)
            => quality >= 7 ? new Color(1f, .75f, .18f)
                : quality == 6 ? new Color(.95f, .2f, .2f)
                : quality == 5 ? new Color(1f, .55f, .05f)
                : quality == 4 ? new Color(.67f, .18f, .91f)
                : new Color(.25f, .55f, 1f);

        private static string FormatCompact(long value)
        {
            ulong amount = unchecked((ulong)Math.Max(0, value));
            if (amount < 10000) return amount.ToString();
            if (amount < 100000000) return $"{amount / 10000d:0.#}万";
            return $"{amount / 100000000d:0.#}亿";
        }

        private void ShowPreviewHeroDetail(int heroId)
        {
            if (!HeroCatalog.TryGet(heroId, out HeroDefinition definition)) return;
            heroPreviewFrame.SetActive(true);
            heroPreviewView.GameObject.SetActive(true);
            heroPreviewFrame.transform.SetAsLastSibling();
            heroPreviewView.GameObject.transform.SetAsLastSibling();
            SetNamedText(heroPreviewFrame.transform, "TitleName", "信息");
            RenderPreviewHeader(heroPreviewFrame.transform);
            SetHeroPreviewText("Layer/Panel/Panel_left/Name", definition.Name);
            Text heroName = DrawNodeIds.Get(heroPreviewView, "Layer/Panel/Panel_left/Name").GetComponent<Text>();
            if (heroName != null) heroName.color = QualityColor(definition.Quality);
            GameObject powerPanel = DrawNodeIds.Get(heroPreviewView, "Layer/Panel/Panel_left/RolePowerBase");
            if (powerPanel != null) powerPanel.SetActive(false);
            const string runtimeInfoPath = "Layer/Panel/shenjiangInfoUI/Info/ScrollView_1/RuntimeContent";
            SetHeroPreviewText(runtimeInfoPath + "/Info/dingwei/Value", definition.Feature);
            string[] attributeNames = { "攻击:", "生命:", "物防:", "法防:",
                "攻击成长:", "生命成长:", "物防成长:", "法防成长:" };
            int[] attributes = { definition.Attack, definition.Health, definition.PhysicalDefense,
                definition.MagicDefense, definition.AttackGrowth, definition.HealthGrowth,
                definition.PhysicalDefenseGrowth, definition.MagicDefenseGrowth };
            for (int index = 0; index < attributes.Length; index++)
            {
                SetHeroPreviewText($"{runtimeInfoPath}/jichu/Attribute_{index + 1}",
                    attributeNames[index]);
                SetHeroPreviewText($"{runtimeInfoPath}/jichu/Attribute_{index + 1}/Value",
                    attributes[index].ToString());
            }
            string skillItemPath = runtimeInfoPath + "/Skill/Item";
            SetHeroPreviewText(skillItemPath + "/SkillName", definition.SkillName);
            Transform skillItem = FindHeroPreviewNode(skillItemPath)?.transform;
            Text skillTemplate = FindHeroPreviewNode(skillItemPath + "/SkillInfo")?.GetComponent<Text>();
            heroPreviewSkillDescription = EnsurePreviewRuntimeText(heroPreviewSkillDescription, skillItem,
                "RuntimeSkillDescription", new Vector2(.24f, .03f), new Vector2(.97f, .62f), skillTemplate, 19);
            if (heroPreviewSkillDescription != null)
                heroPreviewSkillDescription.text = HeroCatalog.ResolveSkillDescription(definition.SkillDescription, 1);

            string talentPath = runtimeInfoPath + "/jinjietianfu";
            Transform talentPanel = FindHeroPreviewNode(talentPath)?.transform;
            Text talentTemplate = FindHeroPreviewNode(talentPath + "/TalentInfo")?.GetComponent<Text>();
            Transform staleRuntimeText = talentPanel?.Find("RuntimeTalentDescription");
            if (staleRuntimeText != null) UnityEngine.Object.Destroy(staleRuntimeText.gameObject);
            heroPreviewTalentDescription = talentTemplate;
            if (heroPreviewTalentDescription != null)
            {
                IReadOnlyList<string> talents = HeroCultivationPresenter
                    .GetBreakTalentDescriptionsForPreview(heroId, definition);
                heroPreviewTalentDescription.text = string.Join("\n\n", talents.Select((value, index) =>
                    $"突破至{index + 1}开启\n{value}"));
                ResizeHeroPreviewTalentInfo();
            }
            int fragmentNeed = itemCatalog.GetSynthesisCost(definition.ItemId);
            int fragmentOwned = definition.ItemId > 0 ? bag.GetTotalQuantityByItemId(definition.ItemId) : 0;
            SetHeroPreviewText("Layer/Panel/Panel_left/suipian/Slider_Bg/Value", $"{fragmentOwned}/{fragmentNeed}");
            GameObject loadingObject = DrawNodeIds.Get(heroPreviewView, "Layer/Panel/Panel_left/suipian/Slider_Bg/LoadingBar");
            Slider loading = loadingObject?.GetComponent<Slider>();
            float fragmentProgress = fragmentNeed > 0 ? Mathf.Clamp01(fragmentOwned / (float)fragmentNeed) : 0f;
            if (loading != null) loading.value = fragmentProgress;
            Image loadingImage = loadingObject?.GetComponent<Image>();
            if (loadingImage != null) loadingImage.fillAmount = fragmentProgress;
            GameObject qualityObject = DrawNodeIds.Get(heroPreviewView, "Layer/Panel/Panel_left/bg_Quality/Value");
            Image quality = qualityObject?.GetComponent<Image>();
            if (quality != null)
            {
                string score = definition.Quality <= 4 ? "A" : definition.Quality == 5 ? "S"
                    : definition.Quality == 6 ? "SS" : definition.Quality == 7 ? "SSS" : "SSSS";
                quality.sprite = resources.LoadFirst("Art/Hero/quality_score_" + score);
                quality.enabled = quality.sprite != null;
            }
            GameObject skillIconObject = FindHeroPreviewNode(
                runtimeInfoPath + "/Skill/Item/Btn_Skill/Icon");
            Image skillIcon = skillIconObject?.GetComponent<Image>();
            if (skillIcon != null)
            {
                skillIcon.sprite = resources.LoadFirst($"Art/Hero/skill_{definition.SkillId}");
                skillIcon.enabled = skillIcon.sprite != null;
                skillIcon.preserveAspect = true;
            }
            RenderHeroPreviewModel(definition);
        }

        private void ConfigureHeroPreviewInfoScroll()
        {
            const string path = "Layer/Panel/shenjiangInfoUI/Info/ScrollView_1";
            GameObject scrollObject = DrawNodeIds.Get(heroPreviewView, path);
            RectTransform viewport = scrollObject?.transform as RectTransform;
            if (viewport == null) return;

            heroPreviewInfoScroll = scrollObject.GetComponent<ScrollRect>()
                ?? scrollObject.AddComponent<ScrollRect>();
            heroPreviewInfoScroll.viewport = viewport;
            heroPreviewInfoScroll.horizontal = false;
            heroPreviewInfoScroll.vertical = true;
            heroPreviewInfoScroll.movementType = ScrollRect.MovementType.Clamped;
            heroPreviewInfoScroll.scrollSensitivity = 30f;

            Image inputSurface = scrollObject.GetComponent<Image>() ?? scrollObject.AddComponent<Image>();
            inputSurface.sprite = null;
            inputSurface.color = Color.clear;
            inputSurface.raycastTarget = true;

            Transform existing = viewport.Find("RuntimeContent");
            if (existing != null)
            {
                heroPreviewInfoContent = existing as RectTransform;
            }
            else
            {
                GameObject contentObject = new GameObject("RuntimeContent", typeof(RectTransform));
                heroPreviewInfoContent = contentObject.GetComponent<RectTransform>();
                heroPreviewInfoContent.SetParent(viewport, false);
                heroPreviewInfoContent.anchorMin = new Vector2(0f, 1f);
                heroPreviewInfoContent.anchorMax = new Vector2(1f, 1f);
                heroPreviewInfoContent.pivot = new Vector2(.5f, 1f);
                heroPreviewInfoContent.anchoredPosition = Vector2.zero;
                heroPreviewInfoContent.sizeDelta = new Vector2(0f, viewport.rect.height);

                Transform[] sections = viewport.Cast<Transform>()
                    .Where(value => value != heroPreviewInfoContent)
                    .ToArray();
                foreach (Transform section in sections)
                {
                    RectTransform rect = section as RectTransform;
                    if (rect == null) continue;
                    Vector3 worldPosition = rect.position;
                    rect.SetParent(heroPreviewInfoContent, true);
                    rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1f);
                    rect.position = worldPosition;
                }
            }

            heroPreviewInfoScroll.content = heroPreviewInfoContent;
            RefreshHeroPreviewInfoContentHeight();
        }

        private void ResizeHeroPreviewTalentInfo()
        {
            if (heroPreviewTalentDescription == null) return;
            RectTransform rect = heroPreviewTalentDescription.rectTransform;
            heroPreviewTalentDescription.horizontalOverflow = HorizontalWrapMode.Wrap;
            heroPreviewTalentDescription.verticalOverflow = VerticalWrapMode.Overflow;
            heroPreviewTalentDescription.raycastTarget = false;
            Canvas.ForceUpdateCanvases();
            float preferredHeight = Mathf.Max(1f, heroPreviewTalentDescription.preferredHeight);
            if (preferredHeight > rect.rect.height)
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
            RefreshHeroPreviewInfoContentHeight();
        }

        private void RefreshHeroPreviewInfoContentHeight()
        {
            if (heroPreviewInfoScroll == null || heroPreviewInfoContent == null
                || heroPreviewInfoScroll.viewport == null) return;
            Canvas.ForceUpdateCanvases();
            float lowestPoint = 0f;
            Vector3[] corners = new Vector3[4];
            foreach (RectTransform child in heroPreviewInfoContent.GetComponentsInChildren<RectTransform>(true))
            {
                if (child == heroPreviewInfoContent) continue;
                child.GetWorldCorners(corners);
                for (int index = 0; index < corners.Length; index++)
                    lowestPoint = Mathf.Min(lowestPoint,
                        heroPreviewInfoContent.InverseTransformPoint(corners[index]).y);
            }
            float viewportHeight = heroPreviewInfoScroll.viewport.rect.height;
            float requiredHeight = Mathf.Max(viewportHeight, -lowestPoint + 16f);
            heroPreviewInfoContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, requiredHeight);
            heroPreviewInfoScroll.verticalNormalizedPosition = 1f;
        }

        private void RenderHeroPreviewModel(HeroDefinition definition)
        {
            GameObject hostObject = DrawNodeIds.Get(heroPreviewView, "Layer/Panel/Panel_left/Node_1/Node");
            Transform host = hostObject?.transform;
            if (host == null) return;
            if (heroPreviewModel == null)
            {
                var modelObject = new GameObject("RuntimeDrawHeroPreviewModel", typeof(RectTransform));
                RectTransform rect = modelObject.GetComponent<RectTransform>();
                rect.SetParent(host, false);
                rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = Vector2.zero;
                heroPreviewModel = modelObject.AddComponent<UnityNativeHeroPreviewAnimation>();
            }
            bool loaded = heroPreviewModel.LoadStand(definition.Picture);
            heroPreviewModel.gameObject.SetActive(loaded);
            if (heroPreviewFallback == null)
            {
                heroPreviewFallback = CreateImage(host, "RuntimeDrawHeroPreviewPortrait",
                    new Vector2(-1.5f, -1.5f), new Vector2(2.5f, 2.5f));
                heroPreviewFallback.preserveAspect = true;
            }
            heroPreviewFallback.sprite = loaded ? null
                : resources.LoadFirst($"Art/Portraits/Monsters/{definition.Picture}", $"Art/Portraits/Monsters/{definition.Picture}_tou");
            heroPreviewFallback.gameObject.SetActive(!loaded && heroPreviewFallback.sprite != null);
        }

        private void SetHeroPreviewText(string path, string value)
        {
            Text text = FindHeroPreviewNode(path)?.GetComponent<Text>();
            if (text != null) text.text = value ?? string.Empty;
        }

        private GameObject FindHeroPreviewNode(string path)
        {
            const string runtimePrefix = "Layer/Panel/shenjiangInfoUI/Info/ScrollView_1/RuntimeContent/";
            if (path.StartsWith(runtimePrefix, StringComparison.Ordinal))
                return heroPreviewInfoContent?.Find(path.Substring(runtimePrefix.Length))?.gameObject;
            return DrawNodeIds.Get(heroPreviewView, path);
        }

        private static Text EnsurePreviewRuntimeText(Text current, Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax, Text template, int fontSize)
        {
            if (parent == null) return null;
            Text text = current;
            if (text == null)
                text = CreateText(parent, name, anchorMin, anchorMax, fontSize, TextAnchor.UpperLeft);
            RectTransform rect = text.rectTransform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            if (template != null)
            {
                text.font = template.font;
                text.fontStyle = template.fontStyle;
                text.color = template.color;
            }
            text.fontSize = fontSize;
            text.alignment = TextAnchor.UpperLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.supportRichText = true;
            text.raycastTarget = false;
            text.gameObject.SetActive(true);
            text.transform.SetAsLastSibling();
            return text;
        }

        public void HidePreviewHeroDetail()
        {
            if (heroPreviewFrame != null) heroPreviewFrame.SetActive(false);
        }

        private static void BindFirst(Transform root, Action action, params string[] names)
        {
            foreach (string name in names)
            {
                Transform target = FindNamed(root, name);
                if (target == null) continue;
                Bind(target, action);
                return;
            }
        }

        private static Transform FindNamed(Transform root, string name)
        {
            if (root == null) return null;
            foreach (Transform value in root.GetComponentsInChildren<Transform>(true))
                if (value.name == name) return value;
            return null;
        }

        private static void SetNamedText(Transform root, string name, string value)
        {
            if (root == null) return;
            foreach (Text text in root.GetComponentsInChildren<Text>(true))
                if (text.gameObject.name == name) text.text = value ?? string.Empty;
        }

        private static void SetNamedVisible(Transform root, string name, bool visible)
        {
            Transform target = FindNamed(root, name);
            if (target != null) target.gameObject.SetActive(visible);
        }

        private static void SetVisibleAtPath(Transform root, string path, bool visible)
        {
            Transform target = root == null ? null : root.Find(path);
            if (target != null) target.gameObject.SetActive(visible);
        }

        private static void SetGraphicVisibleAtPath(Transform root, string path, bool visible)
        {
            Transform target = root == null ? null : root.Find(path);
            if (target == null) return;
            foreach (Graphic graphic in target.GetComponentsInChildren<Graphic>(true)) graphic.enabled = visible;
        }

        private static void SetCanvasOpacity(GameObject target, float alpha)
        {
            if (target == null) return;
            // UnityEngine.Object overloads == for destroyed components; do not use
            // ?? here, otherwise a stale imported CanvasGroup reference is selected.
            CanvasGroup group = target.GetComponent<CanvasGroup>();
            if (group == null) group = target.AddComponent<CanvasGroup>();
            group.alpha = alpha;
            group.interactable = alpha > 0f;
            group.blocksRaycasts = alpha > 0f;
            // Draw result prefabs contain nested, override-sorting Canvases;
            // CanvasGroup alone cannot hide those draw roots.
            foreach (Canvas canvas in target.GetComponentsInChildren<Canvas>(true))
                canvas.enabled = alpha > 0f;
            // Some imported prefabs are drawn through the shared bootstrap canvas.
            // Keep their Button components callable for the real continue path, while
            // disabling only their pixels during the single-result conversion overlay.
            foreach (Graphic graphic in target.GetComponentsInChildren<Graphic>(true))
                graphic.enabled = alpha > 0f;
        }

        private static Text CreateText(Transform parent, string name, Vector2 min, Vector2 max, int size, TextAnchor alignment)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(LocalizedLabel));
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size; text.alignment = alignment; text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static RectTransform CreatePanel(Transform parent, string name, Vector2 min, Vector2 max, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = color;
            return rect;
        }

        private static Image CreateImage(Transform parent, string name, Vector2 min, Vector2 max)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return go.GetComponent<Image>();
        }
    }
}
