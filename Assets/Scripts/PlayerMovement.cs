using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField, Min(1f)] private float fallGravityMultiplier = 1.5f;
    [SerializeField, Range(0f, 1f)] private float jumpCutMultiplier = 0.5f;
    [SerializeField, Range(0f, 1f)] private float groundNormalThreshold = 0.5f;

    private Rigidbody2D body;
    private float baseGravityScale;
    private float horizontalInput;
    private bool jumpQueued;
    private bool jumpReleaseQueued;
    private bool isGrounded;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        baseGravityScale = body.gravityScale;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            horizontalInput = 0f;
            return;
        }

        horizontalInput = (keyboard.dKey.isPressed ? 1f : 0f)
                        - (keyboard.aKey.isPressed ? 1f : 0f);

        if (keyboard.wKey.wasPressedThisFrame)
        {
            jumpQueued = true;
        }

        if (keyboard.wKey.wasReleasedThisFrame)
        {
            jumpReleaseQueued = true;
        }
    }

    private void FixedUpdate()
    {
        Vector2 velocity = body.linearVelocity;
        velocity.x = horizontalInput * moveSpeed;

        if (jumpQueued && isGrounded)
        {
            velocity.y = jumpForce;
        }

        if (jumpReleaseQueued && velocity.y > 0f)
        {
            velocity.y *= jumpCutMultiplier;
        }

        body.linearVelocity = velocity;
        body.gravityScale = !isGrounded && velocity.y < 0f
            ? baseGravityScale * fallGravityMultiplier
            : baseGravityScale;

        jumpQueued = false;
        jumpReleaseQueued = false;
        isGrounded = false;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y >= groundNormalThreshold)
            {
                isGrounded = true;
                return;
            }
        }
    }
}
