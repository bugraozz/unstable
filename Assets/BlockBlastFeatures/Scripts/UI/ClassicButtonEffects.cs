using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

/// <summary>
/// Ultra-Premium Classic Button efektlerini ve animasyonlarını yönetir.
/// Kullanıcının verdiği spesifikasyonlara birebir sadık kalınmıştır.
/// </summary>
using UnityEngine.EventSystems;
using System.Collections;

public class ClassicButtonEffects : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private Vector3 originalScale;
    private bool isHovered = false;
    private Coroutine scaleCoroutine;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        StartScale(originalScale * 1.05f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        StartScale(originalScale);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        StartScale(originalScale * 0.95f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isHovered) StartScale(originalScale * 1.05f);
        else StartScale(originalScale);
    }

    private void StartScale(Vector3 target)
    {
        if (scaleCoroutine != null) StopCoroutine(scaleCoroutine);
        scaleCoroutine = StartCoroutine(AnimateScale(target));
    }

    private IEnumerator AnimateScale(Vector3 target)
    {
        float elapsed = 0;
        float duration = 0.15f;
        Vector3 start = transform.localScale;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(start, target, elapsed / duration);
            yield return null;
        }
        transform.localScale = target;
    }
}
