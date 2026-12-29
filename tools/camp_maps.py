"""Local outdoor camp windows. Keep ADT triangles, layer masks and placement transforms."""
import json
import struct
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

# map, world X north, world Y west, optional water level
HOMES = [
    (0,-8945,-146,None), (1,-622,-4259,None), (1,10338,844,None),
    (0,1712,1651,None), (0,-6226,347,None), (1,-2318,-362,None),
    (0,-9270,-2284,57), (1,-834,-4913,None), (0,-14253,313,0),
    (1,8015,-2482,474), (1,-7177,-3776,None), (1,6723,-4658,None)
]
SIZE=1600/3
R=48
STEP=.5

def story_locations():
    places=[]
    for line in (Path(__file__).resolve().parents[1]/'content/war/locations.txt').read_text(encoding='utf8').splitlines():
        if not line or line.startswith('#'): continue
        m,x,y,water,_,_=line.split('|')
        places.append((int(m),int(x),int(y),float(water) if water else None))
    return places


def story_tiles():
    for m,north,west,_ in story_locations():
        for col in range(int(32-(west+139)/SIZE),int(32-(west-139)/SIZE)+1):
            for row in range(int(32-(north+139)/SIZE),int(32-(north-139)/SIZE)+1):
                yield ('azeroth-full','kalimdor')[m], f'{col},{row}'


def document(data):
    n=struct.unpack_from('<I',data,12)[0]
    return json.loads(data[20:20+n]),data[28+n:]

def geometry(data, select=None):
    doc,raw=document(data)
    def points(index):
        a=doc['accessors'][index]
        v=doc['bufferViews'][a['bufferView']]
        kind={5126:'<f4',5125:'<u4',5123:'<u2',5121:'u1'}[a['componentType']]
        n=3 if a['type']=='VEC3' else 1
        stride=np.dtype(kind).itemsize
        return np.ndarray((a['count'],n),dtype=kind,buffer=raw,
            offset=v.get('byteOffset',0)+a.get('byteOffset',0),
            strides=(v.get('byteStride',stride*n),stride))
    for node in doc['nodes']:
        if 'mesh' not in node or (select is not None and node['mesh'] not in select):continue
        for prim in doc['meshes'][node['mesh']]['primitives']:
            yield points(prim['attributes']['POSITION'])[points(prim['indices']).reshape(-1,3)]

def raster(triangles,level):
    # Evaluate barycentric heights on the actual terrain and pier triangles.
    n=len(level)
    for batch in np.array_split(triangles,len(triangles)//500+1):
        if not len(batch):continue
        uv=(batch[:,:,[0,2]]+R)/STEP
        lo=np.clip(np.ceil(uv.min(1)).astype(int),0,n-1)
        hi=np.clip(np.floor(uv.max(1)).astype(int),0,n-1)
        for step in np.unique(((hi-lo+1).max(1)-1)//10):
            use=((hi-lo+1).max(1)-1)//10==step
            if step<0:continue
            a,b,c=uv[use].transpose(1,0,2)
            u=b-a;v=c-a
            d=u[:,0]*v[:,1]-u[:,1]*v[:,0]
            x,z=np.indices((int(step+1)*10,)*2).reshape(2,-1)
            ix=lo[use,0,None]+x;iz=lo[use,1,None]+z
            x=ix-a[:,0,None];z=iz-a[:,1,None]
            with np.errstate(divide='ignore',invalid='ignore'):
                b=(x*v[:,1,None]-z*v[:,0,None])/d[:,None]
                c=(z*u[:,0,None]-x*u[:,1,None])/d[:,None]
                mask=(b>=-.0002)&(c>=-.0002)&(b+c<=1.0002)&(ix<n)&(iz<n)
                y=batch[use,:,1]
                h=(1-b-c)*y[:,0,None]+b*y[:,1,None]+c*y[:,2,None]
            np.maximum.at(level,(iz[mask],ix[mask]),h[mask])

def transform(p):
    x,y,z,s=p['rotation']
    a=np.array([[0,-z,y],[z,0,-x],[-y,x,0]])
    return (np.eye(3)+2*(a@(a+np.eye(3)*s))/(x*x+y*y+z*z+s*s))*np.array(p['scale'])[:,None]


def plots(level,blocked,home):
    # Keep native buildings fixed. Find clear patches for portable services.
    grid=np.lib.stride_tricks.sliding_window_view(level,(7,7))
    clear=np.array(Image.fromarray(blocked).filter(ImageFilter.MaxFilter(9)))==0
    span=np.zeros_like(level)
    span[3:-3,3:-3]=np.ptp(grid,axis=(2,3))
    z,x=(np.indices(level.shape)-len(level)//2)*STEP
    options=clear&(abs(x)<=31)&(abs(z)<=19)&(x*x+z*z>5**2)&(span<1.25)
    points=[]
    plans=[((-18,9),(17,10)),((20,-14),(-11,12)),((-19,-10),(9,14)),((17,7),(-9,13))]
    for i,(a,b) in enumerate([(-9,-5),(2,-10),(10,-4),*plans[home%4]]+[(0,0)]*13+[(-5,2),(5,2)]):
        dist=(x-a)**2+(z-b)**2
        if points:
            near=np.minimum.reduce([(x-X)**2+(z-Z)**2 for X,Z in points])
        else:near=dist+500
        margin=5.8 if i<18 else 3.8
        allowed=options&(near>=margin**2)
        if not allowed.any():allowed=options&(near>=4.7**2)
        if not allowed.any():raise ValueError((home,i,'insufficient sites'))
        score=-dist*.045 if i<5 or i>=18 else np.sqrt(near)
        row,col=np.unravel_index(np.argmax(np.where(allowed,score-span*3,-1e8)),x.shape)
        points.append((float(x[row,col]),float(z[row,col])))
    return points

def camp_maps(work,out,prepared,read,export,only=range(12),locations=None):
    def write(key,data):
        f=out/key;f.write_bytes(data);prepared.add(f)
    for home in only:
        m,north,west,water=(HOMES if locations is None else locations)[home]
        folder='world/'+['azeroth-full','kalimdor'][m]
        prefix=f'home-{home}' if locations is None else f'story-{home}'
        ground=[];land=[];props=[];obstacles=[];seen=set();cache={}
        def asset(item):
            key='local-'+item['sha256'][:20]
            if out/(key+Path(item['objectPath']).suffix) not in prepared:
                export(folder,item,key,index)
            return key
        for col in range(int(32-(west+139)/SIZE),int(32-(west-139)/SIZE)+1):
          for row in range(int(32-(north+139)/SIZE),int(32-(north-139)/SIZE)+1):
            path=work/folder/f'tile_{col}_{row}'/'manifest.json'
            items=json.loads(path.read_bytes())['assets']
            index={it['id']:it for it in items}
            region=json.loads(read(folder,items[0])[1])
            dx=(col-32)*SIZE+west;dz=(row-32)*SIZE+north
            offset=np.array([dx,0,dz])
            terrain=region['terrain']
            data=read(folder,index[terrain['assetId']])[1]
            doc,raw=document(data)
            selected=set()
            for i,mesh in enumerate(doc['meshes']):
                a=doc['accessors'][mesh['primitives'][0]['attributes']['POSITION']]
                if np.all((np.array(a['min'])+offset)[[0,2]]<125) and np.all((np.array(a['max'])+offset)[[0,2]]>-125):
                    selected.add(i)
            if selected:
                key=f'{prefix}-{col}-{row}'
                ground.extend(t+offset for t in geometry(data,selected))
                # Re-index the visible chunks and compact their vertex/index streams.
                views=[];acc=[];binary=bytearray()
                doc['meshes']=[doc['meshes'][i] for i in sorted(selected)]
                doc['nodes']=[{'mesh':i} for i in range(len(selected))]
                doc['scenes']=[{'nodes':list(range(len(selected)))}]
                used=set()
                for mesh in doc['meshes']:
                    for p in mesh['primitives']:
                        used.add(doc['materials'][p['material']]['name'])
                        for fields,field in [(p,'indices')]+[(p['attributes'],f) for f in p['attributes']]:
                            a=doc['accessors'][fields[field]].copy()
                            v=doc['bufferViews'][a['bufferView']]
                            dim={'VEC3':3,'VEC2':2,'SCALAR':1}[a['type']]
                            size=dim*(2 if a['componentType']==5123 else 4)
                            start=v.get('byteOffset',0)+a.pop('byteOffset',0)
                            stride=v.get('byteStride',size)
                            buf=np.ndarray((a['count'],size),np.uint8,raw,start,(stride,1)).tobytes()
                            fields[field]=len(acc);a['bufferView']=len(views);acc.append(a)
                            views.append(dict(buffer=0,byteLength=len(buf),byteOffset=len(binary),target=v['target']))
                            binary.extend(buf);binary.extend(bytes(-len(binary)%4))
                doc.update(accessors=acc,bufferViews=views,buffers=[dict(byteLength=len(binary))])
                meta=json.dumps(doc,separators=(',',':')).encode();meta+=b' '*(-len(meta)%4)
                write(key+'.glb',struct.pack('<4sIII4s',b'glTF',2,28+len(meta)+len(binary),len(meta),b'JSON')+meta+struct.pack('<I4s',len(binary),b'BIN\0')+binary)
                layers={it['name']:[asset(index[k]) for k in it['layers']] for it in terrain['materials'] if it['name'] in used}
                land.append(dict(key=key,x=dx,z=dz,alpha=asset(index[terrain['alphaAtlas']['assetId']]),layers=layers))
            for p in region['placements']:
                pos=np.array(p['position'])+offset
                id=p['assetId']
                marker=(p['uniqueId'],id,*np.round(pos,1))
                if marker in seen:continue
                seen.add(marker)
                wmo=p['kind']=='wmo'
                if np.linalg.norm(pos[[0,2]])>(270 if wmo else 100):continue
                if 'parentUniqueId' in p and np.linalg.norm(pos[[0,2]])>55:continue
                coll=region['collision'].get(id,id)
                if coll not in cache:
                    meshes=list(geometry(read(folder,index[coll])[1]))
                    cache[coll]=np.concatenate(meshes) if meshes else np.empty((0,3,3))
                t=cache[coll]@transform(p).T+pos
                if not t.size:continue
                if (t[:,:,[0,2]].min((0,1))>94).any() or (t[:,:,[0,2]].max((0,1))< -94).any():continue
                props.append(dict(key=asset(index[id]),name=id.split('/')[-1],pos=pos.tolist(),rot=p['rotation'],scale=p['scale'],building=wmo))
                t=t[((t[:,:,[0,2]].min(1)<R)&(t[:,:,[0,2]].max(1)>-R)).all(1)]
                if t.size:obstacles.append((id,t))
        level=np.full((int(2*R/STEP+1),)*2,-9999,dtype=np.float32)
        raster(np.concatenate(ground),level)
        if home==8:
            for id,t in obstacles:
                if '/wmo/' in id:raster(t[(np.ptp(t[:,:,1],axis=1)<.3)&(t[:,:,1].mean(1)>1)&(t[:,:,1].mean(1)<8)],level)
        mask=Image.new('L',level.shape)
        roof=level.copy()
        draw=ImageDraw.Draw(mask)
        for id,t in obstacles:
            if '/wmo/' in id:raster(t,roof)
            uv=np.rint((t[:,:,[0,2]]+R)/STEP).astype(int)
            x,z=uv.clip(0,len(level)-1).transpose(2,0,1)
            alt=level[z,x]
            keep=(t[:,:,1].max(1)>alt.min(1)+.23)&(t[:,:,1].min(1)<alt.max(1)+3.25)
            for poly in uv[keep]:draw.polygon([tuple(point) for point in poly],fill=255)
        invalid=level<(-9900 if water is None else water+.2)
        blocked=np.maximum(np.array(mask),invalid*255).astype(np.uint8)
        key=prefix+'.grid'
        # An ADT hole belongs to a structure, never a bottomless camera target.
        # Keep it blocked for walking. Interpolate a camera guide over the gap.
        guide=level.copy()
        for _ in range(len(level)):
            missing=guide<-9900
            if not missing.any():break
            pad=np.pad(guide,1,mode='edge')
            adjacent=np.stack([pad[1:-1,2:],pad[1:-1,:-2],pad[2:,1:-1],pad[:-2,1:-1]])
            valid=adjacent>-9900
            guide[missing&valid.any(0)]=(np.where(valid,adjacent,0).sum(0)/np.maximum(1,valid.sum(0)))[missing&valid.any(0)]
        if np.any(guide<-9900):raise ValueError((home,'missing ground'))
        if water is not None:np.maximum(guide,water,out=guide)
        write(key,guide.tobytes()+blocked.tobytes()+np.maximum(guide,roof).tobytes())
        write(prefix+'.json',json.dumps(dict(land=land,props=props,water=water,origin=[north,west],
            sites=plots(level,blocked,home) if locations is None else []),separators=(',',':')).encode())
        print(prefix,len(land),'tiles',len(props),'placements',len(cache),'models',level[96,96],'elevation',round((blocked[48:-48,48:-48]==0).mean(),3),'open')
