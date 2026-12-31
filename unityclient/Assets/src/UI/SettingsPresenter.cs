using System;
using System.Collections.Generic;
using ProjectX.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    public sealed class SettingsPresenter
    {
        public const string MusicClosedKey = "ProjectX.Settings.IsMusicClosed";
        public const string EffectsClosedKey = "ProjectX.Settings.IsEffectClosed";
        public const string MusicVolumeKey = "ProjectX.Settings.MusicVolume";
        public const string EffectsVolumeKey = "ProjectX.Settings.EffectsVolume";
        public const string ResolutionWidthKey = "ProjectX.Settings.ResolutionWidth";
        public const string ResolutionHeightKey = "ProjectX.Settings.ResolutionHeight";
        public const string FullScreenKey = "ProjectX.Settings.FullScreen";
        private const string DesktopStartupKey = "ProjectX.Settings.StartInDesktopMode";
        public static bool StartInDesktopMode => PlayerPrefs.GetInt(DesktopStartupKey, 0) == 1;
        private const string DisplayVersionKey = "ProjectX.Settings.DisplayVersion";

        private readonly UnityUiView view;
        private readonly OneLevelFrameCoordinator oneLevelFrame;
        private readonly UnityUiView frameView;
        private readonly PlayerStore player;
        private readonly CurrencyStore currencies;
        private readonly IUiResourceProvider resources;
        private readonly Action<string> setStatus;
        private readonly bool singlePlayerMode;
        private readonly Toggle musicMuted;
        private readonly Slider musicSlider;
        private readonly Toggle effectsMuted;
        private readonly Slider effectsSlider;
        private readonly Dropdown resolutionDropdown;
        private readonly Dropdown languageDropdown;
        private readonly Toggle fullScreenToggle;
        private readonly List<Vector2Int> resolutionOptions = new List<Vector2Int>();
        private readonly Button saveDisplayButton;
        private readonly Button desktopButton;
        private readonly Toggle desktopStartup;
        private readonly Button returnToLoginButton;
        private readonly Button announcementButton;
        private readonly Button activationButton;
        private Button closeButton;
        private Button infoTabButton;
        private Button settingsTabButton;
        private Button staminaAddButton;
        private Button goldAddButton;
        private Button premiumAddButton;
        private bool refreshing;
        private readonly MonoBehaviour displayHost;
        private readonly List<Vector2Int> configuredResolutions = new List<Vector2Int>();
        private bool displayPending;
        private bool simulatePersistenceUnavailable;
        private bool simulateAudioUnavailable;

        public SettingsPresenter(UnityUiView view, OneLevelFrameCoordinator oneLevelFrame,
            PlayerStore player,
            CurrencyStore currencies, IUiResourceProvider resources, Action close, Action returnToLogin,
            Action<string> setStatus, MonoBehaviour displayHost, bool singlePlayerMode = false, Action saveGame = null,
            Action exitGame = null, Action desktopMode = null)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.oneLevelFrame = oneLevelFrame ?? throw new ArgumentNullException(nameof(oneLevelFrame));
            frameView = oneLevelFrame.View;
            this.player = player ?? throw new ArgumentNullException(nameof(player));
            this.currencies = currencies ?? throw new ArgumentNullException(nameof(currencies));
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            this.setStatus = setStatus ?? (_ => { });
            this.displayHost = displayHost ?? throw new ArgumentNullException(nameof(displayHost));
            this.singlePlayerMode = singlePlayerMode;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if (singlePlayerMode && desktopMode != null)
            {
                desktopButton = BindClick(view, "Layer/Panel/BtnList/DesktopMode", desktopMode);
                desktopStartup = Require<Toggle>(view, "Layer/Panel/BtnList/DesktopStartup");
                desktopStartup.onValueChanged.AddListener(enabled =>
                {
                    PlayerPrefs.SetInt(DesktopStartupKey, enabled ? 1 : 0);
                    PlayerPrefs.Save();
                });
            }
#endif
            musicMuted = Require<Toggle>(view, "Layer/Panel/SystemBg/Options/CheckBox_1");
            musicSlider = Require<Slider>(view, "Layer/Panel/SystemBg/Options/CheckBox_1/Slider");
            effectsMuted = Require<Toggle>(view, "Layer/Panel/SystemBg/Options/CheckBox_2");
            effectsSlider = Require<Slider>(view, "Layer/Panel/SystemBg/Options/CheckBox_2/Slider");
            var hideCues = view.GameObject.transform.Find("Panel/SystemBg/Options/HideAffixCues").GetComponent<Toggle>();
            hideCues.SetIsOnWithoutNotify(BattleAffixCuePlayer.Hidden);
            hideCues.onValueChanged.AddListener(value => BattleAffixCuePlayer.Hidden = value);
            ConfigureSlider(musicSlider);
            ConfigureSlider(effectsSlider);
            BindAudioControls();

            resolutionDropdown = Require<Dropdown>(view, "Layer/Panel/SystemBg/Options/Resolution/Dropdown");
            fullScreenToggle = Require<Toggle>(view, "Layer/Panel/SystemBg/Options/Resolution/FullScreen");
            languageDropdown = Require<Dropdown>(view, "Layer/Panel/SystemBg/Options/Resolution/Language");
            languageDropdown.onValueChanged.AddListener(ChangeLanguage);
            BindDisplayControls();
            const string saveDisplayPath = "Layer/Panel/BtnList/Btn_6";
            saveDisplayButton = view.BindClickNode(ResolveNode(view, saveDisplayPath),
                SaveDisplaySelection, true, saveDisplayPath);

            if (singlePlayerMode)
            {
                SetText(saveDisplayButton.transform.Find("BtnName"), "应用显示");
                announcementButton = BindClick(view, "Layer/Panel/BtnList/Btn_1",
                    saveGame ?? throw new ArgumentNullException(nameof(saveGame)), true);
                SetText(view, "Layer/Panel/BtnList/Btn_1/BtnName", "保存游戏");
            activationButton = BindClick(view, "Layer/Panel/BtnList/Btn_5", () => { }, true);
                activationButton.gameObject.SetActive(false);
            returnToLoginButton = BindClick(view, "Layer/Panel/BtnList/Btn_4",
                    exitGame ?? throw new ArgumentNullException(nameof(exitGame)), true);
                SetText(view, "Layer/Panel/BtnList/Btn_4/BtnName", "离开游戏");
            }
            else
            {
            announcementButton = BindClick(view, "Layer/Panel/BtnList/Btn_1",
                    () => this.setStatus("游戏公告属于 NoticeUI /88 边界；Settings 不读取或伪造公告正文。"), true);
            activationButton = BindClick(view, "Layer/Panel/BtnList/Btn_5",
                    () => this.setStatus("兑换码属于 Welfare.NewActiveCodeUI /199 op=18 边界；Settings 不处理兑换。"), true);
            returnToLoginButton = BindClick(view, "Layer/Panel/BtnList/Btn_4", returnToLogin, true);
            }
            ConfigureFrame(close);
        }

        public float MusicVolume => musicSlider.value / 100f;
        public float EffectsVolume => effectsSlider.value / 100f;
        public bool MusicClosed => musicMuted.isOn;
        public bool EffectsClosed => effectsMuted.isOn;
        public Vector2Int SelectedResolution => resolutionOptions[resolutionDropdown.value];
        public bool FullScreen => fullScreenToggle.isOn;
        public float AppliedMusicVolume { get; private set; } = 1f;
        public float AppliedEffectsVolume { get; private set; } = 1f;
        public string LastFailure { get; private set; } = string.Empty;
        public bool HasAllControls => closeButton != null && infoTabButton != null && settingsTabButton != null
            && staminaAddButton != null && goldAddButton != null && premiumAddButton != null
            && announcementButton != null && activationButton != null && returnToLoginButton != null
            && resolutionDropdown != null && languageDropdown != null && fullScreenToggle != null && saveDisplayButton != null
            && resolutionOptions.Count > 0;
        public bool PremiumAddDisabled => premiumAddButton != null && !premiumAddButton.interactable;

        public void Refresh()
        {
            if (desktopStartup != null) desktopStartup.gameObject.SetActive(false);
            if (desktopButton != null) desktopButton.gameObject.SetActive(singlePlayerMode);
            SetActive(frameView, "Layer/GoldCheck", true);
            SetActive(frameView, "Layer/Panel_12/Bg/Btn_ListView", true);
            SetActive(view, "Layer/Panel/SystemBg/ImageBg", true);
            SetActive(view, "Layer/Panel/BtnList", true);
            SetActive(view, "Layer/Panel/BtnList/Btn_6", true);
            if (singlePlayerMode)
            {
                SetActive(view, "Layer/Panel/BtnList/Btn_1", true);
                SetActive(view, "Layer/Panel/BtnList/Btn_4", true);
                SetActive(view, "Layer/Panel/BtnList/Btn_5", false);
            }
            ConfigureFrame(null);
            SetText(view, "Layer/Panel/SystemBg/ImageBg/Name", $"角色：{player.Name}");
            SetText(view, "Layer/Panel/SystemBg/ImageBg/ServerName", "存档：本地");
            SetText(view, "Layer/Panel/SystemBg/ImageBg/HeadIcon/Text_1", CultivationDisplay.Name(player.Level));
            GameObject headObject = ResolveNode(view, "Layer/Panel/SystemBg/ImageBg/HeadIcon/HeadImage");
            Image head = headObject != null ? headObject.GetComponent<Image>() : null;
            if (head != null) head.sprite = resources.LoadPlayerRoundPortrait(player.Head);
            LoadValues();
            RefreshDisplayControls();
        }

        public void RefreshForTitle()
        {
            if (desktopButton != null) desktopButton.gameObject.SetActive(false);
            if (desktopStartup != null)
            {
                desktopStartup.SetIsOnWithoutNotify(StartInDesktopMode);
                desktopStartup.gameObject.SetActive(true);
            }
            ConfigureFrame(null);
            SetText(frameView, "Layer/Panel_12/Title/TitleName", "游戏设置");
            SetActive(frameView, "Layer/GoldCheck", false);
            SetActive(frameView, "Layer/Panel_12/Bg/Btn_ListView", false);
            SetActive(view, "Layer/Panel/SystemBg/ImageBg", false);
            SetActive(view, "Layer/Panel/BtnList", true);
            SetActive(view, "Layer/Panel/BtnList/Btn_1", false);
            SetActive(view, "Layer/Panel/BtnList/Btn_4", false);
            SetActive(view, "Layer/Panel/BtnList/Btn_5", false);
            SetActive(view, "Layer/Panel/BtnList/Btn_6", true);
            LoadValues();
            RefreshDisplayControls();
        }

        public void InvokeClose() => closeButton.onClick.Invoke();
        public void InvokeInfoBoundary() => setStatus("角色信息页属于既有角色模块边界；Settings 保持当前页，不扩展角色信息。");
        public void InvokeStaminaBoundary() => staminaAddButton.onClick.Invoke();
        public void InvokeGoldBoundary() => goldAddButton.onClick.Invoke();
        public void InvokeAnnouncementBoundary() => announcementButton.onClick.Invoke();
        public void InvokeActivationBoundary() => activationButton.onClick.Invoke();
        public void InvokeReturnToLogin() => returnToLoginButton.onClick.Invoke();
        public void SetMusicMuted(bool value) => musicMuted.isOn = value;
        public void SetEffectsMuted(bool value) => effectsMuted.isOn = value;
        public void SetMusicPercent(float value) => musicSlider.value = value;
        public void SetEffectsPercent(float value) => effectsSlider.value = value;
        public void ReloadFromDevice() => LoadValues();
        public void SetFailureSimulation(bool persistenceUnavailable, bool audioUnavailable)
        {
            simulatePersistenceUnavailable = persistenceUnavailable;
            simulateAudioUnavailable = audioUnavailable;
            LastFailure = string.Empty;
        }

        public bool ValidateIdentityAndHeader(out string detail)
        {
            bool valid = player.IsLoaded && !string.IsNullOrWhiteSpace(player.Name)
                && ReadText(view, "Layer/Panel/SystemBg/ImageBg/Name") == $"角色：{player.Name}"
                && ReadText(view, "Layer/Panel/SystemBg/ImageBg/HeadIcon/Text_1") == CultivationDisplay.Name(player.Level)
                && ReadText(frameView, "Layer/GoldCheck/GoldIcon1/GoldNumBg/Num") == $"{currencies.Stamina}/100"
                && ReadText(frameView, "Layer/GoldCheck/GoldIcon3/GoldNumBg/Num") == FormatCurrency(currencies.Gold)
                && ReadText(frameView, "Layer/GoldCheck/GoldIcon4/GoldNumBg/Num") == currencies.Premium.ToString();
            detail = valid ? $"role={player.RoleId} name={player.Name} level={player.Level}"
                : "Settings identity/header did not match authoritative PlayerStore/CurrencyStore.";
            return valid;
        }

        public bool ValidateAudioState(float music, float effects, bool musicClosed, bool effectsClosed)
        {
            return Mathf.Approximately(MusicVolume, music) && Mathf.Approximately(EffectsVolume, effects)
                && MusicClosed == musicClosed && EffectsClosed == effectsClosed
                && Mathf.Approximately(AppliedMusicVolume, musicClosed ? 0f : music)
                && Mathf.Approximately(AppliedEffectsVolume, effectsClosed ? 0f : effects);
        }

        private void ConfigureFrame(Action close)
        {
            oneLevelFrame.Apply(OneLevelFrameMode.Standard);
            RectTransform root = frameView.GameObject.transform as RectTransform;
            if (root != null)
            {
                root.pivot = new Vector2(0f, 1f);
                root.anchorMin = root.anchorMax = new Vector2(0f, 1f);
                root.anchoredPosition = Vector2.zero;
                root.localScale = Vector3.one;
            }
            SetText(frameView, "Layer/Panel_12/Title/TitleName", "角色信息");
            Transform help = ResolveNode(frameView, "Layer/Panel_12/Title/TitleName")?.transform.Find("Button_1");
            if (help != null) help.gameObject.SetActive(false);

            // The outer OneLevelLayer tab strip is owned by PlayerHubTabCoordinator.
            // Settings remains a content page; it must not overwrite the shared
            // 境界/背包/邮件/系统 tabs during Refresh(). Keep compatibility
            // handles for existing validation, but leave their visual state and
            // listeners to the shared coordinator.
            Transform panel = ResolveNode(frameView, "Layer/Panel_12/Bg/Btn_ListView/Panel_10")?.transform;
            Transform first = panel?.Find("Button1");
            if (first == null) throw new InvalidOperationException("Settings shared tab template was not found.");
            Transform second = panel.Find("Button2_Runtime");
            if (second == null)
            {
                second = UnityEngine.Object.Instantiate(first.gameObject, panel, false).transform;
                second.name = "Button2_Runtime";
            }
            infoTabButton = EnsureButton(first);
            settingsTabButton = EnsureButton(second);

            SetText(frameView, "Layer/GoldCheck/GoldIcon1/GoldNumBg/Num", $"{currencies.Stamina}/100");
            SetText(frameView, "Layer/GoldCheck/GoldIcon3/GoldNumBg/Num", FormatCurrency(currencies.Gold));
            SetText(frameView, "Layer/GoldCheck/GoldIcon4/GoldNumBg/Num", currencies.Premium.ToString());
            staminaAddButton = BindFrameButton("Layer/GoldCheck/GoldIcon1/AddBtn",
                () => setStatus("体力使用/购买属于外部边界；Settings 未触发购买。"), true);
            goldAddButton = BindFrameButton("Layer/GoldCheck/GoldIcon3/AddBtn",
                () => setStatus("金币商城属于 Shop 边界；Settings 未触发购买或支付。"), true);
            premiumAddButton = BindFrameButton("Layer/GoldCheck/GoldIcon4/AddBtn", null, false);
            foreach (Transform child in frameView.GameObject.transform.GetComponentsInChildren<Transform>(true))
                if (child.name == "Prompt") child.gameObject.SetActive(false);

            if (close != null)
            {
                closeButton = BindClick(frameView, "Layer/Panel_12/Title/CloseBtn", () =>
                {
                    oneLevelFrame.SetVisible(false);
                    close();
                }, true);
            }
        }

        private void BindAudioControls()
        {
            musicMuted.onValueChanged.RemoveAllListeners();
            musicSlider.onValueChanged.RemoveAllListeners();
            effectsMuted.onValueChanged.RemoveAllListeners();
            effectsSlider.onValueChanged.RemoveAllListeners();
            musicMuted.onValueChanged.AddListener(value => SetMuted(true, value));
            musicSlider.onValueChanged.AddListener(value => SaveVolume(true, value));
            effectsMuted.onValueChanged.AddListener(value => SetMuted(false, value));
            effectsSlider.onValueChanged.AddListener(value => SaveVolume(false, value));
        }

        private void BindDisplayControls()
        {
            foreach (Dropdown.OptionData option in resolutionDropdown.options)
            {
                if (!TryParseResolution(option.text, out Vector2Int size))
                    throw new InvalidOperationException($"Settings resolution option is invalid: {option.text}");
                configuredResolutions.Add(size);
            }
            resolutionDropdown.onValueChanged.RemoveAllListeners();
            fullScreenToggle.onValueChanged.RemoveAllListeners();
            resolutionDropdown.onValueChanged.AddListener(_ => DisplaySelectionChanged());
            fullScreenToggle.onValueChanged.AddListener(_ => DisplaySelectionChanged());
            RefreshDisplayControls();
        }

        private void DisplaySelectionChanged()
        {
            setStatus("点击“应用显示”使更改生效");
        }

        private void RefreshDisplayControls()
        {
            Vector2Int display = GetCurrentDisplayResolution();
            Vector2Int selected = ReadDisplayPreferences(display, out bool fullScreen);
            PopulateResolutions(display, selected);
            fullScreenToggle.SetIsOnWithoutNotify(fullScreen);
        }

        private void PopulateResolutions(Vector2Int display, Vector2Int selected)
        {
            // The desktop size is also a valid borderless render size on non-standard monitors.
            var sizes = new HashSet<Vector2Int> { display, selected };
            foreach (Vector2Int size in configuredResolutions)
                if (size.x <= display.x && size.y <= display.y) sizes.Add(size);
            foreach (Resolution mode in Screen.resolutions)
            {
                if (mode.width >= 1280 && mode.width <= display.x && mode.height <= display.y
                    && mode.width * 9 == mode.height * 16)
                    sizes.Add(new Vector2Int(mode.width, mode.height));
            }

            resolutionOptions.Clear();
            resolutionOptions.AddRange(sizes);
            resolutionOptions.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
            resolutionDropdown.ClearOptions();
            resolutionDropdown.AddOptions(resolutionOptions.ConvertAll(size => $"{size.x} x {size.y}"));
            resolutionDropdown.SetValueWithoutNotify(resolutionOptions.IndexOf(selected));
            resolutionDropdown.RefreshShownValue();
        }

        private void SaveDisplaySelection()
        {
            if (displayPending || resolutionDropdown.value < 0 || resolutionDropdown.value >= resolutionOptions.Count)
                return;

            Vector2Int display = GetCurrentDisplayResolution();
            Vector2Int size = SelectedResolution;
            if (size.x > display.x || size.y > display.y)
            {
                // The window may have moved to a smaller monitor while the menu was open.
                PopulateResolutions(display, display);
                setStatus("屏幕已更换，请确认分辨率后重新应用");
                return;
            }
            bool fullScreen = fullScreenToggle.isOn;
            try
            {
                if (simulatePersistenceUnavailable)
                    throw new InvalidOperationException("simulated persistence unavailable");
                ApplyDisplay(size, fullScreen);
                displayPending = true;
                displayHost.StartCoroutine(ConfirmDisplay(size, fullScreen));
            }
            catch (Exception exception)
            {
                displayPending = false;
                LastFailure = "显示设置应用失败：" + exception.Message;
                setStatus(LastFailure);
            }
        }

        private System.Collections.IEnumerator ConfirmDisplay(Vector2Int size, bool fullScreen)
        {
            // SetResolution takes effect after the frame. Never persist a mode Windows rejected.
            float deadline = Time.realtimeSinceStartup + 2f;
            bool applied;
            do
            {
                yield return null;
                applied = Screen.width == size.x && Screen.height == size.y
                    && (Application.isEditor || Screen.fullScreen == fullScreen);
            } while (!applied && Time.realtimeSinceStartup < deadline);

            displayPending = false;
            if (!applied)
            {
                LastFailure = $"切换失败，当前为 {Screen.width} x {Screen.height}，请尝试其他分辨率";
                setStatus(LastFailure);
                yield break;
            }

            try
            {
                PlayerPrefs.SetInt(ResolutionWidthKey, size.x);
                PlayerPrefs.SetInt(ResolutionHeightKey, size.y);
                PlayerPrefs.SetInt(FullScreenKey, fullScreen ? 1 : 0);
                PlayerPrefs.SetInt(DisplayVersionKey, 1);
                PlayerPrefs.Save();
                LastFailure = string.Empty;
            }
            catch (Exception exception)
            {
                LastFailure = "显示设置保存失败：" + exception.Message;
            }
            setStatus(LastFailure.Length == 0
                ? $"已应用 {size.x} x {size.y}（{(fullScreen ? "全屏" : "窗口")}）"
                : LastFailure);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplySavedDisplayPreferencesOnLaunch()
        {
            if (Application.isBatchMode) return;
            if (Application.isEditor && !PlayerPrefs.HasKey(DisplayVersionKey)) return;
            Vector2Int size = ReadDisplayPreferences(GetCurrentDisplayResolution(), out bool fullScreen);
            ApplyDisplay(size, fullScreen);
        }

        private static void ApplyDisplay(Vector2Int size, bool fullScreen)
        {
            if (Application.isEditor)
                ApplyEditorGameViewResolution(size.x, size.y);
            else
                Screen.SetResolution(size.x, size.y, fullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        }

        private static void ApplyEditorGameViewResolution(int width, int height)
        {
#if UNITY_EDITOR
            Type runnerType = Type.GetType("ProjectX.Editor.BootstrapAppRunner, ProjectX.Editor")
                ?? Type.GetType("ProjectX.Editor.BootstrapAppRunner, Assembly-CSharp-Editor");
            System.Reflection.MethodInfo method = runnerType?.GetMethod(
                "ApplyPlayerSelectedGameViewResolution",
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            method?.Invoke(null, new object[] { width, height });
#endif
        }

        private static Vector2Int ReadDisplayPreferences(Vector2Int display, out bool fullScreen)
        {
            // Legacy settings persisted the window-derived size, even when a switch failed.
            fullScreen = true;
            if (PlayerPrefs.GetInt(DisplayVersionKey, 0) != 1) return display;
            int width = PlayerPrefs.GetInt(ResolutionWidthKey, 0);
            int height = PlayerPrefs.GetInt(ResolutionHeightKey, 0);
            if (width < Mathf.Min(1280, display.x) || height < Mathf.Min(720, display.y)
                || width > display.x || height > display.y) return display;
            fullScreen = PlayerPrefs.GetInt(FullScreenKey, 1) != 0;
            return new Vector2Int(width, height);
        }

        private static Vector2Int GetCurrentDisplayResolution()
        {
            DisplayInfo monitor = Screen.mainWindowDisplayInfo;
            if (monitor.width > 0 && monitor.height > 0)
                return new Vector2Int(monitor.width, monitor.height);
            Resolution current = Screen.currentResolution;
            if (current.width > 0 && current.height > 0)
                return new Vector2Int(current.width, current.height);
            return new Vector2Int(Mathf.Max(1, Screen.width), Mathf.Max(1, Screen.height));
        }

        private static bool TryParseResolution(string value, out Vector2Int resolution)
        {
            resolution = default;
            if (string.IsNullOrWhiteSpace(value)) return false;
            string[] parts = value.Split(new[] { 'x', 'X', '×' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2
                || !int.TryParse(parts[0].Trim(), out int width)
                || !int.TryParse(parts[1].Trim(), out int height)
                || width <= 0 || height <= 0) return false;
            resolution = new Vector2Int(width, height);
            return true;
        }

        private void RefreshLanguage()
        {
            int count=LanguageCatalog.Modes.Length;
            if (languageDropdown.options.Count != count)
            {
                languageDropdown.ClearOptions();
                var names=new List<string>(count);
                for (int i=0;i<count;i++) names.Add(LanguageCatalog.Option(i));
                languageDropdown.AddOptions(names);
            }
            else for (int i=0;i<count;i++) languageDropdown.options[i].text=LanguageCatalog.Option(i);
            languageDropdown.SetValueWithoutNotify(GameLanguage.Selection);
            languageDropdown.RefreshShownValue();
        }

        private void ChangeLanguage(int index)
        {
            if (refreshing) return;
            try { GameLanguage.Select(index); }
            catch (PlayerPrefsException exception)
            {
                LastFailure = "语言设置保存失败：" + exception.Message;
                setStatus(LastFailure);
            }
            RefreshLanguage();
        }

        private void LoadValues()
        {
            refreshing = true;
            RefreshLanguage();
            bool musicClosed = PlayerPrefs.GetInt(MusicClosedKey, 0) != 0;
            bool effectsClosed = PlayerPrefs.GetInt(EffectsClosedKey, 0) != 0;
            float music = NormalizeVolume(PlayerPrefs.GetFloat(MusicVolumeKey, 1f));
            float effects = NormalizeVolume(PlayerPrefs.GetFloat(EffectsVolumeKey, 1f));
            musicMuted.SetIsOnWithoutNotify(musicClosed);
            effectsMuted.SetIsOnWithoutNotify(effectsClosed);
            musicSlider.SetValueWithoutNotify((musicClosed ? 0f : music) * 100f);
            effectsSlider.SetValueWithoutNotify((effectsClosed ? 0f : effects) * 100f);
            musicSlider.interactable = !musicClosed;
            effectsSlider.interactable = !effectsClosed;
            refreshing = false;
            ApplyAudio(musicClosed ? 0f : music, effectsClosed ? 0f : effects);
        }

        private void SetMuted(bool musicChannel, bool muted)
        {
            if (refreshing) return;
            Slider slider = musicChannel ? musicSlider : effectsSlider;
            slider.interactable = !muted;
            refreshing = true;
            slider.SetValueWithoutNotify(muted ? 0f : 100f);
            refreshing = false;
            string closedKey = musicChannel ? MusicClosedKey : EffectsClosedKey;
            string volumeKey = musicChannel ? MusicVolumeKey : EffectsVolumeKey;
            SavePreferences(closedKey, muted, volumeKey, slider.value / 100f);
            ApplyAudio(musicMuted.isOn ? 0f : MusicVolume, effectsMuted.isOn ? 0f : EffectsVolume);
        }

        private void SaveVolume(bool musicChannel, float percent)
        {
            if (refreshing) return;
            float volume = Mathf.Clamp(percent, 0f, 100f) / 100f;
            string volumeKey = musicChannel ? MusicVolumeKey : EffectsVolumeKey;
            if (!SavePreferences(null, false, volumeKey, volume)) return;
            ApplyAudio(musicMuted.isOn ? 0f : MusicVolume, effectsMuted.isOn ? 0f : EffectsVolume);
        }

        private bool SavePreferences(string closedKey, bool closed, string volumeKey, float volume)
        {
            try
            {
                if (simulatePersistenceUnavailable) throw new InvalidOperationException("simulated persistence unavailable");
                if (!string.IsNullOrEmpty(closedKey)) PlayerPrefs.SetInt(closedKey, closed ? 1 : 0);
                PlayerPrefs.SetFloat(volumeKey, NormalizeVolume(volume));
                PlayerPrefs.Save();
                LastFailure = string.Empty;
                return true;
            }
            catch (Exception exception)
            {
                LastFailure = "设置保存失败：" + exception.Message;
                setStatus(LastFailure);
                return false;
            }
        }

        private bool ApplyAudio(float music, float effects)
        {
            try
            {
                if (simulateAudioUnavailable) throw new InvalidOperationException("simulated audio service unavailable");
                AppliedMusicVolume = Mathf.Clamp01(music);
                AppliedEffectsVolume = Mathf.Clamp01(effects);
                foreach (AudioSource source in UnityEngine.Object.FindObjectsOfType<AudioSource>(true))
                {
                    string token = (source.name + " " + source.gameObject.name).ToLowerInvariant();
                    source.volume = token.Contains("music") || token.Contains("bgm")
                        ? AppliedMusicVolume : AppliedEffectsVolume;
                }
                LastFailure = string.Empty;
                return true;
            }
            catch (Exception exception)
            {
                LastFailure = "音频应用失败：" + exception.Message;
                setStatus(LastFailure);
                return false;
            }
        }

        private Button BindFrameButton(string path, Action action, bool interactable)
        {
            GameObject node = ResolveNode(frameView, path);
            if (node == null) throw new InvalidOperationException("Settings frame node was not found: " + path);
            Button button = EnsureButton(node.transform);
            button.onClick.RemoveAllListeners();
            button.interactable = interactable;
            if (action != null) button.onClick.AddListener(() => action());
            return button;
        }

        private static Button EnsureButton(Transform target)
        {
            Button button = target.GetComponent<Button>();
            if (button == null)
            {
                button = target.gameObject.AddComponent<Button>();
                button.targetGraphic = target.GetComponent<Graphic>();
            }
            return button;
        }

        private static void SetTab(Transform tab, string value, bool selected)
        {
            Transform normalLabel = tab.Find("BtnName");
            SetText(normalLabel, value);
            if (normalLabel != null) normalLabel.gameObject.SetActive(!selected);
            SetText(tab.Find("ChooseBg/BtnName"), value);
            Transform choose = tab.Find("ChooseBg");
            if (choose != null) choose.gameObject.SetActive(selected);
            Image background = tab.GetComponent<Image>();
            if (background != null) background.color = selected ? Color.white : new Color(1f, 1f, 1f, 0f);
        }

        private static void ConfigureSlider(Slider slider)
        {
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.wholeNumbers = false;
            if (slider.handleRect != null)
            {
                Image handleImage = slider.handleRect.GetComponent<Image>();
                Vector2 nativeSize = handleImage != null && handleImage.sprite != null
                    ? handleImage.sprite.rect.size
                    : new Vector2(36f, 38f);
                slider.handleRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, nativeSize.x);
                slider.handleRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, nativeSize.y);
            }
            ColorBlock colors = slider.colors;
            colors.disabledColor = Color.white;
            slider.colors = colors;
        }

        private static float NormalizeVolume(float value) =>
            float.IsNaN(value) || float.IsInfinity(value) || value < 0f || value > 1f ? 1f : value;

        private static string FormatCurrency(long value) =>
            value >= 10000 && value % 10000 == 0 ? $"{value / 10000}万" : value.ToString();

        private static void SetText(UnityUiView target, string path, string value) =>
            SetText(ResolveNode(target, path)?.transform, value);

        private static void SetActive(UnityUiView target, string path, bool active)
        {
            GameObject node = ResolveNode(target, path);
            if (node != null) node.SetActive(active);
        }

        private static void SetText(Transform target, string value)
        {
            if (target == null) return;
            Text legacy = target.GetComponent<Text>();
            TMP_Text tmp = target.GetComponent<TMP_Text>();
            if (legacy != null) legacy.text = value ?? string.Empty;
            if (tmp != null) tmp.text = value ?? string.Empty;
        }

        private static string ReadText(UnityUiView target, string path)
        {
            Transform node = ResolveNode(target, path)?.transform;
            if (node == null) return string.Empty;
            Text legacy = node.GetComponent<Text>();
            TMP_Text tmp = node.GetComponent<TMP_Text>();
            return legacy != null ? legacy.text : tmp != null ? tmp.text : string.Empty;
        }

        private static T Require<T>(UnityUiView target, string path) where T : Component
        {
            GameObject node = ResolveNode(target, path);
            T component = node != null ? node.GetComponent<T>() : null;
            if (component == null)
                throw new InvalidOperationException($"Settings component {typeof(T).Name} was not found: {path}");
            return component;
        }

        private static Button BindClick(UnityUiView target, string path, Action callback,
            bool addButtonIfMissing = false) =>
            target.BindClickNode(ResolveNode(target, path), callback, addButtonIfMissing, path);

        private static GameObject ResolveNode(UnityUiView target, string path)
        {
            if (target == null) return null;
            if (path == "Layer/Panel/BtnList/Btn_5"
                || path == "Layer/Panel/BtnList/Btn_6"
                || path == "Layer/Panel/SystemBg/Options/CheckBox_1"
                || path == "Layer/Panel/SystemBg/Options/Resolution/Dropdown"
                || path == "Layer/Panel/SystemBg/Options/Resolution/FullScreen")
            {
                SettingsPageReferences refs = target.GameObject.GetComponent<SettingsPageReferences>();
                if (refs == null) throw new InvalidOperationException("SystemLayer native references are missing.");
                GameObject native = path == "Layer/Panel/BtnList/Btn_5" ? refs.ActivationButton
                    : path == "Layer/Panel/BtnList/Btn_6" ? refs.SaveDisplayButton
                    : path == "Layer/Panel/SystemBg/Options/CheckBox_1" ? refs.MusicToggle
                    : path == "Layer/Panel/SystemBg/Options/Resolution/Dropdown" ? refs.ResolutionDropdown
                    : refs.FullScreenToggle;
                return native ?? throw new InvalidOperationException("SystemLayer native reference is missing: " + path);
            }

            return target.FindNode(path);
        }

    }
}
