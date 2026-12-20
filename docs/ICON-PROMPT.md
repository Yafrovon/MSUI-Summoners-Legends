# Icon paintings for the support package

Status: **delivered on 19 December 2026.** Nico painted both sheets from this prompt. All 72 cells were checked against their moves and match, and the sheets are imported. The request is kept below as the record of which cell belongs to which move.

## What to deliver

- Two square PNG sheets, **`abilities-21.png`** and **`abilities-22.png`**, saved in `godot/art/abilities/`.
- Each sheet is a **6 × 6 grid of square tiles with no gaps other than a thin black seam**, the same as sheets 00 to 20. The existing sheets are 1254 × 1254 px (209 px a tile). Any square size divisible by 6 works.
- Tiles are read **left to right, top to bottom**, in the order of the lists below. The order matters: the game finds a move's icon by its cell.
- A sheet can arrive on its own. Tell me when one is in the folder and I will import it and check every cell against its move.

## Prompt

Paste this, then the 36 tile lines of one sheet.

```text
A single square image: a 6 by 6 grid of 36 square fantasy RPG ability icons, separated only by thin black seams, no outer margin.
Style: hand-painted digital fantasy game icons, rich saturated colour, thick painterly brushwork, dramatic rim light, each icon one bold
subject that fills its tile and reads at a glance when shown small. Dark, simple background behind each subject. Strong dark silhouette
and bright highlights in every tile, because the game re-tints each icon to its unit's element.
No text, no letters, no numbers, no borders, no frames, no UI, no watermark. Every tile a different subject. Keep every subject inside
its own tile with nothing crossing a seam.
Tiles, left to right, top to bottom:
```

Notes for a good result:

- If the generator drifts on a 36-tile grid, make each row of six as its own strip with the same prompt and join them. The cell order is what counts.
- Where a line names a creature (a kodo, a hyena, a basilisk), paint that creature, in the same style as sheets 00 to 20. The table under each list says which family and move a cell belongs to.
- Avoid floating weapons with no hand or context where the line does not ask for one.

## Sheet 21 · `abilities-21.png`

```text
1. Kodo horn blown above a line of dust trails
2. Two great hide drums struck by crossed bone mallets
3. Amber insect wing folded like a shield over a smaller figure
4. Ring of amber spears locked around a glowing core
5. Polished dragon scales turning a bolt back outward
6. Dragon egg cradled in clawed hands with a small flame inside
7. Ghostly bear claw raking above a carved totem
8. Carved bear totem holding a spirit flame in its hollow
9. Trident catching a blade and turning it aside in a spray
10. Wall of coral shields with a wave standing behind it
11. Two great fists pounding a broad chest with shock rings
12. Silverback on a branch with one arm raised over the troop
13. Round mirrored shield bouncing a spell bolt back
14. Dome of pale light pinned by a planted glaive
15. Great branch bending over a small sapling as a roof
16. Glowing seed inside a split trunk wrapped in roots
17. Thorned vine armor with a broken arrow bouncing off
18. Banner bearing a rose raised over a ring of thorns
19. Overlapping chitin plates forming a curved wall
20. Honeycomb dome with a single bright eye at its centre
21. Four hooves in full stride over streaking ground lines
22. Curled ram horn blown with banners streaming behind
23. Sharp eagle eye with a glint above an arrowhead
24. Hunting horn and a green pennant over crossed arrows
25. Hyena jaws snapping at a hand that reached too close
26. Three laughing hyena heads howling in a ring
27. Ship's bell ringing above a spinning helm wheel
28. Squeezebox and a tankard under a skull pennant
29. Clenched fist wreathed in red vapour before bared tusks
30. Tattered red banner on a spiked pole over crossed axes
31. Curling current sweeping small fish forward
32. Three wind streaks pushing a feather ahead
33. Open shell with rippling song rings and sharp notes
34. Pine sprig staying green inside a ring of falling leaves
35. Ring of standing stones under a dome of leaves and light
36. Hippogryph head screeching upward with bright feather rays
```

| Cell | Row, column | Family | Move | What the move does |
|---:|---|---|---|---|
| 1 | 1, 1 | Plains Kodo | Stampede Call | allies' skills ready sooner |
| 2 | 1, 2 | Plains Kodo | Thunder Drums | party attack and speed up |
| 3 | 1, 3 | Winged Battleguard | Wing Guard | defends the weakest ally |
| 4 | 1, 4 | Winged Battleguard | Amber Phalanx | party cannot fall for a turn |
| 5 | 1, 5 | Scale Warden | Mirror Scales | party reflects damage |
| 6 | 1, 6 | Scale Warden | Brood Oath | an ally rises again if it falls |
| 7 | 2, 1 | Timbermaw | Spirit of the Claw | party critical damage up |
| 8 | 2, 2 | Timbermaw | Ancestor Totem | an ally rises again if it falls |
| 9 | 2, 3 | Reef Myrmidon | Trident Parry | party counterattacks |
| 10 | 2, 4 | Reef Myrmidon | Tidal Phalanx | party cannot fall for a turn |
| 11 | 2, 5 | Jungle Silverback | Pounding Fists | party critical damage up |
| 12 | 2, 6 | Jungle Silverback | King of the Canopy | party attack and speed up |
| 13 | 3, 1 | Spellbreaker | Spell Reflection | party reflects damage |
| 14 | 3, 2 | Spellbreaker | Null Field | party cannot fall for a turn |
| 15 | 3, 3 | Ancient Protector | Sheltering Bough | defends the weakest ally |
| 16 | 3, 4 | Ancient Protector | Heartwood Seed | an ally rises again if it falls |
| 17 | 3, 5 | Briar Champion | Briar Mail | party reflects damage |
| 18 | 3, 6 | Briar Champion | Rose Banner | party attack and speed up |
| 19 | 4, 1 | Hive Sentinel | Carapace Wall | defends the weakest ally |
| 20 | 4, 2 | Hive Sentinel | Hive Mind | party cannot fall for a turn |
| 21 | 4, 3 | Centaur Skirmisher | Gallop | allies' skills ready sooner |
| 22 | 4, 4 | Centaur Skirmisher | War Horn | party attack and speed up |
| 23 | 4, 5 | Farstrider | Eagle Eye | party critical damage up |
| 24 | 4, 6 | Farstrider | Ranger's Call | party attack and speed up |
| 25 | 5, 1 | Laughing Hyena | Snap Back | party counterattacks |
| 26 | 5, 2 | Laughing Hyena | Mad Chorus | party attack and speed up |
| 27 | 5, 3 | Corsair | All Hands | allies' skills ready sooner |
| 28 | 5, 4 | Corsair | Sea Shanty | party attack and speed up |
| 29 | 5, 5 | Orc Raider | Blood Fury | party critical damage up |
| 30 | 5, 6 | Orc Raider | Warlord's Banner | party attack and speed up |
| 31 | 6, 1 | Murloc Tidecaller | Rip Current | allies' skills ready sooner |
| 32 | 6, 2 | Wind Spirit | Tailwind | allies' skills ready sooner |
| 33 | 6, 3 | Naga Siren | Siren Song | party critical damage up |
| 34 | 6, 4 | Grove Dryad | Evergreen | party buffs last longer |
| 35 | 6, 5 | Glade Keeper | Sacred Grove | party takes no damage for a turn |
| 36 | 6, 6 | Grove Hippogryph | Skyward Cry | party critical damage up |

## Sheet 22 · `abilities-22.png`

```text
1. Ghostly hand holding a lit lantern over a gravestone
2. Tree rings widening outward from a small green shoot
3. Owl eyes under a crescent moon with a long shadow
4. Sun disc above a circle of golden light on the floor
5. Voodoo doll stamped with a glowing sigil
6. Web strands plastered across a pair of eyes
7. Felhound tendrils drinking glowing orbs
8. Horned shadow hand closing over a fading face
9. Pan pipes blowing sour notes that cross out a rune
10. Red-hot iron sigil pressed into parchment
11. Basilisk eye with a slit pupil turning an eye to stone
12. Screaming ghost mouth with letters drifting away
13. Small hand flinging sparkling dust at an eye
14. Insect claws lifting glowing tokens into a honeycomb
15. Scorpion tail leaving a glowing puncture mark
16. Bubbling flask with a lit fuse for a cork
17. Swollen grub glowing from within and about to pop
18. Silk veil drawn across a pair of lips
19. Shadow figure dissolving into drifting smoke letters
20. Webbed egg sac pulsing with small lights
21. Rotting hand smearing out a glowing ward
22. Flower bud bursting into a cloud of yellow pollen
23. Cracked ember stone glowing in a ring of ash
24. Open hand snuffing a spell sigil between its fingers
25. Harpy beak shrieking jagged rings at an eye
26. Dragon claw print burning on a shield
27. Hydra head spitting acid that eats through a plate
28. Serpent coiling inside thick mist over an eye
29. Lightning sigil crackling on a scaled hide
30. Small burning handprint on a wall
31. Tiny dragon snout puffing a ball of smoke
32. Mountain peak with a candle flame guttering out
33. Finger touching a rune that catches fire
34. Still circle at the centre of a spiral storm
35. Serpent tail slapping a sheet of spray at an eye
36. Padlock closed through a floating rune ring
```

| Cell | Row, column | Family | Move | What the move does |
|---:|---|---|---|---|
| 1 | 1, 1 | Restless Spirit | Unfinished Business | an ally rises again if it falls |
| 2 | 1, 2 | Sapling | Slow Growth | party buffs last longer |
| 3 | 1, 3 | Moon Owl | Moonlit Watch | party buffs last longer |
| 4 | 1, 4 | Sun Priest | Hallowed Ground | party takes no damage for a turn |
| 5 | 1, 5 | Troll Magi | Voodoo Brand | brands one foe to take more damage |
| 6 | 1, 6 | Mine Spider | Blinding Silk | blinds one foe |
| 7 | 2, 1 | Felhound Keeper | Mana Feast | steals the enemy's buffs |
| 8 | 2, 2 | Dreadlord | Mind Fog | switches a foe's passive off |
| 9 | 2, 3 | Thorn Satyr | Mocking Pipes | blocks the enemy's buffs |
| 10 | 2, 4 | Scarlet Inquisitor | Heretic's Brand | brands one foe to take more damage |
| 11 | 2, 5 | Stone Basilisk | Stone Gaze | blinds one foe |
| 12 | 2, 6 | Lost Banshee | Wail of Forgetting | switches a foe's passive off |
| 13 | 3, 1 | Forest Grell | Mischief Dust | blinds one foe |
| 14 | 3, 2 | Hive Oracle | Hive Tithe | steals the enemy's buffs |
| 15 | 3, 3 | Dune Scorpid | Marking Sting | brands one foe to take more damage |
| 16 | 3, 4 | Alchemist Slime | Volatile Flask | plants a bomb on every foe |
| 17 | 3, 5 | Hive Grub | Bloat Burst | plants a bomb on every foe |
| 18 | 3, 6 | Veil Dancer | Veil of Silence | blocks the enemy's buffs |
| 19 | 4, 1 | Wandering Shade | Fading Memory | switches a foe's passive off |
| 20 | 4, 2 | Crypt Weaver | Egg Sac | plants a bomb on every foe |
| 21 | 4, 3 | Plague Walker | Festering Touch | blocks the enemy's buffs |
| 22 | 4, 4 | Thorn Lasher | Pollen Burst | blinds one foe |
| 23 | 4, 5 | Flamewalker | Smolder Mine | plants a bomb on every foe |
| 24 | 4, 6 | Human Wizard | Counterspell | blocks the enemy's buffs |
| 25 | 5, 1 | Storm Harpy | Blinding Screech | blinds one foe |
| 26 | 5, 2 | Dragon Guardian | Dragon's Mark | brands one foe to take more damage |
| 27 | 5, 3 | Brine Hydra | Corroding Spit | brands one foe to take more damage |
| 28 | 5, 4 | Cloud Serpent | Mist Veil | blinds one foe |
| 29 | 5, 5 | Thunder Lizard | Static Charge | brands one foe to take more damage |
| 30 | 5, 6 | Cinder Imp | Scorch Mark | brands one foe to take more damage |
| 31 | 6, 1 | Hatchling | Smoke Puff | blinds one foe |
| 32 | 6, 2 | Peak Drake | Breathless Height | blocks the enemy's buffs |
| 33 | 6, 3 | Flame Channeler | Ember Touch | brands one foe to take more damage |
| 34 | 6, 4 | Tempest | Eye of Calm | blocks the enemy's buffs |
| 35 | 6, 5 | Sea Serpent | Brine Spray | blinds one foe |
| 36 | 6, 6 | Spellbinder | Spell Lock | blocks the enemy's buffs |
