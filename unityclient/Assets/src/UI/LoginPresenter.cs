using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    public sealed class LoginPresenter : IDisposable
    {
        private const string Root = "Layer/Login";
        private readonly UnityUiView background;
        private readonly UnityUiView login;
        private readonly UnityUiView roleCreate;
        private Animator backgroundAnimation;
        private Animator roleBackgroundAnimation;
        private RoleSpinePortrait rolePortrait;
        private bool roleAvatarsReady;
        private int selectedSex = 1;
        private InputField roleNameInput;
        private Action roleCreateAction;
        private Action roleRandomAction;
        private Action roleBackAction;
        private Action<string> validationError;
        private readonly List<string> randomNames = new List<string>();
        private int randomNameIndex;

        public LoginPresenter(UnityUiView background, UnityUiView login, UnityUiView roleCreate)
        {
            this.background = background ?? throw new ArgumentNullException(nameof(background));
            this.login = login ?? throw new ArgumentNullException(nameof(login));
            this.roleCreate = roleCreate;
            StartUnityAnimation(background, "Layer/UI_Login/effect_chuangjue_1",
                "RuntimeUnity_LoginTitleEffect", "Animations/Login/Controllers/LoginTitleEffect",
                "Loop", ref backgroundAnimation);
        }

        public int PlayingAnimationCount =>
            (IsAnimatorActive(backgroundAnimation) ? 1 : 0)
            + (IsAnimatorActive(roleBackgroundAnimation) ? 1 : 0)
            + (rolePortrait != null && rolePortrait.IsPlaying ? 1 : 0);
        public bool IsRoleCreateVisible => roleCreate?.GameObject != null && roleCreate.GameObject.activeSelf;
        public int SelectedSex => selectedSex;
        public string RoleName => roleNameInput == null ? string.Empty : roleNameInput.text.Trim();
        public bool HasSinglePlayerControls => FindLogin("steam/Btn_New") != null
            && FindLogin("steam/Btn_Old") != null && FindLogin("steam/Btn_Tools") != null
            && FindLogin("steam/Btn_Exit") != null;

        public void ShowSinglePlayerTitle()
        {
            background.SetVisible(true);
            ShowVersion();
            login.SetVisible(true);
            roleCreate?.SetVisible(false);
            foreach (string path in new[]
            {
                "InputField_user", "InputField_ps", "Btn_Register", "Btn_Login",
                "Btn_Login_sdk", "Btn_Login_qq", "Btn_Login_wx", "bg",
                "Btn_Sever", "Btn_Play", "Btn_handover"
            }) SetActive(path, false);
            SetActive("steam", true);
        }

        public void BindSinglePlayerControls(Action newGame, Action oldMemories, Action settings, Action exit)
        {
            if (!HasSinglePlayerControls)
                throw new InvalidOperationException("loginLayer/steam is missing one or more title buttons.");
            login.BindClick(Root + "/steam/Btn_New", newGame ?? throw new ArgumentNullException(nameof(newGame)), true);
            login.BindClick(Root + "/steam/Btn_Old", oldMemories ?? throw new ArgumentNullException(nameof(oldMemories)), true);
            login.BindClick(Root + "/steam/Btn_Tools", settings ?? throw new ArgumentNullException(nameof(settings)), true);
            login.BindClick(Root + "/steam/Btn_Exit", exit ?? throw new ArgumentNullException(nameof(exit)), true);
        }

        public void ShowRoleCreate(Action createRole, Action randomRoleName, Action back, Action<string> showError,
            bool autoInvoke)
        {
            login.SetVisible(false);
            if (roleCreate == null) throw new InvalidOperationException("Login/RoleCreateLayer was not imported.");
            roleCreate.SetVisible(true);
            StartUnityAnimation(roleCreate, "Layer/RoleCreateUI/effect_chuangjue_1",
                "RuntimeUnity_RoleCreateEffect", "Animations/Login/Controllers/RoleCreateEffect",
                "Loop", ref roleBackgroundAnimation);
            roleCreateAction = createRole ?? throw new ArgumentNullException(nameof(createRole));
            roleRandomAction = randomRoleName ?? throw new ArgumentNullException(nameof(randomRoleName));
            roleBackAction = back ?? throw new ArgumentNullException(nameof(back));
            validationError = showError ?? throw new ArgumentNullException(nameof(showError));
            roleNameInput = ConfigureInputField(roleCreate, "Layer/RoleCreateUI/Role_Layout/TextField", false);
            ShowRole(1);
            BindSex("Layer/RoleCreateUI/man", 1);
            BindSex("Layer/RoleCreateUI/woman", 2);
            roleCreate.BindClick("Layer/RoleCreateUI/Image/btn_Exit", () => roleBackAction(), true);
            roleCreate.BindClick("Layer/RoleCreateUI/Role_Layout/btn_Random", () =>
            {
                if (randomNames.Count > 0) CycleRandomName();
                else roleRandomAction();
            }, true);
            Button button = roleCreate.BindClick("Layer/RoleCreateUI/btn_Start", () =>
            {
                string value = RoleName;
                if (string.IsNullOrEmpty(value)) { validationError("请输入角色名"); return; }
                if (value.Length > 6) { validationError("所填写账号超过6位"); return; }
                roleCreateAction();
            }, true);
            SetRoleSubmissionPending(false);
            if (autoInvoke) button.onClick.Invoke();
        }

        // Lock only the submitted choices. The back button can still cancel preparation.
        public void SetRoleSubmissionPending(bool pending)
        {
            if (roleNameInput != null) roleNameInput.interactable = !pending;
            foreach (string path in new[] { "man", "woman", "btn_Start", "Role_Layout/btn_Random" })
            {
                var control = ResolveNode(roleCreate, "Layer/RoleCreateUI/" + path)?.GetComponent<Selectable>();
                if (control != null) control.interactable = !pending;
            }
        }

        public void ApplyRandomNames(IReadOnlyList<string> values)
        {
            randomNames.Clear();
            if (values != null)
                foreach (string value in values)
                    if (!string.IsNullOrWhiteSpace(value)) randomNames.Add(value.Trim());
            randomNameIndex = 0;
            if (randomNames.Count > 0) SetRoleName(randomNames[0]);
        }

        public void CycleRandomName()
        {
            if (randomNames.Count == 0) { roleRandomAction?.Invoke(); return; }
            randomNameIndex = (randomNameIndex + 1) % randomNames.Count;
            SetRoleName(randomNames[randomNameIndex]);
        }

        public void SetRoleName(string value)
        {
            roleNameInput = roleNameInput ?? ConfigureInputField(roleCreate, "Layer/RoleCreateUI/Role_Layout/TextField", false);
            if (roleNameInput != null) roleNameInput.text = value ?? string.Empty;
        }

        public bool ValidateRoleAnimations(out string detail)
        {
            if (!IsRoleCreateVisible) { detail = "RoleCreateLayer is not visible"; return false; }
            int previousSex = selectedSex;
            try
            {
                ShowRole(1);
                if (rolePortrait == null || !rolePortrait.IsPlaying || rolePortrait.PrefabName != ProjectX.Data.RoleVisualCatalog.Current.CreationDefault.Prefab(0))
                { detail = "Male Spine role is not playing"; return false; }
                ShowRole(2);
                if (!rolePortrait.IsPlaying || rolePortrait.PrefabName != ProjectX.Data.RoleVisualCatalog.Current.CreationDefault.Prefab(1))
                { detail = "Female Spine role is not playing"; return false; }
                detail = "Male/female Spine loop states passed";
                return true;
            }
            finally { ShowRole(previousSex); }
        }

        public void InvokeRoleCreate()
        {
            Button button = ResolveNode(roleCreate, "Layer/RoleCreateUI/btn_Start")?.GetComponent<Button>();
            if (button == null) throw new InvalidOperationException("RoleCreateLayer btn_Start was not bound.");
            button.onClick.Invoke();
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // Historical fixed-account validation must never open a different player's slot.
        public void SetAccountCredentials(uint id, string signature) =>
            throw new NotSupportedException("固定账号验证已停用，请使用隔离存档。");
        public bool InvokeAccountSubmit() => false;
#endif
        public bool InvokeRoleBack() => InvokeButton(roleCreate, "Layer/RoleCreateUI/Image/btn_Exit");
        public bool InvokeRoleRandom() => InvokeButton(roleCreate, "Layer/RoleCreateUI/Role_Layout/btn_Random");
        public bool InvokeRoleMale() => InvokeToggleOrButton("Layer/RoleCreateUI/man", true);
        public bool InvokeRoleFemale() => InvokeToggleOrButton("Layer/RoleCreateUI/woman", true);

        public void HideAll()
        {
            login.SetVisible(false);
            background.SetVisible(false);
            roleCreate?.SetVisible(false);
        }

        public void Dispose()
        {
            if (backgroundAnimation != null) UnityEngine.Object.Destroy(backgroundAnimation.gameObject);
            if (roleBackgroundAnimation != null) UnityEngine.Object.Destroy(roleBackgroundAnimation.gameObject);
            if (rolePortrait != null) rolePortrait.Clear();
        }

        private GameObject FindLogin(string relativePath) => ResolveNode(login, Root + "/" + relativePath);
        private void SetActive(string relativePath, bool active)
        {
            GameObject node = FindLogin(relativePath);
            if (node != null) node.SetActive(active);
        }

        [Serializable]
        private sealed class ReleaseInfo
        {
            public string productVersion = "";
            public int contentRevision = 0;
        }

        private static string DisplayVersion()
        {
            string version = "V" + Application.version;
#if PROJECTX_SPLIT_CONTENT && !UNITY_EDITOR
            string path = System.IO.Path.Combine(Application.dataPath, "..", "steam-package-manifest.json");
            try
            {
                if (System.IO.File.Exists(path))
                {
                    var info = JsonUtility.FromJson<ReleaseInfo>(System.IO.File.ReadAllText(path));
                    if (info != null && info.productVersion == Application.version && info.contentRevision > 0)
                        return version + "-r" + info.contentRevision;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Version] Cannot read installed revision: " + ex.Message);
            }
#endif
            return version;
        }

        private void ShowVersion()
        {
            var label = ResolveNode(background, "Layer/UI_Login/Versions")?.GetComponent<Text>();
            if (!label) return;
            label.resizeTextMaxSize = label.fontSize;
            label.resizeTextForBestFit = true;
            label.text = DisplayVersion();
        }

        private InputField ConfigureInputField(UnityUiView view, string path, bool password)
        {
            GameObject node = ResolveNode(view, path);
            if (node == null) return null;
            InputField input = node.GetComponent<InputField>() ?? node.AddComponent<InputField>();
            Text text = node.GetComponent<Text>() ?? node.GetComponentInChildren<Text>(true);
            if (text == null)
            {
                var textNode = new GameObject("RuntimeText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
                RectTransform rect = textNode.GetComponent<RectTransform>();
                rect.SetParent(node.transform, false);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                text = textNode.GetComponent<Text>();
                text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                text.fontSize = 24;
                text.color = new Color32(93, 55, 48, 255);
                text.alignment = TextAnchor.MiddleLeft;
            }
            input.textComponent = text;
            // Imported 30 px account text can sit in a 27 px field. Truncate
            // generates no glyphs there, leaving a populated input visually blank.
            text.verticalOverflow = VerticalWrapMode.Overflow;
            input.contentType = password ? InputField.ContentType.Password : InputField.ContentType.Standard;
            input.lineType = InputField.LineType.SingleLine;
            return input;
        }

        private bool InvokeButton(UnityUiView view, string path)
        {
            Button button = ResolveNode(view, path)?.GetComponent<Button>();
            if (button == null || !button.interactable) return false;
            button.onClick.Invoke();
            return true;
        }

        private bool InvokeToggleOrButton(string path, bool selected)
        {
            GameObject node = ResolveNode(roleCreate, path);
            Toggle toggle = node?.GetComponent<Toggle>();
            if (toggle != null && toggle.interactable)
            {
                toggle.isOn = selected;
                return true;
            }
            Button button = node?.GetComponent<Button>();
            if (button == null || !button.interactable) return false;
            button.onClick.Invoke();
            return true;
        }

        private void StartUnityAnimation(
            UnityUiView view, string path, string objectName, string controllerResource,
            string stateName, ref Animator animator)
        {
            if (animator != null) return;
            Transform host = ResolveNode(view, path)?.transform;
            if (host == null) return;
            RuntimeAnimatorController controller = ProjectX.UI.UnityAssetReference.LoadAsset<RuntimeAnimatorController>(controllerResource);
            if (controller == null)
                throw new InvalidOperationException("Unity animation controller is missing: " + controllerResource);
            var node = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Animator));
            RectTransform rect = node.GetComponent<RectTransform>();
            rect.SetParent(host, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(512f, 512f);
            Image image = node.GetComponent<Image>();
            image.raycastTarget = false;
            image.preserveAspect = true;
            animator = node.GetComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.Play(stateName, 0, 0f);
            animator.Update(0f);
        }

        private void BindSex(string path, int sex)
        {
            GameObject node = ResolveNode(roleCreate, path);
            if (node == null) return;
            Toggle toggle = node.GetComponent<Toggle>();
            if (toggle != null)
            {
                toggle.onValueChanged.RemoveAllListeners();
                toggle.onValueChanged.AddListener(selected => { if (selected) ShowRole(sex); });
                return;
            }
            Button button = node.GetComponent<Button>();
            if (button == null) button = node.AddComponent<Button>();
            button.targetGraphic = node.GetComponent<Graphic>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => ShowRole(sex));
        }

        // Reuse the hidden form and its real Spine anchor. A click at any stage
        // takes priority and finishes just the pieces still missing.
        public IEnumerator WarmRolePreview()
        {
            yield return null;
            if (!CanWarmRolePreview()) yield break;
            _ = ProjectX.Data.RoleVisualCatalog.Current;
            yield return null;
            if (!CanWarmRolePreview()) yield break;
            EnsureRoleAvatars();
            yield return null;
            if (CanWarmRolePreview()) ShowRole(1);
        }

        private bool CanWarmRolePreview() => rolePortrait == null && login.GameObject != null
            && login.GameObject.activeInHierarchy && roleCreate?.IsAlive == true && !IsRoleCreateVisible;

        private void EnsureRoleAvatars()
        {
            if (roleAvatarsReady) return;
            var visual = ProjectX.Data.RoleVisualCatalog.Current.CreationDefault;
            ApplyRoleAvatar("Layer/RoleCreateUI/man", visual.AvatarKey(0));
            ApplyRoleAvatar("Layer/RoleCreateUI/woman", visual.AvatarKey(1));
            roleAvatarsReady = true;
        }

        private void ShowRole(int sex)
        {
            selectedSex = sex == 2 ? 2 : 1;
            EnsureRoleAvatars();
            Toggle man = ResolveNode(roleCreate, "Layer/RoleCreateUI/man")?.GetComponent<Toggle>();
            Toggle woman = ResolveNode(roleCreate, "Layer/RoleCreateUI/woman")?.GetComponent<Toggle>();
            if (man != null) man.SetIsOnWithoutNotify(selectedSex == 1);
            if (woman != null) woman.SetIsOnWithoutNotify(selectedSex == 2);
            if (rolePortrait == null)
            {
                Transform anchor = ResolveNode(roleCreate, "Layer/RoleCreateUI/Role")?.transform.Find("SpineAnchor");
                if (anchor == null) throw new InvalidOperationException("RoleCreate Role/SpineAnchor is missing.");
                rolePortrait = anchor.GetComponent<RoleSpinePortrait>() ?? anchor.gameObject.AddComponent<RoleSpinePortrait>();
            }
            rolePortrait.Show(ProjectX.Data.RoleVisualCatalog.Current.CreationDefault.Template, (byte)(selectedSex - 1));
        }

        private void ApplyRoleAvatar(string path, string key)
        {
            var node = ResolveNode(roleCreate, path);
            if (node == null) return;
            Sprite sprite = UnityAssetReference.LoadAsset<Sprite>(key);
            if (sprite == null) throw new InvalidOperationException("Role avatar reference is missing: " + key);
            Image normal = node.GetComponent<Image>();
            if (normal != null) { normal.sprite = sprite; normal.preserveAspect = true; }
            Image selected = node.transform.Find("__Checkmark")?.GetComponent<Image>();
            if (selected != null)
            {
                selected.sprite = sprite;
                selected.preserveAspect = true;
                Outline outline = selected.GetComponent<Outline>() ?? selected.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color32(255, 211, 89, 255);
                outline.effectDistance = new Vector2(3, 3);
            }
        }

        private static bool IsAnimatorActive(Animator animator) => animator != null
            && animator.isActiveAndEnabled && animator.gameObject.activeInHierarchy
            && animator.runtimeAnimatorController != null && animator.speed > 0f;

        private static bool IsAnimatorInState(Animator animator, string stateName) =>
            IsAnimatorActive(animator)
            && animator.HasState(0, Animator.StringToHash(stateName))
            && animator.GetCurrentAnimatorStateInfo(0).shortNameHash == Animator.StringToHash(stateName);

        private static GameObject ResolveNode(UnityUiView view, string path) => view?.FindNode(path);
    }
}
