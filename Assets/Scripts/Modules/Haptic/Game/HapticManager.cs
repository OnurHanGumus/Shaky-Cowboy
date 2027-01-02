using System;
using System.Collections.Generic;
using Components.Enemies;
using Controllers;
using RichTap.Common;
using RichTap.Source;
using Signals;
using UnityEngine;
using Zenject;

public class HapticManager : IHaptic, IInitializable, IDisposable
{
    private readonly RichtapPresetEffect _preset = new RichtapPresetEffect();
    private readonly Dictionary<HapticEnums, float> _lastPlayedTimes = new Dictionary<HapticEnums, float>();

    [Inject] private HapticSettings _hapticSettings { get; set; }
    [Inject] private SaveGameCommand _saveCommand { get; set; }
    [Inject] private LoadGameDataCommand _loadCommand { get; set; }
    [Inject] private PlayerSignals _playerSignals { get; set; }
    [Inject] private LevelSignals _levelSignals { get; set; }
    [Inject] private BountyService _bounties { get; set; }

    private int _hapticMode = 1;
    private int _lastFrame = -1;
    private int _lastFramePriority = int.MinValue;

    public int HapticMode
    {
        get => _hapticMode;
        set
        {
            _hapticMode = value;
            _saveCommand.OnSaveData(SaveDataEnums.Haptics, _hapticMode);
            if (_hapticMode == 0)
            {
                _preset.Stop();
            }
        }
    }

    public void Play()
    {
        _preset.Play();
    }

    public void SetAmplitude(float value)
    {
        _preset.SetAmplitude((int)value);
    }

    public void SetPreset(RichtapPreset value)
    {
        _preset.SetPreset(value);
    }

    public void CheckBeforePlay(HapticEnums hapticEnum)
    {
        if (_hapticMode == 0)
        {
            return;
        }

        Haptic config = _hapticSettings.HapticDictionary[hapticEnum];
        float now = Time.unscaledTime;
        if (config.Cooldown > 0f &&
            _lastPlayedTimes.TryGetValue(hapticEnum, out float lastPlayed) &&
            now - lastPlayed < config.Cooldown)
        {
            return;
        }

        int frame = Time.frameCount;
        if (frame == _lastFrame && config.Priority < _lastFramePriority)
        {
            return;
        }

        _lastFrame = frame;
        _lastFramePriority = config.Priority;
        _lastPlayedTimes[hapticEnum] = now;
        PlayArrangements(config);
    }

    public void PlayArrangements(HapticEnums hapticEnum)
    {
        PlayArrangements(_hapticSettings.HapticDictionary[hapticEnum]);
    }

    private void PlayArrangements(Haptic config)
    {
        int amplitude = Mathf.Clamp((int)config.Amplitude, RichtapEffect.MIN_AMPLITUDE, RichtapEffect.MAX_AMPLITUDE);
        if (config.UseClip)
        {
            RichtapClipEffect.BuildEffect(config.Clip, amplitude, config.Frequency, loopCount: 0).Play();
            return;
        }

        _preset.SetAmplitude(amplitude);
        _preset.SetPreset(config.Preset);
        Play();
    }

    public void Initialize()
    {
        _hapticMode = _loadCommand.OnLoadGameData<int>(SaveDataEnums.Haptics);
        _playerSignals.onEnemyShooted += OnEnemyShooted;
        _playerSignals.onHeadshot += OnHeadshot;
        _playerSignals.onReload += OnReload;
        _playerSignals.onReloaded += OnReloaded;
        _levelSignals.onEnemyDied += OnEnemyDied;
        _levelSignals.onLastEnemyDied += OnLastEnemyDied;
    }

    public void Dispose()
    {
        _playerSignals.onEnemyShooted -= OnEnemyShooted;
        _playerSignals.onHeadshot -= OnHeadshot;
        _playerSignals.onReload -= OnReload;
        _playerSignals.onReloaded -= OnReloaded;
        _levelSignals.onEnemyDied -= OnEnemyDied;
        _levelSignals.onLastEnemyDied -= OnLastEnemyDied;
    }

    private void OnEnemyShooted(IAttackable target)
    {
        if (target is EnemyPhysicsController enemy && enemy.IsLiveHead)
        {
            return;
        }

        CheckBeforePlay(HapticEnums.EnemyBodyHit);
    }

    private void OnHeadshot(int bonus)
    {
        CheckBeforePlay(HapticEnums.EnemyHeadshot);
    }

    private void OnReload()
    {
        CheckBeforePlay(HapticEnums.ReloadStart);
    }

    private void OnReloaded()
    {
        CheckBeforePlay(HapticEnums.ReloadComplete);
    }

    private void OnEnemyDied(Transform diedEnemy)
    {
        CheckBeforePlay(HapticEnums.EnemyKilled);
    }

    private void OnLastEnemyDied(Transform diedEnemy)
    {
        CheckBeforePlay(_bounties.InHunt ? HapticEnums.BossFinalKill : HapticEnums.FinalKill);
    }
}
