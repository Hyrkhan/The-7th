using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Walkable scene space")]
    [SerializeField, Min(0f)] private float routeMoveSpeed = 4f;
    [SerializeField, Min(0f)] private float depthMoveSpeed = 0.8f;
    [SerializeField] private Vector2 routeBounds = new Vector2(-17f, 17f);
    [SerializeField, Range(0f, 1f)] private float startingDepth = 0.55f;

    [Header("Foreground to background projection")]
    [SerializeField] private float nearFootY = -2.7f;
    [SerializeField] private float farFootY = -1.75f;
    [SerializeField, Range(0.2f, 2f)] private float nearScale = 1.2f;
    [SerializeField, Range(0.2f, 2f)] private float farScale = 0.95f;
    [SerializeField] private int farSortingOrder = -5;
    [SerializeField] private int nearSortingOrder = 8;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private Vector3 baseScale;
    private Vector2 moveInput;
    private Vector2 routePosition;
    private bool movementEnabled = true;

    // X is distance along the route. Y is normalized near/far depth, not screen height.
    public Vector2 RoutePosition => routePosition;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;

        routePosition = new Vector2(transform.position.x, startingDepth);
        ApplyProjection();
    }

    private void Update()
    {
        if (!movementEnabled)
        {
            moveInput = Vector2.zero;
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            moveInput = Vector2.zero;
            return;
        }

        float horizontal = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
                         - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
        float depth = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
                    - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
        moveInput = Vector2.ClampMagnitude(new Vector2(horizontal, depth), 1f);
    }

    private void FixedUpdate()
    {
        routePosition.x += moveInput.x * routeMoveSpeed * Time.fixedDeltaTime;
        routePosition.y += moveInput.y * depthMoveSpeed * Time.fixedDeltaTime;
        routePosition.x = Mathf.Clamp(routePosition.x, routeBounds.x, routeBounds.y);
        routePosition.y = Mathf.Clamp01(routePosition.y);
        ApplyDepthAppearance();
        body.MovePosition(ProjectedPlayerCenter());
    }

    private void LateUpdate()
    {
        ApplyDepthAppearance();
    }

    private void ApplyProjection()
    {
        transform.position = ProjectedPlayerCenter();
        ApplyDepthAppearance();
    }

    private Vector3 ProjectedPlayerCenter()
    {
        Vector3 foot = Project(routePosition.x, routePosition.y, nearFootY, farFootY);
        float halfHeight = spriteRenderer != null ? spriteRenderer.sprite.bounds.extents.y * baseScale.y * ScaleAtDepth(routePosition.y) : 0f;
        foot.y += halfHeight;
        return foot;
    }

    private void ApplyDepthAppearance()
    {
        float size = ScaleAtDepth(routePosition.y);
        transform.localScale = new Vector3(baseScale.x * size, baseScale.y * size, baseScale.z);
        if (spriteRenderer != null)
            spriteRenderer.sortingOrder = Mathf.RoundToInt(Mathf.Lerp(nearSortingOrder, farSortingOrder, routePosition.y));
    }

    public Vector3 ProjectDepthPosition(float routeX, float depth, float z = -0.1f)
    {
        return Project(routeX, depth, nearFootY, farFootY, z);
    }

    public Vector2 RoutePositionFromProjectedPosition(Vector3 projectedPosition)
    {
        float depth = Mathf.InverseLerp(nearFootY, farFootY, projectedPosition.y);
        return new Vector2(projectedPosition.x, depth);
    }

    public float ScaleAtDepth(float depth)
    {
        return Mathf.Lerp(nearScale, farScale, Mathf.Clamp01(depth));
    }

    private static Vector3 Project(float routeX, float depth, float nearY, float farY, float z = 0f)
    {
        depth = Mathf.Clamp01(depth);
        return new Vector3(routeX, Mathf.Lerp(nearY, farY, depth), z);
    }

    public void SetMovementEnabled(bool value)
    {
        movementEnabled = value;
        moveInput = Vector2.zero;
    }
}
