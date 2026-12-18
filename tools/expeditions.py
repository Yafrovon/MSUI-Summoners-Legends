"""Bake staging areas around the encounter anchors in local instance geometry."""
from pathlib import Path
import io, json, math, sqlite3, struct, hashlib
from PIL import Image
import numpy as np
from battle_rooms import cut

def decode(glb,catalog,read):
    n=int.from_bytes(glb[12:16],'little')
    doc,data=json.loads(glb[20:20+n]),glb[28+n:]
    def buf(i):
        b=doc['bufferViews'][i]; start=b.get('byteOffset',0)
        return data[start:start+b['byteLength']]
    def field(i):
        a=doc['accessors'][i]
        dim={'VEC3':3,'VEC2':2,'SCALAR':1}[a['type']]
        dtype={5126:'<f4',5125:'<u4',5123:'<u2',5121:'u1'}[a['componentType']]
        stride=doc['bufferViews'][a['bufferView']].get('byteStride',np.dtype(dtype).itemsize*dim)
        return np.ndarray((a['count'],dim),dtype,buf(a['bufferView']),a.get('byteOffset',0),(stride,np.dtype(dtype).itemsize))
    parts=[]; mats=[]
    for mesh in doc['meshes']:
        for p in mesh['primitives']:
            ix=field(p['indices']).reshape(-1,3)
            parts.append(np.hstack([field(p['attributes'][k]) for k in ['POSITION','NORMAL','TEXCOORD_0']])[ix])
            mats.append(np.full(len(ix),p['material']))
    def image(i):
        m=doc['materials'][i]
        if m['name'].startswith('tex:'):return read(catalog[m['name'][4:]])
        k=m['pbrMetallicRoughness']['baseColorTexture']['index']
        return buf(doc['images'][doc['textures'][k]['source']]['bufferView'])
    return np.concatenate(parts),np.concatenate(mats),image

def bake(target,tri,materials,picture):
    doc=dict(asset={'version':'2.0'},bufferViews=[],accessors=[],materials=[],textures=[],images=[],
        meshes=[{'primitives':[]}],nodes=[{'mesh':0}],scenes=[{'nodes':[0]}],scene=0)
    data=bytearray()
    def append(payload):
        doc['bufferViews'].append(dict(buffer=0,byteLength=len(payload),byteOffset=len(data)))
        data.extend(payload);data.extend(bytes(-len(data)%4))
        return len(doc['bufferViews'])-1
    for k in np.unique(materials):
        verts=tri[materials==k]
        full=verts[verts[:,:,2].max(axis=1)<=-5.95].reshape(-1,8)
        border=verts[(verts[:,:,2].max(axis=1)>-5.95)&(verts[:,:,2].min(axis=1)<-5.95)]
        extra=[]
        for poly in border:
            p=cut(poly)
            for j in range(2,len(p)):extra.extend([p[0],p[j-1],p[j]])
        if extra:full=np.vstack([full,extra])
        if not len(full):continue
        full=full.astype('<f4')
        img=Image.open(io.BytesIO(picture(k))).convert('RGB')
        img.thumbnail((256,256))
        jpg=io.BytesIO();img.save(jpg,'JPEG',quality=91)
        index=len(doc['images'])
        doc['images'].append(dict(bufferView=append(jpg.getvalue()),mimeType='image/jpeg'))
        doc['textures'].append(dict(source=index))
        doc['materials'].append(dict(doubleSided=True,pbrMetallicRoughness=dict(
            baseColorTexture={'index':index},roughnessFactor=.95,metallicFactor=0)))
        a={}
        for label,s,e in [('POSITION',0,3),('NORMAL',3,6),('TEXCOORD_0',6,8)]:
            a[label]=len(doc['accessors'])
            block=full[:,s:e]
            doc['accessors'].append(dict(bufferView=append(block.tobytes()),componentType=5126,
                count=len(block),type='VEC'+str(e-s),min=block.min(axis=0).tolist(),max=block.max(axis=0).tolist()))
        doc['meshes'][0]['primitives'].append(dict(attributes=a,material=index))
    if not doc['materials']:raise ValueError(target)
    doc['buffers']=[{'byteLength':len(data)}]
    header=json.dumps(doc,separators=(',',':')).encode()
    header+=b' '*(-len(header)%4)
    target.write_bytes(struct.pack('<4sIII4s',b'glTF',2,28+len(header)+len(data),len(header),b'JSON')+header+struct.pack('<I4s',len(data),b'BIN\0')+data)

def compose(models,point,phase):
    best=None
    for key,(tri,ids,image,centers,placement) in models.items():
        offset,turn=placement
        pointLocal=(point-offset)@turn.T
        delta=centers-pointLocal
        cost=(delta**2).sum(1)+delta[:,1]**2*4+np.maximum(0,.72-tri[:,:,4].mean(1))*35
        j=int(cost.argmin())
        if best is None or cost[j]<best[0]:best=(cost[j],key,j)
    distance,key,j=best
    tri,ids,image,centers,placement=models[key]
    anchor=centers[j]
    rel=centers-anchor
    near=np.where((np.abs(rel)<[145,55,145]).all(axis=1))[0]
    # Favor textured walls across the width of the shot and open space in
    # front of them. Sample an alternate heading on each approach.
    x,y,z=rel[near].T
    wall=np.abs(tri[near,:,4].mean(1))<.85
    best=None
    for step in range(16):
        a=phase*2.4+step*math.pi/8
        c,s=math.cos(a),math.sin(a)
        for scale in [.42,.7,1.05]:
            X=(x*c-z*s)*scale; Z=(x*s+z*c)*scale; Y=y*scale
            visible=(Z<-6)&(Z>-35)&(Y>-1)&(Y<10)&(abs(X)<19)&wall
            b=np.unique((np.floor((X[visible]+20)/2)+25*np.floor(Y[visible]/2))).size
            tight=(Z<-6)&(Z>-9)&(abs(X)<6)&(Y>1)&wall
            score=b+min(18,visible.sum()*.055)-min(17,tight.sum()*.15)-step*.4
            if best is None or score>best[0]:best=(score,c,s,scale)
    _,c,s,scale=best
    rot=np.array([[c,0,s],[0,1,0],[-s,0,c]])
    result=tri[near].copy()
    result[:,:,:3]=(result[:,:,:3]-anchor)@rot*scale
    result[:,:,3:6]=result[:,:,3:6]@rot
    low=result[:,:,:3].min(axis=1);high=result[:,:,:3].max(axis=1)
    keep=(low<[30,17,-5.95]).all(1)&(high>[-30,-4,-49]).all(1)
    return result[keep],ids[near][keep],image,ids[j],dict(model=key,center=anchor.tolist(),
        yaw=round(math.degrees(math.atan2(s,c))),scale=scale,anchorDistance=round(float(distance)**.5,2))

def expeditions(work,out,prepared,read_object,rebuild=False):
    content=Path(__file__).resolve().parents[1]/'content/war/expeditions.txt'
    source_db=work/'vmangos-export/world.sqlite'
    db=sqlite3.connect(source_db.as_uri()+'?mode=ro',uri=True) if source_db.is_file() else None
    anchors=json.loads((Path(__file__).parent/'extractor/recipes/anchors.json').read_bytes())
    stamp=(work/'version.sha256').read_bytes() if (work/'version.sha256').is_file() else b'external'
    audit={}
    for row in content.read_text().splitlines():
        if row.startswith('#'):continue
        i,mapId,zone,mobs,*_=row.split('|')
        folder='world/'+zone
        source=work/folder
        prefix=f'wing-{i}'
        files=[out/f'{prefix}-{j}.{ext}' for j in range(1,len(mobs.split())+1) for ext in ['glb','png']]
        cache=out.parent/'npc-recipes'/f'{prefix}.json'
        version=hashlib.sha256(Path(__file__).read_bytes()+row.encode()+stamp).hexdigest()
        if not rebuild and cache.exists() and all(p.exists() for p in files):
            stored=json.loads(cache.read_bytes())
            if stored['version']==version:
                audit[i]=stored['views'];prepared.update(files);continue
        placements={}
        for tile in sorted(source.glob('tile_*/manifest.json')):
            assets=json.loads(tile.read_bytes())['assets']
            cat={x['id']:x for x in assets}
            region=json.loads(read_object(folder,assets[0])[1])
            for p in region['placements']:
                if p['kind']!='wmo':continue
                name=p['assetId'].split('/')[-1]
                if int(i)==11 and not name.startswith(('tanarisruins','troll')):continue
                if int(i)==23 and not name.startswith(('zul','strangle')):continue
                if int(i)==24 and not name.startswith('40man'):continue
                if int(i)==26 and name not in ('stratholme_raid','frostwyrm_final01'):continue
                if int(i) not in (11,23,24,26) and cat[p['assetId']]['size']<1000000:continue
                offset=np.array(p['position'])+region['origin']-[17066.666,0,17066.666]
                a=2*math.atan2(p['rotation'][1],p['rotation'][3]);c,s=math.cos(a),math.sin(a)
                placements[p['uniqueId']]=(name,cat,p['assetId'],offset,np.array([[c,0,-s],[0,1,0],[s,0,c]]))
        models={};geometry={}
        def read(asset):return read_object(folder,asset)[1]
        for uid,(name,cat,asset,offset,turn) in placements.items():
            if asset not in geometry:
                geometry[asset]=decode(read(cat[asset]),cat,read)
            tri,ids,image=geometry[asset]
            models[name+'#'+str(uid)]=(tri,ids,image,tri[:,:,:3].mean(axis=1),(offset,turn))
        views=[]
        for n,id in enumerate(mobs.split()):
            if db:
                coords=db.execute('select -position_y,position_z,-position_x from creature where map=? and id=? order by guid',(int(mapId),int(id))).fetchall()
                point=np.array(coords[n%len(coords)])
            else:
                entry,*xyz=anchors[i][n]
                if entry!=int(id):raise ValueError(f'Update the anchor for {zone} wave {n+1}')
                point=np.array(xyz)
            tri,ids,img,floor,record=compose(models,point,n)
            bake(files[n*2],tri,ids,img)
            files[n*2+1].write_bytes(img(floor))
            views.append(dict(entry=id,**record))
        audit[i]=views
        print(zone,[v['anchorDistance'] for v in views])
        cache.write_text(json.dumps(dict(version=version,views=views)))
        prepared.update(files)
    (out.parent/'npc-recipes'/'views.json').write_text(json.dumps(audit,indent=2))
    if db:db.close()
