using Enums;
using Signals;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using Data.UnityObject;
using DG.Tweening;
using System.Threading.Tasks;
using Zenject;
using Managers;

public class LevelPanelController : MonoBehaviour
{
    #region Self Variables
    #region Inject Variables
    [Inject] private LevelSignals LevelSignals { get; set; }
    [Inject] private BountyService Bounties { get; set; }
    [Inject] private CoreGameSignals CoreGameSignals { get; set; }
    public TMP_FontAsset TitleFont => levelText.font;
    [Inject] private PlayerSignals Player { get; set; }
    private RevolverCylinder _cylinder;
    private BulletTimeMeter _focusMeter;
    private Button _bulletTimeButton;
    private TextMeshProUGUI _ammo;
    private TextMeshProUGUI _precision;
    private Sequence _callout;

    #endregion

    #region Public Variables
    #endregion
    #region SerializeField Variables
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private UIManager manager;
    #endregion
    #region Private Variables

    #endregion
    #endregion
    private void Awake()
    {
        var dial = new GameObject("Revolver cylinder", typeof(RectTransform), typeof(RevolverCylinder));
        _cylinder = dial.GetComponent<RevolverCylinder>();
        _cylinder.raycastTarget = false;
        var rect = _cylinder.rectTransform;
        rect.SetParent(transform, false);
        rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f);
        rect.anchoredPosition = new Vector2(-140, 265);
        rect.sizeDelta = new Vector2(164, 164);
        _ammo = Label("Rounds", rect, 43, new Vector2(0, -121));
        // Keep the reward visible when the gameplay panel fades on a final headshot.
        _precision = Label("Precision reward", transform.parent, 82, new Vector2(0, 314));
        _precision.rectTransform.localRotation = Quaternion.Euler(0, 0, 5);
        _precision.alpha = 0;

        var bulletTime = transform.Find("BulletTimeButton");
        _bulletTimeButton = bulletTime.GetComponent<Button>();
        var iconRect = _bulletTimeButton.targetGraphic.rectTransform;
        var meter = new GameObject("Focus meter", typeof(RectTransform), typeof(BulletTimeMeter));
        _focusMeter = meter.GetComponent<BulletTimeMeter>();
        _focusMeter.raycastTarget = false;
        var meterRect = _focusMeter.rectTransform;
        meterRect.SetParent(bulletTime, false);
        meterRect.SetAsFirstSibling();
        meterRect.anchorMin = meterRect.anchorMax = new Vector2(0.5f, 0.5f);
        meterRect.anchoredPosition = iconRect.anchoredPosition;
        meterRect.sizeDelta = new Vector2(84f, 84f);
        bulletTime.GetComponentInChildren<TextMeshProUGUI>().rectTransform.anchoredPosition += Vector2.down * 5f;
    }

    private TextMeshProUGUI Label(string title, Transform parent, int size, Vector2 position)
    {
        var go = new GameObject(title, typeof(RectTransform), typeof(TextMeshProUGUI));
        var label = go.GetComponent<TextMeshProUGUI>();
        label.rectTransform.SetParent(parent, false);
        label.rectTransform.sizeDelta = new Vector2(640, 200);
        label.rectTransform.anchoredPosition = position;
        label.raycastTarget = false;
        label.font = levelText.font;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.outlineColor = new Color32(49, 21, 11, 255);
        label.outlineWidth = .22f;
        return label;
    }

    private void OnEnable()
    {
        Player.onAmmoChanged += ShowAmmo;
        Player.onHeadshot += ShowHeadshot;
        CoreGameSignals.onBulletTimeFocusChanged += ShowFocus;
    }

    private void OnDisable()
    {
        Player.onAmmoChanged -= ShowAmmo;
        Player.onHeadshot -= ShowHeadshot;
        CoreGameSignals.onBulletTimeFocusChanged -= ShowFocus;
        ClearReward();
    }

    private void ShowFocus(CoreGameSignals.FocusState state)
    {
        _focusMeter.SetState(state.Fill, state.Threshold, state.IsActive, state.CanActivate, state.Refilled);
        _bulletTimeButton.interactable = state.IsActive || state.CanActivate;
    }

    private void ShowAmmo(int remaining, int capacity, float duration)
    {
        _cylinder.SetAmmo(remaining, capacity, duration);
        if (duration > 0f) _ammo.text = "RELOADING";
        else _ammo.SetText("{0} / {1}", remaining, capacity);
        _ammo.color = remaining <= 1 ? new Color32(255, 200, 82, 255) : Color.white;
    }

    private void ShowHeadshot(int bonus)
    {
        ClearReward();
        _precision.SetText("<color=#FFCA46>HEADSHOT!</color>\n<size=60%>+{0} COINS</size>", bonus);
        if (bonus == 0) _precision.text = "<color=#FFCA46>HEADSHOT!</color>";
        _precision.alpha = 1;
        _precision.rectTransform.localScale = Vector3.one * .65f;
        _callout = DOTween.Sequence().SetUpdate(true)
            .Append(_precision.rectTransform.DOScale(1f, .17f).SetEase(Ease.OutBack))
            .AppendInterval(.41f)
            .Append(_precision.DOFade(0f, .21f));
    }

    private void ClearReward()
    {
        _callout?.Kill();
        _callout = null;
        if (_precision) _precision.alpha = 0;
    }

    private void Start()
    {
        Init();
    }

    private void Init()
    {
        UpdateText();
    }

    public void OnLevelSuccessful()
    {
        UpdateText();
    }

    private void UpdateText()
    {
        levelText.text = Bounties.InHunt ? "" : "Level " + LevelSignals.onGetLevelId();
    }

    public void OnRestartLevel()
    {
        ClearReward();
        _cylinder.SetAmmo(0, 0, 0);
        _ammo.text = "";
        UpdateText();
    }
}
