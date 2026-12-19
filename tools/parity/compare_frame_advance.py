"""Verify two --audit-frames captures of the same BK2, including frame zero."""
import argparse
import csv
import hashlib
import json
from pathlib import Path


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def validate(folder, mode):
    config = json.loads((folder / 'config.json').read_text(encoding='utf-8-sig'))
    meta = json.loads((folder / 'metadata.json').read_bytes())
    if (meta.get('capture_mode') != mode or not meta['accurate_video'] or
            config['ClockThrottle'] != (mode == 'normal') or config['Unthrottled'] or
            config['FrameSkip'] or config['SpeedPercent'] != 100 or config['AutoMinimizeSkipping']):
        raise ValueError(f'Invalid {mode} configuration')
    count = meta['frames'] + 1
    for filename, key in (('domains.csv', 'memory_sha256'), ('scene.bin', 'scene_sha256'),
                          ('frames.csv', 'trace_sha256')):
        if digest(folder / filename) != meta[key]:
            raise ValueError(f'{mode}: changed {filename}')
    if (folder / 'scene.bin').stat().st_size != meta['scene_bytes_per_frame'] * count:
        raise ValueError(f'{mode}: incomplete WRAM trace')
    with (folder / 'domains.csv').open(newline='') as stream:
        fields, *memory = csv.reader(stream)
    if len(memory) != count or len(meta['screen_sha256']) != count or 'WRAM:131072' not in fields:
        raise ValueError(f'{mode}: incomplete frame audit')
    for i, row in enumerate(memory):
        if row[0] != str(i) or len(row) != len(fields) or not all(row):
            raise ValueError(f'{mode}: incomplete memory sample {i}')
        if digest(folder / f'native-{i}.png') != meta['screen_sha256'].get(str(i)):
            raise ValueError(f'{mode}: invalid image {i}')
    return meta, fields, memory


def compare(normal, stepped):
    a, fields, rows = validate(normal, 'normal')
    b, columns, other = validate(stepped, 'frame-advance')
    identity = ('movie_sha256', 'rom_sha1', 'core', 'frames')
    if fields != columns or any(a[k] != b[k] for k in identity):
        raise ValueError('Mismatched movie, core, ROM, length or memory domains')
    ordered_images = hashlib.sha256()
    for i, (r, s) in enumerate(zip(rows, other)):
        for name, first, second in zip(fields, r, s):
            if first != second:
                raise ValueError(f'{name} differs at frame {i}')
        if a['screen_sha256'][str(i)] != b['screen_sha256'][str(i)]:
            raise ValueError(f'Image differs at frame {i}')
        ordered_images.update(bytes.fromhex(a['screen_sha256'][str(i)]))
    for key in ('trace_sha256', 'scene_sha256', 'memory_sha256'):
        if a[key] != b[key]:
            raise ValueError(f'Different {key}')
    return {**{k: a[k] for k in (*identity, 'movie', 'memory_sha256', 'scene_sha256', 'trace_sha256')},
            'samplesIncludingInitial': len(rows), 'domains': fields[1:],
            'distinctImages': len(set(a['screen_sha256'].values())),
            'orderedImageDigestSHA256': ordered_images.hexdigest().upper(),
            'normalSeconds': a['emulator_seconds'], 'steppedSeconds': b['emulator_seconds']}


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('normal', type=Path)
    parser.add_argument('stepped', type=Path)
    args = parser.parse_args()
    print(json.dumps(compare(args.normal, args.stepped), indent=2))
