using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

/// <summary>
/// Premium Ses butonu (Küçük Kare) için efektleri yönetir.
/// Glassmorphism ve dinamik glow efektlerini içerir.
/// </summary>
public class SoundButtonEffects : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Components")]
    [SerializeField] private Image borderImage;
    [SerializeField] private Image glowImage;
    [SerializeField] private RectTransform iconTransform;
    [SerializeField] private CanvasGroup glowCanvasGroup;

    private Vector3 originalScale;
    private Quaternion originalRotation;
    private bool isSoundOn = true;

    private void Awake()
    {
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;
        if (glowCanvasGroup == null && glowImage != null) glowCanvasGroup = glowImage.gameObject.AddComponent<CanvasGroup>();
    }

    private void Start()
    {
        StartCoroutine(GlowAnimation());
    }

    public void SetSoundState(bool isOn)
    {
        isSoundOn = isOn;
    }

    private IEnumerator GlowAnimation()
    {
        while (true)
        {
            float elapsed = 0;
            float duration = 2f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float val = (Mathf.Sin(t * Mathf.PI * 2) + 1f) / 2f;

                if (glowCanvasGroup != null)
                {
                    float minAlpha = isSoundOn ? 0.5f : 0.2f;
                    float maxAlpha = isSoundOn ? 0.8f : 0.4f;
                    glowCanvasGroup.alpha = Mathf.Lerp(minAlpha, maxAlpha, val);
                }
                yield return null;
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        StopCoroutine("HoverAnim");
        StartCoroutine("HoverAnim", true);
        if (borderImage != null) borderImage.color = new Color(1, 1, 1, 0.6f); // Hover border
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StopCoroutine("HoverAnim");
        StartCoroutine("HoverAnim", false);
        if (borderImage != null) borderImage.color = new Color(1, 1, 1, 0.4f); // Default border
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.localScale = originalScale * 0.9f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.localScale = originalScale * 1.15f;
    }

    private IEnumerator HoverAnim(bool entering)
    {
        Vector3 targetScale = entering ? originalScale * 1.15f : originalScale;
        Quaternion targetRot = entering ? Quaternion.Euler(0, 0, 5f) : originalRotation;
        
        float elapsed = 0;
        float duration = 0.3f;
        Vector3 startScale = transform.localScale;
        Quaternion startRot = transform.localRotation;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            transform.localRotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
        transform.localScale = targetScale;
        transform.localRotation = targetRot;
    }
}
