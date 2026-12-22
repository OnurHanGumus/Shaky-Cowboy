using System.Collections;
using DG.Tweening;
using Signals;
using UnityEngine;
using Zenject;

class BulletTimeController : MonoBehaviour
{
    [Inject] private CoreGameSignals _coreGameSignals { get; set; }
    [Inject] private PlayerSignals _player { get; set; }

    [SerializeField] private float bulletTimeTimeScale = 0.5f;
    [SerializeField] private bool isBulletTimeActivated;
    [SerializeField] private float delay = 0.05f;
    [SerializeField] private float increaseAmountOfEveryDelay = 0.05f;
    [SerializeField] private SpriteRenderer skyFader, groundFader;

    private float _duelScale = 1f;
    private float _stopUntil;
    private bool _finishing;

    private void OnEnable()
    {
        _coreGameSignals.onBulletTimeActivated += Toggle;
        _coreGameSignals.onLevelFailed += OnReset;
        _coreGameSignals.onLevelSuccessful += Finish;
        _coreGameSignals.isBulletTimeActivated += IsBulletTimeActivated;
        _coreGameSignals.onRestart += OnReset;
        _player.onHeadshot += HitStop;
    }

    private void OnDisable()
    {
        _coreGameSignals.onBulletTimeActivated -= Toggle;
        _coreGameSignals.onLevelFailed -= OnReset;
        _coreGameSignals.onLevelSuccessful -= Finish;
        _coreGameSignals.isBulletTimeActivated -= IsBulletTimeActivated;
        _coreGameSignals.onRestart -= OnReset;
        _player.onHeadshot -= HitStop;
        StopAllCoroutines();
        Time.timeScale = 1f;
    }

    private bool IsBulletTimeActivated() => isBulletTimeActivated;

    private void OnReset()
    {
        StopAllCoroutines();
        _finishing = false;
        _stopUntil = 0f;
        _duelScale = Time.timeScale = 1f;
        isBulletTimeActivated = false;
        Fade(0f, 0f);
    }

    // Freeze physics briefly without losing the player's current slow-motion setting.
    private void HitStop(int bonus)
    {
        _stopUntil = Time.unscaledTime + 0.055f;
        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (_stopUntil > 0f && Time.unscaledTime >= _stopUntil)
        {
            _stopUntil = 0f;
            Time.timeScale = _duelScale;
        }
    }

    private void Toggle()
    {
        if (_finishing) return;
        StopAllCoroutines();
        isBulletTimeActivated = !isBulletTimeActivated;
        Fade(isBulletTimeActivated ? 0.15f : 0f, isBulletTimeActivated ? 0.42f : 0f);
        StartCoroutine(Transition(isBulletTimeActivated ? bulletTimeTimeScale : 1f));
    }

    private IEnumerator Transition(float target)
    {
        var wait = new WaitForSeconds(delay);
        while (_duelScale != target)
        {
            yield return wait;
            _duelScale = Mathf.MoveTowards(_duelScale, target, increaseAmountOfEveryDelay);
            if (_stopUntil == 0f) Time.timeScale = _duelScale;
        }
        _coreGameSignals.onBulletTimeAnimationCompleted?.Invoke();
    }

    private void Finish()
    {
        StopAllCoroutines();
        _finishing = true;
        isBulletTimeActivated = false;
        Fade(0f, 0f);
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
