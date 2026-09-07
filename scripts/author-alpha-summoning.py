"""Versioned summon availability and opening roster; no runtime/profile writes."""
import copy
import json
from pathlib import Path
root = Path(__file__).resolve().parents[1] / 'content'
path = root / 'rules/summoning.json'
rules = json.loads(path.read_text(encoding='utf-8-sig'))
rules['revision'] = 'alpha-summoning-2-reference-rates-project-pity'
rules['pools'] = rules['pools'][:3]
recruitment,mystical,ld = rules['pools']
recruitment['grades'] = [dict(grade=1,weight=7410),dict(grade=2,weight=2460),dict(grade=3,weight=130)]
recruitment['tuningNote'] = 'SWARFARM log estimate 74.1/24.6/1.3; https://elliabot.neocities.org/game_mechanics/summoning/.'
mystical['enabled'] = True
mystical['tuningNote'] = 'Reference 91.5/8/0.5; project shared ordinary/elemental hard pity400, no duplicate protection.'
ld['enabled'] = True
ld['grades'] = [dict(grade=3,weight=9365),dict(grade=4,weight=600),dict(grade=5,weight=35)]
ld['tuningNote'] = 'Reference 93.65/6/0.35 (corrected earlier prototype 94/5.65); separate project pity500. https://elliabot.neocities.org/game_mechanics/summoning/.'
for element in ['fire','water','earth']:
    pool=copy.deepcopy(mystical);pool.update(id=element+'-scroll',displayName=element.capitalize()+' Summoning',materialId=element+'-scroll',elements=[element])
    rules['pools'].append(pool)
for name,title,bands,elements in [
 ('legendary','Legendary Summoning',[(4,9350),(5,650)],['fire','water','earth']),
 ('all-attribute','All-Attribute Legendary',[(4,9290),(5,710)],['fire','water','earth','light','dark']),
 ('transcendence','Transcendence Summoning',[(5,10000)],['fire','water','earth'])]:
    pool=copy.deepcopy(mystical);pool.update(id=name,displayName=title,materialId=name+'-scroll',elements=elements,
      grades=[dict(grade=g,weight=w) for g,w in bands],pityGroup=None,hardPity=0,tuningNote='Reference scroll bands. No duplicate protection; guaranteed scrolls do not advance ordinary pity.')
    if name=='all-attribute':
        pool['outcomeBands']=[dict(grade=4,weight=8540,elements=['fire','water','earth']),dict(grade=4,weight=750,elements=['light','dark']),
          dict(grade=5,weight=670,elements=['fire','water','earth']),dict(grade=5,weight=40,elements=['light','dark'])]
    rules['pools'].append(pool)
rules['offers']=[x for x in rules['offers'] if x['id'] not in ['buy-mystical','buy-light-dark','buy-legendary']]
for name,price in [('mystical',30000),('light-dark',300000),('legendary',450000)]:
    rules['offers'].append(dict(id='buy-'+name,displayName=name.title()+' Scroll',materialId=name+'-scroll',quantity=1,goldCost=price))
path.write_text(json.dumps(rules,indent=2)+'\n',encoding='utf-8')
path=root/'rules/alpha-progression.json'; progression=json.loads(path.read_text(encoding='utf-8-sig'))
progression['starterMembers']=['warrior-fire','dwarf-male-priest-light','troll-male-hunter-earth']
path.write_text(json.dumps(progression,indent=2)+'\n',encoding='utf-8')
print('Nine working random pools; three guaranteed damage, healing and tempo starters.')
