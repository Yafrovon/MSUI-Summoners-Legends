# Unit sizes by family

Status: **applied on 19 December 2026 after Nico's go-ahead ("Apply the sizes").** The factors below are in [sizes.txt](../content/war/sizes.txt) and are provisional tuning. Nico asked for a size change per family or "leave as is": some units should be larger even if they clip slightly into a neighbour, with up to about twice the size and at most two and a half times for the largest. His anchors: the wolf, bear, human and scorpid are right and the murloc is a little too big.

## Before

Every unit was fitted into the same box: 1.86 units tall and at most 2.32 wide, whichever binds first (enemies 13% larger). So a murloc stood as tall as a human, and anything with wings or a long body was shrunk until its span fit, which left a wyvern or a crocolisk about 0.4 tall.

## What is applied

One factor per family in a data file, multiplying both limits of that box. 23 families stay as they are, 62 grow and 15 shrink. "Shown" is height × width in world units for the awakened form, measured from the model file at rest, so a spread wing or a tail counts toward the width. Party members stand about 1.9 apart, so a width over about 2.6 overlaps a neighbour.

| # | Family | Shown today | Change | Shown after | Note |
|---|---|---|---|---|---|
| 0 | Human Warrior | 1.86 × 1.14 | leave | 1.86 × 1.14 | Nico: good |
| 1 | Human Wizard | 1.86 × 0.65 | leave | 1.86 × 0.65 |  |
| 2 | Troll Magi | 1.86 × 0.84 | × 1.1 | 2.05 × 0.92 |  |
| 3 | Riverpaw Gnoll | 1.86 × 1.56 | leave | 1.86 × 1.56 |  |
| 4 | Dire Wolf | 1.23 × 2.32 | leave | 1.23 × 2.32 | Nico: good |
| 5 | Kobold Miner | 1.45 × 2.32 | × 0.85 | 1.23 × 1.97 | small folk |
| 6 | Murloc Tidecaller | 1.86 × 1.38 | × 0.8 | 1.49 × 1.10 | Nico: a little too big |
| 7 | Forest Bear | 1.40 × 2.32 | leave | 1.40 × 2.32 | Nico: good |
| 8 | Mine Spider | 0.75 × 2.32 | × 1.3 | 0.97 × 3.02 |  |
| 9 | Orc Raider | 1.86 × 1.24 | × 1.08 | 2.01 × 1.34 |  |
| 10 | Storm Harpy | 1.86 × 0.86 | leave | 1.86 × 0.86 |  |
| 11 | Bone Guard | 1.86 × 0.67 | leave | 1.86 × 0.67 |  |
| 12 | Feral Worgen | 1.86 × 1.30 | × 1.12 | 2.08 × 1.46 |  |
| 13 | Wind Spirit | 1.66 × 2.32 | × 1.1 | 1.82 × 2.55 |  |
| 14 | Felhound Keeper | 1.86 × 0.77 | × 1.2 | 2.23 × 0.93 |  |
| 15 | Dreadlord | 1.86 × 1.71 | × 1.4 | 2.60 × 2.40 |  |
| 16 | Dragon Guardian | 1.48 × 2.32 | × 1.9 | 2.81 × 4.41 | awakened dragon; Nico: big dragons larger |
| 17 | Naga Siren | 1.86 × 1.74 | × 1.2 | 2.23 × 2.08 |  |
| 18 | Jungle Stalker | 0.96 × 2.32 | × 1.15 | 1.11 × 2.67 |  |
| 19 | Ogre Brute | 1.86 × 1.44 | × 1.4 | 2.60 × 2.02 | ogre |
| 20 | Thorn Satyr | 1.86 × 1.51 | × 1.05 | 1.95 × 1.59 |  |
| 21 | Sunscale Raptor | 1.22 × 2.32 | × 1.2 | 1.46 × 2.78 |  |
| 22 | Defias Bandit | 1.86 × 1.14 | leave | 1.86 × 1.14 |  |
| 23 | Scarlet Inquisitor | 1.86 × 1.14 | leave | 1.86 × 1.14 |  |
| 24 | Bristleback | 1.64 × 2.32 | × 0.85 | 1.40 × 1.97 | a boar should not stand taller than the wolf |
| 25 | Reef Crab | 0.89 × 2.32 | × 1.15 | 1.03 × 2.67 |  |
| 26 | Stone Basilisk | 0.56 × 2.32 | × 1.8 | 1.01 × 4.18 | length sets the width |
| 27 | Carrion Kite | 0.41 × 2.32 | × 2 | 0.82 × 4.64 | wings set the width |
| 28 | Centaur Skirmisher | 1.86 × 1.50 | × 1.2 | 2.23 × 1.79 |  |
| 29 | Marsh Crocolisk | 0.41 × 2.32 | × 2 | 0.83 × 4.64 | length sets the width, so it is very low today |
| 30 | Grove Dryad | 1.86 × 1.38 | × 1.05 | 1.95 × 1.45 |  |
| 31 | Timbermaw | 1.86 × 1.43 | × 1.1 | 2.05 × 1.57 |  |
| 32 | Lost Banshee | 1.86 × 1.26 | leave | 1.86 × 1.26 |  |
| 33 | Jungle Silverback | 1.86 × 1.92 | × 1.25 | 2.33 × 2.40 |  |
| 34 | Brine Hydra | 1.47 × 2.32 | × 1.7 | 2.49 × 3.94 | hydra |
| 35 | Treant | 1.86 × 1.26 | × 1.4 | 2.60 × 1.76 |  |
| 36 | Grave Ghoul | 1.86 × 1.24 | leave | 1.86 × 1.24 |  |
| 37 | Quillboar Scout | 1.86 × 1.32 | × 0.95 | 1.77 × 1.25 |  |
| 38 | Highland Wyvern | 0.36 × 2.32 | × 2.5 | 0.91 × 5.80 | wings set the width, so the body is tiny today |
| 39 | Harvest Reaper | 1.86 × 1.45 | × 1.3 | 2.42 × 1.89 |  |
| 40 | Clockwork Walker | 1.86 × 2.23 | leave | 1.86 × 2.23 |  |
| 41 | Granite Watcher | 1.86 × 1.78 | × 1.3 | 2.42 × 2.31 |  |
| 42 | Cliff Giant | 1.86 × 1.66 | × 2 | 3.72 × 3.33 | giant |
| 43 | Cloud Serpent | 1.13 × 2.32 | × 1.6 | 1.81 × 3.71 |  |
| 44 | Reef Turtle | 1.27 × 2.32 | × 1.15 | 1.46 × 2.67 |  |
| 45 | Forest Grell | 1.86 × 1.57 | × 0.75 | 1.40 × 1.18 | small folk |
| 46 | Stone Gargoyle | 1.16 × 2.32 | × 1.4 | 1.62 × 3.25 |  |
| 47 | Glade Keeper | 1.86 × 1.26 | × 1.3 | 2.42 × 1.64 |  |
| 48 | Hive Wasp | 1.86 × 2.21 | × 0.9 | 1.67 × 1.99 |  |
| 49 | Hive Sentinel | 1.77 × 2.32 | × 1.15 | 2.03 × 2.67 |  |
| 50 | Sand Scarab | 1.21 × 2.32 | × 1.1 | 1.33 × 2.55 |  |
| 51 | Swarm Gladiator | 1.86 × 1.49 | × 1.25 | 2.33 × 1.87 |  |
| 52 | Hive Oracle | 1.86 × 1.20 | × 1.3 | 2.42 × 1.56 |  |
| 53 | Winged Battleguard | 1.86 × 1.62 | × 1.5 | 2.79 × 2.43 |  |
| 54 | Dune Scorpid | 1.36 × 2.32 | leave | 1.36 × 2.32 | Nico: good |
| 55 | Plains Kodo | 1.20 × 2.32 | × 1.8 | 2.15 × 4.18 | kodo |
| 56 | Thunder Lizard | 1.17 × 2.32 | × 1.8 | 2.11 × 4.18 | thunder lizard |
| 57 | Spineback | 0.98 × 2.32 | × 1.9 | 1.86 × 4.41 | large plated beast |
| 58 | Alchemist Slime | 1.19 × 2.32 | × 0.9 | 1.07 × 2.09 |  |
| 59 | Hive Grub | 0.70 × 2.32 | leave | 0.70 × 2.32 |  |
| 60 | Tunnel Worm | 0.14 × 2.32 | × 2 | 0.29 × 4.64 | check on screen: measured lying flat |
| 61 | Deep Snapper | 1.86 × 2.28 | × 0.85 | 1.58 × 1.93 |  |
| 62 | Grove Hippogryph | 0.81 × 2.32 | × 1.7 | 1.37 × 3.94 | wings set the width |
| 63 | Cave Bat | 0.36 × 2.32 | × 1.8 | 0.65 × 4.18 | wings set the width |
| 64 | Cinder Imp | 1.86 × 1.27 | × 0.7 | 1.30 × 0.89 | imp |
| 65 | Briar Champion | 1.86 × 1.62 | × 1.1 | 2.05 × 1.78 |  |
| 66 | Veil Dancer | 1.10 × 2.32 | × 1.5 | 1.65 × 3.48 |  |
| 67 | Plague Hound | 1.63 × 2.32 | × 0.85 | 1.39 × 1.97 |  |
| 68 | Wandering Shade | 1.86 × 1.04 | leave | 1.86 × 1.04 | check on screen |
| 69 | Restless Spirit | 1.86 × 2.17 | leave | 1.86 × 2.17 | check on screen |
| 70 | Stitched Horror | 1.86 × 2.30 | × 1.4 | 2.60 × 3.22 | abomination |
| 71 | Crypt Weaver | 1.67 × 2.32 | × 1.25 | 2.09 × 2.90 |  |
| 72 | Plague Walker | 1.86 × 0.67 | leave | 1.86 × 0.67 |  |
| 73 | Risen Watchman | 1.86 × 0.67 | leave | 1.86 × 0.67 |  |
| 74 | Hatchling | 1.86 × 2.17 | × 0.7 | 1.30 × 1.52 | whelp |
| 75 | Peak Drake | 1.48 × 2.32 | × 2 | 2.97 × 4.64 | drake; Nico: larger |
| 76 | Scale Warden | 1.48 × 2.32 | × 1.6 | 2.37 × 3.71 | dragonspawn; Nico: larger |
| 77 | Flame Channeler | 1.19 × 2.32 | × 1.5 | 1.78 × 3.48 |  |
| 78 | Tempest | 1.86 × 1.59 | × 1.3 | 2.42 × 2.07 |  |
| 79 | Earth Warden | 1.66 × 2.32 | × 1.3 | 2.15 × 3.02 |  |
| 80 | Sapling | 1.86 × 1.65 | × 0.85 | 1.58 × 1.40 |  |
| 81 | Ancient Protector | 1.86 × 1.66 | × 1.8 | 3.35 × 2.99 | ancient |
| 82 | Thorn Lasher | 1.23 × 2.32 | × 1.2 | 1.47 × 2.78 |  |
| 83 | Bog Giant | 1.86 × 1.56 | × 1.6 | 2.98 × 2.49 |  |
| 84 | Plainstrider | 1.86 × 1.41 | × 0.9 | 1.67 × 1.27 |  |
| 85 | Moon Owl | 0.41 × 2.32 | × 2 | 0.82 × 4.64 | wings set the width |
| 86 | Frostsaber | 1.02 × 2.32 | × 1.3 | 1.32 × 3.02 |  |
| 87 | Laughing Hyena | 1.55 × 2.32 | × 0.9 | 1.39 × 2.09 |  |
| 88 | Jungle Tiger | 0.96 × 2.32 | × 1.2 | 1.16 × 2.78 |  |
| 89 | Sea Serpent | 0.25 × 2.32 | × 2.5 | 0.63 × 5.80 | check on screen: measured lying flat |
| 90 | Reef Myrmidon | 1.86 × 1.34 | × 1.3 | 2.42 × 1.74 |  |
| 91 | Flamewalker | 1.86 × 1.09 | × 1.3 | 2.42 × 1.42 |  |
| 92 | Alpine Wendigo | 1.86 × 1.80 | × 1.45 | 2.70 × 2.61 |  |
| 93 | Cave Trogg | 1.86 × 1.38 | × 0.9 | 1.67 × 1.24 |  |
| 94 | Berserker | 1.86 × 1.68 | × 1.1 | 2.05 × 1.85 |  |
| 95 | Corsair | 1.86 × 1.08 | leave | 1.86 × 1.08 |  |
| 96 | Sun Priest | 1.86 × 0.58 | leave | 1.86 × 0.58 |  |
| 97 | Farstrider | 1.86 × 0.77 | leave | 1.86 × 0.77 |  |
| 98 | Spellbinder | 1.86 × 0.62 | leave | 1.86 × 0.62 |  |
| 99 | Spellbreaker | 1.86 × 0.80 | leave | 1.86 × 0.80 |  |

## Where it applies

- In a fight and in camp. The journal, roster, workshop and map show one unit in a frame and keep the plain fit.
- Named bosses and mid-bosses keep their own sizes.
- An enlarged unit on the enemy side is held to about three units tall, the room between its feet and the top of the view.
- A larger unit carries its name plate higher, to at most 2.9 above its feet.

## Not settled

- The "shown" figures are measured from the model at rest. Of the families marked "check on screen", the Tunnel Worm and the Sea Serpent were looked at and stand well: the worm arches up and the serpent is clearly visible. The Wandering Shade and the Restless Spirit keep their size and were not looked at.
- Thirty of the most-changed families were looked at once as party lead beside the murloc and the wolf. The other seventy, every family on the enemy side, five-unit lines and the camp were not looked at.
- Nico has not seen the sizes.
