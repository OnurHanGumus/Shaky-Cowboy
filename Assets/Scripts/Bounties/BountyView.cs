using System;
using UnityEngine.UI;

// Shared button feedback for the bounty panels.
internal sealed class BountyView
{
    private readonly AudioSignals _audio;

    internal BountyView(AudioSignals audio) => _audio = audio;

    internal void Connect(Button button, Action tap)
    {
        button.onClick.AddListener(() =>
        {
            _audio.onPlaySound?.Invoke(Enums.AudioSoundEnums.Click);
            tap();
        });
    }
}
