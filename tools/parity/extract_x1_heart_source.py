"""Retain reviewed X1 heart acquisition code and the original Iceless item clock."""
import argparse
import csv
import gzip
import hashlib
import json
from pathlib import Path
from extract_x1_ladder_source import ROOT, extract, load

SPANS = [
    (0x80D22C, 4, 'Player controller dispatch precedes the small-object pool'),
    (0x80D25A, 13, 'Small-object pool selection follows the player controller'),
    (0x81EAD3, 74, 'Heart setup: capacity/dead guard, freeze pools, save player state, tick4 and wait80'),
    (0x81EB1D, 13, 'Decrement wait80, then enter the two-point recovery phase'),
    (0x81EB2A, 56, 'Increment capacity and HP every four updates before recovery audio; cap32'),
    (0x81EB62, 32, 'Restore dispatchers and saved player state on the following update'),
    (0x849FAD, 28, 'Player state restoration performs an RNG draw before the ROM-mirror check'),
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
    offsets = {a: -22 if a >> 16 == 0x80 else 16 if a >> 16 == 0x81 else 5 for a, _, _ in SPANS}
    operands = {0x81EAD3: [(60, 3, 5)], 0x81EB62: [(27, 3, 5)]}
    receipt = extract(args.rom, args.revision_rom, SPANS, offsets, (-22,), operands)
    receipt['reviewedLongOperandRelocations'] = [
        dict(span=f'{a:06X}', offset=o, width=w, revisionDelta=d)
        for a, rows in operands.items() for o, w, d in rows]
    receipt['sourceOrdering'] = 'Player moves before small-item contact; ticks at contact+84/+88; cleanup at+89 restores player state after its frozen pass and consumes one RNG draw'
    root = ROOT / 'docs/parity/iceless'
    meta = json.loads((root / 'native/metadata.json').read_text(encoding='utf-8-sig'))
    scene = gzip.decompress((root / 'native/scene.bin.gz').read_bytes())
    assert hashlib.sha256(scene).hexdigest().upper() == meta['scene_sha256']
    rows = list(csv.DictReader((root / 'native/frames.csv').open(encoding='utf-8-sig')))
    states = []
    for f in range(228, 320):
        row = rows[f]
        item = scene[f*8192+0x1628:f*8192+0x1658]
        states.append(dict(frame=f, health=int(row['health']) & 127,
                           rng=int(row['rng']), state=int(row['state']), substate=int(row['substate']),
                           x=int(row['x']), y=int(row['y']), vx=int(row['vx']), vy=int(row['vy']),
                           itemFlags=item[0], itemState=item[1], itemSubstate=item[3],
                           tick=item[0x26], waitOrRemaining=item[0x27]))
    fixture = dict(movieSha256=meta['movie_sha256'], sceneSha256=meta['scene_sha256'],
                   itemSlot='001628', contactFrame=229, hpIncrementFrames=[313, 317],
                   cleanupFrame=318, firstResumedMotionFrame=319, frames=states,
                   scope='Read-only native player/item/HP/RNG clock; not a complete native actor-state import')
    for name, value in [('heart-source.json', receipt), ('heart-fixture.json', fixture)]:
        (root / name).write_text(json.dumps(value, indent=2)+'\n', encoding='utf-8')
    print('Retained X1 heart source and92-state Iceless acquisition fixture.')
