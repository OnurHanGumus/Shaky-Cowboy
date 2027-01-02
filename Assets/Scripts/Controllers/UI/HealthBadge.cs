using TMPro;
using UnityEngine;

public sealed class HealthBadge : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UnityEngine.UI.Image fillImage;
    [SerializeField] private TextMeshProUGUI tagText;
    [SerializeField] private TextMeshProUGUI hpText;

    [Header("Appearance")]
    [SerializeField] private Color playerFillColor = new Color32(46, 222, 244, 255);
    [SerializeField] private Color enemyFillColor = new Color32(255, 100, 73, 255);
    [SerializeField] private float bossTagFontSizeMax = 22f;

    private float _defaultTagFontSizeMax;
    private bool _hasDefaultTagSize;

    public RectTransform RectTransform => (RectTransform)transform;

    public void SetTitle(string title, bool isBoss)
    {
        if (!_hasDefaultTagSize)
        {
            _defaultTagFontSizeMax = tagText.fontSizeMax;
            _hasDefaultTagSize = true;
        }

        tagText.text = title;
        tagText.fontSizeMax = isBoss ? bossTagFontSizeMax : _defaultTagFontSizeMax;
    }

    public void SetHealth(int current, int max, bool enemy)
    {
        hpText.SetText("{0}", current);
        fillImage.fillAmount = Mathf.Clamp01((float)current / Mathf.Max(1, max));
        fillImage.color = enemy ? enemyFillColor : playerFillColor;
    }
}
