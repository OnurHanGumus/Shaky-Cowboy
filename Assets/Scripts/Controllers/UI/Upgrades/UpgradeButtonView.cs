using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

class UpgradeButtonView : MonoBehaviour
{
    private static readonly Color DimCard = new Color(0.84f, 0.80f, 0.77f, 1f);
    private static readonly Color DimInset = new Color(0.75f, 0.70f, 0.68f, 1f);
    private static readonly Color DimIcon = new Color(0.82f, 0.80f, 0.78f, 0.9f);
    private static readonly Color DimCoin = new Color(0.62f, 0.58f, 0.55f, 0.75f);
    private static readonly Color32 UnaffordablePrice = new Color32(235, 118, 96, 255);
    private static readonly Color32 ErrorFlash = new Color32(255, 86, 62, 255);

    [SerializeField] TextMeshProUGUI LevelText;
    [SerializeField] TextMeshProUGUI ValueText;
    [SerializeField] TextMeshProUGUI DescriptionText;
    [SerializeField] TextMeshProUGUI PriceText;
    [SerializeField] Image Image;
    [SerializeField] UpgradeEnums UpgradeEnum;
    [SerializeField] SaveDataEnums SaveDataEnum;
    [Inject] protected UpgradeButtonInternalSignals _internalSignals { get; set; }

    private WesternPanel _cardPanel;
    private WesternPanel _priceInset;
    private RectTransform _cardRect;
    private RectTransform _priceInsetRect;
    private RectTransform _priceRect;
    private Image _coinImage;
    private Vector2 _priceInsetRestPos;
    private Vector2 _priceRestPos;
    private Vector3 _iconRestScale;
    private Vector3 _levelRestScale;
    private Color _defaultPriceColor;

    private void Awake()
    {
        _cardRect = (RectTransform)transform;
        _cardPanel = GetComponent<WesternPanel>();
        _priceInset = transform.Find("Price inset").GetComponent<WesternPanel>();
        _priceInsetRect = _priceInset.rectTransform;
        _priceRect = PriceText.rectTransform;
        _coinImage = PriceText.GetComponentInChildren<Image>();
        _priceInsetRestPos = _priceInsetRect.anchoredPosition;
        _priceRestPos = _priceRect.anchoredPosition;
        _iconRestScale = Image.rectTransform.localScale;
        _levelRestScale = LevelText.rectTransform.localScale;
        _defaultPriceColor = PriceText.color;
    }

    [Inject]
    private void Constructor(UpgradeButtonModel model)
    {
        model.LevelText = LevelText;
        model.ValueText = ValueText;
        model.DescriptionText = DescriptionText;
        model.PriceText = PriceText;
        model.Image = Image;
        model.UpgradeEnum = UpgradeEnum;
        model.SaveDataEnum = SaveDataEnum;

        _internalSignals.onAffordabilityChanged += ApplyAffordability;
        _internalSignals.onUnaffordableClicked += PlayUnaffordableFeedback;
        _internalSignals.onUpgradeSucceeded += PlayPurchaseFeedback;
    }

    private void OnDestroy()
    {
        _internalSignals.onAffordabilityChanged -= ApplyAffordability;
        _internalSignals.onUnaffordableClicked -= PlayUnaffordableFeedback;
        _internalSignals.onUpgradeSucceeded -= PlayPurchaseFeedback;
        KillTweens();
    }

    public void OnButtonClick(int id)
    {
        _internalSignals.onButtonClicked.Invoke(id);
    }

    private void ApplyAffordability(bool affordable, bool maxed)
    {
        bool full = maxed || affordable;
        PriceText.DOKill();
        _cardPanel.color = full ? Color.white : DimCard;
        _priceInset.color = full ? Color.white : DimInset;
        Image.color = full ? Color.white : DimIcon;
        _coinImage.color = full ? Color.white : DimCoin;
        PriceText.color = full ? _defaultPriceColor : (Color)UnaffordablePrice;
    }

    private void PlayUnaffordableFeedback()
    {
        KillTweens();
        _priceInsetRect.anchoredPosition = _priceInsetRestPos;
        _priceRect.anchoredPosition = _priceRestPos;
        _cardRect.localRotation = Quaternion.identity;

        _priceInsetRect.DOShakeAnchorPos(0.28f, new Vector2(12f, 0f), 26, 0f, false, true).SetUpdate(true);
        _priceRect.DOShakeAnchorPos(0.28f, new Vector2(12f, 0f), 26, 0f, false, true).SetUpdate(true);
        _cardRect.DOPunchRotation(new Vector3(0f, 0f, 2.4f), 0.26f, 18, 0.7f).SetUpdate(true);

        PriceText.color = ErrorFlash;
        PriceText.DOColor(UnaffordablePrice, 0.28f).SetEase(Ease.OutQuad).SetUpdate(true);
    }

    private void PlayPurchaseFeedback()
    {
        Image.rectTransform.DOKill();
        LevelText.rectTransform.DOKill();
        Image.rectTransform.localScale = _iconRestScale;
        LevelText.rectTransform.localScale = _levelRestScale;

        Image.rectTransform.DOScale(_iconRestScale * 1.18f, 0.11f)
            .SetEase(Ease.OutQuad).SetLoops(2, LoopType.Yoyo).SetUpdate(true);
        LevelText.rectTransform.DOScale(_levelRestScale * 1.14f, 0.11f)
            .SetEase(Ease.OutQuad).SetLoops(2, LoopType.Yoyo).SetUpdate(true);
    }

    private void KillTweens()
    {
        _cardRect.DOKill();
        _priceInsetRect.DOKill();
        _priceRect.DOKill();
        PriceText.DOKill();
        Image.rectTransform.DOKill();
        LevelText.rectTransform.DOKill();
    }
}