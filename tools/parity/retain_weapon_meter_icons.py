"""Retain the compact gameplay glyphs from a capture_weapon_meter run.

The pixels inside the opaque lower meter cap are retained independently of
graphics/audio hosts, emulator installations and the source ROM. PNG hashes,
native selector values and core identity make this a reproducible capture
receipt; it does not claim gameplay/frame parity.
"""
import argparse
import base64
import hashlib
import json
from pathlib import Path
import runpy

ROOT = Path(__file__).resolve().parents[2]


def retain(game, capture, root=ROOT):
    helper = runpy.run_path(str(ROOT/'tools/Export-WeaponHudIcons.py'))
    read_png = runpy.run_path(str(ROOT/'tools/Compare-NativeSpritePixels.py'))['read_png']
    names = helper['WEAPONS'][game]
    manifest = json.loads((capture/'manifest.json').read_text())
    core = 'Snes9x' if game == 'X1' else 'BSNESv115+'
    if manifest['game'] != game or manifest['core'] != core:
        raise ValueError('Wrong original game/core in capture')
    entries = []
    for index, name in enumerate(names):
        if name == 'buster':
            stem, x, y = 'before', 10, 82
        else:
            trial = index if game == 'X1' else index+1
            stem, x, y = f'meter-{trial:02d}', 26, 82
            wram = (capture/(stem+'-WRAM.bin')).read_bytes()
            selector = wram[0xBDB if game == 'X1' else 0xA0B]
            if selector != trial*2:
                raise ValueError(f'{name}: expected native selector {trial*2:02X}, got {selector:02X}')
        path = capture/(stem+'.png')
        width, height, pixels = read_png(path)
        if (width,height) != (256,224):
            raise ValueError('Native unscaled 256x224 PPU output required')
        rgba = b''.join(bytes(pixels[(y+dy)*width+x+dx]) for dy in range(11) for dx in range(12))
        entries.append(dict(weapon=name,sourceImage=path.name,
                            sourceImageSha256=hashlib.sha256(path.read_bytes()).hexdigest().upper(),
                            sourceRectangle=[x,y,12,11],rgba=base64.b64encode(rgba).decode()))
    result = dict(schema=1,game=game,romSha1=manifest['romSha1'],core=core,
                  captureScript='tools/parity/capture_weapon_meter.py',
                  width=12,height=11,entries=entries,
                  scope='Unscaled opaque interior of the native gameplay meter lower cap; not equipment-menu artwork')
    destination=root/'EnemyExtractor/Data/WeaponHud'/f'{game}.json'
    destination.parent.mkdir(parents=True,exist_ok=True)
    destination.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
    print(destination)


if __name__ == '__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--game',choices=['X1','X2','X3'],required=True)
    parser.add_argument('--capture',type=Path,required=True)
    args=parser.parse_args()
    retain(args.game,args.capture)
