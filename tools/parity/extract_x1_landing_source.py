"""Retain X1 floor/landing code and distinguish the native stale-slot platform carry."""
import argparse
import gzip
import hashlib
import json
from pathlib import Path
from extract_x1_ladder_source import ROOT, extract, fixture, load

SPANS = [
    (0x818561, 12, 'Falling consumes preceding floor contact and dispatches landing'),
    (0x8185FF, 56, 'Landing initializes countdown4, consumes one tick immediately, returns idle at zero'),
    (0x849242, 104, 'Floor probes center then left and right at current integer position'),
    (0x8495C4, 88, 'Floor dispatch records contact for the following controller update'),
    (0x8496B5, 30, 'Flat floor pushout writes integer Y, preserving fractional position and stored velocity'),
    (0x8797B0, 71, 'Hover Platform initializer does not clear the reused slot contact byte2C'),
    (0x8797F7, 25, 'Platform moves before the rider helper consumes old contact'),
    (0x84AB77, 44, 'Rider helper adds object integer displacement before refreshing overlap/contact'),
]

if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom', type=Path, required=True)
    parser.add_argument('--revision-rom', type=Path)
    args = parser.parse_args()
    if load(args.rom)[1] != '449A00631208FBCC8D58209E66D0D488674B7FB1':
        parser.error('--rom must be X1 USA1.0')
    if args.revision_rom and load(args.revision_rom)[1] != 'C65216760BA99178100A10D98457CF11496C2097':
        parser.error('--revision-rom must be X1 USA Rev1')
    offsets = {a: 10 if a >> 16 == 0x81 or a == 0x84AB77 else 0 for a, _, _ in SPANS}
    receipt = extract(args.rom, args.revision_rom, SPANS, offsets, (10,), {0x8797F7: [(23, 2, 10)]})
    receipt['reviewedLongOperandRelocations'] = [dict(span='8797F7', offset=23, width=2, revisionDelta=10)]
    receipt['sourceOrdering'] = 'Integrate falling; resolve integer-only floor contact; consume it next controller update; four stationary landing updates then initialize idle'
    scene = gzip.decompress((ROOT/'docs/parity/iceless/native/scene.bin.gz').read_bytes())
    meta = json.loads((ROOT/'docs/parity/iceless/native/metadata.json').read_text(encoding='utf-8-sig'))
    assert hashlib.sha256(scene).hexdigest().upper() == meta['scene_sha256']
    receipt['reusedPlatformSlot'] = '000EA8'
    receipt['nativePlatformStates'] = []
    for f in [228, 229, 318, 319, 320]:
        a = scene[f*8192+0xEA8:f*8192+0xF38]
        receipt['nativePlatformStates'].append(dict(frame=f, active=a[0], routine=a[1],
            type=a[10], variant=a[11], oldContact=a[0x2C],
            x=int.from_bytes(a[4:7],'little'), y=int.from_bytes(a[7:10],'little'),
            oldX=int.from_bytes(a[0x22:0x24],'little'),oldY=int.from_bytes(a[0x24:0x26],'little')))
    data = fixture(348, 848)
    data['frames'] = data['frames'][319:]
    data['scope'] = 'Native319..348 after stale-slot platform carry; falling, floor contact, four-update landing and stationary idle'
    for name, value in [('landing-source.json',receipt),('landing-fixture.json',data)]:
        (ROOT/'docs/parity/iceless'/name).write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
    print('Retained X1 floor/landing source, platform slot evidence and30-state landing fixture.')
