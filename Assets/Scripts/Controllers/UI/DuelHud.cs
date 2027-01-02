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
    public HealthBadge healthBadgePrefab;
    public TextMeshProUGUI winLevel, failLevel;
    private Camera _camera;
    private RectTransform _canvas;
    private readonly List<Badge> _badges = new List<Badge>();
    private bool _show;

    private sealed class Badge
    {
        public HealthBarManager source;
        public HealthBadge view;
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
            var view = Instantiate(healthBadgePrefab, transform, false);
            view.name = healthBadgePrefab.name;
            view.RectTransform.SetAsFirstSibling();
            _badges.Add(new Badge { view = view });
        }
        source.HideWorldBar();
        Badge badge = _badges[index];
        badge.source = source;
        badge.view.SetTitle(title, title == "BOSS");
        badge.current = -1;
    }

    private void LateUpdate()
    {
        Rect bounds = _canvas.rect;
        foreach (var badge in _badges)
        {
            var bar = badge.source;
            bool visible = _show && bar && bar.isActiveAndEnabled && bar.CurrentHealth > 0;
            if (badge.view.gameObject.activeSelf != visible) badge.view.gameObject.SetActive(visible);
            if (!visible) continue;
            float width = badge.view.RectTransform.rect.width * Mathf.Abs(badge.view.RectTransform.localScale.x);
            float limit = bounds.xMax - width * .5f - 14;
            Vector3 screen = _camera.WorldToScreenPoint(bar.transform.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas, screen, null, out badge.anchor);
            badge.anchor.x = Mathf.Clamp(badge.anchor.x, -limit, limit);
            badge.anchor.y += 10;
            if (bar.CurrentHealth == badge.current && badge.max == bar.MaxHealth) continue;
            badge.current = bar.CurrentHealth;
            badge.max = bar.MaxHealth;
            badge.view.SetHealth(badge.current, badge.max, bar != player);
        }

        foreach (var badge in _badges)
        {
            if (!badge.view.gameObject.activeSelf) continue;
            float width = badge.view.RectTransform.rect.width * Mathf.Abs(badge.view.RectTransform.localScale.x);
            float limit = bounds.xMax - width * .5f - 14;
            Vector2 pos = badge.anchor;
            // Offset the lower enemy's label away from the raised enemy's head.
            foreach (var other in _badges)
            {
                if (other == badge || !other.view.gameObject.activeSelf) continue;
                Vector2 gap = other.anchor - pos;
                if (gap.y > 0 && gap.y < 200 && Mathf.Abs(gap.x) < width)
                    pos.x = Mathf.Clamp(other.anchor.x - width - 8, -limit, limit);
            }
            badge.view.RectTransform.anchoredPosition = pos;
        }
    }
}
