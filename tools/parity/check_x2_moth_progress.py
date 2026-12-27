"""Check all covered X2 Moth slope-jump fields offline. This does not verify the whole scene."""
import argparse
import json
from pathlib import Path
import re
import sys

import compare_movie_scene as scene
from verified_movies import require


MOVIE = 'Moth Stage (slope jumps).bk2'
BK2 = '26482fad63e26442512c13c94f363b89c96d8e4d52c3a543f3abb9971b1d0dcf'
WRAM = '37490f70940f29c7f1eff1839dcfe05ad5f9279a593c8cd7f88be2916d26ed24'
STATES = 569  # State zero plus one state after each of the 568 original inputs.
EXTERNAL = {'capturedHolds', 'capturedScriptedInputs', 'scriptedInputs', 'externalSchedule', 'referenceHolds'}
FIELDS = ('position', 'velocity', 'health', 'camera', 'rng', 'stage', 'checkpoint',
          'controllerFamily', 'rawStateFamily', 'image', 'imageTimer', 'bounds', 'requestedBounds',
          'motionCameraHealthRng', 'logicCounter', 'brightness', 'invincibilityTimer', 'healthCapacity',
          'lives', 'heartTankCount', 'armorMask', 'subTanks', 'weaponMask', 'weaponEnergy')
# Managed PlayerState values through the last action visited by this recording.
ACTIONS = ('SPAWN', 'SPAWN_END', 'STAND', 'PRE_WALK', 'WALK', 'JUMP', 'GOING_UP', 'FALL',
           'LAND', 'PRE_DASH', 'DASH', 'POST_DASH', 'WALL_SLIDE', 'WALL_JUMP')


def matches(record, expected):
    return isinstance(record, dict) and all(type(record.get(k)) is type(v) and record[k] == v
                                            for k, v in expected.items())


def one(rows):
    found = [r for r in rows if r.get('movie') == MOVIE or r.get('movieSha256') == BK2]
    require(len(found) == 1, f'Expected exactly one record for {MOVIE}')
    return found[0]


def validate(identity, entry, report):
    require(matches(identity, dict(movie=MOVIE, movieSha256=BK2, inputs=STATES-1, game='x2',
                                   startsFromSavestate=True)) and matches(entry, identity)
            and matches(entry['native'], dict(kind='low-wram', firstFrame=0, lastFrame=STATES-1,
                                             sceneSha256=WRAM)), 'Wrong BK2 or source inventory')
    require(matches(report, dict(schema='xsharp-movie-scene-diagnostic-v1', wholeSceneParity=False)),
            'Invalid diagnostic report')
    launch = one(report['launches'])
    expected = dict(movie=MOVIE, movieSha256=BK2, stage='X2/01', checkpoint=0, profile='x2',
                    exitCode=0, movieStart='CoreState', x1TransferTiming=False, originalGroundJumps=True)
    require(launch.keys() == expected.keys() and matches(launch, expected), 'Unexpected LevelSmoke launch')
    receipt = one(report['movies'])
    require(EXTERNAL.isdisjoint(report) and EXTERNAL.isdisjoint(receipt), 'External replay schedule')
    require(matches(receipt, identity) and matches(receipt, dict(status='compared', wholeSceneParity=False,
            observedStates=STATES, comparedStates=STATES, sceneSha256=WRAM)), 'Incomplete Moth receipt')
    sources = dict(host=report['hostSha256'], assets=report['assets']['XSharp.Assets.X2.dll'],
                   level=report['levels']['X2/01'])
    for digest in (*sources.values(), receipt['traceSha256']):
        require(isinstance(digest, str) and re.fullmatch('[0-9a-f]{64}', digest), 'Invalid run digest')
    return receipt, sources


class Timeline:
    """Observe completed trace rows. The scene reader checks each input against the BK2."""
    def __init__(self):
        self.count = self.previous = 0

    def __call__(self, frame, row):
        level, timing = row['other']['level'], row['other']['timing']
        require(frame == self.count and row['assisted'] is False and EXTERNAL.isdisjoint(row)
                and EXTERNAL.isdisjoint(row['other']), f'Unexpected replay schedule at frame {frame}')
        if frame == 0:
            self.start = timing['engineFrame']
        clock = dict(engineFrame=self.start + frame, paused=False, ready=-1, x1MainTaskPending=False,
                     dispatched=True, freeze=False, freezeClock=0, freezeFrames=0, spriteFreeze=False,
                     spriteFreezeClock=0, spriteFreezeFrames=0)
        profile = dict(game='X2', stage=1,
                       player='x2', physics='x2', buster='x2', originalSlots=True, x1TransferTiming=False)
        require(timing.keys() == clock.keys() and matches(timing, clock) and matches(level, profile)
                and level.keys() == profile.keys() | {'checkpoint'} and type(level['checkpoint']) is int
                and (frame != 0 or level['checkpoint'] == 0) and scene.vector(row['camera'].get('foreground')),
                f'Invalid X2 profile, timing or foreground scroll at frame {frame}')
        x = row['player']['state']['player']
        keys = 0 if frame == 0 else row['input']
        action, age = x.get('controller'), x.get('wallJumpAge')
        require(matches(x, dict(physicalKeys=keys, keys=keys, lastKeys=self.previous, inputLocked=False, freezed=False))
                and type(action) is int and 0 <= action < len(ACTIONS) and ACTIONS[action] == x['controllerName']
                and type(age) is int and 0 <= age <= 14 and (1 <= age <= 13) == (action == 13)
                and EXTERNAL.isdisjoint(x),
                f'Unexpected controls or raw player state at frame {frame}')
        self.count += 1
        self.previous = keys


def compare_receipt(receipt, result):
    require(matches(result, dict(status='compared', sceneSha256=WRAM, traceSha256=receipt['traceSha256'],
                                 wholeSceneParity=False, observedStates=STATES, comparedStates=STATES))
            and result['unmapped'] == receipt['unmapped'], 'Changed trace or native evidence')
    for key in FIELDS:
        for source in (result, receipt):
            score = source['metrics'].get(key)
            require(matches(score, dict(equal=STATES, different=0, unavailable=0)), f'{key} regressed: {score}')


def check(movies, run, captures):
    movie = movies / MOVIE
    entry = one(scene.document(scene.ROOT / 'docs/parity/movie-coverage.json')['movies'])
    receipt, sources = validate(scene.inspect_movie(movie), entry, scene.document(run / 'report.json'))
    timeline = Timeline()
    trace = run / (movie.stem + '.jsonl.gz')
    require(not (run / (movie.stem + '.failure.json')).exists(), 'Conflicting failure receipt')
    result = scene.compare(movie, trace, entry, captures, observer=timeline)
    require(timeline.count == STATES, 'Incomplete timeline')
    compare_receipt(receipt, result)
    return dict(schema='xsharp-x2-moth-progress-v1', wholeSceneParity=False, movie=MOVIE, states=STATES,
                movieSha256=BK2, sceneSha256=WRAM, traceSha256=result['traceSha256'], sources=sources,
                equalFields=FIELDS, unmapped=result['unmapped'])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--movies', type=Path, required=True, help='Original BK2 directory')
    parser.add_argument('--run', type=Path, required=True, help='LevelSmoke report and managed trace directory')
    parser.add_argument('--captures', type=Path, action='append', required=True, help='Native low-WRAM capture directory')
    args = parser.parse_args()
    try:
        print(json.dumps(check(args.movies, args.run, args.captures), indent=2))
    except scene.ERRORS as error:
        print(f'X2 Moth progress check failed: {error}', file=sys.stderr)
        return 1
    return 0


if __name__ == '__main__':
    sys.exit(main())
