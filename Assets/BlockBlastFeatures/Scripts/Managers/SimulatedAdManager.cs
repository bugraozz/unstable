using UnityEngine;
using System.Collections;

public class SimulatedAdManager : MonoBehaviour, IAdManager
{
    public void ShowRewardedAd(System.Action onComplete)
    {
        Debug.Log("[Ads] Reward reklamı gösteriliyor...");
        StartCoroutine(SimulateAdSequence(onComplete));
    }

    public bool IsAdReady()
    {
        return true; // Her zaman hazır
    }

    private IEnumerator SimulateAdSequence(System.Action onComplete)
    {
        // Gerçek bir reklamın yüklenme ve izlenme süresini simüle ediyoruz
        yield return new WaitForSecondsRealtime(2.0f);
        
        Debug.Log("[Ads] Reklam izlendi, ödül veriliyor!");
        onComplete?.Invoke();
    }
}
