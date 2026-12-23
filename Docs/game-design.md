# THE 7TH — Game Design Document

> Consolidated living design document. This file replaces the earlier separate design notes and addendums.
>
> **Status:** Working document — confirmed decisions are distinguished from ideas still under consideration.
> **Last consolidated:** 2026-12-22
>
> **Story and lore are in [story-plan.md](story-plan.md).** If the two disagree, the story plan decides story, characters and lore; this document decides gameplay, interface, scope and technical matters.

---

## 1. Project Overview

### 1.1 Core concept

An original, story-driven fantasy adventure set in a world at war among several powerful species. Humanity is nearly extinct and survives by hiding, observing, and using its ingenuity. The player begins as a human scout and gradually discovers the larger conflict, the interests of the different factions, and the mystery surrounding humanity's place in the world.

The intended atmosphere includes:
- Large-scale fantasy conflict.
- Desperate survival and tragic stakes.
- Multiple species with understandable, conflicting motivations.
- Mystery revealed through exploration, evidence, dialogue, and consequences.
- A story where the player's knowledge and decisions influence how events unfold.

### 1.2 Creative references

- *No Game No Life: Zero* is the main inspiration for the premise: a war among powerful races, humanity's struggle, and unnoticed humans who still affect the war. This is credited openly.
- *13 Sentinels: Aegis Rim* is a reference for story presentation, interactive scenes, layered revelations, and the way information from different scenes changes the player's understanding.
- These are references only. Do not copy their characters, names, plot, scenes, distinctive designs, or protected assets.

### 1.3 Design pillars

1. **Story first:** Investigation, dialogue, discoveries, and consequential decisions are the core experience.
2. **Knowledge matters:** The player must distinguish what was directly observed, what is inferred, and what is confirmed.
3. **Choices have context:** Evidence does not automatically persuade people. Trust, timing, interests, and credibility matter.
4. **Fixed events, variable circumstances:** Major story events can remain fixed while player choices affect relationships, preparedness, timing, information, and outcomes.
5. **Outside the war:** Humans are not competitors in the war. They go unnoticed, and change its course through information and influence. Knowledge is their only power, so the map and reports are central.
6. **Manageable scope:** Prefer systems that can be built and polished by a small or solo developer.

### 1.4 Explicit exclusions from the core gameplay

- No combat system as a core mechanic.
- No crafting system.
- No survival-resource or food-management loop.
- No elaborate management simulation.
- Exploration should not depend on difficult platforming challenges.

---

## 2. World and Lore

### 2.1 The six and the seventh

The world recognizes six Gods and six races created by those Gods. Six represents the complete, accepted divine order.

Humanity is the seventh race, but it has no creator God and does not fit into the established structure.

A central cultural and thematic idea:
- Six is associated with completeness, balance, and the accepted order.
- Seven is considered unlucky, excessive, forbidden, or an error because it comes after the six recognized creations.
- The number's negative meaning is a cultural belief created by the world's history and worldview; it is not inherently evil.
- Different cultures and individuals may interpret the superstition differently.

Possible interpretations among the world's people:
- Seven brings misfortune.
- Seven represents a forbidden truth.
- Seven is an insult to the Gods or their creations.
- Some people dismiss the superstition.
- Some secretly investigate why the number is feared.

**Potential story progression (not finalized):**
- Early story: seven appears as an ordinary superstition.
- Middle story: the player learns that the six Gods and six races define the recognized order, while humanity is outside it.
- Late story: the player discovers why humanity is excluded and what its existence means.
- Ending: the meaning of seven may be challenged or transformed.

This symbolism is a strong candidate for the game's central mystery and title. The exact explanation for humanity's existence is undecided.

### 2.2 Humanity

- Humans are considered the weakest or lowest-ranked species.
- Humans cannot use magic/mana.
- Humans have no creator God.
- They survive through cunning, adaptability, secrecy, and being overlooked.
- Fewer than 200 humans remain worldwide, including children.
- The remaining humans live in a hidden inner cave with access to water and other necessities.
- The settlement has blast doors and secret escape routes known only to elders or trusted people.
- The protagonist begins as a capable scout, not a leader. Their trust and responsibility grow over time.

### 2.3 The settlement elder

- The elder is the experienced leader of the human settlement.
- Their caution comes from responsibility, exhaustion, and the need to keep people alive—not antagonism.
- Their immediate priority is survival today.
- The protagonist gradually opens possibilities that the elder may be too cautious or exhausted to pursue.
- The elder should not automatically accept or reject a report as a whole. They can believe observations while questioning an interpretation or recommendation.

**The scout leader** is the protagonist's mentor and father figure. He lost a leg, is close to retiring, and mostly stays in the Command Room. In reports, the elder focuses on survival and water; the scout leader focuses on threats and intelligence.

### 2.4 Species

Realms, Gods and royal lines are in section 4 of the story plan.

The world currently includes six God-created races and humanity as the seventh. The following descriptions are working lore, not all final.

| Race | Established / proposed characteristics | Status |
|---|---|---|
| Angels | A divine race of superhuman soldiers. They are a species, not merely guards or servants. | Working concept |
| Elves | Strong affinity for magic. | Working concept |
| Dwarves | Advanced technology, constructs, machinery, and mining. Their resource extraction can damage ecosystems, but they are not inherently evil; they pursue resources and development. | Working concept |
| Beastmen | Physically stronger and faster than humans, with heightened senses. They cannot use mana/magic. They are protective of their ecosystem, which is threatened by mining. | Working concept |
| Machine race | Collective or hive consciousness, advanced artificial bodies, high magical energy, and logical minds. They do not need to eat or sleep. Their shared knowledge is limited by observed data, so false or incomplete information can mislead them. The human scout cannot access or understand their network. | Working concept; name undecided |
| Dragons | A powerful ancient species with strong fire abilities. | Working concept |
| Humans | The seventh race, with no creator God, no magic, and a place outside the sixfold divine order. | Core premise |

### 2.5 Naming ideas — not finalized

Machine-race name candidates previously discussed:
- Aethrion
- Nexari
- Ortheon
- Veyrith
- Synthera
- Kharvex
- Mnemos
- Arqen

“Nexari” was a tentative favorite, with “the Nexus” as a possible name for the collective mind. Neither is confirmed.

Dragon-race name candidates previously discussed:
- Dravaryn
- Azhdari
- Vaelwyrm
- Drakari
- Zarvath
- Ignivar
- Wyrmori

“Dravaryn” was a tentative favorite, but is not confirmed.

Common race labels such as Elves, Dwarves, and Humans may coexist with ancient or self-given species names. This naming convention remains open.

---

## 3. Title Direction

The working title has not been finalized.

### 3.1 Current thematic direction

The title should connect to the sixfold divine order and humanity as the seventh race. The number seven is treated as unlucky in this world because it exceeds the six recognized Gods and six recognized creations.

### 3.2 Candidates discussed

- **THE SEVENTH** — simple and directly tied to the central mystery.
- **THE UNMADE** — suggests humanity was not created by the Gods; an existing game uses this title, so it is not preferred.
- **THE UNCOUNTED** — suggests humanity is not acknowledged by the established order; an existing game uses a closely matching title, so avoid.
- **SEVEN: THE UNWRITTEN** — suggests humanity exists outside the story the Gods intended.
- **THE LAST EXCEPTION** — suggests an exception to a supposedly complete system.
- Other brainstormed phrases: The Seventh Creation, The Seventh Kind, Sevenfold, The Seventh Origin, The Seventh Silence, Godless, Of No God, The Unbegotten, Godless Seventh, The Unwritten, The Forgotten Seventh, Anomaly, The Number That Wasn’t, The Sixth Was Never Last, The Seventh Testament, Axiom: Seven, The Missing Creation, Six Gods, One Silence.

### 3.3 Preliminary name-risk research

A preliminary online search discussed these findings:
- “UNCOUNTED” has an existing game title; avoid it.
- “THE UNMADE” is already used by an existing indie game; avoid it.
- “THE SEVENTH” has other entertainment-related uses and a historical trademark application surfaced; further clearance is needed.
- “SEVEN: THE UNWRITTEN” and “THE LAST EXCEPTION” did not surface obvious exact-match games or major franchises in the preliminary search.

These are not legal clearance findings. Before commercial release, search relevant trademark databases and classes, including games and entertainment, in the intended markets. Consider professional trademark advice. Copyright in a title and trademark protection are different issues; an existing work with the same title does not automatically establish a copyright conflict.

**Current recommendation:** Keep **THE SEVENTH** and **SEVEN: THE UNWRITTEN** as working candidates while checking availability. Do not treat either as legally cleared.

---

## 4. Narrative Structure and Player Agency

- Fixed events anchor the main plot.
- Player choices change the conditions and consequences around those events.
- Evidence does not automatically persuade characters.
- Trust, timing, interests, credibility, and how information is presented all matter.
- Track what the protagonist actually knows.
- Distinguish direct observation, inference, and confirmation.
- Essential information for a strong outcome should be discoverable through more than one route; completionist clue collection should not be mandatory.
- Do not finalize all endings before the main story and consequence systems are mapped.

### 4.1 Reporting as a narrative mechanic

Reporting is interactive, not merely a summary screen.

The player may choose:
1. What observations to disclose.
2. How to interpret the evidence.
3. How confidently to state an interpretation.
4. Whether to make a recommendation.

Possible approaches include:
- Careful reporting.
- Confident interpretation.
- Withholding information.
- Deliberately lying.

A lie is a deliberate consequential choice. Uncertainty or a cautious interpretation is not a lie.

**Mission One flow (confirmed 2026-12-22):** the player chooses what to tell the elder and scout leader, the screen fades to black, then both react in the Command Room. The report is not repeated as a recap.

The elder's response depends on the evidence, confidence, credibility, and the elder's own interests—not a simple good/bad score.

---

## 5. Core Gameplay and Interaction Systems

### 5.1 Main gameplay loop

**Explore → Discover → Interpret → Choose → See consequences → Continue the story**

- Exploration is primarily for reaching and discovering interactables.
- The player inspects clues, builds knowledge, chooses dialogue/actions, and sees how the story responds.
- A simple journal or evidence record may help the player track facts and unresolved questions.
- The core experience is story-focused, combining direct scene exploration with visual-novel-style dialogue and events.

### 5.2 Interaction color system

Colors communicate action type and consequence, not moral value.

| Color | Meaning | Typical use |
|---|---|---|
| White | Repeatable observation | Flavor dialogue, looking around, ordinary environmental observations. No important state change. |
| Yellow | Optional one-time action | Reveals information, triggers a one-time event, or obtains a key item. Usually safe. |
| Blue | Required progression | Advances the mission or area narrative. May move the player or close access to a previous area. |
| Red | Consequential decision | Permanently affects story state, relationships, later scenarios, or potentially the run. May be good, bad, or ambiguous. |

Additional rules:
- Sub-actions depend on the specific interactable or event.
- A single object can offer different action types depending on the player's choice.
- Yellow actions can matter without being dangerous.
- Red outcomes can be delayed or uncertain, but the player should understand that the choice is consequential.
- Track action usage, knowledge gained, red decisions, and blue progression separately.

### 5.3 Base hub

The base is a compact story hub, not a management simulation.

Base loop:
**Return → Report → Discuss → Decide → Prepare → Choose next mission**

Base interactions also use the color system:
- White: repeatable dialogue.
- Yellow: optional one-time discoveries.
- Blue: required progression.
- Red: lasting choices.

The **Command Room** is the hub's main room. It is where the player reports, talks with the elder and scout leader, and uses the map.

### 5.4 War map and journal

The Command Room has a map showing factions, known locations, and reported movements.

**First version (confirmed 2026-12-22):**
- A simple, flat, illustrated map of the local region around the settlement, not the whole world.
- Each race has its own color and emblem. The six emblems form a legend.
- Dwarven and Beastmen markers appear only if evidence of them was found and reported.
- A marker shows known presence or activity, not exact positions or full territory.
- Selecting an emblem, territory or marker opens that race's single journal entry, which holds both general information and recent intelligence.
- Each piece of intelligence is marked **seen**, **guessed** or **confirmed**, with its source.
- A step-by-step tutorial introduces it. Each popup waits for the player to do the action.
- Reports from other scouts can also add to the map. They can be late, vague or wrong.

The map represents the war as humans understand it, not an omniscient view.

Track separately:
- **Actual war state:** where factions are, what they intend, and what events are unfolding.
- **Known map state:** what humans have learned through scouting, reports, or other sources.

Rules:
- Factions can move and events can occur without the player's influence.
- The map updates only when information reaches the settlement.
- Updates can come from player discoveries, reports from others, fixed events, or consequences of red choices.
- Red choices may change faction plans, timing, or relationships; effects may only become visible later.
- Suggested map language: solid lines for confirmed movement; dashed/faded lines for suspected routes; question marks or shaded areas for unknown territory.
- Map entries should ideally record location, faction, movement, source, time observed, and confidence.
- The map should help the player choose what to investigate without automatically revealing the correct mission or answer.
- Do not show information the humans have not learned.

---

## 6. Chapter One, Mission One: “The Old Route”

### 6.1 Mission premise

The elder sends the scout along the old route because the natural waterway's flow has weakened or stopped. The scout must investigate what happened, check for signs of danger or nearby activity, and return to report.

The scout is not tasked with repairing the waterway.

### 6.2 Waterway

- The waterway is natural, not a human-made channel or structure, because the remaining humans are hiding.
- It may be a stream fed by a waterfall.
- Along the old route, the stream is visibly reduced to a trickle.
- The side-scrolling route follows the stream to the right, ending at a blockage of collapsed trees and boulders.
- The player investigates the blockage and the source/waterfall.
- If the source is still flowing while the channel is obstructed downstream, that supports the inference that the blockage is causing the reduced flow.
- The scout should not automatically know who caused the blockage.
- The scout reports observations and signs of risk. A visual check alone does not prove that the water is safe to drink.

### 6.3 Main objective and return action

The waterway is the mission's main objective.

After investigating **both** the blockage and the waterfall/source (confirmed 2026-12-22):
- A blue **“Return to report”** action becomes available at the waterway interactable.
- A white **“Explore more”** action allows the player to leave the waterway and inspect optional points of interest.
- If the player explores elsewhere, the blue return action remains available when they return to the waterway.
- There is no global return action elsewhere on the map.
- The scout's assignment is to investigate and report, not repair the waterway.

### 6.4 Map scale and points of interest

The first map should be reasonably sized: compact enough to feel manageable as an introductory scouting mission, but large enough to support exploration and optional discoveries.

The map should accommodate:
- The natural stream and its blocked section.
- Heavy machinery tracks.
- A vantage point for observing the convoy.
- A visible Dwarven convoy sighting.
- A ridge path or concealed trail.
- A hidden Beastmen camp.

These locations should be arranged so optional discoveries can be found without making the main waterway objective difficult to locate or revisit.

### 6.5 Clue-to-confirmation sequence

- Machinery tracks near the damaged stream indicate recent heavy machinery activity.
- Tracks alone do not identify who made them.
- At the vantage point, the scout can directly observe a Dwarven convoy.
- Seeing the convoy confirms Dwarven presence in the area, but does not automatically prove that the Dwarves caused the stream blockage.
- The scout's knowledge must remain grounded in what was actually observed.

### 6.6 Beastmen encounter

- Beastmen are hostile to an unknown stranger appearing in their territory.
- Their heightened senses make it difficult for the scout to hide.
- The player must first inspect the ridge-path clue to reveal the concealed trail.
- Following the trail to the hidden camp causes the Beastmen to detect and attack the scout.
- The scout retreats and the mission ends early.
- A player who does not notice or follow the ridge clue can pass the hidden camp location without triggering the encounter.
- This is an authored story event, not a combat system.

The camp approach is marked red in the current draft because it can end the mission. Its final color classification remains open: if it has no persistent consequence beyond ending the current mission, yellow may be more appropriate.

### 6.7 Mission action map

| Interaction | Color | Prerequisite | Result |
|---|---|---|---|
| Look around / ordinary environmental observations | White | None | Repeatable flavor or observation; no important state change |
| Inspect heavy tracks | Yellow | Reach tracks | Record an observation; source remains uncertain unless corroborated |
| Inspect waterway / blockage | Yellow | Reach waterway | Investigate reduced flow and discover debris obstructing the stream |
| Investigate waterfall/source | Yellow | Reach source | Establish whether water is still flowing at the source |
| Return to report | Blue | Waterway and source investigated; action used at waterway interactable | Advance to report |
| Explore more | White | Waterway and source investigated | Leave the waterway and continue optional exploration |
| Inspect vantage point | Yellow | Reach vantage point | Observe Dwarven convoy; record only what is directly visible |
| Inspect ridge path | Yellow | Reach ridge | Reveal concealed trail and unlock camp route |
| Follow trail to Beastmen camp | Red in current draft | Ridge clue inspected | Detection, attack, forced retreat, early mission end |
| Report to elder | Blue | Returned to settlement | Complete report and advance story |

### 6.8 Mission state flags (draft)

- `tracks_inspected`
- `waterway_investigated`
- `source_checked`
- `convoy_seen`
- `ridge_path_inspected`
- `camp_encountered`
- `returned_to_settlement`
- `report_completed`

### 6.9 Report rules for Mission One

- The report can only use information the scout actually acquired.
- Report layers:
  1. Observed facts.
  2. The scout's interpretation and confidence.
  3. A recommendation, if the player chooses to make one.
- The elder may accept facts but disagree with the recommendation.
- A report should reflect missed clues and whether the camp encounter forced an early return.

---

## 7. First Base Visit After “The Old Route” (Draft)

### 7.1 Scene flow

1. **Return to the cave:** A short transition shows the scout returning. If the Beastmen encounter happened, the return is abrupt and the scout is visibly shaken or injured; otherwise, the return is routine.
2. **Explore the base:** Optional white and yellow interactions with a few residents and familiar locations. Keep the first visit limited.
3. **Report in the Command Room:** The player chooses what to tell the elder and scout leader, the screen fades, then they react (4.1).
4. **Review the war map:** Confirmed findings are added. The elder may share a report from another source, giving the player new context.
5. **Discuss implications:** The elder and scout may interpret information differently.
6. **Choose how to proceed:** A blue action closes the report and advances the story. Any red decision must have a genuine lasting consequence.

### 7.2 Report-dependent changes

- **Convoy seen:** Add a confirmed convoy sighting and the known segment of its route to the map. Destination remains unknown unless supported by another clue.
- **Ridge inspected, camp not approached:** Mark the concealed path; Beastmen presence remains unknown.
- **Camp encountered:** The scout can report the attack and observations made before retreating. The elder knows the route is dangerous, but not necessarily the camp's full purpose.
- **Only partial clues found:** The report remains limited. The elder may decide that more scouting is needed rather than treating uncertainty as failure.

### 7.3 Elder response principle

The elder does not accept or reject the report as a whole. They can believe the scout's observations while questioning an interpretation or recommendation.

**Status:** Draft scene plan, not locked. Exact resident interactions, report dialogue, map presentation, and the blue progression choice remain open.

---

## 8. Visual Direction and Art Style

### 8.1 Overall direction

The visual identity should combine:
- Chibi, expressive character sprites.
- Detailed, painterly anime environments.
- A cinematic composition that makes the world feel larger than the player character.
- Strong atmosphere through lighting, weather, color, and environmental details.

The intended contrast is small, stylized characters moving through large, detailed environments.

### 8.2 Protagonist outfit

The protagonist is a male human scout/traveler. The outfit direction is an original, worn survival look with a ragged cloak, inspired broadly by the feeling of a desperate traveler in a post-apocalyptic fantasy setting—not a copy of any existing character.

Suggested palette:
- Faded charcoal.
- Dusty dark brown.
- Desaturated olive.
- Ash gray.
- Small muted beige accents.

Suggested details:
- Frayed cloak with an uneven hem.
- Worn hood.
- Patched and weathered clothing.
- Leather straps and small pouches.
- Gloves.
- Wrapped scarf.
- Scuffed boots.
- Patched trousers.

Character proportions should remain chibi and readable at gameplay scale.

### 8.3 Environment and parallax

The environment should use layered 2D art to create visual depth around the shallow walkable strip described in 9.1.

Possible layers:
1. Far background: sky, distant mountains, farthest scenery.
2. Mid-background: cliffs, waterfall, distant trees.
3. Environment layer: nearby trees, ruins, structures, landmarks.
4. Gameplay layer: ground, stream, obstacles, player, interactables.
5. Foreground: foliage, rocks, branches, silhouettes.

Parallax scrolling can move distant layers more slowly than nearby layers. The number of layers should remain manageable and depend on the scene.

**Ambient life (prototype, 2026-12-22):** drifting clouds and mist, light shafts, flowing water, waterfall spray, falling leaves, glowing motes, plants swaying near the camera, and small forest spirits.

The forest spirits are decoration only. They hover in the undergrowth and fade away when the scout comes close. **Open question:** what they are in the world's lore, and whether humans can normally see them.

### 8.4 Asset production principles

For Unity use, prefer individual game assets over presentation boards or UI mockups:
- Character sprites and animation frames.
- Separate background/parallax images.
- Individual terrain and environmental props.
- Stream and waterfall elements.
- Collapsed logs and boulders.
- Machinery-track and Beastmen-footprint decals.
- Camp props and distant convoy elements.

Use transparent backgrounds for standalone objects where appropriate. Generated images may need slicing, cleanup, resizing, and import-setting adjustments before production use.

---

## 9. Current Technical Scope and Development Approach

### 9.1 Current movement decision

**Confirmed (2026-12-22; replaces the 2026-12-13 flat-movement decision):** Use a side-scroller with a shallow walkable depth strip, in the style of *13 Sentinels: Aegis Rim*'s adventure scenes.

- Movement is mostly left/right (A/D), with a little depth: W walks away from the camera, S walks toward it.
- Hold Shift to run. A scene can turn running off.
- The camera angle is fixed. It follows sideways and never rotates.
- The scout gets slightly smaller, and is drawn behind nearer objects, when farther away.
- Objects and exits can sit at the front or back of the strip, but lining up with them must be forgiving.
- The nearest usable object shows an icon and plays a sound. The icon uses the 5.2 colors, and is faded when the scout must step closer.
- There is no jumping, free 3D movement, or rotating camera.

### 9.2 Current visual depth approach

Create visual depth through:
- The walkable depth strip.
- Layered 2D backgrounds.
- Parallax scrolling.
- Foreground and background composition.
- Lighting (especially backlighting), atmosphere, and detailed environmental art.

### 9.3 Recommended first Unity prototype

Keep the first playable prototype small:
1. A player character that can walk and run left and right, and walk a little in depth.
2. A scrolling forest environment.
3. A visible trickling stream.
4. One interactable object.
5. An examination dialogue box.
6. A mission objective displayed on screen.

Once this works, add the machinery tracks, Beastmen trail, and blocked waterway.

### 9.4 Scope rules for the first prototype

Do not add for now:
- Depth movement beyond the shallow strip in 9.1.
- Combat.
- Crafting.
- Resource management.
- Complex inventory systems.
- Elaborate character rigging.
- Complex platforming challenges.

Prioritize a complete, beautiful, playable story scene over a large collection of unfinished systems.

### 9.5 Development process

- Finish the storyboard and gameplay-mechanics planning before committing to full Unity implementation.
- HTML prototypes are temporary ways to visualize interaction and flow; they are not final production assets.
- Once planning is sufficiently settled, build a small Unity vertical slice to validate the experience.
- The first goal is one polished, playable scene, not a complete game.

---

## 10. Open Questions and Next Planning Items

1. Decide whether the Beastmen camp approach is red or yellow based on whether it has lasting consequences beyond ending the current mission.
2. Map the first base visit after “The Old Route” scene by scene.
3. Define the exact report dialogue structure and how each acquired fact changes available responses.
4. Define the war map's data model and update rules in more detail.
5. Design Mission Two and how Mission One's discoveries and report affect its available paths.
6. Define how trust, credibility, faction understanding, and leverage are represented—likely through narrative state rather than visible numeric meters.
7. Finalize the machine race's name and the dragon race's name.
8. Decide how the six Gods and six races are represented in the world's history, religion, symbols, and institutions.
9. Determine the truth behind humanity's existence and why it has no creator God.
10. Continue title research and select a legally viable final title.
11. Define the first Unity vertical slice's exact scene dimensions, sprite scale, and asset requirements.

---

## 11. Change Log

### 2026-12-22 — Story plan added
- Added `Docs/story-plan.md` as the source for story, characters and lore.
- Added the scout leader and the Command Room.
- Confirmed that the waterfall must be checked before reporting, the Mission One report flow, and the first version of the map and journal.
- Added the "outside the war" pillar and the open credit to *No Game No Life: Zero*.

### 2026-12-07 — Initial design notes
- Established the story-first fantasy adventure direction.
- Defined the human settlement, elder, protagonist role, species concepts, interaction colors, reporting, war map, and Mission One draft.

### 2026-12-07 — First scouting map addendum
- Added first-map scale and points of interest.
- Established the natural stream, blockage, Dwarven convoy observation, and clue-to-confirmation sequence.
- Initially considered forward/backward depth movement as part of the side-scrolling space.

### 2026-12-07 — Waterway return mechanic
- After investigating the waterway, the player can choose blue “Return to report” or white “Explore more”.
- The blue return action remains available at the waterway interactable after leaving and returning.
- There is no global return action elsewhere.

### 2026-12-07 onward — Protagonist outfit direction
- Established a chibi male scout with a ragged, weathered survival cloak and outfit.
- Palette: faded charcoal, dusty dark brown, desaturated olive, ash gray, and muted beige.
- Outfit details include a frayed cloak, worn hood, patches, leather straps/pouches, gloves, wrapped scarf, scuffed boots, and patched trousers.

### 2026-12-13 — Simplified movement and prototype scope
- Set aside 2.5D depth movement.
- Confirmed a traditional flat 2D side-scroller with left/right movement for the current prototype.
- Use layered 2D art and parallax to convey visual depth.
- Prioritize a small, polished, playable story scene.

### 2026-12-22 — Depth movement adopted
- Replaced the flat left/right decision with a shallow depth strip modeled on how *13 Sentinels* plays.
- Added running, and icon and sound cues for interactions.
- Prototype art is placeholder; see `Assets/Prototype/CREDITS.md`.

### 2026-12-22 — First visual polish pass
- Replaced the pixel-art scout with a painted chibi scout that follows 8.2.
- Added the ambient effects listed in 8.3, including decorative forest spirits whose lore is still open.
