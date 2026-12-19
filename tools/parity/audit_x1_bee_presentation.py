"""Compare the two X1 Intro Bee Blader entrances against presented BSNES frames.

Use actual managed scene positions, animation frames, camera and palettes. Test
the union of the two projected sprites after clipping. Preserve both the
unobstructed result and the result with actual buster submissions in front.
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

from x1_buster_presentation import buster_pixels, color


ROOT = Path(__file__).resolve().parents[2]
read_png = runpy.run_path(str(ROOT / 'tools/Compare-NativeSpritePixels.py'))['read_png']
WINDOWS = [(2028, 2078), (325, 383)]
PARTS = ('BeeBlader', 'BeeBladerRotor')


@lru_cache(None)
def atlas(folder, name):
    definition = json.loads((folder / (name + '.json')).read_bytes())
    width, _, image = read_png(folder / (name + '.png'))
    return definition, width, image


@lru_cache(None)
def edge_rows(folder, name, frame, ox):
    # $80:D76A rejects a part whose left edge is at x=255. Any part that
    # starts earlier can still contribute to that last column.
    definition, _, _ = atlas(folder, name)
    coords = definition.get('X1Pieces', {}).get(str(frame))
    if coords is None:
        return None
    rows = set()
    for left, top, size in zip(*[iter(coords)] * 3, strict=True):
        if ox + left < 255 < ox + left + size:
            rows.update(range(top, top + size))
    return rows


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


def project(folder, scene, camera, *, orders=None, actors=PARTS):
    pixels = {}
    for name in actors:
        for e in scene['entities']:
            if (e['type'] != name or e['MarkedToRemove'] or e['Spawning']
                    or not e['Alive'] or not e['sprite']['Visible']):
                continue
            state = e['sprite']
            ox = e['x'] // 65536 - camera[0]
            oy = e['y'] // 65536 - camera[1]
            art_name = 'BeeBlader' if name == 'BeeBladerShot' else name
            allowed = edge_rows(folder, art_name, state['frame'], ox)
            for dx, dy, rgb in sprite(folder, art_name, state['frame'], state['beePalette'], scene['GameplayBrightness']):
                x, y = ox + dx, oy + dy
                if x == 255 and allowed is not None and dy not in allowed:
                    continue
                if 0 <= x < 256 and 0 <= y < 224:
                    if orders is not None:
                        order = state['beeOrder']
                        if order is None:
                            raise ValueError(f'No render submission for visible {name}')
                        if orders.get((x, y), -1) > order:
                            continue
                        orders[x, y] = order
                    pixels[x, y] = (rgb, name)
    return pixels


def oam_anchors(frame):
    """Read X1's shadow OBJ table, including the packed X high bits and sizes."""
    entries = Counter()
    for i in range(128):
        x, y = frame[0x700 + 4*i:0x702 + 4*i]
        if y == 224:
            continue
        flags = frame[0x900 + i//4] >> (2 * (i % 4))
        entries[x - (flags & 1) * 256, y - 256 if y > 224 else y, 16 if flags & 2 else 8] += 1
    return entries


def check_anchors(art, scene, camera, frame):
    definition, _, _ = atlas(art, 'BeeBlader')
    expected = Counter()
    for e in scene['entities']:
        if (e['type'] != 'BeeBlader' or not e['Alive'] or e['MarkedToRemove']
                or e['Spawning'] or not e['sprite']['Visible']):
            continue
        ox = e['x'] // 65536 - camera[0]
        oy = e['y'] // 65536 - camera[1]
        coords = definition['X1Pieces'][str(e['sprite']['frame'])]
        for left, top, size in zip(*[iter(coords)] * 3, strict=True):
            x, y = ox + left, oy + top
            if -16 <= x < 255 and -15 <= y < 224:
                expected[x, y, size] += 1
    if expected and (missing := expected - oam_anchors(frame)):
        raise ValueError(f"Missing Bee Blader pieces at update {scene['frame']}: {missing}")
    return sum(expected.values())


def audit(clip, capture, replay, art):
    start, end = WINDOWS[clip]
    meta = json.loads((capture / 'metadata.json').read_bytes())
    native = memoryview((capture / 'scene.bin').read_bytes())
    if (meta['scene_bytes_per_frame'] != 8192 or len(native) != (meta['frames'] + 1) * 8192
            or hashlib.sha256(native).hexdigest().upper() != meta['scene_sha256']):
        raise ValueError('Incomplete or changed native scene trace')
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
    overlaps, presented = Counter(), {}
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
        check_anchors(art, scenes[frame - 1], cameras[frame - 1],
                      native[(frame - 1) * 8192:frame * 8192])
        orders = {}
        pixels = project(art, scenes[frame - 1], cameras[frame - 1], orders=orders)
        # Enemy rounds share the hull's atlas. Keep the actor sample area
        # fixed, then composite both shot pools in submission order.
        shots = project(art, scenes[frame - 1], cameras[frame - 1],
                        orders=orders, actors=('BeeBladerShot',))
        shots.update(buster_pixels(scenes[frame - 1], cameras[frame - 1], occluders=orders))
        delta, composed = Counter(), Counter()
        for (x, y), (rgb, name) in pixels.items():
            first.setdefault(name, frame)
            count[name] += 1
            actual = image[y * width + x][:3]
            if rgb != actual:
                delta[name] += 1
            if (x, y) in shots:
                rgb, name = shots[x, y]
                overlaps[name] += 1
            if rgb != actual:
                composed[name] += 1
        if composed:
            presented[str(frame)] = dict(composed)
        if delta:
            differences[str(frame)] = dict(delta)
    if len(hashes) != end - start + 1 or set(first) != set(PARTS):
        raise ValueError('Missing actor or repeated presentation in this moving scene')
    return dict(movie=meta['movie'], movieSHA256=meta['movie_sha256'], core=meta['core'],
                firstFrame=start, lastFrame=end, uniqueImages=len(hashes), firstProjected=first,
                opaqueSamples=dict(count), differentSamplesByFrame=differences,
                overlaidSamples=dict(overlaps), differentAfterComposition=presented)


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
