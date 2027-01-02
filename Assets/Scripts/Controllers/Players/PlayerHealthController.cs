using Enums;
using Signals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

class PlayerHealthController : MonoBehaviour
{
    public float CurrentHealth = 100;
    [Inject] private PlayerSettings _settings { get; set; }
    [Inject] private PlayerSignals PlayerSignals { get; set; }
    [Inject] private CoreGameSignals CoreGameSignals { get; set; }
    [Inject] protected IHaptic _haptic { get; set; }

    [SerializeField] private HealthBarManager healthBarManager;
    private bool _isLevelSuccessful = false;

    #region Event Subscription
    protected void OnEnable()
    {
        SubscribeEvents();
        UpdateHealth();

    }

    protected void SubscribeEvents()
    {
        PlayerSignals.onHitted += OnHitted;
        CoreGameSignals.onLevelSuccessful += OnLevelSuccessful;
        CoreGameSignals.onRestart += OnRestart;
        CoreGameSignals.onUpgradePurchasedEnded += OnUpgradePurchased;

    }

    private void OnUpgradePurchased(UpgradeEnums upgradeEnum)
    {
        UpdateHealth();
    }

    protected void UnSubscribeEvents()
    {
        PlayerSignals.onHitted -= OnHitted;
        CoreGameSignals.onLevelSuccessful -= OnLevelSuccessful;
        CoreGameSignals.onRestart -= OnRestart;
        CoreGameSignals.onUpgradePurchasedEnded -= OnUpgradePurchased;

    }

    private void OnDisable()
    {
        UnSubscribeEvents();
    }
    #endregion

    private void UpdateHealth()
    {
        CurrentHealth = (int)_settings.Settings[UpgradeEnums.HealthUpgrade];
        healthBarManager.InitHealthValue((int)CurrentHealth);
    }

    public void OnHitted(float value, StickmanBodyPartEnums bodyPart)
    {
        if (_isLevelSuccessful || CurrentHealth <= 0)
        {
            return;
        }
        CurrentHealth -= value;
        if (CurrentHealth <= 0)
        {
            PlayerSignals.onDie?.Invoke(bodyPart);
            CoreGameSignals.onLevelFailed?.Invoke();
            _haptic.CheckBeforePlay(HapticEnums.Die);

        }
        else
        {
            _haptic.CheckBeforePlay(bodyPart == StickmanBodyPartEnums.Head
                ? HapticEnums.PlayerCriticalHit
                : HapticEnums.PlayerHit);
        }

        ChangeHealthBar();
    }

    private void ChangeHealthBar()
    {
        healthBarManager.ChangeHealthbar((int)CurrentHealth);
    }

    public void OnLevelSuccessful()
    {
        _isLevelSuccessful = true;
    }

    protected void OnRestart()
    {
        _isLevelSuccessful = false;
        CurrentHealth = (int)_settings.Settings[UpgradeEnums.HealthUpgrade];
    }
}
