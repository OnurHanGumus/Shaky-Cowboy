using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BountyDuelHudPanel : MonoBehaviour
{
    [Header("Layout")]
    public RectTransform fit;
    public TextMeshProUGUI bossName, objective;
    public Button board;

    [Header("Bonus objective")]
    public string objectiveText = "{objective}   +{bonus}";
    public string timedText = "WIN IN {seconds}s   +{bonus}";
    public string barrelText = "Barrel finish below 35% HP   +{bonus}";
    public string missedText = "BONUS MISSED   /   BASE REWARD ACTIVE";
    public Color missedColor = WesternPanel.Cream;

    private BountyBoss _boss;
    private BountyContract _offer;
    private Color _activeColor;
    private int _lastStatus;

    private void Awake() => _activeColor = objective.color;

    private void OnEnable() => OnRectTransformDimensionsChange();

    private void OnRectTransformDimensionsChange()
    {
        if (!fit) return;
        var bounds = ((RectTransform)transform).rect;
        fit.localScale = Vector3.one * Mathf.Min(1, bounds.width / fit.sizeDelta.x, bounds.height / fit.sizeDelta.y);
    }

    internal void Show(BountyContract offer, BountyBoss boss)
    {
        _offer = offer;
        _boss = boss;
        bossName.text = offer.Name.ToUpperInvariant();
        _lastStatus = -1;
        gameObject.SetActive(true);
        UpdateObjective();
    }

    private void LateUpdate() => UpdateObjective();

    private void UpdateObjective()
    {
        if (!_boss) return;
        int status = _boss.BonusLost ? 0 : _offer.Goal == HuntGoal.QuickKill ? _boss.SecondsLeft : 1;
        if (_lastStatus == status) return;
        _lastStatus = status;
        objective.color = status == 0 ? missedColor : _activeColor;
        var text = _offer.Goal switch
        {
            HuntGoal.QuickKill => timedText.Replace("{seconds}", status.ToString()),
            HuntGoal.Barrel => barrelText,
            _ => objectiveText.Replace("{objective}", _offer.Objective)
        };
        objective.text = status == 0 ? missedText : text.Replace("{bonus}", _offer.Bonus.ToString());
    }

    private void OnDisable()
    {
        _boss = null;
        _offer = null;
    }
}
