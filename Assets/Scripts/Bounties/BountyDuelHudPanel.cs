using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BountyDuelHudPanel : MonoBehaviour
{
    [Header("Layout")]
    public RectTransform fit;
    public TextMeshProUGUI bossName;
    public Button board;

    private void OnEnable() => OnRectTransformDimensionsChange();

    private void OnRectTransformDimensionsChange()
    {
        if (!fit) return;
        var bounds = ((RectTransform)transform).rect;
        fit.localScale = Vector3.one * Mathf.Min(1, bounds.width / fit.sizeDelta.x, bounds.height / fit.sizeDelta.y);
    }

    internal void Show(BountyContract offer)
    {
        bossName.text = offer.Name.ToUpperInvariant();
        gameObject.SetActive(true);
    }
}
