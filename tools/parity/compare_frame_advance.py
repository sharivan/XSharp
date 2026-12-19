"""Verify two --audit-frames captures of the same BK2, including frame zero."""
import argparse
import csv
import hashlib
import json
import re
from pathlib import Path


BSNES_DOMAINS = ['WRAM:131072', 'VRAM:65536', 'CGRAM:512', 'OAM:544']
SHA256 = re.compile(r'[0-9A-Fa-f]{64}')


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def read_trace(path, mode, count):
    with path.open(encoding='utf-8-sig', newline='') as stream:
        reader = csv.reader(stream)
        header = next(reader, None)
        if not header or header[0] != 'frame' or len(header) < 2:
            raise ValueError(f'{mode}: invalid {path.name} header')
        rows = list(reader)
    if len(rows) != count:
        raise ValueError(f'{mode}: expected {count} samples in {path.name}, found {len(rows)}')
    for i, row in enumerate(rows):
        if len(row) != len(header) or row[0] != str(i) or not all(row):
            raise ValueError(f'{mode}: invalid {path.name} sample {i}')
    return header, rows


def validate(folder, mode):
    config = json.loads((folder / 'config.json').read_text(encoding='utf-8-sig'))
    meta = json.loads((folder / 'metadata.json').read_bytes())
    if (meta.get('capture_mode') != mode or not meta['accurate_video'] or
            config['ClockThrottle'] != (mode == 'normal') or config['Unthrottled'] or
            config['FrameSkip'] or config['SpeedPercent'] != 100 or config['AutoMinimizeSkipping']):
        raise ValueError(f'Invalid {mode} configuration')
    if type(meta['frames']) is not int or meta['frames'] < 0:
        raise ValueError(f'{mode}: invalid frame count')
    if (not isinstance(meta.get('movie_sha256'), str) or not SHA256.fullmatch(meta['movie_sha256']) or
            not isinstance(meta.get('rom_sha1'), str) or not re.fullmatch(r'[0-9A-Fa-f]{40}', meta['rom_sha1'])):
        raise ValueError(f'{mode}: invalid movie or ROM hash')
    count = meta['frames'] + 1
    for filename, key in (('domains.csv', 'memory_sha256'), ('scene.bin', 'scene_sha256'),
                          ('frames.csv', 'trace_sha256')):
        if digest(folder / filename) != meta[key]:
            raise ValueError(f'{mode}: changed {filename}')
    if meta['scene_bytes_per_frame'] != 8192 or (folder / 'scene.bin').stat().st_size != 8192 * count:
        raise ValueError(f'{mode}: incomplete WRAM trace')
    read_trace(folder / 'frames.csv', mode, count)
    fields, memory = read_trace(folder / 'domains.csv', mode, count)
    if ('WRAM:131072' not in fields or
            (meta['core'] == 'BSNESv115+' and fields[1:] != BSNES_DOMAINS)):
        raise ValueError(f'{mode}: unexpected memory domains {fields[1:]}')
    if not isinstance(meta.get('screen_sha256'), dict) or len(meta['screen_sha256']) != count:
        raise ValueError(f'{mode}: incomplete frame audit')
    for i, row in enumerate(memory):
        for domain, value in zip(fields[1:], row[1:]):
            if not SHA256.fullmatch(value):
                raise ValueError(f'{mode}: invalid {domain} hash at frame {i}')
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


def repeated_images(images, fields, rows):
    """Separate a held display from a repeated memory sample, ignoring the frame number."""
    video = [i for i, field in enumerate(fields) if field.partition(':')[0] in ('VRAM', 'CGRAM', 'OAM')]
    repeats = changed = video_changed = 0
    for i in range(1, len(rows)):
        if images[str(i)] != images[str(i - 1)]:
            continue
        repeats += 1
        before, after = rows[i - 1], rows[i]
        changed += before[1:] != after[1:]
        video_changed += any(before[k] != after[k] for k in video)
    return dict(repeatedImages=repeats, repeatedWithMemoryChange=changed,
                repeatedWithVideoMemoryChange=video_changed)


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
    # Derived diagnostics keep old receipts valid. Their inputs (image order
    # and domain trace) are already verified against the recorded digests.
    result.update(repeated_images(a['screen_sha256'], fields, rows))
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
