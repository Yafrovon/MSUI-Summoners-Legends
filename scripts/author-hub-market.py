"""Retain the Northshire merchant service when authoring the alpha world."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
path=root/'content/visuals/refuge.json'
data=json.loads(path.read_text(encoding='utf-8'))
prop={'id':'hourly-shop','displayName':'Refuge Market','service':'shop','assetId':'models/vanilla/doodad/world/generic/human/passive-doodads/vendorawnings/stormwindvendorawning01','x':11,'z':-11,'scale':1.1}
# Preserve the schema's source-backed merchant record from its portable plan.
plan=json.loads((root/'content/planning/hub-market.json').read_text(encoding='utf-8'))
data['props']=[p for p in data['props'] if p['id']!='hourly-shop']+[plan]
path.write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
