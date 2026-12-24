using System.Collections;
using Enums;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class BountyBoard
{
    [SerializeField] private BountyIndicator _indicator;
    [SerializeField] private BountyNoticePanel newBountyPanel, gangEliminatedPanel;
    private BountyNoticePanel _notice;
    private BountyContract _noticeOffer;
    private bool? _noticeResult;
    private BountyContract _clearedGang;
    private bool _inTown;
    private float _nextCheck, _showAfter;

    private void SetupNotices()
    {
        _indicator.Setup(_bounties);
        newBountyPanel.gameObject.SetActive(false);
        gangEliminatedPanel.gameObject.SetActive(false);
        _view.Connect(newBountyPanel.continueButton, DismissNotice);
        _view.Connect(newBountyPanel.actionButton, Open);
        _view.Connect(gangEliminatedPanel.continueButton, DismissNotice);
        _view.Connect(gangEliminatedPanel.actionButton, HuntNow);
        _bounties.KillCredited += OnCredit;
        _game.onPlay += ResetGangNotice;
    }

    private void RemoveNotices()
    {
        if (_bounties == null) return;
        _bounties.KillCredited -= OnCredit;
        _game.onPlay -= ResetGangNotice;
    }

    private void ResetGangNotice() => _clearedGang = null;

    private void OnCredit(BountyContract gang)
    {
        if (gang != null && _bounties.GangKills(gang) == gang.GangSize) _clearedGang = gang;
    }

    private void TickNotices()
    {
        float now = Time.unscaledTime;
        if (now < _nextCheck) return;
        _nextCheck = now + .2f;
        if (!_bounties.Unlocked || _bounties.InHunt || _overlay || _notice || panel.gameObject.activeSelf || !_ui.InTown)
        {
            if (_inTown) _indicator.HideGlow();
            _inTown = false;
            return;
        }
        if (_bounties.Refresh() || !_inTown)
        {
            _indicator.Refresh();
            _inTown = true;
            _showAfter = now + .85f;
        }
        if (now < _showAfter) return;
        var poster = _bounties.PendingNotice();
        if (poster == null) return;
        _indicator.HideGlow();
        _inTown = false;
        Present(poster, null);
    }

    internal void CampaignResult(bool won)
    {
        var gang = _clearedGang;
        _clearedGang = null;
        if (gang == null || _bounties.State(gang) != PosterState.Ready)
        {
            ShowResult(won);
            return;
        }

        // Let the finishing shot land before revealing the bounty.
        Layer("Duel complete");
        _overlay.gameObject.AddComponent<Image>().color = Color.clear;
        StartCoroutine(AfterShot(gang, won));
    }

    private IEnumerator AfterShot(BountyContract gang, bool won)
    {
        yield return new WaitForSecondsRealtime(.72f);
        if (_bounties.Current(gang)) Present(gang, won);
        else
        {
            Clear();
            ShowResult(won);
        }
    }

    private void ShowResult(bool won) => _panels.onOpenPanel(won ? UIPanels.WinPanel : UIPanels.FailPanel);

    // A fully banked arrival doubles as the location reveal, so there is only one prompt.
    private void Present(BountyContract offer, bool? result)
    {
        bool ready = _bounties.State(offer) == PosterState.Ready;
        Clear();
        _notice = ready ? gangEliminatedPanel : newBountyPanel;
        _noticeOffer = offer;
        _noticeResult = result;
        _notice.Show(offer, _bounties.GangKills(offer));
        _bounties.Presented(offer);
        _audio.onPlaySound?.Invoke(AudioSoundEnums.ReloadEnd);
    }

    private void DismissNotice()
    {
        var result = _noticeResult;
        Clear();
        if (result.HasValue) ShowResult(result.Value);
    }

    private void HuntNow()
    {
        if (!_bounties.Begin(_noticeOffer)) { DismissNotice(); return; }
        _panels.onClosePanel(UIPanels.StartPanel);
        RestartHunt(_noticeResult == true);
    }
}
