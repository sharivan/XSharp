"""Join contiguous X1 movie references for one uninterrupted XSharp replay.

Pass --segment MOVIE CAPTURE for each source in order. Run XSharp.X1MovieParity
with OUTPUT/inputs.bk2 and OUTPUT as reference. Preserve the first movie's
start state across joins. Local frame = global frame - offset.
"""
import argparse
import gzip
import hashlib
import json
import shutil
from pathlib import Path
import zipfile

from audit_movie_motion import require, sha256

STRIDE = 8192


def join_segments(parts):
    inputs, rows, scene, offsets = [], [], bytearray(), []
    for label, log, samples, memory, identity in parts:
        count = len(log) - 3
        require(count > 0 and log[0] == b'[Input]' and log[1].startswith(b'LogKey:')
                and log[-1] == b'[/Input]' and all(x.startswith(b'|') for x in log[2:-1]),
                f'{label}: malformed input log')
        require(len(samples) == count + 2 and len(memory) == STRIDE * (count + 1)
                and all(line.startswith(f'{i},'.encode()) for i, line in enumerate(samples[1:])),
                f'{label}: expected consecutive samples including frame zero')
        if not offsets:
            source = identity
            inputs.extend(log[:2])
            rows.extend(samples[:2])
            scene.extend(memory[:STRIDE])
        require(identity == source and inputs[:2] == log[:2] and rows[0] == samples[0],
                f'{label}: incompatible core, ROM or layout')
        require(scene[-STRIDE:] == memory[:STRIDE], f'{label}: discontinuous low WRAM')
        offset = len(rows) - 2
        offsets.append(offset)
        inputs.extend(log[2:-1])
        rows.extend(str(offset + i).encode() + b',' + row.split(b',', 1)[1]
                    for i, row in enumerate(samples[2:], 1))
        scene.extend(memory[STRIDE:])
    require(len(offsets) >= 2, 'At least two segments are required')
    return inputs + [b'[/Input]'], rows, scene, offsets


def read_segment(movie, capture):
    meta = json.loads((capture/'metadata.json').read_text(encoding='utf-8-sig'))
    trace = capture/'frames.csv'
    raw = capture/'scene.bin'
    memory = raw.read_bytes() if raw.exists() else gzip.decompress((capture/'scene.bin.gz').read_bytes())
    require(sha256(movie) == meta['movie_sha256'] and sha256(trace) == meta['trace_sha256']
            and hashlib.sha256(memory).hexdigest().upper() == meta['scene_sha256'],
            f'{movie.name}: source hash mismatch')
    with zipfile.ZipFile(movie) as archive:
        header = archive.read('Header.txt')
        fields = dict(line.split(' ', 1) for line in header.decode('utf-8-sig').splitlines() if ' ' in line)
        log = archive.read('Input Log.txt').splitlines()
    identity = (fields['Core'], fields['SHA1'])
    require(identity == (meta['core'], meta['rom_sha1']) and meta['frames'] == len(log) - 3
            and meta['scene_bytes_per_frame'] == STRIDE, f'{movie.name}: capture metadata mismatch')
    return (movie.name, log, trace.read_bytes().splitlines(), memory, identity), meta, header


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--segment', action='append', nargs=2, type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    parts, metadata, headers = zip(*(read_segment(*pair) for pair in args.segment))
    log, rows, memory, offsets = join_segments(parts)
    root = args.output
    root.mkdir(parents=True, exist_ok=False)
    movie = root/'inputs.bk2'
    with zipfile.ZipFile(args.segment[0][0]) as first, zipfile.ZipFile(movie, 'x') as archive:
        # The first header still declares its starting state. Later segments
        # contribute inputs only, even if the first segment is itself a join.
        for key in ('BizState 1.0', 'BizVersion.txt', 'SyncSettings.json',
                    'Core.bin.zst', 'Core.bin', 'Core.txt', 'Core',
                    'SaveRam.bin.zst', 'SaveRam.bin', 'SaveRam'):
            if key in first.namelist():
                with first.open(key) as source, archive.open(zipfile.ZipInfo(key), 'w') as target:
                    shutil.copyfileobj(source, target)
        for key, value in [('Header.txt', headers[0]), ('Input Log.txt', b'\r\n'.join(log)+b'\r\n')]:
            archive.writestr(zipfile.ZipInfo(key), value)
    (root/'frames.csv').write_bytes(b'\n'.join(rows) + b'\n')
    (root/'scene.bin').write_bytes(memory)
    result = dict(movie=movie.name, movie_sha256=sha256(movie), frames=len(rows)-2,
                  core=metadata[0]['core'], rom_sha1=metadata[0]['rom_sha1'],
                  trace_sha256=sha256(root/'frames.csv'), scene_sha256=sha256(root/'scene.bin'),
                  scene_bytes_per_frame=STRIDE,
                  segments=[dict(offset=offset, capture=meta) for offset, meta in zip(offsets, metadata)])
    (root/'metadata.json').write_text(json.dumps(result, indent=2)+'\n', encoding='utf-8')


if __name__ == '__main__':
    main()
