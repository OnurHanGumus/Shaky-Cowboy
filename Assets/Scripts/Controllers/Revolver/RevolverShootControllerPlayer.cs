using Signals;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Enums;
using System.Threading.Tasks;

public class RevolverShootControllerPlayer : RevolverShootControllerAbs, IGun
{
    #region Self Variables
    #region Inject Variables
    [Inject] private PlayerSignals PlayerSignals { get; set; }
    [Inject] private PlayerSettings _settings { get; set; }
    #endregion
    #region Public Variables
    #endregion
    #region Serializefield Variables

    #endregion
    #region Private Variables
    private Transform _grip;
    private Vector3 _restPosition;
    private Quaternion _restRotation;
    private float _kickStart = -1f;
    private float _reloadDuration;
    #endregion
    #region Properties
    protected override float DamageMultiplier => _settings.Settings[UpgradeEnums.DamageMultiplierUpgrade];
    #endregion
    #endregion
    private void OnEnable()
    {
        _grip = bulletPointTransform.parent;
        _restPosition = _grip.localPosition;
        _restRotation = _grip.localRotation;
        SubscribeEvents();

        RecalculateData();
    }

    public void SubscribeEvents()
    {
        _coreGameSignals.onPlay += OnPlay;
        _coreGameSignals.onRestart += ResetKick;
    }

    private void OnDisable()
    {
        _coreGameSignals.onPlay -= OnPlay;
        _coreGameSignals.onRestart -= ResetKick;
        ResetKick();
    }

    private void ResetKick()
    {
        _kickStart = -1f;
        _grip.SetLocalPositionAndRotation(_restPosition, _restRotation);
    }

    private void Update()
    {
        if (_kickStart < 0f) return;
        float t = (Time.unscaledTime - _kickStart) / 0.18f;
        if (t >= 1f)
        {
            ResetKick();
            return;
        }
        float kick = t < 0.16f ? t / 0.16f : Mathf.Pow((1f - t) / 0.84f, 2f);
        _grip.SetLocalPositionAndRotation(_restPosition - Vector3.forward * (0.095f * kick),
            _restRotation * Quaternion.Euler(-17f * kick, 0, 0));
    }

    public override void OnShoot()
    {
        if (_isReloading) return;
        // The mesh and hand targets kick together. Always fire from the original muzzle.
        ResetKick();
        base.OnShoot();
        _kickStart = Time.unscaledTime;
        PlayerSignals.onShoot?.Invoke();
        PlayerSignals.onAmmoChanged?.Invoke(CurrentBulletCount - 1, AmmoCapacity, 0f);
        _haptic.CheckBeforePlay(HapticEnums.Fire);
    }

    public override void OnDie(StickmanBodyPartEnums bodyPart)
    {
        base.OnDie(bodyPart);
        _isDied = true;
        StopAllCoroutines();
    }

    public override void Reload()
    {
        StartCoroutine(ReloadCoroutine());
    }

    public override IEnumerator ReloadCoroutine()
    {
        if (!_isReloading)
        {
            _isReloading = true;
            RevolverOnHand();
            _audioSignals.onPlaySound?.Invoke(AudioSoundEnums.ReloadStart);

            PlayerSignals.onReload?.Invoke();
            PlayerSignals.onAmmoChanged?.Invoke(0, AmmoCapacity, _reloadDuration);
            yield return wait2_4f;
            _audioSignals.onPlaySound?.Invoke(AudioSoundEnums.ReloadEnd);

            SetRevolverPosition();

            yield return wait0_5f;
            _isReloading = false;
            CurrentBulletCount = AmmoCapacity;
            PlayerSignals.onAmmoChanged?.Invoke(CurrentBulletCount, AmmoCapacity, 0f);
            PlayerSignals.onReloaded?.Invoke();
        }

    }

    private void OnPlay()
    {
        RecalculateData();
        PlayerSignals.onAmmoChanged?.Invoke(CurrentBulletCount, AmmoCapacity, 0f);
    }

    protected void RecalculateData()
    {
        float speed = _settings.Settings[UpgradeEnums.ReloadSpeedUpgrade];
        _reloadDuration = (2.4f + 0.5f) / speed;
        wait2_4f = new WaitForSeconds(2.4f / speed);
        wait0_5f = new WaitForSeconds(0.5f / speed);
        AmmoCapacity = (int)_settings.Settings[UpgradeEnums.MagazineCapacityUpgrade];
        CurrentBulletCount = AmmoCapacity;
    }
}
