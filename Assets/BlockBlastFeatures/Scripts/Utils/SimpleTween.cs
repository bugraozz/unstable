using System;
using System.Collections;
using UnityEngine;

public static class SimpleTween
{
    public static IEnumerator Move(Transform target, Vector3 endPos, float duration, Action onComplete = null)
    {
        return Move(target, endPos, duration, false, onComplete);
    }

    public static IEnumerator Move(Transform target, Vector3 endPos, float duration, bool useUnscaledTime, Action onComplete = null)
    {
        Vector3 startPos = target.position;
        float elapsed = 0;

        while (elapsed < duration)
        {
            if (target == null) yield break;
            target.position = Vector3.Lerp(startPos, endPos, elapsed / duration);
            elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            yield return null;
        }

        if (target != null) target.position = endPos;
        onComplete?.Invoke();
    }

    public static IEnumerator Scale(Transform target, Vector3 endScale, float duration, Action onComplete = null)
    {
        return Scale(target, endScale, duration, false, onComplete);
    }

    public static IEnumerator Scale(Transform target, Vector3 endScale, float duration, bool useUnscaledTime, Action onComplete = null)
    {
        Vector3 startScale = target.localScale;
        float elapsed = 0;

        while (elapsed < duration)
        {
            if (target == null) yield break;
            target.localScale = Vector3.Lerp(startScale, endScale, elapsed / duration);
            elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            yield return null;
        }

        if (target != null) target.localScale = endScale;
        onComplete?.Invoke();
    }

    public static IEnumerator Rotate(Transform target, Vector3 endEuler, float duration, Action onComplete = null)
    {
        return Rotate(target, endEuler, duration, false, onComplete);
    }

    public static IEnumerator Rotate(Transform target, Vector3 endEuler, float duration, bool useUnscaledTime, Action onComplete = null)
    {
        Quaternion startRot = target.rotation;
        Quaternion endRot = Quaternion.Euler(endEuler);
        float elapsed = 0;

        while (elapsed < duration)
        {
            if (target == null) yield break;
            target.rotation = Quaternion.Lerp(startRot, endRot, elapsed / duration);
            elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            yield return null;
        }

        if (target != null) target.rotation = endRot;
        onComplete?.Invoke();
    }

    public static IEnumerator ScalePop(Transform target, Vector3 popScale, float duration, Action onComplete = null)
    {
        Vector3 startScale = target.localScale;
        float halfDuration = duration / 2f;
        float elapsed = 0;

        // Phase 1: Scale up to popScale
        while (elapsed < halfDuration)
        {
            if (target == null) yield break;
            target.localScale = Vector3.Lerp(startScale, popScale, elapsed / halfDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Phase 2: Scale down to zero
        elapsed = 0;
        while (elapsed < halfDuration)
        {
            if (target == null) yield break;
            target.localScale = Vector3.Lerp(popScale, Vector3.zero, elapsed / halfDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (target != null) target.localScale = Vector3.zero;
        onComplete?.Invoke();
    }
}
