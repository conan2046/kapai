using System;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectX.UI
{
    public sealed class YouLiPresenter : IDisposable
    {
        private readonly UnityUiView view;
        private readonly YouLiStore store;
        private readonly HeroStore heroes;
        private int playerLevel;
        private readonly IUiResourceProvider resources;
        private readonly List<GameObject> cards = new List<GameObject>();
        private readonly Transform template;
        private readonly RectTransform content;
        private readonly ScrollRect scroll;
        private readonly Action<byte> start;
        private readonly Action startAll;
        private readonly Action claim;
        private Button oneKeyStart;
        private Button oneKeyClaim;
        private GameObject closeControl;
        private readonly Transform redDotTemplate;
        private readonly Func<double> serverNow;

        public YouLiPresenter(UnityUiView view, YouLiStore store, HeroStore heroes, int playerLevel,
            IUiResourceProvider resources, Action<byte> start, Action startAll, Action claim,
            GameObject closeTemplate, Action close, Transform redDotTemplate = null, Func<double> serverNow = null)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            this.heroes = heroes ?? throw new ArgumentNullException(nameof(heroes));
            this.playerLevel = playerLevel;
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            this.start = start ?? throw new ArgumentNullException(nameof(start));
            this.startAll = startAll ?? throw new ArgumentNullException(nameof(startAll));
            this.claim = claim ?? throw new ArgumentNullException(nameof(claim));
            this.redDotTemplate = redDotTemplate;
            this.serverNow = serverNow ?? (() => DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            Normalize(view.GameObject.transform);
            InstallBackground(view.GameObject.transform);

            Transform root = Require(view.GameObject.transform, "youliUI");
            root.gameObject.SetActive(true);
            InstallTitle(root);
            // Local travel has no assistance quota or remote assistants.
            SetVisible(Find(root,"xiezhuBg"),false);
            foreach (string path in new[] { "Panel/Item", "Panel/List", "Panel/Button_L", "Panel/Button_R" })
                SetVisible(Find(root,path),false);
            InstallClose(closeTemplate, close);
            template = Require(root, "Item");
            template.gameObject.SetActive(false);
            Transform list = Require(root, "ListView");
            content = CreateContent(list, out scroll);

            oneKeyStart = Bind(Find(root, "Btn_youli"), startAll);
            oneKeyClaim = Bind(Find(root, "Btn_lingqu"), () => this.claim());
            store.Changed += Render;
            heroes.Changed += Render;
            Render();
        }

        public int RenderedCount { get; private set; }
        public int StartButtonCount { get; private set; }
        public bool OneKeyStartAvailable => oneKeyStart != null && oneKeyStart.interactable;
        public bool ClaimBindingReady => oneKeyClaim != null;
        public bool EmptyStateVisible => store.HasAuthoritativeResponse && store.ServerRecordCount == 0;

        public void Dispose()
        {
            store.Changed -= Render;
            heroes.Changed -= Render;
            if (closeControl != null) UnityEngine.Object.Destroy(closeControl);
        }

        private void Render()
        {
            foreach (GameObject card in cards)
                if (card != null) UnityEngine.Object.Destroy(card);
            cards.Clear();
            RenderedCount = 0;
            StartButtonCount = 0;

            foreach (YouLiRecord value in store.Items)
            {
                GameObject card = UnityEngine.Object.Instantiate(template.gameObject, content, false);
                card.name = $"Location_{value.Definition.Id}";
                card.SetActive(true);
                RectTransform rect = card.GetComponent<RectTransform>();
                rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = Vector2.zero;
                rect.localScale = Vector3.one;
                LayoutElement layoutElement = card.GetComponent<LayoutElement>() ?? card.AddComponent<LayoutElement>();
                float cardWidth = Mathf.Max(1f, rect.rect.width, rect.sizeDelta.x);
                layoutElement.minWidth = cardWidth;
                layoutElement.preferredWidth = cardWidth;
                YouLiHorizontalDragRelay relay = card.GetComponent<YouLiHorizontalDragRelay>()
                    ?? card.AddComponent<YouLiHorizontalDragRelay>();
                relay.Initialize(scroll);
                foreach (Graphic graphic in card.GetComponentsInChildren<Graphic>(true))
                {
                    if (!graphic.raycastTarget) continue;
                    YouLiHorizontalDragRelay graphicRelay = graphic.GetComponent<YouLiHorizontalDragRelay>()
                        ?? graphic.gameObject.AddComponent<YouLiHorizontalDragRelay>();
                    graphicRelay.Initialize(scroll);
                }

                Transform item = Find(card.transform, "Item");
                bool unlocked = playerLevel >= value.Definition.UnlockLevel;
                SetText(Find(item, "Namebg/Name"), value.Definition.Name);
                Image locationImage = Find(item, "Image")?.GetComponent<Image>();
                if (locationImage != null)
                {
                    locationImage.sprite = resources.LoadSprite($"Art/UI/YouLi/Locations/{value.Definition.Picture}");
                    locationImage.preserveAspect = false;
                    locationImage.color = Color.white;
                    RectTransform imageRect = locationImage.rectTransform;
                    RectTransform cardBackground = Find(item, "Bg/bg2") as RectTransform;
                    if (cardBackground != null)
                    {
                        imageRect.anchorMin = cardBackground.anchorMin;
                        imageRect.anchorMax = cardBackground.anchorMax;
                        imageRect.pivot = cardBackground.pivot;
                        imageRect.anchoredPosition = cardBackground.anchoredPosition;
                        imageRect.sizeDelta = cardBackground.sizeDelta;
                        imageRect.localScale = Vector3.one;
                    }
                }
                SetVisible(Find(item, "Lock"), !unlocked);
                SetText(Find(item, "Lock/Condition"), $"达到{CultivationDisplay.Name(value.Definition.UnlockLevel)}开启");
                SetVisible(Find(item, "Btn_youli"), unlocked && !value.IsActive);
                Button startButton = Bind(Find(item, "Btn_youli"), () => start(value.Definition.Id));
                if (startButton != null) startButton.interactable = unlocked && !value.IsActive;
                if (startButton != null) StartButtonCount++;
                SetVisible(Find(item, "Text_1"), unlocked && value.IsActive && value.EndTime > 0 && value.EndTime <= (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                SetVisible(Find(item, "Text_2"), unlocked && value.IsActive);
                SetVisible(Find(item, "TimeBg"), unlocked && value.IsActive);
                SetText(Find(item, "TimeBg/Time"), value.IsActive ? FormatRemaining(value.EndTime) : string.Empty);
                SetVisible(Find(item, "Bg/bg1"), !value.IsActive);
                SetVisible(Find(item, "Bg/bg2"), value.IsActive);

                cards.Add(card);
                RenderedCount++;
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            float requiredWidth = cards.Sum(card =>
            {
                RectTransform rect = card != null ? card.GetComponent<RectTransform>() : null;
                return rect != null ? Mathf.Max(1f, rect.rect.width, rect.sizeDelta.x) : 0f;
            }) + Mathf.Max(0, cards.Count - 1) * 8f + 8f;
            content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, requiredWidth);
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            if (oneKeyStart != null) oneKeyStart.interactable = store.Items.Any(value => playerLevel >= value.Definition.UnlockLevel && !value.IsActive);
            if (oneKeyClaim != null) oneKeyClaim.interactable = store.Items.Any(IsReady);
            RenderActiveHero();
            Tick(serverNow());
        }

        private bool IsReady(YouLiRecord value) => store.CanClaim(value, playerLevel, serverNow());
        public void Tick(double now, int currentPlayerLevel = -1)
        {
            if (currentPlayerLevel >= 0 && currentPlayerLevel != playerLevel)
            {
                playerLevel = currentPlayerLevel;
                Render();
                return;
            }
            foreach (GameObject card in cards)
            {
                if (card == null) continue;
                var value = store.Items.FirstOrDefault(x => card.name == $"Location_{x.Definition.Id}");
                if (value == null) continue;
                bool ready = store.CanClaim(value, playerLevel, now);
                RedDotVisual.Set(card.transform, ready, redDotTemplate);
                Transform item = Find(card.transform, "Item");
                SetVisible(Find(item, "Text_1"), ready);
                SetVisible(Find(item, "Text_2"), value.IsActive && !ready);
                SetVisible(Find(item, "TimeBg"), value.IsActive && !ready);
                SetText(Find(item, "TimeBg/Time"), value.IsActive
                    ? FormatRemaining(value.EndTime, now) : string.Empty);
            }
            bool any = store.Items.Any(x => store.CanClaim(x, playerLevel, now));
            if (oneKeyClaim != null)
            {
                oneKeyClaim.interactable = store.PendingLocationId == 0 && any;
                RedDotVisual.Set(oneKeyClaim.transform, any, redDotTemplate);
            }
        }
        private void RenderActiveHero()
        {
            Transform panel = Find(view.GameObject.transform, "youliUI/Panel");
            YouLiRecord active = store.Items.FirstOrDefault(item => item.IsActive);
            bool visible = active != null;
            SetVisible(panel, visible);
            if (!visible || panel == null) return;

            Transform head = Find(panel, "Head");
            Image icon = Find(head, "Icon")?.GetComponent<Image>();
            if (heroes.TryGet(active.HeroId, out HeroRecord hero))
            {
                SetText(Find(head, "Level"), hero.Level.ToString());
                SetText(Find(head, "Name"), hero.Name);
                if (icon != null && HeroCatalog.TryGet(hero.Id, out HeroDefinition definition))
                {
                    icon.sprite = resources.LoadHeroPortrait(definition.Picture);
                    icon.color = Color.white;
                    icon.preserveAspect = true;
                    icon.enabled = icon.sprite != null;
                }
            }
            else
            {
                SetText(Find(head, "Level"), string.Empty);
                SetText(Find(head, "Name"), string.Empty);
                if (icon != null) icon.enabled = false;
            }
        }

        private static RectTransform CreateContent(Transform list, out ScrollRect scroll)
        {
            scroll = list.GetComponent<ScrollRect>() ?? list.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = true;
            scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.inertia = true;
            scroll.enabled = true;
            if (list.GetComponent<RectMask2D>() == null) list.gameObject.AddComponent<RectMask2D>();
            Image viewportRaycast = list.GetComponent<Image>() ?? list.gameObject.AddComponent<Image>();
            viewportRaycast.color = Color.clear;
            viewportRaycast.raycastTarget = true;
            GameObject go = new GameObject("RuntimeYouLiLocations", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.SetParent(list, false);
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            HorizontalLayoutGroup layout = go.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.padding = new RectOffset(4, 4, 0, 0);
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            ContentSizeFitter fitter = go.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport = list.GetComponent<RectTransform>();
            scroll.content = rect;
            return rect;
        }

        private static string FormatRemaining(uint endTime, double now = 0)
        {
            long seconds = Math.Max(0, (long)(endTime - (now > 0 ? now : DateTimeOffset.UtcNow.ToUnixTimeSeconds())));
            return $"{seconds / 3600:00}:{seconds / 60 % 60:00}:{seconds % 60:00}";
        }

        private static void SetButtonEnabled(Transform target, bool enabled)
        {
            Button button = target?.GetComponent<Button>();
            if (button == null) return;
            button.onClick.RemoveAllListeners();
            button.interactable = enabled;
        }

        private static void InstallBackground(Transform root)
        {
            if (root.Find("RuntimeYouLiBackground") != null) return;
            Sprite sprite = ProjectX.Foundation.ResourceLoader.Load<Sprite>("Art/UI/YouLi/Background/bg_xuezhan");
            if (sprite == null)
            {
                Texture2D texture = ProjectX.Foundation.ResourceLoader.Load<Texture2D>("Art/UI/YouLi/Background/bg_xuezhan");
                if (texture != null) sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
            }
            if (sprite == null) return;
            GameObject go = new GameObject("RuntimeYouLiBackground", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.SetParent(root, false);
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
            Image image = go.GetComponent<Image>(); image.sprite = sprite; image.preserveAspect = false;
            rect.SetAsFirstSibling();
        }

        private static void InstallTitle(Transform root)
        {
            if (root.Find("RuntimeTitle") != null) return;
            Text source = root.Find("Item/Item/Namebg/Name")?.GetComponent<Text>();
            GameObject go = new GameObject("RuntimeTitle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LocalizedLabel));
            RectTransform rect = go.GetComponent<RectTransform>(); rect.SetParent(root, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f); rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(150f, -10f); rect.sizeDelta = new Vector2(260f, 54f);
            Text title = go.GetComponent<Text>(); title.font = source != null ? source.font : Resources.GetBuiltinResource<Font>("Arial.ttf");
            title.fontSize = 30; title.color = new Color(.96f, .9f, .78f, 1f); title.alignment = TextAnchor.MiddleLeft; title.text = "游历三界";
        }

        private static Button Bind(Transform target, Action action)
        {
            if (target == null) return null;
            Button button = target.GetComponent<Button>() ?? target.gameObject.AddComponent<Button>();
            button.onClick.RemoveAllListeners(); button.onClick.AddListener(() => action());
            return button;
        }

        private static void SetText(Transform target, string value)
        {
            Text text = target?.GetComponent<Text>();
            if (text != null) text.text = value ?? string.Empty;
        }

        private static void SetVisible(Transform target, bool visible)
        {
            if (target != null) target.gameObject.SetActive(visible);
        }

        private static Transform Require(Transform root, string path) => Find(root, path)
            ?? throw new InvalidOperationException($"YouLi node was not found: {path}");

        private static Transform Find(Transform root, string path) => root?.Find(path);

        private void InstallClose(GameObject template, Action close)
        {
            if (template == null) throw new InvalidOperationException("YouLi shared first-class close template was not found.");
            if (close == null) throw new ArgumentNullException(nameof(close));
            closeControl = UnityEngine.Object.Instantiate(template, view.GameObject.transform, false);
            closeControl.name = "RuntimeYouLiClose";
            closeControl.SetActive(true);
            RectTransform rect = closeControl.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(-58f, -58f);
                rect.localScale = Vector3.one;
                rect.localRotation = Quaternion.identity;
            }
            closeControl.transform.SetAsLastSibling();
            Button button = closeControl.GetComponent<Button>() ?? closeControl.AddComponent<Button>();
            button.targetGraphic = closeControl.GetComponent<Graphic>() ?? closeControl.GetComponentInChildren<Graphic>(true);
            button.interactable = true;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => close());
        }

        private static void Normalize(Transform root)
        {
            if (!(root is RectTransform rect)) return;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;
        }
    }

    internal sealed class YouLiHorizontalDragRelay : MonoBehaviour,
        IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private ScrollRect target;

        public void Initialize(ScrollRect value) => target = value;

        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (target != null) target.velocity = Vector2.zero;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (target != null) target.StopMovement();
        }

        public void OnDrag(PointerEventData eventData)
        {
            RectTransform content = target != null ? target.content : null;
            RectTransform viewport = target != null ? target.viewport : null;
            if (content == null || viewport == null) return;

            Canvas canvas = target.GetComponentInParent<Canvas>();
            float scale = canvas != null ? Mathf.Max(0.01f, canvas.scaleFactor) : 1f;
            float minX = Mathf.Min(0f, viewport.rect.width - content.rect.width);
            Vector2 position = content.anchoredPosition;
            position.x = Mathf.Clamp(position.x + eventData.delta.x / scale, minX, 0f);
            content.anchoredPosition = position;
        }

        public void OnEndDrag(PointerEventData eventData) { }
    }
}
