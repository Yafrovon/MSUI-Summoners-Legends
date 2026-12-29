"""Read-only checks on the exported workbook and its source index. Run from repo root."""
import json
import xml.etree.ElementTree as XML
import math
from zipfile import ZipFile
from pathlib import Path
from sys import argv

index=json.loads(Path('_work/sw-index/index.json').read_text(encoding='utf8'))
target=Path(argv[1]) if len(argv)>1 else Path('outputs/roster-map/Awakening-Atlas.xlsx')
count=0
with ZipFile(target) as z:
    assert z.testzip() is None
    names=[n.get('name') for n in XML.fromstring(z.read('xl/workbook.xml')).findall('.//{*}sheet')]
    assert set(names)==set(index['tables'])|{'Overview','Kits','Method'}
    for i,name in enumerate(names,1):
        xml=XML.fromstring(z.read(f'xl/worksheets/sheet{i}.xml'))
        rows=xml.findall('.//{*}row')
        assert not [c for c in xml.findall('.//{*}c') if c.get('t')=='e'],name
        count+=len(xml.findall('.//{*}f'))
        if name in index['tables']:
            assert len(rows)==len(index['tables'][name]),name
            assert xml.find('.//{*}pane').get('state')=='frozen'
        def value(address):
            c=xml.find(f'.//{{*}}c[@r="{address}"]')
            return float(c.find('{*}v').text)
        if name=='Overview':
            for j,k in enumerate(index['cats'],8):
                for c,key in zip('CEFG',('source','raw','matched','actual')):
                    assert value(c+str(j))==index[key].get(k,0),(j,k)
            assert all(value(c+'19')==500 for c in 'EFG') and value('H19')==0
        if name=='Mix':
            for j,r in enumerate(index['tables']['Mix'][1:],2):
                assert math.isclose(value('I'+str(j)),r[-1]),r
        if name=='Kits':
            for j,r in enumerate(index['measures'],8):
                for c,n in zip('CEF',r[1:]):assert math.isclose(value(c+str(j)),n),(j,r)
    files=[x for x in z.namelist() if x.startswith('xl/tables/table') and x.endswith('.xml')]
    assert len(files)==len(index['tables'])
    assert all(XML.fromstring(z.read(x)).find('{*}autoFilter') is not None for x in files)
print(len(names),'sheets,',len(files),'filtered tables,',count,'formulas, cached projections agree')
