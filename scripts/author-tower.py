"""Plan 100 authored progression tiers; rotate seven five-unit encounter themes monthly."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
themes=[
 ('iron','Iron and Thunder',['human-female-warrior-earth','orc-male-warrior-earth','tauren-male-shaman-water','human-male-paladin-water','troll-male-hunter-earth']),
 ('frost','The Frozen Gallery',['gnome-female-mage-water','gnome-male-mage-water','dwarf-female-priest-water','troll-female-hunter-water','night-elf-female-druid-water']),
 ('shadow','The Shadow Archive',['undead-male-warlock-dark','undead-female-warlock-dark','undead-male-rogue-dark','undead-female-rogue-dark','dwarf-male-priest-dark']),
 ('dawn','The Dawn Chorus',['human-male-paladin-light','human-female-paladin-light','dwarf-male-priest-light','dwarf-female-priest-light','night-elf-male-druid-light']),
 ('wild','The Verdant Labyrinth',['night-elf-male-druid-earth','night-elf-female-druid-earth','tauren-female-shaman-earth','troll-male-hunter-earth','troll-female-hunter-earth']),
 ('embers','The Ember Hall',['orc-male-warrior-fire','gnome-male-mage-fire','undead-male-warlock-fire','undead-female-rogue-fire','human-female-warrior-fire']),
 ('mirrors','The Mirror Chamber',['gnome-female-mage-water','gnome-female-mage-water','tauren-male-shaman-water','human-female-paladin-water','dwarf-female-priest-water'])]
rows=[]
boss_names=['The Iron Sentinel','Keeper of the Flame','The Soul Archivist','Guardian of the Stair','The Burning Shade','Master of Broken Mirrors','Warden of the Vault','The Last Ember','The Bound Magus','Echo of Medivh']
for i in range(1,101):
 grade=min(6,3+(i-1)//25)
 rows.append(dict(floor=i,grade=grade,level=min(grade*10,15+i//2),gearStars=min(6,1+(i-1)//20),gearUpgrade=min(12,((i-1)//20)*3),
   boss=('keeper' if i in [90,100] else ['giant','dragon','lich'][(i//10-1)%3] if i%10==0 else None),bossName=boss_names[i//10-1] if i%10==0 else None))
data=dict(schemaVersion=1,revision='alpha-tower-2-mode-audit',adaptationNote='Seven authored themes rotate monthly across all 100 Normal and Hard floors. Bosses reuse implemented Giant/Dragon/Lich/Keeper mechanics in Medivh-themed echoes. Grade, gear, scaling and rewards are provisional project curves, not claims about a specific Summoners War monthly lineup.',
 themes=[dict(id=i,name=n,members=m) for i,n,m in themes],floors=rows,normalStatScale=0.7,bossHealthMultiplier=3,bossAttackMultiplier=0.65,bossDefenseMultiplier=1.2,hardBaseScale=0.48,hardFloorGrowth=0.0015,
 normalBarrierBase=2,hardBarrierBase=3,barrierFloorsPerHit=50,bossAttackGrowthPercent=5,
 bossImmunities=['stun','freeze','sleep','provoke','silence','oblivion','continuousDamage','attackBarDecrease','attackBarAbsorb'])
(root/'content/rules/tower-encounters.json').write_text(json.dumps(data,indent=2)+'\n')
print('Authored 100 tower tiers, seven encounter themes, and ten boss floors.')
