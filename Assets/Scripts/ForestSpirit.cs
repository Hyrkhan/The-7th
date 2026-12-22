using UnityEngine;

/// <summary>
/// A small decorative spirit. It hovers, blinks, watches the scout, and fades away when they come close.
/// It has no gameplay effect.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class ForestSpirit : MonoBehaviour
{
    [SerializeField] private Transform scout;
    [SerializeField] private Sprite openEyes;
    [SerializeField] private Sprite closedEyes;
    [SerializeField, Range(0f, 1f)] private float visibleAlpha = 0.8f;
    [Tooltip("The spirit hides when the scout is closer than this along the route.")]
    [SerializeField, Min(0f)] private float shyDistance = 2.5f;
    [SerializeField, Min(0.1f)] private float fadeTime = 0.8f;
    [SerializeField] private float bobHeight = 0.08f;
    [SerializeField] private float wanderDistance = 0.35f;

    private SpriteRenderer spriteRenderer;
    private Vector3 home;
    private float phase;
    private float alpha;
    private float nextBlink;
    private bool hiding;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        home = transform.localPosition;
        phase = Random.value * 10f;
        nextBlink = Time.time + Random.Range(1f, 4f);
    }

    private void Update()
    {
        float t = Time.time + phase;
        float toScout = scout != null ? scout.position.x - transform.position.x : float.PositiveInfinity;

        // A wider distance to come back out stops it flickering at the edge.
        hiding = Mathf.Abs(toScout) < (hiding ? shyDistance * 1.4f : shyDistance);
        alpha = Mathf.MoveTowards(alpha, hiding ? 0f : visibleAlpha, Time.deltaTime * visibleAlpha / fadeTime);

        float sink = (1f - alpha / Mathf.Max(0.01f, visibleAlpha)) * 0.35f;
        transform.localPosition = home + new Vector3(
            Mathf.Sin(t * 0.31f) * wanderDistance,
            Mathf.Sin(t * 1.3f) * bobHeight - sink,
            0f);
        transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.9f) * 4f);

        if (Time.time >= nextBlink + 0.14f) nextBlink = Time.time + Random.Range(1.5f, 5f);
        spriteRenderer.sprite = Time.time >= nextBlink ? closedEyes : openEyes;
        if (scout != null) spriteRenderer.flipX = toScout < 0f;

        Color color = spriteRenderer.color;
        color.a = alpha * (0.85f + 0.15f * Mathf.Sin(t * 2.1f));
        spriteRenderer.color = color;
    }
}
