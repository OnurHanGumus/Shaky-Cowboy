using UnityEngine;
using Zenject;

public class HyperLinkController : MonoBehaviour
{
    [Inject] private IHaptic _haptic { get; set; }

    public void Clicked(string text)
    {
        _haptic.CheckBeforePlay(HapticEnums.Click);
        Application.OpenURL(text);
    }
}
