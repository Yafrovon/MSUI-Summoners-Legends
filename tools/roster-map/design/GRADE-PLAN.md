# Natural grades for 150 families

**Proposal for review** · The game and the original Family Atlas still use the earlier grades. Use a family default and five explicit member grades where siblings diverge. See the [Scarlet plan](SCARLET.md) for the mixed-grade scenario. The table below describes the earlier uniform-grade comparison. A monster's natural grade is its starting point and acquisition tier. Promotion to six stars must not erase the value of a good low-grade specialist.

## What the export shows

The local [SWARFARM snapshot](https://swarfarm.com/api/v2/monsters/) contains 836 obtainable base members after excluding material units and awakened forms. Count by natural stars at awakening level zero. Include the 46 members without an awakening path. The first-awakening sheet alone omits 25 of the 29 one-stars. Of 177 family IDs, 32 span multiple grades. Member shares give the cleanest comparison with our five equally represented elements. This is an inventory comparison with one game. It includes special acquisition sources and says nothing about pull rates.

| Grade | SW members | SW share | Live families | Old plan, all 150 | Revised live group | Revised additions | New total | New members |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| 1★ | 29 | 3.5% | 6 | 6 | 6 | 0 | 6 | 30 |
| 2★ | 68 | 8.1% | 27 | 34 | 12 | 2 | 14 | 70 |
| 3★ | 172 | 20.6% | 36 | 54 | 30 | 9 | 39 | 195 |
| 4★ | 269 | 32.2% | 26 | 44 | 29 | 20 | 49 | 245 |
| 5★ | 298 | 35.6% | 5 | 12 | 23 | 19 | 42 | 210 |

I would give a little more space to the accessible three- and four-star pools than a direct proportional match. The proposed upper grades account for 91 of 150 families, up from 56. The six current one-star families are enough. Forty-nine existing families and 31 of the designs would change grade.

## Design expectations

- **1★** Short-lived early helpers and evolution material. Keep readable basic attacks. Limit their ability to combine control, speed and damage. Review Plainstrider's consecutive delays before tuning raw stats. Keep existing discoveries and investment intact.
- **2★** Early healers, straightforward damage and reliable protection. A few specialists can stay valuable. Preserve Wind Dire Wolf and Water Murloc Tidecaller alongside Fire Human Warrior at 3★.
- **3★** Accessible answers to common problems. Dwarf Rifleman should be worth building for heal interruption. Keep a route to cleanse, strip, defense break and sustain without a rare pull.
- **4★** Team-defining specialists with a limitation the opponent can exploit. Goblin Shredder moves up for its shield-breaking sweep and extra recovery turn. Faerie Dragon rewards careful timing against debuffers.
- **5★** A distinctive combat decision, signature presentation and a credible counter. Core Hound protects two targets and makes the attacker choose how to distribute hits. Each proposed promotion needs a similar justification before it ships. A higher grade alone does not make an existing kit worth chasing.

## Creature bodies and humanoid equipment

The [model reservations](model-plan.psv) use the original family name for lookup. The proposed identity may change. Dragon Whelp and Hatchling mean the same young dragon. Reserve `dragonwhelp` exclusively for that family. The adult Dragon Guardian must start on an adult body. Awakening should develop an already recognizable identity.

Creatures keep exclusive bodies, including their awakened and trophy forms. Humanoids with interchangeable equipment may share a race model. Compare the [humanoid briefs](humanoid-gear.psv) at battle distance, first base against base and then awakened against awakened. The four shared survey model keys are humanmale, trollmale, orcmale and dwarfmale. The two Tauren use different candidates in this plan but follow the same gear test. Both could use the same race model if the gear and animation pass.

Hide the names, stars, elemental coloring and spell effects. Check stance, silhouette, weapon use and combat purpose. Match each awakened figure back to its base family, then compare the two families at idle and during a basic attack. Inspect equipment for clipping. Where only rank or faction identifies a variation, treat it as an outfit. These are art briefs awaiting visual review.

The three values, where present, represent base, awakened and trophy in order. A single value proposes the family body pending art review. The survey found motion sets for all reserved displays in 138 families. Eleven require extraction, including the proposed Storm Revenant, and Wisp has partial motion coverage. Motion availability does not establish gear compatibility. No live assets or saves have changed.

## Size, maturity and the first reveal

Judge the **unawakened** creature at the summon camera and the ordinary battle camera. Hide the stars, nameplate and reveal fireworks. Would someone recognize an exceptional creature, an adult predator or an ordinary juvenile? Compare its stance and movement with the closest family. Size and maturity count, while scale alone never earns a promotion. Do not inflate an ordinary model to fill a grade quota.

| Family | Proposed | Reason or approval condition |
|---|---:|---|
| Hatchling | 3★ | The ordinary dragon whelp. Keep the juvenile proportions and small flame attacks. This is a step up from the live 2★. |
| Flame Channeler | 3★ | A larger rank-and-file dragonspawn caster. The body is large but the job is common. |
| Peak Drake | 4★ | An adult flying attacker. Show its dive and wingspan before using any spell effects. |
| Scale Warden | 4★ | Armored dragonspawn. The pike and shield stance should distinguish it from the common caster. |
| Dragon Guardian | 5★ conditional | Replace base display 10007, a whelp, with an adult dragon before approving the grade. The local survey found motion sets for adult `dragon` displays 2719, 7806, 13992 and 15366. Test 2719 first. Check the rig, silhouette, framing and contrast with awakened 11460 and trophy 11380 in motion. |
| Frost Wyrm | 5★ | A fully grown skeletal dragon. Preserve the contrast with the living drake at the same camera distance. |
| Faerie Dragon | 4★ conditional | A distinct small species, with butterfly wings and a phase dodge. Show the wing pattern and a brief phase shift on the base form. If it reads like a recolored whelp, use 3★ or redesign. |
| Cloud Serpent, Moon Owl, Jungle Tiger | 3★ | Ordinary wind serpent, owl and tiger bodies. Do not promote them for a magical name or elemental tint. |

For any small 4★ or 5★, record **what makes it visibly rare before awakening** and **what it uniquely does in combat**. For example, a 4★ Gnome Tinker should arrive with a working deployable turret that visibly joins an ally's attack. If the only distinction is a brighter aura or higher coefficient, lower the grade. A familiar humanoid requires the same care with equipment, posture and specialty. Review these conditions before enabling a drop.

## Release checks

1. Review the proposals individually against current kits and previews. Protect starter and guaranteed grants. Check rarity gates, enemy and recruit references, journal sources, fusion or evolution requirements, fourth slots and early team coverage. Keep member IDs and owned progress stable.
2. Preserve the current grade-first scroll draw while testing. Arcane and Lunar each roll 1% for a five-star. For the uniform-grade baseline with 42 equally likely five-star families, a specific family on either scroll averages one per 4,200 pulls before selecting an element. A specific Arcane element averages one per 12,600 pulls. Test rotating focus or earned selection and universal skill-up supply before accepting that dilution. A mean is no guarantee.
3. Re-run progression at natural grade and competitive builds at equal investment. Test one-stars separately from intended long-term units. Inspect repeat control, turn denial and healer stacking. The previous arena results reflect the previous kits.
4. First production batch in this proposal is Great Stag 2★, Dwarf Rifleman 3★, Goblin Shredder 4★, Faerie Dragon 4★ and Core Hound 5★. Review all five elements before carrying the pattern into the remaining 45.

## Family assignments

The number in parentheses is the earlier natural grade where it differs. Use the optional [SQLite review script](grade-review.sql) on a connection to the original atlas. It creates a temporary view for that connection only and changes no source rows.

### 1★ · 6 families

**Existing** · Hive Grub, Kobold Miner, Mine Spider, Plague Walker, Plainstrider, Risen Watchman

### 2★ · 14 families

**Existing** · Alchemist Slime, Carrion Kite, Cave Bat, Cave Trogg, Defias Bandit, Dire Wolf, Murloc Tidecaller, Quillboar Scout, Reef Crab, Riverpaw Gnoll, Sand Scarab, Sapling

**Proposed additions** · Great Stag, Silithid Drone

### 3★ · 39 families

**Existing** · Alpine Wendigo, Bone Guard (2★), Bristleback (2★), Centaur Skirmisher, Cinder Imp (2★), Cloud Serpent, Corsair, Deep Snapper, Dune Scorpid (2★), Flame Channeler, Forest Bear, Forest Grell (2★), Grave Ghoul (2★), Harvest Reaper, Hatchling (2★), Hive Wasp (2★), Human Warrior, Jungle Stalker, Jungle Tiger, Laughing Hyena (2★), Marsh Crocolisk (2★), Moon Owl, Orc Raider, Plague Hound (2★), Plains Kodo, Reef Turtle (2★), Spineback, Sunscale Raptor (2★), Thorn Lasher (2★), Tunnel Worm (2★)

**Proposed additions** · Dwarf Rifleman, Goblin Sapper, Mountain Ram (2★), Skeletal Mage (2★), Sporeling (2★), Troll Headhunter, Tuskarr, Voidwalker (2★), Wisp (2★)

### 4★ · 49 families

**Existing** · Berserker, Bog Giant (3★), Briar Champion (3★), Cliff Giant, Clockwork Walker, Crypt Weaver (3★), Felhound Keeper, Granite Watcher (3★), Grove Dryad, Highland Wyvern (3★), Hive Sentinel, Jungle Silverback (3★), Ogre Brute (3★), Peak Drake, Reef Myrmidon (3★), Restless Spirit (3★), Scale Warden, Spellbinder, Stitched Horror, Stone Basilisk (3★), Stone Gargoyle (3★), Storm Harpy (3★), Swarm Gladiator, Thorn Satyr (3★), Thunder Lizard, Timbermaw (3★), Treant (3★), Veil Dancer, Wandering Shade (3★)

**Proposed additions** · Arakkoa, Arcane Devourer (3★), Bone Golem (3★), Centaur Windcaller (3★), Dragonhawk, Dwarf Shieldbreaker (3★), Faerie Dragon, Felhunter (3★), Forsaken Apothecary (3★), Gnome Tinker (3★), Goblin Shredder (3★), Gryphon (3★), Mammoth, Nether Ray (3★), Night Elf Sentinel (3★), Ogre Magus, Pterrordax (3★), Troll Witch Doctor (3★), Warp Stalker, Water Elemental (3★)

### 5★ · 42 families

**Existing** · Ancient Protector, Brine Hydra (4★), Dragon Guardian, Dreadlord, Earth Warden (3★), Farstrider (3★), Feral Worgen (3★), Flamewalker (4★), Frostsaber (4★), Glade Keeper, Grove Hippogryph (4★), Hive Oracle, Human Wizard (4★), Lost Banshee (4★), Naga Siren (4★), Scarlet Inquisitor (3★), Sea Serpent (3★), Spellbreaker (4★), Sun Priest (4★), Tempest (4★), Troll Magi (4★), Wind Spirit (4★), Winged Battleguard (4★)

**Proposed additions** · Anubisath Sentinel, Chimaera, Core Hound, Devilsaur (4★), Doomguard (4★), Ethereal (4★), Frost Wyrm, Human Paladin (4★), Infernal (4★), Magnataur, Necromancer (4★), Night Elf Druid (4★), Obsidian Destroyer, Orc Warlock (4★), Phoenix, Sea Giant (4★), Tauren Shaman (4★), Tauren Spiritwalker (4★), Void Terror (4★)
