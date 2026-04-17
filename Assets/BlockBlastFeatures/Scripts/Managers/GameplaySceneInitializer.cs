using UnityEngine;

/// <summary>
/// Gameplay sahnesine eklenen kurulum yardımcısı.
/// Awake'te RuntimeSceneSetup'ı çağırarak oyunu başlatır.
/// </summary>
public class GameplaySceneInitializer : MonoBehaviour
{
    [Header("References - Inspector'dan atayın")]
    [SerializeField] private RuntimeSceneSetup runtimeSetup;

    private void Awake()
    {
        // Eğer RuntimeSceneSetup atanmışsa ve setupOnAwake kapalıysa manuel başlat
        if (runtimeSetup != null)
        {
            // RuntimeSceneSetup kendi Awake'inde çalışacak
            Debug.Log("GameplaySceneInitializer: RuntimeSceneSetup bulundu.");
        }
        else
        {
            // Sahnede RuntimeSceneSetup ara
            runtimeSetup = FindObjectOfType<RuntimeSceneSetup>();
            if (runtimeSetup == null)
            {
                Debug.LogWarning("RuntimeSceneSetup bulunamadı! Lütfen sahneye ekleyin.");
            }
        }
    }
}
