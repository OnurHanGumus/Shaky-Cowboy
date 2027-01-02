using System;
using Zenject;
using UnityEngine;

class UpgradeButtonController : IInitializable, IDisposable
{
    [Inject] protected CoreGameSignals _coreGameSignals { get; set; }
    [Inject] protected UpgradeButtonInternalSignals _internalSignals { get; set; }
    [Inject] protected UpgradeButtonModel _model { get; set; }
    [Inject] private LoadGameDataCommand _loadCommand { get; set; }
    [Inject] private SaveGameCommand _saveCommand { get; set; }
    [Inject] private UpgradeSettings _upgradeSettings { get; set; }
    [Inject] private ScoreSignals _scoreSignals { get; set; }
    [Inject] private IApprovement _approvement { get; set; }
    [Inject] private PlayerSettings _playerSettings { get; set; }
    [Inject] private AudioSignals _audioSignals { get; set; }
    [Inject] private IHaptic _haptic { get; set; }

    private int _upgradeIdTemp = 0;

    public void Initialize()
    {
        SubscribeEvents();
        UpdateTexts();
    }

    public void Dispose()
    {
        _internalSignals.onButtonClicked -= Upgrade;
        _scoreSignals.onAmountChanged -= OnMoneyChanged;
        _scoreSignals.onBalanceSaved -= OnMoneyChanged;
        _coreGameSignals.onStorePanelClicked -= RefreshAffordability;
    }

    private void SubscribeEvents()
    {
        _internalSignals.onButtonClicked += Upgrade;
        _scoreSignals.onAmountChanged += OnMoneyChanged;
        _scoreSignals.onBalanceSaved += OnMoneyChanged;
        _coreGameSignals.onStorePanelClicked += RefreshAffordability;
    }

    private void OnMoneyChanged(int _)
    {
        RefreshAffordability();
    }

    private void Upgrade(int upgradeId) //button
    {
        //checks  if it fully upgraded
        //if not, checks if player has enough money
        //if he has, lowers money, increases its level and fires onUpgradePurchased signal
        _upgradeIdTemp = upgradeId;
        int currentLevel = _loadCommand.OnLoadGameData<int>(_model.SaveDataEnum);
        if (currentLevel >= _upgradeSettings.Skills[_model.UpgradeEnum].Count)
        {
            return;
        }
        int currentMoney = _scoreSignals.onGetMoney();
        int price = _upgradeSettings.Skills[_model.UpgradeEnum][currentLevel].UpgradePrices;
        if (currentMoney < price)
        {
            _audioSignals.onPlaySound.Invoke(Enums.AudioSoundEnums.HitReplaceable);
            _haptic.CheckBeforePlay(HapticEnums.UpgradeUnaffordable);
            _internalSignals.onUnaffordableClicked.Invoke();
            return;
        }

        _audioSignals.onPlaySound.Invoke(Enums.AudioSoundEnums.Click);
        _haptic.CheckBeforePlay(HapticEnums.Click);
        _approvement.SetApprovementCondition(price, UpgradeProcess);
    }

    private void UpgradeProcess()
    {
        int currentLevel = _loadCommand.OnLoadGameData<int>(_model.SaveDataEnum);
        int price = _upgradeSettings.Skills[_model.UpgradeEnum][currentLevel].UpgradePrices;
        _scoreSignals.onAmountChanged?.Invoke(-price);
        _saveCommand.OnSaveData<int>(_model.SaveDataEnum, ++currentLevel);
        _coreGameSignals.onUpgradePurchased?.Invoke((UpgradeEnums)_upgradeIdTemp, currentLevel);
        _audioSignals.onPlaySound?.Invoke(Enums.AudioSoundEnums.Buy);
        bool maxed = currentLevel >= _upgradeSettings.Skills[_model.UpgradeEnum].Count;
        _haptic.CheckBeforePlay(maxed ? HapticEnums.UpgradeMaxed : HapticEnums.UpgradePurchased);

        UpdateTexts();
        _internalSignals.onUpgradeSucceeded.Invoke();
    }

    private void UpdateTexts()
    {
        int currentLevel = _loadCommand.OnLoadGameData<int>(_model.SaveDataEnum);
        int abilityMaxLevel = _upgradeSettings.Skills[_model.UpgradeEnum].Count;
        _model.LevelText.SetText("LEVEL {0} / {1}", currentLevel, abilityMaxLevel);

        if (currentLevel < abilityMaxLevel)
        {
            var next = _upgradeSettings.Skills[_model.UpgradeEnum][currentLevel];
            _model.PriceText.text = next.UpgradePrices.ToString();
            float value = currentLevel == 0 ? _playerSettings.Settings[_model.UpgradeEnum]
                : _upgradeSettings.Skills[_model.UpgradeEnum][currentLevel - 1].UpgradeValue;
            _model.DescriptionText.text = $"{FormatValue(value)}  <size=75%>to</size>  {FormatValue(next.UpgradeValue)}";
        }
        else
        {
            _model.PriceText.text = "MAX";
            var priceInset = (RectTransform)_model.PriceText.transform.parent.Find("Price inset");
            _model.PriceText.rectTransform.anchoredPosition = new Vector2(priceInset.anchoredPosition.x, _model.PriceText.rectTransform.anchoredPosition.y);
            var coin = _model.PriceText.GetComponentInChildren<UnityEngine.UI.Image>();
            if (coin) coin.enabled = false;
            _model.DescriptionText.text = FormatValue(_upgradeSettings.Skills[_model.UpgradeEnum][currentLevel - 1].UpgradeValue);
        }

        RefreshAffordability();
    }

    private void RefreshAffordability()
    {
        int currentLevel = _loadCommand.OnLoadGameData<int>(_model.SaveDataEnum);
        int abilityMaxLevel = _upgradeSettings.Skills[_model.UpgradeEnum].Count;
        if (currentLevel >= abilityMaxLevel)
        {
            _internalSignals.onAffordabilityChanged.Invoke(false, true);
            return;
        }

        int price = _upgradeSettings.Skills[_model.UpgradeEnum][currentLevel].UpgradePrices;
        bool affordable = _scoreSignals.onGetMoney() >= price;
        _internalSignals.onAffordabilityChanged.Invoke(affordable, false);
    }

    private string FormatValue(float value)
    {
        if (_model.UpgradeEnum == UpgradeEnums.FocusUpgrade)
            return $"{value:0.##}s";
        bool multiplier = _model.UpgradeEnum == UpgradeEnums.ReloadSpeedUpgrade ||
                          _model.UpgradeEnum == UpgradeEnums.DamageMultiplierUpgrade;
        return multiplier ? $"{value:0.##}x" : $"{value:0.##}";
    }
}
