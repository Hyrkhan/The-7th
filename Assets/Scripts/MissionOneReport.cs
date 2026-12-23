using System.Collections.Generic;

public enum ReportStyle { Saw, Think, Silent, Lie }

/// <summary>One thing the player can say about a finding, and what it puts on the map.</summary>
public class ReportOption
{
    public ReportStyle Style;
    public string Label;
    public string Reply;
    public bool ElderReplies;
    public Intel[] Adds = new Intel[0];
}

public class ReportTopic
{
    public Finding Finding;
    public Race Page;
    public string Question;

    /// <summary>What the scout really knows. Kept in his own notes when he holds it back or lies.</summary>
    public string Truth;
    public ReportOption[] Options;
}

/// <summary>News from another scout. It can be late, vague or wrong.</summary>
public class ScoutNews
{
    public int Day;
    public string Speaker;
    public string Line;
    public Intel Adds;
}

/// <summary>PLACEHOLDER story text for the Command Room prototype. Not canon.</summary>
public static class MissionOneReport
{
    public const string You = "You";

    public static List<ReportTopic> Topics()
    {
        return new List<ReportTopic>
        {
            new ReportTopic
            {
                Finding = Finding.Blockage, Page = Race.Unknown,
                Question = "What happened to our water?",
                Truth = "Trees and boulders block the stream. The waterfall still runs. I don't know why they fell.",
                Options = new[]
                {
                    Say(ReportStyle.Saw, "Trees and boulders block the stream. The waterfall still runs.", true,
                        "Then the source is alive, and something stands in its way. That is better than I feared."),
                    Say(ReportStyle.Think, "The stream is blocked. I think a landslide did it.", true,
                        "Possible. But you did not see it fall. We will call it a guess."),
                    Say(ReportStyle.Lie, "It's a small rockfall. It will clear by itself.", true,
                        "Then we ration the water and wait. I hope you are right.")
                }
            },
            new ReportTopic
            {
                Finding = Finding.Tracks, Page = Race.Unknown,
                Question = "Any sign that someone else has been there?",
                Truth = "Heavy, fresh machine tracks cross the old route. I can't tell whose they are.",
                Options = new[]
                {
                    Say(ReportStyle.Saw, "Heavy machine tracks cross the old route. I can't say whose.", false,
                        "Machines, this close to us. I'll mark it. We need to know who drives them.",
                        New(Race.Unknown, Place.OldRoute, Certainty.Seen, "Heavy machine tracks cross the old route. Owner unknown.")),
                    Say(ReportStyle.Think, "Heavy machine tracks. I think they're Dwarven.", false,
                        "Maybe. Tracks don't carry a banner. It goes on the map as a guess.",
                        New(Race.Dwarves, Place.OldRoute, Certainty.Guessed, "Heavy machine tracks on the old route. They could be Dwarven.")),
                    Say(ReportStyle.Silent, "Say nothing about the tracks.", false, null),
                    Say(ReportStyle.Lie, "Only old tracks, leading away to the north.", false,
                        "Old, and leading away. Good. I'll mark the north pass.",
                        False(Race.Unknown, Place.NorthPass, "Old machine tracks lead away through the north pass."))
                }
            },
            new ReportTopic
            {
                Finding = Finding.Convoy, Page = Race.Dwarves,
                Question = "Did you see anyone?",
                Truth = "I saw a Dwarven convoy and mining machines in the clearing. I don't know if they blocked the stream.",
                Options = new[]
                {
                    Say(ReportStyle.Saw, "A Dwarven convoy, mining in the clearing past the stream.", false,
                        "You saw them with your own eyes? Then it goes on the map.",
                        New(Race.Dwarves, Place.Clearing, Certainty.Seen, "A convoy and mining machines in the clearing.")),
                    Say(ReportStyle.Think, "A Dwarven convoy in the clearing. I think they mean to stay.", false,
                        "I'll mark what you saw, and what you think, separately.",
                        New(Race.Dwarves, Place.Clearing, Certainty.Seen, "A convoy and mining machines in the clearing."),
                        New(Race.Dwarves, Place.Clearing, Certainty.Guessed, "They may be planning to stay.")),
                    Say(ReportStyle.Silent, "Say nothing about the convoy.", false, null),
                    Say(ReportStyle.Lie, "Dwarves, but far away, near the north pass.", false,
                        "North. Far enough that I might sleep tonight.",
                        False(Race.Dwarves, Place.NorthPass, "A Dwarven convoy near the north pass."))
                }
            },
            new ReportTopic
            {
                Finding = Finding.ClawMarks, Page = Race.Unknown,
                Question = "And the ridge?",
                Truth = "There are claw marks and a hidden trail on the ridge. I don't know who made them.",
                Options = new[]
                {
                    Say(ReportStyle.Saw, "Claw marks, and a trail that someone hid.", false,
                        "Hidden on purpose. Nobody goes up there alone.",
                        New(Race.Unknown, Place.Ridge, Certainty.Seen, "Claw marks and a hidden trail on the ridge.")),
                    Say(ReportStyle.Think, "Claw marks and a hidden trail. I think it's Beastmen.", false,
                        "If you're right, they could smell us from there. A guess, for now.",
                        New(Race.Beastmen, Place.Ridge, Certainty.Guessed, "Claw marks and a hidden trail on the ridge. They could be Beastmen.")),
                    Say(ReportStyle.Silent, "Say nothing about the ridge.", false, null),
                    Say(ReportStyle.Lie, "Just marks from a bear.", false,
                        "We've lived beside bears before.",
                        False(Race.Unknown, Place.Ridge, "Bear marks on the ridge. Nothing to worry about."))
                }
            },
            new ReportTopic
            {
                Finding = Finding.BeastmenCamp, Page = Race.Beastmen,
                Question = "You're hurt. What happened?",
                Truth = "I followed the hidden trail to a Beastmen camp. They heard me and attacked. I ran.",
                Options = new[]
                {
                    Say(ReportStyle.Saw, "I found a Beastmen camp on the ridge. They attacked me.", true,
                        "You are alive. That matters more than any trail.",
                        New(Race.Beastmen, Place.Ridge, Certainty.Seen, "A hidden camp on the ridge. They attack strangers on sight.")),
                    Say(ReportStyle.Think, "A Beastmen camp. I think they were guarding something.", false,
                        "I'll mark the camp. The rest is a guess until someone sees it.",
                        New(Race.Beastmen, Place.Ridge, Certainty.Seen, "A hidden camp on the ridge. They attack strangers on sight."),
                        New(Race.Beastmen, Place.Ridge, Certainty.Guessed, "They may be guarding something.")),
                    Say(ReportStyle.Silent, "Say you'd rather not talk about it.", true, "Then rest. But do not carry it alone for long."),
                    Say(ReportStyle.Lie, "I slipped on the rocks. That's all.", true, "Get that wound cleaned, and watch your feet.")
                }
            }
        };
    }

    public static List<ScoutNews> News()
    {
        return new List<ScoutNews>
        {
            new ScoutNews
            {
                Day = 3, Speaker = "Night watch",
                Line = "Smoke on the ridge, two nights ago. Too far to see whose fire it was.",
                Adds = From("Night watch", 3, Race.Unknown, Place.Ridge, Certainty.Seen, "Smoke on the ridge, two nights before this report. Nobody went closer.")
            },
            new ScoutNews
            {
                Day = 6, Speaker = "Water carriers",
                Line = "Dwarves! Machines and all, in the clearing past the stream. We saw them ourselves.",
                Adds = From("Water carriers", 6, Race.Dwarves, Place.Clearing, Certainty.Seen, "Dwarves and machines in the clearing past the stream.")
            },
            new ScoutNews
            {
                Day = 8, Speaker = "Young scout",
                Line = "I heard Beastmen in the south woods. I think they're coming toward us!",
                Adds = new Intel
                {
                    Race = Race.Beastmen, Place = Place.SouthWoods, Certainty = Certainty.Guessed, Source = "Young scout", Day = 8, IsFalse = true,
                    Text = "Noises in the south woods. Could be Beastmen moving toward us."
                }
            }
        };
    }

    public static string About(Race race)
    {
        switch (race)
        {
            case Race.Dravaryn: return "Ancient dragons of the mountains and volcanoes. All of them can fly. They live long, and mostly alone.";
            case Race.Angels: return "Winged soldiers from the realm above the Great Mountain, the tallest peak in the world.";
            case Race.Elves: return "Strong in elemental magic. Their home is a vast enchanted forest.";
            case Race.Nexari: return "A machine race that thinks as one. They don't eat or sleep, and have no known homeland.";
            case Race.Dwarves: return "Miners and builders of great machines. Their home lies beneath the Great Canyon.";
            case Race.Beastmen: return "Stronger and faster than us, with sharp senses. Many tribes share the Great Forest. They are hostile to strangers.";
            default: return "Signs that nobody can link to a race yet.";
        }
    }

    public static string NameOf(Place place)
    {
        switch (place)
        {
            case Place.OldRoute: return "Old route";
            case Place.Clearing: return "The clearing";
            case Place.Ridge: return "The ridge";
            case Place.NorthPass: return "North pass";
            default: return "South woods";
        }
    }

    private static ReportOption Say(ReportStyle style, string label, bool elder, string reply, params Intel[] adds)
    {
        return new ReportOption { Style = style, Label = label, ElderReplies = elder, Reply = reply, Adds = adds };
    }

    private static Intel New(Race race, Place place, Certainty certainty, string text) => From(You, 1, race, place, certainty, text);

    private static Intel False(Race race, Place place, string text)
    {
        Intel intel = From(You, 1, race, place, Certainty.Seen, text);
        intel.IsFalse = true;
        return intel;
    }

    private static Intel From(string source, int day, Race race, Place place, Certainty certainty, string text)
    {
        return new Intel { Source = source, Day = day, Race = race, Place = place, Certainty = certainty, Text = text };
    }
}
