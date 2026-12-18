"""Prepare open, camera-safe cross sections of actual Azeroth Quest WMO geometry."""
import json
import math
import struct
from collections import defaultdict

# Local WMO coordinates, floor height, viewing angle, game units per source unit.
ROOMS = [
    ('keep', 'shadowfang-keep', '27_32', 'ld_shadowfanginterior', (27,49,33,1), [
        (-139, 2.15, 39, 0, .82), (-174, -1.57, 95, 0, .94),
        (-108, 51.6, -49, 65, 1.0), (-106, 78.6, -118, 0, .95)]),
    ('core', 'molten-core', '32_32', 'blackrock_lower_guild', (0,3,1,5,9), [
        (-1024, -182, -973, -80, .47), (-1145,-186,-1020,28,.27),
        (-691, -214, -498, 125, .32), (-793,-207,-998,-70,.38), (-840, -224, -840, -12, .29)])
]

def array(doc, data, i, fmt):
    a = doc['accessors'][i]
    view = doc['bufferViews'][a['bufferView']]
    record = struct.Struct('<'+fmt)
    start = view.get('byteOffset',0)+a.get('byteOffset',0)
    stride = view.get('byteStride',record.size)
    return [record.unpack_from(data,start+j*stride) for j in range(a['count'])]

def cut(poly):
    # Only the backdrop is retained. Cut crossing triangles rather than keeping
    # a wall between the lens and a hero. Interpolate UVs and normals too.
    result = []
    prev = poly[-1]
    plane = -5.95
    for pt in poly:
        if (pt[2] <= plane) != (prev[2] <= plane):
            t = (plane-prev[2])/(pt[2]-prev[2])
            result.append(tuple(a+(b-a)*t for a,b in zip(prev,pt)))
        if pt[2] <= plane:
            result.append(pt)
        prev = pt
    return result

def room_sections(assets, read_object, export, out, prepared):
    for key, zone, tile, model, floors, views in ROOMS:
        folder = 'world/'+zone
        catalog = {a['id']:a for a in assets(folder+'/tile_'+tile)}
        _,glb = read_object(folder,next(a for name,a in catalog.items() if name.endswith('/'+model)))
        n = struct.unpack_from('<I',glb,12)[0]
        src,raw = json.loads(glb[20:20+n]),glb[28+n:]
        textures = [catalog[m['name'][4:]] for m in src['materials']]
        for k in floors:
            export(folder,textures[k],key+'-floor-'+str(k))
        for wave,(cx,cy,cz,yaw,scale) in enumerate(views,1):
            angle = math.radians(yaw)
            c,s = math.cos(angle),math.sin(angle)
            groups = defaultdict(list)
            for mesh in src['meshes']:
                for part in mesh['primitives']:
                    attrs = part['attributes']
                    verts = []
                    for (x,y,z),(nx,ny,nz),(u,v) in zip(array(src,raw,attrs['POSITION'],'3f'),
                            array(src,raw,attrs['NORMAL'],'3f'),array(src,raw,attrs['TEXCOORD_0'],'2f')):
                        x,y,z = x-cx, y-cy, z-cz
                        verts.append(((x*c-z*s)*scale,y*scale,(x*s+z*c)*scale,nx*c-nz*s,ny,nx*s+nz*c,u,v))
                    ix = part['indices']
                    indices = [i[0] for i in array(src,raw,ix,'H' if src['accessors'][ix]['componentType']==5123 else 'I')]
                    for i in range(0,len(indices),3):
                        tri = [verts[k] for k in indices[i:i+3]]
                        if all(p[2]>-5.95 for p in tri) or all(p[2]<-55 for p in tri):continue
                        if all(p[1]<-7 for p in tri) or all(p[1]>23 for p in tri):continue
                        if any(all(p[0]*sign>42 for p in tri) for sign in (-1,1)):continue
                        poly = cut(tri)
                        for j in range(2,len(poly)):
                            groups[part['material']].extend([poly[0],poly[j-1],poly[j]])
            if not groups: raise ValueError((zone,wave))
            data = bytearray()
            doc = dict(asset={'version':'2.0'},bufferViews=[],accessors=[],materials=[],textures=[],images=[],
                       meshes=[{'primitives':[]}],nodes=[{'mesh':0}],scenes=[{'nodes':[0]}],scene=0)
            def block(payload):
                doc['bufferViews'].append(dict(buffer=0,byteLength=len(payload),byteOffset=len(data)))
                data.extend(payload)
                data.extend(bytes(-len(data)%4))
                return len(doc['bufferViews'])-1
            for k,verts in groups.items():
                _,png = read_object(folder,textures[k])
                i = len(doc['materials'])
                doc['images'].append(dict(bufferView=block(png),mimeType='image/png'))
                doc['textures'].append(dict(source=i))
                doc['materials'].append(dict(name=f'{key}_{k}',doubleSided=True,
                    pbrMetallicRoughness=dict(baseColorTexture={'index':i},roughnessFactor=.94,metallicFactor=0)))
                primitive = dict(attributes={},material=i)
                for label,start,size in [('POSITION',0,3),('NORMAL',3,3),('TEXCOORD_0',6,2)]:
                    values = [pt[start:start+size] for pt in verts]
                    pack = struct.Struct('<'+'f'*size).pack
                    view = block(b''.join(pack(*pt) for pt in values))
                    primitive['attributes'][label] = len(doc['accessors'])
                    doc['accessors'].append(dict(bufferView=view,componentType=5126,count=len(values),
                        type='VEC'+str(size),min=list(map(min,zip(*values))),max=list(map(max,zip(*values)))))
                doc['meshes'][0]['primitives'].append(primitive)
            doc['buffers'] = [{'byteLength':len(data)}]
            header = json.dumps(doc,separators=(',',':')).encode()
            header += b' '*(-len(header)%4)
            target = out/f'{key}-room-{wave}.glb'
            target.write_bytes(struct.pack('<4sIII4s',b'glTF',2,28+len(header)+len(data),len(header),b'JSON')+
                               header+struct.pack('<I4s',len(data),b'BIN\0')+data)
            prepared.add(target)
