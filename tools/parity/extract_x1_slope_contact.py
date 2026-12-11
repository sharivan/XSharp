"""Retain revision-pinned X1 center-foot slope code and the Penguin ground clip."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
import zipfile

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT/'docs/parity/penguin-stage-begin'
USA = '449A00631208FBCC8D58209E66D0D488674B7FB1'
REV1 = 'C65216760BA99178100A10D98457CF11496C2097'
SCHEMA = 'mmx1-slope-contact-research-v1'
SYMBOL_NAMES = ['Collision.TileSampler','Collision.FloorProbes','Collision.SideProbe','Collision.SideHandlers','Collision.NoSlopeSideContact','Collision.FloorDispatch','Collision.FloorHandlers','Collision.HalfSlopeHeights','Collision.QuarterSlopeHeights','Collision.SlopeBaseResample','Collision.PlayerProbeShape']
SPANS = [
    (0x8490B3,70,'Signed probe offsets, map cell origin, one-based local X/Y bytes'),
    (0x849242,106,'Center floor probe has bit80; left/right probes clear it; grounded reach4 or water6'),
    (0x849315,72,'Side-contact dispatch masks low six material bits'),
    (0x84935D,128,'Side-handler directory; the twelve slope entries all return no contact'),
    (0x84977A,3,'Shared no-contact LDA00/RTS handler for slope side probes'),
    (0x8495C4,88,'Dispatch low six material bits and preserve fractional entity coordinates'),
    (0x84961C,128,'64 floor-handler addresses; only slope/base entries are interpreted here'),
    (0x8496D3,170,'Half slopes use one LSR; rising and descending routines retain integer Y only'),
    (0x84977D,152,'Quarter slopes use two LSR operations; separate rising/descending origins'),
    (0x849816,104,'Slope-base resampling prefix; not a complete port of every material handler'),
    (0x86A557,5,'Player world probes: centerX0, centerY-1, halfWidth7, halfHeight17, sideInset8')]


def read_rom(path):
    data=Path(path).read_bytes()
    if len(data)%32768==512: data=data[512:]
    digest=hashlib.sha1(data).hexdigest().upper()
    if digest not in (USA,REV1): raise ValueError('Unsupported X1 source revision')
    return data,digest


def extract(path, revision=None):
    data,digest=read_rom(path)
    if digest!=USA: raise ValueError('Primary source must be X1 USA1.0')
    other=None
    if revision:
        other,other_hash=read_rom(revision)
        if other_hash!=REV1: raise ValueError('Second source must be USA Rev1')
    rows=[]
    for address,count,meaning in SPANS:
        offset=((address>>16)&127)*32768+(address&32767)
        raw=data[offset:offset+count]
        if other is not None and other[offset:offset+count]!=raw:
            raise ValueError(f'Unreviewed collision source revision change at{address:06X}')
        rows.append(dict(address=f'{address:06X}',bytes=raw.hex().upper(),length=count,
                         sha256=hashlib.sha256(raw).hexdigest().upper(),meaning=meaning))
    def word(address):
        at=((address>>16)&127)*32768+(address&32767)
        return int.from_bytes(data[at:at+2],'little')
    symbols=[dict(name=name,address=f'{address>>16:02X}:{address&65535:04X}',kind='Data' if name.endswith(('Handlers','ProbeShape')) else 'Code',bytes=count,description=meaning) for name,(address,count,meaning) in zip(SYMBOL_NAMES,SPANS)]
    return dict(schema=SCHEMA,supportedRomSha1=[USA,REV1],symbols=symbols,scope='X1 floor/slope geometry only; not whole controller, conveyor motion, actor state or cross-game parity',
        romSha1=USA,secondRevisionSha1=REV1 if other is not None else None,
        retainedSpansEqualAcrossRevisions=other is not None,
        sampler='Center only; local X=(integerX&15)+1, including16 at the rightmost pixel; LSR rounds this sample before integer Y correction; preserve fractional Y',
        slopeEntries=[f'{0x840000|word(0x84961C+2*i):06X}' for i in range(1,13)],
        sideSlopeEntries=[f'{0x840000|word(0x84935D+2*i):06X}' for i in range(1,13)],
        spans=rows)


def fixture(package=ROOT/'XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel'):
    metadata=json.loads((OUT/'native/metadata.json').read_text())
    trace=(OUT/'native/frames.csv').read_bytes()
    if hashlib.sha256(trace).hexdigest().upper()!=metadata['trace_sha256']: raise ValueError('Changed native trace')
    native=list(csv.DictReader(trace.decode('utf-8-sig').splitlines()))
    with (OUT/'engine/comparison.csv').open(encoding='utf-8-sig') as stream:
        inputs={int(r['frame']):int(r['input']) for r in csv.DictReader(stream)}
    with zipfile.ZipFile(package) as z:
        layout=json.loads(z.read('layouts/layouts.json'))[0]
        scenes={r['id']:r for r in json.loads(z.read('scenes/scenes.json'))}
        blocks={r['id']:r for r in json.loads(z.read('blocks/blocks.json'))}
        maps={r['id']:r for r in json.loads(z.read('tilemaps/ForegroundTilemap.json'))['maps']}
    cells=[]
    for y in range(1104,1232,16):
        for x in range(224,384,16):
            scene=scenes[layout['scenes'][y//256][x//256]]
            block=blocks[scene['blocks'][y%256//32][x%256//32]]
            material=maps[block['maps'][y%32//16][x%32//16]]['collision']
            if material: cells.append([x-192,y-1024,material])
    frames=[dict(frame=int(r['frame']),input=inputs[int(r['frame'])],x=int(r['x'])-192*256,
        y=int(r['y'])-1024*256,vx=int(r['vx']),vy=int(r['vy']),state=int(r['state']),substate=int(r['substate'])) for r in native[260:295]]
    scope='Native260..294 ground-walking component, translated by whole cells; no actor/weapon state, Right-only movement input; initialize once then no corrections'
    return dict(scope=scope,
                translation=[192,1024],movieSha256=metadata['movie_sha256'],cells=cells,frames=frames)


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom',type=Path,required=True)
    parser.add_argument('--revision-rom',type=Path,required=True)
    args=parser.parse_args()
    payload=(json.dumps(extract(args.rom,args.revision_rom),indent=2)+'\n').encode('utf-8')
    (OUT/'ground-contact-source.json').write_bytes(payload)
    (ROOT/'MegaEDXCore/Research/mmx1-slope-contact.json').write_bytes(payload)
    (OUT/'ground-contact-fixture.json').write_text(json.dumps(fixture(),indent=2)+'\n',encoding='utf-8')
    print('Retained native center-foot/side source and35-state ground clip.')
