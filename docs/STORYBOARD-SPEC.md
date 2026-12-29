# Storyboard spec

[Quality checklist](../ONGOING_SPEC.md#cinematics) · [Campaign direction](CAMPAIGN-DIRECTION.md) · [Northshire benchmark](FIRST-CHAPTER.md#opening-treatment) · [Voice cast](CAST.md) · [Review plan](VERIFICATION.md#campaign-rewrite)

**Read before scripting, staging, recording or reviewing a cinematic.** The review unit is a complete thought, from the decision that sets it in motion to the first thing the player can do because of it. Start with the last shot of the preceding scene. End with the first action of the next. A beautiful panel can still tell a lie.

## What we learned together

**Northshire is the next benchmark.** Keep the urgency of the original pursuit and the direct handoff to the player. Rebuild the action around two jobs, holding the abbey and rescuing the workers. The old conversation outside the abbey failed the direction check when the wolf ran toward the building. Inspect the moving path from start to destination.

**The earlier boards are archived.** The [old story](LAST-MUSTER-ARCHIVE.md) supplies craft examples. The [new opening](CAMPAIGN-DIRECTION.md#the-opening) governs character knowledge, causality and outcomes.

**The mountain is the motion reference.** We hear a warning in Mara’s voice, see the slope fail, follow different weights of stone down the pass, lose sight of the road in dust and finally hear a small human whistle. The shot changes which actions are possible. Camera travel, drifting embers and a brush wipe alone leave the scene in the same state.

**The missing explanation is often a missing decision.** We kept trying to make a gryphon delivery more convincing. Even a perfect delivery would have left the main question open. Why would Voss choose Mara? A girl is drowning where the boatmen cannot see her. Mara gives a hundred birds her sight without a circle. Voss recognizes an extraordinary summoner before she knows what she did. The girl he gets back is his daughter. If the rescue stays, let Voss see in Mara the same overlooked talent he once had. At Hyjal the bird gives him sight of the very person he cannot reach.

**Duration buys attention only when something changes.** The first cut gave us a bereavement before a friendship. The second gave the two notes a meaning. The third let us wait for relief, but kept telling us where to look. Give time to recognition, a choice, its cost and a reaction. Cut repeated information before shortening a reaction. Read the whole scene aloud at conversational speed. A whisper needs someone close enough to hear it and a reason for secrecy.

## Directing a region

Start with the [campaign direction](CAMPAIGN-DIRECTION.md). Write the local danger, who controls the land and why the party can enter. Identify the interpreter, shared language or gesture if necessary. Record what the visitor risks by helping. Check what each witness knows, what the player infers and which facts remain hidden. A camera cut can show the audience something Mara never saw.

Start with the story on a blank page. Then scout a place. Only then choose a shot.

### Read it without the pictures

1. Write the last sentence the player heard, the new scene in plain prose, and the first thing they can do afterward. Read the whole passage including the two adjacent regions. Name the person who wants something, the obstacle, the choice and the price.
2. Read it again with only facts the player has actually learned. For each “again”, comparison, pronoun, callback and change of place, point to its setup. Delete the old cut from your mental model. When the sick village left the script, “a different kind of fever” lost its antecedent. Check lines, props, performances, sound and journal text on both sides of every deletion.
3. Write the opening and ending as a pair. Cover the middle with your hand. A player who skipped every optional note must understand who was helped, what the victory changed and why the next person needs them. Give witnesses a life and a concern of their own. Let a discovery change a belief or a course of action. Protect the difference between a witness’s claim and a fact.
4. Read aloud at the actor’s pace. Give the audience a moment to recognize new evidence before the explanation and a reaction before the cut. If a scene consists of two people reciting objectives, rewrite the incident before polishing the camera.

### Scout before staging

For **each** opening and ending ask “Where in the existing world would this happen?” Record the zone, landmark, map coordinates or shared location key, reason, time, weather, witness, physical activity and approach to danger. Choose one of these deliberately.

- **Existing location.** Inspect a small section of the player's world data first. Keep the original elevation, paths, buildings, placement transforms and ground textures. Identify the silhouette that makes this place recognizable.
- **Adapted location.** Set the incident beside an existing road, gate or building. Add the work, wreckage, local traffic and evidence this moment requires. Returning to a place earns its screen time by showing what changed.
- **Original location or interior.** When the story needs a space the map lacks, draw its entrance, exit, light sources, sightlines and connection to the neighboring landmark. Establish the outside before going in. Give a desk, hearth or workbench a job.

Use the Azeroth Quest extraction path for selected sections only. Keep Summoner’s Legends lighting, color, actors and controls. Store selectors in source and generated meshes, textures, recordings and placement data in the private pack. Preserve a reproducible local build without a sibling checkout. Do not stream a continent for a conversation.

Walk the camera path. Check the near ground, working middle distance, far silhouettes and the edges of **each** shot. Look behind both speakers. Reject flat map edges, ocean around inland locations, missing floors, buried feet, props through bodies, visible changes of detail and trees that reveal a void when the camera moves. Water needs a shoreline and a reason. Fog can convey distance. A thicker fog bank cannot repair a missing town.

### Make the location work in motion

1. Trace the route from a recognizable start to a visible destination. Check the exit vector, obstacles, ground contact, slope, sightlines and what will appear behind the next speaker. A run cycle with a fixed heading cannot establish arrival.
2. Inspect the ground at the lowest camera height. Check terrain layers, texture scale, worn edges, grass, small plants, stones, footprints or wheel tracks appropriate to the place. Check wind, contact shadows and transitions onto paths. Keep worn roads clear where traffic would suppress growth.
3. Record what each person wears and carries. Check draw, grip, sheath, shield, staff and tool attachments during gestures and walking. Give occupied hands a way to put things down. A guard facing an attack needs a weapon ready or a visible reason for having lost it.
4. Give nearby people jobs and destinations. Keep retreating workers, reinforcements and enemy pressure visible in the appropriate distance. Check that contact would interrupt dialogue. Place the sound of action in the direction it comes from.
5. Inspect what Azeroth Quest and this repo already extract before authoring replacements. Use selected local map sections, the game’s own renderer and palette, and art-directed additions for missing layers. Verify what actually renders with both camera settings. A successful tile bake alone proves nothing about the shot.

### Block the scene before choosing lenses

- Draw where each person starts, where they look and what makes them move. Keep the axis between speakers legible. An arrival needs a route and an exit needs somewhere to go. Decide whether a threat is heard, seen at a distance, approaching or already in reach. A hostile creature at arm’s length interrupts the conversation immediately.
- Open wide enough to read the place and the route. Follow a moving person or shift attention to a sound. Move close for a question, recognition or decision. Hold the listener when the answer matters more than the speaker. Cut to hands, a workpiece, a track or an unsigned line when it changes the audience’s understanding. Return wide when the next task is spatial. Keep room in the direction of a gaze.
- Start with an environmental sound belonging to that place. Hear the approaching cart before it arrives. Match the action to the contact sound. Allow quiet after bad news. If sound is off, preserve information with action and captions.
- Inspect the opening, both close angles, the meaningful action, and the exit beside each other at phone size. Watch moving cuts at speed as well. Check that a camera move reveals something, the speaker is identifiable, captions clear faces, and the steady-camera version still conveys the action.

### Play contract

Start a row in the [production book](OPEN-HAND.md) before creating a scene. Record its premise, the consequence of the previous scene, its role in the larger story, how it plays in sound and action, and a visible or audible check. After playback record what passed, what changed and what remains open. Give each ordinary region **one opening and one aftermath**. Spend the saved interruptions on establishing geography, acting, discovery and reaction. Let the player fight through the middle uninterrupted. Put optional clues and tactics within reach in Stories. Keep the opening independent of a victory. Once watched or skipped, it stays seen through a defeat, quit after completion, reload, repeat or difficulty change. Settle a boss victory once before showing its ending. Only an explicit replay may bring a completed scene back. Replay must leave the profile unchanged. Check each of these behaviors before handoff.

## Before any assets

Write these five lines in ordinary language. If the answers need a glossary, simplify the scene.

1. **Before** — Where was the player a moment ago? What do they believe, and what unfinished action follows them here?
2. **Want** — Who wants what today? What do they risk? Give the supporting character a life beyond helping the player.
3. **Turn** — What do we see or hear that makes the original plan impossible, costly or newly possible?
4. **Choice** — Who acts on that discovery? What changes for someone else?
5. **After** — What must the player now want to do? What image, sound, promise or debt will return later?

Connect adjacent answers with “because” or “so”. When the only link is “and then”, find the consequence that is missing. Play a rough sequence with temporary readings and weather or room tone before spending credits. The first screening runs without stopping or explaining it to the viewer.

### Panel record

Copy this for each new sequence. A row can cover a continuous action through several camera angles. Give every row a stable scene and beat ID. Record proposed timings separately from measured playback.

| Beat and trigger | Who is where, carrying what | Framing, eyeline and movement | Words, physical sound and silence | What changes and what carries across the cut | Input and replay |
|---|---|---|---|---|---|
| Example · N1, road | Tom offscreen. His mare rides in alone. Mara faces the road. | Follow hooves up to the empty saddle. Turn on Mara’s recognition. | Hooves arrive first. “That’s Tom’s mare. Where’s Tom?” A runner’s breath starts before the reverse. | We are looking for the rider. Tom’s entrance answers the question. | Opening only. Next advances. Skip preserves the party. |

Keep one location and knowledge record alongside the board. Track travel direction, elapsed time, apparent age, outfit, injuries, hands, objects, weather, light, witness and what each character can know. Record the exit state before commissioning the next view. Compare both sides of every cut in thumbnail contact sheets. Review the full uncropped source as well. A slow pan may expose someone who should have left.

### Direction rules

- **Viewpoint.** Decide whose memory or eyes we occupy. A cutaway may show the audience more. It cannot give the narrator that knowledge. Share the observable consequence now and leave its cause for later if discovery matters.
- **Transitions.** Carry a sound, task, eyeline or unfinished gesture into the next shot. A line about a new person needs their entrance or a reason to remember them. A change of place or year needs a legible landmark, journey or time cue. Avoid naming the same thing three times in image, narration and title.
- **Voice coverage.** Record every spoken line, including short replies. Keep a line tied to the speaker and the current caption. Retiming a pause must also move the cut, gestures, facial motion and following cues. Verify each audible start, listen for clipped syllables and competing effects, and check Next, Skip, replay and muted captions.
- **Performance.** Put the addressee, distance, intention and preceding line on the recording sheet. Listen to the end of one take against the start of the next at game volume. Preserve approved voice IDs. Let ordinary memories sound ordinary. Reserve the biggest changes of register for earned turns.
- **Motion.** Board anticipation, physical contact, reaction and a changed final pose. Keep separate depth, inertia, weight and occlusion. Stage wind, cloth, water, light and debris around the moving subject. Make the principal action legible with camera cuts and shake disabled. Leave quiet shots quiet.
- **Sound.** Place each source in the scene. Mark near and far, the transient, the tail, what it interrupts and what the listener expects next. When a signal goes unanswered, teach its normal response first. Let the listener wait through that interval. A louder bed can cover up the missing reply.
- **Player agency.** Make the obstacle visible, let someone demonstrate or describe a useful response, then hand over the relevant action. Check it against the actual encounter and available party. Never promise an ability, drop, target or outcome the player may lack. A story beat cannot settle a reward.
- **Form.** Use in-engine scenes generously for local people, fights, discoveries, teaching and consequences. Reserve moving oil paintings for formative memories, losses or historical scale that earn a break in play. A zone change alone does not earn one. Give repeat runs a clean route past story.

## Campaign review

For each zone, write a local problem, the seven changes of circumstance, a specific technique the player can try, a boss payoff and a reason someone in the next place needs them. Use returning details sparingly. A villager can care about a mill without knowing Voss. Alternate discoveries, movement, instruction, humor, decisions and aftermath. A boss entrance earns its length from what the player has already seen.

Before expanding, demonstrate [Northshire](FIRST-CHAPTER.md#northshire-benchmark) in motion. For the next route use the [travel and allegiance checks](CAMPAIGN-DIRECTION.md#travel-and-allegiance). Leave room between discoveries about Voss. The following area needs a reason to matter on its own.

### Watch it three ways

1. **Silent picture.** Can a stranger place the characters, identify the action and tell what changed? Check the crossing, hands, travel direction, objects and reaction poses. Verify captions at phone size with sound off.
2. **Sound alone.** Can we hear distance, environment, speaker changes and the consequence of a summon? Are any phrases whispered, repeated or rushed without a reason? Check on small speakers and headphones.
3. **Uninterrupted play.** Ask a fresh viewer who needed help, what prevented it, what they expect to happen and what they want to press. Record their answer before explaining the scene. Test skip, replay, interruption, muted playback, steady camera, losses, retries and duplicate grants. Separate capture results, device measurements and player approval in the [verification record](VERIFICATION.md).

When the answer is wrong, fix the first shot that taught the wrong thing. A new caption at the end rarely repairs a false image at the beginning.
