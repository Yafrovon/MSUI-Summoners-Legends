# Summoner’s Legends voice cast

**Continuity for the rewrite.** Keep the approved voice IDs. The new sheet precedes the older cast directory and performance examples. Before recording, compare each role’s knowledge and motive with [campaign direction](CAMPAIGN-DIRECTION.md). Mara meets the player at Northshire. Preserve her uncertainty about what took Voss. Never use an old line to resolve a question the new story leaves open.

## The Open Hand · current recording sheet

Keep the identities in the tables below. Tom voices Elwynn. Edwin returns the wagon to Saldean’s, Elric speaks for the graveyard, Hale serves at both crossings, Bren appears on the three courier runs, Aldis tends the dam and Finn knows Mara from childhood. The visitor’s relationship to Mara should change on a second meeting. The unseen player remains silent.

The live script is in [OpeningFilm](../godot/scripts/OpeningFilm.cs), [FirstCall](../godot/scripts/FirstCall.cs), [chapter dialogue](../content/war/chapters.txt) and [closing lines](../godot/scripts/CampaignScript.cs). Use the approved ElevenLabs IDs and the same English `eleven_v4` model. The eight readings per zone alternate visitor, Mara, visitor, Mara, then repeat after the boss. Keep the last line with the preceding exchange. The two voices may be addressing different people in the scene.

| Zone | Visitor | Direction for readings 0 through 7 |
|---|---|---|
| Elwynn | Tom | Anxious, gentle, scared for his sister, sure of the wolf, relieved, thoughtful, bitter, practical |
| Westfall | Edwin | dryly, lightly, ashamed, firmly, amused, warmly, gently, smiling |
| Duskwood | Elric | hushed, alarmed, urgent, determined, relieved, disturbed, uneasy, quietly |
| Redridge | Hale | urgent, concerned, breathless, confident, delighted, thoughtful, serious, decisive |
| Dun Morogh | Bren | out of breath, concerned, worried, firmly, relieved, amused, proudly, worried |
| Loch Modan | Aldis | urgent, alarmed, anxious, focused, relieved, disturbed, shaken, urgent |
| Wetlands | Hale | urgent, warmly, tense, firmly, quietly, worried, relieved, grave |
| Arathi | Bren | breathless, concerned, uneasy, resolute, relieved, curious, uneasy, shaken |
| Hillsbrad | Finn | warmly, wistful, uneasy, urgent, quietly, shaken, gently, whispering |
| Alterac | Bren | hushed, reading slowly, angrily, resolute, urgent, shaken, pleading, quietly |

Private sources live in `_work/vineyard-sfx/raw`. For the prologue use `ash-0` through `ash-29`, with the original opening, signal, war and horse performances retained where the words still fit. The four ritual lines use 30–33. Elwynn reuses its opening exchange and Tom’s safe-return line, adds `shoe-0` and `shoe-1` for the rescue and uses 35–37 for the closing argument. The other nine zones use `path-{zone}-{0..7}`. The playback bank retains filenames `road-{zone}-{0..6}.wav` and `road-{zone}.wav` for the last line.

With the local takes and paintings available, run `python tools/sound/open_hand.py`, then `python tools/sound/roads.py`, then refresh the media manifest. The second script samples the two notes directly from the first mix. Do not run the historical mixer on its own over a current bank. No voice service is called at runtime.

## The Long Way Home · regions 11–40

[Dialogue, performance directions and notes](../content/war/journeys.txt) follow the new route in order. The first column is the permanent location ID. Use the sixth column for eight reading directions, then columns 7–14 for the eight spoken lines. Use the same visitor and Mara alternation as above. The last seven fields are written notes. Preserve the [cast IDs](#regional-dialogue) and [opening leads](#historical-recording-sheets).

| Returning voice | Regions in this pass |
|---|---|
| Mara · Georgia K | All 30 |
| Voss · Alistair Fox | 26, 27, 30, 40 |
| Korun · Azgar the Cursed | 11, 12 |
| Jori · Nick | 13, 15 |
| Pell · Nib | 14, 17, 18, 25 |
| Fenn · Vane | 16 |
| Aldis · Gideon | 19, 20, 35 |
| Hale · Jack Smith | 21 |
| Ilen · Annabella UK | 22–24, 31, 39 |
| Bren · Fjalar | 28, 32–34, 36 |
| Finn · George | 29 |
| Silas · Callum | 37, 38 |

The private recordings use `home-{region}-{0..7}.wav` under the same raw directory. [The mixer](../tools/sound/roads.py) exports mono 24 kHz `road-home-{region}-{0..7}.wav` to the private bank. These names prevent accidental playback of the previous route. Keep the new painting as `muster-homecoming.png` beside the other oils. [Windows verification](VERIFICATION.md#the-long-way-home) covers the recording audit, including both Desolace pickups.

## Historical recording sheets

The Last Muster · The road south · 20 December 2026

These are the original voice identities. The player approved Mara’s voice. Voss continues with Alistair Fox. Nell has a replacement audition. Tom and the guard retain their first takes. Keep each character’s voice ID across recording sessions. Check with the player before recasting.

| Role | ElevenLabs voice | Voice ID | Performance |
|---|---|---|---|
| Mara | Georgia K – Gripping Suspense Stories | `SnONAtavs5NAyREX85gC` | She survived the pass. Tell the memory to a friend, quietly. Let the silence after the two notes land. Alarm turns to care as she guides the player. |
| Marshal Aldren Voss | Alistair Fox – Wizened Storyteller | `8JCUMl9Ev0c6NwL19LvI` | A commander with a dry sense of humour. At dawn the only person he wants to hear is his pupil. |
| Nell Voss | Rebecca – Warm & Friendly | `jMPkFWIXHKLspaQZEZrx` | A friend letting Mara in on a secret. She expects to catch up to the cart. |
| Tom | Hugo – Warm British Storyteller | `lzN0TG5HpXCab5p781l4` | Young, running out of breath. Get the warning out before stopping. |
| Abbey guard | Roger – British English RP | `4qy6wMAq6VeiLdadIajj` | Deep, projecting over steel. Give a direct order to two people across the road. |

## Regional dialogue

Region numbers in this directory refer to the retired Last Muster route. Keep Mara and Tom on their opening IDs. The other casting choices below are first takes for review. Reuse an ID wherever its character returns. The prompts use the same model as the prologue.

| Role | ElevenLabs voice | Voice ID | Regions |
|---|---|---|---|
| Korun | Azgar the Cursed - The Orc Troll | `3VkFsBHdRPqWKsitgYhJ` | 2, 11, 18 |
| Bren | Fjalar – Gruff Scottish Dwarf Warrior | `TLS15X9bCEDl1vGoUK57` | 3, 19, 20 |
| Ilen | Annabella UK - Calm & Kind | `zfq0mjESBX0oZFsBn17V` | 4, 15 |
| Jori | Nick - Deep, Warm & Confident | `i7oCeRHIZbW2A6cmVWY9` | 5 |
| Silas | Callum - Husky Trickster | `N2lVS1w4EtoT3dr4eOWO` | 6, 10 |
| Edwin | Ciarán O'Connor, Devon | `M0LN6e4AVeqR7Z3wRwEl` | 7 |
| Fenn | Vane - Rugged and gravelly | `cymHWdiF8WjUCg6vvFxx` | 8 |
| Aldis | Gideon – Rugged, Gravelly and Northern | `q1h5HGdnfVxp4TXTJRNN` | 9 |
| Hale | Jack Smith - Pirate Storyteller | `ZvSvMrn8PUoT10rsf371` | 12, 16 |
| Pell | Nib - Mischievous Goblin | `orASQhpwBqekbsFnmI9m` | 13 |
| Elric | Nicholas – Warm, Mature British Narrator | `me4hfvMdsVIdVDhOoFHJ` | 14 |
| Finn | George - Warm, Captivating Storyteller | `JBFqnCBsd6RMkjVDRZzb` | 17 |

### Recording sheet

Use [chapters](../content/war/chapters.txt) in row order. Files are zero-based within each region. The two speakers face one another a few steps apart. The visitor addresses Mara in 0 and 2. Mara answers in 1 and 3. At the return, the visitor speaks in 4 and 6, Mara in 5. The last line turns to the player. Keep its original performance from [CampaignScript](../godot/scripts/CampaignScript.cs). Read the preceding line before recording an answer. A player may have spent an hour between lines 3 and 4.

For each line, prefix the direction in brackets. Use straight apostrophes for the prompt. The spoken forms are High-jahl, nolls, Thel-sa-mar, Ee-len, Dolla-nar and Aw-ber-deen. Keep normal spelling in captions.

| Incident | Visitor | 0 | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|---|---|
| Scent | Tom | anxious | gently | frightened | encouraging | relieved | thoughtful | bitter |
| Signal | Korun | grateful | concerned | uneasy | gently | relieved | startled | thoughtful |
| Forge | Bren | wryly | curious | worried | reassuring | pleased | surprised | serious |
| Bark | Ilen | wistful | hesitant | sadly | encouraging | quietly | realizing | hopeful |
| Water | Jori | concerned | alert | sheepish | decisive | relieved | curious | troubled |
| Register | Silas | dryly | surprised | wryly | determined | wistful | gently | tenderly |
| Purse | Edwin | warning | curious | indignant | determined | amused | remembering | thoughtful |
| Chart | Fenn | worried | curious | urgent | reassuring | relieved | realizing | wryly |
| Seal | Aldis | confused | insistent | worried | decisive | quietly | shaken | thoughtful |
| Courier | Silas | dryly | gently | concerned | softly | tenderly | hesitant | somber |
| Fork | Korun | remembering | curious | serious | determined | amused | earnestly | with admiration |
| Wheel | Hale | quietly | gently | somber | reassuring | relieved | curious | thoughtful |
| Horn | Pell | frustrated | concerned | impatient | urgent | proudly | wistful | matter-of-fact |
| Grave | Elric | puzzled | alert | serious | determined | softly | realizing | gently |
| Witness | Ilen | gently | hesitant | concerned | reassuring | somber | pleading | quietly |
| Berth | Hale | puzzled | wryly | urgent | decisive | serious | anxious | somber |
| Home | Finn | gently | wistful | uneasy | urgent | relieved | disturbed | serious |
| Binding | Korun | warning | concerned | grimly | focused | quietly | gently | thoughtful |
| Roll | Bren | uneasy | concerned | troubled | determined | relieved | urgent | somber |
| Choice | Bren | awkwardly | angry | quietly | resolute | hesitant | firmly | curious |

## Matching a future performance

1. Look up the saved ID in the signed-in ElevenLabs workspace. Use `eleven_v4` with default model parameters and English dialogue. These takes used one generation per prompt. Never silently substitute a name match. Library availability can change. See [ElevenLabs notice periods](https://elevenlabs.io/docs/help-center/product/voices/voice-library/what-is-a-notice-period).
2. Listen to the local unprocessed reference for the nearest emotion. Compare accent, pacing, register and distance. Keep a cleaner take and its prompt when a character is approved. Retain original takes for retiming and keep generation metadata private.
3. Test the new take beside the old one and against the actor’s screen time. The same voice can deliver a line differently on each generation. Mix with the scene and verify dialogue on speakers and muted captions.

## Local reference takes

Each filename below lives under `_work/vineyard-sfx/raw/`. The local quote and generation records are alongside the raw directory. The hyphenated pronunciation is for recording only. The subtitles spell the place Hyjal.

| File | Recording prompt |
|---|---|
| `muster-hyjal.wav` | [somber] I was on the last cart down from High-jahl. ... Marshal Voss held the pass until we were clear. ... His daughter sounded the call for relief. ... [quietly] Two notes. We listened for two in return. ... We heard the mountain give way. ... [sad] At dawn, we found our teacher. ... All we found of his daughter was her horn. |
| `muster-mare.wav` | [alarmed] That's Tom's mare. Where's Tom? |
| `muster-tom.wav` | [out of breath] Defias! They've got Milly's pickers trapped in the vines! |
| `muster-guard.wav` | [shouts] Get them OUT! I'll hold the road! |
| `muster-circle.wav` | [nervous] We haven't used the circle since the sanctuary burned. ... [gently] Remember the first thing Voss taught us? ... We can call. They choose whether to answer. ... [encouraging] Go on. Call someone who can find them. |

The signal in `muster-signal.wav` is a separate 4.2 s effects request using `eleven_text_to_sound_v3`. “A lone medieval brass war horn sounding a call for reinforcements in a vast high mountain valley. Two ringing resonant notes only, first a short low note, then a sustained higher note with a long natural echo. No music.”

## Two notes at Hyjal

In this earlier cut Nell was Grace – Articulate and Natural (`V4HZYYm3TxpSbK1XAFZk`). The revised memory keeps Mara’s original “Two notes” and “We heard the mountain give way” passage from `muster-hyjal.wav`. The rest of that take is reference only. Keep her Southshore delivery warm enough to hear the smile. The last answer should be just for Voss. Nell’s first lesson and her goodbye share the same easy confidence.

| File | Role | Recording prompt |
|---|---|---|
| `muster-gulls.wav` | Mara | [fondly] I was gutting herring on the docks at Southshore when I accidentally summoned half the gulls in Lordaeron. ... [amused] One landed on Marshal Aldren Voss. |
| `muster-gryphon.wav` | Voss | [wryly] Tell me, lass. Think you could do that with a gryphon? |
| `muster-home.wav` | Mara | [warmly] Voss commanded the guard on the road to Stratholme. ... That winter, he took us both on as his apprentices. ... His daughter, Nell, taught me to whistle. |
| `muster-pact.wav` | Nell | [playful] Two notes means, come and find me. ... Whistle them back, and I'll know you're coming. |
| `muster-west.wav` | Mara | [somber] When the Scourge swept through Lordaeron, we sailed west with the survivors. ... In Kalimdor, the demons of the Burning Legion were marching on the World Tree. ... [serious] At Mount High-jahl, Voss and his company held a narrow pass. ... It was the only road down for the wounded. |
| `muster-cart.wav` | Mara | [softly] Nell gave me her place on the last cart. |
| `muster-promise.wav` | Nell | [reassuring] Keep it warm for me, Mara. ... I'll get Father. |
| `muster-ridge.wav` | Mara | [tense] There were reinforcements on the far ridge. ... They'd promised to come as soon as they heard her horn. |
| `muster-remains.wav` | Mara | [sad] At dawn, we found our teacher. ... All we found of Nell was her horn. |
| `muster-question.wav` | Voss | [quietly, grieving] Mara... did you answer her? |
| `muster-answer.wav` | Mara | [tearful] All the way down the mountain. |

The whistle follows the two pitches of the horn. Leave room for it after the lesson and again when the slide dies away. These four extra effects accompany the score, the original horn and the shared foley bank.

| File | Length requested | Effects prompt |
|---|---|---|
| `muster-rockslide.wav` | 7.8 s | Massive mountain cliff breaking apart, first an enormous sharp deep splitting crack, then a catastrophic cascading avalanche of huge tumbling boulders smashing into one another with rolling sub bass impacts, rattling loose stones, rushing gravel and dust, finally receding rumble. Realistic natural outdoor stereo sound. No music. |
| `muster-quay.wav` | 8.2 s | Quiet medieval fishing harbor ambience, water lapping at wooden pilings, gentle ship creaking, a few distant seagull cries in cool morning air, stereo field recording. No music or voices. |
| `muster-host.wav` | 4.9 s | Distant monstrous army rushing uphill through fire with a deep ferocious roar from many beasts and clattering steel shields, frightening visceral outdoor fantasy battle, no music. |
| `muster-wagon.wav` | 5.4 s | Stereo location recording from inside a horse drawn medieval wooden cart on a stony path. Wooden axle creaks and steady wheels rattling over uneven ground with distant hoofbeats. No voices or music. |

## The unanswered horn

The player asked for another Nell audition. The archive above keeps Grace’s `pact` and `promise` for the previous cut. Use Rebecca’s `secret` and `stay` in this cut. Nell’s first whistle comes before her explanation. She teaches Mara in a near whisper. At the cart, she takes a breath to calm her friend and makes a promise she fully expects to keep. The player has yet to review this performance.

Mara stays with Georgia K. Reuse the opening, part of `west` at Hyjal, the two original lines from `hyjal`, and the dawn exchange. Voss keeps Alistair Fox. Preserve the silence between the horn and the clash and again before the mountain gives way. The final scene takes Mara from an admission about her own grief to delight in her friend’s letter.

| File | Role | Recording prompt |
|---|---|---|
| `muster-bridge.wav` | Voss | [serious] The bridge at the mill's gone. ... There's a village across that gorge with a fever, and I've got their medicine. ... [gently] Can you get it to them? |
| `muster-summoner.wav` | Mara | [fondly] Before he wore a marshal's blue, Voss had spent years walking the land, learning to be a summoner. ... [quietly] He showed us how to draw a circle, and let another living soul see through our eyes. |
| `muster-healer.wav` | Mara | [softly] I showed her the village. ... [smiling] She made three trips that night. |
| `muster-secret.wav` | Nell | [playfully, in a hushed voice] Hear those two notes? That means come and find me. ... [teasing] Now whistle them back, so I know you're coming. |
| `muster-undead.wav` | Mara | [uneasy] Years later, we started getting letters about a different kind of fever. ... [quietly] People died. ... And then they got back up. |
| `muster-invasion.wav` | Mara | [somber] We called them the Scourge. ... [quietly] We didn't know then that the dead were clearing a path for the demons of the Burning Legion. |
| `muster-sanctuary.wav` | Mara | [somber] The night our sanctuary burned, we took the last of the villagers west by sea. ... [quietly] It was the last time we used our circle together. |
| `muster-enemy.wav` | Mara | [grave] By the time we reached Kalimdor, the Legion was marching on the World Tree. |
| `muster-stay.wav` | Nell | [out of breath] Mara, look at me. ... [gently, trying to sound brave] Keep my place warm, will you? ... [a little breathless] I'm going back for Father. |
| `muster-witness.wav` | Mara | [strained] We could hear them fighting. ... [quietly] I kept watching that ridge. ... [voice breaking] The reinforcements never came. |
| `muster-maraafter.wav` | Mara | [softly] After that, Voss took Nell's horn and walked away. ... [weary] I came here, to Northshire. ... I couldn't bring myself to draw another circle. |
| `muster-wanderer.wav` | Mara | [reflective] You kept going. ... Four years on the road, finishing the lessons Voss began. ... [warmly] I knew you'd become a summoner when I got your letter about the wolf. |
| `muster-trust.wav` | Mara | [fondly] You cut him out of a hunter's snare. ... [smiles] A winter later, when you were lost in the snow, you drew a circle. ... He came and led you home. |
| `muster-homecoming.wav` | Mara | [tender] I kept a piece of chalk for you. ... Just in case you ever came home. |
| `muster-overrun.wav` | Effect, 8.3 s | Cinematic sound effects, desperate medieval soldiers being overrun in close combat in a mountain pass, terrified men screaming in pain and fear, overlapping urgent wordless yells, frantic ringing sword clashes and brutal heavy blows on shields, armor falling to the ground, battlefield chaos with outdoor mountain echoes. Start suddenly, end with one desperate distant cry. No music, no narration. |
| `muster-howl.wav` | Effect, 4.8 s | A single wild wolf howls gently from a distant hillside in the still forest, a haunting musical call with a long natural outdoor echo receding into quiet wind. No music, no people. |

Rebuild the stems with `python tools/sound/muster.py` after preparing the local recordings, including the shared foley bank. The game plays them offline.

## Refugees on the road

Use `muster-southroad.wav` with Georgia K in place of the old `undead` take. The painting shows refugees arriving. Footsteps and a cart precede Mara’s account. Remove the old letter and its paper sound with the line. Keep the next shot on Mara and Voss seeing what the travelers feared.

> [remembering] Years later, refugees began arriving from the north. ... [uneasy] They said the dead were walking. ... Then we saw them.

## Southshore and the road to Arathi

The accepted casting stays in place. Replace the broken bridge, gryphon and old ridge lines with the takes below. The two notes begin as Nell’s joke about the rescue. Each regional scene has four spoken lines with subtitles. Mara closes each ending. The former stage exchanges are optional written field notes. Keep her delivery close to the player, particularly when she realizes the relief party did answer. The archive above records prior takes for reference.

| Source | Performer | Direction and line |
|---|---|---|
| `muster-rocks` | Mara | [remembering] Then I heard a girl calling for help, out past the breakwater. ... [urgent] I could see her, but the boatmen couldn't. |
| `muster-flock` | Mara | [earnest] I wanted those gulls to show them where she was. ... And all at once, they did. |
| `muster-cloaked` | Mara | [softly] The girl they brought ashore was Nell. ... [warmly] His daughter. |
| `muster-chosen` | Voss | [quietly amazed] Lass, you let a hundred birds see through your eyes. ... Most summoners need a circle for that. ... [gently] Who taught you? |
| `muster-pupils` | Mara | [fondly] No one had. ... So he did. ... [storytelling] That winter, Voss took us both on as his apprentices. |
| `muster-bond` | Mara | [smiling] Nell used to say she couldn't count on a hundred gulls every time she needed me. ... So we settled on two notes. |
| `muster-room` | Mara | [holding back tears] I slid over to make room for her. |
| `muster-stood` | Mara | [softly] For a moment, every man on that pass looked up. |
| `muster-cry` | Horn effect | One commanding, powerful two note medieval bronze signal horn blown by an exhausted human, open-air mountain battleground. Very brief breath into an urgent short low note, directly followed by a higher sustained piercing clear heroic brass blast which swells and frays at the end. A long single echo across a vast ravine. No other instruments or people. No music. |
| `muster-road1` | Mara | [reflective] The king paid us for Hogger before the blood dried. The masons waited seven years. There's a letter here from Durotar. |
| `muster-road2` | Mara | [reflective] That whistle came from a soldier who fought beside us. He says our relief column had a dwarven signalman. |
| `muster-road3` | Mara | [reflective] He made two horns as a pair. Nell carried one. An elf took the other up the ridge. |
| `muster-road4` | Mara | [reflective] She remembers the sound. So why didn't we hear it? Her field notes went south with a healer. |
| `muster-road5` | Mara | [reflective] The healer kept a list of everyone he treated. Half the names are missing. Someone tore the page out. |
| `muster-road6` | Mara | [reflective] One of the missing men is alive. Well, he called it being alive. He asked us to take his wages home. |
| `muster-road7` | Mara | [reflective] She knew her husband's hand at once. On the back of his pay slip he'd drawn our pass. |
| `muster-road8` | Mara | [reflective] There's a second road under the ridge. Our cart went right over it. We never knew. |
| `muster-road9` | Mara | [reflective] Orders to take the lower road. That's our teacher's seal. But Voss was with us. |
| `muster-road10` | Mara | [reflective] The courier remembers who gave him the order. A surgeon with a hundred wounded men behind her. |
| `muster-road11` | Mara | [reflective] She sent them down to carry the wounded. They went willingly. Every last one. |
| `muster-road12` | Mara | [reflective] Three wagons made it out that night. In the third one, a man with a broken horn. |
| `muster-road13` | Mara | [reflective] They mended the horn here. Listen to that second note. It sounds just like hers. |
| `muster-road14` | Mara | [reflective] The signalman died before he could tell Voss. But he left a witness. |
| `muster-road15` | Mara | [shaken] The call was answered. We couldn't hear it from the cart. All these years, I thought they'd left her. |
| `muster-road16` | Mara | [reflective] Voss already knew. He was here a week before us, asking what good an answer was if it came too late. |
| `muster-road17` | Mara | [reflective] Right here on these docks he taught me to ask. Now he's drawing circles that won't let anyone leave. |
| `muster-road18` | Mara | [reflective] It took all of us to break one circle. He's had four years. How many more has he drawn? |
| `muster-road19` | Mara | [reflective] There's a space beside his name on the muster roll. He still expects me to sign it. |
| `muster-road20` | Mara | [resolute] I sent him my answer. Two notes. If he wants to hear the rest, he can come and find me. |

See the current recording sheet for the rebuild order. Keep the source audio, paintings, stems and manifest outside version control.
