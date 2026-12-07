"""Retain X1 ladder source and regenerate the Iceless top-exit regression clip."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
import zipfile

ROOT=Path(__file__).resolve().parents[2]
REVISIONS={'449A00631208FBCC8D58209E66D0D488674B7FB1','C65216760BA99178100A10D98457CF11496C2097'}
SPANS=[(0x818D69,66,'Top exit aligns integer Y to cell boundary minus7, retains fraction, moves before testing/decrementing timer4'),
       (0x818DAB,54,'Top descent aligns integer X and adds24 to integer Y after its animation'),
       (0x818DE1,130,'Ladder initializes0178 speed; current held Up/Down selects VY before the center collision/top-exit request'),
       (0x8196EE,27,'Requests top exit26/00, descent28/00 and ladder2A/00'),
       (0xAFA30B,30,'Player mount40, top exit41 and descent42 scripts; same timing bytes as the X2 counterparts')]


def load(path):
    data=path.read_bytes()
    if len(data)%32768==512:data=data[512:]
    sha=hashlib.sha1(data).hexdigest().upper()
    if sha not in REVISIONS:raise ValueError('Unsupported X1 revision')
    return data,sha


def extract(path,revision=None,spans=SPANS,revision_offsets=None,local_target_offsets=(10,),operand_relocations=None):
    data,sha=load(path)
    def read(a,n,b=data):
        o=((a>>16)&127)*32768+(a&32767)
        return b[o:o+n]
    rows=[dict(address=f'{a:06X}',bytes=read(a,n).hex(' ').upper(),meaning=m)for a,n,m in spans]
    other=None;otherRows=[]
    if revision:
        b,other=load(revision)
        for a,n,meaning in spans:
            # USA Rev1 bank81 relocation depends on the reviewed source region.
            # Local JSR/JMP operands relocate too; raw-address comparison is invalid.
            delta=revision_offsets.get(a,0) if revision_offsets is not None else 10 if a>>16==0x81 else 0
            raw=read(a+delta,n,b);normalized=bytearray(raw);original=read(a,n)
            for i in range(1,n-1):
                if original[i-1] in (0x20,0x4C) and int.from_bytes(raw[i:i+2],'little')-int.from_bytes(original[i:i+2],'little') in local_target_offsets:
                    normalized[i:i+2]=original[i:i+2]
            for offset,width,shift in (operand_relocations or {}).get(a,()):
                expected=int.from_bytes(original[offset:offset+width],'little')+shift
                if int.from_bytes(raw[offset:offset+width],'little')!=expected:
                    raise ValueError(f'Unexpected reviewed operand relocation at{a+offset:06X}')
                normalized[offset:offset+width]=original[offset:offset+width]
            if normalized!=original:raise ValueError(f'Unreviewed revision change at{a:06X}')
            otherRows.append(dict(address=f'{a+delta:06X}',bytes=raw.hex(' ').upper(),meaning=meaning))
    return dict(romSha1=sha,secondRevisionSha1=other,normalizedLocalCallsEqualAcrossRevisions=other is not None,spans=rows,secondRevisionSpans=otherRows,
                sourceOrdering='Request retains selected VY without motion; initialization aligns and moves; zero timer still moves before VY is cleared; animation restarts the following update')


def fixture(last_frame=72,first_y=1024):
    root=ROOT/'docs/parity/iceless'
    native=list(csv.DictReader((root/'native/frames.csv').open()))
    inputs={int(r['frame']):int(r['input'])for r in csv.DictReader((root/'comparison.csv').open())}
    package=ROOT/'XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel'
    with zipfile.ZipFile(package)as z:
        layout=json.loads(z.read('layouts/layouts.json'))[0]
        scenes={r['id']:r for r in json.loads(z.read('scenes/scenes.json'))}
        blocks={r['id']:r for r in json.loads(z.read('blocks/blocks.json'))}
        maps={r['id']:r for r in json.loads(z.read('tilemaps/ForegroundTilemap.json'))['maps']}
    cells=[]
    for y in range(first_y,1248,16):
        for x in range(1536,1792,16):
            scene=scenes[layout['scenes'][y//256][x//256]]
            block=blocks[scene['blocks'][y%256//32][x%256//32]]
            collision=maps[block['maps'][y%32//16][x%32//16]]['collision']
            if collision:cells.append([x-1536,y-768,collision])
    rows=[dict(frame=int(r['frame']),input=inputs[int(r['frame'])],x=int(r['x'])-1536*256,
               y=int(r['y'])-768*256,vx=int(r['vx']),vy=int(r['vy']),state=int(r['state']),substate=int(r['substate']))for r in native[:last_frame+1]]
    return dict(movieSha256=json.loads((root/'native/metadata.json').read_text(encoding='utf-8-sig'))['movie_sha256'],
                translation=[1536,768],scope=f'Native frames0..{last_frame}; translated by whole map cells into the headless world; no trajectory corrections',cells=cells,frames=rows)


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom',type=Path,required=True)
    parser.add_argument('--revision-rom',type=Path)
    args=parser.parse_args()
    for name,value in [('ladder-source.json',extract(args.rom,args.revision_rom)),('ladder-fixture.json',fixture())]:
        (ROOT/'docs/parity/iceless'/name).write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
    print('Retained X1 ladder source and73-state Iceless fixture.')
