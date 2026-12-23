# Progress notes: 2026-12-22

What was done, what was decided, and what is left. These are notes only: `Docs/game-design.md` is still the source of truth for gameplay, and `Docs/story-plan.md` for story.

## Decisions

- **Movement is settled.** The user is satisfied with it and wants to keep it as it is. Only its art may be upgraded later.
- Movement follows how *13 Sentinels* plays: mostly left/right, with a little depth. This replaced the flat left/right plan (design doc 9.1).
- Shift runs.
- **The Command Room prototype is approved** in look and flow: report choices, fade, reactions, then the local map and journal. Its placeholder story content is not approved as canon.
- **Humans are outside the war**, not competitors in it. Only the premise is borrowed from *No Game No Life: Zero*, and it is credited openly.
- Lore brainstorming continues in ChatGPT, using [chatgpt-lore-handoff.md](chatgpt-lore-handoff.md). Its exports are merged into `Docs/story-plan.md` after the user confirms them.
- No *13 Sentinels* art, audio, characters or text is used. Assets are made for this project or CC0.

## What was built

**Movement and interaction**
- WASD or arrow keys to move, Shift to run, E to interact.
- The scout gets slightly smaller and is drawn behind nearer objects when farther away.
- The nearest usable object shows an icon and plays a sound: yellow to investigate, blue to report. The icon is faded until the scout is close enough.
- The camera starts in place instead of sliding in when the scene opens.

**Mission One, first version**
- Inspect the blockage, check the waterfall, then return to the blockage to report. The machine tracks are optional.
- Reporting leads to the Command Room.

**Command Room, first version** (`Assets/Scenes/CommandRoom.unity`)
- After Mission One the scout reports to the elder and scout leader. For each finding the player says what they saw, says what they think, holds it back, or lies.
- The screen fades, they react, and the local map opens with a short tutorial.
- Marks are guessed, seen or confirmed. Two sources that both saw something make it confirmed.
- Each race has one journal page. It also keeps what only the scout knows.
- "Let days pass" brings in three test reports from other scouts: one old, one useful, one wrong.
- If the scene is opened directly, a test screen chooses what the scout found. The convoy and Beastmen are not in Mission One yet.
- "Show the truth" is for testing only.
- **Placeholder, not canon:** the map layout, all dialogue, the other scouts' reports, and the looks of the elder and scout leader.

**Look**
- A painted chibi scout with walk, run, front, back and blink animations.
- Layered forest background, log-and-boulder blockage, machine tracks, and a cliff with a moving waterfall.
- Drifting clouds and mist, light shafts, flowing water, falling leaves and glowing motes.
- Seven forest spirits, for decoration only. The five near the path fade when the scout comes close.

Asset sources and licenses are in `Assets/Prototype/CREDITS.md`.

## Testing

Automated tests played the full mission, the change to the Command Room, and an honest, a lying and a silent report, in a separate copy of the project. Every check passed with no runtime errors.

Not checked:
- Claude tested only in the copy, not in the main Unity project.
- Nobody has recorded a listening check of the sounds.
- One early test screenshot had scrambled images. It did not happen in the next two runs, and the cause was not found.

## Known gaps against the design doc

- **"Return to report" / "Explore more" is missing** (6.3).
- **Not built yet:** convoy viewpoint, ridge path, Beastmen camp, and the rest of the settlement.
- The scout art is good enough for a prototype. The final hero should be drawn by an artist.

## Next steps

1. "Return to report" / "Explore more" at the blockage. The waterfall stays required, as the story plan says.
2. Convoy viewpoint, ridge path and Beastmen camp, so Mission One can fill the map by itself.
3. Final report dialogue. This needs the story answers in [mission-one-story-proposals.md](mission-one-story-proposals.md).
4. Later: walking around the settlement and the Command Room.
