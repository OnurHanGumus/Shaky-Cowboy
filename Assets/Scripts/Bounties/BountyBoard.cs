using System.Collections;
using Enums;
using Managers;
using Signals;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Trim = WesternPanel.Finish;

public sealed partial class BountyBoard : MonoBehaviour
{
    private BountyService _bounties;
    private CoreGameSignals _game;
    private UISignals _panels;
    private AudioSignals _audio;
    private UIManager _ui;
    private BountyView _view;
    private RectTransform _canvas, _overlay, _content, _line;
    private TextMeshProUGUI _timer, _tactic;
    private BountyBoss _boss;
    private float _tick;
    private bool _finished, _live;
    private string _lastStatus;
    private int _lastPhase, _lastBonus;
    private TextMeshProUGUI _bonus;
    [SerializeField] private Button entryButton;
    [SerializeField] private BountyBoardPanel panel;
    [SerializeField] private WantedPanel wantedPanel;
    [SerializeField] private BountyPaidPanel bountyPaidPanel;
    [SerializeField] private GotAwayPanel gotAwayPanel;

    internal void Setup(UIManager ui, Transform start, TMP_FontAsset title, BountyService bounties,
        CoreGameSignals game, UISignals panels, AudioSignals audio)
    {
        _bounties = bounties;
        _game = game;
        _panels = panels;
        _audio = audio;
        _ui = ui;
        _canvas = (RectTransform)start.GetComponentInParent<Canvas>().rootCanvas.transform;
        var hud = _canvas.GetComponentInChildren<DuelHud>(true);
        _view = new BountyView(title, hud.numberFont, audio);
        panel.gameObject.SetActive(false);
        HideDuelPanels();
        _view.Connect(wantedPanel.draw, Draw);
        _view.Connect(gotAwayPanel.retry, () => RestartHunt());
        _view.Connect(gotAwayPanel.board, ReturnToBoard);
        _view.Connect(bountyPaidPanel.board, ReturnToBoard);
        _view.Connect(bountyPaidPanel.weeklyChest, () =>
        {
            LeaveDuel();
            ShowCleanup();
        });
        _view.Connect(entryButton, Open);
        _view.Connect(panel.back, Close);
        _view.Connect(panel.openChest, ShowCleanup);
        _view.Connect(panel.later, Open);
        _view.Connect(panel.claim, ClaimCleanup);
        _view.Connect(panel.returnToBoard, Open);
        foreach (var card in panel.posters) card.Setup(_view, Hunt);
        SetupNotices();
    }

    private void HideDuelPanels()
    {
        if (wantedPanel) wantedPanel.gameObject.SetActive(false);
        if (bountyPaidPanel) bountyPaidPanel.gameObject.SetActive(false);
        if (gotAwayPanel) gotAwayPanel.gameObject.SetActive(false);
    }

    private void Clear()
    {
        StopAllCoroutines();
        HideDuelPanels();
        if (_notice) _notice.gameObject.SetActive(false);
        _notice = null;
        _noticeOffer = null;
        _noticeResult = null;
        if (panel) panel.gameObject.SetActive(false);
        _timer = _tactic = null;
        if (_line)
        {
            _line.gameObject.SetActive(false);
            Destroy(_line.gameObject);
            _line = null;
        }
        _boss = null;
        _live = false;
        if (!_overlay) return;
        _overlay.gameObject.SetActive(false);
        Destroy(_overlay.gameObject);
    }

    private void Layer(string title)
    {
        Clear();
        _overlay = _view.At(_canvas, title, 0, 0, 0, 0);
        _overlay.anchorMin = Vector2.zero;
        _overlay.anchorMax = Vector2.one;
        _content = _view.At(_overlay, "Layout", 0, 0, 1000, 1620);
        _content.localScale = Vector3.one * Mathf.Min(1, _canvas.rect.width/1000, _canvas.rect.height/1820);
    }

    internal void Open()
    {
        _panels.onClosePanel(UIPanels.StartPanel);
        Clear();
        _bounties.Refresh();
        _bounties.ReviewBoard();
        panel.ShowBoard(_bounties);
        _timer = panel.timer;
        _tick = 0;
    }

    private void Close()
    {
        Clear();
        _panels.onOpenPanel(UIPanels.StartPanel);
    }

    private void Hunt(BountyContract offer)
    {
        if (!_bounties.Begin(offer)) { Open(); return; }
        RestartHunt();
    }

    internal void RestartHunt(bool advanceCampaign = false)
    {
        if (_bounties.Claimed(_bounties.Active) || !_bounties.Current(_bounties.Active))
        {
            ReturnToBoard();
            return;
        }
        _finished = false;
        _panels.onClosePanel(UIPanels.LevelPanel);
        if (advanceCampaign) _game.onNextLevel();
        else _game.onRestart();
        Clear();
        wantedPanel.Show(_bounties.Active);
        StartCoroutine(Intro());
    }

    private IEnumerator Intro()
    {
        yield return new WaitForSecondsRealtime(1.3f);
        _audio.onPlaySound(AudioSoundEnums.ReloadEnd);
        yield return new WaitForSecondsRealtime(.67f);
        Draw();
    }

    private void Draw()
    {
        if (_live || _finished || !_bounties.InHunt) return;
        Layer("Bounty duel");
        _boss = FindFirstObjectByType<BountyBoss>();
        _live = true;
        _lastStatus = null;
        _lastBonus = -2;
        var strip = _view.Panel(_content, "Bonus", 0, -541, 626, 79, Trim.Inset);
        _bonus = _view.Label(strip, "", 0, 0, 585, 32, WesternPanel.Gold);
        var sign = _view.Panel(_content, "Outlaw", 0, 561, 706, 163, Trim.Inset);
        _view.Label(sign, _bounties.Active.Name.ToUpperInvariant(), 0, 29, 633, 66, WesternPanel.Cream, true);
        _tactic = _view.Label(sign, "", 0, -41, 643, 32, WesternPanel.Gold);
        _view.Button(_content, "BOARD", 357, 770, 237, ReturnToBoard, false);
        // Keep the sight behind the health badges as well as the objective strip.
        _line = _view.At(_canvas, "Charge", 0, 0, 0, 4);
        _line.SetAsFirstSibling();
        _line.pivot = new Vector2(0,.5f);
        var line = _line.gameObject.AddComponent<Image>();
        line.raycastTarget = false;
        line.color = new Color(1,.15f,.035f,.86f);
        _ui.Play();
    }

    private void LateUpdate()
    {
        TickNotices();
        if ((_timer || panel.chest.activeInHierarchy) && Time.unscaledTime >= _tick)
        {
            _tick = Time.unscaledTime + .25f;
            if (_bounties.Refresh()) { Open(); return; }
            if (_timer)
            {
                var left = _bounties.ResetAt - _bounties.UtcNow();
                if (_bounties.ClockBehind) _timer.text = "CHECK DEVICE DATE   /   WEEKLY PROGRESS SAVED";
                else _timer.SetText("WEEKLY RESET IN   {0}D {1:00}H {2:00}M {3:00}S",
                    left.Days, left.Hours, left.Minutes, left.Seconds);
            }
        }
        if (!_live || !_boss) return;
        string status = _boss.Warning ?? _boss.Tactic;
        var offer = _bounties.Active;
        int bonus = _boss.BonusLost ? -1 : offer.Goal == HuntGoal.QuickKill ? _boss.SecondsLeft : 1;
        if (_lastBonus != bonus)
        {
            _lastBonus = bonus;
            _bonus.text = bonus <= 0 ? "BONUS MISSED   /   BASE REWARD ACTIVE" :
                offer.Goal == HuntGoal.QuickKill ? "WIN IN " + bonus + "s   +" + offer.Bonus :
                offer.Goal == HuntGoal.Barrel ? "Barrel finish below 35% HP   +" + offer.Bonus : offer.BonusLabel;
            _bonus.color = bonus <= 0 ? WesternPanel.Cream : WesternPanel.Gold;
        }
        if (_lastStatus != status || _lastPhase != _boss.Phase)
        {
            _lastStatus = status;
            _lastPhase = _boss.Phase;
            _tactic.text = "PHASE " + _lastPhase + "   /   " + status;
            _tactic.color = _boss.Charging ? new Color32(255,107,74,255) : WesternPanel.Gold;
        }
        _line.gameObject.SetActive(_boss.Charging);
        if (!_boss.Charging) return;
        var muzzle = _boss.Muzzle;
        var cam = Camera.main;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas, cam.WorldToScreenPoint(muzzle.position), null, out var origin);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas, cam.WorldToScreenPoint(muzzle.position + muzzle.forward*7), null, out var end);
        _line.anchoredPosition = origin;
        _line.sizeDelta = new Vector2((end-origin).magnitude, 5);
        _line.localRotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.right, end-origin));
    }

    internal void Finish(bool won)
    {
        if (_finished) return;
        _finished = true;
        Clear();
        BountyDuelPanel result = won ? bountyPaidPanel : gotAwayPanel;
        result.ShowBackdrop();
        StartCoroutine(Result(won));
    }

    private IEnumerator Result(bool won)
    {
        yield return new WaitForSecondsRealtime(.47f);
        var offer = _bounties.Active;
        _audio.onPlaySound(won ? AudioSoundEnums.Win : AudioSoundEnums.Loose);
        if (won)
            bountyPaidPanel.Show(offer, _bounties.BonusPaid, _bounties.CleanupAvailable);
        else
            gotAwayPanel.Show(offer, _bounties.Current(offer));
    }

    private void ReturnToBoard()
    {
        LeaveDuel();
        Open();
    }

    private void LeaveDuel()
    {
        _bounties.Leave();
        _panels.onClosePanel(UIPanels.LevelPanel);
        _game.onRestart();
    }

    private void OnDestroy()
    {
        RemoveNotices();

        Clear();
    }
}
