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


def compare_legacy(legacy, normal):
    """Assess only saved images, preserving ambiguous matches in repeated scenes."""
    metadata = json.loads((legacy / 'metadata.json').read_bytes())
    for field in ('movie_sha256', 'rom_sha1', 'core', 'frames'):
        if metadata[field] != normal[field]:
            raise ValueError(f'Unrelated legacy capture: {field}')
    frames_by_digest = {}
    for index, value in normal['screen_sha256'].items():
        frames_by_digest.setdefault(value, []).append(int(index))
    images = sorted((int(p.stem[7:]), p) for p in legacy.glob('native-*.png'))
    if not images:
        raise ValueError('Legacy capture has no images')
    mismatches = {}
    for index, path in images:
        if not 0 <= index <= normal['frames']:
            raise ValueError(f'Legacy image outside movie: {index}')
        matches = frames_by_digest.get(digest(path), [])
        if index not in matches:
            mismatches[str(index)] = sorted(matches)
    return dict(images=len(images), matching=len(images) - len(mismatches), otherMatchingIndices=mismatches,
                sceneMatches=digest(legacy / 'scene.bin') == normal['scene_sha256'],
                traceMatches=digest(legacy / 'frames.csv') == normal['trace_sha256'])


def compare(normal, stepped, reference=None, *, legacy=None):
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
    result = {k: a[k] for k in (*identity, 'movie', 'memory_sha256', 'scene_sha256', 'trace_sha256')}
    result.update(samplesIncludingInitial=len(rows), domains=fields[1:],
                  distinctImages=len(set(a['screen_sha256'].values())),
                  orderedImageDigestSHA256=ordered_images.hexdigest().upper())
    if legacy is not None:
        result['legacy'] = compare_legacy(legacy, a)
    if reference is not None:
        if 'legacy' in reference and legacy is None:
            raise ValueError('This reference also requires --legacy')
        for key, value in result.items():
            if reference.get(key) != value:
                raise ValueError(f'Frame advance reference changed: {key}')
    # Elapsed times include emulator startup and file I/O. Report them separately.
    return dict(result, normalSeconds=a['emulator_seconds'], steppedSeconds=b['emulator_seconds'])


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('normal', type=Path)
    parser.add_argument('stepped', type=Path)
    parser.add_argument('--check', type=Path, help='Require the recorded movie, memory and image digests')
    parser.add_argument('--legacy', type=Path, help='Compare sampled unthrottled images with the full normal run')
    args = parser.parse_args()
    reference = json.loads(args.check.read_bytes()) if args.check else None
    print(json.dumps(compare(args.normal, args.stepped, reference, legacy=args.legacy), indent=2))
