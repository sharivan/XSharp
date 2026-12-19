"""Compare the two X1 Intro Bee Blader entrances against presented BSNES frames.

Use actual managed scene positions, animation frames, camera and palettes. Test
the union of the two projected sprites after clipping. This is deliberately a
partial pixel audit: no masks for foreground shots or SNES sprite limits.
"""
import argparse
from collections import Counter
import csv
from functools import lru_cache
import gzip
import hashlib
import json
from pathlib import Path
import runpy


ROOT = Path(__file__).resolve().parents[2]
read_png = runpy.run_path(str(ROOT / 'tools/Compare-NativeSpritePixels.py'))['read_png']
WINDOWS = [(2028, 2078), (325, 383)]
PARTS = ('BeeBlader', 'BeeBladerRotor')


@lru_cache(None)
def atlas(folder, name):
    definition = json.loads((folder / (name + '.json')).read_bytes())
    width, _, image = read_png(folder / (name + '.png'))
    return definition, width, image


def color(rgb5, brightness):
    def expand(value):
        v = (value * brightness + 7) // 15
        return v << 3 | v >> 2
    return tuple(map(expand, rgb5))


@lru_cache(None)
def sprite(folder, name, frame, palette, brightness):
    definition, width, image = atlas(folder, name)
    part = definition['Frames'][frame]
    colors = {}
    for index, rgba in enumerate(definition['Palette']):
        if palette == 'flashingPalette':
            rgb5 = (32 - index, 31, 31)
        elif palette == 'Bee Blader - Intro':
            rgb5 = tuple(max(0, c // 8 - k) for c, k in zip(rgba, (7, 7, 3)))
        else:
            raise ValueError(f'Unexpected palette {palette}')
        colors.setdefault(tuple(rgba), color(rgb5, brightness))
    return [(x - part['OriginX'], y - part['OriginY'], colors[rgba])
            for y in range(part['Height']) for x in range(part['Width'])
            if (rgba := image[(y + part['Top']) * width + x + part['Left']])[3]]


def project(folder, scene, camera):
    pixels = {}
    for name in PARTS:
        for e in scene['entities']:
            if e['type'] != name or e['MarkedToRemove'] or not e['sprite']['Visible']:
                continue
            state = e['sprite']
            ox = e['x'] // 65536 - camera[0]
            oy = e['y'] // 65536 - camera[1]
            for dx, dy, rgb in sprite(folder, name, state['frame'], state['beePalette'], scene['GameplayBrightness']):
                x, y = ox + dx, oy + dy
                if 0 <= x < 256 and 0 <= y < 224:
                    pixels[x, y] = (rgb, name)
    return pixels


def audit(clip, capture, replay, art):
    start, end = WINDOWS[clip]
    meta = json.loads((capture / 'metadata.json').read_bytes())
    config = json.loads((capture / 'config.json').read_text(encoding='utf-8-sig'))
    if (config['Unthrottled'] or not config['ClockThrottle'] or config['SpeedPercent'] != 100
            or config['FrameSkip'] or config['AutoMinimizeSkipping'] or meta.get('accurate_video') is False):
        raise ValueError('Normal-speed reference required')
    with (replay / 'engine.csv').open(encoding='utf-8-sig') as stream:
        cameras = {int(r['frame']): (int(r['cameraX']), int(r['cameraY']))
                   for r in csv.DictReader(stream) if int(r['clip']) == clip}
    with gzip.open(replay / 'scene.jsonl.gz') as stream:
        scenes = {r['frame']: r for line in stream if (r := json.loads(line))['clip'] == clip
                  and start <= r['frame'] + 1 <= end}
    first, count, differences, hashes = {}, Counter(), {}, set()
    for frame in range(start, end + 1):
        path = capture / f'native-{frame}.png'
        digest = hashlib.sha256(path.read_bytes()).hexdigest().upper()
        if digest != meta['screen_sha256'][str(frame)]:
            raise ValueError(f'Changed reference at {frame}')
        hashes.add(digest)
        width, height, image = read_png(path)
        if (width, height) != (256, 224):
            raise ValueError(f'Unexpected viewport {width}x{height}')
        # X1 submits the current update for presentation on the next video frame.
        pixels = project(art, scenes[frame - 1], cameras[frame - 1])
        delta = Counter()
        for (x, y), (rgb, name) in pixels.items():
            first.setdefault(name, frame)
            count[name] += 1
            if rgb != image[y * width + x][:3]:
                delta[name] += 1
        if delta:
            differences[str(frame)] = dict(delta)
    if len(hashes) != end - start + 1 or set(first) != set(PARTS):
        raise ValueError('Missing actor or repeated presentation in this moving scene')
    return dict(movie=meta['movie'], movieSHA256=meta['movie_sha256'], core=meta['core'],
                firstFrame=start, lastFrame=end, uniqueImages=len(hashes), firstProjected=first,
                opaqueSamples=dict(count), differentSamplesByFrame=differences)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('captures', type=Path, nargs=2)
    parser.add_argument('replays', type=Path)
    parser.add_argument('--art', type=Path, default=ROOT / 'XSharp.Bosses.X1/Assets/Enemies')
    parser.add_argument('--check', type=Path, help='Compare to the stored JSON receipt')
    args = parser.parse_args()
    rows = [audit(i, capture, args.replays / f'paced{i}', args.art)
            for i, capture in enumerate(args.captures)]
    print(json.dumps(rows, indent=2))
    if args.check and rows != json.loads(args.check.read_bytes()):
        raise ValueError('Bee Blader pixel coverage changed')


if __name__ == '__main__':
    main()
