using Enums;
using Signals;
using UnityEngine;
using Zenject;

public class SourcesPanelController : MonoBehaviour
{
    [Inject] private UISignals _uiSignals { get; set; }
    [Inject] private IHaptic _haptic { get; set; }

    public void CloseSourcesPanel()
    {
        _haptic.CheckBeforePlay(HapticEnums.Click);
        _uiSignals.onClosePanel.Invoke(UIPanels.SourcesPanel);
        _uiSignals.onOpenPanel.Invoke(UIPanels.OptionsPanel);
    }
}
