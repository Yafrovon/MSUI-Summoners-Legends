# Armor register

**Design reservations for review.** The item list is the source for outfit planning. No changes to equipped characters, drops, player items or saves. Appearance and combat stats stay independent. [Outfit recipes](armor-plan.psv) control the items. [Movement briefs](humanoid-gear.psv) describe the intended pose and role. [Model plan](model-plan.psv) controls candidate bodies. If a sketch conflicts with an item, evaluate the registered item first.

## How many humanoids fit?

The local vanilla client lists 36 class sets across T1, T2, T2.5 and T3. Counting the exact helmet and left/right shoulder model paths before any recolor gives **31 distinct combinations**. Fourteen are reserved below, leaving **17 unclaimed combinations**. These are candidates for testing. Some may fail fit or look too similar in-game. A family also needs a distinct starting outfit, equipment fit and a tactical job. This is a limit on how many families can draw from this pool. A well-composed dungeon, crafted or faction ensemble may support another family on its own merits.

Each T2.5 column entry shares its reservation with the other classes of its armor type. The [nine Ahn'Qiraj sets](https://www.icy-veins.com/wow-classic/tier-2-5-sets) fall into cloth, leather, mail and plate by the client's actual model names. Conqueror and Avenger consume the same plate silhouette. T0 and T0.5 are excluded, including their head and shoulder models under other item names.

| Source class | T1 | T2 | T2.5 shared by armor type | T3 |
|---|---|---|---|---|
| Warrior | Might · Human Warrior | Wrath · Orc Raider | Plate · Dwarf Shieldbreaker | Dreadnaught |
| Paladin | Lawbringer | Judgement · Human Paladin | Plate · already reserved | Redemption |
| Hunter | Giantstalker · Troll Headhunter | Dragonstalker · Night Elf Sentinel | Mail | Cryptstalker |
| Shaman | Earthfury · Tauren Shaman | Ten Storms · Tauren Spiritwalker | Mail | Earthshatterer · Troll Witch Doctor |
| Mage | Arcanist · Human Wizard | Netherwind · Troll Magi | Cloth | Frostfire |
| Priest | Prophecy | Transcendence | Cloth | Faith |
| Warlock | Felheart | Nemesis · Orc Warlock | Cloth | Plagueheart · Forsaken Apothecary |
| Druid | Cenarion | Stormrage · Night Elf Druid | Leather | Dreamwalker |
| Rogue | Nightslayer | Bloodfang | Leather | Bonescythe |

## Admission rules

1. Reserve the **look globally** for a single family, including across races, sexes, elements and forms. For the Scarlet Monastery trio only, use the shared uniform rule below. A race-specific helm suffix, alternate texture or color does not produce a new design. All five elements share the family reservation. Keep it when a family is temporarily disabled.
2. Start with a coherent lower-level suit. Use one raid set as the main awakened look when it suits the job. For an accessible three-star, try a non-tier dungeon suit. A high star count cannot rescue a weak silhouette. Never spend another family's signature shoulders to patch a gap.
3. Use one recognizable source for the torso and related pieces. Record each addition by item ID and explain what it contributes. Missing slots are intentional until a fit test. Check the baked outfit underneath for unwanted leftovers. Enforce different visible helmets and shoulders even for unrelated item names. Keep a bare head or shoulder if it better suits the job.
4. Review the actual client model at summoning distance, in a full party, at idle and during its characteristic attack. Compare siblings of the same race and other races doing the same job with effects and labels off. Confirm the silhouette still reads after our recoloring. Verify ears, horns, hair, off-hand, weapon path and camera framing. Record the comparison and evidence with the family before approval.
5. A new family waits if no suitable pair of outfits is available. Fixed NPC bodies such as the current high elf rigs need their own attachment and body review before joining this register. The current scan covers the 18 candidates on standard character rigs and two proposed reserves. Any later trophy outfit needs its own reviewed reservation before use.

## Scarlet Monastery trio

See [Scarlet roles and grades](SCARLET.md) for the natural stars and proposed sleep, rescue and protection mechanics. Shared dungeon equipment is intentional here. A monastery uniform can cross these three families. Keep the class tier reservations global. Identity comes from the character's job, weapon, stance and characteristic move. The proposed base uniforms reuse four Scarlet chain pieces. The awakened references come from the local NPC appearances and equipped weapon records. Loot and NPC equipment can differ.

| Planned family | Reference | Entry / display | Moment to test |
|---|---|---|---|
| Scarlet Inquisitor | High Inquisitor Whitemane | 3977 / 2043 | Light raises the staff to channel a rescue. Wind sweeps it across the enemy line. Dark points it at one foe. |
| Scarlet Champion | Herod | 3975 / 2041 | One right shoulder and a two-handed axe. A planted foot and wide wind-up announce a whirlwind. |
| Scarlet Commander | Scarlet Commander Mograine | 3976 / 2042 | Tabard, broad shoulders and a two-handed mace. Guard a channeling ally to buy time for the cast. |

Whitemane is the proposed female fit reference for the existing Inquisitor. The earlier model survey and live kit still use a male caster. The Champion and Commander are candidates outside the 150 until roster slots are selected. No change to the live kits. The three should also work separately. Test the Commander with other channeling allies and the Inquisitor without the Commander.

Use a verified monastery source when extending the exception. The registry accepts the three NPC records and the reviewed item list in `armor.py`. Check `overlaps` for shared features. Other families cannot borrow the trio's registered items. The `npc_reference` table records provenance, and `wardrobe` shows a null item for display-only equipment. A negative internal piece key encodes a display and slot. Never ship that internal key as an item ID.

## Other exceptions

- Dwarf Rifleman gets Bloodmail Regalia from Scholomance with Watchman Pauldrons. Leave the face open and check the aiming pose with the stock against the shoulder.
- Defias Bandit gets the five Defias Leather pieces and the distinctive red mask. Shadoweave Mask uses the same helmet model. The Orc Warlock starts bareheaded.
- Gnome Tinker moves from a Dusky leather work suit with goggles to Wicked Leather with a control cap. Review it alongside the turret.

## Maintaining the register

Edit `armor-plan.psv` to change reservations. A number is an item entry, an @ prefix selects visible set armor, and an npc prefix resolves the specified encounter's clothing and weapon. The name and fit identify a family and the target race and sex for head meshes. The IDs refer to the local client and world snapshot. Store only the recipes and tools in version control. Keep local DBCs and generated databases out of publication.

From the repository root, with the player-provided vanilla client and local world export available, run the following commands. Use a new output path each time. The optional arguments `--client` and `--world` override the local defaults.

```powershell
dotnet build tools/armor-scan/ArmorScan.csproj -c Release
python tools/roster-map/design/armor.py _work/armor-review/review-next.sqlite
```

The scanner uses the same race and sex suffixes as the gear importer. It requires exact model paths without another race's fallback. The builder checks base and awakening ownership together. Outside the monastery exception, duplicate set, display, torso texture tuple, helmet or shoulder mesh fails the build. Wrong fit and missing requested meshes always fail. Only declared pieces count. This checks source paths and identities. Mesh geometry, texture fit, rigging and appearance still require visual review.

```sql
SELECT name, form, label, recipe FROM outfits ORDER BY name, form DESC;
SELECT tier, profession, label, state, owner FROM availability ORDER BY profession, tier;
SELECT count(DISTINCT look) FROM availability WHERE state='Unclaimed';
SELECT owner, form, slot, item, name, display FROM wardrobe
WHERE owner LIKE 'Scarlet%' ORDER BY owner, form DESC, slot;
```
