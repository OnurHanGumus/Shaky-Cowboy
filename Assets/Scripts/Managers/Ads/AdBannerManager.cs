using GoogleMobileAds.Api;
using UnityEngine;
using Zenject;

public class AdBannerManager : MonoBehaviour
{
    [SerializeField] private bool isTest = true;

    [Inject] private AdSignals _adSignals { get; set; }
    [Inject] private AdConsentManager _adConsentManager { get; set; }

    private readonly string _testBannerId = "ca-app-pub-3940256099942544/6300978111";
    private readonly string _bannerId = "ca-app-pub-4708991160900195/4745164174";
    private BannerView _bannerView;

    private void OnEnable()
    {
        _adSignals.onAdsReady += OnAdsReady;
        if (_adConsentManager.IsAdsReady)
        {
            OnAdsReady();
        }
    }

    private void OnDisable()
    {
        _adSignals.onAdsReady -= OnAdsReady;
    }

    private void OnDestroy()
    {
        DestroyAd();
    }

    private void OnAdsReady()
    {
        if (_bannerView != null || !_adConsentManager.CanRequestAds)
        {
            return;
        }

        CreateBannerView();
        RequestBanner();
    }

    public void CreateBannerView()
    {
        if (_bannerView != null)
        {
            DestroyAd();
        }

        _bannerView = new BannerView(isTest ? _testBannerId : _bannerId, AdSize.Banner, AdPosition.Bottom);
    }

    private void RequestBanner()
    {
        var adRequest = new AdRequest();
        _bannerView.LoadAd(adRequest);
    }

    public void DestroyAd()
    {
        if (_bannerView != null)
        {
            _bannerView.Destroy();
            _bannerView = null;
        }
    }
}
