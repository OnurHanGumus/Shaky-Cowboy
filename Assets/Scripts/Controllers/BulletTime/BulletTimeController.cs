using System.Collections;
using Components.Enemies;
using Data.MetaData;
using DG.Tweening;
using Signals;
using UnityEngine;
using Zenject;

class BulletTimeController : MonoBehaviour
{
    [Inject] private CoreGameSignals _coreGameSignals { get; set; }
    [Inject] private PlayerSignals _player { get; set; }
    [Inject] private LevelSignals _levelSignals { get; set; }
    [Inject] private PlayerSettings _playerSettings { get; set; }
    [Inject] private BulletTimeSettings _settings { get; set; }
    [Inject] private IHaptic _haptic { get; set; }

    [SerializeField] private SpriteRenderer skyFader, groundFader;

    private bool _isBulletTimeActivated;
    private float _duelScale = 1f;
    private float _stopUntil;
    private float _focus = 1f;
    private float _regenResumeTime;
    private bool _inDuel;
    private bool _finishing;
    private bool _wasPaused;
    private bool _wasReady;

    private void OnEnable()
    {
        _coreGameSignals.onPlay += OnPlay;
        _coreGameSignals.onBulletTimeActivated += Toggle;
        _coreGameSignals.onLevelFailed += OnReset;
        _coreGameSignals.onLevelSuccessful += Finish;
        _coreGameSignals.isBulletTimeActivated += IsBulletTimeActivated;
        _coreGameSignals.onRestart += OnReset;
        _player.onEnemyShooted += OnEnemyHit;
        _player.onHeadshot += OnHeadshot;
        _levelSignals.onEnemyDied += OnEnemyKilled;
    }

    private void OnDisable()
    {
        _coreGameSignals.onPlay -= OnPlay;
        _coreGameSignals.onBulletTimeActivated -= Toggle;
        _coreGameSignals.onLevelFailed -= OnReset;
        _coreGameSignals.onLevelSuccessful -= Finish;
        _coreGameSignals.isBulletTimeActivated -= IsBulletTimeActivated;
        _coreGameSignals.onRestart -= OnReset;
        _player.onEnemyShooted -= OnEnemyHit;
        _player.onHeadshot -= OnHeadshot;
        _levelSignals.onEnemyDied -= OnEnemyKilled;
        StopAllCoroutines();
        Time.timeScale = 1f;
    }

    private bool IsBulletTimeActivated() => _isBulletTimeActivated;

    private void OnPlay()
    {
        _inDuel = true;
        _finishing = false;
        _wasPaused = false;
        _focus = _settings.StartingFocus;
        _wasReady = _focus >= _settings.MinActivationFocus;
        _regenResumeTime = 0f;
        NotifyFocus(false);
    }

    private void OnReset()
    {
        StopAllCoroutines();
        _inDuel = false;
        _finishing = false;
        _wasPaused = false;
        _wasReady = false;
        _stopUntil = 0f;
        _focus = _settings.StartingFocus;
        _wasReady = _focus >= _settings.MinActivationFocus;
        _regenResumeTime = 0f;
        _duelScale = Time.timeScale = 1f;
        _isBulletTimeActivated = false;
        Fade(0f, 0f);
        NotifyFocus(false);
    }

    private void OnEnemyHit(IAttackable target)
    {
        AddFocus(_settings.HitRefill);
    }

    // Freeze physics briefly without losing the player's current slow-motion setting.
    private void OnHeadshot(int bonus)
    {
        _stopUntil = Time.unscaledTime + 0.055f;
        Time.timeScale = 0f;
        AddFocus(_settings.HeadshotBonusRefill);
    }

    private void OnEnemyKilled(Transform diedEnemy)
    {
        AddFocus(_settings.KillRefill);
    }

    private void AddFocus(float amount)
    {
        if (!_inDuel || _finishing) return;
        float gain = _isBulletTimeActivated ? amount * _settings.ActiveRefillMultiplier : amount;
        float next = Mathf.Min(1f, _focus + gain);
        bool refilled = next > _focus;
        _focus = next;
        NotifyFocus(refilled);
    }

    private void Update()
    {
        if (_stopUntil > 0f && Time.unscaledTime >= _stopUntil)
        {
            _stopUntil = 0f;
            Time.timeScale = _duelScale;
        }

        if (Time.timeScale == 0f && _stopUntil == 0f)
        {
            _wasPaused = true;
            return;
        }

        if (_wasPaused)
        {
            _wasPaused = false;
            if (_stopUntil == 0f && _isBulletTimeActivated)
            {
                Time.timeScale = _duelScale;
            }
        }

        if (!_inDuel || _finishing) return;

        if (_isBulletTimeActivated)
        {
            if (_stopUntil > 0f) return;
            float drainPerSecond = 1f / _playerSettings.Settings[UpgradeEnums.FocusUpgrade];
            _focus = Mathf.Max(0f, _focus - drainPerSecond * Time.unscaledDeltaTime);
            if (_focus <= 0f)
            {
                Deactivate(true);
            }
            else
            {
                NotifyFocus(false);
            }
        }
        else if (_focus < 1f && Time.unscaledTime >= _regenResumeTime)
        {
            _focus = Mathf.Min(1f, _focus + _settings.RegenPerSecond * Time.deltaTime);
            NotifyFocus(false);
        }
    }

    private void Toggle()
    {
        if (!_inDuel || _finishing) return;
        if (_isBulletTimeActivated)
        {
            Deactivate(false);
            return;
        }

        if (_focus < _settings.MinActivationFocus) return;
        Activate();
    }

    private void Activate()
    {
        StopAllCoroutines();
        _isBulletTimeActivated = true;
        Fade(0.15f, 0.42f);
        StartCoroutine(Transition(_settings.BulletTimeTimeScale));
        _haptic.CheckBeforePlay(HapticEnums.BulletTimeActivate);
        NotifyFocus(false);
    }

    private void Deactivate(bool depleted)
    {
        StopAllCoroutines();
        _isBulletTimeActivated = false;
        _regenResumeTime = Time.unscaledTime + _settings.RegenDelayAfterExit;
        Fade(0f, 0f);
        StartCoroutine(Transition(1f));
        _haptic.CheckBeforePlay(depleted ? HapticEnums.BulletTimeDepleted : HapticEnums.BulletTimeExit);
        NotifyFocus(false);
    }

    private void NotifyFocus(bool refilled)
    {
        bool canActivate = _inDuel && !_finishing && _focus >= _settings.MinActivationFocus;
        if (!_wasReady && canActivate && !_isBulletTimeActivated)
            _haptic.CheckBeforePlay(HapticEnums.FocusReady);
        _wasReady = canActivate;
        _coreGameSignals.onBulletTimeFocusChanged.Invoke(
            new CoreGameSignals.FocusState(_focus, _settings.MinActivationFocus, _isBulletTimeActivated, canActivate, refilled));
    }

    private IEnumerator Transition(float target)
    {
        var wait = new WaitForSeconds(_settings.Delay);
        while (_duelScale != target)
        {
            yield return wait;
            _duelScale = Mathf.MoveTowards(_duelScale, target, _settings.IncreaseAmountOfEveryDelay);
            if (_stopUntil == 0f) Time.timeScale = _duelScale;
        }
        _coreGameSignals.onBulletTimeAnimationCompleted?.Invoke();
    }

    private void Finish()
    {
        StopAllCoroutines();
        _inDuel = false;
        _finishing = true;
        _isBulletTimeActivated = false;
        Fade(0f, 0f);
        NotifyFocus(false);
        StartCoroutine(FinalShot());
    }

    private IEnumerator FinalShot()
    {
        _duelScale = 0.24f;
        while (_stopUntil > 0f) yield return null;
        Time.timeScale = _duelScale;
        yield return new WaitForSecondsRealtime(0.36f);
        for (float t = 0f; t < 0.32f; t += Time.unscaledDeltaTime)
        {
            Time.timeScale = Mathf.SmoothStep(_duelScale, 1f, t / 0.32f);
            yield return null;
        }
        _duelScale = Time.timeScale = 1f;
    }

    private void Fade(float ground, float sky)
    {
        groundFader.DOKill();
        skyFader.DOKill();
        groundFader.DOFade(ground, 0.2f).SetUpdate(true);
        skyFader.DOFade(sky, 0.2f).SetUpdate(true);
    }
}
