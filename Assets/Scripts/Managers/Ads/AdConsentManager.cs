using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using Zenject;

public class AdConsentManager : IInitializable
{
    [Inject] private AdSignals _adSignals { get; set; }

    private bool _isInitializing;
    private bool _isAdsReady;

    public bool IsAdsReady => _isAdsReady;
    public bool CanRequestAds => ConsentInformation.CanRequestAds();
    public bool IsPrivacyOptionsRequired =>
        ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

    public void Initialize()
    {
        MobileAdsEventExecutor.Initialize();

        var request = new ConsentRequestParameters();
        ConsentInformation.Update(request, OnConsentInfoUpdated);
    }

    public void ShowPrivacyOptionsForm(Action<bool> onCompleted)
    {
        ConsentForm.ShowPrivacyOptionsForm(formError =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                NotifyPrivacyOptionsAvailability();
                if (ConsentInformation.CanRequestAds())
                {
                    InitializeMobileAds();
                }

                onCompleted(formError == null);
            });
        });
    }

    private void OnConsentInfoUpdated(FormError consentError)
    {
        if (consentError != null)
        {
            MobileAdsEventExecutor.ExecuteInUpdate(FinishConsentFlow);
            return;
        }

        MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            ConsentForm.LoadAndShowConsentFormIfRequired(_ =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(FinishConsentFlow);
            });
        });
    }

    private void FinishConsentFlow()
    {
        NotifyPrivacyOptionsAvailability();
        if (ConsentInformation.CanRequestAds())
        {
            InitializeMobileAds();
        }
    }

    private void NotifyPrivacyOptionsAvailability()
    {
        _adSignals.onPrivacyOptionsAvailabilityChanged.Invoke(IsPrivacyOptionsRequired);
    }

    private void InitializeMobileAds()
    {
        if (_isInitializing || _isAdsReady)
        {
            return;
        }

        _isInitializing = true;
        MobileAds.Initialize(_ =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                _isInitializing = false;
                _isAdsReady = true;
                _adSignals.onAdsReady.Invoke();
            });
        });
    }
}
