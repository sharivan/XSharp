"""Check entry into the Penguin arena after continuous play from the capsule."""
import argparse
import csv
import json
from pathlib import Path

from audit_movie_motion import require, sha256


def check_introduction(fight, memory, actors):
    # The boss occupies slot $0E68. The high HP bit is a native transition flag.
    for i in range(402, 549):
        frame = 3783 + i
        offset = frame * 8192 + 0xE68
        native = memory[offset:offset + 64]
        require(native[0] and native[10] == 2, f'Unexpected boss slot at {i}')
        snapshot = json.loads((actors / f'{frame}.json').read_bytes())
        bosses = [a for a in snapshot['actors'] if a['type'] == 'ChillPenguin' and a['Alive']]
        if i == 402:
            require(not bosses, 'Penguin moved before first physics update')
            continue
        require(len(bosses) == 1, f'Expected one active Penguin at {i}')
        boss = bosses[0]
        require(boss['health'] == (native[0x27] & 127), f'Boss HP mismatch at {i}')
        # Spawn subpixels survive from a previous native actor. Compare relative
        # movement without assuming XSharp inherits the contents of that slot.
        if i == 403:
            origin = boss['y'] - 0.25
            prior = memory[offset - 8192:offset - 8192 + 64]
            source_origin = int.from_bytes(prior[7:10], 'little')
            require(int(origin) == source_origin // 256, 'Wrong boss spawn height')
        displacement = int.from_bytes(native[7:10], 'little') - source_origin
        require(int(boss['x']) == int.from_bytes(native[5:7], 'little') and
                (boss['y'] - origin) * 256 == displacement, f'Boss entrance mismatch at {i}')
    for i, state in [(255, 'FALL'), (269, 'FALL'), (270, 'STAND'), (338, 'STAND'), (547, 'STAND')]:
        require(fight[i]['xsharp_state'] == state, f'Unexpected XSharp entry pose at {i}')


def verify(reference, engine):
    meta = json.loads((reference / 'metadata.json').read_bytes())
    report = json.loads((engine / 'report.json').read_bytes())
    require([s['offset'] for s in meta['segments']] == [0, 3783] and meta['frames'] == 7036,
            'Expected contiguous approach and fight')
    require(report['nativeCadenceAssistance'] and report['initialCameraBounds'] and report['muted']
            and report['completeMovie'] and report['referenceSceneSha256'] == meta['scene_sha256']
            and report['movieSha256'] == meta['movie_sha256'], 'Wrong replay or source')
    require(sha256(reference / 'scene.bin') == meta['scene_sha256'] and
            sha256(reference / 'frames.csv') == report['referenceTraceSha256'] and
            meta['segments'][1]['capture']['movie_sha256'] ==
            '8781ECC36886D69B4ECE8D429B836584FBBD974598BC0EBDE7D50FE94DA51772',
            'Fight movie or capture changed')
    with (engine / 'comparison.csv').open(newline='') as stream:
        rows = list(csv.DictReader(stream))
    require(len(rows) == 7037, 'Incomplete trace')
    for i, row in enumerate(rows[:3784+833]):
        require(int(row['frame']) == i and all(int(row[k+'_residue']) == 0 for k in ('x', 'y', 'vx', 'vy')),
                f'Frame sequence or motion precision changed at {i}')
    for i, row in enumerate(rows[:3784]):
        require(all(int(row[k]) == 0 for k in ('dx', 'dy', 'dvx', 'dvy'))
                and row['original_rng'] == row['xsharp_rng'], f'Approach regression at {i}')
    fight = rows[3783:]
    for field in ('x', 'y', 'vx', 'vy', 'camera_x', 'camera_y', 'rng', 'health'):
        bad = [i for i, row in enumerate(fight) if row['original_'+field] != row['xsharp_'+field]]
        print(field, bad[0] if bad else None, len(bad))
    for i, row in enumerate(fight[:834]):
        fields = ('x', 'y', 'vx', 'vy', 'camera_x', 'camera_y', 'health')
        if i < 594:
            fields += ('rng',)
        for field in fields:
            require(row['original_'+field] == row['xsharp_'+field],
                    f'Fight {i}: {field} {row["original_"+field]} vs {row["xsharp_"+field]}')
    for i in range(548, 594):
        snapshot = json.loads((engine / 'actors' / f'{3783+i}.json').read_bytes())
        boss = next(a for a in snapshot['actors'] if a['type'] == 'ChillPenguin')
        require(boss['health'] == (32 if i < 572 else 29), f'First buster contact changed at {i}')
    for i, state in [(84, 24), (136, 28), (254, 30), (547, 0)]:
        require(int(fight[i]['original_state']) == state, f'Unexpected source state at {i}')
    check_introduction(fight, (reference / 'scene.bin').read_bytes(), engine / 'actors')
    require(fight[548]['xsharp_state'] == 'STAND', 'Player did not return to idle')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    args = parser.parse_args()
    verify(args.reference, args.engine)
