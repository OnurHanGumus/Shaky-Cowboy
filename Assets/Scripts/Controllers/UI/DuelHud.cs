using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

// Runs after Cinemachine. Each actor keeps a fixed-size label as the camera moves.
[DefaultExecutionOrder(200)]
public sealed class DuelHud : MonoBehaviour
{
    [Inject] private LevelSignals Levels { get; set; }
    [Inject] private CoreGameSignals Game { get; set; }
    public HealthBarManager player;
    public TMP_FontAsset numberFont;
    public TextMeshProUGUI winLevel, failLevel;
    private Camera _camera;
    private RectTransform _canvas;
    private readonly List<Badge> _badges = new List<Badge>();
    private bool _show;
    private const float Width = 162, Height = 74;

    private sealed class Badge
    {
        public HealthBarManager source;
        public WesternPanel plate;
        public TextMeshProUGUI hp;
        public TextMeshProUGUI tag;
        public int current = -1, max;
        public Vector2 anchor;
    }

    private void Awake()
    {
        _canvas = (RectTransform)transform;
        _camera = Camera.main;
        foreach (var button in GetComponentsInChildren<Button>(true))
            if (button.GetComponent<ButtonPress>() == null)
                button.gameObject.AddComponent<ButtonPress>();
    }

    private void OnEnable()
    {
        Levels.onLevelLoaded += Bind;
        Game.onLevelSuccessful += Hide;
        Game.onLevelFailed += Hide;
        Game.onStorePanelClicked += Hide;
        Game.onStorePanelClosed += Show;
        Game.onPlay += Show;
    }

    private void OnDisable()
    {
        Levels.onLevelLoaded -= Bind;
        Game.onLevelSuccessful -= Hide;
        Game.onLevelFailed -= Hide;
        Game.onStorePanelClicked -= Hide;
        Game.onStorePanelClosed -= Show;
        Game.onPlay -= Show;
    }

    private void Hide() => _show = false;
    private void Show() => _show = true;

    private void Bind(GameObject level)
    {
        int id = Levels.onGetLevelId();
        winLevel.SetText("LEVEL {0}", id);
        failLevel.SetText("LEVEL {0}", id);
        BindActor(0, player, "YOU");
        int slot = 1;
        foreach (var actor in level.GetComponentsInChildren<EnemyManager>())
        {
            var label = actor.GetComponentInChildren<EnemyLevelTextController>(true);
            var bar = actor.GetComponentInChildren<HealthBarManager>(true);
            if (!bar) continue;
            BindActor(slot++, bar, actor.GetComponent<BountyBoss>() ? "BOSS" : "LV " + (label ? label.Level : id));
            if (label) label.HideWorldLabel();
        }
        for (; slot < _badges.Count; slot++) _badges[slot].source = null;
        Show();
    }

    private void BindActor(int index, HealthBarManager source, string title)
    {
        if (index == _badges.Count)
        {
            var go = new GameObject("Health badge", typeof(RectTransform), typeof(WesternPanel));
            var plate = go.GetComponent<WesternPanel>();
            plate.finish = WesternPanel.Finish.Health;
            plate.raycastTarget = false;
            plate.rectTransform.SetParent(transform, false);
            plate.rectTransform.SetAsFirstSibling();
            plate.rectTransform.sizeDelta = new Vector2(Width, Height);
            _badges.Add(new Badge
            {
                plate = plate,
                tag = Label(plate.transform, -35, 27, WesternPanel.Gold),
                hp = Label(plate.transform, 36, 33, WesternPanel.Cream)
            });
        }
        source.HideWorldBar();
        Badge badge = _badges[index];
        badge.source = source;
        badge.tag.text = title;
        badge.tag.fontSizeMax = title == "BOSS" ? 22 : 27;
        badge.current = -1;
    }

    private TextMeshProUGUI Label(Transform parent, float x, float size, Color32 color)
    {
        var label = new GameObject("Value", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        label.rectTransform.SetParent(parent, false);
        label.rectTransform.anchoredPosition = new Vector2(x, 9);
        label.rectTransform.sizeDelta = new Vector2(74, 44);
        label.font = numberFont;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMax = size;
        label.fontSizeMin = 18;
        label.color = color;
        label.raycastTarget = false;
        return label;
    }

    private void LateUpdate()
    {
        Rect bounds = _canvas.rect;
        float limit = bounds.xMax - Width * .5f - 14;
        foreach (var badge in _badges)
        {
            var bar = badge.source;
            bool visible = _show && bar && bar.isActiveAndEnabled && bar.CurrentHealth > 0;
            if (badge.plate.gameObject.activeSelf != visible) badge.plate.gameObject.SetActive(visible);
            if (!visible) continue;
            Vector3 screen = _camera.WorldToScreenPoint(bar.transform.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas, screen, null, out badge.anchor);
            badge.anchor.x = Mathf.Clamp(badge.anchor.x, -limit, limit);
            badge.anchor.y += 10;
            if (bar.CurrentHealth == badge.current && badge.max == bar.MaxHealth) continue;
            badge.current = bar.CurrentHealth;
            badge.max = bar.MaxHealth;
            badge.hp.SetText("{0}", badge.current);
            badge.plate.SetHealth((float)badge.current / Mathf.Max(1, badge.max), bar != player);
        }

        foreach (var badge in _badges)
        {
            if (!badge.plate.gameObject.activeSelf) continue;
            Vector2 pos = badge.anchor;
            // Offset the lower enemy's label away from the raised enemy's head.
            foreach (var other in _badges)
            {
                if (other == badge || !other.plate.gameObject.activeSelf) continue;
                Vector2 gap = other.anchor - pos;
                if (gap.y > 0 && gap.y < 200 && Mathf.Abs(gap.x) < Width)
                    pos.x = Mathf.Clamp(other.anchor.x - Width - 8, -limit, limit);
            }
            badge.plate.rectTransform.anchoredPosition = pos;
        }
    }
}
