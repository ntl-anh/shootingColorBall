using UnityEngine;
using Unity.Services.LevelPlay;

public class BannerAdExample : MonoBehaviour
{
    const float FirstRetryDelay = 5f;
    const float MaxRetryDelay = 30f;

    LevelPlayBannerAd _bannerAd;
    bool _hidden;
    float _retryDelay = FirstRetryDelay;

    public void LoadBanner()
    {
        if (_bannerAd != null)
            return;
        string adUnitId = Config.AndroidBannerAdUnitId;
        if (string.IsNullOrEmpty(adUnitId))
        {
            Debug.LogWarning("Banner ad unit id is empty.");
            return;
        }
        _bannerAd = new LevelPlayBannerAd(adUnitId);
        _bannerAd.OnAdLoaded += info =>
        {
            CancelInvoke(nameof(RetryLoad));
            _retryDelay = FirstRetryDelay;
            if (!_hidden) _bannerAd.ShowAd();
        };
        // A failed load is never retried by itself, which would leave the screen without a banner for the whole session.
        _bannerAd.OnAdLoadFailed += error =>
        {
            Debug.Log($"Banner load failed: {error.ErrorCode} - {error.ErrorMessage}. Retrying in {_retryDelay}s.");
            CancelInvoke(nameof(RetryLoad));
            Invoke(nameof(RetryLoad), _retryDelay);
            _retryDelay = Mathf.Min(_retryDelay * 2, MaxRetryDelay);
        };
        _bannerAd.LoadAd();
    }

    void RetryLoad()
    {
        if (_bannerAd != null)
            _bannerAd.LoadAd();
    }

    public void ShowBannerAd()
    {
        _hidden = false;
        if (_bannerAd == null)
            LoadBanner();
        else
            _bannerAd.ShowAd();
    }

    public void HideBannerAd()
    {
        _hidden = true;
        if (_bannerAd != null)
            _bannerAd.HideAd();
    }

    // Bring the banner back after returning from another app or a full-screen ad.
    void OnApplicationPause(bool paused)
    {
        if (!paused && !_hidden && _bannerAd != null)
            _bannerAd.ShowAd();
    }

    void OnDestroy()
    {
        if (_bannerAd != null)
            _bannerAd.DestroyAd();
    }
}
