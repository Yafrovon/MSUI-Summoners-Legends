# Starter weapons, repeat summoning, and battle levels — 2026-09-05

New recruits in all 25 armed families receive a real owned one-star Common +0 weapon, with no set, innate, or substats. Hunters receive bows, human fighters swords, orc fighters axes, rogues daggers, paladins hammers, and casters staves. The three animal families retain their natural attacks. Weapons use the existing gear stats, proficiency checks, hand attachments, and combat animations.

A one-time save migration equips existing unarmed claimed summons while preserving existing main-hand equipment and player progress. Unequipping after migration persists. Shrine-held recruits receive their weapon upon claiming; a full gear inventory blocks the claim atomically. Migration with a full gear inventory remains pending until space exists.

Standard and exclusive summon results expose SUMMON AGAIN with the same currency checks. Divination repeats through a newly paid choice. The button stays disabled during the ritual and after currencies run out. Reveal framing uses model bounds, and terrain snapping preserves portrait camera elevation. Collection inspection retains its own camera distance.

Battlefield badges now show the owned or encounter level, with antialiased round rims, an elemental center, and outlined white numbers. Battlefield creature name labels are removed. Enemy campaign levels come from authored creature data; dungeon levels match archived floor source data. Raid display tiers are explicitly authored as 40/50/60/70/80 and do not change existing raid stats.

Validation: 254 tests pass; Debug and Release builds pass; 28 schemas regenerated; content validation passes for 28 families, 24 chapters, 13 activities, and 90 dungeon floors. In-game audit: all 28 families and 11 boss actions pass, with all 25 armed families carrying an attached weapon and weapons restored after spell gestures. Consecutive summons, exhausted-currency disabling, creature framing, and real campaign level badges were checked in an isolated local profile.

See WEAPONS-SUMMONS-BADGES-EVIDENCE.json for evidence paths and APK checksum. Android package identity remains unchanged, so installation updates the existing game without clearing saves.

Pixel 8 update: version 0.4.0 installed successfully over Wi-Fi; all 8,492 transferred files verified. The original six summons, 9,700 gold, and RNG seed are preserved. A separate local copy of the actual Pixel save loads successfully and grants four starter weapons to its four armed characters. On-device visual verification awaits unlocking the phone; its screen was off and secure capture returned black.
