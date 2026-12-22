using UnityEngine;
using UnityEngine.InputSystem;

public enum ScoutFacing { Right, Left, Near, Far }

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Walkable scene space")]
    [SerializeField, Min(0f)] private float routeMoveSpeed = 4f;
    [SerializeField, Min(0f)] private float depthMoveSpeed = 0.8f;
    [SerializeField, Min(1f)] private float runMultiplier = 1.8f;
    [Tooltip("Turn off for scenes where the scout must walk.")]
    [SerializeField] private bool canRun = true;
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
    private bool runHeld;

    // X is distance along the route. Y is normalized near/far depth, not screen height.
    public Vector2 RoutePosition => routePosition;
    public ScoutFacing Facing { get; private set; } = ScoutFacing.Right;
    public bool IsMoving => moveInput != Vector2.zero;
    public bool IsRunning => IsMoving && runHeld && canRun;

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
        runHeld = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;

        // Side view wins on diagonals; the front and back views are for moving purely in depth.
        if (horizontal != 0f) Facing = horizontal > 0f ? ScoutFacing.Right : ScoutFacing.Left;
        else if (depth != 0f) Facing = depth > 0f ? ScoutFacing.Far : ScoutFacing.Near;
    }

    private void FixedUpdate()
    {
        float step = (IsRunning ? runMultiplier : 1f) * Time.fixedDeltaTime;
        routePosition.x += moveInput.x * routeMoveSpeed * step;
        routePosition.y += moveInput.y * depthMoveSpeed * step;
        routePosition.x = Mathf.Clamp(routePosition.x, routeBounds.x, routeBounds.y);
        routePosition.y = Mathf.Clamp01(routePosition.y);
        ApplyDepthAppearance();
        body.MovePosition(ProjectedFootPosition());
    }

    private void LateUpdate()
    {
        ApplyDepthAppearance();
    }

    private void ApplyProjection()
    {
        transform.position = ProjectedFootPosition();
        ApplyDepthAppearance();
    }

    // The sprite's pivot is at the feet, so scaling with depth never lifts them off the ground.
    private Vector3 ProjectedFootPosition()
    {
        return Project(routePosition.x, routePosition.y, nearFootY, farFootY);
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
