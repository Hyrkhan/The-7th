using UnityEngine;

/// <summary>
/// Plays the scout's directional sprite frames and footsteps from PlayerMovement's state.
/// Side frames face right and are flipped for left.
/// </summary>
[RequireComponent(typeof(PlayerMovement), typeof(SpriteRenderer))]
public class ScoutAnimator : MonoBehaviour
{
    [Header("Frames")]
    [SerializeField] private Sprite[] sideIdle;
    [SerializeField] private Sprite[] sideWalk;
    [SerializeField] private Sprite[] sideRun;
    [SerializeField] private Sprite[] frontIdle;
    [SerializeField] private Sprite[] frontWalk;
    [SerializeField] private Sprite[] backIdle;
    [SerializeField] private Sprite[] backWalk;

    [Header("Timing (frames per second)")]
    [SerializeField, Min(0.1f)] private float idleRate = 3f;
    [SerializeField, Min(0.1f)] private float walkRate = 13f;
    [SerializeField, Min(0.1f)] private float runRate = 18f;

    [Header("Footsteps")]
    [SerializeField] private AudioSource footstepSource;
    [SerializeField] private AudioClip[] footsteps;
    [SerializeField, Range(0f, 1f)] private float footstepVolume = 0.35f;

    private PlayerMovement movement;
    private SpriteRenderer spriteRenderer;
    private Sprite[] currentFrames;
    private float frameTime;
    private int lastFrame;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        bool moving = movement.IsMoving;
        Sprite[] frames = FramesFor(movement.Facing, moving, movement.IsRunning);
        if (frames == null || frames.Length == 0) return;

        if (frames != currentFrames)
        {
            currentFrames = frames;
            frameTime = 0f;
            lastFrame = -1;
        }

        frameTime += Time.deltaTime * (!moving ? idleRate : movement.IsRunning ? runRate : walkRate);
        int frame = (int)frameTime % frames.Length;
        spriteRenderer.sprite = frames[frame];
        spriteRenderer.flipX = movement.Facing == ScoutFacing.Left;

        // Each walk or run cycle has two footfalls, a quarter and three quarters of the way through.
        int half = Mathf.Max(1, frames.Length / 2);
        if (moving && frame != lastFrame && frame % half == half / 2) PlayFootstep();
        lastFrame = frame;
    }

    private Sprite[] FramesFor(ScoutFacing facing, bool moving, bool running)
    {
        switch (facing)
        {
            case ScoutFacing.Near: return moving ? frontWalk : frontIdle;
            case ScoutFacing.Far: return moving ? backWalk : backIdle;
            default: return running ? sideRun : moving ? sideWalk : sideIdle;
        }
    }

    private void PlayFootstep()
    {
        if (footstepSource == null || footsteps == null || footsteps.Length == 0) return;
        footstepSource.pitch = Random.Range(0.92f, 1.08f);
        footstepSource.PlayOneShot(footsteps[Random.Range(0, footsteps.Length)], footstepVolume);
    }
}
