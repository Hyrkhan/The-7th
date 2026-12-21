using UnityEngine;

/// <summary>
/// Moves a background layer by a fraction of the camera's movement.
/// Use smaller factors for distant layers and larger factors for closer layers.
/// </summary>
public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Vector2 parallaxFactor = new Vector2(0.1f, 0f);

    private Vector3 previousCameraPosition;

    private void Start()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (cameraTransform != null)
        {
            previousCameraPosition = cameraTransform.position;
        }
    }

    private void LateUpdate()
    {
        if (cameraTransform == null)
        {
            return;
        }

        Vector3 cameraDelta = cameraTransform.position - previousCameraPosition;
        transform.position += new Vector3(
            cameraDelta.x * parallaxFactor.x,
            cameraDelta.y * parallaxFactor.y,
            0f);

        previousCameraPosition = cameraTransform.position;
    }
}
