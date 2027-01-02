using System.Collections;
using Enums;
using Managers;
using Signals;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class BountyBoard : MonoBehaviour
{
    private BountyService _bounties;
    private CoreGameSignals _game;
    private UISignals _panels;
    private AudioSignals _audio;
    private IHaptic _haptic;
    private UIManager _ui;
    private BountyView _view;
    private TextMeshProUGUI _timer;
    private float _tick;
    private bool _finished;
    [SerializeField] private Button entryButton;
    [SerializeField] private BountyBoardPanel panel;
    [SerializeField] private WantedPanel wantedPanel;
    [SerializeField] private BountyDuelHudPanel duelHud;
    [SerializeField] private BountyPaidPanel bountyPaidPanel;
    [SerializeField] private GotAwayPanel gotAwayPanel;

    internal void Setup(UIManager ui, BountyService bounties,
        CoreGameSignals game, UISignals panels, AudioSignals audio, IHaptic haptic)
    {
        _bounties = bounties;
        _game = game;
        _panels = panels;
        _audio = audio;
        _haptic = haptic;
        _ui = ui;
        _view = new BountyView(audio, haptic);
        panel.gameObject.SetActive(false);
        HideDuelPanels();
        _view.Connect(wantedPanel.draw, Draw);
        _view.Connect(duelHud.board, ReturnToBoard);
        _view.Connect(gotAwayPanel.retry, RestartHunt);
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
        if (duelHud) duelHud.gameObject.SetActive(false);
        if (bountyPaidPanel) bountyPaidPanel.gameObject.SetActive(false);
        if (gotAwayPanel) gotAwayPanel.gameObject.SetActive(false);
    }

    private void Clear()
    {
        StopAllCoroutines();
        HideDuelPanels();
        if (newBountyPanel) newBountyPanel.gameObject.SetActive(false);
        _noticeOffer = null;
        if (panel) panel.gameObject.SetActive(false);
        _timer = null;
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

    internal void RestartHunt()
    {
        if (_bounties.Claimed(_bounties.Active) || !_bounties.Current(_bounties.Active))
        {
            ReturnToBoard();
            return;
        }
        _finished = false;
        _panels.onClosePanel(UIPanels.LevelPanel);
        _game.onRestart();
        Clear();
        wantedPanel.Show(_bounties.Active, () => _haptic.CheckBeforePlay(HapticEnums.BountyPosterDrop));
        StartCoroutine(PlayReadySound());
    }

    private IEnumerator PlayReadySound()
    {
        yield return new WaitForSecondsRealtime(1.3f);
        _audio.onPlaySound(AudioSoundEnums.ReloadEnd);
        _haptic.CheckBeforePlay(HapticEnums.BountyReady);
    }

    private void Draw()
    {
        if (!wantedPanel.isActiveAndEnabled || _finished || !_bounties.InHunt) return;
        _haptic.CheckBeforePlay(HapticEnums.BountyDraw);
        Clear();
        _ui.Play();
        duelHud.Show(_bounties.Active);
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
            bountyPaidPanel.Show(offer, _bounties.CleanupAvailable, () => _haptic.CheckBeforePlay(HapticEnums.BountyPaidStamp));
        else
        {
            _haptic.CheckBeforePlay(HapticEnums.BountyGotAway);
            gotAwayPanel.Show(offer, _bounties.Current(offer));
        }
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

    private void OnDestroy() => Clear();
}
