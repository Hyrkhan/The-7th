using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MissionOnePrototype : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform tracks;
    [SerializeField] private Transform waterway;
    [SerializeField] private Transform source;
    [SerializeField, Min(0.5f)] private float interactionDistance = 2.2f;
    [Tooltip("How far in depth the scout can be from a target. 1 is the whole near-to-far strip.")]
    [SerializeField, Range(0.05f, 1f)] private float interactionDepth = 0.45f;

    [Header("Interaction cue")]
    [SerializeField] private SpriteRenderer interactIcon;
    [SerializeField] private AudioSource cueSource;
    [SerializeField] private AudioClip focusCue;
    [SerializeField] private AudioClip confirmCue;
    [SerializeField] private Vector3 tracksIconOffset = new Vector3(0f, 1.95f, 0f);
    [SerializeField] private Vector3 waterwayIconOffset = new Vector3(0f, 2.15f, 0f);
    [SerializeField] private Vector3 sourceIconOffset = new Vector3(0f, 1.9f, 0f);

    [Header("After the report")]
    [SerializeField] private string nextScene = "CommandRoom";

    // Design doc 5.2: yellow is an optional one-time action, blue is required progression.
    private static readonly Color OptionalColor = new Color(1f, 0.82f, 0.3f);
    private static readonly Color ProgressColor = new Color(0.36f, 0.68f, 1f);

    private PlayerMovement movement;
    private Rigidbody2D playerBody;
    private bool tracksInspected;
    private bool waterwayInspected;
    private bool sourceInspected;
    private bool missionReported;
    private bool conversationOpen;
    private int lineIndex;
    private float fade;
    private string[] currentLines;
    private string prompt = "Follow the path to the blocked stream.";
    private string objective = "Find out why the stream has dwindled.";
    private ConversationKind pendingConversation;
    private Transform focus;
    private Vector3 iconScale = Vector3.one;

    private readonly string[] waterwayLines =
    {
        "Only a thin trickle reaches the old route.",
        "Uprooted trees, boulders, and soil block most of the stream.",
        "A landslide could explain the blockage, but I need to check the source first."
    };

    private readonly string[] sourceLines =
    {
        "The waterfall is still flowing.",
        "Water is pooling behind the collapse and diverting away from its old channel.",
        "The collapse is probably why our stream has dwindled. I have enough to report."
    };

    private readonly string[] tracksLines =
    {
        "Heavy tread marks cut across the path and continue over the streambank.",
        "Something large and mechanical passed through here recently.",
        "I can't tell who made them from the tracks alone."
    };

    private void Start()
    {
        ScoutRecord.Clear();
        if (player == null) player = FindTransform("Player");
        if (tracks == null) tracks = FindTransform("Tracks");
        if (waterway == null) waterway = FindTransform("Blocked Waterway");
        if (source == null) source = FindTransform("Waterfall Source");

        if (player == null || tracks == null || waterway == null || source == null)
        {
            Debug.LogError("MissionOnePrototype needs Player, Tracks, Blocked Waterway, and Waterfall Source scene objects.", this);
            enabled = false;
            return;
        }

        movement = player.GetComponent<PlayerMovement>();
        playerBody = player.GetComponent<Rigidbody2D>();
        if (interactIcon != null)
        {
            iconScale = interactIcon.transform.localScale;
            interactIcon.enabled = false;
        }
        UpdatePrompt();
    }

    private static Transform FindTransform(string objectName)
    {
        GameObject found = GameObject.Find(objectName);
        return found != null ? found.transform : null;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (conversationOpen)
        {
            if (keyboard.eKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
                AdvanceConversation();
            return;
        }

        UpdateFocus();
        UpdatePrompt();

        if (focus == null || !keyboard.eKey.wasPressedThisFrame) return;

        if (focus == tracks)
            BeginConversation(tracksLines, ConversationKind.Tracks);
        else if (focus == source)
            BeginConversation(sourceLines, ConversationKind.Source);
        else if (!waterwayInspected)
            BeginConversation(waterwayLines, ConversationKind.Waterway);
        else
            BeginConversation(new[] { "The source is still flowing, but the collapse is diverting the water.", "I should report what I found to the elder." }, ConversationKind.Report);
    }

    private void LateUpdate()
    {
        UpdateIcon();
    }

    // The closest target with something to do gets the focus, so nearby targets never compete for E.
    private void UpdateFocus()
    {
        Transform next = ClosestAvailable(1f);
        if (next != null && next != focus) PlayCue(focusCue);
        focus = next;
    }

    private Transform ClosestAvailable(float reach)
    {
        Transform closest = null;
        float closestDistance = reach;
        foreach (Transform target in new[] { tracks, waterway, source })
        {
            float distance = InteractionDistanceTo(target);
            if (distance > closestDistance || !HasAction(target)) continue;
            closest = target;
            closestDistance = distance;
        }
        return closest;
    }

    private bool HasAction(Transform target)
    {
        if (target == tracks) return !tracksInspected;
        if (target == source) return waterwayInspected && !sourceInspected;
        return !waterwayInspected || (sourceInspected && !missionReported);
    }

    // Bright and bobbing when E will work; small and faded when the scout still has to step closer.
    private void UpdateIcon()
    {
        if (interactIcon == null) return;

        Transform target = conversationOpen ? null : focus != null ? focus : ClosestAvailable(2f);
        interactIcon.enabled = target != null;
        if (target == null) return;

        bool ready = target == focus;
        Color color = target == waterway && waterwayInspected ? ProgressColor : OptionalColor;
        color.a = ready ? 1f : 0.45f;
        Vector3 offset = target == tracks ? tracksIconOffset : target == source ? sourceIconOffset : waterwayIconOffset;
        if (ready) offset.y += Mathf.Sin(Time.time * 4f) * 0.05f;

        interactIcon.color = color;
        interactIcon.transform.position = target.position + offset;
        interactIcon.transform.localScale = iconScale * (ready ? 1f : 0.7f);
    }

    private void PlayCue(AudioClip clip)
    {
        if (cueSource != null && clip != null) cueSource.PlayOneShot(clip);
    }

    private bool IsNear(Transform target)
    {
        return InteractionDistanceTo(target) <= 1f;
    }

    // 1 is the edge of the interaction range, measured as an ellipse along the route and in depth.
    private float InteractionDistanceTo(Transform target)
    {
        if (target == null || movement == null) return float.PositiveInfinity;
        Vector2 delta = movement.RoutePosition - movement.RoutePositionFromProjectedPosition(target.position);
        return new Vector2(delta.x / interactionDistance, delta.y / interactionDepth).magnitude;
    }

    private void BeginConversation(string[] lines, ConversationKind kind)
    {
        currentLines = lines;
        lineIndex = 0;
        conversationOpen = true;
        if (movement != null) movement.SetMovementEnabled(false);
        else if (playerBody != null) playerBody.linearVelocity = Vector2.zero;
        pendingConversation = kind;
        focus = null;
        PlayCue(confirmCue);
    }

    private void AdvanceConversation()
    {
        lineIndex++;
        if (lineIndex < currentLines.Length) return;

        conversationOpen = false;
        if (movement != null) movement.SetMovementEnabled(pendingConversation != ConversationKind.Report);

        switch (pendingConversation)
        {
            case ConversationKind.Waterway:
                waterwayInspected = true;
                ScoutRecord.Add(Finding.Blockage);
                objective = "Follow the stream right and inspect its source.";
                break;
            case ConversationKind.Tracks:
                tracksInspected = true;
                ScoutRecord.Add(Finding.Tracks);
                break;
            case ConversationKind.Source:
                sourceInspected = true;
                objective = "Return to the waterway and report your findings.";
                break;
            case ConversationKind.Report:
                missionReported = true;
                objective = "Return to the settlement.";
                prompt = "Heading back to the settlement.";
                ScoutRecord.FinishMission();
                StartCoroutine(ReturnToSettlement());
                break;
        }

        UpdatePrompt();
    }

    private IEnumerator ReturnToSettlement()
    {
        while (fade < 1f)
        {
            fade = Mathf.MoveTowards(fade, 1f, Time.deltaTime / 0.8f);
            yield return null;
        }
        SceneManager.LoadScene(nextScene);
    }

    private void UpdatePrompt()
    {
        if (conversationOpen || missionReported) return;

        if (focus == tracks && !tracksInspected)
            prompt = "E  Inspect the machinery tracks (optional)";
        else if (focus == null && IsNear(tracks) && !IsNear(waterway))
            prompt = "The tracks show heavy machinery crossed here; its owner is unknown.";
        else if (IsNear(waterway))
            prompt = waterwayInspected && sourceInspected
                ? "E  Return and report"
                : waterwayInspected
                    ? "Follow the channel to the waterfall source."
                    : "E  Examine the waterway";
        else if (IsNear(source))
            prompt = !waterwayInspected
                ? "Inspect the blocked waterway first."
                : sourceInspected
                    ? "Source checked. Return to the waterway."
                    : "E  Check the waterfall source";
        else
            prompt = waterwayInspected
                ? "Follow the channel to the waterfall source."
                : "Follow the path to the blocked stream.";
    }

    private void OnGUI()
    {
        float scale = Mathf.Clamp(Screen.height / 720f, 0.75f, 1.6f);
        int fontSize = Mathf.RoundToInt(21f * scale);
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(15f * scale), fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.71f, 0.88f, 0.83f) } };
        GUIStyle bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = fontSize, wordWrap = true, normal = { textColor = Color.white } };
        GUIStyle hintStyle = new GUIStyle(bodyStyle) { fontSize = Mathf.RoundToInt(15f * scale), normal = { textColor = new Color(0.85f, 0.88f, 0.88f) } };

        DrawPanel(new Rect(18f * scale, 18f * scale, 430f * scale, 104f * scale), new Color(0.04f, 0.08f, 0.09f, 0.84f));
        GUI.Label(new Rect(36f * scale, 29f * scale, 390f * scale, 24f * scale), "MISSION 01  /  THE OLD ROUTE", titleStyle);
        GUI.Label(new Rect(36f * scale, 57f * scale, 390f * scale, 52f * scale), "Objective: " + objective, bodyStyle);

        DrawPanel(new Rect(18f * scale, Screen.height - 66f * scale, 460f * scale, 48f * scale), new Color(0.04f, 0.08f, 0.09f, 0.74f));
        GUI.Label(new Rect(34f * scale, Screen.height - 56f * scale, 430f * scale, 30f * scale), "WASD / Arrows  Move     Shift  Run     E  Interact", hintStyle);

        if (conversationOpen)
        {
            float panelHeight = 176f * scale;
            Rect panel = new Rect(18f * scale, Screen.height - panelHeight - 84f * scale, Screen.width - 36f * scale, panelHeight);
            DrawPanel(panel, new Color(0.035f, 0.055f, 0.065f, 0.94f));
            GUI.Label(new Rect(panel.x + 22f * scale, panel.y + 14f * scale, panel.width - 44f * scale, 24f * scale), "SCOUT'S NOTES", titleStyle);
            GUI.Label(new Rect(panel.x + 22f * scale, panel.y + 49f * scale, panel.width - 44f * scale, 78f * scale), currentLines[lineIndex], bodyStyle);
            GUI.Label(new Rect(panel.x + 22f * scale, panel.y + panel.height - 35f * scale, panel.width - 44f * scale, 24f * scale), "Press E to continue", hintStyle);
        }
        else if (IsNear(tracks) || IsNear(waterway) || IsNear(source) || missionReported)
        {
            DrawPanel(new Rect(Screen.width - 390f * scale, Screen.height - 112f * scale, 372f * scale, 42f * scale), new Color(0.04f, 0.08f, 0.09f, 0.84f));
            GUI.Label(new Rect(Screen.width - 375f * scale, Screen.height - 105f * scale, 345f * scale, 30f * scale), prompt, hintStyle);
        }

        if (fade > 0f) DrawPanel(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, fade));
    }

    private static void DrawPanel(Rect rect, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = old;
    }

    private enum ConversationKind
    {
        Waterway,
        Tracks,
        Source,
        Report
    }
}
