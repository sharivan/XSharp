"""Regenerate native X1 wall-stop regression states and imported collision geometry."""
import argparse,csv,json,zipfile,gzip,hashlib
from pathlib import Path
from extract_x1_ladder_source import ROOT,extract

if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__)
 p.add_argument('--capture',type=Path,required=True)
 p.add_argument('--movie',type=Path,required=True)
 p.add_argument('--rom',type=Path,required=True)
 p.add_argument('--revision-rom',type=Path,required=True)
 args=p.parse_args();cap=args.capture
 meta=json.loads((cap/'metadata.json').read_text(encoding='utf-8-sig'))
 scene=(cap/'scene.bin').read_bytes();trace=(cap/'frames.csv').read_bytes()
 assert hashlib.sha256(args.movie.read_bytes()).hexdigest().upper()==meta['movie_sha256']=='4C4AC7FD9D7BA1C6521A0AA514E1A8F3FEA57D5CC7961E41D7EEE962EB0A4E40'
 assert hashlib.sha256(scene).hexdigest().upper()==meta['scene_sha256']
 assert hashlib.sha256(trace).hexdigest().upper()==meta['trace_sha256']
 rows=list(csv.DictReader(trace.decode('utf-8-sig').splitlines()))
 with zipfile.ZipFile(args.movie)as z:
  lines=[x.split('|')[2]for x in z.read('Input Log.txt').decode('utf-8-sig').splitlines()if x.startswith('|')]
 keys=[2,8,1,4,2048,1024,16,32,128,64,256,512]
 inputs=[sum(k for k,c in zip(keys,r)if c!='.')for r in lines]
 assert len(rows)==len(inputs)+1==1150
 with zipfile.ZipFile(ROOT/'XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel')as z:
  l=json.loads(z.read('layouts/layouts.json'))[0];sc={x['id']:x for x in json.loads(z.read('scenes/scenes.json'))};bl={x['id']:x for x in json.loads(z.read('blocks/blocks.json'))};ma={x['id']:x for x in json.loads(z.read('tilemaps/ForegroundTilemap.json'))['maps']}
 cells=[]
 for y in range(4352,4672,16):
  for x in range(1024,1344,16):
   a=sc[l['scenes'][y//256][x//256]];b=bl[a['blocks'][y%256//32][x%256//32]];c=ma[b['maps'][y%32//16][x%32//16]]['collision']
   if c:cells.append([x-1024,y-4352,c])
 states=[]
 for f,r in enumerate(rows):
  a=scene[f*8192+0xba8:f*8192+0xc38]
  states.append(dict(frame=f,input=0 if f==0 else inputs[f-1],x=int(r['x'])-1024*256,y=int(r['y'])-4352*256,vx=int(r['vx']),vy=int(r['vy']),state=int(r['state']),substate=int(r['substate']),facingRight=bool(a[0x11]&64),contact=a[0x2b]|a[0x2c],walkingResume=a[0x4f]))
 out=ROOT/'docs/parity/x1-collision-regression';out.mkdir(exist_ok=True)
 (out/'fixture.json').write_text(json.dumps(dict(movieSha256=meta['movie_sha256'],translation=[1024,4352],cells=cells,frames=states),indent=2)+'\n',encoding='utf-8')
 spans=[(0x81834E,26,'Idle direction request tests the preceding sprite facing'),(0x8499AF,42,'Blocked-direction helper'),(0x818973,29,'Dash consumes prior side contact and requests post-dash before movement'),(0x8189A0,76,'Post-dash countdown8 with early direction and jump requests'),(0x86BB38,10,'Dash world hull: center00/FF, half-width09, half-height11, side inset08')]
 source=extract(args.rom,args.revision_rom,spans,{a:5 if a==0x81834E else 10 if a>>16==0x81 else 0 for a,_,_ in spans},(5,10))
 source['sourceOrdering']='World collision retains speed and side contact; next controller update requests idle/post-dash before movement; native dash hull extends two pixels further per side'
 (out/'source.json').write_text(json.dumps(source,indent=2)+'\n',encoding='utf-8')
 (out/'native-frames.csv').write_bytes(trace)
 (out/'native-scene.bin.gz').write_bytes(gzip.compress(scene,mtime=0))
 (out/'native-metadata.json').write_text(json.dumps(meta,indent=2)+'\n',encoding='utf-8')
 print('Retained source receipt,1150 native states and imported geometry.')
