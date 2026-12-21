using UnityEngine;
using UnityEngine.InputSystem;

public class MissionOnePrototype : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform tracks;
    [SerializeField] private Transform waterway;
    [SerializeField] private Transform source;
    [SerializeField, Min(0.5f)] private float interactionDistance = 2.2f;

    private PlayerMovement movement;
    private Rigidbody2D playerBody;
    private bool tracksInspected;
    private bool waterwayInspected;
    private bool sourceInspected;
    private bool missionReported;
    private bool conversationOpen;
    private int lineIndex;
    private string[] currentLines;
    private string prompt = "Follow the white grid to the blocked channel.";
    private string objective = "Find out why the stream has dwindled.";
    private ConversationKind pendingConversation;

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
        "The blockage is disrupting the settlement's water supply. I have enough to report."
    };

    private readonly string[] tracksLines =
    {
        "Heavy tread marks cut across the path and continue over the streambank.",
        "Something large and mechanical passed through here recently.",
        "I can't tell who made them from the tracks alone."
    };

    private void Start()
    {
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

        bool nearTracks = IsNear(tracks);
        bool nearWaterway = IsNear(waterway);
        bool nearSource = IsNear(source);
        UpdatePrompt();

        if (!keyboard.eKey.wasPressedThisFrame) return;

        if (nearTracks && !tracksInspected)
            BeginConversation(tracksLines, ConversationKind.Tracks);
        else if (nearWaterway && waterwayInspected && sourceInspected && !missionReported)
            BeginConversation(new[] { "The source is still flowing, but the collapse is diverting the water.", "I should report what I found to the elder." }, ConversationKind.Report);
        else if (nearWaterway && !waterwayInspected)
            BeginConversation(waterwayLines, ConversationKind.Waterway);
        else if (nearSource && waterwayInspected && !sourceInspected)
            BeginConversation(sourceLines, ConversationKind.Source);
        else if (nearSource && !waterwayInspected)
            prompt = "Inspect the blocked waterway first.";
        else if (nearWaterway && waterwayInspected && !sourceInspected)
            prompt = "Follow the channel to the waterfall source.";
    }

    private bool IsNear(Transform target)
    {
        if (target == null || movement == null) return false;
        Vector2 targetRoutePosition = movement.RoutePositionFromProjectedPosition(target.position);
        Vector2 delta = movement.RoutePosition - targetRoutePosition;
        return Mathf.Pow(delta.x / interactionDistance, 2f) + Mathf.Pow(delta.y / 0.16f, 2f) <= 1f;
    }

    private void BeginConversation(string[] lines, ConversationKind kind)
    {
        currentLines = lines;
        lineIndex = 0;
        conversationOpen = true;
        if (movement != null) movement.SetMovementEnabled(false);
        else if (playerBody != null) playerBody.linearVelocity = Vector2.zero;
        pendingConversation = kind;
    }

    private void AdvanceConversation()
    {
        lineIndex++;
        if (lineIndex < currentLines.Length) return;

        conversationOpen = false;
        if (movement != null) movement.SetMovementEnabled(true);

        switch (pendingConversation)
        {
            case ConversationKind.Waterway:
                waterwayInspected = true;
                objective = "Follow the stream right and inspect its source.";
                break;
            case ConversationKind.Tracks:
                tracksInspected = true;
                break;
            case ConversationKind.Source:
                sourceInspected = true;
                objective = "Return to the waterway and report your findings.";
                break;
            case ConversationKind.Report:
                missionReported = true;
                objective = "Mission investigation complete.";
                prompt = "Mission complete. Press Play again to restart.";
                break;
        }

        UpdatePrompt();
    }

    private void UpdatePrompt()
    {
        if (conversationOpen || missionReported) return;

        if (IsNear(tracks) && !tracksInspected)
            prompt = "E  Inspect the machinery tracks (optional)";
        else if (IsNear(tracks))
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
                : "Follow the white grid to the blocked channel.";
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
        GUI.Label(new Rect(34f * scale, Screen.height - 56f * scale, 430f * scale, 30f * scale), "A / D  Route    W / Up  Back / far    S / Down  Forward / near    E  Interact", hintStyle);

        if (tracks != null && IsNear(tracks) && !tracksInspected)
            DrawMarkerLabel(tracks, "TRACKS  ·  OPTIONAL", scale, new Color(1f, 0.82f, 0.48f));
        if (waterway != null && IsNear(waterway) && !waterwayInspected)
            DrawMarkerLabel(waterway, "BLOCKAGE", scale, new Color(0.58f, 0.95f, 0.96f));
        if (source != null && IsNear(source) && waterwayInspected && !sourceInspected)
            DrawMarkerLabel(source, "SOURCE", scale, new Color(0.65f, 0.84f, 1f));

        if (conversationOpen)
        {
            float panelHeight = 176f * scale;
            Rect panel = new Rect(18f * scale, Screen.height - panelHeight - 84f * scale, Screen.width - 36f * scale, panelHeight);
            DrawPanel(panel, new Color(0.035f, 0.055f, 0.065f, 0.94f));
            GUI.Label(new Rect(panel.x + 22f * scale, panel.y + 14f * scale, panel.width - 44f * scale, 24f * scale), "SCOUT'S NOTES", titleStyle);
            GUI.Label(new Rect(panel.x + 22f * scale, panel.y + 49f * scale, panel.width - 44f * scale, 78f * scale), currentLines[lineIndex], bodyStyle);
            GUI.Label(new Rect(panel.x + 22f * scale, panel.y + panel.height - 35f * scale, panel.width - 44f * scale, 24f * scale), "Press E to continue", hintStyle);
        }
        else if ((waterway != null && IsNear(waterway)) || (source != null && IsNear(source)) || missionReported)
        {
            DrawPanel(new Rect(Screen.width - 390f * scale, Screen.height - 112f * scale, 372f * scale, 42f * scale), new Color(0.04f, 0.08f, 0.09f, 0.84f));
            GUI.Label(new Rect(Screen.width - 375f * scale, Screen.height - 105f * scale, 345f * scale, 30f * scale), prompt, hintStyle);
        }
    }

    private static void DrawPanel(Rect rect, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = old;
    }

    private void DrawMarkerLabel(Transform marker, string label, float scale, Color color)
    {
        Vector3 screen = Camera.main.WorldToScreenPoint(marker.position);
        Rect rect = new Rect(screen.x - 70f * scale, Screen.height - screen.y - 50f * scale, 140f * scale, 28f * scale);
        GUIStyle style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(14f * scale), fontStyle = FontStyle.Bold, normal = { textColor = color } };
        GUI.Label(rect, label, style);
    }

    private enum ConversationKind
    {
        Waterway,
        Tracks,
        Source,
        Report
    }
}
