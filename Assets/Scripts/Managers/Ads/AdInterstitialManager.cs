using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;
using Zenject;

public class AdInterstitialManager : MonoBehaviour
{
    [SerializeField] protected bool isTest = true;

    protected string _testInterstitialId = "ca-app-pub-3940256099942544/1033173712",
                     _interstitialId = "ca-app-pub-4708991160900195/3885741590";
    protected InterstitialAd _interstitialAd;
    protected bool _isLoading;

    [Inject] protected CoreGameSignals _coreGameSignals { get; set; }
    [Inject] protected AdSignals _adSignals { get; set; }
    [Inject] protected AdConsentManager _adConsentManager { get; set; }

    #region Event Subscription
    protected void OnEnable()
    {
        SubscribeEvents();
        if (_adConsentManager.IsAdsReady)
        {
            EnsureAdLoaded();
        }
    }

    protected void SubscribeEvents()
    {
        _coreGameSignals.onPlay += OnPlay;
        _adSignals.onAdsReady += EnsureAdLoaded;
    }

    protected void UnsubscribeEvents()
    {
        _coreGameSignals.onPlay -= OnPlay;
        _adSignals.onAdsReady -= EnsureAdLoaded;
    }

    protected void OnDisable()
    {
        UnsubscribeEvents();
    }

    protected void OnDestroy()
    {
        DestroyAd();
    }
    #endregion

    protected void OnPlay()
    {
        EnsureAdLoaded();
    }

    protected void EnsureAdLoaded()
    {
        if (!_adConsentManager.IsAdsReady || !_adConsentManager.CanRequestAds || _isLoading)
        {
            return;
        }

        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            return;
        }

        RequestAd();
    }

    protected void RequestAd()
    {
        DestroyAd();
        _isLoading = true;

        var adRequest = new AdRequest();
        InterstitialAd.Load(isTest ? _testInterstitialId : _interstitialId, adRequest,
            (InterstitialAd ad, LoadAdError error) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    _isLoading = false;
                    if (error != null)
                    {
                        return;
                    }

                    _interstitialAd = ad;
                    RegisterEventHandlers(ad);
                });
            });
    }

    public virtual void ShowAd()
    {
        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            _interstitialAd.Show();
        }
        else
        {
            EnsureAdLoaded();
        }
    }

    protected void DestroyAd()
    {
        if (_interstitialAd != null)
        {
            _interstitialAd.Destroy();
            _interstitialAd = null;
        }
    }

    protected void RegisterEventHandlers(InterstitialAd ad)
    {
        ad.OnAdFullScreenContentClosed += () =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                DestroyAd();
                EnsureAdLoaded();
            });
        };

        ad.OnAdFullScreenContentFailed += _ =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                DestroyAd();
                EnsureAdLoaded();
            });
        };
    }
}
