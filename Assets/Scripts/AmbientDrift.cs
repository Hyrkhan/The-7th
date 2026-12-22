using UnityEngine;

/// <summary>
/// Drifts clouds or mist sideways forever, wrapping around the camera so they never run out.
/// </summary>
public class AmbientDrift : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [Tooltip("World units per second. Negative drifts left.")]
    [SerializeField] private float speed = 0.1f;
    [Tooltip("1 stays with the camera like the sky; 0 stays with the ground.")]
    [SerializeField, Range(-1f, 1f)] private float parallaxFactor = 0.95f;
    [Tooltip("Must be wider than the view plus this sprite.")]
    [SerializeField, Min(1f)] private float wrapWidth = 40f;

    private float startOffset;
    private float startTime;

    private void Start()
    {
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        if (cameraTransform == null)
        {
            enabled = false;
            return;
        }

        startOffset = transform.position.x - cameraTransform.position.x * parallaxFactor;
        startTime = Time.time;
    }

    private void LateUpdate()
    {
        float cameraX = cameraTransform.position.x;
        float x = startOffset + speed * (Time.time - startTime) - cameraX * (1f - parallaxFactor);
        Vector3 position = transform.position;
        position.x = cameraX + Mathf.Repeat(x + wrapWidth * 0.5f, wrapWidth) - wrapWidth * 0.5f;
        transform.position = position;
    }
}
