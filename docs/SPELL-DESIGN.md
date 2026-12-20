# Spell design: one look for every move

Status: **approved by Nico on 19 December 2026 ("I say build all the families") and built the same day.** Every row marked new has a cast. The proposed names in brackets are not applied. Nico has not reviewed the casts in motion. The [product specification](PRODUCT-SPEC.md#element-palettes-on-casts--19-december-2026) records the decision, the [verification notes](VERIFICATION.md) what was checked and the known faults, and the [basic quality rules](PRODUCT-SPEC.md#basic-quality-rules-for-sculpted-spells) apply to everything here.

## What this changes

The combat rules already give each family one basic, two or three second skills and two or three signatures, and each element of the family owns one pair of them ([branches.txt](../content/war/branches.txt)). The casts did not follow: 624 named moves were drawn by 136 casts. This table gives each of the 624 its own subject and cast.

| Slot | Named moves | Casts before | Casts in this design |
|---|---:|---:|---:|
| S1 basic | 100 | 5 | 100 |
| S2, family base | 100 | 10 | 100 |
| S2, alternates | 160 | 11 | 160 |
| S3, family original | 100 | 100 | 100, kept as built |
| S3, alternates | 164 | 10 | 164 |

Of the 624 rows, 100 are the built family signatures and stay, 20 hand an existing shared cast to the one family it suits best, and 504 are new. 196 rows have the unit run in and strike and 428 have it stand.

Six families also have a fourth slot, added after this table was built: two skills and two passives with casts of their own (`kind:N:3`) and two passives that are always on. They are described in the [product specification](PRODUCT-SPEC.md#sizes-and-fourth-slots--19-december-2026).

## Principles

1. **One move, one look.** No two named moves share a subject.
2. **The cast shows what the icon shows.** Each subject is taken from the move's painted icon, turned into a thing that can arrive, stand formed, act once and leave.
3. **Family language.** Each family has one line of materials and props. Its moves are made of them, so they look like siblings.
4. **One-element moves are drawn for that element.** A move that only the Dark member has is designed in Dark materials outright. Moves shared by two or three elements are written in natural colours and regraded by `ElementTones`.
5. **Three colours.** Every subject names three colours that sit apart on the wheel, because a one-colour subject comes out flat in every element.
6. **Size by slot.** S1 is one prop and the unit's own body. S2 is a medium piece. S3 is the largest thing the family does.
7. **Physical attacks stay.** Close means the unit runs in and strikes. Stand means the unit stays and the subject does the work.
8. **States are shared.** Stun, freeze and sleep are shown on the unit by the game. A cast shows the cause.

## How to read a row

- **Move**: a name in brackets is today's shared name. The name before it is proposed, because 100 basics share five names and 100 family second skills share ten.
- **Elements**: which members of the family have the move.
- **Status**: `keep kind:N` is the family signature that is built and stays. `claim rule:X` or `claim basic:X` hands one of today's shared casts to the family it suits best, so that work is not lost. `new` has to be built.

## Open points for Nico

- Renaming the basics and family second skills needs a display name beside the rule name in the data. Whether a save stores skill names was not checked.
- Sixteen of today's shared casts are claimed by no family: the bell, toadstools, hourglass, shield wall, bellows, totem, grindstone, beacon, lantern, fountain, phoenix, bramble, drum, net, magnet and catapult. Each is retired when its last user has a cast of its own, unless Nico would rather hand it to a family.
- The five families that claim a shared basic keep a cast that is larger than the new rule for a basic allows. Faultline breaks the floor.
- Mend is designed as a party heal, as the review tour treats it.
- Order of building. The proposal is family by family in the order a new player meets them, ten families first as a slice.

## The table

The table was drafted by five parallel designers from each move's rule, owners and icon motif, then merged and checked by script: every move of [branches.txt](../content/war/branches.txt) is present once, no subject is used twice and no new subject repeats a built one. Twenty rows were rewritten by hand where two families chose the same subject or claimed the same cast.

### 0 · Human Warrior · Guard

**Language.** Tempered steel, heraldic lions, tourney colours, shields and castle masonry: everything is forged, riveted or built of dressed stone.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Shieldbreaker (Sunder) | Fire, Water, Wind, Light, Dark | basic | sundered pauldron | Close | A riveted steel shoulder plate flashes up over the target as the sword lands, a bright diagonal seam cuts through it and the two halves slide apart and drop. | steel blue, brass, oxblood | new |
| S2 | Lion Standard (Rally) | Fire, Wind | Rally | banner | Stand | A war standard is driven into the ground beside the warrior and its lion pennant unfurls. A bright chevron lands over each ally. | gold, crimson, steel blue | claim rule:Rally |
| S2 | Shield Bash | Water, Light | Bash | spiked kite shield | Close | A spiked kite shield as tall as the warrior swings in from the side on its arm-strap hinge, slams the target flat-on and rebounds, leaving its boss printed as a dented ring on the floor. | steel grey, cobalt, brass | new |
| S2 | Challenge | Dark | Mark | black gauntlet | Stand | A giant gauntlet of black iron drops knuckle-first into the ground between the lines, uncurls one finger joint by joint to point at the enemy, and a target ring burns in under each foe. | obsidian iron, wine-red rings, fel-green embers in the knuckle seams | new |
| S3 | Worldsplitter | Fire, Water, Dark | Break | axe | Stand | A rune-bound double axe grows from the grip, lifts overhead and comes down across the enemy line. The floor fractures and a second rupture erupts under each foe. | iron blue, ember orange, rune gold | keep kind:0 |
| S3 | Kingslayer | Wind | Execute | king's sword | Close | A crown hangs over the target and a long royal sword drops point-first through it, drives the crown down onto the target and stands quivering in the turf while the crown falls in two halves. | jade-inlaid blade, straw-gold crown, leaf-green tassels | new |
| S3 | Last Rampart | Light | Bastion | crenellated rampart | Stand | A course of white battlement rises out of the ground under the enemy line and throws it back, then three tower shields drop from its merlons, fly home and plant in front of the party. | marble wall, gold shield rims, pale-sky pennants | new |

### 1 · Human Wizard · Mage

**Language.** The observatory and the study: spellbooks, brass instruments, cut crystal, chalk circles and clockwork.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Comet Flick (Spark) | Fire, Water, Wind, Light, Dark | basic | dart | Stand | A small thing of the caster's element is flicked at the target from the fingertips: a coal, an icicle, a leaf dart, a sunstone or a shard of night. | by element | claim basic:Spark |
| S2 | Snowflake Seal (Nova) | Fire, Light | Nova | crystal snowflake | Stand | A six-armed crystal snowflake as wide as the enemy line assembles arm by arm flat above it, turns once and drops, each arm tip pinning the floor beside a foe. | ice violet, silver, pale gold | new |
| S2 | Spellsteal | Water, Dark | Drain | open tome | Stand | A great spellbook opens on its spine beside the target, a hand of light reaches out of the pages and plucks a glowing spiral off the target, and the book claps shut and flies back to the wizard. | indigo leather, parchment cream, brass clasps | new |
| S2 | Arcane Missiles | Wind | Volley | crystal missiles | Stand | Three long faceted crystals form over the staff, cock back and fire in a fan, one into each foe. Three more form and fire for the second hit. | jade crystal, straw-gold tips, leaf-green trails | new |
| S3 | Stormfront | Fire, Water | Storm | thundercloud | Stand | A dark anvil-topped storm cloud gathers over the caster, drifts above the enemy and swells. A forked bolt strikes each foe from its belly. | slate blue, white, violet | keep kind:1 |
| S3 | Time Stop | Wind, Dark | Prison | astronomical clock | Stand | A great brass clock dial rises on edge behind the enemy with two hands sweeping. The hands slam together at twelve, a hoop of numerals drops over each foe and the dial stops dead. | brass, midnight-blue enamel, ivory numerals | new |
| S3 | Star Crash | Light | Meteor | meteor | Stand | A burning rock hangs over a warning ring, falls at an angle into the enemy and stays half buried in its crater. | sunstone gold, marble white, pale sky | claim rule:Meteor |

### 2 · Troll Magi · Hex

**Language.** Carved teak, tusk and bone beads, gourds, cords and bubbling brews: ritual gear lashed together by hand.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Shrunken Head (Hex) | Fire, Water, Wind, Light, Dark | basic | fetish | Stand | A shrunken head on a cord is thrown end over end and bursts into a cloud on the target. | brew green, bone, ochre | claim basic:Hex |
| S2 | Skull Smoke (Blight) | Water, Dark | Blight | tooth rattle | Stand | A giant gourd rattle strung with teeth rises over the enemy on its stick, shakes three times, and each shake drops a purple pall that settles on the foes and stays. | gourd ochre, bone white, poison purple | new |
| S2 | Bad Mojo | Fire, Light | Plague | cauldron | Stand | A black cauldron boils over beside the caster and a low cloud rolls out onto every foe. | black iron, brew green, bone | claim rule:Plague |
| S2 | Mask Splitter | Wind | Strip | tusk hatchet | Stand | A bamboo-hafted hatchet with a tusk blade spins end over end from the caster and splits the ward plate off the target's front. The two halves fall away and the hatchet sticks in the ground behind. | jade-green tusk blade, straw lashing, leaf feathers | new |
| S3 | Eclipse | Fire, Dark | Seal | mask | Stand | A tall carved voodoo mask rises behind the enemy and its eyes light. Its jaw drops open and draws a wisp from each foe. | teak brown, magenta, bone | keep kind:2 |
| S3 | Blood Rite | Water, Wind | DrainLife | offering bowl | Stand | A wide carved bowl on a tripod stands by the caster with a cord run out to each foe. A red bead lifts from every foe and slides down its cord into the bowl, which tips on its pivot and empties over the caster. | dark teak, crimson, ivory beads | new |
| S3 | Spirit Cage | Light | Snare | stake ring | Stand | Sharpened pale stakes thrust up out of the ground in a ring round the enemy line, leaning inward. Cords lash tip to tip and pull tight, and a wisp is drawn off each foe to the knot at the top. | marble-pale wood, gold cord, pale-sky wisps | new |

### 3 · Riverpaw Gnoll · Hunter

**Language.** Rawhide, bone, river reeds and scavenged rusty iron, lashed crudely and marked with hyena spots.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Flint Rake (Rend) | Fire, Water, Wind, Light, Dark | basic | flint claw glove | Close | A rawhide glove tipped with three flint claws forms over the gnoll's paw. It rakes once through the target, a flint chip flies, and the glove unlaces and drops. | flint grey, rawhide tan, blood red | new |
| S2 | Hyena Leap (Pounce) | Fire, Wind | Pounce | pegged hide | Close | As the gnoll lands on the target a spotted hide is flung over it and four bone pegs hammer down at the corners one after another, pinning it flat. | spotted tan, bone white, rust red | new |
| S2 | Hamstring | Water, Dark | Rip | rusty hand axe | Close | A serrated rusty hand axe twice the gnoll's size chops low at the target's legs from the left and a second swings in from the right. Each leaves a torn rag fluttering on the leg. | rust orange, verdigris, dirty linen | new |
| S2 | War Yip | Light | Roar | bone chime pole | Stand | A tall reed pole hung with sun-bleached bones and rings is planted beside the gnoll. It shakes three times, the bones clatter, and each shake sends a ring across the party. | marble-white bone, gold rings, pale-sky ribbons | new |
| S3 | Pack hunt | Fire, Dark | Frenzy | bolas | Close | The gnoll runs in as a three-weight bolas whirls round the target's legs, wraps on the blow and tightens twice more. | rawhide tan, river stone grey, gold | keep kind:3 |
| S3 | Bone Picker | Water, Wind | Execute | jawbone clamp | Close | Two great toothed jawbones lashed at one end rise from the ground either side of the target. The gnoll's blow slams the upper one down like a lever, they crunch shut and spring open cracked. | old ivory, rawhide tan, river teal | new |
| S3 | Brush Raid | Light | Ambush | thicket | Close | Bushes spring up around the target, eyes open in the leaves and two thorned boughs lash across it. | leaf green, yellow, thorn brown | claim rule:Ambush |

### 4 · Dire Wolf · Hunter

**Language.** Fang and fur, snow, pale stone and the iron of a broken kennel: collars, chain and breath mist.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Wolf Bite (Fang) | Fire, Water, Wind, Light, Dark | basic | jaws | Close | A pair of toothed jaws opens beside the target and snaps shut on the blow. | ivory, crimson, slate | claim basic:Fang |
| S2 | Moon Howl (Howl) | Water, Wind | Howl | fang cord | Stand | A rawhide cord strung with long fangs loops out from the wolf round the whole party at shoulder height and pulls taut on the howl. Every fang flashes and one drops to each ally as a glint. | ivory, slate blue, amber | new |
| S2 | Throat Grip | Fire, Dark | Rip | spiked collar | Close | A spiked iron collar with a broken chain snaps shut round the target's neck as the wolf bites, wrenches left, wrenches right and tears open, scattering links. | iron grey, rust red, brass studs | new |
| S2 | Alpha Call | Light | Mark | cairn | Stand | Flat pale stones stack one by one into a cairn beside the wolf, the top stone lights like a small sun, and a ring with a paw mark burns in under each foe. | marble stones, gold lichen, pale-sky light | new |
| S3 | Moon rush | Fire, Wind | Storm | wolf | Stand | A great pale wolf forms beside the caster and crouches, then runs the ground through the enemy line and snaps its jaws. Each foe is raked as it passes. | pale blue, silver, cyan | keep kind:4 |
| S3 | Pack Ambush | Water, Light | Ambush | snow dens | Close | Three snow mounds heave up around the target. The first bursts and knocks its guard plate away, the wolf's own bite lands, then the other two burst in turn with a grey muzzle lunging from each. | snow white, slate blue, amber | new |
| S3 | Night Feast | Dark | DrainLife | kill stone | Stand | A tilted slab of black stone rises from the ground before the wolf. A red rivulet runs from under each foe along cracks in the floor and up a channel carved in the slab, and the wolf drinks as green lights open along its edge. | obsidian slab, wine-red rivulets, fel-green lights | new |

### 5 · Kobold Miner · Guard

**Language.** The pit: candles, picks, ore carts, kegs and timber, iron hoops and raw ore.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Pick Spark (Sunder) | Fire, Water, Wind, Light, Dark | basic | splitting wedge | Close | An iron wedge appears point-first against the target's guard, the pick drives it home in a spray of sparks and the wedge drops out bent. | iron grey, spark gold, candle orange | new |
| S2 | Tunnel Taunt (Dig) | Fire, Light, Dark | Dig | timber adit | Stand | A timber-framed tunnel mouth breaks up through the floor beside the kobold. The tin bell on its lintel swings and clangs three times and each clang sends a ring out of the dark mouth over every foe. The props fold and the mouth caves shut. | timber brown, candle yellow, ore blue | new |
| S2 | Pick Blow | Water | Bash | ore cart | Close | An ore cart on a short run of rail rolls out of the ground and slams into the target as the pick lands, tips on its axle and dumps its wet load over it. | deep-blue ore, pearl-white rail, kelp-green rust | new |
| S2 | Candle Ward | Wind | Shield | tallow candle | Stand | A fat candle as tall as the kobold rises from a wax pool in the middle of the party and iron hoops fold up round it rib by rib. The wick catches and a small flame settles over each ally's head. | straw-pale tallow, jade-green hoops, leaf-green flame | new |
| S3 | Cave in | Water, Dark | Break | mineshaft | Stand | Timber pit props and beams rise as a frame over the enemy and creak. The beams snap, a load of rock drops through and the frame collapses. | timber brown, rock red, iron grey | keep kind:5 |
| S3 | Rock Toss | Fire, Wind | Meteor | powder keg | Stand | A banded keg with a sparking fuse is flipped off a see-saw plank, lands among the enemy and sits fizzing for a beat. It bursts into flying staves and ore chunks and leaves a scorched ring. | oak brown, iron blue, fuse orange | new |
| S3 | Buried Alive | Light | Prison | quarry blocks | Stand | Four pale quarry blocks drop round each foe in turn and lock corner to corner, then a veined capstone slams down on each and leaves only a slit. | marble blocks, gold veins, pale-sky dust | new |

### 6 · Murloc Tidecaller · Healer

**Language.** The tide pool: bubbles, driftwood, sea glass, fishbone and small sea creatures, always rising from water.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Bubble Bolt (Spark) | Fire, Water, Wind, Light, Dark | basic | pufferfish bubble | Stand | A bubble swells between the fins round a spiny pufferfish, is flicked at the target and pops on it in a ring of spray. | teal, pearl, orange spines | new |
| S2 | Dewdrop (Mend) | Water, Light | Mend | glass float | Stand | A green glass fishing float in a net of knotted cord rises from a pool beside the ally and lights from inside. Droplets lift off it and settle on the ally one by one. | sea-glass green, cord brown, pearl | new |
| S2 | Tide Rush | Fire, Wind | Pulse | driftwood waterwheel | Stand | A driftwood waterwheel rises from a pool behind the party, spins up on its axle and flings an arc of water off its paddles over each ally in turn. | driftwood grey, turquoise, starfish orange | new |
| S2 | Salt Wash | Dark | Purify | salt crystals | Stand | A cluster of dark salt crystals grows up out of a brine pool among the party and bursts a spray over every ally. Flecks of grime are drawn back out of them into the crystals, which darken and sink. | obsidian brine, wine-red crystal, fel-green grime | new |
| S3 | Rain song | Fire, Water | Renew | conch | Stand | A spired conch rises on coral from a tide pool, tips back and sounds three rings. Silver rain and a spreading pool answer over every ally. | shell peach, coral red, silver | keep kind:6 |
| S3 | Bubble Reef | Wind, Dark | Haven | anemone bed | Stand | A bed of anemones opens out of a pool under the party with its tentacles waving. Each anemone blows a bubble that rises and closes over one ally as a dome. | rose pink, teal, sand gold | new |
| S3 | Life Current | Light | Revive | great flying fish | Stand | A shaft of light opens over a pale pool behind the party and a great fish leaps up it, spreads its wing-fins at the top and sheds scales of light that drift down onto each ally. | gold scales, marble pool rim, pale-sky fins | new |

### 7 · Forest Bear · Guard

**Language.** The old forest: bark, boughs, moss, river fish and den stone, all heavy and rough.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Bear Swipe (Rend) | Fire, Water, Wind, Light, Dark | basic | claw-torn bark | Close | A tall slab of pine bark stands behind the target for an instant as the swipe lands and is ripped into four strips that fly apart. | bark umber, sap amber, moss green | new |
| S2 | Bough Shield (Guard) | Fire, Water, Light | Guard | bough shield | Stand | Green boughs weave themselves into a round shield as tall as the bear in front of the party, and a smaller one buds off it and swings round to cover each ally. | leaf green, bark umber, berry red | new |
| S2 | Paw Slam | Dark | Bash | slate slab | Close | The bear slams both forepaws down and a slab of black slate levers up out of the floor on one edge behind the target, slaps flat onto it and cracks in three. | obsidian slate, wine-red moss, fel-green glow in the cracks | new |
| S2 | Deep Growl | Wind | Roar | hollow log | Stand | A great hollow log lies in front of the bear like a horn. The bear growls into it three times, the log booms and each growl blows a gust of leaves out of the far end across the party. | straw-pale wood, jade moss, leaf green | new |
| S3 | Earthquake | Fire, Dark | Break | felled pine | Close | The bear runs in and slams. A tall pine cracks at its base and topples across the whole enemy line, then bounces. | pine green, bark brown, earth red | keep kind:7 |
| S3 | Savage Maul | Water, Wind | DrainLife | leaping salmon | Close | The bear charges along the enemy line raking each foe, and from every foe a red salmon of light leaps out in an arc and back into the bear's jaws. | salmon crimson, river teal, bark brown | new |
| S3 | Den Keeper | Light | Bastion | stone den | Stand | A domed den of pale stone heaves up over the party with its arched mouth facing the enemy. A shock ring rolls out of the mouth through the enemy line and the den stands over the party a moment longer. | marble stone, gold moss, pale-sky mouth light | new |

### 8 · Mine Spider · Hex

**Language.** Silk and chitin in the dark of a mine: threads, sacs, dew beads and fangs.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Venom Sling (Hex) | Fire, Water, Wind, Light, Dark | basic | venom sling | Stand | The spider whirls a bead of venom in a sling of silk thread, lets one end go and the bead splashes on the target. | venom green, silk white, chitin violet | new |
| S2 | Sleep Web (Web) | Fire, Wind | Web | web | Stand | Thorn posts spring up around the enemy and a great web settles over them. | silver, violet, thorn brown | claim rule:Web |
| S2 | Egg Burst | Water, Dark | Plague | hanging egg sac | Stand | A swollen egg sac lowers over the enemy on a silk stalk, splits along its seam and lets a green mist fall on every foe. | sickly green, silk grey, yolk yellow | new |
| S2 | Silk Siphon | Light | Drain | beaded dragline | Stand | The spider casts one thick dragline that sticks to the target's chest. Glowing beads run down the line back to the spider, which reels it in and snips it. | silk white, bead gold, venom green | new |
| S3 | Venom rain | Water, Wind | Venom | spider | Stand | A great spider comes down on a thread over the enemy with its legs spread and sprays venom onto each foe. | violet, venom green, black | keep kind:8 |
| S3 | Silk Tomb | Fire, Light | Prison | silk coils | Stand | A silk rope drops from overhead onto each foe. Coils of thread spin down round it ring by ring from head to foot and pull tight, and a dew bead locks the top knot. | silk white, dew blue, amber knot | new |
| S3 | Widow Kiss | Dark | Execute | widow fangs | Stand | Two giant glossy fangs hinge down out of the dark above the target with a bead of venom at each tip, stab into the floor either side of it and close together through a red mark. | obsidian fangs, wine-red mark, fel-green venom | new |

### 9 · Orc Raider · Hunter

**Language.** The war camp: iron-bound timber, hide, chain, brass horns and red war paint.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Raider's Chop (Fang) | Fire, Water, Wind, Light, Dark | basic | fang daggers | Close | Two curved fang-shaped iron daggers cross through the target in an X as the orc strikes and stick in the ground behind it. | iron grey, war-paint red, bone | new |
| S2 | War Paint (Rally) | Fire, Light | Rally | war-paint pot | Stand | A squat iron pot of red paint thumps down on a hide mat beside the orc and a carved wooden hand dips in on its lever arm. It flicks, and a red handprint lands on each ally. | war-paint red, iron black, hide tan | new |
| S2 | Hooked Axe | Water, Dark | Rip | hooked cleaver | Close | A hooked cleaver on a chain bites into the target on the first blow, the chain yanks it back out toward the orc for the second, and the hook stays snagged and drags at the target's leg. | iron grey, blood red, verdigris chain | new |
| S2 | Siege Horn | Wind | Roar | siege horn | Stand | A huge curled horn on a two-wheeled timber carriage rolls up behind the party and tips its mouth up on a pivot. Three blasts roll over the party as rings of wind. | jade-patina brass, straw-lashed timber, leaf-green pennants | new |
| S3 | Blade storm | Fire, Water | Frenzy | barricade | Close | The orc runs in as three spiked log barricades slam into the ground around the target, one with each blow. | timber brown, iron grey, crimson | keep kind:9 |
| S3 | Wolf Rush | Wind, Light | Ambush | wolf-head ram | Close | A short battering ram with an iron wolf-skull head swings on chains from a timber frame. Its first swing knocks the target's guard plate off, the orc's blow lands, and the ram swings back through for the second. | iron grey, timber brown, war-paint red | new |
| S3 | Headtaker | Dark | Execute | guillotine | Close | A timber frame rises around the target and its weighted blade drops and splits the floor. | timber brown, iron grey, blood red | claim rule:Execute |

### 10 · Storm Harpy · Mage

**Language.** The cliff roost: feathers, hollow bone, thorn twigs, eggs and static.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Shock Talon (Spark) | Fire, Water, Wind, Light, Dark | basic | forked thorn twig | Stand | A forked thorn twig crackling between its tines is thrown like a dart, sticks in the target and discharges. | thorn brown, spark gold, storm blue | new |
| S2 | Feather Gale (Gust) | Wind, Dark | Gust | feather twister | Stand | A leaning funnel of spinning rings studded with feathers and twigs touches down at one end of the enemy line, walks along it tugging a wisp from each foe and unravels. | turquoise, tawny feather, violet shadow | new |
| S2 | Quill Storm | Water, Light | Volley | quill harrow | Stand | A row of giant quills hangs point-down over the enemy like a harrow, one above each foe. It drops, lifts clear and drops again. | slate blue, cream, gold tips | new |
| S2 | Wind Theft | Fire | Drain | slag talon | Stand | A great hooked bird's foot reaches down from above the target, closes its claws on a spinning ring of embers, tears it free and carries it back to the harpy. | black slag, ember-red ring, white-hot claws | new |
| S3 | Midnight fan | Water, Wind | Storm | feather fan | Stand | A great fan of black quill feathers opens rib by rib behind the harpy, sweeps forward and darts a feather into each foe. | black, violet, silver | keep kind:10 |
| S3 | Thunder Nest | Fire, Light | Snare | thorn nest | Stand | A great nest of thorn twigs weaves itself round the feet of the enemy line with three eggs glowing in it. The eggs crack, arcs leap between them through every foe and the twigs draw tight. | thorn brown, egg turquoise, spark gold | new |
| S3 | Siren Shriek | Dark | Prison | wing-bone flute | Stand | A giant hollow wing-bone flute hangs over the enemy. Its finger holes light one after another, and on the last a ring drops from its mouth over each foe and clamps shut. | obsidian bone, wine-red rings, fel-green finger holes | new |

### 11 · Bone Guard · Guard

**Language.** The graveyard: old bone, tomb stone, grave iron and funeral gilt.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Bonebreaker (Sunder) | Fire, Water, Wind, Light, Dark | basic | spine flail | Close | The mace head flies off its haft on a chain of five vertebrae, whips once round the target and snaps back into place. | old ivory, ghost violet, rust | new |
| S2 | Bone Ward (Guard) | Water, Wind | Guard | shoulder-blade plates | Stand | A great shoulder blade rises out of the ground in front of each ally, the plates tilt on their iron rivets to overlap, and a line of light runs along the joined edge. | ivory, ghost blue, rust | new |
| S2 | Grave Threat | Fire, Dark | Mark | grave marker | Stand | A leaning iron-bound grave marker heaves up out of the ground in front of the guard and a sigil lights on its face. The same sigil brands the floor under each foe. | slate grey, ember orange, moss green | new |
| S2 | Skull Bash | Light | Bash | funerary urn | Close | A tall funerary urn drops onto the target as the mace lands, rocks on its foot and bursts into dust and shards. | marble urn, gold bands, pale-sky ash | new |
| S3 | Last stand | Fire, Water | Freeze | ribcage | Stand | A spine surfaces under the enemy line and ribs rise splayed on both sides. They snap shut overhead and ghost frost floods the cage. | bone, ghost blue, grave black | keep kind:11 |
| S3 | Marrow Split | Wind, Dark | Execute | grave spade | Close | A rusted long-handled grave spade rises behind the target, tilts back on its heel and is stamped down blade-first through it into the ground. A seam splits the earth and the handle quivers. | rust brown, bone-pale handle, grave-moss green | new |
| S3 | Bone Citadel | Light | Bastion | mausoleum | Stand | A mausoleum front rises behind the party and its doors swing open on their hinges. A wave of light rolls out through the enemy line, the doors close and a door-shaped ward stands in front of each ally. | marble front, gold doors, pale-sky light | new |

### 12 · Feral Worgen · Hunter

**Language.** The cursed village at the forest edge: black fur and claws against barn timber, iron restraints, waystones and wells.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Ripping Claw (Rend) | Fire, Water, Wind, Light, Dark | basic | broken manacle | Close | The broken manacle on the worgen's wrist swings its length of chain round after the claws and lashes the target a beat behind them. | black iron, crimson, bone | new |
| S2 | Blood Howl (Howl) | Fire, Light, Dark | Howl | clawed waystone | Stand | A waystone rises out of the ground beside the worgen, which rakes it top to bottom and leaves five glowing gouges. A gouge mark lifts off the stone and lands on each ally. | stone grey, blood red, moss green | new |
| S2 | Ravage | Water | Rip | shark-tooth rake | Close | A rake of shark teeth set in a kelp-wrapped driftwood bar drags down the target from shoulder to hip, then a second drags across it. Kelp strands stay clinging to the target. | pearl teeth, deep-blue driftwood, kelp green | new |
| S2 | Manhunter | Wind | Drain | game bag | Stand | A hunter's game bag flies open beside the target, gulps a swirl of leaves out of it, cinches its drawstring shut and hops back to the worgen. | straw sacking, jade drawstring, leaf-green swirl | new |
| S3 | Wild hunt | Water, Wind, Dark | Frenzy | paw | Close | A clawed paw bursts from the floor around the target with its digits spread, clenches on it and squeezes twice more. | black fur, bone, pine green | keep kind:12 |
| S3 | Fang Rush | Fire | Ambush | burning barn doors | Close | Two charred barn doors stand shut in front of the target. The worgen bursts through them, one door swings on its hinges and knocks the target's guard away, two blows land in the embers and the doors fall as slag. | ember-red timber, black slag hinges, white-hot cracks | new |
| S3 | Full Moon | Light | DrainLife | marble wellhead | Stand | A round wellhead with a windlass rises in front of the worgen. A rope of light runs from every foe to the windlass, which turns and winds them in, and a brimming bucket rises and tips over the worgen. | marble wellhead, gold windlass, pale-sky rope | new |

### 13 · Wind Spirit · Healer

**Language.** Things the air plays with: seed fluff, kites, chimes, strings and cloud.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Seed Puff (Spark) | Fire, Water, Wind, Light, Dark | basic | dandelion clock | Stand | A seed head forms in the spirit's hand, one puff blows a single barbed seed spinning into the target, and the bare stalk fades. | seed white, gold, leaf green | new |
| S2 | Healing Breeze (Mend) | Water, Light | Mend | glass wind chime | Stand | A chime of glass tubes hangs in the air over the ally. A breeze rings it tube by tube and each note drops a soft ring down over the ally. | sea-glass green, silver, rose ribbon | new |
| S2 | Clear Skies | Fire, Dark | Purify | cloud gate | Stand | A lid of grey cloud hangs low over the party, splits down the middle and rolls apart in two halves. A sun disc behind it sheds a beam on each ally and flecks of murk rise off them into the gap. | cloud white, sun gold, sky blue | new |
| S2 | Fair Wind | Wind | Pulse | leaf kite | Stand | A great box kite climbs behind the party on a taut line, swoops low over the allies and drags its long tail across each of them in turn. | leaf-green sails, straw ribs, jade tail | new |
| S3 | Vesper choir | Fire, Light | Revive | wings | Stand | A great pair of feathered wings and a halo unfold behind the party, beat once and shed light on each ally. | white, gold, pale blue | keep kind:13 |
| S3 | Zephyr Hymn | Water, Wind | Renew | aeolian harp | Stand | A tall harp with no player rises behind the party. A breeze strums its strings from low to high, and each string sends a ripple out to one ally and leaves dew on them. | pale green wood, silver strings, rose gold | new |
| S3 | Quiet Eye | Dark | Haven | storm ring | Stand | A wall of dark spinning cloud bands rises ring upon ring around the party and leans over it. Inside the air is still, a calm disc glows on the floor and sparks glance off the outside of the wall. | obsidian cloud, wine-red seams, fel-green calm | new |

### 14 · Felhound Keeper · Hex

**Language.** The kennel of a demon pack: leashes, muzzles, troughs, posts and black iron, with the hounds' own feelers.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Leash Crack (Hex) | Fire, Water, Wind, Light, Dark | basic | chain leash | Stand | A chain leash with a hooked clasp lashes out from the keeper's hand, cracks on the target and leaves a brand where it struck. | black iron, fel green, oxblood leather | new |
| S2 | Fel Smoke (Blight) | Wind, Dark | Blight | fel trough | Stand | An iron feeding trough of smouldering slop slides out along the ground under the enemy line and fumes rise through every foe and hang there. | iron black, toxic green, rust | new |
| S2 | Spell Eater | Fire, Light | Strip | spiked muzzle | Stand | A spiked iron muzzle of hinged straps flies at the target, clamps shut on the crystal ward in front of it, wrenches the ward off and crushes it to splinters. | iron grey, crystal cyan, oxblood straps | new |
| S2 | Hunt Order | Water | Mark | hitching post | Stand | A hitching post with a heavy ring rises in front of the keeper. Chains unspool from the ring toward every foe and a paw brand of pale light stamps under each. | deep-blue iron, pearl ring, kelp-green chains | new |
| S3 | Doom | Fire, Water | Seal | monolith | Stand | A black standing stone with a carved rune eye rises behind the enemy. The rune fills with light and a doom sigil stamps under each foe. | black stone, fel green, ember | keep kind:14 |
| S3 | Soul Leech | Wind, Light | DrainLife | hound feelers | Stand | Two long segmented feelers rise out of the ground beside the keeper, arc across the field and touch each foe in turn, drawing out a wisp. They curl back and drop the wisps on the keeper. | violet black, bone-white tips, spirit green | new |
| S3 | Kennel Lock | Dark | Prison | obsidian kennel | Stand | One long low kennel of black bars rises over the whole enemy line. Its barred door drops, chains wrap it end to end and a padlock snaps shut on the hasp. | obsidian bars, wine-red chains, fel-green padlock | new |

### 15 · Dreadlord · Hex

**Language.** The gothic manor and its crypt: wrought iron, velvet, organ pipes, seals and roof beams.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Dread Seal (Hex) | Fire, Water, Wind, Light, Dark | basic | signet seal | Stand | A heavy horned signet seal on a short stem drops out of the air in front of the target and stamps it like wax, leaving a sigil. | gothic iron, violet, wax red | new |
| S2 | Sleep Shroud (Web) | Fire, Dark | Web | canopy bed | Stand | Four tall iron bedposts rise at the corners of the enemy line and a canopy rail links them. Curtains slide shut along the rails on every side. | black iron, velvet red, candle gold | new |
| S2 | Mind Thief | Water, Light | Drain | puppet crossbar | Stand | A puppeteer's crossbar descends over the target and its strings hook on. It lifts, a glowing wisp is pulled up the strings, and the crossbar tilts and flies back to the dreadlord with it. | ebony, silver strings, violet wisp | new |
| S2 | Carrion Breath | Wind | Plague | organ pipes | Stand | A crooked rank of organ pipes rises behind the dreadlord and breathes out vapour pipe by pipe, each plume rolling onto one stretch of the enemy line. | straw brass, jade verdigris, leaf-green vapour | new |
| S3 | Nightfall | Water, Dark | Seal | candelabra | Stand | Tall iron candelabra rise around the enemy and burn. Every flame snuffs at once and a dark veil drops over the line. | black iron, candle gold, crimson | keep kind:15 |
| S3 | Bat Swarm | Fire, Wind | Snare | roost beam | Stand | A long crypt roof beam lowers to hang over the enemy with six bats asleep along it. They drop one by one onto the foes, each lifts a wisp back to the beam and hangs up again. | old oak, bat red, iron grey | new |
| S3 | Black Mantle | Light | Bastion | horned helm | Stand | A colossal horned helm drops visor-first among the enemy and throws them back. Its two cheek plates swing out on their hinges, fly home and plant in front of the party. | marble helm, gold trim, pale-sky plume | new |

### 16 · Dragon Guardian · Mage

**Language.** The hoard and the dragon's own body: coin, gong and crown, horn, scale and crystal.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Hoard Coin (Spark) | Fire, Water, Wind, Light, Dark | basic | hoard coin | Stand | A single great coin is flipped off the guardian's claw, spins edge-on across the field and strikes the target flat with a ring of light. | gold, pale blue, crimson | new |
| S2 | Crystal Breath (Nova) | Fire, Water | Nova | sapphire spill | Stand | A heap of cut sapphires spills out of the air before the dragon. Each gem skitters to a foe's feet and bursts into a spike of ice crystal around its legs. The spikes craze and fall as glitter. | sapphire blue, gold, frost violet | new |
| S2 | Scale Volley | Wind, Dark | Volley | shed scales | Stand | A curved plate of overlapping scales stands behind the guardian. Its top row lifts off, turns edge-on and flies, one scale into each foe, and the second row follows. | bronze, teal, ember red | new |
| S2 | Drake Call | Light | Mark | dragon gong | Stand | A great gong hangs between two horn pillars beside the guardian and a clawed mallet swings on its pivot to strike it. A ring rolls out from the gong and burns in under each foe. | gold gong, marble pillars, pale-sky rings | new |
| S3 | Starfall | Fire, Wind | Break | star | Stand | A spiked star crystal forms high overhead and hangs turning, then plunges into the enemy and shatters. A splinter erupts under each foe. | pale gold, crystal white, deep blue | keep kind:16 |
| S3 | Comet Lance | Water, Dark | Meteor | horn lance | Stand | A great spiralled lance of dragon horn forms high over the guardian, tilts down and is thrown. It runs through a globe of ice hanging over the enemy, shatters it onto them and buries itself to half its length. | ivory horn, deep blue, comet orange | new |
| S3 | Frozen Crown | Light | Prison | great crown | Stand | A crown as wide as the enemy line drops round it with its points up like a palisade. Pale crystal grows up between the points until the line is sealed inside. | gold crown, marble-white crystal, pale-sky gems | new |

### 17 · Naga Siren · Healer

**Language.** The deep court: scales, strung pearls, kelp, shell instruments and a light for lost sailors.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Spark Eel (Spark) | Fire, Water, Wind, Light, Dark | basic | spark eel | Stand | A small eel of jointed light whips out from the siren's hand, wraps once round the target, discharges and is gone. | violet, sea green, white | new |
| S2 | Kelp Balm (Mend) | Fire, Water | Mend | kelp fronds | Stand | Kelp fronds rise from a pool around the ally and wind round it from the feet up like a bandage. Their float bladders glow, then the fronds unwind and sink back. | kelp green, pearl, amber bladders | new |
| S2 | Pearl Song | Wind, Light | Purify | pearl string | Stand | A long string of pearls spirals up out of a pool in the middle of the party and its pearls light one after another. One pearl flies off to each ally and a fleck of grime lifts away where it lands. | pearl white, rose, sea green | new |
| S2 | Surf Dance | Dark | Pulse | shell tambourine | Stand | A great hoop tambourine of black shell spins on edge through the party in a figure of eight. Each clash of its jingles drops a ring over one ally. | obsidian shell, wine-red jingles, fel-green skin | new |
| S3 | Tide of life | Water, Dark | Renew | clam | Stand | A ribbed clam rises from dark water and opens on a glowing pearl. The pearl pulses once and a tide of bubbles mends every ally. | slate blue, flesh pink, nacre | keep kind:17 |
| S3 | Ocean Veil | Fire, Wind | Haven | scaled orb | Stand | A great orb covered in overlapping scales turns above the party. Its scales peel off row by row and each flight of them settles as a small scaled shield over one ally. | sea green, pearl, violet | new |
| S3 | Drowned Call | Light | Revive | lighthouse | Stand | A small lighthouse rises from a pool behind the party and its lamp turns once. The beam sweeps across every ally, the fallen included, and lifts them where it passes. | marble tower, gold lamp, pale-sky beam | new |

### 18 · Jungle Stalker · Hunter

**Language.** The rainforest and its ruin: great leaves, limbs, orchids, old paving and gold-tipped claws.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Leopard Bite (Fang) | Fire, Water, Wind, Light, Dark | basic | fang charm | Close | A single crescent fang on a thong swings once round the target's neck as the cat's teeth close, bites in and unwinds. | gold, spotted tan, jungle green | new |
| S2 | Cat Leap (Pounce) | Fire, Wind | Pounce | flagstones | Close | Paving slabs burst up in a ring around the target as the blow lands. | ruin grey, moss green, gold | claim rule:Pounce |
| S2 | Stalk | Water, Dark | Mark | elephant-ear leaves | Stand | A stand of giant broad leaves unfurls between the lines and parts a hand's width on two glints. A claw-mark ring appears under each foe. | deep green, gold glints, magenta veins | new |
| S2 | Rake | Light | Rip | triple sickle | Close | Three curved sickle blades on one handle rake down the target, fold together on their rivet, open again and rake across it. | gold blades, marble handle, pale-sky edge light | new |
| S3 | Moonstring | Water, Wind | Frenzy | bow | Stand | A great bow forms above and behind the stalker, draws and looses three arrows of light at the target. | silver, jade, moon white | keep kind:18 |
| S3 | Canopy Leap | Fire, Light | Ambush | canopy limb | Close | A leafy tree limb lowers over the target and a vine noose from it yanks the target's guard up and away. The cat drops from the limb for two blows and the limb lifts clear. | bark brown, leaf green, orchid pink | new |
| S3 | Night Prowl | Dark | DrainLife | black orchids | Stand | A black orchid sprouts beside each foe and opens on its petal hinges. A light is drawn out of the foe into each bloom, the blooms close and the lights race along a vine in the ground to the cat. | obsidian petals, wine-red stems, fel-green lights | new |

### 19 · Ogre Brute · Guard

**Language.** Whatever an ogre can lift: tree trunks, stumps, cooking iron, strapped plate and raw rock.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Club Smash (Sunder) | Fire, Water, Wind, Light, Dark | basic | roped millstone | Close | A rough millstone on a rope swings down with the ogre's fist and thumps the target. It bounces once on its rim and rolls away flat. | rock grey, rope tan, rust red | new |
| S2 | Stump Taunt (Dig) | Fire, Dark | Dig | upturned stump | Stand | The ogre punches down, heaves a whole tree stump out of the ground and slams it upside down between the lines with its root ends in the air. A ring lands under each foe. | bark brown, clay red, moss green | new |
| S2 | Headbutt | Wind, Light | Bash | brow griddle | Close | A black iron griddle is strapped across the ogre's brow on the run-in. He butts the target with it, the griddle rings and flies off spinning. | iron grey, brass rivets, hide red | new |
| S2 | Belly Laugh | Water | Roar | belly plate | Stand | A round studded plate straps itself over the ogre's gut. He slaps it three times and each slap rolls a ring of water out over the party. | deep-blue bronze, pearl studs, kelp straps | new |
| S3 | Avalanche | Fire, Light | Break | boulders | Stand | Boulders are heaved out of the ground into a heap, then roll and bound through the enemy line and break the floor under it. | rock grey, ice blue, earth brown | keep kind:19 |
| S3 | Club Toss | Water, Wind | Meteor | spiked trunk club | Stand | A whole tree-trunk club studded with iron spikes is hurled end over end in a high arc, lands head-down among the enemy and stays planted, quivering. | bark brown, iron blue, lichen yellow | new |
| S3 | Iron Hide | Dark | Bastion | giant breastplate | Close | A huge breastplate slams down in front of the ogre like a wall and he shoulder-charges it into the enemy line. Its plates peel off at the rivets and one flies back to stand in front of each ally. | obsidian plate, wine-red straps, fel-green rivets | new |

### 20 · Thorn Satyr · Hex

**Language.** Briar and rose cane, curled ram horn, cloven hoof, drinking horns and wild blossom from an overgrown hill shrine.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Horn Curse (Hex) | Fire, Water, Wind, Light, Dark | basic | curled ram horn | Stand | A curled ram horn forms at the satyr's lips and is blown once. A smoke ring rolls from its mouth, closes round the target like a collar and the horn crumbles to bark. | bone ivory, violet smoke, moss green | new |
| S2 | Canker Rose (Blight) | Fire, Dark | Blight | canker rosebush | Stand | A blighted rosebush breaks up through the turf among the enemy and its swollen hips ripen in a second. The hips split on their seams and a mote of rot drifts onto each foe, leaving the bush black and bare. | lime green, magenta hips, black-brown cane | new |
| S2 | Spirit Tap | Wind, Light | Drain | banded drinking horn | Stand | A silver-banded drinking horn on a tripod stands up beside the target and tips its mouth toward it, drawing out pale wisps. It swings on its pivot to face the satyr and pours the light back along the ground. | oxblood horn, silver-blue bands, pale green wisps | new |
| S2 | Briar Lash | Water | Strip | reed thorn whip | Close | The satyr runs in as a long whip of river reed set with pearl thorns uncoils from its hand. It wraps a pearl ward disc on the target and rips it away in two halves that sink into a puddle. | kelp green, pearl, deep blue | new |
| S3 | Soul harvest | Wind, Dark | Venom | scarecrow | Stand | A straw scarecrow rises among the enemy and turns its head. Crows of shadow burst from its coat and a rot settles on each foe. | straw yellow, crow black-violet, rot green | keep kind:20 |
| S3 | Thorn Garden | Fire, Water | Snare | thorn labyrinth | Stand | Low walls of rose cane grow out of the ground in a spiral under the whole enemy line and close ring by ring around their legs. Each ring's blossoms open and drink a mote from the foe it holds, then the canes wither flat. | dark green, rose red, straw yellow | new |
| S3 | Night Sap | Light | DrainLife | sunthistle | Stand | A great marble-white thistle rises on a thorned stalk behind the enemy and its head bursts open. A gold seed dart strikes each foe, swells with light and floats back as thistledown to settle on the satyr. | marble white, gold, pale sky | new |

### 21 · Sunscale Raptor · Hunter

**Language.** Sun-baked scale, hooked claw, crest feather, fossil stone and nest dust from a hot badland.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Crest Snap (Fang) | Fire, Water, Wind, Light, Dark | basic | bone crest | Close | The raptor runs in and a ridged bone crest grows over its skull for the lunge. It butts and snaps in one motion and the crest flakes off as scales. | sun orange, bone cream, slate blue | new |
| S2 | Sun Plume (Gust) | Fire, Light | Gust | sun plume | Stand | One giant flight feather stands quill-down beside the raptor and sweeps once on its quill like a fan blade. A crescent of wind rolls through the enemy and loose barbs drift down behind it. | yellow, rust red shaft, sky blue | new |
| S2 | Sickle Claw | Water, Dark | Rip | sickle claw | Close | The raptor kicks as a giant hooked toe claw on a jointed toe erupts beside the target. It hooks down, then flicks up for the second strike and leaves a venom-wet groove. | amber, slate blue, venom green | new |
| S2 | Sun Spikes | Wind | Volley | sail frill | Stand | A neck frill of jade spars fans open behind the raptor, rib by rib. Its leaf-green spikes launch in two volleys, one from each half of the fan, and stand quivering in the ground by each foe. | jade, straw, leaf green | new |
| S3 | Stampede | Fire, Water | Frenzy | tar pit | Close | The raptor runs in as a tar pit opens under the target. Three great bubbles burst in turn and fling tar. | tar black-blue, amber, bone white | keep kind:21 |
| S3 | Jawbreaker | Wind, Light | Execute | fossil maw | Close | The raptor leaps as two halves of a stone fossil maw break up through the ground on either side of the target. The upper half drops on its hinge and the stone teeth meet, cracking the floor, then both halves sink. | sandstone, lichen green, rust red | new |
| S3 | Dust Sprint | Dark | Ambush | obsidian raptors | Close | Two raptors of obsidian blades with fel-green eyes rise from the dust and circle the target as the caster runs in. The first tears a plate away, then both cross through it, one after the other, and break into shards. | obsidian, wine, fel green | new |

### 22 · Defias Bandit · Hunter

**Language.** Red sashes, daggers, purses, rope, lockpicks, crates and cellar hatches from a thieves' hideout.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Gut Stab (Rend) | Fire, Water, Wind, Light, Dark | basic | fanned dagger | Close | The bandit runs in and the dagger splits into three stacked blades that fan open on the hilt. One sweep leaves three close cuts and the blades snap back into one. | steel blue, sash red, brass | new |
| S2 | Blackjack (Pounce) | Water, Light | Pounce | leather blackjack | Close | A weighted leather cosh swings down on its strap from above the target as the bandit strikes. Its seam splits on the blow and lead shot scatters across the floor. | tan leather, teal cord, crimson | new |
| S2 | Pickpocket | Fire, Dark | Strip | drawstring purse | Stand | A fat velvet purse appears hanging at the target's belt. A hooked line whips out from the bandit, snags it and yanks it back, spilling coins all the way. | purple velvet, gold, teal lining | new |
| S2 | Shiv | Wind | Rip | bottle-glass shivs | Close | The bandit runs in with two shivs of jade bottle glass bound in straw. The first is driven in and left standing, the second follows beside it, and a leaf-green stain spreads between them. | jade, straw, leaf green | new |
| S3 | Crosscut | Fire, Light | Frenzy | dice | Stand | Two bone dice are thrown across the lane, skip once and settle on ones. Red aces flare and the roll pays out in a fountain of coins. | bone, ace red, gold | keep kind:22 |
| S3 | Backstab | Water, Wind | Ambush | smuggler's hatch | Close | A plank hatch flips open in the floor behind the target. A grapnel on a rope shoots out and tears the target's guard plate away, then two dagger arms stab up from the hatch in turn before it slams shut. | weathered oak, iron blue, sash red | new |
| S3 | Cutlass Fall | Dark | Execute | hoisted cutlass | Close | A timber hoist arm swings out over the target with a giant obsidian cutlass hanging point-down from its pulley. The bandit cuts the rope and the blade drops and stands quivering in a wine-dark split. | obsidian, wine, fel green | new |

### 23 · Scarlet Inquisitor · Hex

**Language.** Scarlet wax and tabards, black iron, brands, tongs, seals, lecterns and chapel stone.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Condemn (Hex) | Fire, Water, Wind, Light, Dark | basic | wax seal stamp | Stand | A brass seal stamp drops from above onto the target and presses once. It lifts away and leaves a glowing wax seal with two ribbons. | scarlet wax, brass, ink blue | new |
| S2 | Iron Star (Nova) | Fire, Wind | Nova | morning star | Stand | A great iron morning star on a chain drops into the middle of the enemy and buries itself. Its spikes shoot outward along the floor as shards of rime, one to each foe. | iron blue, scarlet, brass | new |
| S2 | Accuse | Light, Dark | Mark | branding iron | Stand | A long branding iron lifts out of a coal pan beside the caster, swings out in its tongs and stamps a burning sigil on the floor before the enemy. A copy of the sigil lights under each foe. | black iron, ember orange, violet smoke | new |
| S2 | Scourge | Water | Plague | knotted scourge | Stand | A scourge handle stands upright in a font of dark water with three kelp-rope tails set with pearl barbs. The tails whirl round on the handle and lash across the enemy line, and the brine they throw stains each foe. | kelp green, pearl, deep blue | new |
| S3 | Purging flame | Fire, Dark | Break | censer | Stand | A brass censer on chains swings out over the enemy trailing smoke and spills a sheet of white fire, then swings back through them. | brass, white fire, scarlet | keep kind:23 |
| S3 | Judgement | Water, Wind | Prison | stocks | Stand | Wooden stocks rise around each foe and slam shut under a padlock. | oak brown, iron blue, scarlet seal | claim rule:Prison |
| S3 | Trial by Fire | Light | Meteor | judgment altar | Stand | A marble altar with gold candlesticks rises among the enemy. A column of pale fire comes down on it from above, the altar cracks in two and the fire washes out over the whole line. | marble, gold, pale sky | new |

### 24 · Bristleback · Hunter

**Language.** Boar hide, studded war harness, red war paint, oak rams and hunting spears from a hill warband.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Shoulder Rip (Rend) | Fire, Water, Wind, Light, Dark | basic | studded pauldron | Close | The boar runs in and a studded hide pauldron swells on its shoulder for the slam. The studs rake the target and three of them are left rolling on the floor. | hide brown, iron blue, war-paint red | new |
| S2 | Ram Charge (Pounce) | Fire, Wind | Pounce | boar-head ram | Close | An oak log capped with an iron boar head swings on chains from a timber frame that stands up beside the target. It lands with the boar's own charge and swings back empty. | oak brown, iron blue, war-paint red | new |
| S2 | Gore | Water, Light, Dark | Rip | hide rack | Close | A red hide stretched on a drying frame stands up behind the target and the boar's rush drives the target into it. Two rips open across the hide, one after the other, and their edges fester green. | red leather, pale wood, sick green | new |
| S3 | Tusk charge | Fire, Water | Frenzy | tusks | Close | The boar charges in as two great curved tusks thrust up through the floor across the target and rock forward twice more. | ivory, earth brown, crimson | keep kind:24 |
| S3 | Tusk Spear | Wind, Dark | Execute | lugged boar spear | Close | A giant boar spear plants its butt in the ground behind the boar and tips forward on it like a falling mast. The head drives into the target's spot and the crossbar stops it with a jolt. | bronze, crimson tassel, teal binding | new |
| S3 | Bramble Rush | Light | Ambush | thorn tunnel | Close | Hoops of ivory cane spring up one after another along the lane from the boar to the target. The boar charges through, the last hoop snaps shut and tears the target's guard away, and two blows land at the end of the run. | marble ivory, gold thorns, pale sky | new |

### 25 · Reef Crab · Guard

**Language.** Fluted shell, barnacle, sea glass, kelp, mooring iron and tide-pool sand.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Sidle Snip (Rend) | Fire, Water, Wind, Light, Dark | basic | scallop shears | Close | The crab scuttles in and two flat scallop-shell blades hinge open on its claw like shears. They snip once across the target and fold away. | shell pink, sea blue, sand gold | new |
| S2 | Shell Screens (Guard) | Fire, Water | Guard | scallop screens | Stand | A ribbed scallop shell stands up out of a tide pool in front of each ally and tilts over them on its hinge. Each sheds a bead of light onto its ally and settles back into the sand. | shell pink, sea blue, sand gold | new |
| S2 | Claw Smash | Wind, Light, Dark | Bash | crusher claw | Close | A giant crusher claw on a jointed arm rises out of the sand beside the target and lifts high. It comes down closed like a hammer, bends at the elbow, then opens and sinks. | slate blue, orange joints, cream | new |
| S3 | Tidal clamp | Water, Wind | Freeze | wave | Stand | A standing wave rises behind the enemy, hangs at its crest, breaks over the line and stiffens into ice. | deep blue, foam white, sea green | keep kind:25 |
| S3 | Coral Armor | Fire, Light | Bastion | barnacle ridge | Stand | A ridge of giant barnacles erupts under the enemy line and each opens its plates and fires a jet. Shell plates break off the ridge, fly back and stand before each ally. | chalk white, anemone purple, rust orange | new |
| S3 | Shear | Dark | Execute | mooring bollards | Close | Two obsidian bollards rise either side of the target with a wine-rusted chain drawn taut across it. The crab runs in and snips the chain, and both ends whip back through the target. | obsidian, wine, fel green | new |

### 26 · Stone Basilisk · Hex

**Language.** Granite scale, gravel, quartz, lichen, stalagmite and flowstone from a quarry cave.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Stone Lick (Hex) | Fire, Water, Wind, Light, Dark | basic | forked stone tongue | Stand | A long forked tongue of jointed stone darts from the basilisk's mouth and taps the target. It snaps back and leaves a patch of lichen where it touched. | granite blue-grey, lichen yellow-green, rose quartz | new |
| S2 | Stone Lull (Web) | Water, Dark | Web | petrified chain canopy | Stand | Four stalagmites rise at the corners of the enemy group and stone chains swing up between them and cross. The canopy sags, lowers onto the foes and sifts grey dust over them. | granite blue-grey, rust orange, pale green dust | new |
| S2 | Stone Spit | Fire, Wind | Strip | stone mortar | Stand | A squat stone mortar carved as a lizard's open mouth rises beside the basilisk and tips back. It jerks forward and fires a burst of gravel that chips a plate off the target, and the plate shatters on the floor. | sandstone, moss green, slate violet | new |
| S2 | Toxic Hide | Light | Plague | scaled hide dome | Stand | A dome of overlapping marble scales rises in the middle of the enemy. The scales lift in a wave on their hinges and gold ichor seeps from under them and runs to each foe. | marble, gold, pale sky | new |
| S3 | Petrifying gaze | Water, Wind | Freeze | statue | Stand | Two green beams sweep the enemy. Stone plates rise around each foe and close into a rough statue, then crack away. | granite grey, beam green, rust | keep kind:26 |
| S3 | Calcify | Fire, Light, Dark | Snare | travertine terraces | Stand | A tide of pale flowstone creeps along the floor from the basilisk and climbs each foe's legs in stepped rims. A yellow light runs back along it to the basilisk and the terraces crack off. | cream stone, mineral teal, rust orange | new |

### 27 · Carrion Kite · Hunter

**Language.** Ragged pinions, hooked beak, bleached wishbones, desert dust and carrion from under a hot sky.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Beak Tear (Fang) | Fire, Water, Wind, Light, Dark | basic | hook beak | Close | The kite swoops in and a great hooked beak sheath grows over its own. It tears once, downward, and the sheath splits and falls away. | bone yellow, slate grey, blood red | new |
| S2 | Thermal (Gust) | Fire, Light | Gust | dust devil | Stand | A dust devil of ochre rings spins up beside the kite as it beats its wings. It walks across the enemy line dragging grit and three feathers, then unravels from the top. | ochre, slate blue, rust red | new |
| S2 | Scavenge | Water, Wind, Dark | Drain | wishbone | Close | A glowing wishbone appears across the target as the kite flies in and takes one arm of it in its beak. It snaps, and the larger half is carried back to the kite's place and fades into it. | ivory, marrow pink, teal glow | new |
| S3 | Carrion dive | Wind, Light | Storm | gibbet | Close | The kite dives in as a gallows post with a hanging iron cage stands up among the enemy. The cage swings through every foe. | iron grey-blue, rope tan, rust red | keep kind:27 |
| S3 | Talon Dive | Fire, Water | Ambush | scaled legs | Close | A pair of huge scaled legs with hooked toes drops out of a cloud puff above the target as the kite dives. One foot tears a plate away and tosses it, then both stamp down in turn and the toes clench. | scale yellow, hook black, storm blue | new |
| S3 | Carrion Feast | Dark | DrainLife | vulture kettle | Stand | Three vultures of obsidian feather wheel down out of the dark and one lands by each part of the enemy line. Each pecks once on its hinged neck and lifts off carrying a wine-red morsel of light back to the caster. | obsidian, wine, fel green | new |

### 28 · Centaur Skirmisher · Hunter

**Language.** Horsehair, rawhide, ash-wood spears, quivers, bronze fittings and steppe dust.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Spear Jab (Fang) | Fire, Water, Wind, Light, Dark | basic | broad spearhead | Close | The centaur gallops in and the spear's head swells to a broad leaf blade for the thrust. It nicks the target with a gold flare and shrinks back to size. | bronze, horsehair red, steel blue | new |
| S2 | Horsetail Standard (Rally) | Fire, Wind | Rally | horsetail standard | Stand | A pole is driven into the ground beside the party and a ring hung with horsetails drops onto its top and spins. Sparks shed from the tails and land on each ally. | ash wood, horsehair red, turquoise beads | new |
| S2 | Barbed Rain | Water, Light, Dark | Volley | fringed quiver | Stand | A giant fringed quiver stands up behind the centaur and shrugs forward on its strap. A flight of barbed arrows leaps out and lands one on each foe, then it shrugs again for the second flight. | rawhide tan, fletching teal, barb crimson | new |
| S3 | Outrider volley | Fire, Water | Frenzy | hooves | Close | The centaur gallops in as three great hooved forelegs stamp down on the target, each leaving a horseshoe print. | chestnut, iron blue, dust gold | keep kind:28 |
| S3 | Flanking Run | Wind, Light | Ambush | scythed axle | Close | Two spoked wheels on a scythed axle roll in an arc round behind the target while the centaur gallops at its front. The axle's hook rips the target's guard away and the two wheels strike it one after the other. | ash wood, bronze, rawhide red | new |
| S3 | Rider Lance | Dark | Execute | obsidian lance | Close | A long obsidian lance grows from the centaur's arm as it charges. Its point punches through a ring of wine-dark mail that forms before the target and carries it off the far side. | obsidian, wine, fel green | new |

### 29 · Marsh Crocolisk · Hunter

**Language.** Marsh water, lily pads, reeds, mud, scutes and teeth from a drowned riverbank.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Marsh Lunge (Fang) | Fire, Water, Wind, Light, Dark | basic | duckweed wake | Close | A V-shaped wake of marsh water and duckweed races along the ground beside the crocolisk as it lunges and breaks over the target on the bite, flinging two reeds. | marsh green, mud brown, gum pink | new |
| S2 | Lily Lunge (Pounce) | Fire, Water | Pounce | giant lily pad | Close | A giant lily pad spreads on a marsh pool under the target as the crocolisk lunges up through it. The pad's two halves fold up and slap shut around the target, then fall open and sink. | lily green, bloom pink, peat brown | new |
| S2 | Lockjaw | Wind | Rip | jade tooth row | Close | Two rows of jade teeth break up along a seam in the ground under the target, bedded in straw-pale reed. The rows lean together and bite, open, and bite again, leaving a leaf-green froth. | jade, straw, leaf green | new |
| S2 | Undertow | Light, Dark | Drain | whirlpool float | Stand | A reed-ringed whirlpool opens under the target with a bright cork float bobbing on it. The float is dragged down the funnel and pops up in a second pool at the crocolisk's feet. | marsh green, float orange, deep blue | new |
| S3 | Death roll | Water, Wind, Dark | Freeze | tail | Close | The crocolisk runs in as a huge armoured tail bursts from swamp water and sweeps round through every foe. | scute green, swamp brown, rime blue | keep kind:29 |
| S3 | Swallow | Fire, Light | DrainLife | throat sac | Stand | A great pale throat sac rises from marsh water behind the enemy and swells, drawing a red mote out of each foe. It gulps once, flattening, and the glow runs under the water to the crocolisk. | cream, rib pink, marsh green | new |

### 30 · Grove Dryad · Healer

**Language.** Leaf, blossom, dew, bark, seed and firefly light from a spring glade.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Firefly (Spark) | Fire, Water, Wind, Light, Dark | basic | firefly | Stand | A fat firefly with beating leaf wings leaves the wand, flies one loop and bumps the target. Its lit abdomen bursts into pollen. | leaf green, amber, violet | new |
| S2 | Lotus Cradle (Mend) | Fire, Light, Dark | Mend | lotus | Stand | A lotus bud rises on its pad beside the party, opens petal by petal and sheds its light on each ally. | petal pink, pad green, gold heart | claim rule:Mend |
| S2 | Dew Drop | Water, Wind | Purify | dew leaf | Stand | A giant curled leaf arches over the party on its stalk and a great dewdrop gathers at its tip. The leaf dips and the drop falls, splitting into one bead for each ally that washes down them. | leaf green, clear aqua, stem violet | new |
| S3 | Spring garden | Fire, Wind | Renew | trellis | Stand | A garden arch rises beside the party and climbing roses race up it and bloom. Petals drift over each ally. | rose pink, leaf green, pale wood | keep kind:30 |
| S3 | Barkskin | Water, Dark | Haven | bark husks | Stand | Two curved husks of bark rise from moss either side of each ally and clasp shut around them. They open again, a butterfly lifts from each and a ring of moss is left at every ally's feet. | bark brown, moss green, butterfly orange | new |
| S3 | Rebirth | Light | Revive | winged seed | Stand | A great gold winged seed spins down from above on its single wing and lands point-first in marble-white soil at the centre of the party. It splits and a shoot of pale light rises through each ally. | gold, marble, pale sky | new |

### 31 · Timbermaw · Guard

**Language.** Carved wood, fur, feathered clubs, lodge poles, painted paw signs and birch from a winter camp.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Club Swing (Rend) | Fire, Water, Wind, Light, Dark | basic | knotwood club | Close | The furbolg runs in and the head of its club swells into a feathered burl knot for the swing. It lands once and sheds splinters and a feather. | walnut brown, paint teal, feather red | new |
| S2 | Paw Shield (Guard) | Water, Wind | Guard | round paw shield | Stand | A great round plank shield painted with a teal paw rolls on its rim across the front of the party and settles upright. The paw glows and a small copy of it hangs before each ally. | plank brown, paint teal, feather red | new |
| S2 | Log Slam | Fire, Dark | Bash | deadfall log | Close | A peeled log stands propped on a forked stick over the target. The furbolg's blow knocks the prop away and the log drops flat across the target and rolls off. | bark brown, moss green, lashing red | new |
| S2 | Clan Sign | Light | Mark | clan signpost | Stand | A white birch pole is planted before the furbolg and a carved plank with a gold claw glyph swings round on it to face the enemy. The glyph flashes and a pale claw mark is stamped under each foe. | birch white, gold, pale sky | new |
| S3 | Totem stomp | Fire, Wind, Light | Storm | idol | Close | The furbolg runs in and stomps. A squat carved bear idol drops onto the middle of the enemy and its shock rolls out. | carved brown, paint teal, ochre | keep kind:31 |
| S3 | Bear Lodge | Water, Dark | Bastion | lodge-pole frame | Stand | Lodge poles rise in a cone over the enemy line and the heavy smoke ring at their top drops down through them onto the foes. Bark slabs peel off the frame, fly back and stand before each ally. | pole brown, bark grey-green, ochre paint | new |

### 32 · Lost Banshee · Hex

**Language.** Tarnished silver, lockets, harp strings, bead veils and cold breath from a ruined manor.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Keepsake (Hex) | Fire, Water, Wind, Light, Dark | basic | silver locket | Stand | A silver locket swings out on its chain from the banshee's hand and springs open. A teal flame darts from it to the target and the locket snaps shut. | silver blue, teal, rose | new |
| S2 | Weeping Harp (Nova) | Water, Light, Dark | Nova | weeping harp | Stand | A tall harp rises among the enemy and its strings are swept once by no hand. A ring of sound rolls out through every foe and the strings ice over and snap. | pale gold, violet, ice blue | new |
| S2 | Echo Theft | Fire, Wind | Drain | ear trumpet | Stand | A brass ear trumpet appears beside the target with its bell turned to it. Round notes are pulled out of the target into the bell and puff from the narrow end toward the banshee. | verdigris, coral, violet | new |
| S3 | Mourning cry | Fire, Dark | Seal | stained glass | Stand | A tall stained glass window rises behind the enemy and glows, then shatters outward over the line. | lead grey, ruby, cobalt | keep kind:32 |
| S3 | Cold Embrace | Water, Wind | Prison | pale clasping hands | Stand | One pair of giant pale hands rises from floor mist on either side of the enemy line. They close around the whole line, the fingers lock, and frost breath leaks between them before they let go. | bone white, mist blue, nail violet | new |
| S3 | Grieving Veil | Light | DrainLife | beaded veil | Stand | A gold hoop hung with strings of marble beads sweeps through the enemy line like a curtain and each string catches a bright tear. The hoop returns to hang over the banshee and the beads rain their light down on her. | marble, gold, pale sky | new |

### 33 · Jungle Silverback · Guard

**Language.** Knuckle and fist, slit log drums, termite earth, vine-bound temple stone and jungle fruit.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Knuckle Smash (Sunder) | Fire, Water, Wind, Light, Dark | basic | stone knuckles | Close | The silverback runs in and blocks of stone close over both fists for a double overhand. A bronze disc on the target cracks in two and the stone falls off in chunks. | stone blue-grey, bronze, earth red | new |
| S2 | Mound Breaker (Dig) | Fire, Water | Dig | termite mound | Stand | The ape pounds the ground and a spired red termite mound erupts in front of it. It beats the top flat with one fist and a ring of red dust rolls out to the enemy. | earth red, leaf green, pale cream | new |
| S2 | Chest Beat | Wind, Light, Dark | Roar | slit log drum | Stand | A hollow slit log on two crossed stakes stands up before the ape. It beats it three times with both fists, the log jumps at each beat and a ring crosses the party. | log brown, vine green, paint orange | new |
| S3 | Drumbeat | Fire, Wind | Break | palm | Close | The silverback runs in and pounds. A tall palm beside the enemy shakes and coconuts drop on every foe, twice. | frond green, husk brown, sand gold | keep kind:33 |
| S3 | Tree Hurler | Water, Light | Meteor | vine-bound temple block | Stand | The ape heaves a carved temple block wrapped in vines out of the ground and throws it in a high arc. It lands among the enemy and stays half buried with its orchids shaken loose. | mossy grey-green, carving orange, orchid purple | new |
| S3 | Troop Guard | Dark | Bastion | obsidian guardian ape | Stand | The hunched back and shoulders of a colossal ape, built of obsidian slabs with wine light in the seams, rise between the party and the enemy. Its two fists come down on the enemy line and the slabs then lean back over the party. | obsidian, wine, fel green | new |

### 34 · Brine Hydra · Mage

**Language.** Brine, halite crystal, anemone, scale and broken spars from a salt sea cave.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Salt Spit (Spark) | Fire, Water, Wind, Light, Dark | basic | salt cube | Stand | The hydra spits one cubic salt crystal in a flat arc. It bursts on the target into smaller cubes that skitter away. | halite pink, teal, deep blue | new |
| S2 | Halite Burst (Nova) | Fire, Water | Nova | halite pillar | Stand | A pillar of stacked salt crystals grows fast out of a brine puddle in the middle of the enemy. It shatters outward and a crust of cubes rimes each foe. | halite pink, teal, white | new |
| S2 | Caustic Spray | Wind, Dark | Strip | caustic anemone | Stand | A large anemone rises from a puddle beside the target and its ring of tentacles folds over the target's guard plate. The plate pits and shrinks to nothing and the anemone draws back down. | magenta, acid yellow-green, teal | new |
| S2 | Brine Spit | Light | Volley | sunlit brine globes | Stand | Three globes of pale water with gold light inside rise from the hydra and circle once. Each bounces down the enemy line and strikes twice before it breaks into marble-white foam. | pale sky, gold, marble | new |
| S3 | Three currents | Water, Wind | Freeze | hydra | Stand | Three serpent necks rise swaying from a pool, rear back and each spits a stream that rimes the enemy. | scale teal, belly cream, rime blue | keep kind:34 |
| S3 | Coil Crush | Fire, Light, Dark | Snare | coil-wrapped mast | Stand | A broken mast stands up among the enemy and a scaled coil winds up around it and around the foes. The coil tightens, the mast cracks and a glint runs from each foe back to the hydra. | scale dark green, mast tan, rope red | new |

### 35 · Treant · Guard

**Language.** Bark, burl, heartwood, ivy, sap and iron hoops grown into old wood.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Bough Smash (Sunder) | Fire, Water, Wind, Light, Dark | basic | burl-knuckled bough | Close | The treant strides in and its arm lengthens into a leafy bough with a burl for a fist. It comes down once, and bark chips and the halves of a plate scatter. | bark brown, leaf green, sap amber | new |
| S2 | Bark Ward (Guard) | Water, Wind | Guard | knothole shield | Stand | One great oval of bark with two knotholes and a split rises before the party and moss creeps over it. A leaf-green glow passes from it to each ally and it sinks back. | bark brown, moss green, lichen orange | new |
| S2 | Ivy Snare (Root Snare) | Fire, Light, Dark | Mark | ivy runners | Stand | Ivy runners race along the ground from the treant and climb each foe's weapon arm. They tug toward the treant, their leaves open, and they dry and drop. | ivy green, stem maroon, berry blue | new |
| S3 | Root wall | Wind, Light | Storm | roots | Stand | Thick roots burst up in a row along the enemy line, arch over it and lash down on each foe. | root brown, earth red, leaf green | keep kind:35 |
| S3 | Ironbark | Fire, Water | Bastion | ironbound bole | Stand | A great oak bole rises among the enemy and iron hoops drop round it one by one. Each hoop bursts bark plates outward into the foes, and the plates fly on to stand before each ally. | oak brown, iron blue, moss green | new |
| S3 | Taproot | Dark | DrainLife | sap-tapping stump | Stand | A black stump breaks up among the enemy and hollow thorn spouts extend from it to each foe. Wine-red sap runs back in beads and drips into the stump's hollow, then one pulse runs under the ground to the treant. | obsidian, wine, fel green | new |

### 36 · Grave Ghoul · Hunter

**Language.** Grave earth, iron railings, spades, slabs, nails and mould from a neglected churchyard.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Grave Talons (Rend) | Fire, Water, Wind, Light, Dark | basic | talons | Close | Three bone talons sweep once through the target and leave three furrows. | bone, grave green, dried red | claim basic:Rend |
| S2 | Railing Shriek (Howl) | Wind, Dark | Howl | iron grave railings | Stand | A row of spear-tipped iron railings rises before the party and the ghoul rakes its claws along them. Each railing rings and the glint on its tip flies onto an ally's weapon. | iron blue, rust orange, mould green | new |
| S2 | Claw Flay | Fire, Water, Light | Rip | gravedigger's spade | Close | The ghoul runs in and its rusted spade grows broad for an edge-on chop. A second spade bursts up from the ground for the next strike and both are left caked in green mould. | rust orange, mould green, ash-wood grey | new |
| S3 | Grave feast | Fire, Dark | Venom | coffin | Close | The ghoul runs in as a rotten coffin thrusts upright out of grave earth. Its lid swings open and a pale miasma pours over every foe. | rotten brown, miasma green, brass | keep kind:36 |
| S3 | Grave Crawl | Water, Wind | Ambush | grave slab | Close | A stone grave slab under the target flips up on its edge and throws the target's guard off. It slams down flat, lifts and slams again, and lies cracked. | slab grey-blue, moss green, earth brown | new |
| S3 | Coffin Nail | Light | Execute | great coffin nail | Close | A giant gold nail stands point-down over the target and a marble sexton's mallet swings up behind it. One blow drives the nail through the floor and pale light bursts from the crack. | gold, marble, pale sky | new |

### 37 · Quillboar Scout · Hunter

**Language.** Quill, thorn vine, stretched hide, bone snout plates and war paint from a briar camp.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Quill Jab (Rend) | Fire, Water, Wind, Light, Dark | basic | long back quill | Close | The scout runs in, pulls one quill from its back and it grows to arm's length for the jab. It is left standing in the target for a moment and then drops. | ivory, quill-tip brown, war-paint blue | new |
| S2 | Hoop Leap (Pounce) | Fire, Wind | Pounce | thorn hoop | Close | A hoop of thorn vine stands up in the lane and the scout leaps through it. The hoop drops over the target on the blow and cinches tight, then springs apart. | thorn green, dry tan, berry red | new |
| S2 | Spine Fan | Water, Dark | Volley | quill crest rack | Stand | A tall crest of ivory quills on a hide-strap frame stands up behind the scout and snaps forward. Half the quills launch onto the enemy, then the frame snaps again and the other half follow. | ivory, hide tan, war-paint blue | new |
| S2 | Snout Rush | Light | Strip | bone snout plate | Close | The scout charges with a marble-white bone plate and a gold ring grown over its snout. It strikes a pale shield disc that forms on the target and the disc splits in two halves. | marble, gold, pale sky | new |
| S3 | Quill ambush | Fire, Water, Light | Frenzy | quill ball | Close | The scout runs in as a bristling ball of quills rolls under the target and fires three bursts of spines. | quill brown, pearl, dust tan | keep kind:37 |
| S3 | Dust Cover | Wind, Dark | Ambush | hide hunting blind | Close | A hunting blind of stretched hide panels unfolds beside the target as the scout runs in behind it. A hooked quill thrusts through a slit and pulls the target's guard away, then two more thrust in turn and the blind folds flat. | hide tan, stake grey-green, war-paint red | new |

### 38 · Highland Wyvern · Hunter

**Language.** Leathery membrane, gold fang, venom spur, highland wind and cold thin air.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Sabre Bite (Fang) | Fire, Water, Wind, Light, Dark | basic | sabre fangs | Close | The wyvern darts in and two long curved gold fangs unsheathe downward beside its bite. They puncture once and fold back, leaving twin holes. | fang gold, gum crimson, scale teal | new |
| S2 | Wing Buffet (Gust) | Fire, Wind | Gust | membrane wing | Stand | One great wing of finger spars and stretched membrane unfolds behind the wyvern, spar by spar. It sweeps once and a wall of grit crosses the enemy. | ochre membrane, spar brown, vein violet | new |
| S2 | Venom Tail | Water, Light, Dark | Plague | venom caltrops | Stand | The wyvern flicks its tail and a spray of hooked purple spurs scatters under the enemy as caltrops. Each one oozes a green pool beneath a foe. | spur purple, venom green, scale ochre | new |
| S3 | Stinger dive | Wind, Light | Storm | stinger | Close | The wyvern dives in as a great segmented tail with a barbed stinger arcs down and rakes across the whole enemy line. | segment purple, barb amber, venom green | keep kind:38 |
| S3 | Skybreaker | Fire, Water | Execute | diving shock cone | Close | A ring of cloud forms high over the target and the wyvern dives through it inside a hard-edged cone of pressed air. The cone's point punches a crater and its rings ride outward across the floor. | pale sky, ochre, crimson | new |
| S3 | Blood Sting | Dark | DrainLife | obsidian heart | Stand | A faceted obsidian heart rises behind the wyvern and beats. On each beat a fel-green barb on a cord strikes a foe, wine light runs back along the cords, and the full heart bursts over the wyvern. | obsidian, wine, fel green | new |

### 39 · Harvest Reaper · Hunter

**Language.** Rusted plate, cogs, pistons, flywheels, saws and chaff from a runaway farm machine.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Scythe Sweep (Rend) | Fire, Water, Wind, Light, Dark | basic | folding scythe | Close | The reaper rolls in and a long scythe unfolds from its arm on two hinges. It sweeps once through the target and folds away in a puff of chaff. | rust orange, steel blue, wheat gold | new |
| S2 | Cog Leap (Pounce) | Water, Light | Pounce | toothed cog | Close | A big toothed cog spins up on edge beside the reaper and leaps in an arc as the reaper strikes. It lands flat on the target, pins it for a moment and rolls off throwing sparks. | rust orange, patina teal, brass | new |
| S2 | Piston Punch | Fire, Wind | Bash | steam piston fist | Close | The reaper's forearm becomes a steam cylinder and a ram rod with a blocky fist shoots out of it into the target. Steam puffs from both valves and the rod draws back. | steel blue, brass, valve red | new |
| S2 | Cutting Hook | Dark | Rip | hooked flywheel | Close | A black flywheel with two curved hooks spins on the reaper's wrist. The first hook catches and drags, the wheel reverses and the second rakes back, and fel-green oil drips from both. | obsidian, wine, fel green | new |
| S3 | Reaping blades | Fire, Light, Dark | Frenzy | thresher | Close | The reaper runs in as a harvesting machine with a spinning reel rolls through the target three times, throwing chaff. | rust orange, wheat gold, steel blue | keep kind:39 |
| S3 | Thresh | Water, Wind | Execute | rising buzz saw | Close | A slotted saw bench breaks up through the floor under the target. A great circular blade spins up through the slot, throws sparks and chaff, and splits the floor before it drops back. | steel blue, guard yellow, spark red | new |

### 40 · Clockwork Walker · Guard

**Language.** Riveted brass, pistons, cogs, steam valves, blue enamel plates and red warning paint: a workshop machine that fights with its own parts.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Piston Punch (Sunder) | Fire, Water, Wind, Light, Dark | basic | piston ram | Close | A brass cylinder snaps out along the walker's arm on the blow, its rod drives into the target and recoils with a puff of steam. A round dent ring is left on the floor. | brass, cobalt enamel, signal red | new |
| S2 | Bore (Dig) | Fire, Light | Dig | auger drill | Stand | A bronze auger on a tripod drops in front of the walker, spins up and bores into the flagstones, throwing a tail of grit at the enemy. Its whine sends a ring under every foe and the auger sinks out of sight down its own hole. | bronze, oil teal, spark orange | new |
| S2 | Gear Jam | Water, Wind | Bash | bench vice | Close | As the blow lands a steel vice rises around the target with a turning cog held in its jaws. The screw handle spins, the jaws clamp and the cog stops dead in a spray of broken teeth. | gunmetal blue, brass, screw-handle red | new |
| S2 | Rocket Salvo | Dark | Volley | rocket rack | Stand | A hinged rack of six obsidian rockets unfolds beside the walker and tilts up. It fires one rippling volley and then a second, and each rocket corkscrews down on a foe and leaves a tarry scorch. | obsidian casings, wine-red fins, fel green exhaust | new |
| S3 | Siege pattern | Fire, Water, Dark | Break | cannon | Stand | A bronze field cannon on a wheeled carriage rises beside the walker and fires across the enemy line, twice. | as built | keep kind:40 |
| S3 | Overload | Wind, Light | Meteor | boiler engine | Stand | A riveted boiler on a flywheel rolls out among the enemy with its gauge needle swinging into the red and its safety valve chattering. It bursts its plates outward in one blast and leaves the cracked firebox smoking in a scorched ring. | brass, verdigris green, furnace orange | new |

### 41 · Granite Watcher · Guard

**Language.** Dressed grey granite blocks, rune grooves lit from inside, iron clamps and chains, moss in the joints: a vault door that walks.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Ashlar Punch (Sunder) | Fire, Water, Wind, Light, Dark | basic | ashlar block | Close | A squared stone block shoots out of the watcher's forearm like a drawer on the blow, stamps a square dent into the target's guard and slides home. | granite grey, rune blue, rust iron | new |
| S2 | Planted Pillar (Dig) | Water, Wind | Dig | boundary pillar | Stand | A square rune pillar drops point-first into the floor before the watcher and sinks to its waist. Its four faces light in turn and a pulse runs out along the floor seams to every foe. | granite grey, cyan runes, moss green | new |
| S2 | Stone Glare | Fire, Light, Dark | Mark | lidded watch-stone | Stand | A granite boulder with a single stone eyelid rises from the floor beside the watcher. The lid grinds open on a glowing core that sweeps the enemy line and burns a brand ring under each foe, then grinds shut. | slate blue, amber, moss green | new |
| S3 | Rampart | Fire, Water | Freeze | henge | Stand | A ring of standing stones rises around the enemy and their runes light one by one. A cold flash joins them and frost climbs each foe. | as built | keep kind:41 |
| S3 | High Wall | Wind, Light | Bastion | keep | Stand | A ring wall and four towers rise around the enemy and a portcullis drops inside. A ward plate lands on each ally as the walls sink. | limestone cream, slate blue, rust iron | claim rule:Bastion |
| S3 | Stone Coffin | Dark | Prison | chained sarcophagus | Stand | An obsidian sarcophagus breaks up through the floor behind each foe. Its lid swings round on a pivot and shuts the foe inside, and two chains whip across and lock. Fel green light shows through the seams until the boxes sink. | obsidian stone, wine lacquer bands, fel green seam light | new |

### 42 · Cliff Giant · Guard

**Language.** Red sandstone in layers, boulders, scree, pine trunks and rope lashings: whatever a giant can pull off a mountainside.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Maul Drop (Sunder) | Fire, Water, Wind, Light, Dark | basic | boulder maul | Close | A boulder lashed to a pine trunk swings over on its haft with the giant's blow and cracks down on the target. The lashing snaps and the head rolls off. | rust red stone, pine green, straw rope | new |
| S2 | Sheltering Hand (Guard) | Fire, Wind | Guard | cupped stone hand | Stand | A great hand of stacked stones rises palm-up behind the party with an ember glowing in its palm. The fingers curl over on their knuckles to shelter it and a warm sheen settles on each ally. | slate blue, ember orange, lichen green | new |
| S2 | Boulder Fist | Water, Dark | Bash | boulder fist | Close | A fist of five boulders knuckled together drops from above onto the target as the blow lands. It grinds a quarter turn, holds the target under it and lifts away, leaving a knuckle print in the floor. | rust red, river blue-grey, moss green | new |
| S2 | Mountain Call | Light | Roar | marble alphorn | Stand | A long horn of white marble banded with gold lowers its bell to the ground beside the giant. It sounds three times and each note rolls a ring of pale sky light across the party and lifts the dust. | white marble, gold bands, pale sky rings | new |
| S3 | Rockslide | Wind, Light, Dark | Storm | cliff | Stand | A slab of layered red cliff rises behind the enemy, leans and falls forward onto the line. | as built | keep kind:42 |
| S3 | Cliff Fall | Fire, Water | Meteor | capstone hoodoo | Stand | A tall rock spire with a wide capstone balanced on its neck breaks up through the floor in the middle of the enemy. The neck cracks through and the capstone drops straight down, and the broken stump stays standing in the rubble. | rust red, bone white strata, shadow violet | new |

### 43 · Cloud Serpent · Mage

**Language.** Coils of cloud, pearl scales, long gold whiskers, kite strings and bright wire: a sky creature made of weather.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Whisker Arc (Spark) | Fire, Water, Wind, Light, Dark | basic | whisker pair | Stand | Two long gold whiskers whip forward from beside the serpent's head, their tips touch and a small arc jumps from them to the target. | pearl white, gold, storm blue | new |
| S2 | Tail Wind (Gust) | Wind, Light, Dark | Gust | cloud roll | Stand | A rolled bank of cloud unrolls along the enemy line like a carpet, then curls back on itself and drags a mote from each foe with it as it goes. | cyan, pearl white, dusk rose | new |
| S2 | Arc Spines | Fire, Water | Volley | forked cloudlet | Stand | A small Y-shaped cloud forms above the caster with a rank of lightning arrows nocked along each prong. The left prong looses its rank onto every foe, then the right prong looses the second. | storm blue, arrow gold, rose-grey cloud | new |
| S3 | Forked current | Fire, Wind | Storm | lightning rods | Stand | Tall copper lightning rods spring up among the enemy and a charge climbs each. A jagged current forks between them through every foe. | as built | keep kind:43 |
| S3 | Cloud Coil | Water, Dark | Prison | serpent coil | Stand | A long scaled body rises out of a mist pool, loops once round the whole enemy line and pulls its knot tight with a jolt. The coils hold, then loosen into vapour and sink back into the pool. | pearl scales, jade belly, storm violet | new |
| S3 | Storm Net | Light | Snare | kite net | Stand | Four white kites climb on strings from the corners of the enemy line carrying a net of gold wire between them. The kites dive, the net drops over the line and every knot sparks pale sky light as the wires draw tight. | marble white kites, gold wire, pale sky sparks | new |

### 44 · Reef Turtle · Guard

**Language.** Horn shell plates, barnacles, tide pools, drift timber, kelp and sea foam: the shore the turtle carries on its back.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Beak Snap (Rend) | Fire, Water, Wind, Light, Dark | basic | horn beak | Close | A hooked horn beak hinges wide beside the turtle's head and snaps shut on the target with a burst of spray. | horn yellow, kelp green, coral pink | new |
| S2 | Barnacle Bucklers (Guard) | Water, Light | Guard | shell scutes | Stand | One barnacled shell plate the size of a buckler rises from a tide pool in front of each ally, turns to face the enemy and locks upright. The pools drain as the plates sink. | horn green, barnacle cream, tide blue | new |
| S2 | Shell Guard | Fire, Dark | Shield | carapace | Stand | Horn plates rise around the party and fold into a tortoise-shell dome. | horn green, amber seams, sea blue | claim rule:Shield |
| S2 | Reef Rush | Wind | Bash | drift log | Close | The turtle slides in on a jade swell with a pale drift log riding beside it. The log rams end-on into the target as the blow lands, rolls over it and pins it, and is carried off on the backwash. | straw-pale timber, jade swell, leaf green weed | new |
| S3 | Safe harbor | Fire, Water, Wind | Freeze | anchor | Stand | A huge iron anchor on a length of chain drops onto the middle of the enemy and a ring of seawater bursts out and stiffens. | as built | keep kind:44 |
| S3 | Sea Fortress | Light, Dark | Bastion | shell lighthouse | Stand | A great turtle shell heaves up through the floor among the enemy with a stone lighthouse standing on its back. The lamp room turns and its beam sweeps across the party as a guarding sheen, then the shell sinks. | horn green shell, whitewash and red bands, lamp gold | new |

### 45 · Forest Grell · Hex

**Language.** Thorn vines, puffballs, burrs, bark and sticky sap: forest-floor mischief picked up and thrown.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Burr Curse (Hex) | Fire, Water, Wind, Light, Dark | basic | sticky burr | Stand | The grell flicks a spiked burr the size of a fist. It sticks to the target, its hooks twitch once and it pops into green dust. | leaf green, burr ochre, thistle magenta | new |
| S2 | Leaf Hammock (Web) | Wind, Dark | Web | leaf hammock | Stand | Two saplings spring up either side of each foe with a hammock of woven leaves and thorn cord slung between them. Each hammock scoops its foe up, swings once and lowers it. | leaf green, bark brown, violet bloom | new |
| S2 | Spore Pouch | Fire, Water, Light | Plague | giant puffball | Stand | A giant puffball swells up out of the leaf litter among the enemy and wrinkles. It splits at the crown and coughs a spore cloud that settles on every foe, and the empty skin sags flat. | cream skin, olive spores, rust red gills | new |
| S3 | Tangle trap | Water, Dark | Seal | trap | Stand | An iron jaw trap wrapped in vines lies open under each foe. All snap shut at once and the vines whip up. | as built | keep kind:45 |
| S3 | Vine Trap | Fire, Wind | Snare | thorn spring | Stand | A thorned vine uncoils out of the ground in a flat spiral under the whole enemy line. It winds itself inward like a watch spring, dragging at every foe's feet, and leaves a spiral scar. | vine green, thorn crimson, bark umber | new |
| S3 | Sap Feast | Light | DrainLife | golden sundew | Stand | A tall golden sundew unfurls beside the caster, its tendril tips beaded with dew. Each tendril bends on its joint to touch a foe and draws a red drop up the stem into a marble-white bud, which blooms and showers light on the caster. | gold stem, marble white bud, pale sky dew | new |

### 46 · Stone Gargoyle · Hunter

**Language.** Weathered gothic masonry, waterspouts, slate roofs, iron chains and tolling metal: the top of an old cathedral at night.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Stone Bite (Fang) | Fire, Water, Wind, Light, Dark | basic | spout head | Close | A carved stone waterspout lunges out beside the gargoyle on a short stone neck and its hinged lower jaw bites the target. Grit falls as it draws back. | lichen grey-green, slate violet, rust stain orange | new |
| S2 | Organ Shriek (Howl) | Fire, Wind | Howl | stone pipe organ | Stand | A rank of seven stone organ pipes rises behind the party. The shutters at their mouths flap open one after another and each note throws a sharp glint onto an ally. | weathered grey, verdigris, moon violet | new |
| S2 | Stone Talon | Water | Rip | drowned claws | Close | A pair of barnacled stone claws breaks out of a rain pool under the target. One rakes up its left side and then the other up its right, and the grooves they leave weep kelp green. | pearl-grey stone, kelp green, deep pool blue | new |
| S2 | Night Toll | Light, Dark | Drain | bell clapper | Stand | A great iron clapper swings down on its chain from above like a pendulum, passes through the target and swings back to the gargoyle trailing the target's light behind it. One dull ring spreads where it struck. | iron blue-black, rust orange, wisp violet | new |
| S3 | Midnight swoop | Fire, Water, Dark | Frenzy | pinnacles | Close | The gargoyle swoops in as three gothic stone pinnacles drop point-first around the target, one with each blow. | as built | keep kind:46 |
| S3 | Rooftop Dive | Wind, Light | Ambush | slate gable | Close | A steep slate roof with a chimney rises behind the target. Its slates slide off in a sheet and shear the target's wards away, the gargoyle drops from the ridge and strikes twice, and the chimney pot topples onto the target last. | slate blue, brick red, moss green | new |

### 47 · Glade Keeper · Healer

**Language.** Antler, birch, moss, golden leaves, winged seeds and dew: a quiet clearing that mends what stands in it.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Antler Flick (Spark) | Fire, Water, Wind, Light, Dark | basic | antler sprig | Stand | A small branch of antler grows forward from the keeper's staff, buds at its tip and flicks a firefly-green seed spark to the target. | antler cream, moss green, berry red | new |
| S2 | Leaf Clasp (Mend) | Fire, Light, Dark | Mend | cupped leaves | Stand | Two broad golden leaves sprout from the moss either side of each ally and fold together around it like cupped hands. They open again and leave a bead of light on the ally as they wither. | leaf gold, moss green, dew blue | new |
| S2 | Forest Wind | Water, Wind | Pulse | maple keys | Stand | A cluster of giant winged seeds drops from above the party. Each one spins down on its single wing to an ally and bursts into dew on landing, and a breeze ring runs out through the grass. | seed tan, wing green, dew blue | new |
| S3 | Emerald dream | Water, Light | Revive | stag | Stand | A great spirit stag rises from mist beside the party and lowers its antlers. Lights drift from them onto each ally. | as built | keep kind:47 |
| S3 | Ancient Grove | Fire, Wind | Renew | tree | Stand | Three saplings twine into a blossoming canopy that sheds petals and dew on the party. | bark brown, leaf green, blossom pink | claim rule:Renew |
| S3 | Dream Ward | Dark | Haven | night moth | Stand | A giant moth of dark glass settles out of the air above the party, its wings veined fel green. It folds its four wings down around them on their hinges as a shield, holds, then lifts away and the dust it sheds mends each ally. | obsidian glass wings, wine eyespots, fel green veins | new |

### 48 · Hive Wasp · Hunter

**Language.** Grey paper comb, hexagonal cells, black and yellow banded chitin, wax and needle points: a nest that comes apart into weapons.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Mandible Nip (Fang) | Fire, Water, Wind, Light, Dark | basic | saw mandibles | Close | Two serrated yellow mandibles open sideways around the target and scissor shut on the blow. | wasp yellow, black, wing blue | new |
| S2 | Dive Sting (Pounce) | Water, Wind | Pounce | banded javelin | Close | As the wasp thrusts, a black and yellow banded javelin drops from above beside it and pins the target to a hexagonal plate of comb that has risen under its feet. The shaft quivers, the plate crumbles and the javelin tips over. | banded yellow and black, paper grey, venom green | new |
| S2 | Toxic Jab | Fire, Light | Plague | needle sac | Stand | A swollen amber venom sac lowers on a paper stalk over the enemy line with a row of hollow needles along its underside. It contracts once and a drop leaves each needle onto the foe below it. | amber, paper grey, acid green | new |
| S2 | Drone Dart | Dark | Volley | drone trio | Stand | Three drone wasps of obsidian hatch from three cells in a plate of black comb beside the caster. They fly a pass along the enemy line stabbing each foe, wheel together and fly the second pass back. | obsidian bodies, wine-red wings, fel green trails | new |
| S3 | Hive frenzy | Fire, Wind, Dark | Storm | hive | Stand | A paper wasp nest hangs from a branch over the enemy and hums. It splits and a swarm boils down over every foe. | as built | keep kind:48 |
| S3 | Queen Sting | Water, Light | Execute | queen wasp | Close | The wasp runs in as a giant golden queen forms above the target with her wings spread. She folds them and drops abdomen-first onto the target, drives in, then pulls free and climbs away. | queen gold, black bands, wing violet | new |

### 49 · Hive Sentinel · Guard

**Language.** Black and emerald chitin plate, amber resin, hexagonal wall cells and ribbed sounding boards: the armoured gate of the hive.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Hook Claw (Rend) | Fire, Water, Wind, Light, Dark | basic | hooked foreleg | Close | A black foreleg of three joints unfolds past the sentinel's arm, hooks over the target's guard and rips down. | black chitin, emerald sheen, amber joints | new |
| S2 | Wing Case (Guard) | Fire, Water | Guard | wing cases | Stand | Two long emerald wing cases stand up behind the party like a pair of doors. They swing closed in front of the allies, hold and open again, leaving a green sheen on each. | emerald, black edging, amber hinge | new |
| S2 | Hive Alarm | Wind, Light, Dark | Mark | rasp board | Stand | The sentinel plants a ribbed chitin sounding board and a jointed scraper arm rasps down it three times. Each rasp sends a ripple over the enemy and a mark settles under every foe. | orange board, black scraper, sound-ring blue | new |
| S3 | Chitin vault | Fire, Light | Break | beetle | Close | The sentinel runs in as a giant horned scarab beetle rams through the enemy line and hooks its horn up. | as built | keep kind:49 |
| S3 | Shell Vault | Water, Wind | Bastion | comb wall | Stand | Hexagonal amber cells stack up one by one into a curved wall behind the enemy. The wall tips forward and collapses onto the line, and one loose cell flies to each ally and caps it as a plate. | amber, wax cream, shadow violet | new |
| S3 | Sun Stone | Dark | Meteor | eclipse orb | Stand | A black resin orb with a thin wine-red corona rises behind the enemy like a dead sun and hangs over a warning ring. It rolls down through the line, cracks open on fel green light and lies split in its furrow. | obsidian resin, wine corona, fel green core | new |

### 50 · Sand Scarab · Guard

**Language.** Gold and lapis shell, sandstone blocks, blown sand and clear amber: a desert jewel that digs.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Shell Charge (Sunder) | Fire, Water, Wind, Light, Dark | basic | shovel plate | Close | The scarab ducks and a gold shovel-shaped head plate slides forward over its brow, slams the target's guard upward and slides back. | scarab gold, lapis blue, sandstone rose | new |
| S2 | Sunroller (Dig) | Wind, Dark | Dig | sand ball | Stand | A ball of packed sand banded with gold rises from a dimple in the floor before the scarab. It rolls along the front of the enemy line, a lapis glint on it catching each foe in turn, and rolls home, where it cracks and spills. | sand ochre, lapis blue, dust rose | new |
| S2 | Horn Ram | Fire, Water | Bash | forked ram horn | Close | A forked lapis horn grows from the scarab's head as it charges and scoops under the target. A sandstone block rises behind the target, the horn drives it against the block and the block cracks across. | lapis blue, scarab gold, sandstone rose | new |
| S2 | Sand Blast | Light | Strip | spinning top | Stand | A marble spinning top wound with gold cord whirls in beside the target and flings a ring of golden sand from its rim. The sand scours the target's wards and plates off piece by piece, and the top wobbles and falls on its side. | white marble, gold cord and sand, pale sky glints | new |
| S3 | Burrow | Fire, Wind, Light | Storm | sand pit | Stand | A funnel of sliding sand opens under the enemy. Mandibles snap up from its centre and sand geysers under each foe. | as built | keep kind:50 |
| S3 | Amber Tomb | Water, Dark | Prison | amber casing | Stand | Clear amber wells up out of the sand around each foe, climbs to its shoulders and sets hard with a crack, bubbles caught inside. The casings craze and fall away in slabs. | amber, lapis shadow, sand rose | new |

### 51 · Swarm Gladiator · Hunter

**Language.** Arena sand, bronze fittings, blades of clear glass and folding chitin limbs: a fighter who performs.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Clasp Blade (Fang) | Fire, Water, Wind, Light, Dark | basic | clasp blade | Close | A curved chitin blade flips out from the gladiator's wrist on a hinge like a clasp knife as it strikes, and folds back. | chitin bronze, edge teal, arena red | new |
| S2 | Arena Trophy (Rally) | Fire, Wind | Rally | arena trophy | Stand | A bronze post hung with a round shield and two crossed spears is driven into the sand beside the party. The shield is struck and rings, and a red chevron lands on each ally. | bronze, crest red, patina green | new |
| S2 | Split Edge | Water, Light, Dark | Rip | glass sickles | Close | Two jagged glass sickles spin in from either side of the target. The first bites as the gladiator strikes, the second crosses it on the second blow, and both stick quivering in the sand behind. | glass teal, bronze grips, blood red ribbons | new |
| S3 | Glass crescent | Water, Wind | Frenzy | mantis arms | Close | The gladiator runs in as two giant mantis forelegs unfold above the target and scissor shut on it three times. | as built | keep kind:51 |
| S3 | Final Cut | Fire, Dark | Execute | glass saber | Close | A saber of clear glass three times the gladiator's height grows from its grip as it leaps. One downward cut lands, and the blade shatters on the floor into shards that stand upright in the sand. | clear glass teal, bronze hilt, arena red | new |
| S3 | Mirage Raid | Light | Ambush | mirage cut-outs | Close | Three flat gold silhouettes of the gladiator stand up out of the sand around the target on hinges. The first tears the target's wards off, the other two swing their blades in turn, and all three fold flat. | gold silhouettes, marble dust, pale sky heat haze | new |

### 52 · Hive Oracle · Hex

**Language.** Violet chitin, faceted lenses, jointed antennae, wax and drifting pollen: a seer that looks with borrowed parts.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Lens Curse (Hex) | Fire, Water, Wind, Light, Dark | basic | faceted lens | Stand | A violet lens cut in hexagonal facets swings out on a stalk before the oracle, gathers a point of light and flashes it onto the target. | violet, lens gold, stalk green | new |
| S2 | Pollen Pall (Blight) | Fire, Dark | Blight | pollen sacs | Stand | Three wax pollen sacs swing in on silk threads above the enemy. Each splits along its seam and dusts pollen over the foes below, where it sets as a crust. | pollen green, wax cream, violet thread | new |
| S2 | Mind Tap | Water, Wind | Drain | antenna pair | Stand | Two long jointed antennae unfold from beside the oracle and arch over to touch the target's head. A spiral of light runs back along them to the oracle and they fold away. | violet chitin, spiral gold, tip cyan | new |
| S2 | False Vision | Light | Strip | gold glass pane | Stand | A tall hexagonal pane of gold glass in a marble frame rises before the target and shows a pale copy of it. The pane shatters and the target's wards break off with the shards. | gold glass, marble frame, pale sky reflection | new |
| S3 | Hundred eyes | Wind, Light, Dark | Seal | eyes | Stand | A cluster of eyes on stalks sprouts around the enemy and all turn to stare. Every lid snaps wide. | as built | keep kind:52 |
| S3 | Deep Trance | Fire, Water | Prison | trance wheel | Stand | A tall wheel painted with a spiral rises on a chitin stand before the enemy and begins to turn. As it speeds up a ring draws in around each foe and locks, and the wheel slows and sinks. | violet, spiral cream, stand amber | new |

### 53 · Winged Battleguard · Guard

**Language.** Gold chitin armour, amber edges, veined wing membrane and court heraldry: the queen's parade guard.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Lance Break (Sunder) | Fire, Water, Wind, Light, Dark | basic | segmented lance | Close | A lance of gold chitin segments locks out straight along the battleguard's thrust, cracks the target's guard at its tip and collapses back into its segments. | chitin gold, amber, royal blue pennon | new |
| S2 | Herald Call (Rally) | Fire, Light | Rally | herald trumpets | Stand | Two long gold trumpets hung with wing-membrane pennons rise crossed above the party. They swing apart, sound together and a chevron lands on each ally. | gold, royal blue, membrane rose | new |
| S2 | Wing Slam | Water, Wind, Dark | Bash | forewing paddle | Close | As the blow lands a great hard forewing sweeps over flat like a paddle and slaps the target into the floor. The flagstone under it shatters into a rosette and the wing lifts away. | chitin gold, vein amber, shadow blue | new |
| S3 | Amber blades | Fire, Wind | Break | amber drop | Close | The battleguard runs in as a huge teardrop of amber falls on the enemy, hardens into spikes around every foe and shatters. | as built | keep kind:53 |
| S3 | Hive Shield | Water, Light | Bastion | lamellar curtain | Stand | A curtain of overlapping gold slats, each tipped with a small wing, drops from above onto the enemy line. It rolls itself up, crosses to the party and unrolls in front of them as a guard. | slat gold, lacing crimson, wing-tip blue | new |
| S3 | Queen Blade | Dark | Execute | jeweled estoc | Close | A black ceremonial blade hangs point-down above the target inside a ring of wine-red jewels. Fel green lightning jumps from jewel to jewel round the ring, and the blade drops straight through the target like a plumb line and stands in the floor. | obsidian blade, wine jewels, fel green lightning | new |

### 54 · Dune Scorpid · Hex

**Language.** Black chitin, shed husks, clay jars, woven straw and running sand: a desert camp seen from underneath.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Husk Curse (Hex) | Fire, Water, Wind, Light, Dark | basic | hollow molt | Stand | The scorpid flicks its own shed husk at the target. The empty shell lands on it, clutches with all its legs and crumbles into green dust. | husk straw, venom green, shadow violet | new |
| S2 | Dust Shroud (Blight) | Fire, Dark | Blight | buried jar | Stand | A cracked clay jar buried to its neck tilts up out of the sand among the enemy. Its lid rattles off and it belches a low dark cloud that settles on each foe. | clay red, soot violet, sand ochre | new |
| S2 | Pincer Twist | Water, Light | Rip | plaited straw rope | Close | A thick rope of plaited straw whips up out of the sand and takes two turns round the target. It cinches on the scorpid's blow for the first hit and again as the scorpid pulls back for the second, then frays apart. | straw gold, chitin violet, venom green | new |
| S2 | Sand Sink | Wind | Drain | winnowing basket | Stand | A woven straw winnowing basket whirls in under the target and tosses it once. Fine jade dust sifts through the weave and blows on the wind back to the scorpid, and the basket settles empty. | straw gold weave, jade dust, leaf green binding | new |
| S3 | Scorpion venom | Fire, Water, Wind | Venom | scorpion | Stand | A great scorpion rises from sand before the caster, draws its tail back and flicks a venom drop onto each foe. | as built | keep kind:54 |
| S3 | Dune Trap | Light, Dark | Snare | trapdoor lid | Stand | A round lid of sand-crusted silk flips open on its hinge under the enemy line. Two long forelimbs reach up, hook the line and drag every foe down to the knees, and the lid drops shut over the hole. | sand ochre, limb black-violet, silk green-white | new |

### 55 · Plains Kodo · Guard

**Language.** Thick grey hide, harness leather, timber yokes, barding plates and prairie dust: a caravan beast and its tack.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Yoke Swing (Sunder) | Fire, Water, Wind, Light, Dark | basic | yoke beam | Close | The kodo's timber yoke beam swings round on its harness straps with the blow and breaks across the target. The two halves drop. | timber tan, harness oxblood, hide blue-grey | new |
| S2 | Stomp (Dig) | Water, Wind | Dig | pillar foot | Stand | A grey pillar of a foot with three broad nails comes down from above in front of the kodo and flattens the grass in a ring. The tremor ring runs out under the enemy as the foot lifts. | hide blue-grey, grass green, dust ochre | new |
| S2 | Herd Call | Fire, Light, Dark | Roar | bullroarer | Stand | A carved wooden slat on a long cord whirls in a wide circle above the party. It makes three turns and each humming ring it throws washes down over the allies. | wood red-brown, cord cream, paint turquoise | new |
| S3 | Prairie thunder | Wind, Light | Storm | bull | Stand | A burning bull runs the ground from the caster to the enemy and two horns gore up through the floor under them. | as built | keep kind:55 |
| S3 | Stampede Wall | Fire, Water | Bastion | barding rank | Stand | Four sets of plated beast armour on timber frames slide in shoulder to shoulder and ram the enemy line together. The plates unhook from the frames and one flies to each ally. | iron grey-blue, leather oxblood, brass studs | new |
| S3 | Quake Horn | Dark | Meteor | stone kodo head | Stand | A giant horned head of black stone falls nose-first from above into the middle of the enemy and buries its horn to the brow. The floor buckles outward in wine-red rings and the head stays half sunk with fel green light in the cracks. | obsidian stone, wine-red rings, fel green cracks | new |

### 56 · Thunder Lizard · Mage

**Language.** Bony frill, back plates, a clubbed tail, storm-blue scales and glass left where lightning struck: a reptile that carries a charge.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Static Snap (Spark) | Fire, Water, Wind, Light, Dark | basic | horn spark gap | Stand | Two short horns rise either side of the lizard's head and lean together. An arc snaps across the gap between their tips and jumps on to the target. | horn cream, storm blue, arc yellow | new |
| S2 | Frill Gale (Gust) | Fire, Wind | Gust | ribbed frill | Stand | A ribbed frill fans open on its spines beside the caster like an umbrella and snaps shut. The puff of wind rolls over the enemy and drags a mote back from each foe. | frill orange, rib cream, membrane teal | new |
| S2 | Volt Spines | Water, Dark | Volley | dorsal plates | Stand | A ridge of tall bony back plates rises from the floor beside the caster. Each plate charges from base to tip and throws a spark to a foe, the plates dim, charge again and throw the second. | plate rust, storm blue, spark yellow | new |
| S2 | Thunder Tail | Light | Bash | banded tail club | Close | The lizard turns and its tail, grown to a great club of white bone ringed with gold bands, comes down on the target. A pillar of pale sky lightning stands on the spot for a moment and leaves a ring of glass. | marble white bone, gold bands, pale sky lightning | new |
| S3 | Walking storm | Wind, Light, Dark | Storm | weathervane | Stand | A tall iron weathervane rises beside the caster and spins faster as a charge builds, then throws a bolt to each foe. | as built | keep kind:56 |
| S3 | Static Field | Fire, Water | Prison | storm globe | Stand | A glass globe on a brass foot rises among the enemy with filaments crawling inside it. The filaments leap out through the glass to every foe and hold them like leashes, then the globe dims and sinks. | glass blue, brass, filament magenta | new |

### 57 · Spineback · Guard

**Language.** Red-brown plated hide, ivory spikes, long black quills and cracked riverbed clay: armour that grows.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Tail Lash (Sunder) | Fire, Water, Wind, Light, Dark | basic | thagomizer | Close | The spineback turns and the four ivory spikes at its tail tip sweep sideways through the target's guard. | hide red-brown, ivory, clay blue-grey | new |
| S2 | Furrow (Dig) | Water, Wind | Dig | bone ploughshare | Stand | A curved bone ploughshare drops in front of the spineback and drives a furrow straight to the enemy line, heaping a ridge of clay on each side. The ridges slump under the foes' feet. | ivory, clay red, furrow-shadow teal | new |
| S2 | Spine Shot | Fire, Light, Dark | Volley | quill crest | Stand | A crest of long black quills stands up in two ranks along a low ridge beside the caster. The front rank whips forward and flies onto the foes, then the back rank follows. | quill black-violet, base ivory, tip crimson | new |
| S3 | Spinal ridge | Fire, Water | Break | spines | Close | The spineback runs in as a ridge of jagged dorsal spines erupts through the floor along the whole enemy line, then a second row. | as built | keep kind:57 |
| S3 | Shard Rain | Wind, Light | Meteor | red scute | Stand | One great red back plate is flung spinning high over the enemy. At the top of its arc it breaks into a dozen shards that rain point-down inside a warning ring and stand there in the floor. | plate crimson, core ivory, dust teal | new |
| S3 | Thorn Wall | Dark | Bastion | spiked mantlet | Stand | An obsidian shield as wide as the enemy line, studded with wine-dark spikes, rises from the ground before the caster. It tips forward flat onto the enemy like a drawbridge, lifts and comes to stand guard before the party with fel green in its seams. | obsidian plate, wine-dark spikes, fel green seams | new |

### 58 · Alchemist Slime · Hex

**Language.** Laboratory glass, corks, brass stands, rubber bulbs, porcelain and wobbling jelly: an experiment that got out.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Vial Toss (Hex) | Fire, Water, Wind, Light, Dark | basic | corked vial | Stand | A corked vial spins end over end to the target and breaks. A small glob crawls up the target, swells and pops. | ooze green, cork tan, label magenta | new |
| S2 | Fume Puff (Blight) | Wind, Dark | Blight | bulb atomizer | Stand | A cut-glass bottle with a rubber squeeze bulb on a hose rises on a brass stand among the enemy. The bulb squeezes twice and each squeeze sprays a fume over the foes around it. | fume purple, brass, bulb red | new |
| S2 | Dissolve | Fire, Water | Strip | porcelain bath | Stand | A porcelain tub rises under the target and acid wells up to its knees. The target's plates and wards slough off as soft shapes and sink, and the tub drains and drops away. | porcelain white, acid green, drain-pipe copper | new |
| S2 | Ooze Tap | Light | Drain | glass siphon coil | Stand | A coil of clear glass tubing on a marble stand uncoils one end to the target. A pale sky bead is drawn out of it and runs back through every loop of the coil into a gold funnel at the caster. | clear glass and marble, gold funnel, pale sky bead | new |
| S3 | Vitriol | Fire, Light, Dark | Venom | flask | Stand | A giant retort on a ring stand rises beside the caster and boils. It tips and a sheet of glowing acid runs across the enemy. | as built | keep kind:58 |
| S3 | Assimilate | Water, Wind | DrainLife | jelly mould | Stand | A great ridged dome of clear jelly wobbles across the enemy line, swallowing each foe to the neck and leaving it behind, with red motes hanging inside it. It slides back to the caster, slumps over it and the motes sink in. | jelly green, mote red, rim violet | new |

### 59 · Hive Grub · Hex

**Language.** Pale segmented larva, wax, wet silk, chewed leaves and rotting windfall: the nursery floor of the hive.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Wax Spit (Hex) | Fire, Water, Wind, Light, Dark | basic | wax pellet | Stand | The grub rears and spits a wax pellet. It sticks on the target and melts down it in green drips. | wax cream, bile green, grub pink | new |
| S2 | Rot Fruit (Blight) | Fire, Water | Blight | wormy windfall | Stand | A big rotten windfall fruit bored full of grub holes rolls in among the enemy and caves in on itself. A bile mist puffs from every hole onto the foes around it. | rot purple-brown, bile green, stalk ochre | new |
| S2 | Feed | Wind, Light, Dark | Drain | bitten leaf | Stand | A broad leaf unrolls beneath the target. A bite-shaped scallop vanishes from its edge three times, and with each bite a mote runs back to the grub. Only the leaf's ribs are left. | leaf green, rib cream, mote amber | new |
| S3 | Hatch | Water, Wind | Venom | brood eggs | Stand | A clutch of amber eggs pushes up among the enemy and pulses. They burst and grubs spatter venom on each foe. | as built | keep kind:59 |
| S3 | Sticky Silk | Fire, Light | Snare | silk maypole | Stand | A wax-white pole crowned with a wheel of wet silk ribbons rises among the enemy. The ribbons fly out and stick to each foe, the crown turns and winds them in toward the pole, and it stops wound tight. | silk white-gold, wax red, dew blue | new |
| S3 | Chrysalis | Dark | Prison | hanging chrysalis | Stand | A black thorn branch arches over the enemy and a chrysalis of dark segmented plates lowers on a thread above each foe. The two halves of each shell close round the foe below, fel green shows through the seams and the threads pull tight. | obsidian shell, wine thread, fel green seam light | new |

### 60 · Tunnel Worm · Guard

**Language.** Packed sand and tunnel spoil, chitin body rings, rasping tooth rings, pit props and ore grit: everything comes up through the floor.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Rasp Bite (Sunder) | Fire, Water, Wind, Light, Dark | basic | tooth ring | Close | The worm lunges and a ring of chitin teeth irises open around the target's guard, bites shut on the blow and spits out a spray of filings. | rust red, bone ivory, gunmetal blue | new |
| S2 | Burrow (Dig) | Fire, Dark | Dig | burrow | Stand | A spoil heap heaves up beside the caster around a dark tunnel mouth, and a spiral of rubble is thrown from it at every foe to draw them in. The heap slumps back into its hole. | ochre, umber, slate blue | claim rule:Dig |
| S2 | Tunnel Ram | Water, Wind | Bash | chitin ram cap | Close | The worm runs in as a domed head plate ringed with teeth breaks up through the floor under the target and butts it off its feet. The plate sinks and a collar of broken stone closes round the target's legs. | brick red, sand yellow, slate teal | new |
| S2 | Sand Lure | Light | Mark | angler lure spike | Stand | A spiked gold lure on a jointed marble stalk rises from a patch of pale sand before the caster, sways and flashes like a signal glass. A glint lands on each foe and a sand ring spreads under it. | marble sand, gold, pale sky. The chitin becomes polished marble and the lure a gold spike | new |
| S3 | Deep breach | Fire, Wind, Light | Break | worm | Stand | A giant segmented worm bursts out of the ground before the enemy, arcs over the line and dives back in beyond it. | as built | keep kind:60 |
| S3 | Sinkhole | Water, Dark | Meteor | sinkhole | Stand | The floor under the enemy line sags into a round pit; timber pit props and paving slabs tilt on their ends and slide in and the foes drop to the rim. The pit floor punches back up once and throws them, leaving a ring of leaning props. | umber, timber tan, deep indigo | new |

### 61 · Deep Snapper · Guard

**Language.** Sapphire shell plates, barnacled stone, pearls, kelp and sea-floor silt: heavy things from deep water that close and crush.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Barnacle Crack (Sunder) | Fire, Water, Wind, Light, Dark | basic | barnacle stone | Close | The snapper runs in swinging a barnacle-crusted stone gripped in its claw. It cracks down on the target's guard and the barnacles burst off like rivets. | sapphire, coral orange, pearl white | new |
| S2 | Moult Ward (Guard) | Fire, Water | Guard | moulted armour | Stand | An empty cast-off shell of the snapper rises from a tide pool before each ally, its plates locking with a click, and stands like a suit of armour on a rack. | sapphire, amber, sea green | new |
| S2 | Shell Crack | Wind, Light, Dark | Rip | sea urchin | Close | The snapper runs in and slams a spiny urchin onto the target, then cracks it open with the second blow. The spines stay stuck and violet ink runs down. | violet, sapphire, roe orange | new |
| S3 | Twin claws | Water, Light | Freeze | pincers | Stand | Two colossal scarlet pincers rise from water either side of the enemy, open wide and snap shut across the line. | as built | keep kind:61 |
| S3 | Deep Guard | Fire, Wind | Bastion | shell breakwater | Stand | A curved breakwater of stacked shell plates and barnacled stone surges up out of water under the enemy and throws them back. Its top plates lift off and drift to the party as bucklers. | sapphire, sand, kelp green | new |
| S3 | Crush | Dark | Execute | abyssal vise | Close | The snapper runs in as two slabs of black volcanic glass rise from wine-dark water either side of the target on a great screw. The screw turns once, the slabs close and fel-green cracks run through them. | obsidian, wine, fel green. The shell becomes black glass and the water turns wine dark | new |

### 62 · Grove Hippogryph · Healer

**Language.** Flight feathers, woven twig nests, down, warm eggs and grove leaves carried on rising air.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Quill Bolt (Spark) | Fire, Water, Wind, Light, Dark | basic | flight quill | Stand | The hippogryph flicks a wing and one long flight feather flies like a javelin, turning on its shaft, and sticks quivering in the target. | jade, gold, russet | new |
| S2 | Heartnest (Mend) | Fire, Wind, Light | Mend | down nest | Stand | A twig nest weaves itself before the party around a glowing egg. The egg warms, opens along one seam of light and a tuft of down drifts to each ally. | leaf green, straw gold, rose | new |
| S2 | Swift Flight | Water, Dark | Pulse | feather kite | Stand | A kite of feathers and twigs lifts off beside the caster and climbs its string in a spiral. Each loop sends a draught under one ally that lifts its feet. | jade, cream, sky blue | new |
| S3 | Spirit feathers | Fire, Water | Renew | dreamcatcher | Stand | A great dreamcatcher descends over the party and turns. Its three feathers glow and a feather of light settles on each ally. | as built | keep kind:62 |
| S3 | Wing Shelter | Wind, Dark | Haven | pinion dome | Stand | Great pinion feathers stand up in a ring around the party from a nest of twigs and fold over on their quill hinges into a dome. A warm updraft rises under each ally, then the feathers open and fall away. | jade, russet, cream | new |
| S3 | Sky Return | Light | Revive | halo perch | Stand | A white marble post with a gold ring perch rises behind the party. One huge gold feather descends through the ring, and where its tip touches the floor pale light runs out to each ally and stands the fallen up. | marble, gold, pale sky. The feather is beaten gold and the perch white stone | new |

### 63 · Cave Bat · Hunter

**Language.** Cave stone, roosts and lintels, leathery membrane, tallow, and sound made solid as rings.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Needle Bite (Fang) | Fire, Water, Wind, Light, Dark | basic | needle fangs | Close | The bat flits in and two long needle fangs hinge down over the target's shoulder like a staple, punch in and lift out. | bone ivory, plum, blood red | new |
| S2 | Roost Beat (Gust) | Water, Wind | Gust | roost lintel | Stand | A stone lintel on two posts rises behind the caster with five bats hanging from it. They drop, beat once in unison and a wall of pressure rolls over the enemy. | slate grey, plum, dusty teal | new |
| S2 | Echo Bite | Fire, Dark | Drain | tuning fork | Close | The bat darts in as a stone tuning fork stands up beside the target. The bite sets it ringing and each ring travels back to the caster carrying a beat of the target's tempo. | slate blue, brass, plum | new |
| S2 | Fever | Light | Plague | fever candle | Stand | A white tallow candle as tall as a man stands in a gold dish before the caster and sweats. The bat beats its wings once and beads of hot pale wax fly to every foe and set as blisters, and the candle gutters out. | marble white, gold, pale sky. Cave stone becomes white tallow and the flame a pale gold | new |
| S3 | Sonar | Wind, Light, Dark | Storm | stalactites | Stand | Rings of sound leave the caster. A cluster of stalactites above the enemy shivers, cracks and falls point-first onto each foe. | as built | keep kind:63 |
| S3 | Crimson Wing | Fire, Water | DrainLife | bat | Stand | A great bat forms over the caster, swoops along the enemy line and carries a red light from each foe back to the caster. | crimson, plum, bone ivory | claim rule:DrainLife |

### 64 · Cinder Imp · Mage

**Language.** Tinder, soot, pitch, paper firecrackers, charcoal and blown glass: small flammable things set off with glee.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Strike a Light (Spark) | Fire, Water, Wind, Light, Dark | basic | tinder match | Stand | The imp strikes a match as long as its arm on its own horn and flicks it. It tumbles end over end and flares on the target. | sulphur yellow, brick red, smoke teal | new |
| S2 | Glass Snap (Nova) | Fire, Water | Nova | glass bubble | Stand | A blob of molten glass is blown up into a bubble among the enemy, swells and bursts. The shards fall around each foe's feet and set solid. | amber, bottle green, soot violet | new |
| S2 | Firecrackers | Wind, Light, Dark | Volley | firecracker string | Stand | A string of paper crackers on a pole is tossed and drapes across the enemy line. It pops along half its length, then the second half goes. | paper red, straw yellow, powder blue | new |
| S3 | Kindling | Fire, Wind | Break | bonfire | Stand | A stacked bonfire rises under the enemy and catches from one spark. It roars up through the line and collapses in embers. | as built | keep kind:64 |
| S3 | Hot Coal | Water, Light | Meteor | coal scuttle | Stand | An iron coal scuttle swings up over the enemy on its handle and tips. One huge glowing coal rolls out, drops and stays half sunk in the floor, smoking. | iron blue, coal orange, ash green-grey | new |
| S3 | Flame Feed | Dark | DrainLife | wick lamp | Stand | A long-spouted oil lamp of black glass stands before the imp. A fel-green flame is pulled from each foe along a wine-dark thread into the spout, the lamp flares and pours its light back over the imp. | obsidian, wine, fel green. Soot becomes black glass and the flame burns green | new |

### 65 · Briar Champion · Guard

**Language.** Thorn canes, bark plate, wicker and sap: living wood that is bound on, driven in or hacked back.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Thorn Cleave (Sunder) | Fire, Water, Wind, Light, Dark | basic | thornwood hatchet | Close | The champion's hatchet sprouts a row of thorns along its blade on the downswing. They bite into the target's guard and snap off in it. | bark brown, sap green, oxblood | new |
| S2 | Briar Wreath (Rally) | Fire, Dark | Rally | briar wreath | Stand | A stake wound with living briar is driven into the ground beside the caster. The wreath at its top bursts into leaf and a thorn sprig lands on each ally's weapon. | sap green, bark brown, berry red | new |
| S2 | Thorn Fist | Water, Wind | Bash | thorn gauntlet | Close | The champion runs in as knotted thorn canes wind around its arm into a fist twice its size. It punches down on the target and unravels into a ring of canes that pins the feet. | olive green, bark brown, rose pink | new |
| S2 | Hack | Light | Rip | billhook | Close | The champion runs in as white briar grows around the target. A gold billhook on a marble haft sweeps through it twice; cut canes drop and pale sap runs down the target. | marble white, gold, pale sky. The briar is white wood and the sap a pale blue | new |
| S3 | Razor axe | Fire, Wind, Light | Break | hedge | Close | The champion runs in as a thick briar hedge rips up through the floor along the whole enemy line and lashes once more. | as built | keep kind:65 |
| S3 | Bark Plate | Water, Dark | Bastion | spiked bark slabs | Stand | Curved slabs of spiked bark break up through the floor in a row under the enemy and throw them. The slabs peel free and strap onto each ally's shoulder as pauldrons. | bark brown, moss green, sap amber | new |

### 66 · Veil Dancer · Hex

**Language.** Silk, lacquer, porcelain, ribbon and polished floors: props of a court dance that open, turn and tighten.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Painted Glance (Hex) | Fire, Water, Wind, Light, Dark | basic | lacquer fan | Stand | A lacquered fan snaps open rib by rib before the target to show one painted eye, holds, and claps shut on a puff of powder. | violet, lacquer red, jade | new |
| S2 | Lullaby (Web) | Water, Dark | Web | spiral parasol | Stand | A silk parasol painted with a spiral opens above the enemy on its sliding runner and turns slowly. Its tassels sway in time and settle over each foe as it lowers. | plum, peach, sea green | new |
| S2 | Unmask | Fire, Wind, Light | Strip | ribbon wand | Stand | A dancer's wand whips its long ribbon once around the target and snatches. A porcelain face plate comes away on the ribbon's end and breaks in two on the floor. | porcelain white, crimson, teal | new |
| S3 | Enthrall | Fire, Dark | Seal | music box | Stand | A jewelled music box rises before the enemy and its lid lifts on a tiny turning dancer. Ribbons of light unspool to each foe. | as built | keep kind:66 |
| S3 | Ribbon Trap | Water, Wind | Snare | silk hoops | Stand | Hoops wound in red silk spin up from the caster's hands, sail over the enemy and drop one over each foe. They tighten at the knees and a streamer from each runs back to the caster. | scarlet, gold, deep blue | new |
| S3 | Last Waltz | Light | Prison | ballroom floor | Stand | A round floor of white marble inlaid with a gold compass spreads under the enemy. A gold anklet rises through it around each foe's leg, the floor turns a quarter and wrenches them, and the anklets lock. | marble, gold, pale sky. Silk becomes inlaid stone and the bindings gold rings | new |

### 67 · Plague Hound · Hunter

**Language.** Kennel timber, chain, rusted wire, slop and sickly green fume: a neglected dog yard gone bad.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Mange Bite (Fang) | Fire, Water, Wind, Light, Dark | basic | iron muzzle | Close | The hound lunges and a rusted wire muzzle twice its size springs open on its hinge around the target's arm, bites shut on the blow and falls away in flakes. | rust orange, bile green, bruise violet | new |
| S2 | Kennel Call (Howl) | Fire, Wind | Howl | kennel | Stand | A leaning timber kennel rises beside the caster and its chain snaps taut. Green eye glints light in the dark door and one jumps to each ally. | weathered grey-brown, bile green, rust orange | new |
| S2 | Rot Breath | Water, Dark | Plague | slop trough | Stand | A rotten timber trough stands up on its legs before the caster and tips over. A low green fog spills out and rolls under every foe. | bile green, wet brown, bruise violet | new |
| S2 | Festering Bite | Light | Rip | gold-rind fruit | Close | The hound runs in as a white fruit with a gold rind swells on a marble stem over the target. It tears the rind open in two bites and pale seeds spill down the target and stick. | marble white, gold, pale sky. The rot becomes a bright rind and the poison pale seeds | new |
| S3 | Rabid bite | Wind, Light, Dark | Venom | rats | Close | The hound runs in as a pack of plague rats pours out of a cracked grate and swarms over every foe. | as built | keep kind:67 |
| S3 | Bone Hunt | Fire, Water | Ambush | bone hounds | Close | The hound runs in as three hound skeletons claw up out of the ground around the target. The first drags its plating away in its teeth and the other two hit from each side, then all three fall apart. | bone ivory, bile green, dried-blood red | new |

### 68 · Wandering Shade · Hex

**Language.** Old furniture and house things gone cold: wardrobes, clocks, chains, keys and shadows that act on their own.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Shadow Snap (Hex) | Fire, Water, Wind, Light, Dark | basic | shadow hand | Stand | A long-fingered hand of black smoke reaches up out of the target's own shadow, its fingers hinge and snap once, and a violet mote bursts on the target. | soot black, violet, tallow yellow | new |
| S2 | Chain Lull (Web) | Water, Dark | Web | chain curtain | Stand | Lengths of dark chain drop from above in a curtain around the enemy and sway together like pendulums. Each foe's head follows them down. | iron grey-blue, violet, rust orange | new |
| S2 | Haunt | Fire, Wind, Light | Drain | wardrobe | Stand | A tall wardrobe rises from the floor beside the target and its doors swing open. Two grey hands reach out, pull a light from the target inside and the doors shut. The light arrives at the caster. | walnut brown, grey-violet, candle yellow | new |
| S3 | Shadow prison | Wind, Dark | Seal | cage | Stand | A tall iron birdcage drops over the enemy, its door slams and a lock turns. | as built | keep kind:68 |
| S3 | Lost Hour | Fire, Water | Prison | longcase clock | Stand | A longcase clock rises behind the enemy with its pendulum swinging. Its hands spin to the hour, the door flies open and the falling weights strike the floor, and every foe stops mid-step. | walnut brown, brass, midnight blue | new |
| S3 | Essence Theft | Light | DrainLife | sash window | Stand | A tall white sash window stands before the caster with daylight falling through it. The shadows of its glazing bars stretch along the floor as long black fingers to each foe, close on a mote of pale light and draw back to the window, which brightens. | marble white frame, gold light, pale sky panes, with the black shadow as the contrast | new |

### 69 · Restless Spirit · Healer

**Language.** Wayside things on a misty road: shrines, signposts, keys, stepping stones and small lights that lead home.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Wisp (Spark) | Fire, Water, Wind, Light, Dark | basic | wisp | Stand | A wisp with a comet tail leaves the caster's hand, bobs twice as if choosing and darts into the target. | pale blue, marsh green, candle gold | new |
| S2 | Wayside Shrine (Mend) | Water, Light | Mend | wayside shrine | Stand | A small roofed stone shrine rises from mist before the party with an offering bowl in its niche. The bowl lights and a wisp circles out from it to each ally. | moss green, stone grey-blue, candle gold | new |
| S2 | Release | Fire, Wind | Purify | skeleton key | Stand | A great iron key forms above the party and turns once in the air with a clunk. A cuff falls open from each ally's wrist and breaks on the floor. | iron blue, brass, pale green | new |
| S2 | Spirit Walk | Dark | Pulse | obsidian stepping stones | Stand | Black stepping stones rise one after another out of wine-dark mist in a path through the party. Fel-green footprints walk across them, and each ally is lifted as the steps pass. | obsidian, wine, fel green. The mist turns wine dark and the lights green | new |
| S3 | Homeward lights | Fire, Light, Dark | Revive | ferry | Stand | A spirit ferry with a lantern at its bow glides past the party on mist. Small lights step from it to each ally. | as built | keep kind:69 |
| S3 | Safe Passage | Water, Wind | Renew | fingerpost | Stand | A wooden fingerpost rises from mist behind the party. Its arms swing round to point at each ally, and a light walks out along each arm and drops onto them. | weathered oak, mist blue, lamp gold | new |

### 70 · Stitched Horror · Guard

**Language.** A butcher's yard: cleavers, rails, catgut and needles, stretched hide and grave tools, all oversized and crudely sewn.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Cleaver Chop (Sunder) | Fire, Water, Wind, Light, Dark | basic | notched cleaver | Close | The horror's cleaver swells to the size of a door on the downswing and sticks in the target's guard. It wrenches free with a twist. | rust brown, bruise green, raw red | new |
| S2 | Slop Call (Dig) | Fire, Wind | Dig | offal pail | Stand | The horror swings a dented slop pail on its chain and slams it down. The lid jumps, a sour cloud rolls out low along the floor and reaches every foe. | tin grey-green, rust orange, raw pink | new |
| S2 | Meat Bait | Water, Light, Dark | Mark | meat rail | Stand | A rail on two posts stands up beside the caster with a haunch swinging from it. The horror slaps it, it swings wide and a red ring opens under each foe. | raw red, iron blue-grey, suet yellow | new |
| S3 | Meat hook | Fire, Water | Break | hook and chain | Close | The horror runs in as a great hook on a heavy chain is flung along the enemy line, bites and is hauled back through every foe. | as built | keep kind:70 |
| S3 | Patchwork | Wind, Light | Bastion | tanning frames | Stand | A row of timber frames stretched with stitched hide slams up through the floor under the enemy. A curved needle as long as a spear darts along the row, then cuts the hides free and one wraps each ally. | hide tan, bruise green, thread red | new |
| S3 | Devour | Dark | DrainLife | stitched maw | Stand | The floor under the enemy splits along a line of fel-green stitches into a wine-dark maw ringed with black glass teeth. The stitches pop one by one, it gulps a light from each foe and sews itself shut as the horror swells. | obsidian, wine, fel green. Hide becomes black glass and the thread glows green | new |

### 71 · Crypt Weaver · Hex

**Language.** Catacomb stone, urns and niches, raw silk, spindles and combs: a weaver's tools kept among the dead.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Spindle Curse (Hex) | Fire, Water, Wind, Light, Dark | basic | silk spindle | Stand | A spindle wound with grey silk is thrown, unwinds twice around the target's head as it passes and pulls tight with a puff of grave dust. | silk ivory, dust violet, verdigris | new |
| S2 | Silk Cradle (Web) | Water, Light | Web | silk hammocks | Stand | Two urn posts rise either side of each foe and a silk hammock slings up between them under its feet. The hammocks rock twice and settle. | silk ivory, stone blue-grey, moss green | new |
| S2 | Brood Burst | Fire, Wind | Plague | burial urn | Stand | A cracked burial urn rises before the enemy, rocks and splits down its seam. A carpet of spiderlings pours out along the floor to every foe and climbs. | terracotta, verdigris, bone ivory | new |
| S2 | Unravel | Dark | Strip | obsidian carding comb | Stand | A carding comb of black glass rakes once down the target and its wards come away as wine-coloured threads. They wind onto a fel-green bobbin beside the caster. | obsidian, wine, fel green. Silk becomes dark thread and the tools black glass | new |
| S3 | Cocoon | Fire, Water, Dark | Venom | cocoon | Stand | Silk threads fly from the caster and a cocoon winds up around each foe from the feet, closes, then splits and sloughs off. | as built | keep kind:71 |
| S3 | Silk Grave | Wind, Light | Prison | crypt niches | Stand | A wall of stone burial niches rises behind the enemy. Silk ropes shoot out, haul each foe back into a niche and a sheet of web seals each mouth. | stone grey-blue, silk ivory, lichen yellow | new |

### 72 · Plague Walker · Hex

**Language.** A plague year: dead-carts, clappers, soiled bandage, smudge pots and fresh graves.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Clapper (Hex) | Fire, Water, Wind, Light, Dark | basic | leper's clapper | Stand | A wooden clapper of three hinged boards flies to the target, claps twice in front of its face and puffs green dust. | bile green, weathered brown, bruise violet | new |
| S2 | Dead-cart (Blight) | Fire, Dark | Blight | dead-cart | Stand | A two-wheeled cart trundles in before the enemy and tips its bed on the axle. A grey-green dust rolls out under every foe and the cart rolls back. | grey-green, tar brown, lime white | new |
| S2 | Septic Touch | Water, Wind, Light | Drain | soiled bandage | Stand | A bandage unrolls from the caster's wrist across the floor and knots onto the target's ankle. A green pulse runs back along it to the caster and the bandage rots away. | bandage ochre, bile green, bruise violet | new |
| S3 | Last breath | Wind, Dark | Venom | skull | Stand | A huge cracked skull pushes up out of grave earth facing the enemy. Its jaw drops and a long toxic breath rolls over the line. | as built | keep kind:72 |
| S3 | Miasma | Fire, Water | Snare | smudge pots | Stand | A ring of clay smudge pots rises around the enemy and their lids lift. A heavy smoke pools knee deep, drags at every step and a thread of it drifts back to the caster. | clay red, smoke blue-grey, sulphur yellow | new |
| S3 | Blighted Soil | Light | DrainLife | marble headstones | Stand | A white marble headstone pushes up from pale soil behind each foe. A gold name burns onto each stone, and a pale light rises from the foe through its stone and drifts to the walker. | marble, gold, pale sky. Grave earth becomes pale soil and the rot a clean light | new |

### 73 · Risen Watchman · Guard

**Language.** A fallen garrison: rusted halberds and pikes, dented helms, tower timber and tomb slabs still standing their watch.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Rust Cleave (Sunder) | Fire, Water, Wind, Light, Dark | basic | rusted falchion | Close | The watchman's falchion sheds a sheet of rust on the downswing that scours across the target's guard, and the notched edge bites after it. | rust orange, steel blue, bone ivory | new |
| S2 | Crossed Halberds (Guard) | Fire, Wind | Guard | crossed halberds | Stand | Two halberds rise from the floor before each ally and swing together on their butts into an X that locks at the hooks. | steel blue, rust orange, faded green | new |
| S2 | Helm Crack | Water, Dark | Bash | pot helm | Close | The watchman runs in as a great dented pot helm drops over the target. He hammers it with his pommel, and it splits down its seam and falls in two halves. | iron grey-blue, rust orange, brass | new |
| S2 | Grave Guard | Light | Shield | tomb lids | Stand | A white marble tomb lid carved with a gold-rimmed shield tilts up out of the ground before each ally on its lower edge and stands as a wall with pale light along its rim. | marble, gold, pale sky. Rusted iron becomes carved white stone | new |
| S3 | Bone splinters | Water, Wind, Light | Break | watchtower | Close | The watchman runs in as a rickety timber watchtower stands up beside the enemy and collapses across the line. | as built | keep kind:73 |
| S3 | Dead March | Fire, Dark | Bastion | pike rank | Close | The watchman runs in as a rank of rusted pikes rises from the floor at a slant and marches three steps through the enemy line in time. The pikes swing upright and ground themselves before the party as a fence. | rust orange, steel blue, bone ivory | new |

### 74 · Hatchling · Mage

**Language.** Nest straw, eggshell, milk teeth and hiccuped smoke: a baby dragon's small, clumsy fire.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Hiccup (Spark) | Fire, Water, Wind, Light, Dark | basic | smoke ring | Stand | The hatchling hiccups a fat smoke ring. It wobbles across to the target, drops over it and snaps tight with a spark. | ash grey-blue, ember orange, shell cream | new |
| S2 | Nest Ring (Nova) | Fire, Light | Nova | straw nest ring | Stand | A ring of woven nest straw and twigs whips up out of the floor around the enemy and draws tight at their knees, stiffening as it sets. | straw gold, twig brown, frost blue | new |
| S2 | Spark Spit | Water, Wind, Dark | Volley | milk teeth | Stand | The hatchling spits three smoking milk teeth in an arc. They land among the foes and pop, bounce once and pop again. | tooth ivory, ember red, smoke teal | new |
| S3 | Hatching fire | Fire, Water | Break | whelp | Stand | A dragon whelp forms beside the caster, flies one loop over the enemy and breathes a sheet of fire across them, then a second puff. | as built | keep kind:74 |
| S3 | Egg Bomb | Wind, Light | Meteor | speckled egg | Stand | A speckled egg the size of a barrel is lobbed high and lands half buried among the enemy. Cracks glow across it and it bursts into curved shards that stay standing in the floor. | shell cream, speckle brown, ember orange | new |
| S3 | Shell Seal | Dark | Prison | black shell vault | Stand | Two halves of a black glass shell rise either side of the enemy line and swing shut around it on a hinge. A fel-green slit opens along the seam and a wine-red seal stamps over it. | obsidian, wine, fel green. Eggshell becomes black glass and the fire inside green | new |

### 75 · Peak Drake · Mage

**Language.** High mountain: cairns, snow cornices, scree, hail and thin bright air.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Hail Spit (Spark) | Fire, Water, Wind, Light, Dark | basic | charged hailstone | Stand | The drake spits a fist-sized hailstone with a spark turning in its core. It strikes the target and shatters into a ring of crackling splinters. | ice blue, storm gold, granite violet | new |
| S2 | Cornice (Nova) | Fire, Dark | Nova | snow cornice | Stand | A shelf of wind-packed snow builds out overhanging the enemy, cracks along its root and drops. It buries each foe to the knees in blocks. | snow white-blue, granite grey-violet, dawn orange | new |
| S2 | Thin Air | Water, Wind | Drain | flag cairn | Stand | A cairn of stacked stones rises beside the target with a pole of small flags on top. The flags stream out toward the caster and the target's breath follows the line of them as pale streaks. | granite grey, flag red, sky blue | new |
| S2 | Wing Buffet | Light | Strip | ice lens | Stand | A lens of clear ice in a gold rim forms before the drake and tilts to catch the sun. A white beam sweeps once down the target and its plating flakes off as gold leaf. | marble white, gold, pale sky. Ice becomes a clear lens in a gold frame | new |
| S3 | Sky fire | Fire, Wind | Break | peak | Stand | A snow-capped peak thrusts up behind the enemy. Its snow turns to fire and a burning avalanche pours down over the line. | as built | keep kind:75 |
| S3 | Dive Bomb | Water, Light, Dark | Meteor | scree drake | Stand | A drake of cloud and scree forms high above the enemy over a warning ring, folds its wings and stoops into the middle of them. It bursts into a fan of scree that stays heaped in the crater. | granite grey, ember orange, sky blue | new |

### 76 · Scale Warden · Guard

**Language.** Dragon-kin arms: wyrm teeth, dragonbone, bronze frames and the plates of a great back.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Tooth Pick (Sunder) | Fire, Water, Wind, Light, Dark | basic | wyrmtooth war pick | Close | The warden swings a war pick whose beak is a dragon tooth. It punches through the target's guard, levers and leaves a round hole that glows at the edge. | bronze, tooth ivory, scale green | new |
| S2 | Scale Gong (Rally) | Water, Wind | Rally | scale gong | Stand | A single great dragon scale hung in a bronze frame stands up beside the caster and a tail-bone beater swings into it. Each of three rings passes over the party. | scale green, bronze, crimson cord | new |
| S2 | Brood Call | Fire, Light, Dark | Mark | dragonbone horn | Stand | A long curved horn of dragonbone stands on a forked rest, tips up on its pivot and sounds. A toothed ring opens under each foe. | bone ivory, bronze, ember red | new |
| S3 | Brood bulwark | Fire, Water | Break | scales | Close | The warden runs in as a row of great dragon scales slams down point-first along the enemy line, then fans open. | as built | keep kind:76 |
| S3 | Scale Wall | Wind, Light | Bastion | dorsal ridge | Stand | A row of tall back plates surfaces under the enemy like the spine of a buried dragon and heaves them off their feet. The plates lean over on their roots toward the party and stand as a wall. | scale green, bronze, sand yellow | new |
| S3 | Dragon Pike | Dark | Execute | winged pike | Close | The warden runs in as a pike of black glass twice his height forms in his grip and two small wine-red wings unfold at its head. It drives down through the target and fel-green teeth along the blade snap shut. | obsidian, wine, fel green. Bronze becomes black glass and the teeth glow green | new |

### 77 · Flame Channeler · Mage

**Language.** A fire scholar's study: beads, sealing wax and signets, brass instruments, vellum and a beaten-brass sun.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Ember Bead (Spark) | Fire, Water, Wind, Light, Dark | basic | ember beads | Stand | A string of prayer beads swings out from the caster's hand and the end bead lights, slips its cord and flies to the target. | brass, ember orange, robe indigo | new |
| S2 | Flash Seal (Nova) | Fire, Wind | Nova | sealing wax and signet | Stand | A great stick of sealing wax tips over the enemy and a molten drop falls at each foe's feet. A brass signet stamps down on each and the wax sets hard. | wax red, brass, parchment cream | new |
| S2 | Cinder Bolts | Water, Dark | Volley | cinder orrery | Stand | A brass orrery spins up beside the caster and each of its three arms flings its glowing bead at the enemy. The arms come round again and fling a second set. | brass, cinder orange, night blue | new |
| S2 | Burn Away | Light | Strip | vellum scroll | Stand | A white vellum scroll on gold rollers unrolls in front of the target and its wards are drawn onto the page as gold script. The scroll burns from the bottom up in pale flame and curls away. | marble white, gold, pale sky. Brass becomes gold and the fire burns pale | new |
| S3 | Cinder wheel | Fire, Light, Dark | Break | pinwheel | Stand | A great spoked firework wheel on a post spins up shedding sparks and flings arcs of fire across the enemy, twice. | as built | keep kind:77 |
| S3 | Sunfall | Water, Wind | Meteor | brass sun | Stand | A beaten-brass sun with twelve blade rays rises behind the enemy like a dawn over a warning ring. It tips forward on its edge and falls face down across the line, and its rays stay stuck in the ground. | brass gold, ember red, sky blue | new |

### 78 · Tempest · Mage

**Language.** Weather made into rigging: sails, funnels, cloud rings and one great raindrop.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Static (Spark) | Fire, Water, Wind, Light, Dark | basic | ball lightning | Stand | A crackling ball with one bright ring around it leaves the caster, bounces twice along the floor and bursts on the target. | electric blue, storm violet, straw yellow | new |
| S2 | Squall (Gust) | Fire, Wind | Gust | storm sail | Stand | A square sail on a yard and a stump of mast rises beside the caster, bellies full with a crack and throws its wind across the enemy. | canvas cream, rope brown, squall blue | new |
| S2 | Eye of Wind | Water, Light, Dark | Drain | twister funnel | Stand | A narrow twister of stacked turning rings stands up on the target. It bends over at the waist to the caster and pours what it has drawn onto it. | storm grey-blue, dust ochre, violet | new |
| S3 | Updraft | Water, Wind | Storm | windmill | Stand | A post windmill rises behind the caster and its sails spin up. A gale lifts dust and leaves along the enemy line. | as built | keep kind:78 |
| S3 | Sky Cage | Fire, Dark | Prison | squall ring | Stand | A ring of dark cloud forms over the enemy and drops forked bolts all around them as bars. The ring descends, the bars shorten and it squeezes shut at their shoulders. | storm violet, bolt gold, rain teal | new |
| S3 | Storm Drop | Light | Meteor | great raindrop | Stand | A raindrop the size of a boulder, banded with gold lightning, gathers under a white cloud over a warning ring and falls. It bursts into a crown of marble-white shards that stand in the floor. | marble white, gold, pale sky. Storm cloud becomes white and the bolt gold wire | new |

### 79 · Earth Warden · Guard

**Language.** Bedrock worked by hand: slabs, ploughshares, chisels, mauls and walls raised straight out of the ground.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Faultline (Sunder) | Fire, Water, Wind, Light, Dark | basic | cleft | Close | The blow splits the floor: two slabs of rock jut up in a V under the target. | granite grey, clay red, moss green | claim basic:Sunder |
| S2 | Furrow (Dig) | Fire, Light | Dig | stone ploughshare | Stand | A stone ploughshare breaks surface before the caster and cuts a furrow toward the enemy. It turns up a wave of clods that pelts every foe. | clay red, slate blue, straw yellow | new |
| S2 | Fault Sign | Water, Wind | Mark | rune chisel | Stand | A giant chisel stands on the floor before the enemy and a mallet drives it once. A cracked rune splits open under the line and a branch of it brands a mark under each foe. | granite grey, rune amber, moss green | new |
| S2 | Stone Hammer | Dark | Bash | obsidian maul | Close | The warden runs in as a maul with a head of black volcanic glass on a wine-red haft comes down on the target. The head shatters and its fel-green-edged shards stand in a ring around the target's feet. | obsidian, wine, fel green. Granite becomes black glass with green in the breaks | new |
| S3 | Bedrock | Fire, Wind, Dark | Break | columns | Close | The warden runs in as hexagonal basalt columns punch up under the enemy in a spreading cluster, then a taller ring. | as built | keep kind:79 |
| S3 | Granite Keep | Water, Light | Bastion | granite gatehouse | Stand | A gate arch between two squat towers breaks up through the floor in front of the party. Its stone doors slam outward into the enemy line and swing back barred, and a carved crest above the arch lights over each ally. The gatehouse sinks course by course. | granite grey, moss green, banner red | new |

### 80 · Sapling · Healer

**Language.** A potting shed and a spring garden: seeds, husks, clay and tin, glass cloches, soil, dew, broad leaves on red stalks.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Seed Shot (Spark) | Fire, Water, Wind, Light, Dark | basic | samara seed | Stand | A one-winged maple seed spins off the sapling's crown, whirls across on its wing and cracks open on the target. The husk halves flutter down. | chestnut brown, leaf green, pale gold | new |
| S2 | Bell Glass (Mend) | Fire, Water, Light | Mend | garden cloche | Stand | A glass bell with a brass knob lowers over each ally from above, mists green inside as the ally mends, then lifts off on its knob and is gone. A ring of damp soil stays a moment. | aqua glass, brass yellow, terracotta red | new |
| S2 | Fresh Rain | Wind, Dark | Purify | watering can | Stand | A dented tin watering can swings up beside the party on its hoop handle, tips over, and its rose showers every ally with bright drops. Grime runs off them into a dark ring on the soil. | tin blue-grey, copper orange, leaf green | new |
| S3 | Green shoots | Water, Wind | Renew | seedlings | Stand | A seedling breaks from the ground beside each ally, uncurls and opens two pairs of leaves and a bud. | as built | keep kind:80 |
| S3 | Leaf Tent | Fire, Dark | Haven | leaf bower | Stand | Four great leaves on red stalks rise from the soil around the party, bend at the stalk joint and overlap into a tent. Dew runs down the inside onto each ally and the leaves stand as a ward. | deep green, rhubarb crimson, dew silver-blue | new |
| S3 | Second Spring | Light | Revive | seed-split rock | Stand | A bare marble-white rock heaves up from cracked ground before the party. A gold seam runs across it, it splits in two on a hinge of root, and a shining shoot stands up and opens one white blossom that sheds light on every ally, fallen ones first. | marble white, gold, pale sky blue: the rock is marble, the shoot is gold | new |

### 81 · Ancient Protector · Guard

**Language.** A living oak that walks: bark plates, knotted limbs, tree rings, knotholes, moss, lichen and bracket fungus.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Bark Rake (Rend) | Fire, Water, Wind, Light, Dark | basic | hooked twigs | Close | On the swing the protector's hand sprouts three long hooked twigs that rake through the target and snap off. Splinters and a few leaves fall. | bark umber, fresh leaf green, sapwood amber | new |
| S2 | Heartwood Ward (Guard) | Fire, Light | Guard | tree-ring disc | Stand | A cross-section of a giant trunk rolls in on its edge and stands before the party, bark rim outward. Its rings light from the heart outward one by one and a ring of the same light settles on each ally. | heartwood amber, bark umber, lichen teal | new |
| S2 | Branch Swipe | Water, Wind | Bash | knotted limb | Close | The protector runs in and its arm thickens into a knotted limb twice its length that swings flat from the elbow and slams the target. A loop of root springs from the floor and snaps shut round the target's feet. | bark brown, moss green, bracket-fungus orange | new |
| S2 | Forest Cry | Dark | Roar | hollow trunk | Stand | A lightning-killed hollow trunk of black wood heaves up from the ground beside the party on root legs. Its split side gapes open on a hinge of bark and a gale blows out across the allies in three rings, carrying wine-red leaves. | obsidian black wood, wine red leaves, fel green glow in the hollow | new |
| S3 | Forest fortress | Wind, Light, Dark | Storm | acorns | Stand | A great oak bough grows in over the enemy, heavy with giant acorns that swell, drop on every foe and split. | as built | keep kind:81 |
| S3 | Old Growth | Fire, Water | Bastion | bark-slab stockade | Stand | Slabs of bark-covered trunk shoot up from the floor in a ring around the enemy, lean inward and clap together on them. One slab then walks back on its roots and plants itself before the party. | bark umber, moss green, heartwood orange-red | new |

### 82 · Thorn Lasher · Hex

**Language.** A briar patch that hunts: thorn canes, burrs, bulbs, drooping buds, runners, sap and pollen.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Burr Flick (Hex) | Fire, Water, Wind, Light, Dark | basic | spiked burr | Stand | A tendril flicks a spiked burr the size of a fist. It sticks on the target, swells and bursts into a puff of pollen. | violet, lime green, straw yellow | new |
| S2 | Wilt (Blight) | Fire, Dark | Blight | drooping bud | Stand | A swollen bulb pushes up from the soil among the enemy and lifts a fat closed bud on a stalk. The bud droops at the stalk joint, blackens and drops, and a sour stain spreads under every foe. | sickly yellow-green, bruise purple, rust brown | new |
| S2 | Whip Thorn | Water, Wind, Light | Strip | barbed vine whip | Stand | The lasher's tendril grows into a long barbed vine that cracks out, coils three turns round the target and rips back. Plates and wards tear away on the barbs and scatter. | violet cane, leaf green, orange thorn tips | new |
| S3 | Briar bloom | Fire, Wind | Venom | flytrap | Stand | A monstrous carnivorous flower pushes up among the enemy and opens. It belches pollen and its tendrils sting each foe. | as built | keep kind:82 |
| S3 | Bramble Bed | Water, Dark | Snare | thorn runners | Stand | A crown of buds breaks the soil in the middle of the enemy and thorn runners race out from it across the floor, weave into a mat and cinch tight round every foe's ankles. The buds on the crown light one by one as the drained glow runs back along the runners. | dark green, magenta buds, amber sap | new |
| S3 | Red Blossom | Light | DrainLife | ivory pitcher plant | Stand | A tall ivory pitcher with a gold lip rises from pale soil before the caster and its lid lifts on a hinge. Trailing tendrils prick each foe, gold motes are drawn out of them into the pitcher, the lid closes and the pitcher swells and drips light onto the caster. | marble ivory, gold, pale sky blue dew: the pitcher is carved marble, the lip is gold | new |

### 83 · Bog Giant · Guard

**Language.** A marsh: peat, cut turf, black bog wood, reeds and cattails, puffballs, standing water and marsh gas.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Bog Rake (Rend) | Fire, Water, Wind, Light, Dark | basic | bogwood claws | Close | Three black spikes of bog wood jut from the giant's fist as it swipes, rake the target and fling a spatter of mud behind them. | moss green, rust orange, slate blue | new |
| S2 | Sod Wall (Guard) | Water, Light | Guard | turf bank | Stand | Blocks of cut turf slide up out of the mire and stack, one after another, into a low bank before the party. Cattails sprout along its top and a green sheen passes to each ally. | grass green, cattail russet, pale blue dew | new |
| S2 | Mud Fist | Fire, Dark | Bash | mud fist | Close | The giant runs in. A fist of mud and reed twice its size rises from a bog pool behind the target, clenches at the knuckles and hammers down as the blow lands. The target is left stuck to the shins in a drying cake of mud. | ochre mud, moss green, violet-brown peat | new |
| S2 | Rot Spores | Wind | Plague | cattail stand | Stand | A stand of tall cattails shoots up from standing water among the enemy. The brown heads burst together into jade and straw fluff that blows flat across every foe on a wind. The bare stalks bow and sink. | straw fluff, jade seed, leaf green stalks. The marsh becomes a living reed bed | new |
| S3 | Quagmire | Fire, Water | Freeze | dead trees | Stand | A ring of leaning drowned trees stands up around the enemy from turning mud. The trees lurch inward as the mire grips every foe. | as built | keep kind:83 |
| S3 | Peat Tomb | Wind, Light, Dark | Prison | bog-log crib | Stand | Around each foe four black logs rise from the mire and lock crosswise like the corner of a cabin, lashed with reed. A fifth log drops across the top and the crib sinks a hand's width into the bog. | bog-wood black-brown, reed green, rust orange lashings | new |

### 84 · Plainstrider · Hunter

**Language.** A tall running bird of the dry plains: horn beak, scaled legs, pink plumes, nests of sticks, dust and dry grass.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Ruff Lash (Fang) | Fire, Water, Wind, Light, Dark | basic | quill ruff | Close | The strider's neck plumes flare into a ruff of stiff pink quills on the run-in. The ruff snaps forward round the target as it strikes and folds flat again. | plume pink, horn yellow, slate grey | new |
| S2 | Feather Flurry (Gust) | Water, Wind | Gust | feather dust-devil | Stand | A twisting column of straw, twigs and long pink plumes spins up from the dust beside the caster, walks through the enemy line and tugs a glowing thread off each foe as it passes. It unwinds and the plumes drift down. | plume pink, straw yellow, sky blue | new |
| S2 | Talon Kick | Fire, Light, Dark | Rip | two-toed foot | Close | A giant scaled two-toed foot forms over the strider's leg, cocks at the knee and kicks the target twice. The spur leaves a green scratch each time. | scale blue-grey, horn yellow, venom green | new |
| S3 | Fleet kick | Fire, Wind | Storm | tumbleweeds | Close | The strider runs in and kicks. Big tumbleweeds roll and bounce through the whole enemy line in a cloud of dust. | as built | keep kind:84 |
| S3 | Swift Dash | Water, Dark | Ambush | stick nest | Close | A ring nest of sticks appears behind the target. The strider streaks past, plucks a bright plate off the target with its beak and drops it in the nest, then wheels and kicks twice. The nest stays, glinting, and fades. | straw, plume pink, steel blue plate | new |
| S3 | Beak Dive | Light | Execute | giant flight feather | Close | The strider runs in and leaps. A white flight feather as long as a lance, its quill tipped in gold, drops point-first out of the sky through the target and stands quivering in a split floor. | marble white vane, gold quill, pale sky blue sheen | new |

### 85 · Moon Owl · Healer

**Language.** A night roost: pinion feathers, down, eggs, moonstone, perches and hoops, the dark between branches.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Crescent Quill (Spark) | Fire, Water, Wind, Light, Dark | basic | sickle feather | Stand | A curved pinion feather is flung spinning like a throwing stick. It clips the target with a pale flash and drifts down. | cream, moonstone blue, amber | new |
| S2 | Jade Egg (Mend) | Fire, Light | Mend | jade egg | Stand | A large pale-green egg rises in a ring of down among the party and glows from within. It cracks along a seam and opens in two halves on a hinge, and soft light and down float out to each ally. | jade green, cream down, amber glow | new |
| S2 | Night Flight | Water, Wind | Pulse | feather mobile | Stand | A hoop hung with three moonstone crescents and long feathers lowers over the party on a cord and spins up. Each crescent chimes in turn and sends a ring of light down over the allies. | silver blue, cream, plum purple | new |
| S2 | Moon Bath | Dark | Purify | obsidian birdbath | Stand | A basin of black glass on a twisted stand rises from a dark pool beside the party, its water lit fel green. One wine-dark feather falls into it, rings spread from the basin across every ally, and their grime lifts off as motes that sink into the bowl. | obsidian black basin, wine red feather, fel green water | new |
| S3 | Wingbeat | Water, Light, Dark | Revive | owl | Stand | A great white owl lands on a bare perch beside the party, spreads its wings and beats them once. White feathers fall on each ally. | as built | keep kind:85 |
| S3 | Silent Wings | Fire, Wind | Haven | pinion screens | Stand | Two tall folding screens of overlapping giant feathers rise either side of the party and swing shut around it on their hinges. Warm light rises under each ally inside, and the screens stand as a ward before they fold away. | cream feathers, bark brown frames, moonstone blue light | new |

### 86 · Frostsaber · Hunter

**Language.** A snow cat's hunting ground: sabre teeth of ice, drifts, snow ledges, rime, tracks in powder.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Icicle Bite (Fang) | Fire, Water, Wind, Light, Dark | basic | icicle fang | Close | One long icicle fang grows from the saber's upper jaw as it bites, stabs once and snaps off in the target. The stump melts away. | ice blue, pine green, amber | new |
| S2 | Drift Pounce (Pounce) | Fire, Water | Pounce | snowdrift | Close | A snowdrift heaps up before the target. The saber bursts through it in its leap, the drift breaks into blocks, and the heaviest block lands on the target and buries it to the knees. | ice blue snow, pine green, rust orange dead grass | new |
| S2 | Ice Fangs | Wind, Light, Dark | Rip | crossing ice sabres | Close | The saber runs in. Two sabre teeth of blue ice taller than the target thrust up from the snow either side of it and cross through it, the left and then the right. Rime creeps from both wounds as the teeth sink back. | glacier blue, violet shadow, venom green | new |
| S3 | Winter pounce | Water, Wind | Freeze | pack ice | Close | The saber pounces in. The floor under the enemy flashes into ice and slabs of pack ice heave up around every foe. | as built | keep kind:86 |
| S3 | Snow Blind | Fire, Light | Ambush | snow ledge | Close | A rock ledge rises from the ground behind the target with a heavy lip of snow hanging over it. The lip breaks off and dumps on the target, knocking its plates away, and the saber strikes twice out of the white from the ledge. | snow blue-white, granite violet-grey, amber | new |
| S3 | Sabertooth | Dark | Execute | obsidian great-fang | Close | A single tooth of black volcanic glass, taller than the saber, hangs point-down over the target on a wine-red sinew with fel-green light running down its edge. The saber runs in and bites, and the fang drops through the target and stands buried in a split floor. | obsidian black tooth, wine red sinew, fel green edge | new |

### 87 · Laughing Hyena · Hunter

**Language.** A scavenger's den on dry scrub: thorn branches, knucklebones, hide and sinew, bleached horns, drying meat, dust.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Thorn Drag (Rend) | Fire, Water, Wind, Light, Dark | basic | acacia thornbranch | Close | The hyena runs in with a dry thorn branch in its jaws and drags it across the target. Three scratches open and the branch snaps. | straw, rust red, grey-green | new |
| S2 | Cackle (Howl) | Water, Wind | Howl | knucklebone rattle | Stand | A hide rattle strung with knucklebones and beads rises beside the party and shakes three times. Each shake throws a sharp glint onto every ally. | hide tan, blood red tassel, teal beads | new |
| S2 | Mockery | Fire, Dark | Drain | sinew lariat | Stand | A sinew lariat whirls out from the hyena and its loop drops over the target. As it draws tight it pulls a glowing thread off the target, snaps back to the hyena and the thread sinks in. | sinew ochre, rust red, turquoise thread | new |
| S2 | Scrap Bite | Light | Rip | bleached gazelle horns | Close | The hyena runs in and snaps. Two white spiral horns banded in gold thrust up from the dust either side of the target and scissor across it twice. A pale haze clings to the wound. | marble white horn, gold bands, pale sky blue haze | new |
| S3 | Pack cackle | Fire, Wind, Light | Frenzy | bone | Close | The hyena runs in as a huge gnawed bone spins in and clubs the target three times, tumbling between blows. | as built | keep kind:87 |
| S3 | Scavenger | Water, Dark | DrainLife | meat-drying rack | Stand | A frame of lashed poles hung with strips of dried meat rises from the dust behind the enemy. The strips whip out and lash every foe, reel back glowing red and swing toward the hyena, which takes the glow. | pole grey-brown, meat red, fly green | new |

### 88 · Jungle Tiger · Hunter

**Language.** An overgrown jungle shrine: stripes, amber fangs, ferns and vines, mossed bronze and carved black stone.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Tiger Bite (Fang) | Fire, Water, Wind, Light, Dark | basic | amber fangs | Close | Two curved amber fangs as long as the tiger's foreleg swing down from above its muzzle, punch into the target and withdraw. Two black punctures smoke. | amber, black, fern green | new |
| S2 | Jungle Roar (Howl) | Fire, Water | Howl | jungle gong | Stand | A mossed bronze gong hung by vines in a stone frame rises beside the party. The tiger's roar rolls into it as a ring, the gong swings back and its note puts a keen glint on each ally. | verdigris green, tiger orange, orchid violet | new |
| S2 | Stripe Slash | Wind, Light, Dark | Rip | stripe crescents | Close | The tiger runs in and three black stripes peel off its flank as curved blades with orange edges. Two cross the target in an X and the third follows across it, and they stick in the floor as black thorns that weep green. | black, tiger orange, venom green | new |
| S3 | Tiger rush | Fire, Wind | Frenzy | bamboo | Close | The tiger rushes in as a stand of bamboo springs up around the target and three canes are sheared through in turn. | as built | keep kind:88 |
| S3 | Predator | Water, Light | Ambush | fiddlehead ferns | Close | Giant fern crooks break the soil around the target and unroll into fronds that hide it. One frond lashes its wards away and the tiger strikes twice through the leaves, which curl shut again and sink. | fern green, tiger orange, violet shade | new |
| S3 | Killing Bite | Dark | Execute | obsidian altar | Close | A slab of black stone carved with stripe grooves rises under the target and lifts it. The grooves fill fel green, the tiger runs in and bites, and the slab cracks in half beneath the target and drops back into the ground. | obsidian black stone, wine red moss, fel green grooves | new |

### 89 · Sea Serpent · Mage

**Language.** The deep sea: scaled coils, sail fins, pearls, kelp, driftwood gear and fish that leap from standing pools.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Pearl Spit (Spark) | Fire, Water, Wind, Light, Dark | basic | black pearl | Stand | The serpent spits a dark pearl in a flat arc with a thread of spray behind it. It cracks on the target and the halves roll away. | pearl violet, turquoise, sand gold | new |
| S2 | Fin Wake (Gust) | Fire, Water | Gust | sail fin | Stand | A spined, webbed back fin as tall as a unit cuts up through a dark pool in the floor and sweeps through the enemy line. The wake it drags pulls a glowing thread off each foe, and the fin slides under again. | teal, sunset orange webbing, deep indigo | new |
| S2 | Undercurrent | Wind | Drain | kelp windlass | Stand | A driftwood windlass wound with jade kelp rises from a whirl beside the target. A kelp line loops the target's legs, the crank turns and winds a bright strand off it onto the drum, and the windlass rolls back to the serpent. | straw driftwood, jade kelp, leaf green glow | new |
| S2 | Sea Spears | Light, Dark | Volley | swordfish | Stand | Swordfish leap in formation from a pool beside the caster, arc over the field and stab down bill-first, one on each foe. A second school follows the first. Each bill leaves a cold ripple that drags at the foe. | steel blue, rose fins, lime yellow | new |
| S3 | Riptide | Water, Wind, Dark | Freeze | wreck | Stand | The bow and broken mast of a sunken ship heave up out of a whirlpool beside the enemy and roll over, dragging a freezing surge across them. | as built | keep kind:89 |
| S3 | Reef Coil | Fire, Light | Snare | scaled coils | Stand | Three scaled arches of one vast body break the floor around the enemy from a ring of dark water. They slide as the unseen body turns and cinch inward on the line, and frills along the scales flare as the drained glow runs back to the caster. | sea green scales, coral red frills, gold belly | new |

### 90 · Reef Myrmidon · Guard

**Language.** A reef armoury: gold tridents, whalebone, limpet and turtle shell, barnacled stone, kelp cord and pearls.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Trident Jab (Sunder) | Fire, Water, Wind, Light, Dark | basic | barbed trident | Close | On the thrust the trident's three tines shoot out to twice their length, crack a shell plate off the target's guard and draw back. The plate spins away. | bronze gold, teal, coral red | new |
| S2 | Arms Call (Rally) | Fire, Wind | Rally | whalebone arms rack | Stand | A rack of whalebone rises from a tide pool beside the party holding one gold trident for each ally. Its arms swing down and each trident tips forward, flies to its ally and sinks in as a rising gold edge. | whalebone cream, gold, kelp green | new |
| S2 | Spear Butt | Water, Light, Dark | Bash | giant limpet shell | Close | The myrmidon runs in and rams with the butt of the trident. A ridged limpet shell as wide as the target drops over it like a lid, clamps to the floor and rocks once. | sea green, pearl pink, bronze | new |
| S3 | Trident surge | Fire, Light | Break | coral | Close | The myrmidon runs in as branching coral bursts up through the floor under the whole enemy line, then spikes higher. | as built | keep kind:90 |
| S3 | Tideguard | Water, Wind | Bastion | breakwater | Stand | A row of four-legged stone blocks rises from wet sand between the lines. A surge throws the enemy against them and breaks, and the blocks stay as a wall before the party. | barnacle violet-grey, kelp green, bronze gold | new |
| S3 | Harpoon | Dark | Execute | barbed harpoon | Close | The myrmidon runs in. A harpoon of black glass on a wine-dark line grows in its hand to three times its length and is driven through the target into the floor. Fel-green barbs swing open along the shaft and the line snaps taut. | obsidian black shaft, wine red line, fel green barbs | new |

### 91 · Flamewalker · Hex

**Language.** Living magma: basalt, slag, volcanic glass, cinders, sulfur crust, smelting iron.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Ember Tear (Hex) | Fire, Water, Wind, Light, Dark | basic | obsidian tear | Stand | A drop of black glass with a molten core is flicked on a thread of smoke. It bursts on the target into cinders that cling. | black violet glass, molten orange, sulfur yellow | new |
| S2 | Magma Ring (Nova) | Fire, Wind | Nova | pillow lava | Stand | The floor under the enemy bulges into glowing lobes of pillow lava that swell around each foe's legs. The lobes crust over black and set hard, cracking as they cool. | molten orange, basalt violet-black, sulfur yellow-green | new |
| S2 | Molten Touch | Water, Dark | Strip | smelter's tongs | Stand | Great iron tongs glowing at the jaws reach up from a crack in the floor beside the target, close on a plate of its armour and pull it off, dripping. They drop it in a puddle of slag and sink. | iron blue-black, molten orange, verdigris green | new |
| S2 | Sulfur Cloud | Light | Plague | sulfur crystal cluster | Stand | A cluster of gold sulfur crystals as tall as a unit grows spire by spire out of a white crust under the enemy line. The spires crack together and a pale haze boils out of them over each foe. The crystals crumble to powder. | marble white crust, gold crystals, pale sky blue haze | new |
| S3 | Lava spouts | Fire, Water, Light | Break | vents | Stand | Three squat stone vents rise in a row before the enemy and smoke. Each throws a spout of lava onto the line, twice. | as built | keep kind:91 |
| S3 | Caldera | Wind, Dark | Meteor | sunken crater | Stand | The ground under the enemy sags into a broad bowl ringed by a cracked rim. The floor plates tilt inward on their edges and a dome of glowing rock bursts up through the middle and shatters into blocks that rain on every foe. | basalt violet-black, molten orange, ash green | new |

### 92 · Alpine Wendigo · Guard

**Language.** The high snow line: hooked ice, horns, stacked stone cairns, carved spruce, frozen falls and crevasses.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Frost Rake (Rend) | Fire, Water, Wind, Light, Dark | basic | ice-hook claws | Close | The wendigo's swipe trails four hooked claws of ice from its fingers. They rake the target and snap off in it. | ice blue, horn amber, spruce green | new |
| S2 | Cairn Watch (Guard) | Fire, Water | Guard | horned cairn | Stand | Frost-rimmed stones slide in and stack themselves into a cairn before the party, and a pair of curled horns settles on top. The stones lock with a jolt and a hard plate of frost forms on each ally. | slate blue-grey, horn amber, lichen yellow-green | new |
| S2 | Snow Roar | Wind, Light, Dark | Roar | alphorn | Stand | A long spruce alphorn rises on a rest beside the party and shakes off its snow. It sounds once and three rings roll out of its bell across the allies. | spruce honey, snow blue, red cord | new |
| S3 | Snow squall | Water, Wind | Freeze | igloo | Stand | Blocks of packed snow slide in and stack into a dome around the enemy, close with a key block, then burst apart. | as built | keep kind:92 |
| S3 | Ice Shelter | Fire, Light | Bastion | frozen cascade | Close | The wendigo runs in and slams the ground. A frozen waterfall, a curtain of giant icicles on a lip of rock, drops onto the enemy line and breaks over it. A second curtain stands up before the party and stays. | glacier blue, granite violet, horn amber | new |
| S3 | Whiteout | Dark | Prison | black crevasse | Stand | The floor splits under the enemy line into a crevasse of black glass lit fel green from below. Each foe drops to the chest and the lips grind shut on them, rimed wine red. | obsidian black ice, wine red rime, fel green depth | new |

### 93 · Cave Trogg · Guard

**Language.** A deep cave: river cobbles, flint, antler tools, flowstone and dripstone, ochre paint, rubble.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Cobble Crack (Sunder) | Fire, Water, Wind, Light, Dark | basic | river cobble | Close | The trogg runs in and brings a river cobble down two-handed. It splits clean in half on the target's guard and the halves spin away. | slate blue, ochre, moss green | new |
| S2 | Delve (Dig) | Water, Wind | Dig | antler pick | Stand | A great antler pick swings itself into the floor before the enemy and levers up a slab. Gravel flies off the slab at every foe's feet and the pick stays planted, daring them. | antler cream, slate blue, rust red binding | new |
| S2 | Rock Club | Fire, Dark | Bash | flint-spiked club | Close | The trogg runs in and its club swells to twice its height, studded with flints. The overhead blow drives the target down and the flints break off in a ring around it that pins it. | wood brown, flint blue-grey, ochre yellow | new |
| S2 | Taunt | Light | Mark | cave-painting slab | Stand | A slab of white flowstone rises behind the trogg. Gold handprints and a stick-figure hunt light up on it one after another, and a gold handprint slaps down on the floor under each foe. | marble white flowstone, gold ochre, pale sky blue glow | new |
| S3 | Cavern roar | Fire, Wind, Light | Break | dolmen | Close | The trogg runs in as two upright stones rise either side of the enemy and a huge capstone drops across them, then cracks in two. | as built | keep kind:93 |
| S3 | Stalactites | Water, Dark | Meteor | dripstone mass | Stand | One enormous cluster of dripstone hangs over the enemy on a neck of rock, dripping. The neck cracks and the mass drops as one piece, bursting into spires that stand in the floor around every foe. | flowstone ochre, cave-water teal, violet shadow | new |

### 94 · Berserker · Hunter

**Language.** A war camp: saw-backed choppers, hatchets on cords, trophies, scarred timber, iron bands and red rag.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Chop (Fang) | Fire, Water, Wind, Light, Dark | basic | saw-tooth chopper | Close | On the swing the chopper's blade flashes out to twice its length, bites the target and its saw teeth rip free one after another. | iron blue-grey, blood red, brass | new |
| S2 | Blood Shout (Rally) | Fire, Wind | Rally | trophy pole | Stand | A pole hung with broken helms and red rags is driven into the ground beside the party. The helms swing and clatter, the rags snap out, and a red edge runs up each ally. | blood red, iron blue-grey, bone yellow | new |
| S2 | Blood Cut | Water, Light, Dark | Rip | corded hatchets | Close | The berserker runs in and two hatchets on red cords spin out of its hands in crossing arcs. They bite the target one after the other and stick in its shadow, the cords pulled taut. | iron blue-grey, crimson cord, brass | new |
| S3 | Berserk | Fire, Water | Frenzy | anvil | Close | The berserker runs in as a black anvil stands up behind the target. Each of three blows drives the target against it in sparks. | as built | keep kind:94 |
| S3 | Decimate | Wind, Dark | Execute | chopping block | Close | A scarred timber block bound in iron heaves up from the ground under the target and bends it over. The berserker runs in and one blow splits block and floor in two halves that fall apart. | oak brown, iron blue, blood red | new |
| S3 | Bloodlust | Light | DrainLife | torc post | Stand | A white stone post rises beside the berserker. It roars and a gold torc is wrenched from each foe in a burst, sails back and rings down onto the post. The stack blazes and its light pours into the berserker. | marble white post, gold torcs, pale sky blue blaze | new |

### 95 · Corsair · Hunter

**Language.** A ship's deck and its gear: rigging, booms and sailcloth, brass guns, sea chests, boarding gear and powder smoke.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Cut Loose (Rend) | Fire, Water, Wind, Light, Dark | basic | cut rigging | Close | Three taut ropes spring up across the target as the corsair runs in. The cutlass severs them in one stroke and the loose ends whip the target. | hemp tan, navy blue, oxblood | new |
| S2 | Lunge (Pounce) | Water, Wind | Pounce | swinging boom | Close | A mast stub rises behind the target with a boom and its furled sail. As the corsair lunges the boom swings round on the mast and clubs the target flat. | walnut brown, sailcloth cream, sea green | new |
| S2 | Grapeshot | Fire, Dark | Volley | brass blunderbuss | Stand | A bell-mouthed brass blunderbuss on a swivel post rises beside the corsair. Its hammer cocks and it fires a spread of shot onto every foe, cocks again and fires again. Smoke hangs low over the enemy. | brass yellow, navy blue, oxblood stock | new |
| S2 | Plunder | Light | Strip | gilded sea chest | Stand | A white coffer banded in gold lands open beside the target. The target's plates and wards are pulled off it as gold glints into the chest, and the lid slams on its hinge. | marble white wood, gold bands, pale sky blue sparkle | new |
| S3 | Broadside | Fire, Water, Light | Frenzy | ship | Stand | The side of a ship rises beside the caster, its port lids swing up and three guns fire in turn at the target. | as built | keep kind:95 |
| S3 | Boarding Raid | Wind, Dark | Ambush | boarding ramp | Close | A spiked boarding ramp on a pivot post drops from above onto the target and its spike tears the target's guard away. The corsair runs down the ramp and strikes twice, and the ramp lifts and is gone. | walnut brown, iron blue-grey, oxblood rope | new |

### 96 · Sun Priest · Healer

**Language.** A sun temple's instruments: gold discs, dials and lenses, lecterns and scripture, pale stone and incense light.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Sun Coin (Spark) | Fire, Water, Wind, Light, Dark | basic | spinning sun-coin | Stand | A small rayed gold disc spins off the head of the staff like a skimmed coin and flashes on the target. It rings on the floor and fades. | gold, azure, rose | new |
| S2 | Noon Blessing (Mend) | Fire, Light, Dark | Mend | sundial | Stand | A stone sundial rises among the party. Its gnomon swings upright and a wedge of light sweeps once round the dial like a passing hour. Each ally the light crosses is mended and keeps a thin gold rim. | sandstone rose, gold, azure shadow | new |
| S2 | Sun Bath | Water, Wind | Purify | burning glass | Stand | A great lens in a gold ring rises on a stand beside the party and tilts to catch a shaft of sun. The bright spot sweeps across every ally and their grime burns off as wisps. | gold ring, aqua glass, rose stand | new |
| S3 | Sanctuary | Wind, Light | Revive | temple | Stand | A small sun temple of slender columns rises around the party. Its gold disc flares and a shaft of light comes down on each ally. | as built | keep kind:96 |
| S3 | First Light | Fire, Water | Renew | lectern book | Stand | A great book on a stone lectern rises before the party and its covers swing open. The pages turn by themselves, a sun disc rises out of the gutter, and its light rolls over each ally. | vellum cream, gold, crimson binding and azure ribbon | new |
| S3 | Sun Halo | Dark | Haven | eclipsed sun ring | Stand | A disc of black glass slides across a pale sun above the party and leaves a thin burning ring. The ring drops over the party like a hoop and settles around it as a ward, and a soft dark light mends each ally. | obsidian black disc, wine red corona, fel green flare | new |

### 97 · Farstrider · Hunter

**Language.** A ranger's kit: arrows of every make, fletching, sights, cords and quiet green-and-gold gear.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Broadhead (Fang) | Fire, Water, Wind, Light, Dark | basic | silver broadhead | Close | The strider closes and drives an arrow by hand. A silver arrowhead the size of a shield punches through the target and out, and fades. | silver blue, leaf green, crimson fletching | new |
| S2 | Signal Arrow (Rally) | Wind, Light | Rally | whistling arrow | Stand | An arrow with a carved bone whistle for a head arcs high over the party trailing three widening rings of sound. Each ring settles over the allies as a bright edge, and the arrow plants in the ground behind them. | bone cream, leaf green, gold fletching | new |
| S2 | Split Shot | Fire, Water | Volley | splitting great-arrow | Stand | One arrow as long as a tree is loosed over the field. In flight it opens lengthwise like a fan into one shaft for each foe, and they land together. A second great arrow follows and splits the same way. | ash wood tan, forest green, crimson fletching | new |
| S2 | Hunter Eye | Dark | Mark | obsidian ring-sight | Stand | A ring-sight of black glass on a staff plants itself beside the strider. Its inner iris closes to a point and a fel-green crosshair lands under each foe, ringed in wine red that tightens. | obsidian black ring, wine red reticle, fel green crosshair | new |
| S3 | Star volley | Fire, Wind, Dark | Storm | falcon | Stand | A hunting falcon launches from beside the caster, climbs, folds and stoops along the enemy line raking every foe. | as built | keep kind:97 |
| S3 | Heartseeker | Water, Light | Execute | ruby seeker arrow | Close | The strider sprints in and leaps. At the top of the leap a single ruby-headed arrow as long as a lance forms on the string and is shot straight down through the target, where it stands quivering in a cracked floor. | ruby red head, silver blue shaft, gold fletching | new |

### 98 · Spellbinder · Mage

**Language.** Arcane glass: mirrors and mirror-backed cards, crystal, inscribed rings, leaded panes in silver frames.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Mirror Card (Spark) | Fire, Water, Wind, Light, Dark | basic | mirror card | Stand | A mirror-backed card flicks from the binder's fingers, spinning flat. It flashes the target's reflection, cuts it and shatters into glints. | violet back, cyan glass, amber edge | new |
| S2 | Crystal Burst (Nova) | Fire, Water | Nova | geode | Stand | A stone geode thrusts up from the ground among the enemy, splits open on its crystals and frosts each foe. | grey stone, cyan crystal, violet core | claim rule:Nova |
| S2 | Disenchant | Wind, Light, Dark | Strip | ward-breaker ring | Stand | A great inscribed ring made of two hinged halves stands upright around the target and turns. It snaps in half and the halves swing apart, carrying the target's wards away with them. | silver blue, violet script, amber hinge | new |
| S3 | Mirror cage | Water, Wind | Freeze | mirrors | Stand | Tall framed mirrors rise in a ring around the enemy and a light bounces between them faster and faster. They flash white. | as built | keep kind:98 |
| S3 | Mind Maze | Fire, Light | Prison | turning labyrinth | Stand | Low glass walls rise from the floor in broken circles around the enemy, one inside another. The circles turn against each other until every gap is closed, and a light runs the corridors and bursts at each foe. | cyan glass, violet light, amber floor lines | new |
| S3 | Glass Storm | Dark | Meteor | black-glass cupola | Stand | A ribbed dome of black glass panes forms high over the enemy, its ribs wine red. The panes crack star-wise with fel-green light behind them and the dome falls in as a storm of wedges onto every foe. The bare ribs drop last and ring on the floor. | obsidian black panes, wine red ribs, fel green light | new |

### 99 · Spellbreaker · Guard

**Language.** Ward-breaker's arms: gilded glaives and shields, blue enamel plate, runed hexagonal plates, heralds' brass.

| Slot | Move | Elements | Rule | Subject | Stage | Cast | Colours | Status |
|---|---|---|---|---|---|---|---|---|
| S1 | Ward Cut (Sunder) | Fire, Water, Wind, Light, Dark | basic | twin-blade glaive | Close | The glaive spins once in the hand and a second pair of blades opens out from its ends. They cut a glowing pane in two in front of the target and the halves slide apart. | gold, enamel blue, violet pane | new |
| S2 | Clarion (Rally) | Fire, Light | Rally | herald's clarion | Stand | A slender gold clarion with a blue pennon swings up level over the party on a stand. Its bell flares open like a flower and one note fans out as a gold wedge over each ally. | gold, enamel blue, crimson cord | new |
| S2 | Mana Burn | Water, Wind | Drain | siphon gauntlet | Stand | A plated gauntlet of blue enamel as tall as the target forms beside it and opens its fingers at the knuckles. It closes on a glowing strand drawn out of the target and carries the strand back to the breaker's own fist. | enamel blue, gold, violet strand | new |
| S2 | Shield Throw | Dark | Bash | bladed winged shield | Stand | A round shield of black glass leaves the breaker's arm spinning, and two wine-red blade wings fold out from its rim. It clips the target, circles back and slams flat onto it from above, pinning it under the fel-green rim. | obsidian black shield, wine red wings, fel green rim | new |
| S3 | Spell reflection | Fire, Water, Dark | Break | prism | Stand | A great crystal prism on a gold stand drinks a beam from above and splits it into a fan of coloured rays across the enemy, twice. | as built | keep kind:99 |
| S3 | Anti Magic | Wind, Light | Bastion | hex-plate barrier | Close | The breaker runs in and plants its shield. Runed six-sided plates unfold from the rim one after another into a curved wall that shoves through the enemy line, then slides back and stands before the party. | gold, enamel blue, violet runes | new |
