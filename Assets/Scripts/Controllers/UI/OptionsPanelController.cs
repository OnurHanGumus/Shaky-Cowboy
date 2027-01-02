using Enums;
using Signals;
using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class OptionsPanelController : MonoBehaviour
{
    #region Self Variables
    #region Injected Variables
    [Inject] private UISignals _uiSignals { get; set; }
    [Inject] private SaveGameCommand _saveCommand { get; set; }
    [Inject] private LoadGameDataCommand _loadCommand { get; set; }
    [Inject] private IHaptic _haptic { get; set; }
    [Inject] private AdConsentManager _adConsentManager { get; set; }
    [Inject] private AdSignals _adSignals { get; set; }
    #endregion

    #region Public Variables
    #endregion
    #region SerializeField Variables
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private Toggle hapticsToggle;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Button lowQualityButton;
    [SerializeField] private Button mediumQualityButton;
    [SerializeField] private Button highQualityButton;
    [SerializeField] private Button sourcesButton;
    [SerializeField] private Button privacyOptionsButton;
    #endregion
    #endregion

    private void OnEnable()
    {
        _adSignals.onPrivacyOptionsAvailabilityChanged += RefreshPrivacyOptionsButton;
    }

    private void OnDisable()
    {
        _adSignals.onPrivacyOptionsAvailabilityChanged -= RefreshPrivacyOptionsButton;
    }

    private void Start()
    {
        InitializeQuality();

        soundToggle.SetIsOnWithoutNotify(_loadCommand.OnLoadGameData<int>(SaveDataEnums.Music) == 1);
        SetAudioSource();

        hapticsToggle.SetIsOnWithoutNotify(_haptic.HapticMode == 1);
        hapticsToggle.onValueChanged.AddListener(OnHapticsValueChanged);

        sourcesButton.onClick.AddListener(OpenSourcesPanel);

        privacyOptionsButton.onClick.AddListener(OnPrivacyOptionsClicked);
        RefreshPrivacyOptionsButton(_adConsentManager.IsPrivacyOptionsRequired);
    }

    private void InitializeQuality()
    {
        var savedProfile = _loadCommand.OnLoadGameData<string>(SaveDataEnums.GraphicsQuality);
        int level = Array.IndexOf(QualitySettings.names, savedProfile);
        if (level >= 0 && level != QualitySettings.GetQualityLevel())
            QualitySettings.SetQualityLevel(level, true);

        lowQualityButton.onClick.AddListener(() => SelectQuality("Low"));
        mediumQualityButton.onClick.AddListener(() => SelectQuality("Medium"));
        highQualityButton.onClick.AddListener(() => SelectQuality("High"));
        RefreshQualityButtons();
    }

    private void SelectQuality(string profile)
    {
        int level = Array.IndexOf(QualitySettings.names, profile);
        if (level < 0) return;

        QualitySettings.SetQualityLevel(level, true);
        RefreshQualityButtons();
        _saveCommand.OnSaveData(SaveDataEnums.GraphicsQuality, profile);
        _haptic.CheckBeforePlay(HapticEnums.ToggleSwitch);
    }

    private void RefreshQualityButtons()
    {
        string activeProfile = QualitySettings.names[QualitySettings.GetQualityLevel()];
        lowQualityButton.interactable = activeProfile != "Low";
        mediumQualityButton.interactable = activeProfile != "Medium";
        highQualityButton.interactable = activeProfile != "High";
    }

    public void OnValueChanged()
    {
        _saveCommand.OnSaveData<int>(SaveDataEnums.Music, soundToggle.isOn ? 1 : 0);
        SetAudioSource();
        _haptic.CheckBeforePlay(HapticEnums.ToggleSwitch);
    }

    private void OnHapticsValueChanged(bool isOn)
    {
        _haptic.HapticMode = isOn ? 1 : 0;
        if (isOn) _haptic.CheckBeforePlay(HapticEnums.ToggleSwitch);
    }

    private void RefreshPrivacyOptionsButton(bool isRequired)
    {
        privacyOptionsButton.gameObject.SetActive(isRequired);
    }

    private void OnPrivacyOptionsClicked()
    {
        _haptic.CheckBeforePlay(HapticEnums.Click);
        privacyOptionsButton.interactable = false;
        _adConsentManager.ShowPrivacyOptionsForm(_ =>
        {
            privacyOptionsButton.interactable = true;
            RefreshPrivacyOptionsButton(_adConsentManager.IsPrivacyOptionsRequired);
        });
    }

    public void OpenSourcesPanel()
    {
        _haptic.CheckBeforePlay(HapticEnums.Click);
        _uiSignals.onClosePanel.Invoke(UIPanels.OptionsPanel);
        _uiSignals.onOpenPanel.Invoke(UIPanels.SourcesPanel);
    }

    public void CloseOptionsPanel()
    {
        _haptic.CheckBeforePlay(HapticEnums.Click);
        _uiSignals.onClosePanel?.Invoke(UIPanels.OptionsPanel);
    }

    private void SetAudioSource()
    {
        audioSource.mute = !soundToggle.isOn;
    }
}
