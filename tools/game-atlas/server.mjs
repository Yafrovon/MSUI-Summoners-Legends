import http from 'node:http';
import {readFile,stat} from 'node:fs/promises';
import path from 'node:path';
import {appDir,dataDir,json,hash} from './build.mjs';
const snapshot=await json(path.join(appDir,'dist/snapshot.json'));
const port=Number(process.env.ATLAS_PORT??4318);
const types={'.html':'text/html; charset=utf-8','.mjs':'text/javascript; charset=utf-8','.css':'text/css; charset=utf-8','.json':'application/json; charset=utf-8','.png':'image/png','.md':'text/plain; charset=utf-8','.cs':'text/plain; charset=utf-8','.csv':'text/csv; charset=utf-8'};
const server=http.createServer(async(req,res)=>{
  const headers={'Cache-Control':'no-store','X-Content-Type-Options':'nosniff','Content-Security-Policy':"default-src 'self'; img-src 'self' data:; style-src 'self'; script-src 'self'; connect-src 'self'; base-uri 'none'; frame-ancestors 'self'"};
  try {
    if(req.method!=='GET'&&req.method!=='HEAD'){res.writeHead(405,headers);res.end();return;}
    let pathname=decodeURIComponent(new URL(req.url,'http://localhost').pathname);
    const isData=pathname.startsWith('/data/');
    const rel=isData?pathname.slice(6):pathname==='/'?'index.html':pathname.slice(1);
    const base=isData?dataDir:path.join(appDir,'dist'),target=path.resolve(base,rel);
    if(!target.startsWith(path.resolve(base)+path.sep)||rel.includes('\\')) throw Error('Not found');
    if(isData&&!snapshot.hashes[rel]) throw Error('Not found');
    if(!(await stat(target)).isFile()) throw Error('Not found');
    const bytes=await readFile(target);
    if(isData&&hash(bytes)!==snapshot.hashes[rel]) {res.writeHead(409,headers);res.end('Atlas export changed. Rebuild before loading this snapshot.');return;}
    res.writeHead(200,{...headers,'Content-Type':types[path.extname(target)]??'application/octet-stream','Content-Length':bytes.length});res.end(req.method==='HEAD'?undefined:bytes);
  } catch {res.writeHead(404,headers);res.end('Not found');}
});
server.on('error',e=>{console.error(e.code==='EADDRINUSE'?`Port ${port} is already in use. Set ATLAS_PORT to another port.`:e);process.exitCode=1;});
server.listen(port,'127.0.0.1',()=>console.log(`Game Atlas: http://127.0.0.1:${port}\nSnapshot: ${snapshot.id.slice(0,12)} · read-only local review`));
