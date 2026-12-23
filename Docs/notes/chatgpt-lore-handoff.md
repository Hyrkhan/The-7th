# THE 7TH: Status Report for Lore Brainstorming

> **Date:** 2026-12-22
> **Purpose:** bring a brainstorming partner (ChatGPT) up to date with what was decided and built since the last story plan.
> **Read with:** `story-plan.md`, which holds the full lore. If the two differ, this report is newer.

---

## 0. Instructions for ChatGPT

You are helping me brainstorm lore and story for my game, The 7th. Please:

1. Treat **Section 2** as decided. Don't change it unless I ask.
2. Treat **Section 5** as placeholder text made for testing. It is **not canon**. Replace it freely.
3. Keep every idea compatible with the game rules in **Section 4**.
4. Don't answer the big mysteries (humanity's origin, the Throne's true rules, the meaning of seven) unless I ask.
5. Label every idea **CONFIRMED** (only when I say so), **IDEA**, or **OPEN**.
6. Offer 2 or 3 different options with their trade-offs, then let me choose.
7. When I ask for an export, use the format in **Section 8**.

Start by asking me which topic in **Section 6** I want to work on.

---

## 1. The game in short

- A story-first 2D side-scrolling fantasy adventure, made in Unity.
- Six Gods created six races. The Gods want the **Throne**, so their races fight the **Great War**.
- Humanity is the **seventh race**: no creator God, no mana, fewer than 200 people left, living in a hidden cave settlement.
- The player is a human scout, about 19 or 20 and not named yet. He observes, investigates and reports. There is no combat, crafting or survival system.
- Races: Dravaryn (dragons), Angels, Elves, Nexari (machines), Dwarves, Beastmen. "Dravaryn" and "Nexari" are still tentative names, although the prototype shows them.
- **Arc One's fixed ending:** both the Dwarves and the Beastmen move away from the area, and the settlement stays undiscovered. Choices change how it happens and what it costs, not whether it happens.

---

## 2. Decided on 2026-12-22

### Core idea: humans are outside the war
Humans are not competitors in the war. Nobody counts them as a player, so they go unnoticed and can still change its course. Information, timing and influence are their only power.

### Inspiration
- Only the **premise** is borrowed from *No Game No Life: Zero*: the war, the races, humanity's struggle, and unnoticed humans who affect the war. This will be credited openly on itch and Discord.
- Everything else stays original: characters, names, scenes, designs, dialogue, art and audio.
- *13 Sentinels: Aegis Rim* is a reference for scene presentation and movement only.

### Movement
- Mostly left and right, with a shallow walkable depth strip, and Shift to run. **I'm happy with it and it stays.**
- This replaces the "left/right only, no depth" note in older documents.

### Mission One
- The player must check **both** the blockage and the waterfall before reporting.
- The machine tracks are optional.

### The report
1. The player chooses what to tell the **elder** and the **scout leader**, one finding at a time.
2. The screen fades to black. The report itself is not shown.
3. Both react in the **Command Room**.
4. The map opens.

### The map and journal
- A flat, illustrated map of the **local area only**, not the whole world.
- It shows what humans **believe**, not what is true, so it can be wrong.
- One journal page per race, holding general knowledge and recent reports together.
- Other scouts also send reports. These can be late, vague or wrong.

---

## 3. What is playable now

**Mission One (partly built)**
- A forest route with a stream, a blockage of logs and boulders, a waterfall, and optional heavy machine tracks.
- Reporting leads to the Command Room.

**Command Room (first version; I like how it looks and works)**
- The report choices, the reactions, the map with a short tutorial, and the journal.
- A "Let days pass" button that brings news from other scouts.
- Two test-only tools: a screen to choose what the scout found, and a view that shows the truth.

**Not built yet**
- The opening prologue, the morning in the settlement, and the mess hall.
- The Dwarven convoy viewpoint, the ridge path, and the Beastmen camp. They exist only as test options in the Command Room.
- "Explore more" at the blockage.
- Walking around the settlement or the Command Room.
- Anything from Mission Two onward.

**Small forest spirits** also hover in the bushes and fade when the scout comes close. They are decoration for now and have no lore yet.

---

## 4. Game rules the story must fit

### Ways to report each finding
| Choice | What it means | Effect on the map |
|---|---|---|
| **What I saw** | Only what he observed | A "seen" mark |
| **What I think** | Adds his interpretation | A "guessed" mark or note. If he also saw something directly, that part stays "seen". |
| **Hold back** | He says nothing | No mark. The truth stays in his journal under **"Only you know"**. |
| **Lie** | He says something false | Usually a false mark or note that looks like any other. The truth stays under "Only you know". |

The blocked stream can't be held back, because it is what he was sent to check. He can still lie about it.

### How sure the map is
- **Guessed:** someone suspects it.
- **Seen:** someone saw it.
- **Confirmed:** two different sources saw it.
- **In doubt:** a later report contradicts it.
- **Unclaimed signs:** evidence that nobody can link to a race yet.

### Writing rules
- The scout must never state a guess as a fact, unless the player chooses to lie.
- Seeing the Dwarves does **not** prove that they blocked the stream.
- Tracks alone don't show who made them.
- Other characters can't know that the scout lied or hid something unless they have evidence.
- The elder cares most about survival and water. The scout leader cares most about threats and information.
- No simple good or bad score. People react according to who they are.
- Lines should be short. One or two sentences per text box works best.

---

## 5. Placeholder content in the prototype (NOT canon)

All of this was invented for testing. Please improve or replace it.

### Local map layout
| Place | Position | What is there |
|---|---|---|
| Home | West | The hidden cave settlement |
| Old route | From home toward the waterfall | The scout's path, with machine tracks on it |
| Blockage | Middle, on the stream | Fallen trees and boulders |
| Waterfall | East | The source of the stream |
| The clearing | Southeast | Dwarven convoy and mining machines |
| The ridge | North, in the mountains | Hidden trail and Beastmen camp |
| North pass | Northwest | Nothing. Used as the location in lies. |
| South woods | South | Nothing. Used in a false rumor. |

The edges of the map are shaded as unexplored.

### Report choices and replies

**"What happened to our water?"**
| Choice | The scout says | Reply |
|---|---|---|
| Saw | Trees and boulders block the stream. The waterfall still runs. | Elder: "Then the source is alive, and something stands in its way. That is better than I feared." |
| Think | The stream is blocked. I think a landslide did it. | Elder: "Possible. But you did not see it fall. We will call it a guess." |
| Lie | It's a small rockfall. It will clear by itself. | Elder: "Then we ration the water and wait. I hope you are right." |

**"Any sign that someone else has been there?"** (tracks)
| Choice | The scout says | Reply |
|---|---|---|
| Saw | Heavy machine tracks cross the old route. I can't say whose. | Scout leader: "Machines, this close to us. I'll mark it. We need to know who drives them." |
| Think | Heavy machine tracks. I think they're Dwarven. | Scout leader: "Maybe. Tracks don't carry a banner. It goes on the map as a guess." |
| Lie | Only old tracks, leading away to the north. | Scout leader: "Old, and leading away. Good. I'll mark the north pass." |

**"Did you see anyone?"** (convoy)
| Choice | The scout says | Reply |
|---|---|---|
| Saw | A Dwarven convoy, mining in the clearing past the stream. | Scout leader: "You saw them with your own eyes? Then it goes on the map." |
| Think | A Dwarven convoy in the clearing. I think they mean to stay. | Scout leader: "I'll mark what you saw, and what you think, separately." |
| Lie | Dwarves, but far away, near the north pass. | Scout leader: "North. Far enough that I might sleep tonight." |

**"And the ridge?"** (claw marks and hidden trail)
| Choice | The scout says | Reply |
|---|---|---|
| Saw | Claw marks, and a trail that someone hid. | Scout leader: "Hidden on purpose. Nobody goes up there alone." |
| Think | Claw marks and a hidden trail. I think it's Beastmen. | Scout leader: "If you're right, they could smell us from there. A guess, for now." |
| Lie | Just marks from a bear. | Scout leader: "We've lived beside bears before." |

**"You're hurt. What happened?"** (Beastmen camp)
| Choice | The scout says | Reply |
|---|---|---|
| Saw | I found a Beastmen camp on the ridge. They attacked me. | Elder: "You are alive. That matters more than any trail." |
| Think | A Beastmen camp. I think they were guarding something. | Scout leader: "I'll mark the camp. The rest is a guess until someone sees it." |
| Hold back | *(would rather not talk about it)* | Elder: "Then rest. But do not carry it alone for long." |
| Lie | I slipped on the rocks. That's all. | Elder: "Get that wound cleaned, and watch your feet." |

If the player held anything back, the scout leader adds: "You're quiet today. If anything else comes back to you, my door is open."

### News from other scouts
| Day | Source | News | Purpose |
|---|---|---|---|
| 3 | Night watch | Smoke on the ridge, two nights ago. Too far to see whose fire it was. | Late and vague |
| 6 | Water carriers | Dwarves and machines in the clearing past the stream. | True. Can confirm or contradict the player. |
| 8 | Young scout | Beastmen noises in the south woods, coming toward us. | False rumor |

If the player lied that the Dwarves were in the north, the scout leader says on day 6: "The clearing? You told us north. Maybe they moved. Or maybe one of us was wrong."

### Character looks
- **Elder:** long silver hair with a bun, tired eyes, a shawl over a long robe, and a wooden staff.
- **Scout leader:** dark hair going grey, a beard, a scar over one eye, a fur collar, a wooden leg and a crutch. The missing leg is canon. The rest is not.
- **Command Room:** a cave room with timber beams, a lantern, a map table with candles, a shelf, and small hanging tokens that hint at the memorial wall.

### General knowledge shown in the journal
| Race | Text |
|---|---|
| Dravaryn | Ancient dragons of the mountains and volcanoes. All of them can fly. They live long, and mostly alone. |
| Angels | Winged soldiers from the realm above the Great Mountain, the tallest peak in the world. |
| Elves | Strong in elemental magic. Their home is a vast enchanted forest. |
| Nexari | A machine race that thinks as one. They don't eat or sleep, and have no known homeland. |
| Dwarves | Miners and builders of great machines. Their home lies beneath the Great Canyon. |
| Beastmen | Stronger and faster than us, with sharp senses. Many tribes share the Great Forest. They are hostile to strangers. |

---

## 6. What to brainstorm next

### A. Most urgent: needed to finish Mission One
Each one has a proposal I have **not** accepted yet.

1. **What really blocked the stream?**
   *Proposal:* the Dwarves knocked the trees and boulders down by accident while forcing their machines through. Blaming them is half right. Calling it an attack is wrong.
2. **Why would the scout lie or hold something back?** The player needs a tempting reason.
   *Proposal:* if the elder hears of danger, they will seal the cave and stop all scouting. That is safe today, but leaves everyone blind and short of water.
3. **What does the report change in Mission Two?**
   *Proposal:* honesty brings caution and a safe escape route. Holding back brings freedom, but nobody is prepared. Lying works at first, then someone gets hurt.
4. **When does a lie catch up with the player?**
   *Proposal:* in Mission Two, not right away. The day 6 contradiction in the prototype would be an early hint.
5. **Can a careful player reach the Beastmen camp without being caught?** The story plan says he is heard when he steps on a dry branch. The older design says following the trail always leads to the attack.

### B. Needed for Arc One
6. What are the Dwarves looking for near the settlement? Do they have a deadline or a destination?
7. Why are the Beastmen on the ridge? Are they passing through, watching the Dwarves, or protecting something?
8. Do the two groups know about each other?
9. What could honestly make each group leave?

### C. Characters
10. Names for the protagonist, the elder and the scout leader.
11. How did the scout leader lose his leg? Is it linked to the skirmish that orphaned the protagonist?
12. Where do the elder and scout leader disagree, and whose side does the player tend to take?
13. Two or three other scouts with names and habits, so that their reports feel personal. For example, one who exaggerates and one who is always late but accurate.
14. Who is on the memorial wall?

### D. World details the map and journal need
15. How much do humans really know about each race at the start? The journal could begin with gaps, rumors and mistakes that the player corrects.
16. Real names for the local places: the ridge, the clearing, the north pass, the south woods, and the settlement itself.
17. Would humans dare to mark their own home on a map? What happens if the map is lost?
18. What are the forest spirits? Can all humans see them, or only the scout? Could they react to something about the seventh race?

### E. Keep for later
- Humanity's origin, the Throne's true conditions, the meaning of seven, the lost human kingdoms, the endings, and the final names of the game and races.

---

## 7. Older ideas that are out of date

If these appear in earlier chats, please ignore them:
- Left/right movement with no depth.
- Reporting after the blockage alone, without checking the waterfall.
- A map of the whole world at the start.
- Separate journals for general information and recent reports.
- A report that is only an off-screen summary with no choices.

---

## 8. Export format

When I say **"export"**, give me one Markdown file with only what is new or changed:

```markdown
# The 7th: Lore Update (date)

## CONFIRMED
- [Topic] Decision. (Replaces: old version, if any)

## IDEAS
- [Topic] Idea, with its main trade-off.

## OPEN
- [Topic] Question that still needs an answer.

## DIALOGUE
| Scene | Speaker | Condition | Line |
|---|---|---|---|

## CONFLICTS
- Anything that disagrees with story-plan.md or this report.
```

Mark something as CONFIRMED only if I clearly agreed to it.
