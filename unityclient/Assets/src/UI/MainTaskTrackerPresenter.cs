using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ProjectX.Data;
using ProjectX.Foundation;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace ProjectX.UI
{
    [Serializable]
    public sealed class MainTaskGoal
    {
        public int id, priority, function_id, enabled, event_id, target, min_level, pre_id;
        [NonSerialized] public GlobalEventDefinition Event;
        [NonSerialized] public int realmStart;
        public uint chapter;
        public string kind, title, goal, benefit, track;
        public bool IsMain => track == "主";
        public bool IsFeature => kind != "realm" && kind != "chapter" && kind != "recruit" && kind != "deploy";
        public int Slots => target;

        public static MainTaskGoal[] Load()
        {
            var table = ResourceLoader.Load<TextAsset>("ProjectXData/Configs/main_task");
            if (!table) throw new InvalidOperationException("缺少主线任务表 main_task");
            return JsonConvert.DeserializeObject<MainTaskGoal[]>(table.text)
                .Where(row => row.enabled == 1).OrderBy(row => row.priority).ThenBy(row => row.id).ToArray();
        }
    }

    // Daily-task authority remains independent of the active campaign objective.
    public sealed class MainTaskTrackerPresenter : IDisposable
    {
        private readonly TaskStore store;
        private bool serverHotPointReceived;
        private RectTransform root, card, resize, hint, focus, deploy;
        private Text hintText;
        private TaskLayout normal, large;
        private Action<MainTaskGoal> navigate;
        private bool expanded;

        private sealed class TaskLayout
        {
            public readonly RectTransform Root, Content, Template;
            public readonly ScrollRect Scroll;
            public readonly Vector2 BaseSize;
            public readonly List<TaskLine> Lines = new List<TaskLine>();

            public TaskLayout(Transform parent, string name)
            {
                Root = (RectTransform)parent.Find(name);
                Scroll = Root.GetComponent<ScrollRect>();
                Content = Scroll ? Scroll.content : Root;
                BaseSize = Root.sizeDelta;
                Template = (RectTransform)Content.Find("Row");
                Template.gameObject.SetActive(false);
            }
        }

        internal sealed class TaskLine
        {
            public RectTransform Rect;
            public Text Prefix, Goal, Progress;
            public float MaxWidth;
            public MainTaskGoal Task;
            public string Language, Caption, Value;
        }

        public bool Mounted => root;
        public MainTaskTrackerPresenter(TaskStore store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
        }

        public int ItemCount { get; private set; }
        public bool IsHotPointVisible => false;
        public bool IsAuthorityReady => store.Count > 0 || serverHotPointReceived;
        public void SetServerHotPoint(bool visible) => serverHotPointReceived = true;

        public GameObject Mount(Transform parent, Action<MainTaskGoal> open, Action deployHero)
        {
            var prefab = ResourceLoader.Load<GameObject>("UI/MainTask");
            root = (RectTransform)UnityEngine.Object.Instantiate(prefab, parent, false).transform;
            root.name = "MainTask";
            card = (RectTransform)root.Find("Card");
            hint = (RectTransform)root.Find("Hint");
            focus = (RectTransform)root.Find("Focus");
            deploy = (RectTransform)root.Find("Deploy");
            hintText = hint.Find("Label").GetComponent<Text>();
            navigate = open;
            normal = new TaskLayout(card, "Normal");
            large = new TaskLayout(card, "Large");
            resize = (RectTransform)card.Find("Resize");
            BindClick(resize.gameObject, () => expanded = !expanded);
            var join = deploy.Find("Label").GetComponent<Text>();
            Link(join, deployHero);
            LinkText(join, "前往上阵");
            return root.gameObject;
        }

        // Native Text doesn't render <u>. Size the authored underline to the translated text.
        static void LinkText(Text text, string source)
        {
            text.text = GameLanguage.Translate(source);
            var line = (RectTransform)text.transform.Find("Underline");
            line.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                Mathf.Min(text.rectTransform.rect.width, Mathf.Ceil(text.preferredWidth)));
        }

        static void BindClick(GameObject target, Action action)
        {
            var events = target.AddComponent<EventTrigger>();
            var click = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            click.callback.AddListener(data =>
            {
                if (data is PointerEventData pointer && pointer.button == PointerEventData.InputButton.Left)
                    action();
            });
            events.triggers.Add(click);
        }

        static void Link(Text text, Action open)
        {
            text.gameObject.AddComponent<MainTaskLink>().Bind(text, open);
        }

        TaskLine CreateLine(TaskLayout layout, int index)
        {
            var template = layout.Template;
            var rect = UnityEngine.Object.Instantiate(template, layout.Content, false);
            rect.name = "Row_" + index;
            rect.anchoredPosition += Vector2.down * (index * template.sizeDelta.y);
            var line = BindLine(rect, navigate);
            layout.Lines.Add(line);
            return line;
        }

        internal static TaskLine BindLine(RectTransform rect, Action<MainTaskGoal> navigate)
        {
            var goal = rect.Find("Goal").GetComponent<Text>();
            var line = new TaskLine
            {
                Rect = rect, Prefix = rect.Find("Prefix").GetComponent<Text>(), Goal = goal,
                MaxWidth = goal.rectTransform.sizeDelta.x,
                Progress = goal.transform.Find("Progress").GetComponent<Text>()
            };
            Link(goal, () => navigate(line.Task));
            return line;
        }

        // Progress is a sibling of the underline, anchored at the end of the measured link.
        internal static void SetLine(TaskLine line, MainTaskGoal task, string caption, string value, bool centered = false)
        {
            if (line.Task == task && line.Language == GameLanguage.Current &&
                line.Caption == caption && line.Value == value) return;
            line.Task = task;
            line.Prefix.text = GameLanguage.Translate(task.IsMain ? "[主]" : "[支]");
            line.Language = GameLanguage.Current;
            line.Caption = caption;
            line.Value = value;
            var rect = line.Goal.rectTransform;
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, line.MaxWidth);
            LinkText(line.Goal, caption);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                Mathf.Min(line.MaxWidth, Mathf.Ceil(line.Goal.preferredWidth) + 1));
            line.Progress.text = string.IsNullOrEmpty(value) ? "" : "(" + value + ")";
            if (centered)
            {
                float width = rect.anchoredPosition.x + rect.rect.width + Mathf.Ceil(line.Progress.preferredWidth);
                line.Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            }
        }

        public void ShowList(IReadOnlyList<MainTaskGoal> rows, Func<MainTaskGoal, string> progress, string battleLink = null)
        {
            ItemCount = expanded ? rows.Count : Math.Min(2, rows.Count);
            card.gameObject.SetActive(ItemCount > 0);
            if (ItemCount == 0) return;
            normal.Root.gameObject.SetActive(!expanded);
            large.Root.gameObject.SetActive(expanded);
            // The authored arrow points up. Mirror on its local X axis, preserving its hit area and alignment.
            resize.localScale = expanded ? new Vector3(-1, 1, 1) : Vector3.one;
            var layout = expanded ? large : normal;
            var lines = layout.Lines;
            const int maxVisible = 6;
            var extra = Vector2.up * layout.Template.sizeDelta.y;
            Vector2 targetSize = layout.BaseSize + extra * Math.Max(0, Math.Min(maxVisible, ItemCount) - 2);
            if (layout.Scroll)
            {
                var contentSize = layout.BaseSize + extra * Math.Max(0, ItemCount - 2);
                if (layout.Root.sizeDelta != targetSize) layout.Root.sizeDelta = targetSize;
                if (layout.Content.sizeDelta != contentSize || lines.Count > 0 && lines[0].Task != rows[0])
                {
                    layout.Scroll.StopMovement();
                    layout.Content.sizeDelta = contentSize;
                    layout.Content.anchoredPosition = Vector2.zero;
                }
            }
            if (card.sizeDelta != targetSize) card.sizeDelta = targetSize;
            for (int i = 0; i < ItemCount; i++)
            {
                var line = i < lines.Count ? lines[i] : CreateLine(layout, i);
                line.Rect.gameObject.SetActive(true);
                SetLine(line, rows[i], battleLink ?? rows[i].goal, progress(rows[i]));
            }
            for (int i = ItemCount; i < lines.Count; i++) lines[i].Rect.gameObject.SetActive(false);
        }

        public void Point(GameObject target, string tip, bool result, bool showList = false)
        {
            if (!showList)
            {
                ItemCount = 0;
                card.gameObject.SetActive(false);
            }
            deploy.gameObject.SetActive(result);
            bool point = target && target.activeInHierarchy && !result;
            focus.gameObject.SetActive(point);
            hint.gameObject.SetActive(point);
            if (!point) return;
            hintText.text = GameLanguage.Translate(tip);
            var rect = (RectTransform)target.transform;
            var local = root.InverseTransformPoint(rect.TransformPoint(rect.rect.center));
            focus.position += root.TransformPoint(local) - focus.TransformPoint(focus.rect.center);
            float gap = Mathf.Clamp(root.InverseTransformVector(rect.TransformVector(Vector3.up * rect.rect.height)).magnitude * .5f, 22, 82) + 40;
            float y = local.y + gap + hint.rect.height * .5f < root.rect.yMax ? local.y + gap : local.y - gap;
            float left = root.rect.xMin + hint.rect.width * .5f + 10;
            hint.localPosition = new Vector3(Mathf.Clamp(local.x, left, -left), y, 0);
        }

        public void Hide()
        {
            if (root) Point(null, null, false);
        }

        public void Dispose()
        {
            if (root) UnityEngine.Object.Destroy(root.gameObject);
        }
    }
}
