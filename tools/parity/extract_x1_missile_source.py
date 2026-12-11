"""Retain X1 event46's invisible map receivers, destruction strips and horizontal tremor."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SHA1 = '449A00631208FBCC8D58209E66D0D488674B7FB1'
SPANS = [
    (0x87BC8B, 0x87BD70, 'Event46: fixed targets, HP32/row3, death preparation, six-update strip removal and paired explosions'),
    (0x86D234, 0x86D282, 'Six contact boxes, strip starts/counts and target coordinates'),
    (0x86EFD7, 0x86EFF5, 'Receiver resistance row3'),
    (0x84A31A, 0x84A333, 'Horizontal tremor request: duration6, amplitude5, period2'),
    (0x80E169, 0x80E19A, 'Horizontal camera tremor decrement/toggle/offset'),
    (0x848011, 0x8480ED, 'Foreground/background map-pattern decoder'),
    (0x84A462, 0x84A4AB, 'Small02 visual allocation, assembly08/subtype05 supplied by the receiver'),
]


def extract(raw):
    data = raw[512:] if len(raw) % 32768 == 512 else raw
    if hashlib.sha1(data).hexdigest().upper() != SHA1:
        raise ValueError('Unsupported X1 ROM revision')

    def read(address, count):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        return data[offset:offset + count]

    def word(address):
        return int.from_bytes(read(address, 2), 'little')

    variants = []
    for i in range(6):
        bounds = list(read(0x86D234 + i * 4, 4))
        variants.append(dict(target=[word(0x86D26A + i * 4), word(0x86D26C + i * 4)],
                             stripStart=[word(0x86D24C + i * 4), word(0x86D24E + i * 4)],
                             halfWidth=bounds[2], halfHeight=bounds[3], strips=read(0x86D264 + i, 1)[0], blank=i == 5))
    patches = []
    table = 0x84B8A2
    # Original event46 placements are in native stage05 (Storm Eagle). Resource
    # contexts of its unused sprite record are not evidence of its placed stage.
    for action in (7, 8, 9):
        address = 0x840000 | word(table + read(table + 5, 1)[0] + action * 2)
        p = address + 1
        writes = []
        segments = []
        for _ in range(64):
            flags = read(p, 1)[0]
            if flags & 127 == 0:
                break
            count = (flags & 127) >> 1
            maps = address + word(p + 5)
            dx, dy = word(p + 1), word(p + 3)
            values = [word(maps + j * 2) for j in range(count)]
            segments.append(dict(address=f'{maps:06X}', bytes=read(maps, count * 2).hex().upper()))
            writes.extend(dict(x=dx + (0 if flags & 1 else j * 16),
                               y=dy + (j * 16 if flags & 1 else 0), map=value)
                          for j, value in enumerate(values))
            p += 7
        else:
            raise ValueError('Unbounded map pattern')
        assert read(address, 1)[0] == 1 and all(w['x'] == 0 for w in writes)
        patches.append(dict(action=action, address=f'{address:06X}', program=read(address, p + 1 - address).hex().upper(),
                            mapSegments=segments, writes=writes))
    return dict(schema=1, game='X1', actor='Missile', romSha1=SHA1, variants=variants, patches=patches,
                spans=[dict(address=f'{a:06X}', length=b-a, bytes=read(a, b-a).hex(' ').upper(),
                            sha256=hashlib.sha256(read(a, b-a)).hexdigest().upper(), meaning=meaning)
                       for a, b, meaning in SPANS],
                auditStatus='Source-derived map receiver, strip/paired-cue/RNG control reviewed; common explosion05 PPU and complete stage parity remain open',
                audio='Two immediate command23 requests per removed strip, even if small visual allocation fails. No firing, generic death cue or item drop.',
                placement='Native selector0..5 becomes CenterOffset, DamageBounds, DestructionOffset, DestructionStrips and TilePattern. Proximity retains the authored placement.',
                graphics='The body clears native draw0E and has no sprite/animation setup. Its visual body is the foreground map, not group7C from the generic sprite record.')


def render(d):
    rows = ['// Generated from the pinned X1 USA ROM by extract_x1_missile_source.py.',
            'using XSharp.Math.Fixed.Geometry;', 'namespace XSharp.Gameplay.X1;',
            'public readonly record struct X1MissileVariant(Vector Target, Vector StripStart, Box Bounds, int Strips, bool Blank);',
            'public static class X1MissileData', '{', '    public static readonly X1MissileVariant[] Variants =', '    [']
    for v in d['variants']:
        x, y = v['target']; sx, sy = v['stripStart']; w, h = v['halfWidth'], v['halfHeight']
        rows.append(f'        new(new({x}, {y}), new({sx}, {sy}), new(-{w}, -{h}, {w*2}, {h*2}), {v["strips"]}, {str(v["blank"]).lower()}),')
    rows += ['    ];']
    for name, patch in zip(('EvenColumn', 'OddColumn', 'BlankColumn'), d['patches'], strict=True):
        rows.append(f'    public static readonly int[] {name} = [{", ".join(str(w["map"]) for w in patch["writes"])}];')
    damage = next(s for s in d['spans'] if s['address'] == '86EFD7')
    rows += [f'    public static readonly byte[] Damage = System.Convert.FromHexString("{damage["bytes"].replace(" ", "")}");', '}']
    return '\n'.join(rows) + '\n'


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom', type=Path, required=True)
    parser.add_argument('--check', action='store_true')
    args = parser.parse_args()
    doc = extract(args.rom.read_bytes())
    for name, text in [('docs/enemies/native/missile-controller-source.json', json.dumps(doc, indent=2) + '\n'),
                       ('XSharpShared/Engine/Enemies/X1/X1MissileData.g.cs', render(doc))]:
        path = ROOT/name
        if args.check:
            if path.read_text(encoding='utf-8-sig') != text:
                raise ValueError('Stale generated output: ' + name)
        else:
            path.write_text(text, encoding='utf-8')
    print('Verified Missile map source' if args.check else 'Extracted Missile map source')
