"""Author finite four-unit defenses with weekly deterministic gear, not player-scaled stats."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
rosters=[
 ["human-female-warrior-earth","dwarf-male-priest-light","troll-male-hunter-earth","night-elf-male-druid-earth"],
 ["orc-male-warrior-earth","human-male-paladin-light","dwarf-female-priest-light","troll-female-hunter-fire"],
 ["night-elf-female-druid-earth","dwarf-male-priest-light","tauren-male-shaman-water","human-female-warrior-water"],
 ["troll-male-hunter-earth","gnome-male-mage-water","dwarf-female-priest-light","undead-female-rogue-fire"],
 ["human-male-paladin-light","night-elf-male-druid-earth","tauren-female-shaman-water","undead-male-warlock-dark"]]
families=json.loads((root/'content/families/families.json').read_text())['families']
grades={m['id']:m.get('naturalGrade') or f['naturalGrade'] for f in families for m in f['members']}
# Resolve the catalogue's stable Night Elf spelling rather than inventing an alias.
for roster in rosters:
 for i,key in enumerate(roster):
  if key not in grades and key.replace('night-elf','nightelf') in grades: roster[i]=key.replace('night-elf','nightelf')
names=['Northshire Cadets','Valley Vanguard','Moonwell Wardens','Darkspear Pursuit','Dawnwatch Defenders',
       'Silverpine Veterans','Ironforge Bulwark','Gurubashi Challengers','Blackrock Contenders','Champions of the Ring']
rows=[]
for i in range(10):
 members=rosters[i%len(rosters)]
 grade=max(max(grades[m] for m in members),3+i//3)
 level=min(grade*10,25+i*5)
 rows.append(dict(index=i+1,name=names[i],members=members,grade=grade,level=level,gearStars=min(6,2+i//2),gearUpgrade=min(12,(i//2)*3),rating=850+(i+1)*75))
data=dict(schemaVersion=1,revision='alpha-arena-defenses-1',adaptationNote='Authored team roles and grade curves. Generated weekly equipment uses the same legal rolls, proficiencies, party leaders and set math as players. No hidden player-dependent scaling.',defenses=rows)
(root/'content/rules/arena-encounters.json').write_text(json.dumps(data,indent=2)+'\n')
print('Authored ten four-unit arena defenses.')
