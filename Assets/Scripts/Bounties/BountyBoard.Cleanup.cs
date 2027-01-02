using DG.Tweening;
using Enums;

public sealed partial class BountyBoard
{
    private void ShowCleanup()
    {
        Clear();
        // A duel finishing after Monday's reset can already have paid the outgoing chest.
        panel.ShowChest(!_bounties.CleanupAvailable);
    }

    private void ClaimCleanup()
    {
        if (!_bounties.ClaimCleanup()) return;
        _audio.onPlaySound?.Invoke(AudioSoundEnums.Buy);
        _haptic.CheckBeforePlay(HapticEnums.WeeklyChestClaimed);
        panel.SetPaid(true);
        panel.strongbox.rectTransform.DOPunchScale(UnityEngine.Vector3.one * .17f, .43f, 4)
            .SetUpdate(true).SetLink(panel.chest, LinkBehaviour.KillOnDisable);
    }
}
