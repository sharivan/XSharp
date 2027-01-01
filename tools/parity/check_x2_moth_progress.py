"""Check all covered X2 Moth slope-jump fields offline. This does not verify the whole scene."""
import argparse
from collections import Counter
import json
from pathlib import Path
import re
import sys

import compare_movie_scene as scene
from movie_scene_actors import exact
import movie_scene_actors_x2 as x2
from verified_movies import require


MOVIE = 'Moth Stage (slope jumps).bk2'
BK2 = '26482fad63e26442512c13c94f363b89c96d8e4d52c3a543f3abb9971b1d0dcf'
WRAM = '37490f70940f29c7f1eff1839dcfe05ad5f9279a593c8cd7f88be2916d26ed24'
STATES = 569  # State zero plus one state after each of the 568 original inputs.
EXTERNAL = {'capturedHolds', 'capturedScriptedInputs', 'scriptedInputs', 'externalSchedule', 'referenceHolds'}
FIELDS = ('position', 'velocity', 'health', 'camera', 'rng', 'stage', 'checkpoint',
          'controllerFamily', 'rawStateFamily', 'image', 'imageTimer', 'bounds', 'requestedBounds',
          'motionCameraHealthRng', 'logicCounter', 'brightness', 'invincibilityTimer', 'healthCapacity',
          'lives', 'heartTankCount', 'armorMask', 'subTanks', 'weaponMask', 'weaponEnergy',
          'chargePhase', 'chargeClock', 'chargePaletteTimer', 'selectedWeaponOffset')
ANIMATION_FIELDS = ('image', 'frameFlags', 'timer', 'flags', 'scriptAddress', 'cachedFrame', 'dispatch')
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
        # Current traces include the READY owner. This initialized run
        # has no READY task on any display, including state zero.
        if 'readyTask' in timing:
            clock['readyTask'] = None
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


def actor(count, kind, always, *conditional):
    """Pin the number of comparisons per selector, including fields only valid in some phases."""
    groups = ((count, always), *conditional)
    return count, kind, {field: n for n, names in groups for field in names.split()}


ANIMATION = 'animationRemaining animationFlags animationFrame animationScript'
VISUAL = 'position drawRequested facingRight ' + ANIMATION
ENEMY = 'health step velocity facingRight ' + ANIMATION
HOOK = (VISUAL + ' routine pose displayedFrame phase velocity referenceX referenceY contact launchFacingRight '
        'carrying slotAddress carriedSlot')
CLOCKS = ('paletteInstruction', 'paletteRemaining')
ACTORS = {
    ('pool0AE8', 0): actor(1707, x2.armor.FOLLOWER, 'activation initialization ordinal drawGate baseSheet attributes '
                           'sheet scratch18 field19 position image pending submitted'),
    ('pool0B48', 1): actor(330, x2.CHARGE_PARTICLE, 'initialized position facingRight particleStage particleImage'),
    ('pool0B48', 3): actor(477, x2.LINK, VISUAL + ' initialized segmentIndex charged displayedFrame '
                           'slotAddress hookOwner'),
    ('enemy', 0x49): actor(180, x2.DISK_BOY, 'position',
                          (178, ENEMY + ' action proximityBand shieldCondition shieldEnabled diskOutstanding'),
                          (118, 'timer')),
    ('enemy', 0x4A): actor(179, x2.SHIELD, 'position', (178, ENEMY + ' action owner')),
    ('enemy', 0x11): actor(224, x2.HANGING, 'position routine', (220, ENEMY + ' action'), (218, 'support')),
    ('enemy', 0x16): actor(94, x2.ROBOT, 'position routine', (92, ENEMY + ' layer flicker')),
    ('weapon', 0x0C): actor(32, x2.HOOK, HOOK, (30, 'ropeGunX'), (28, 'timer'), (13, 'material')),
    ('weapon', 0x15): actor(39, x2.HOOK, HOOK + ' savedPhase', (38, 'ropeGunX'), (28, 'timer'), (13, 'material')),
    ('projectile', 0x20): actor(101, x2.DISK, 'position routine owner assembly drawRequested facingRight',
                              (100, 'health action reference lifetime gravity brake contactDamage hitbox '
                                    'displayedFrame velocity ' + ANIMATION), (43, 'wait')),
    ('effect', 0x33): actor(933, x2.PALETTE, 'position paletteProgram palettePhase', (888, ' '.join(CLOCKS))),
    ('effect', 0x31): actor(325, x2.GAMEPLAY + 'NativeDashDust', VISUAL + ' velocity'),
    ('effect', 0x10): actor(12, x2.GAMEPLAY + 'NativeWallKickDust', VISUAL),
    ('effect', 0x0F): actor(87, x2.SUPPORT, VISUAL + ' anchorY verticalStep supportRemaining'),
    ('effect', 0x0B): actor(30, x2.GAMEPLAY + 'NativeDashSpark', VISUAL),
    ('event', 0x00): actor(755, x2.LOCK, 'marker phase'),
    ('event', 0x0B): actor(35, x2.CHECKPOINT, 'marker phase activation target'),
    ('event', 0x15): actor(126, x2.CROSSING, 'marker phase forward backward side'),
    ('event', 0x17): actor(101, x2.CROSSING, 'marker phase forward backward side'),
}
SLOTS = {pool: range(start, end, stride) for pool, start, end, stride in x2.POOLS}


class ActorProgress:
    def __init__(self):
        self.seen = set()
        self.counts = Counter()
        self.totals = Counter()
        self.palette_phases = Counter()
        self.shields = Counter()

    def __call__(self, row):
        pool = row['pool']
        require(pool in SLOTS, f'Unknown native pool {pool}')
        frame, address, selector = row['frame'], row['address'], row['nativeSelector']
        where = f'{pool} frame {frame} slot {address}'
        require(type(frame) is int and 0 <= frame < STATES and type(address) is int and address in SLOTS[pool]
                and (frame, address) not in self.seen and type(selector) is int and (pool, selector) in ACTORS,
                f'Unexpected actor at {where}')
        count, kind, required = ACTORS[pool, selector]
        require(matches(row, dict(outcome='matched', managedSelector=selector, type=kind)),
                f'Incorrect actor match at {where}')
        fields = row['fields']
        if kind == x2.SHIELD:
            mode = fields.get('routine', {})
            native, status = mode.get('native'), mode.get('status')
            require(type(native) is int and native in (2, 4) and
                    ((status == 'equal' and exact(native, mode.get('managed'))) or
                     (status == 'unavailable' and 'managed' in mode and mode['managed'] is None)),
                    f'Incorrect shield routine at {where}')
            self.shields[native, status] += 1
        if kind == x2.PALETTE:
            phase = fields.get('palettePhase', {}).get('native')
            require(type(phase) is int and phase in (0, 2, 4), f'Unknown palette phase at {where}')
            self.palette_phases[phase] += 1
            # Before initialization +$13..15 belong to the previous slot owner.
            require(all((k in fields) == (phase == 4) for k in CLOCKS), f'Wrong palette clock at {where}')
        for name, samples in required.items():
            if samples < count and name not in fields:
                continue
            item = fields.get(name, {})
            require(item.get('status') == 'equal' and exact(item['native'], item['managed']),
                    f'Incorrect {name} at {where}')
            self.totals[pool, selector, name] += 1
        self.seen.add((frame, address))
        self.counts[pool, selector] += 1

    def check_routines(self, stored, recomputed, base):
        # Enemy draw requests entered the report with the shield mode.
        # Older traces have no such mode. The reader marks all 179 absent.
        legacy = 'drawRequested' not in stored
        status = 'unavailable' if legacy else 'equal'
        require(self.shields == {(2, status): 178, (4, status): 1}, 'Changed shield routines')
        count = ACTORS['enemy', 0x4A][0]
        measured, missing = (0, count) if legacy else (count, 0)
        for scores, absent in ((stored, 0), (recomputed, missing)):
            require(matches(scores.get('routine'), dict(equal=base + measured, different=0, unavailable=absent)),
                    'Changed enemy routine scores')
        return dict(equal=measured, unavailable=missing)

    def report(self, receipt, result):
        require(self.counts == {key: spec[0] for key, spec in ACTORS.items()}, 'Incomplete actor samples')
        require(self.palette_phases == {0: 3, 2: 42, 4: 888}, 'Unexpected palette activity')
        counts, totals = Counter(), Counter()
        for (pool, selector), (count, _, required) in ACTORS.items():
            counts[pool] += count
            for name, samples in required.items():
                require(self.totals[pool, selector, name] == samples, f'Incomplete {pool} {selector:#x} {name}')
                totals[pool, name] += samples
        comparisons = sum(totals.values())
        enemies = [source['actorComparison']['pools']['enemy']['metrics'] for source in (receipt, result)]
        shields = self.check_routines(*enemies, totals.pop(('enemy', 'routine')))
        for source in (receipt, result):
            actors = source['actorComparison']
            require(matches(actors, dict(states=STATES, wholeSceneParity=False)), 'Invalid actor receipt')
            managed = actors['managed']
            eligible, unassigned = managed['eligible'], managed['withoutSlot']
            require(type(eligible) is int and type(unassigned) is int and unassigned >= 0 and
                    eligible - unassigned == len(self.seen) and
                    all(exact(0, managed.get(k, 0)) for k in ('outsidePoolLinks', 'conflictingSlots')),
                    'Managed slot claims do not match occupied slots')
            for pool in SLOTS:
                count = counts[pool]
                require(matches(actors['pools'][pool], dict(matched=count, occupied=count, emptyLinked=0,
                        ambiguous=0, unlinked=0, selectorMismatch=0, unmappedSelector=0)), f'Incomplete {pool}')
            for (pool, field), total in totals.items():
                score = actors['pools'][pool]['metrics'].get(field)
                require(matches(score, dict(equal=total, different=0, unavailable=0)),
                        f'Changed {pool} {field} scores')
        return dict(actorSamples=dict(counts), actorComparisons=comparisons, shieldRoutines=shields,
                    activePaletteClocks=self.palette_phases[4])


def compare_receipt(receipt, result):
    require(matches(result, dict(status='compared', sceneSha256=WRAM, traceSha256=receipt['traceSha256'],
                                 wholeSceneParity=False, observedStates=STATES, comparedStates=STATES))
            and result['unmapped'] == receipt['unmapped'], 'Changed trace or native evidence')
    for source in (result, receipt):
        script = source.get('x2PlayerAnimation')
        require(matches(script, dict(status='compared', updates=STATES-1, restarts=0, shots=3)),
                'Missing X2 animation observer, update or launch')
        for group, owner, fields in (('scene', source, FIELDS), ('animation', script, ANIMATION_FIELDS)):
            for key in fields:
                score = owner['metrics'].get(key)
                require(matches(score, dict(equal=STATES, different=0, unavailable=0)),
                        f'{group}.{key} regressed: {score}')


def check(movies, run, captures):
    movie = movies / MOVIE
    entry = one(scene.document(scene.ROOT / 'docs/parity/movie-coverage.json')['movies'])
    receipt, sources = validate(scene.inspect_movie(movie), entry, scene.document(run / 'report.json'))
    timeline = Timeline()
    actors = ActorProgress()
    trace = run / (movie.stem + '.jsonl.gz')
    require(not (run / (movie.stem + '.failure.json')).exists(), 'Conflicting failure receipt')
    result = scene.compare(movie, trace, entry, captures, observer=timeline, actor_observer=actors)
    require(timeline.count == STATES, 'Incomplete timeline')
    compare_receipt(receipt, result)
    return dict(schema='xsharp-x2-moth-progress-v1', wholeSceneParity=False, movie=MOVIE, states=STATES,
                movieSha256=BK2, sceneSha256=WRAM, traceSha256=result['traceSha256'], sources=sources,
                equalFields=FIELDS, equalAnimationFields=ANIMATION_FIELDS, unmapped=result['unmapped'],
                **actors.report(receipt, result))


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
