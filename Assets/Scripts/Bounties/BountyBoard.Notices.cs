using Enums;
using UnityEngine;

public sealed partial class BountyBoard
{
    [SerializeField] private BountyIndicator _indicator;
    [SerializeField] private BountyNoticePanel newBountyPanel;
    private BountyContract _noticeOffer;
    private bool _inTown;
    private float _nextCheck, _showAfter;

    private void SetupNotices()
    {
        _indicator.Setup(_bounties);
        newBountyPanel.gameObject.SetActive(false);
        _view.Connect(newBountyPanel.continueButton, Clear);
        _view.Connect(newBountyPanel.actionButton, HuntNow);
    }

    private void TickNotices()
    {
        float now = Time.unscaledTime;
        if (now < _nextCheck) return;
        _nextCheck = now + .2f;
        if (_bounties.InHunt || newBountyPanel.gameObject.activeSelf || panel.gameObject.activeSelf || !_ui.InTown)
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
        _noticeOffer = poster;
        newBountyPanel.Show(poster);
        _bounties.Presented(poster);
        _audio.onPlaySound?.Invoke(AudioSoundEnums.ReloadEnd);
        _haptic.CheckBeforePlay(HapticEnums.BountyNotice);
    }

    private void HuntNow()
    {
        if (!_bounties.Begin(_noticeOffer)) { Clear(); return; }
        _panels.onClosePanel(UIPanels.StartPanel);
        RestartHunt();
    }
}
