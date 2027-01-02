using UnityEngine.Events;

public class AdSignals
{
    public UnityAction onAdsReady = delegate { };
    public UnityAction<bool> onPrivacyOptionsAvailabilityChanged = delegate { };
}
