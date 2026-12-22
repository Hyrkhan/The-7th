using UnityEngine;

// Runs before the parallax scripts so every layer uses this frame's camera position.
[DefaultExecutionOrder(-100)]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f);
    [SerializeField] private bool followVertical;
    [SerializeField, Min(0f)] private float smoothTime = 0.15f;

    private Vector3 followVelocity;
    private float lockedY;

    private void Start()
    {
        if (target != null)
        {
            lockedY = target.position.y + offset.y;

            // Start in place instead of sliding in from wherever the camera was left in the scene.
            Vector3 start = target.position + offset;
            start.y = lockedY;
            transform.position = start;
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 targetPosition = target.position + offset;
        if (!followVertical)
        {
            targetPosition.y = lockedY;
        }

        if (smoothTime <= 0f)
        {
            transform.position = targetPosition;
            return;
        }

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref followVelocity,
            smoothTime);
    }
}
