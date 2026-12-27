"""Check an unassisted MovieSceneTrace against reviewed X2 player-only CSVs."""
import argparse
import csv
import hashlib
import io
import json
from pathlib import Path

import compare_movie_scene as scene
from verified_movies import ROOT, require


HEADER = 'frame,lag,stage,mode,mode_substate,x,y,vx,vy,gravity,state,substate,health,camera_x,camera_y'.split(',')
FIELDS = ('position', 'velocity', 'motion', 'health', 'camera', 'stage', 'controllerFamily')
# See physics-ladders.md, physics-top-ladder-descent.md and LevelAnimationSmoke.RunX2Opening.
FAMILIES = {**scene.X23, 0x0A: ('LAND',), 0x24: ('PRE_LADDER_CLIMB',),
            0x26: ('TOP_LADDER_CLIMB',), 0x28: ('TOP_LADDER_DESCEND',), 0x2A: ('LADDER',)}


def receipts(root=ROOT):
    initial = scene.document(root / 'XSharp.Tests/Fixtures/X2/movie-captures.json')['captures']
    basic = scene.document(root / 'XSharp.Tests/Fixtures/X2/basic-weather-source.json')
    later = ('gap-scene-source', 'gator-capsule-source', 'stag-final-climb-source')
    return initial + [basic] + [scene.document(root / f'docs/parity/{name}.json') for name in later]


def read_frames(path, identity, pins):
    raw = path.read_bytes()
    digest = hashlib.sha256(raw).hexdigest()
    matches = [pin for pin in pins if pin['movie_sha256'].lower() == identity['movieSha256']
               and pin['trace_sha256'].lower() == digest]
    require(len(matches) == 1, 'Expected one reviewed BK2 and raw player CSV digest pair')
    pin = matches[0]
    first = pin['first_captured_frame']
    require(identity['game'] == 'x2' and pin['rom_sha1'].upper() == identity['romSha1']
            and pin['header']['Core'] == identity['core'] and pin['input_frames'] == identity['inputs']
            and first in (0, 1), 'Inconsistent X2 recording identity')
    rows = csv.reader(io.StringIO(raw.decode('utf-8'), newline=''))
    require(next(rows, None) == HEADER, 'Unexpected player CSV columns')
    samples = []
    for frame, fields in enumerate(rows, first):
        require(len(fields) == len(HEADER), f'Wrong column count at sample {frame}')
        sample = dict(zip(HEADER, map(int, fields)))
        require(sample['frame'] == frame, f'Nonconsecutive player CSV sample at {frame}')
        samples.append(sample)
    require(first + len(samples) == identity['inputs'] + 1, 'Incomplete or excess player CSV frames')
    return first, samples, digest


def x2_controller_name(controller):
    # Player.WallJumpAge counts the active kick before SetState(WALL_JUMP)
    # runs on update three. At the exit request GOING_UP already applies.
    age = controller.get('wallJumpAge', 0)
    require(type(age) is int and age >= 0, 'Invalid wall jump age')
    return 'WALL_JUMP' if age in (1, 2) else controller.get('controllerName')


def measurements(sample, row, ready):
    """Keep recorded coordinates during READY but do not call the undispatched $00 an idle pose."""
    camera, actor = row['camera'], row['player']
    out = {'stage': (sample['stage'], row['other']['level']['stage'])}
    if camera:
        out['camera'] = ([sample['camera_x'] << 16, sample['camera_y'] << 16], camera['position'])
    if actor and actor['state']['alive']:
        ctrl = actor['state']['player']
        # The capture uses unsigned 16.8 coordinates, signed 8.8 speeds and positive Y upward.
        # Retain all 16.16 engine bits. Physical displacement is not stored controller speed.
        pos = [sample['x'] << 8, sample['y'] << 8]
        vel = [sample['vx'] << 8, -sample['vy'] << 8]
        speed = ctrl.get('controllerVelocity')
        out['position'] = (pos, actor['position'])
        out['velocity'] = (vel, speed)
        if speed is not None:
            out['motion'] = (pos + vel, actor['position'] + speed)
        out['health'] = ((sample['health'] & 127) << 16, actor['health'])
        state, sub = sample['state'], sample['substate']
        family = FAMILIES.get(state)
        if state == 0x22 and sub in (0, 2, 4):
            family = ('SPAWN_END',) if sub == 4 else ('SPAWN',)
        if family and not ready:
            out['controllerFamily'] = (family, x2_controller_name(ctrl))
    return out


def compare(movie, trace, frames, pins=None):
    identity = scene.inspect_movie(movie)
    first, samples, digest = read_frames(frames, identity, receipts() if pins is None else pins)
    metrics = {key: dict(equal=0, different=0, unavailable=0) for key in FIELDS}
    ready = samples[0]['mode_substate'] == 2

    def observe(frame, row):
        nonlocal ready
        if frame < first:
            return  # A frame-one capture has no native observation at zero.
        sample = samples[frame - first]
        ready = ready and sample['state'] == 0
        scene.score(metrics, frame, measurements(sample, row, ready))

    # Movie hash, every input, frame zero and EOF remain mandatory even without native frame zero.
    checked = scene.compare(movie, trace, None, [], observer=observe)
    require(checked['movieSha256'] == identity['movieSha256'], 'BK2 changed during inspection')
    for metric in metrics.values():
        if difference := metric.get('firstDifference'):
            sample = samples[difference['frame'] - first]
            difference['nativeAction'] = f"{sample['state']:02X}/{sample['substate']:02X}"
    return dict(**identity, schema='xsharp-movie-player-diagnostic-v1', wholeSceneParity=False,
                scope='Recorded player motion, HP, controller family, camera origin and stage only. '
                      'No exact substate, actor, image, RNG or timing certification.',
                traceSha256=checked['traceSha256'], framesSha256=digest, observedStates=checked['observedStates'],
                comparedStates=len(samples), firstComparedFrame=first, lastComparedFrame=samples[-1]['frame'],
                metrics=metrics)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--movie', type=Path, required=True)
    parser.add_argument('--trace', type=Path, required=True)
    parser.add_argument('--frames', type=Path, required=True)
    args = parser.parse_args()
    try:
        result = compare(args.movie, args.trace, args.frames)
    except scene.ERRORS as error:
        parser.error(str(error))
    print(json.dumps(result, indent=2))


if __name__ == '__main__':
    main()
