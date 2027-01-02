using System;
using UnityEngine.UI;

// Shared button feedback for the bounty panels.
internal sealed class BountyView
{
    private readonly AudioSignals _audio;
    private readonly IHaptic _haptic;

    internal BountyView(AudioSignals audio, IHaptic haptic)
    {
        _audio = audio;
        _haptic = haptic;
    }

    internal void Connect(Button button, Action tap)
    {
        button.onClick.AddListener(() =>
        {
            _audio.onPlaySound?.Invoke(Enums.AudioSoundEnums.Click);
            _haptic.CheckBeforePlay(HapticEnums.Click);
            tap();
        });
    }
}
