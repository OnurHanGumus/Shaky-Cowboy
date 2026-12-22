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
    #endregion

    #region Public Variables
    #endregion
    #region SerializeField Variables
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Button lowQualityButton;
    [SerializeField] private Button mediumQualityButton;
    [SerializeField] private Button highQualityButton;
    #endregion
    #region Private Variables
    private bool _audioSourceActiveness;
    #endregion
    #endregion

    private void Start()
    {
        InitializeQuality();

        if (!_loadCommand.CheckIfKeyInitialized(SaveDataEnums.Music))
        {
            _saveCommand.OnSaveData<int>(SaveDataEnums.Music, 1);
        }

        _audioSourceActiveness = _loadCommand.OnLoadGameData<int>(SaveDataEnums.Music) == 1;
        soundToggle.isOn = _audioSourceActiveness;
        SetAudioSource();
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
        _audioSourceActiveness = !_audioSourceActiveness;
        SetAudioSource();
    }

    public void CloseOptionsPanel()
    {
        _uiSignals.onClosePanel?.Invoke(UIPanels.OptionsPanel);
    }

    private void SetAudioSource()
    {
        audioSource.mute = !_audioSourceActiveness;
    }
}
