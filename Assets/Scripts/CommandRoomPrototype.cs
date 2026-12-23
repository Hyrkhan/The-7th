using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Command Room prototype: report to the elder and scout leader, then read the local map and journal.
/// The screen is laid out in code on a 1920 x 1080 page, so positions below are measured from its top left.
/// </summary>
public class CommandRoomPrototype : MonoBehaviour
{
    [Header("Room")]
    [SerializeField] private Sprite room;
    [SerializeField] private Sprite table;
    [SerializeField] private Sprite[] elderFrames;
    [SerializeField] private Sprite[] leaderFrames;

    [Header("Map and journal")]
    [SerializeField] private Sprite map;
    [SerializeField] private Sprite journalPage;
    [SerializeField] private Sprite[] solidZones;
    [SerializeField] private Sprite[] dashedZones;
    [Tooltip("In the order of the Race enum. The first one is for unclaimed signs.")]
    [SerializeField] private Sprite[] emblems;
    [SerializeField] private Sprite waterEmblem;

    [Header("Text and sound")]
    [SerializeField] private Font titleFont;
    [SerializeField] private Font bodyFont;
    [SerializeField] private Font boldFont;
    [SerializeField] private AudioSource cueSource;
    [SerializeField] private AudioClip selectCue;
    [SerializeField] private AudioClip confirmCue;

    private const float MapScale = 0.9f;
    private const string Elder = "Elder", Leader = "Scout Leader";

    private static readonly Color Ink = new Color(0.22f, 0.15f, 0.11f);
    private static readonly Color FadedInk = new Color(0.40f, 0.30f, 0.22f);
    private static readonly Color Panel = new Color(0.075f, 0.06f, 0.055f, 1f);
    private static readonly Color Light = new Color(0.96f, 0.91f, 0.82f);
    private static readonly Color Gold = new Color(0.93f, 0.76f, 0.45f);

    // Interaction colors, design doc 5.2.
    private static readonly Color White = new Color(0.93f, 0.92f, 0.89f);
    private static readonly Color Yellow = new Color(1f, 0.82f, 0.3f);
    private static readonly Color Blue = new Color(0.36f, 0.68f, 1f);
    private static readonly Color Red = new Color(0.93f, 0.33f, 0.28f);

    // Muted map inks in Race order, so they aren't mistaken for the interaction colors.
    private static readonly Color[] RaceInks =
    {
        new Color(0.30f, 0.26f, 0.24f), new Color(0.42f, 0.13f, 0.18f), new Color(0.56f, 0.45f, 0.18f), new Color(0.22f, 0.40f, 0.20f),
        new Color(0.36f, 0.24f, 0.48f), new Color(0.62f, 0.30f, 0.10f), new Color(0.08f, 0.38f, 0.38f)
    };

    // Centers and sizes in map picture pixels.
    private static readonly Dictionary<Place, Rect> Places = new Dictionary<Place, Rect>
    {
        { Place.OldRoute, new Rect(650, 480, 190, 135) }, { Place.Clearing, new Rect(1120, 600, 250, 185) }, { Place.Ridge, new Rect(690, 235, 270, 180) },
        { Place.NorthPass, new Rect(330, 215, 230, 160) }, { Place.SouthWoods, new Rect(560, 690, 250, 160) }
    };

    // What is really there. Only the test view may show this.
    private static readonly (Race race, Place place)[] RealWar = { (Race.Dwarves, Place.Clearing), (Race.Beastmen, Place.Ridge) };

    private readonly KnownWar known = new KnownWar();
    private readonly List<ReportTopic> privateNotes = new List<ReportTopic>();
    private readonly Queue<(string speaker, string line)> spoken = new Queue<(string, string)>();
    private readonly List<(Image image, Sprite[] frames)> people = new List<(Image, Sprite[])>();

    private RectTransform page, roomLayer, mapLayer, marksLayer, journalLayer, dialogueLayer, topicLayer, tutorialLayer;
    private Image backdrop, tableImage, fade;
    private Text dayText, speakerText, lineText, tutorialText, newsLabel;
    private Button newsButton, tutorialButton;
    private List<ScoutNews> news;
    private bool heldBack;
    private string waterReport = "";
    private int day = 1, newsIndex, tutorialStep;
    private bool showTruth, busy;
    private Action afterDialogue;

    public enum Stage { Setup, Report, Reaction, Map }
    public Stage CurrentStage { get; private set; }
    public KnownWar Known => known;
    public int TutorialStep => tutorialStep;
    public bool DialogueOpen => dialogueLayer != null && dialogueLayer.gameObject.activeSelf;

    private void Start()
    {
        BuildPage();
        if (ScoutRecord.CameFromMission) StartCoroutine(BeginReport());
        else ShowSetup();
    }

    private void Update()
    {
        for (int i = 0; i < people.Count; i++)
        {
            (Image image, Sprite[] frames) = people[i];
            if (frames != null && frames.Length > 0) image.sprite = frames[(int)(Time.time * 4f + i * 2.5f) % frames.Length];
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && DialogueOpen && !busy && (keyboard.eKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame))
            NextLine();
    }

    // ---------------------------------------------------------------- setup, for testing without the full mission

    private void ShowSetup()
    {
        CurrentStage = Stage.Setup;
        ShowRoom(true, 0.35f);
        RectTransform box = Box("Setup", page, 460, 180, 1000, 720, Panel);
        Label("Title", box, 50, 34, 900, 60, "What did the scout find?", titleFont, 46, Gold);
        Label("Note", box, 50, 98, 900, 64, "Test screen. The convoy and the Beastmen aren't in the mission yet, so choose them here.", bodyFont, 24, Light);

        (Finding finding, string text)[] choices =
        {
            (Finding.Blockage, "The blocked stream (always found)"), (Finding.Tracks, "Heavy machine tracks"), (Finding.Convoy, "Dwarven convoy in the clearing"),
            (Finding.ClawMarks, "Claw marks and a hidden trail"), (Finding.BeastmenCamp, "Beastmen camp (the scout was attacked)")
        };
        ScoutRecord.Add(Finding.Blockage);
        for (int i = 0; i < choices.Length; i++)
        {
            (Finding finding, string text) = choices[i];
            Text label = null;
            Button button = MakeButton("Find " + finding, box, 50, 185 + i * 78, 900, 66, "", White, () =>
            {
                // The camp can only be reached by following the claw marks.
                if (finding == Finding.Blockage) return;
                bool add = !ScoutRecord.Has(finding);
                List<Finding> keep = ScoutRecord.Found.Where(f => f != finding && !(finding == Finding.ClawMarks && !add && f == Finding.BeastmenCamp)).ToList();
                ScoutRecord.Clear();
                keep.ForEach(ScoutRecord.Add);
                if (add) ScoutRecord.Add(finding);
                if (add && finding == Finding.BeastmenCamp) ScoutRecord.Add(Finding.ClawMarks);
                foreach ((Finding f, string t) in choices) box.Find("Find " + f).GetComponentInChildren<Text>().text = Tick(f) + t;
            });
            label = button.GetComponentInChildren<Text>();
            label.text = Tick(finding) + text;
        }
        MakeButton("Begin", box, 600, 610, 350, 72, "Begin the report", Blue, () => { Destroy(box.gameObject); StartCoroutine(BeginReport()); });
    }

    private static string Tick(Finding finding) => ScoutRecord.Has(finding) ? "[x]   " : "[  ]   ";

    // ---------------------------------------------------------------- report

    private IEnumerator BeginReport()
    {
        busy = true;
        CurrentStage = Stage.Report;
        yield return Fade(1f, 0.35f);
        ShowRoom(true, 1f);
        yield return Fade(0f, 0.7f);
        busy = false;

        List<ReportTopic> topics = MissionOneReport.Topics().Where(t => ScoutRecord.Has(t.Finding)).ToList();
        Speak(() => AskTopic(topics, 0, new List<(string, string)>()), (Leader, "You're back. Sit, and tell us what you found."));
    }

    private void AskTopic(List<ReportTopic> topics, int index, List<(string, string)> replies)
    {
        if (index >= topics.Count)
        {
            StartCoroutine(React(replies));
            return;
        }

        ReportTopic topic = topics[index];
        topicLayer = Box("Topic", page, 260, 1040 - (150 + topic.Options.Length * 72), 1400, 150 + topic.Options.Length * 72, Panel);
        Label("Question", topicLayer, 44, 24, 1000, 52, topic.Question, titleFont, 38, Gold);
        Label("Count", topicLayer, 1056, 32, 300, 40, "What will you say?  " + (index + 1) + " / " + topics.Count, bodyFont, 22, FadedLight()).alignment = TextAnchor.UpperRight;
        for (int i = 0; i < topic.Options.Length; i++)
        {
            ReportOption option = topic.Options[i];
            bool lasting = option.Style == ReportStyle.Lie || option.Style == ReportStyle.Silent;
            MakeButton("Option " + option.Style, topicLayer, 44, 92 + i * 72, 1312, 62, TagOf(option.Style) + option.Label, lasting ? Red : Blue, () =>
            {
                Destroy(topicLayer.gameObject);
                foreach (Intel intel in option.Adds) known.Add(intel);
                if (topic.Finding == Finding.Blockage) waterReport = option.Label;
                if (option.Style == ReportStyle.Silent) heldBack = true;
                if (lasting) privateNotes.Add(topic);
                if (!string.IsNullOrEmpty(option.Reply)) replies.Add((option.ElderReplies ? Elder : Leader, option.Reply));
                AskTopic(topics, index + 1, replies);
            });
        }
    }

    private static string TagOf(ReportStyle style)
    {
        switch (style)
        {
            case ReportStyle.Saw: return "<color=#edc273>WHAT I SAW</color>    ";
            case ReportStyle.Think: return "<color=#edc273>WHAT I THINK</color>    ";
            case ReportStyle.Silent: return "<color=#edc273>HOLD BACK</color>    ";
            default: return "<color=#edc273>LIE</color>    ";
        }
    }

    // The report itself happens off-screen: fade out, fade in, and the others react.
    private IEnumerator React(List<(string, string)> replies)
    {
        busy = true;
        CurrentStage = Stage.Reaction;
        yield return Fade(1f, 0.6f);
        yield return new WaitForSeconds(0.5f);
        yield return Fade(0f, 0.7f);
        busy = false;

        if (heldBack) replies.Add((Leader, "You're quiet today. If anything else comes back to you, my door is open."));
        else if (replies.Count == 1) replies.Add((Leader, "Nothing else out there? Then we keep watching."));
        replies.Add((Leader, "Come. Let's put it on the map."));
        Speak(() => StartCoroutine(OpenMap()), replies.ToArray());
    }

    // ---------------------------------------------------------------- map

    private IEnumerator OpenMap()
    {
        busy = true;
        yield return Fade(1f, 0.35f);
        CurrentStage = Stage.Map;
        ShowRoom(false, 0.28f);
        BuildMap();
        yield return Fade(0f, 0.5f);
        busy = false;
        ShowTutorial(0);
    }

    private void BuildMap()
    {
        news = MissionOneReport.News();
        mapLayer = Area("Map Screen", page, 0, 0, 1920, 1080);
        Label("Title", mapLayer, 44, 26, 520, 56, "Around the settlement", titleFont, 44, Gold);
        dayText = Label("Day", mapLayer, 46, 84, 520, 36, "", bodyFont, 25, Light);

        RectTransform sheet = Picture("Map", mapLayer, 34, 134, 1400 * MapScale, 860 * MapScale, map).rectTransform;
        marksLayer = Area("Marks", sheet, 0, 0, 1400 * MapScale, 860 * MapScale);
        MapLabel("Home", sheet, 228, 640, "Home");
        MapLabel("Waterfall", sheet, 1130, 372, "Waterfall");

        Race[] races = { Race.Dravaryn, Race.Angels, Race.Elves, Race.Nexari, Race.Dwarves, Race.Beastmen };
        for (int i = 0; i < races.Length; i++)
        {
            Race race = races[i];
            RectTransform card = Box("Emblem " + race, mapLayer, 34 + i * 211, 922, 203, 124, new Color(0.80f, 0.71f, 0.55f));
            Picture("Icon", card, 65, 8, 74, 74, EmblemOf(race)).color = InkOf(race);
            Label("Name", card, 0, 84, 203, 34, race.ToString(), boldFont, 23, Ink).alignment = TextAnchor.MiddleCenter;
            Clickable(card.GetComponent<Image>(), () => { OpenJournal(race); Advance(0); });
        }

        journalLayer = Area("Journal", mapLayer, 1322, 40, 566, 796);
        newsButton = MakeButton("Let days pass", mapLayer, 1330, 850, 550, 66, "Let days pass", Yellow, PassDays);
        newsLabel = newsButton.GetComponentInChildren<Text>();
        MakeButton("Truth", mapLayer, 1330, 926, 550, 54, "Test view: show the truth", White, () =>
        {
            showTruth = !showTruth;
            mapLayer.Find("Truth").GetComponentInChildren<Text>().text = showTruth ? "Test view: hide the truth" : "Test view: show the truth";
            DrawMarks();
        });
        MakeButton("Start over", mapLayer, 1330, 990, 550, 54, "Start over", White, () =>
        {
            ScoutRecord.Clear();
            UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.name);
        });

        DrawMarks();
        ShowEmptyJournal();
    }

    private void MapLabel(string name, RectTransform sheet, float x, float y, string text)
    {
        Text label = Label(name, sheet, x * MapScale - 110, y * MapScale - 18, 220, 36, text, titleFont, 25, Ink);
        label.alignment = TextAnchor.MiddleCenter;
        label.raycastTarget = false;
    }

    private void DrawMarks()
    {
        foreach (Transform old in marksLayer) Destroy(old.gameObject);
        dayText.text = "Day " + day + ".  What we believe, not what is certain";

        if (showTruth)
        {
            foreach ((Race race, Place place) in RealWar)
            {
                Rect at = Places[place];
                RectTransform real = Area("True " + race, marksLayer, (at.x - at.width * 0.62f) * MapScale, (at.y - at.height * 0.62f) * MapScale, at.width * 1.24f * MapScale, at.height * 1.24f * MapScale);
                Image ring = real.gameObject.AddComponent<Image>();
                ring.sprite = solidZones[1];
                ring.color = new Color(1f, 1f, 1f, 0.75f);
                ring.raycastTarget = false;
                MapTag(real, real.sizeDelta.x / 2, -22, "TRUE: " + race);
            }
        }

        AddWaterMark();
        List<MapMark> marks = known.Marks();
        foreach (IGrouping<Place, MapMark> here in marks.GroupBy(m => m.Place))
        {
            int i = 0, count = here.Count();
            foreach (MapMark mark in here.OrderBy(m => m.Race)) AddMark(mark, count == 1 ? 0f : i++ - (count - 1) / 2f);
        }
    }

    private void AddWaterMark()
    {
        RectTransform mark = Area("Mark Water", marksLayer, 838 * MapScale, 520 * MapScale, 66, 66);
        Image icon = mark.gameObject.AddComponent<Image>();
        icon.sprite = waterEmblem;
        icon.color = new Color(0.16f, 0.32f, 0.42f);
        MapTag(mark, 33, 62, "Our stream");
        Clickable(icon, () => { OpenWaterPage(); Advance(1); });
    }

    // A small paper label, so the words stay readable over the drawing.
    private void MapTag(RectTransform parent, float centerX, float y, string text)
    {
        RectTransform tag = Box("Tag", parent, 0, y, 10, 30, new Color(0.93f, 0.86f, 0.72f, 0.94f));
        Text label = Label("Label", tag, 0, 0, 10, 30, text, boldFont, 22, Ink);
        float width = label.preferredWidth + 20;
        label.alignment = TextAnchor.MiddleCenter;
        label.rectTransform.sizeDelta = tag.sizeDelta = new Vector2(width, 30);
        tag.anchoredPosition = new Vector2(centerX - width / 2, -y);
        tag.GetComponent<Image>().raycastTarget = false;
    }

    // Solid edge: seen. Thick, darker area: confirmed by a second source. Dashed edge: only a guess.
    private void AddMark(MapMark mark, float shift)
    {
        Rect at = Places[mark.Place];
        float w = at.width * MapScale, h = at.height * MapScale;
        RectTransform zone = Area("Mark " + mark.Race + " " + mark.Place, marksLayer, at.x * MapScale - w / 2 + shift * w * 0.55f, at.y * MapScale - h / 2 + shift * h * 0.25f, w, h);
        bool guess = mark.Certainty == Certainty.Guessed || mark.Doubted;
        Sprite[] zones = guess ? dashedZones : solidZones;
        Image area = zone.gameObject.AddComponent<Image>();
        area.sprite = zones[(int)mark.Place % zones.Length];
        Color ink = InkOf(mark.Race);
        area.color = mark.Doubted ? new Color(ink.r, ink.g, ink.b, 0.45f) : ink;

        if (mark.Certainty == Certainty.Confirmed && !mark.Doubted)
        {
            Image fill = Picture("Confirmed", zone, 0, 0, w, h, area.sprite);
            fill.color = ink;
            fill.raycastTarget = false;
        }

        float size = Mathf.Min(84f, h * 0.58f);
        Image icon = Picture("Icon", zone, (w - size) / 2, (h - size) / 2 - 10, size, size, EmblemOf(mark.Race));
        icon.color = mark.Doubted ? new Color(Ink.r, Ink.g, Ink.b, 0.5f) : Ink;
        icon.raycastTarget = false;

        string text = mark.Doubted ? "In doubt" : mark.Certainty == Certainty.Guessed ? "Guessed" : mark.Certainty == Certainty.Seen ? "Seen" : "Confirmed";
        if (showTruth && mark.IsFalse) text += "  (FALSE)";
        MapTag(zone, w / 2, (h + size) / 2 - 10, text);
        Clickable(area, () => { OpenJournal(mark.Race); Advance(1); });
    }

    // ---------------------------------------------------------------- news from other scouts

    private void PassDays()
    {
        if (newsIndex >= news.Count) return;
        ScoutNews item = news[newsIndex++];
        day = item.Day;
        Intel intel = item.Adds;

        // Smoke says nothing about who made it, unless people already believe someone lives there.
        if (intel.Race == Race.Unknown && known.Knows(Race.Beastmen, intel.Place))
        {
            intel.Race = Race.Beastmen;
            intel.Certainty = Certainty.Guessed;
        }

        bool saidNorth = known.Knows(Race.Dwarves, Place.NorthPass);
        bool alreadySaid = known.Knows(intel.Race, intel.Place);
        bool knewOfTracks = known.Knows(Race.Unknown, Place.OldRoute) || known.Knows(Race.Dwarves, Place.OldRoute);
        known.Add(intel);

        List<(string, string)> lines = new List<(string, string)> { (item.Speaker, item.Line) };
        if (intel.Place == Place.Clearing)
        {
            if (saidNorth)
            {
                known.Doubt(Race.Dwarves, Place.NorthPass);
                lines.Add((Leader, "The clearing? You told us north. Maybe they moved. Or maybe one of us was wrong."));
            }
            else if (alreadySaid) lines.Add((Leader, "That matches what you told us. Two reports. I'm calling it confirmed."));
            else if (knewOfTracks) lines.Add((Leader, "Dwarves. That could explain the tracks you reported. Mark it."));
            else lines.Add((Leader, "Dwarves, that close, and this is the first we hear of it."));
        }
        else if (intel.Certainty == Certainty.Guessed) lines.Add((Leader, "A noise isn't a sighting. It goes on the map as a guess."));
        else lines.Add((Leader, "Two nights old already. Mark it, but don't trust it blindly."));

        if (newsIndex >= news.Count)
        {
            newsButton.interactable = false;
            newsLabel.text = "No more news in this test";
        }

        DrawMarks();
        OpenJournal(intel.Race);
        Speak(() => Advance(2), lines.ToArray());
    }

    // ---------------------------------------------------------------- journal

    private void ShowEmptyJournal()
    {
        RectTransform sheet = NewJournalPage(null, "Journal", Ink);
        Body(sheet, 140, 200, "Select an emblem below the map, or a mark on it, to read what you know.", FadedInk);
        Heading(sheet, 270, "How to read the map");
        Body(sheet, 322, 260, Strong("Dashed edge:") + " only a guess.\n" + Strong("Solid edge:") + " someone saw it.\n" + Strong("Darker area:") + " two sources agree.\n" + Strong("Faded:") + " another report disagrees.", Ink);
    }

    private RectTransform NewJournalPage(Sprite emblem, string title, Color ink)
    {
        foreach (Transform old in journalLayer) Destroy(old.gameObject);
        RectTransform sheet = Picture("Page", journalLayer, 0, 0, 566, 796, journalPage).rectTransform;
        if (emblem != null) Picture("Emblem", sheet, 44, 42, 92, 92, emblem).color = ink;
        Label("Title", sheet, emblem != null ? 154 : 46, 56, 380, 62, title, titleFont, 48, ink);
        return sheet;
    }

    public void OpenJournal(Race race)
    {
        RectTransform sheet = NewJournalPage(EmblemOf(race), race == Race.Unknown ? "Unclaimed signs" : race.ToString(), InkOf(race));
        float y = Body(sheet, 150, 130, MissionOneReport.About(race), Ink);
        Heading(sheet, y + 14, "Reports");
        y += 58;

        List<Intel> items = known.About(race).OrderByDescending(i => i.Day).ToList();
        if (items.Count == 0) y = Body(sheet, y, 60, "No sign of them near us.", FadedInk);
        foreach (Intel item in items)
        {
            bool confirmed = item.Certainty == Certainty.Seen && race != Race.Unknown && known.Marks().Any(m => m.Race == race && m.Place == item.Place && m.Certainty == Certainty.Confirmed);
            string tag = item.Doubted ? "IN DOUBT" : confirmed ? "CONFIRMED" : item.Certainty == Certainty.Guessed ? "GUESSED" : "SEEN";
            y = Body(sheet, y, 120, Strong(tag) + "  <color=#6b4d38>" + MissionOneReport.NameOf(item.Place) + ", day " + item.Day + ", " + item.Source.ToLowerInvariant() + "</color>\n" + item.Text, Ink) + 10;
        }
        OwnNotes(sheet, y, t => t.Page == race && t.Finding != Finding.Blockage);
    }

    private void OpenWaterPage()
    {
        RectTransform sheet = NewJournalPage(waterEmblem, "Our stream", new Color(0.16f, 0.32f, 0.42f));
        float y = Body(sheet, 150, 100, "The settlement's water comes down the old route from the waterfall.", Ink);
        Heading(sheet, y + 14, "Reports");
        y = Body(sheet, y + 58, 150, Strong("WHAT YOU TOLD THEM") + "\n" + waterReport, Ink) + 10;
        OwnNotes(sheet, y, t => t.Finding == Finding.Blockage);
    }

    // The journal belongs to the scout, so it also keeps what he never told the others.
    private void OwnNotes(RectTransform sheet, float y, Func<ReportTopic, bool> belongsHere)
    {
        List<string> notes = privateNotes.Where(belongsHere).Select(t => t.Truth).ToList();
        if (notes.Count == 0) return;
        Heading(sheet, y + 6, "Only you know");
        y += 48;
        foreach (string note in notes) y = Body(sheet, y, 110, note, new Color(0.50f, 0.13f, 0.11f)) + 8;
    }

    private void Heading(RectTransform sheet, float y, string text)
    {
        Label("Heading", sheet, 46, y, 474, 38, text, titleFont, 31, FadedInk);
        Box("Rule", sheet, 46, y + 37, 474, 2, new Color(FadedInk.r, FadedInk.g, FadedInk.b, 0.45f)).GetComponent<Image>().raycastTarget = false;
    }

    // Colored instead of bold: the built-in fake bold smears this font.
    private static string Strong(string text) => "<color=#8c3b1e>" + text + "</color>";

    /// <summary>Adds a paragraph and returns where the next one can start.</summary>
    private float Body(RectTransform sheet, float y, float maxHeight, string text, Color color)
    {
        Text label = Label("Text", sheet, 46, y, 474, maxHeight, text, bodyFont, 26, color);
        return y + Mathf.Min(label.preferredHeight, maxHeight);
    }

    // ---------------------------------------------------------------- tutorial: each step waits for the player to do it

    private void ShowTutorial(int step)
    {
        // The player may already have done this step.
        if (step == 2 && newsIndex > 0) step = 3;
        tutorialStep = step;
        if (tutorialLayer == null)
        {
            tutorialLayer = Box("Tutorial", page, 580, 22, 714, 104, Panel);
            Box("Edge", tutorialLayer, 0, 0, 6, 104, Gold);
            tutorialText = Label("Text", tutorialLayer, 28, 12, 660, 80, "", bodyFont, 25, Light);
            tutorialText.alignment = TextAnchor.MiddleLeft;
        }

        string[] steps =
        {
            "These are the six races of the war. <color=#edc273>Select an emblem</color> under the map to open its journal page.",
            "Marks show only what someone reported. <color=#edc273>Select a mark</color> on the map, like the one by the stream.",
            "Other scouts are still out there. Select <color=#edc273>Let days pass</color> to hear their news.",
            "The map shows what we <color=#edc273>believe</color>. News can be late or wrong. Now look around freely."
        };
        tutorialText.text = steps[step];
        if (step != steps.Length - 1) return;
        tutorialText.rectTransform.sizeDelta = new Vector2(520, 80);
        tutorialButton = MakeButton("Tutorial done", tutorialLayer, 568, 26, 126, 52, "Got it", White, () => tutorialLayer.gameObject.SetActive(false));
    }

    private void Advance(int finishedStep)
    {
        if (tutorialLayer != null && tutorialStep == finishedStep) ShowTutorial(finishedStep + 1);
    }

    // ---------------------------------------------------------------- dialogue

    private void Speak(Action then, params (string, string)[] lines)
    {
        spoken.Clear();
        foreach ((string, string) line in lines) spoken.Enqueue(line);
        afterDialogue = then;
        dialogueLayer.gameObject.SetActive(true);
        dialogueLayer.SetAsLastSibling();
        ShowLine();
    }

    private void ShowLine()
    {
        (string speaker, string line) = spoken.Dequeue();
        speakerText.text = speaker;
        lineText.text = line;
        if (people.Count < 2) return;
        people[0].image.color = CurrentStage == Stage.Map || speaker == Leader ? Color.white : new Color(0.55f, 0.52f, 0.5f);
        people[1].image.color = CurrentStage == Stage.Map || speaker == Elder ? Color.white : new Color(0.55f, 0.52f, 0.5f);
    }

    public void NextLine()
    {
        if (!DialogueOpen || busy) return;
        PlayCue(selectCue);
        if (spoken.Count > 0)
        {
            ShowLine();
            return;
        }
        dialogueLayer.gameObject.SetActive(false);
        foreach ((Image image, Sprite[] _) in people) image.color = Color.white;
        Action then = afterDialogue;
        afterDialogue = null;
        then?.Invoke();
    }

    // ---------------------------------------------------------------- page building

    private void BuildPage()
    {
        if (EventSystem.current == null)
        {
            GameObject events = new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        GameObject canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = Camera.main;
        canvas.planeDistance = 5f;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        page = new GameObject("Page", typeof(RectTransform)).GetComponent<RectTransform>();
        page.SetParent(canvasObject.transform, false);
        page.sizeDelta = new Vector2(1920, 1080);

        roomLayer = Area("Room", page, 0, 0, 1920, 1080);
        backdrop = Picture("Wall", roomLayer, 0, 0, 1920, 1080, room);
        people.Add((Picture("Scout Leader", roomLayer, 520, 236, 496, 620, leaderFrames[0]), leaderFrames));
        people.Add((Picture("Elder", roomLayer, 920, 236, 496, 620, elderFrames[0]), elderFrames));
        tableImage = Picture("Table", roomLayer, 0, 0, 1920, 1080, table);

        dialogueLayer = Area("Dialogue", page, 0, 0, 1920, 1080);
        Image catcher = dialogueLayer.gameObject.AddComponent<Image>();
        catcher.color = Color.clear;
        Button advance = dialogueLayer.gameObject.AddComponent<Button>();
        advance.transition = Selectable.Transition.None;
        advance.navigation = new Navigation { mode = Navigation.Mode.None };
        advance.onClick.AddListener(NextLine);
        RectTransform box = Box("Box", dialogueLayer, 260, 836, 1400, 208, Panel);
        box.GetComponent<Image>().raycastTarget = false;
        speakerText = Label("Speaker", box, 44, 22, 900, 46, "", titleFont, 34, Gold);
        lineText = Label("Line", box, 44, 74, 1312, 84, "", bodyFont, 30, Light);
        Label("Hint", box, 956, 164, 400, 32, "E or click to continue", bodyFont, 20, FadedLight()).alignment = TextAnchor.UpperRight;
        foreach (Graphic graphic in box.GetComponentsInChildren<Graphic>()) graphic.raycastTarget = false;
        dialogueLayer.gameObject.SetActive(false);

        RectTransform cover = Area("Fade", page, -2000, -2000, 5920, 5080);
        fade = cover.gameObject.AddComponent<Image>();
        fade.color = Color.clear;
        fade.raycastTarget = false;
    }

    private void ShowRoom(bool withPeople, float brightness)
    {
        backdrop.color = tableImage.color = new Color(brightness, brightness, brightness);
        tableImage.enabled = withPeople;
        foreach ((Image image, Sprite[] _) in people) image.enabled = withPeople && brightness > 0.9f;
    }

    private IEnumerator Fade(float target, float seconds)
    {
        fade.transform.SetAsLastSibling();
        fade.raycastTarget = true;
        float start = fade.color.a;
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            fade.color = new Color(0f, 0f, 0f, Mathf.Lerp(start, target, t / seconds));
            yield return null;
        }
        fade.color = new Color(0f, 0f, 0f, target);
        fade.raycastTarget = target > 0f;
    }

    private Sprite EmblemOf(Race race) => emblems[(int)race];
    private static Color InkOf(Race race) => RaceInks[(int)race];
    private static Color FadedLight() => new Color(0.74f, 0.68f, 0.60f);

    private void PlayCue(AudioClip clip)
    {
        if (cueSource != null && clip != null) cueSource.PlayOneShot(clip);
    }

    private static RectTransform Area(string name, RectTransform parent, float x, float y, float w, float h)
    {
        RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(w, h);
        return rect;
    }

    private static RectTransform Box(string name, RectTransform parent, float x, float y, float w, float h, Color color)
    {
        RectTransform rect = Area(name, parent, x, y, w, h);
        rect.gameObject.AddComponent<Image>().color = color;
        return rect;
    }

    private static Image Picture(string name, RectTransform parent, float x, float y, float w, float h, Sprite sprite)
    {
        Image image = Area(name, parent, x, y, w, h).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
    }

    private static Text Label(string name, RectTransform parent, float x, float y, float w, float h, string text, Font font, int size, Color color)
    {
        Text label = Area(name, parent, x, y, w, h).gameObject.AddComponent<Text>();
        label.font = font;
        label.fontSize = size;
        label.color = color;
        label.text = text;
        label.supportRichText = true;
        label.raycastTarget = false;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        return label;
    }

    private Button MakeButton(string name, RectTransform parent, float x, float y, float w, float h, string text, Color edge, Action action)
    {
        RectTransform rect = Box(name, parent, x, y, w, h, new Color(0.20f, 0.16f, 0.14f, 0.98f));
        Box("Edge", rect, 0, 0, 6, h, edge).GetComponent<Image>().raycastTarget = false;
        Text label = Label("Text", rect, 28, 0, w - 44, h, text, bodyFont, 26, Light);
        label.alignment = TextAnchor.MiddleLeft;
        return Clickable(rect.GetComponent<Image>(), action);
    }

    private Button Clickable(Image image, Action action)
    {
        image.raycastTarget = true;
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.86f, 0.86f, 0.86f);
        colors.highlightedColor = Color.white;
        colors.selectedColor = new Color(0.86f, 0.86f, 0.86f);
        colors.pressedColor = new Color(0.7f, 0.7f, 0.7f);
        colors.colorMultiplier = 1.15f;
        button.colors = colors;
        button.onClick.AddListener(() =>
        {
            if (busy) return;
            PlayCue(confirmCue);
            action();
        });
        return button;
    }
}
