using UnityEngine;

/// <summary>
/// Gently rocks a sprite, like a plant in the wind, and can also make it slowly brighten and dim.
/// </summary>
public class AmbientSway : MonoBehaviour
{
    [SerializeField, Range(0f, 15f)] private float degrees = 1f;
    [SerializeField, Range(0f, 1f)] private float fadeAmount;
    [SerializeField, Min(0.1f)] private float period = 6f;

    private SpriteRenderer spriteRenderer;
    private Quaternion restRotation;
    private float restAlpha;
    private float phase;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        restRotation = transform.localRotation;
        restAlpha = spriteRenderer != null ? spriteRenderer.color.a : 1f;
        phase = Random.value * Mathf.PI * 2f;
    }

    private void Update()
    {
        float t = Time.time * Mathf.PI * 2f / period + phase;
        // Two waves of different lengths keep the motion from looking mechanical.
        float wave = Mathf.Sin(t) * 0.7f + Mathf.Sin(t * 2.3f) * 0.3f;
        if (degrees > 0f) transform.localRotation = restRotation * Quaternion.Euler(0f, 0f, wave * degrees);

        if (fadeAmount <= 0f || spriteRenderer == null) return;
        Color color = spriteRenderer.color;
        color.a = restAlpha * (1f - fadeAmount * (0.5f + 0.5f * wave));
        spriteRenderer.color = color;
    }
}
