# Spellcraft · Agent Two

236 keys in 28 families, films 488 to 1052. **Ready: 233 of 236.** Families finished: 26 of 28.
The 593 casts of the earlier work are still ready in this copy. Ready means the ten checks passed here. It does not mean that Nico has approved a cast.

## Open

| Film | Cast | Family | Open | Why |
|---|---|---|---|---|
| 1041 | Dark Glass | Obsidian Destroyer | Sound | No assigned recording is left and new ones cannot be made in this session. The accent layers are chosen |
| 1044 | Void Current | Obsidian Destroyer | Sound | No assigned recording is left and new ones cannot be made in this session. The accent layers are chosen |
| 1051 | Imp Relay | Orc Warlock | Sound | No assigned recording is left and new ones cannot be made in this session. The accent layers are chosen |

## For the lead

**Decide**

- Three casts need a recording: Dark Glass (`book:Nefri`), Void Current (`book:Mekhet`) and Imp Relay (`book:Thura`). Of the 264 recordings assigned to Two, 233 are in use as leads. The other 31 start with the key of an older cast in their description, so by your rule they belong to that cast only. New recordings could not be made in this session. The accent layers are chosen, so each needs one lead recording, one mix and its Sound test.
- Quality rule 58 and quality rule 1 are new in this copy of [PRODUCT-SPEC.md](PRODUCT-SPEC.md). Rule 59 is already in yours and was not copied here.
- [two_matter.py](../tools/roster-map/design/visuals/two_matter.py) blocks Two's casts without a recorded bare-object pass (rule 58), without a ground (rule 1) or after a change of path or edge. It leaves other owners' casts alone. Your copy has no such block, so a changed path does not reopen a cast there.

**Fix in shared files**

- `SculptedCathedral.cs:62` still lays the old basalt volley over `book:Kalar` after the cast is built. `TwoOnly` hides it from my side. Remove the old line and `TwoOnly` can go.
- The Forsaken Apothecary body `_work/packs/book-fauna/4156.glb` has no hair texture, so its hair is magenta.
- The basic attack hits at .72 seconds in play and is drawn at 1.05. Paths on basic attacks must use the real time.
- A caster-only passive has no row of foes, so the path goal `Row` fails for it. Mine use another goal.
- A party cast with a fallen friend cannot show three recipients in the normal film. The check does not allow for that.
- There is no status label for raised accuracy. Imp Relay shows it with a modelled target and arrow.
- `register.py` clears the motion review for the keys it touches. Run it before the films, never after.

**On merge**

- Drop `SculptedTwoStandIn.cs`. It only stands in for your `Frac` helper.
- Join the two bodies that plan the paths, yours and `SculptedTwoRoads.cs`.
- Take the hook lines in `Valley.cs` (`TwoRuns`). They let a cast keep its own clock when it is squeezed at 3x.
- The movement layer also needs `SculptCarve.cs` and `SculptStand.cs`. They were not on the first list of files.
- The `two_hem_*` shaders are renamed copies of your edge shaders. One set is enough.
- `two_kaleidoscope.gdshader` is not used by any cast. Neither are the builds that were replaced for repeating a subject. They are still in their files, because a changed byte there would reopen the ready casts next to them: `TwoUrchinWatch`, `TwoPufferGuard`, `TwoLapisLobster`, `TwoStarAmmonite`, `TwoLetterPegasus`, `TwoHourNautilus`, `TwoWaningSwallowtail`, `TwoLanternAngler`, `TwoVoidOrrery`, `TwoCinderGorilla` and `TwoImpBox`, each with its shader.
- An action bar hangs over the empty spot when its owner walks away. `TwoFollow` solves it for mine.
- Recordings whose loudest moment comes after the hit look right in the list and sound late. `hear` numbers for all of mine were checked against the contact.
- `docs/VERIFICATION.md` and `ONGOING_SPEC.md` were not changed here.

**Subjects that were repeated**

A late comparison of all 236 subjects with `casts.txt` and with the casts in all three folders found eleven that somebody already had. My earlier Identity notes for them were wrong and are now recorded as failures. All eleven were built again with a new subject.

| Film | Was | Already used by | Is now |
|---|---|---|---|
| 524 | sea urchin | Deep Snapper | horseshoe crab |
| 885 | pufferfish | Troll Magi | barracuda |
| 963 | lobster | film 887 | lapis woodpecker |
| 965 | ammonite | films 528 and 1033 | hummingbird at a mana flower |
| 1018 | winged horse | film 880 | wind gazelle |
| 1033 | nautilus | film 528 | moon seal |
| 1036 | butterfly | film 922 | folding fan of moons |
| 1038 | anglerfish | film 891 | lamprey |
| 1040 | orrery | film 561 | titan with a null sun |
| 1043 | stone ape | Silverback | stone pomegranate |
| 1049 | jack in the box | film 923 | imp with a wheelbarrow |

`cast_catalogue.py --twins` compares single words of the catalogue. It did not find these, because the subjects of new casts are not in `casts.txt` yet. The same could have happened between the other folders.

**Late failures that were fixed**

- **Sound of the special cases.** Resisted, untriggered and lone-foe films are shot without awakening, but in twelve casts their mix still played the awakened sound. The mix now leaves it out. They were mixed, filmed and checked again: Moonlit Watch 874, Brine Spray 893, Undertow Bite 898, Deflection 971, Graven Memory 995, Silent Heir 996, Purgative 1011, Unbroken Oath 1017, Root and Claw 1024, Swift Growth 1026, Returning Spring 1028 and Mirror Glaive 1035. The older versions of these twelve still say Pass for Sound in `cast-checks.psv`. That was my mistake.
- **Sounds after 2.40 seconds.** At 3x the mix ends at 1.22 seconds, so a layer that starts after about 2.40 is never heard at that speed. Kroth's two mixes came out identical at 3x because of it. A layer at 2.39 now tells them apart. The same limit applies to every cast in the game.
- **The wake of the moon seal.** The first one looked like a railway track. Then a thick blue edge hid the water in the finished film. The edge is thin now and the streaks show.

## Why the first Glade Keeper pass missed it

The rules were read before building. Rules 31 and 36 already pointed this way. The session log shows three gaps:

1. None of the ten plan columns asks what is magical about the object, and none of the eight plans said it.
2. Neither the criteria nor the checking script tests it.
3. No approved cast was opened for comparison. Five rounds of tuning were judged against the previous round.

The order is now: write what is magical in the material, what builds it and what consumes it; compare a held still with an approved cast; judge the object with loose light hidden (`TWO_BARE=1`); then run the ten checks.

## Glade Keeper · 8 of 8 ready

| Cast | What is magical in the material | Failed on the way |
|---|---|---|
| Spark | Sap burns in the cracks of horn that is still growing | Seed read as a green apple, rings as striped beads |
| Mend | Nectar climbs the veins, then the emptied leaf opens into gold lace | Plastic leaves |
| Forest Wind | Lace leaves carry the gust and turn autumn once they have given | Plain leaves |
| Wild Sanctuary | Carved marks light up the trunk before the blossoms open | Plastic discs for foliage |
| Bark Veil | The bark is a written page that soaks up the stain and burns it out | Panels were inside out and rendered slate grey |
| Slow Harvest | Daylight climbs the straw into each grain, then the straw is ash | Plain wheat |
| Heartseed | Amber beats climb a wooden heart, which goes dark once spent | Tomato, strawberry, crown |
| Dream Ward | Scales over a star field, light in the veins, a hem turning to dust | Flat panels, then a white burnout and a basket weave |

All eight were filmed at 1x, 2x and 3x, with and without loose light. The special cases were filmed at the same three speeds: resisted Spark, awakened Mend, Forest Wind and Heartseed, no stains for Bark Veil, nobody under half for Slow Harvest and Dream Ward. The seven that change with a condition show that change at every speed. Wild Sanctuary has no condition.

Failures found late and fixed:

- Bark Veil's writing was too faint on pale bark. The page now goes dark as it is read.
- Slow Harvest, Dream Ward and Heartseed were loudest before their contact. The build is lower and the contact higher. Slow Harvest's recording peaked early at 3x and was replaced.

## Movement

Order from Nico on 23 December, passed on by the lead: "We seem to have very little skills/spells that we go up and attack." **137 of 144 casts aimed at foes now leave their spot.** Party, ally and passive casts are not part of the order. Some passives answer a blow and go too.

| Path | Casts |
|---|---|
| Strikes close | 81 |
| Goes to the middle | 46 |
| Flies over the middle | 10 |
| Stays | 7 |

22 of the close ones used the attack motion they already had. The others got a path of their own in `SculptedTwoRoads.cs`. The seven that stay:

| Film | Cast | Family | Why it stays |
|---|---|---|---|
| 540 | Hex | Alchemist Slime | The quicksilver is its own body reaching out. The slime is joined to it |
| 543 | Ooze Tap | Alchemist Slime | The bird carries the catch home, so home must stay put |
| 556 | Sand Needles | Dune Scorpid | A true long shot. The instrument takes aim and looses from its back |
| 559 | Hex | Hive Oracle | A thought sent through glass. The distance is the picture |
| 564 | Foresight | Hive Oracle | Nothing is struck and the arms do the reaching |
| 961 | Arcane Edict | Spellbinder | Two readers of the law stand up at the foes and do the work. The rule deals no damage |
| 1049 | Unbound Curse | Orc Warlock | The imp does the running for him. The rule is about an imp that is sent out and comes back |

## Edges

Quality rule 59. 52 of 236 casts have a part that is cloud, water, flame, wind or spirit and wears an edge of it. Everything else is crisp on purpose. The finished families were looked at again with and without the edge, side by side. Edges that nobody could see and edges that looked like a white sticker line were taken out again.

## Families

### Glade Keeper · 8 of 8 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 488 | Spark | Horn that is still growing. Sap burns in its cracks and growth rings climb it | leaps in and strikes close | crisp |
| 489 | Mend | Leaves whose veins carry golden nectar | not aimed at foes | crisp |
| 490 | Forest Wind | Leaves worn to lace that carry light in their veins | not aimed at foes | crisp |
| 491 | Wild Sanctuary | Trunks carved with oath marks that light from root to crown | not aimed at foes | crisp |
| 492 | Bark Veil | Birch bark that is a written page. Its cuts are letters | not aimed at foes | crisp |
| 493 | Slow Harvest | Wheat that stores daylight | not aimed at foes | crisp |
| 494 | Heartseed | A wooden heart with amber blood in its veins | not aimed at foes | crisp |
| 495 | Dream Ward | Moth wings that are scales over a field of stars | not aimed at foes | crisp |

### Granite Watcher · 8 of 8 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 496 | Sunder | Night glass with nested squares alight inside it | strikes close | crisp |
| 497 | Stone Glare | A stone eye whose iris is banded fire behind lids of rock | goes to the middle | crisp |
| 498 | Dig | Layered stone that keeps a green light in every bed | leaps in and strikes close | crisp |
| 499 | Cold Front | Flames cut in ice with the fire still moving inside | charges through the row | crisp |
| 500 | Frost Mantle | Frost feathers with light in every barb | not aimed at foes | crisp |
| 501 | Granite Arch | Cut stones that each carry a lit letter | not aimed at foes | crisp |
| 502 | Quarry Gate | A stone wheel with a labyrinth that fills with gold | not aimed at foes | crisp |
| 503 | Crushing Silence | A face of dark granite with violet light behind its lids and lips | circles in and strikes close | crisp |

### Harvest Reaper · 9 of 9 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 504 | Rend | A scythe blade that is a window on a wheat field at sundown | strikes close | crisp |
| 505 | Piston Punch | An iron ox head with a furnace in it that breathes | strikes close | crisp |
| 506 | Pounce | Star iron with twelve moons alight in the rim | strikes close | crisp |
| 507 | Cutting Hook | Glass hooks with venom that moves in them | strikes close | crisp |
| 508 | Thresh | Two maple staves with sap light in the grain, joined by a link of light | strikes close | crisp |
| 509 | Split Chaff | Grass blades that carry light in their midribs and husks that glow where they are cut | strikes close | crisp |
| 510 | Last Sheaf | A straw figure bound with cord, with a red grain burning in its chest | goes to the middle | crisp |
| 511 | Winnow | A coat of night sky on a scarecrow with a lit gourd face | charges through the row | crisp |
| 512 | Backspin | Dusk cloth on a net of lit thread, on four sails | not aimed at foes | crisp |

### Hive Wasp · 9 of 9 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 513 | Fang | Two teeth of old amber with a spark shut inside each | strikes close | crisp |
| 514 | Toxic Jab | A paper nest covered in green script that keeps moving | flies past the foe | crisp |
| 515 | Pounce | A lance of black and honey glass plates threaded on one line of light | strikes close | crisp |
| 516 | Drone Dart | A six sided gate of night with stars in it and three drones of smoke in glass | lifts off over the middle | crisp |
| 517 | Hot Needle | A needle at white heat with an open eye and a thread of living venom | strikes close | crisp |
| 518 | Last Sting | A sting of still water with a heart in it that beats | strikes close | crisp |
| 519 | Quick Wings | Four wings of window glass whose panes hold a moving green light | flies past the foe | crisp |
| 520 | Nest Signal | A hive of coiled wax with a lamp shut in its top | not aimed at foes | crisp |
| 521 | Queen's Mark | The mother of the hive, banded with light, in a crown that lights when she is paid | flies past the foe | crisp |

### Reef Turtle · 9 of 9 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 522 | Rend | A head of standing water that keeps a tide inside it, browed in nacre | strikes close | crisp |
| 523 | Shell Guard | Plates of tortoiseshell with stars turning inside them | not aimed at foes | crisp |
| 524 | Guard | Horseshoe crabs with a bronze shell like horn and blue blood that glows in branches under it | not aimed at foes | crisp |
| 525 | Reef Rush | The carved head of a drowned ship with green light running in its cuts | strikes close | crisp |
| 526 | Red Reef | Red coral with polyps alight along every branch | leaps in and strikes close | crisp |
| 527 | Ice Shelf | A shelf of ice with northern lights moving inside it | charges through the row | crisp |
| 528 | Shell Ram | A coiled shell with a different light in every room | strikes close | crisp |
| 529 | Safe Harbor | Boats folded from night paper with gold writing that moves, and harbour stones with tide light in their joints | not aimed at foes | crisp |
| 530 | Retreat | A night shell with a small moon in it. The moon has seas, craters and a dark side with stars | not aimed at foes | crisp |

Failed a check on the way and was changed: Guard. The failed versions stay in `cast-checks.psv`.

### Stone Gargoyle · 9 of 9 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 531 | Fang | Wedge stones with amber burning in their joints and a lit tooth on each | strikes close | crisp |
| 532 | Howl | Leaded glass with a colour of its own in each pane | not aimed at foes | crisp |
| 533 | Stone Talon | Old copper with green fire creeping over it | strikes close | crisp |
| 534 | Night Toll | Pierced night metal with a violet fire inside and a small moon full of stars | lifts off over the middle | smoke |
| 535 | Cathedral Call | Vault ribs with lit signs of a hymn and glowing veins, over a floor of window light | lifts off over the middle | crisp |
| 536 | Rainspout | A carved throat with rain light running in its grooves and a jet of living water | flies past the foe | crisp |
| 537 | Diving Spire | Spires with lit windows falling out of a ring of cloud | flies past the foe | crisp |
| 538 | Bell Tower | Tiles that hold a dawn and turn to evening as the guard takes hold | not aimed at foes | crisp |
| 539 | Night Quarry | Nightstone with violet fire in its cracks and a pale living core | leaps in and strikes close | crisp |

### Alchemist Slime · 9 of 9 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 540 | Hex | Quicksilver that moves like a live snake | stays | crisp |
| 541 | Blight | A living still of green glass with a storm in its belly | goes to the middle | crisp |
| 542 | Dissolve | Royal water, amber liquid that stands up as a crown | runs up and strikes close | crisp |
| 543 | Ooze Tap | Blown glass that cools from orange to smoke while the bird flies | stays | crisp |
| 544 | Volatile Mixture | An egg of night glass with a small fire beast asleep in it | leaps in and strikes close | crisp |
| 545 | Dilution | White stone bowls full of moving water with its own light | goes to the middle | crisp |
| 546 | Caustic Splash | Vitriol crystal, green and lit from inside, cut as a lion | leaps in and strikes close | crisp |
| 547 | Unstable Cork | Black glass with gold wire and a breath of smoke turning in it | not aimed at foes | crisp |
| 548 | Black Bile | Black oil with colours crawling over it, shaped as a raven | goes under and comes up at the foe | crisp |

### Dune Scorpid · 10 of 10 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 549 | Hex | Lightning that stayed as sea green glass | goes to the middle | crisp |
| 550 | Blight | A desert rose of stone petals, violet at the root and gold at the rim, with stars in it | goes to the middle | crisp |
| 551 | Pincer Twist | Sand that keeps the shape of a dancer, with lit bands in the robe | strikes close | crisp |
| 552 | Sand Sink | Hour stones with a lit number in each and a blade made of shadow | goes under and comes up at the foe | crisp |
| 553 | Marking Sting | Red stone whose carved names burn gold from inside | circles in and strikes close | crisp |
| 554 | Red Venom | Burial jars with a red venom alive in the clay | goes under and comes up at the foe | crisp |
| 555 | Cold Venom | A sphinx cut from night sky, with stars deep in the stone | runs up and strikes close | crisp |
| 556 | Sand Needles | Brass with a deep green sky turning inside it | stays | crisp |
| 557 | Pale Stinger | A white cobra with banded light in its scales and a small sun on its head | goes to the middle | bloom, flame |
| 558 | Black Venom | Violet venom set hard as glass blocks with living seams | circles in and strikes close | crisp |

### Hive Oracle · 7 of 7 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 559 | Hex | A prism with all seven colours alive inside it | stays | crisp |
| 560 | Blight | Pages of night sky with moving gold writing | lifts off over the middle | crisp |
| 561 | Mind Tap | Four small worlds with weather moving over them, on bright brass | steps through to the foe | crisp |
| 562 | False Vision | Coloured glass in a six sided pattern that never holds still | goes to the middle | crisp |
| 564 | Foresight | An octopus with pictures of coming turns walking over its skin | stays | crisp |
| 566 | Severed Choir | An organ whose pipes are filled with white gold light | goes to the middle | crisp |
| 567 | Covet | A chest of violet wood with a night sky for a throat | not aimed at foes | crisp |

### Moon Owl · 10 of 10 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 873 | Spark | Frost ferns with clear night between them, and snow that all but stops | strikes close | crisp |
| 874 | Moonlit Watch | One vine with moonlight running along it, and flowers lit from inside | not aimed at foes | crisp |
| 875 | Night Flight | Antlers of moonlit frost, strings of water light and two owl eyes that look | not aimed at foes | crisp |
| 876 | Mend | Sixty squares of night cloth, each with its own lit sign | not aimed at foes | crisp |
| 877 | Moon Bath | A swan folded out of moonlit water, with ripples running over the wings | not aimed at foes | crisp |
| 878 | Perch of Dawn | A ring of moonstone with a real night inside it | not aimed at foes | crisp |
| 879 | Down Blanket | A rabbit with the marks of the moon in its fur, and cakes that shine like it | not aimed at foes | crisp |
| 880 | Silver Wings | A horse drawn by its own stars, with lines of light between them | not aimed at foes | crisp |
| 881 | Moon Sentinel | Willow bound in silver with a web that glows where it catches something | not aimed at foes | crisp |
| 882 | Nocturne | Black iron branches with violet flames that burn like petals | not aimed at foes | crisp |

### Reef Myrmidon · 9 of 9 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 883 | Sunder | A fish of clear sea light with its bones showing as brighter lines | strikes close | crisp |
| 884 | Rally | Dolphins of broken sea light and hoops that are thin rings of fire | not aimed at foes | crisp |
| 885 | Trident Parry | Barracudas of quicksilver with dark bars that run along them until they are about to bite | not aimed at foes | crisp |
| 886 | Spear Butt | A shrimp in hard bands of green, orange and pink, each lit from under the shell | strikes close | tide |
| 887 | Forked Spear | A black shell crust with a furnace under it that shows at every joint | strikes close | crisp |
| 888 | Tidewall | A king made of deep water with bronze sunk in him and a burning crown | not aimed at foes | crisp |
| 889 | Three Point Guard | A sea star with a coral skin and a small sun in the middle | not aimed at foes | crisp |
| 890 | Hold the Reef | A white whale written over with blue marks, and breath that has a shape | not aimed at foes | crisp |
| 891 | Spear of the Deep | Black water, a lamp on a stalk and a violet head with lights along the gums | strikes close | crisp |

Failed a check on the way and was changed: Trident Parry. The failed versions stay in `cast-checks.psv`.

### Sea Serpent · 10 of 10 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 892 | Spark | A fish striped in red and white light with fans like stained silk | runs up and strikes close | crisp |
| 893 | Brine Spray | A paper lantern with arms, dark rose with a light inside | circles in and strikes close | crisp |
| 894 | Gust | A ray whose back is the night sky with a real drift of stars | charges through the row | tide |
| 895 | Undercurrent | A stalk of gold beads and ten feathered arms with light in every barb | goes to the middle | crisp |
| 896 | Sea Spears | Eight fish cut from blue light with a bright line along the side | charges through the row | tide |
| 897 | Frost Crest | An old face of blue ice with cold moving inside it, and snakes with lit eyes | goes to the middle | frost |
| 898 | Undertow Bite | A shark of clear sea steel with ribs of light down the belly | goes under and comes up at the foe | crisp |
| 899 | Tidal Coil | A ribbon of mirror silver with a red crest that burns along the top | charges through the row | crisp |
| 900 | Pearl Current | Black and orange clay with figures that swim round the belly | goes to the middle | crisp |
| 901 | Deep Cold | Black ice with the northern lights moving inside it | leaps in and strikes close | crisp |

### Chimaera · 6 of 6 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 902 | Forked Tongue | Skin made of beads of light that change colour in waves | lifts off over the middle | crisp |
| 903 | Hissing Frost | Clear ice bodies with a cold light in the chest and lace of frost for skirts | lifts off over the middle | crisp |
| 904 | Scalding Venom | Petals like lit violet silk with a wet green throat | goes to the middle | crisp |
| 907 | Twin Feast | Carved jade with milk and light moving under the surface | lifts off over the middle | tide |
| 908 | Sky Divide | A lion with a mane of sunlight joined to an eagle of blue night | lifts off over the middle | crisp |
| 909 | Last Horizon | Black mountains with snow that glows and lamps in the valleys | runs up and strikes close | crisp |

### Corsair · 10 of 10 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 910 | Rend | A monkey of ghost light with a rope tail and lantern eyes | runs up and strikes close | crisp |
| 911 | Grapeshot | Coral with embers moving in its branches and a bell like a sea anemone | goes to the middle | crisp |
| 912 | Pounce | White wings with a sea sky moving on the underside | leaps in and strikes close | smoke |
| 913 | Plunder | Drowned wood with weed on it, an eye in the lock and light under the lid | circles in and strikes close | crisp |
| 914 | All Hands | Wood that has been under the sea so long that the grain glows | not aimed at foes | bloom, tide |
| 915 | Broadside | Hull and sails of night glass with the running lights of a real ship inside | goes to the middle | smoke |
| 916 | Privateer | A bottle with weather in it and a ship of lit bone and rose sails | runs up and strikes close | tide |
| 917 | Boarding Call | Shell with mother of pearl inside it and a sunrise in the mouth | goes to the middle | motes |
| 918 | Prize Crew | Old paper with ink that is still being drawn and a sea that moves on it | runs up and strikes close | crisp |
| 919 | Black Flag | Black silk with a skull in it that is awake | not aimed at foes | crisp |

### Faerie Dragon · 8 of 8 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 920 | Glimmer Dart | A bird cut out of a prism with a tail of separate colours | flies past the foe | crisp |
| 921 | Dust Veil | Quills of clear opal on an animal with the evening sky in its coat | not aimed at foes | crisp |
| 922 | Scatterwing | Two stained wings whose every scale is a small butterfly | not aimed at foes | motes |
| 923 | Slipstream | Painted wood with eyes in the pattern and a jester with a lit bell on every point | steps through to the foe | crisp |
| 924 | Trick Mirror | A mask with a gold day face and a blue night face on one head | not aimed at foes | crisp |
| 925 | Quick Veil | A dragonfly like a needle of blue glass with leaded wings | not aimed at foes | crisp |
| 926 | Glitter Coat | Wing cases of real leaded glass in red and gold | not aimed at foes | crisp |
| 927 | Unseen Hand | A bar of violet wood with moth wings and threads of light | lifts off over the middle | crisp |

### Farstrider · 10 of 10 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 928 | Fang | Night blue fur with stars in it and a frosted edge | runs up and strikes close | crisp |
| 929 | Split Shot | Silver roots grown into the arms and legs of a ballista | goes to the middle | crisp |
| 930 | Rally | Rose quartz with blossom on golden branches | not aimed at foes | crisp |
| 931 | Eagle Eye | Blue enamel and brass with real stars turning in the tubes | not aimed at foes | crisp |
| 932 | Hunter Eye | Violet smoke combed into nine tails with an open eye on each | goes to the middle | flame |
| 933 | Piercing Flight | A sun of beaten gold with twelve arrows for rays over a dial of violet stone | goes to the middle | crisp |
| 934 | Hunter's Call | Teal enamel, silver and copper with a tune in it | not aimed at foes | crisp |
| 935 | Trail Guide | Green leaves with light in the veins and a needle of two metals | not aimed at foes | motes |
| 936 | Silver Arrow | White marble and moving water with a bow that is the new moon | goes to the middle | smoke |
| 937 | Blindside | Red lacquer and black paper with gold ink that is still wet | steps through to the foe | crisp |

### Felhunter · 8 of 8 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 938 | Spell Fang | Black glass with a green tide behind it and runes for spots | runs up and strikes close | crisp |
| 939 | Tear Ward | Red and blue lacquer over living wood with gold leaf | leaps in and strikes close | crisp |
| 940 | Drain Thread | Bone that has kept the moonlight, with a thread of time | goes to the middle | crisp |
| 941 | Devour Magic | A hound of coal with fire under the coat and a mane of flame | circles in and strikes close | crisp |
| 942 | Spell Scent | A coat of night sky with stars and a comet along the side | goes to the middle | crisp |
| 943 | Empty Kennel | Bog oak with green light in the grain and two hounds cut in it | leaps in and strikes close | crisp |
| 944 | Collar of Wards | Night with stars in front and cloud behind, with a mane of gold thread | not aimed at foes | smoke |
| 945 | Master Hunt | Scales with diamonds of light, rose at one end and lime at the other | goes to the middle | crisp |

### Goblin Shredder · 6 of 6 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 946 | Sawtooth | Copper wire for hair, drawn while it was still running, and a hot griddle for a tail | goes to the middle | crisp |
| 949 | Redline | A plate of cold slag that was told to be round, with a furnace for a face | goes to the middle | crisp |
| 950 | Hot Exhaust | Iron that remembers a night sky, with sparks going by in it | goes to the middle | flame, smoke |
| 951 | Flywheel | Verdigris over brass over something that is alive | goes to the middle | crisp |
| 952 | Scrap Plating | Rust that is still burning, with lava in the valleys of each plate | charges through the row | crisp |
| 953 | Oil Leak | A hillside with a pulse and a horn that ripples like a tree | goes to the middle | crisp |

### Spellbinder · 9 of 9 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 954 | Spark | Moss that grew in the dark between stars, hanging from a branch of light | runs up and strikes close | crisp |
| 955 | Nova | Dark ice on brass poles, with a lamp frozen into every point of the roof | goes to the middle | crisp |
| 956 | Spell Lock | Black lacquer with a violet sky under it, and a horn grown like an orchid | goes to the middle | crisp |
| 957 | Disenchant | River water that learned to fly, and a river under the lawn that is always there | steps through to the foe | crisp |
| 958 | Binding Hour | Green iron that has a pulse, with runes for keys and paper that is still warm | goes to the middle | crisp |
| 959 | Crystal Cage | Glacier ice as old as a sea, with light in its cracks and a lamp in its cave | goes to the middle | crisp |
| 960 | Stopped Clock | A dark case of frozen night with a moon for a weight and an hour hand of frost | steps through to the foe | crisp |
| 961 | Arcane Edict | Iron that is painted with midnight and has an appetite, holding mail that is still alive | stays | crisp |
| 962 | Shatter Rune | A hide of frost over something dark, with the northern lights for breath | goes to the middle | crisp |

### Spellbreaker · 10 of 10 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 963 | Sunder | A woodpecker of lapis lazuli with liquid gold in its cracks | runs up and strikes close | crisp |
| 964 | Rally | Charred wood with fire still in the grain, and a mane that is the fire itself | not aimed at foes | crisp |
| 965 | Mana Burn | A hummingbird whose feathers change from green to blue as it drinks and a flower made of the light of the foe | goes to the middle | flame |
| 966 | Spell Reflection | Small mirrors with violet dusk in them hung on a red silk cord | not aimed at foes | crisp |
| 967 | Shield Throw | Fur that is burning from the tips inwards, and tusks of pale stone | goes to the middle | crisp |
| 968 | Runic Line | Red enamel shields with gold letters that write themselves | not aimed at foes | crisp |
| 969 | Sever Enchantment | Fish made of the letters of old spells, orange in the belly from what they ate | leaps in and strikes close | crisp |
| 970 | Magebane | Plumage of slate with blue fire in the quills, and legs of bright brass | runs up and strikes close | crisp |
| 971 | Deflection | Marble with blue night in its folds, and a mirror with weather in it | not aimed at foes | crisp |
| 972 | Ruined Armor | Black iron grown like thorns with red heat in the spokes, and blades of ivory | goes to the middle | flame |

Failed a check on the way and was changed: Sunder, Mana Burn. The failed versions stay in `cast-checks.psv`.

### Sun Priest · 7 of 7 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 973 | Spark | A fish that has swallowed noon, with indigo skin and a fin like a flame | runs up and strikes close | crisp |
| 974 | Mend | Indigo glaze with a small sun for a knob, and tea that is woven light | not aimed at foes | tide |
| 975 | Sun Bath | Copper hammered into rays, on lion feet, with bath water that is liquid daylight | not aimed at foes | crisp |
| 976 | Hallowed Ground | Lacquer that keeps a night with stars in it under a garland of white flowers | not aimed at foes | crisp |
| 978 | Solar Disc | Wings of gold with an eye in every feather and a gown cut from the night | not aimed at foes | crisp |
| 979 | Dawn Service | Dusk blue feathers with legs like embers and a bundle that is a piece of dawn | not aimed at foes | crisp |
| 980 | Sun Halo | Green glass with an eclipse in the lantern, and flowers that are small suns | not aimed at foes | crisp |

### Anubisath Sentinel · 8 of 8 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 989 | Obsidian Fist | An ibis of black glass with gold in the joints and light behind the feathers | runs up and strikes close | crisp |
| 990 | Stone Command | A mane of sunrise over a blue ridged face, and glyphs that come out of the mouth alight | goes to the middle | crisp |
| 991 | Gate Watch | Faience glaze with lotus drawn under it and flecks of star, and a crown of fire | not aimed at foes | flame |
| 992 | Inheritance | Alabaster with blue writing that moves, and a falcon for a lid | not aimed at foes | crisp |
| 993 | Burial Chamber | A painted coffin with a lit lid and linen that carries gold signs | not aimed at foes | flame, smoke |
| 994 | Stolen Years | Skin like dried plums with humps of glass that hold sand and hours | goes to the middle | crisp |
| 995 | Graven Memory | Crocodile, lion and river horse in one skin, with a mane that burns low | leaps in and strikes close | crisp |
| 996 | Silent Heir | Green reeds that become a page with letters still wet | steps through to the foe | crisp |

### Forsaken Apothecary · 8 of 8 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 1005 | Scalpel | A brass and green glass syringe with the head and the scalloped wings of a moth | circles in and strikes close | crisp |
| 1006 | Quick Dose | Three woodlice with church windows for plates and green lamps inside | not aimed at foes | crisp |
| 1007 | Antidote | A raccoon in violet dusk fur with star flecks and lit rings on the tail | not aimed at foes | tide |
| 1008 | Distillation | An archer fish in black and moonlight bands with fins of lit amber | not aimed at foes | smoke, tide |
| 1009 | Coagulant | A silkworm of shot silk that goes from blue to rose, with crescents on its back and gold light in the folds | not aimed at foes | crisp |
| 1010 | Smelling Salts | A skunk as black as a winter night with moonlight for stripes | not aimed at foes | smoke |
| 1011 | Purgative | A beluga with a whole sea inside its skin and light moving through the water in it | not aimed at foes | tide |
| 1012 | Preservative | An ant with a whole meadow kept in the amber on its back | not aimed at foes | crisp |

### Human Paladin · 8 of 8 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 1013 | Hammerfall | Folded steel with light along the folds and three candles burning on the helm | leaps in and strikes close | flame |
| 1014 | Vow of Iron | Blue enamel between gold wires and a train of iron with a gem in every eye | not aimed at foes | crisp |
| 1015 | Shelter | A hound built of dressed stone with a slate roof, a lit bell tower and coloured windows | not aimed at foes | crisp |
| 1016 | Hammer Oath | A cock in the colours of cooling steel, and they move over it | not aimed at foes | flame |
| 1017 | Unbroken Oath | White porcelain with a painted sea on it that has a tide, and gold in its cracks | not aimed at foes | crisp |
| 1018 | Swift Vow | A gazelle of dark green glass with moving wisps of wind inside and a gold line on its flank | not aimed at foes | crisp |
| 1019 | Solemn Vow | A dove with a body like a pearl and feathers that go from white to sunrise | not aimed at foes | crisp |
| 1020 | Black Vow | A throne of black oath stone with an eye in it and a sun going down behind its points | not aimed at foes | smoke |

Failed a check on the way and was changed: Swift Vow. The failed versions stay in `cast-checks.psv`.

### Night Elf Druid · 7 of 7 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 1021 | Briar Thorn | A porcupine of old bramble with sap going up its canes and roses along its back | goes under and comes up at the foe | crisp |
| 1022 | Windseed | A heron in the colours of early mist with bars that drift over its feathers | not aimed at foes | crisp |
| 1023 | Rainseed | An otter on its back with light of the river running through its brown fur | not aimed at foes | crisp |
| 1024 | Root and Claw | A panda with the moonlit shadow of bamboo moving over its pale fur and stars in the dark fur | not aimed at foes | crisp |
| 1026 | Swift Growth | A bean plant with light running up its veins and beans that glow through the husk | not aimed at foes | crisp |
| 1027 | White Stag | A moose of moonlit birch with a piece of night sky held in each antler | not aimed at foes | crisp |
| 1028 | Returning Spring | A cuckoo clock that is still a living tree with violet light in its year rings | not aimed at foes | crisp |

### Night Elf Sentinel · 8 of 8 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 1029 | Moon Glaive | A cheetah whose blue coat is a night sky, with moonlit spots that move through the fur | runs up and strikes close | motes, smoke |
| 1030 | Pinion | A hippogriff of storm cloud with silver light moving through the grey of its coat | leaps in and strikes close | smoke, static |
| 1031 | Silver Path | Two ermines of moonlit snow with frost running down their backs | charges through the row | frost |
| 1032 | Returning Crescent | A wheel of sunrise with coals under its brass and flame for a rim | goes to the middle | flame |
| 1033 | Moon Arc | A seal with moonlight in the folds of its wet pelt and a sheet of sea water that follows it | goes to the middle | tide |
| 1034 | Silver Trail | A snail whose shell is a piece of night sky with a line of moonlight winding into it | circles in and strikes close | motes |
| 1035 | Mirror Glaive | A fencer cut from ballroom mirrors with a lamplit evening still in every face | runs up and strikes close | crisp |
| 1036 | Waning Edge | A fan of silk dyed with a night sky, with stars that blink in it and a moon on each leaf | steps through to the foe | smoke |

Failed a check on the way and was changed: Moon Arc, Waning Edge. The failed versions stay in `cast-checks.psv`.

### Obsidian Destroyer · 6 of 8 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 1037 | Glass Shard | A trilobite of volcanic glass with lava still moving between its plates | goes to the middle | flame |
| 1038 | Void Siphon | A lamprey with wet black skin that has violet light in its veins and stars deep inside | goes to the middle | smoke |
| 1039 | Ebon Shell | A pangolin in lacquer scales with fire under the gold tips | not aimed at foes | crisp |
| 1040 | Null Sphere | A titan of night stone with stars and veins of gold in it, and a globe that has no surface, only a ring of torn light | lifts off over the middle | flame |
| 1041 | Dark Glass | A genie of night sky with threads of rose and blue light drifting up through him and stars in his arms | not aimed at foes | smoke |
| 1042 | Shard Storm | A manticore of six-sided basalt plates with fire burning in every joint and a mane of flame | goes to the middle | flame |
| 1043 | Basalt Heart | A pomegranate of cooled lava with fire in its cracks and seeds of clear red light | not aimed at foes | flame |
| 1044 | Void Current | A vampire in a cloak lined with blood light, with smoke at its hem | goes to the middle | smoke |

Failed a check on the way and was changed: Void Siphon, Null Sphere, Dark Glass, Basalt Heart, Void Current. The failed versions stay in `cast-checks.psv`.

### Orc Warlock · 7 of 8 ready

| Film | Cast | What is magical in the material | Path | Edge |
|---|---|---|---|---|
| 1045 | Ash Bolt | A salamander of warm ash with coals in its back and a plume of flame | goes to the middle | flame |
| 1046 | Dark Bargain | A ledger bound in old hide whose debts burn on the page | steps through to the foe | flame, smoke |
| 1047 | Wither | A hand of glory with green and violet fire on its fingertips and light under the wax | goes to the middle | flame, smoke |
| 1048 | Cut the Tether | An imp with embers in the cracks of its hide and an iron ball with green fire inside | goes to the middle | flame |
| 1049 | Unbound Curse | A wheelbarrow of black iron with claw marks that glow and a stone idol with words of light round it | stays | flame |
| 1050 | Soul Collar | A press of black wood with red fire in its grain and an ember imp on its screw | steps through to the foe | bloom, smoke |
| 1051 | Imp Relay | A contract folded into a dart with its words burning and an ember imp for a pilot | not aimed at foes | flame |
| 1052 | Fel Offering | A kettle of black iron with coals under it and a green brew that lights the rim | goes to the middle | smoke |

Failed a check on the way and was changed: Unbound Curse, Imp Relay. The failed versions stay in `cast-checks.psv`.

## Files

New, all by Two:

- `godot/scripts/SculptedTwo*.cs`, 62 files. One or two for each family, `Again` and `AgainDeep` for the casts that were built twice, and these shared ones: `Kit`, `Flesh`, `Solids`, `Plates`, `Living`, `Rig`, `Paint`, `Mending`, `Ground`, `Roads`, `Routes`, `Rims`, `RimList`, `StandIn`.
- `godot/shaders/two_*.gdshader`, one for each cast, one ground for each family and the three `two_hem_*`.
- `two_matter.py`, `two_matter.psv`, `two_depends.psv` and `test_two_matter.py` in `tools/roster-map/design/visuals`.
- `tools/sound/two_mix.py`.

Copied from the lead without a change: `CasterRoads.cs`, `EnchantedGround.cs`, `EnchantedKerbs.cs`, `EnchantedMatter.cs`, `EnchantedProbe.cs`, `SculptCarve.cs`, `SculptStand.cs` and their shaders.

Shared files with added lines: `SculptedScores.cs`, `SculptTour.cs`, `Valley.cs`, `register.py`, `cast-intent.psv`, `verify_cast.py`, `cast-checks.psv`, `PRODUCT-SPEC.md`, `tools/sound/spellcraft.py`, `tools/sound/spellcraft.psv`, `tools/cast_catalogue.py`.

## Recordings used

One lead recording per cast, all from the rows assigned to Two. No recording is used twice as a lead. Nobody has heard the mixes. Every sound note says what was measured.

| Family | Recordings in film order |
|---|---|
| Glade Keeper | vinehook-1, oathleaf-4, backwind-4, sap-4, soot-4, leaftear-1, sap-2, amberdoor-2 |
| Granite Watcher | slipshear-3, ambersplit-3, burrow-3, targlass-3, hardpack-4, summitfall-3, wetcap-3, jarseal-2 |
| Harvest Reaper | leafsteel-2, gratespill-1, cog-1, sapbill-1, oathleaf-2, leaftear-2, waxnoose-2, tornnight-3, snatch-3 |
| Hive Wasp | flint-3, blackquill-4, stonepunch-3, rotor-2, cautery-1, bramblefruit-1, ramjet-4, aureole-3, brassleaves-4 |
| Reef Turtle | sandgullet-3, seabrace-3, sunbrace-3, boat-1, sinews-2, eggsnap-3, rollscale-3, tidewall-1, soullocket-1 |
| Stone Gargoyle | wirefang-3, iris-3, rake-1, gibbet-3, calltimber-3, rainfork-1, trapdoor-3, nectarbell-4, pillarnail-2 |
| Alchemist Slime | wirefang-1, ventgas-2, hotpour-2, sinkwells-2, eggward-4, estuary-2, frothjaw-3, stormgap-1, ridgepass-3 |
| Dune Scorpid | sparkjaw-2, amberdoor-4, sandgullet-1, cog-3, redbore-4, urnskitter-3, pillarnail-3, brassleaves-3, bonefog-1, summitfall-4 |
| Hive Oracle | ionveil-2, ashscript-1, rotor-3, ambersplit-1, mooring-1, stonepunch-1, lash-1 |
| Moon Owl | hardpack-2, sap-1, nectarbell-1, knot-1, wetcap-2, goldhusk-2, claybow-4, windfrill-3, waxnoose-3, soot-1 |
| Reef Myrmidon | rake-4, brasspair-3, wraithrush-1, ironfist-1, gratespill-3, estuary-4, seabrace-1, fenwave-4, greatvent-2 |
| Sea Serpent | darkpin-4, bonefog-3, ramjet-1, snatch-1, boat-2, icepinch-1, summitfall-2, tidewall-2, nectarbell-2, cog-4 |
| Chimaera | lash-2, leafsteel-3, ventgas-4, frothjaw-1, arcticyell-3, greatvent-3 |
| Corsair | leaftear-3, wick-2, tornnight-4, trapdoor-1, line-2, firefront-2, boat-3, calltimber-2, ashscript-4, din-2 |
| Faerie Dragon | rotor-4, blackquill-3, amberdoor-1, wirefang-2, ionveil-3, threadgift-2, rollscale-4, webpit-4 |
| Farstrider | clan-1, splintermail-4, brasspair-2, aureole-2, lash-4, sunbrace-4, clan-4, windfrill-4, darkpin-3, splintermail-3 |
| Felhunter | fenclaw-3, trapdoor-4, threadgift-1, din-4, vinehook-2, hideclasp-3, orbitalmend-3, knot-2 |
| Goblin Shredder | claybow-2, redbore-3, hotpour-3, pour-2, rollscale-1, doublehoof-2 |
| Spellbinder | fenclaw-1, icepinch-2, jarseal-3, wetcap-1, soullocket-2, seabrace-4, icepinch-4, hideclasp-4, arcticyell-4 |
| Spellbreaker | flint-2, calltimber-4, dewdrop-2, threadgift-4, challenge-4, din-3, bramblefruit-2, vinehook-4, nectarbell-3, rankhook-1 |
| Sun Priest | ramjet-3, orbitalmend-4, solecho-3, lacquerwand-2, goldhusk-1, soot-3, oiltrace-2 |
| Anubisath Sentinel | sparkjaw-4, smallroar-1, stalk-2, solecho-1, lacquerwand-1, stride-1, icematch-3, blackquill-1 |
| Forsaken Apothecary | brassleaves-1, eggclock-2, solecho-4, palmsear-4, knot-4, bonefog-4, wraithrush-4, pour-3 |
| Human Paladin | coal-3, lacquerwand-3, smallroar-4, pyre-2, pour-1, backwind-3, line-3, ridgepass-4 |
| Night Elf Druid | webpit-1, greatvent-1, icematch-4, line-4, stutterfire-3, arcticyell-1, eggclock-4 |
| Night Elf Sentinel | screech-1, stride-4, lacquerwand-4, rankhook-2, challenge-2, goldhusk-4, urnskitter-4, eggclock-1 |
| Obsidian Destroyer | flint-4, sandgullet-2, stride-2, stride-3, none, challenge-3, coal-2, none |
| Orc Warlock | stutterfire-4, palmsear-2, cautery-4, rankhook-4, screech-4, pyre-1, none, cautery-3 |
