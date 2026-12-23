using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum Finding { Blockage, Tracks, Convoy, ClawMarks, BeastmenCamp }

public enum Race { Unknown, Dravaryn, Angels, Elves, Nexari, Dwarves, Beastmen }

public enum Certainty { Guessed, Seen, Confirmed }

public enum Place { OldRoute, Clearing, Ridge, NorthPass, SouthWoods }

/// <summary>What the scout personally found on the current mission. Survives the change of scene.</summary>
public static class ScoutRecord
{
    private static readonly HashSet<Finding> found = new HashSet<Finding>();

    public static bool CameFromMission { get; private set; }
    public static IEnumerable<Finding> Found => found.OrderBy(f => f);

    // Play mode keeps static values when domain reload is off, so clear them by hand.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Clear()
    {
        found.Clear();
        CameFromMission = false;
    }

    public static void Add(Finding finding) => found.Add(finding);
    public static bool Has(Finding finding) => found.Contains(finding);
    public static void FinishMission() => CameFromMission = true;
}

/// <summary>One piece of information that reached the settlement. It may be wrong.</summary>
public class Intel
{
    public Race Race;
    public Place Place;
    public Certainty Certainty;
    public string Text;
    public string Source;
    public int Day;

    /// <summary>False information. Players never see this directly; only the test view shows it.</summary>
    public bool IsFalse;

    /// <summary>A later report contradicts this one.</summary>
    public bool Doubted;
}

/// <summary>One mark on the map: everything reported about one race in one place.</summary>
public class MapMark
{
    public Race Race;
    public Place Place;
    public Certainty Certainty;
    public bool Doubted;
    public bool IsFalse;
}

/// <summary>The war as the humans understand it (design doc 5.4). The real situation is kept separately.</summary>
public class KnownWar
{
    private readonly List<Intel> intel = new List<Intel>();

    public IReadOnlyList<Intel> Intel => intel;

    public void Add(Intel item) => intel.Add(item);

    public IEnumerable<Intel> About(Race race) => intel.Where(i => i.Race == race);

    public bool Knows(Race race, Place place) => intel.Any(i => i.Race == race && i.Place == place);

    public void Doubt(Race race, Place place)
    {
        foreach (Intel item in intel.Where(i => i.Race == race && i.Place == place)) item.Doubted = true;
    }

    public List<MapMark> Marks()
    {
        return intel.GroupBy(i => (i.Race, i.Place)).Select(group => new MapMark
        {
            Race = group.Key.Race,
            Place = group.Key.Place,
            // Unclaimed signs in one place may be unrelated, so they never confirm each other.
            Certainty = group.Key.Race == Race.Unknown && CertaintyOf(group) == Certainty.Confirmed ? Certainty.Seen : CertaintyOf(group),
            Doubted = group.All(i => i.Doubted),
            IsFalse = group.All(i => i.IsFalse)
        }).ToList();
    }

    // Two different sources that both saw it make it confirmed. Any number of guesses is still a guess.
    private static Certainty CertaintyOf(IEnumerable<Intel> items)
    {
        List<Intel> seen = items.Where(i => i.Certainty != Certainty.Guessed).ToList();
        if (seen.Count == 0) return Certainty.Guessed;
        if (seen.Any(i => i.Certainty == Certainty.Confirmed)) return Certainty.Confirmed;
        return seen.Select(i => i.Source).Distinct().Count() > 1 ? Certainty.Confirmed : Certainty.Seen;
    }
}
