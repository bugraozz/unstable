using UnityEngine;
using TMPro;

/// <summary>
/// Kombo ve skor yazılarının ekranda süzülüp kaybolmasını sağlar.
/// </summary>
public class FloatingEffect : MonoBehaviour
{
    [SerializeField] private float jumpDistance = 1.5f;
    [SerializeField] private float duration = 1.0f;
    [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);

    private TextMeshProUGUI _text;
    private float _timer;
    private Vector3 _startPos;

    private void Awake()
    {
        _text = GetComponentInChildren<TextMeshProUGUI>();
        _startPos = transform.position;
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        float normalizedTime = _timer / duration;

        // Yukarı süzülme
        transform.position = _startPos + Vector3.up * (jumpDistance * normalizedTime);

        // Alpha fade
        if (_text != null)
        {
            Color c = _text.color;
            c.a = fadeCurve.Evaluate(normalizedTime);
            _text.color = c;
        }

        // İmha
        if (_timer >= duration)
        {
            Destroy(gameObject);
        }
    }
}
