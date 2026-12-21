using UnityEngine;

/// <summary>
/// Scrolls two identical SpriteRenderer tiles at a parallax speed and repositions
/// each tile after it leaves the camera view, creating a continuous horizontal loop.
/// </summary>
public class ParallaxLoop : MonoBehaviour
{
    [SerializeField] private SpriteRenderer firstTile;
    [SerializeField] private SpriteRenderer secondTile;
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0f)] private float parallaxFactor = 0.5f;

    private float tileWidth;
    private float previousCameraX;

    private void Start()
    {
        if (firstTile == null || secondTile == null)
        {
            Debug.LogError("Assign both tile SpriteRenderers on ParallaxLoop.", this);
            enabled = false;
            return;
        }

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (cameraTransform == null)
        {
            Debug.LogError("ParallaxLoop needs a camera Transform.", this);
            enabled = false;
            return;
        }

        tileWidth = firstTile.bounds.size.x;
        if (tileWidth <= 0f)
        {
            Debug.LogError("The first parallax tile has no width.", this);
            enabled = false;
            return;
        }

        Vector3 secondPosition = secondTile.transform.position;
        secondPosition.x = firstTile.transform.position.x + tileWidth;
        secondTile.transform.position = secondPosition;
        previousCameraX = cameraTransform.position.x;
    }

    private void LateUpdate()
    {
        float cameraX = cameraTransform.position.x;
        float cameraDeltaX = cameraX - previousCameraX;
        Vector3 movement = Vector3.right * (cameraDeltaX * parallaxFactor);
        firstTile.transform.position += movement;
        secondTile.transform.position += movement;
        previousCameraX = cameraX;

        float viewHalfWidth = cameraTransform.GetComponent<Camera>() is Camera camera && camera.orthographic
            ? camera.orthographicSize * camera.aspect
            : tileWidth;
        float viewLeft = cameraX - viewHalfWidth;
        float viewRight = cameraX + viewHalfWidth;

        WrapTile(firstTile, secondTile, viewLeft, viewRight);
        WrapTile(secondTile, firstTile, viewLeft, viewRight);
    }

    private void WrapTile(SpriteRenderer tile, SpriteRenderer otherTile, float viewLeft, float viewRight)
    {
        Bounds bounds = tile.bounds;
        Vector3 position = tile.transform.position;

        if (bounds.max.x < viewLeft)
        {
            position.x = otherTile.bounds.max.x;
            tile.transform.position = position;
        }
        else if (bounds.min.x > viewRight)
        {
            position.x = otherTile.bounds.min.x - tile.bounds.size.x;
            tile.transform.position = position;
        }
    }
}
