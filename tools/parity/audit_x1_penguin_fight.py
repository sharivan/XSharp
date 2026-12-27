"""Check entry into the Penguin arena after continuous play from the capsule."""
import argparse
import csv
import json
from pathlib import Path

from audit_movie_motion import require, sha256
from audit_x1_lifetimes import audit_lifetimes
from audit_x1_penguin_ending import verify_ending_prefix


# Assembly $67. Map the engine tick within each registered animation to
# the expected native image number. Shared atlas crops are not pixel tests.
WINDUP = (0,) * 11 + (2,) * 11 + (4,) * 11 + (5,) * 11
LANDING = (2,) * 6 + (3,) * 6
BODY_IMAGES = {
    'FallingIntroducing': (16,),
    'LandingIntroducing': LANDING,
    'Introducing': (0,) * 6 + (2,) * 6 + (3,) * 5 + (4,) * 5 + (5,) * 5 + (42,) * 48,
    'Idle': ((0,) * 15 + (1,) * 15) * 2 + ((0,) * 7 + (2,) * 7) * 4,
    'PreSliding': WINDUP + (8,) * 6,
    'Sliding': (10,) * 6 + (9,) * 16,
    'ShootingIce': WINDUP + (7,) * 5 + (6,) * 6,
    'Blowing': WINDUP + (6,) * 4 + (7,) * 4,
    'PreJumping': (0,) * 16 + (2,) * 5 + (3,) * 5 + (13,) * 5,
    'Jumping': (14,) * 5 + (15,) * 7,
    'Falling': (16,),
    'Landing': LANDING,
    'Hanging': (17,) * 8 + (18,) * 8 + (19,) * 8 + (20,) * 32,
    'TakingDamage': (11,) * 16 + (12,) * 16,
    'Dying': (11,),
}


def check_boss_update(i, slot, boss):
    if 547 <= i < 2172:
        actions = ('SHOOTING_ICE', 'HANGING', 'SLIDING', 'JUMPING', 'BLOWING', 'TAKING_DAMAGE')
        require(boss['penguin']['state'] == actions[slot[2] // 2], f'Boss action at {i}')
    if i >= 547:
        facing = 'RIGHT' if slot[17] & 64 else 'LEFT'
        require(boss['direction'] == facing, f'Boss facing at {i}')
    if i >= 2172:
        require(slot[1] == 6 and boss['penguin']['state'] == 'DYING', f'Boss defeat at {i}')
        require(boss['penguin']['animation'] == 'Dying', f'Boss defeat pose at {i}')
        require(boss['Visible'] == bool(slot[14] & 128), f'Boss submission at {i}')
    animation = boss['penguin']['animation']
    tick = boss['penguin']['animationFrame']
    image = BODY_IMAGES[animation][tick]
    require(image == (slot[23] & 127), f'Boss image at {i} ({animation} tick {tick})')
    for axis, offset, sign in [('vx', 26, 1), ('vy', 28, -1)]:
        expected = sign * int.from_bytes(slot[offset:offset+2], 'little', signed=True)
        require(boss[axis] * 256 == expected, f'Boss {axis} at {i}')


def check_boss_slot(i, slot, actors):
    # The hidden wait still owns $0E68. It stops on the award visit, before
    # the player's first departure update. Do not filter by visibility.
    bosses = [a for a in actors if a['type'] == 'ChillPenguin' and not a['MarkedToRemove']
              and (a['Alive'] or a['Spawning'])]
    allocated = bool(slot[0]) and slot[10] == 2
    require(allocated == (403 <= i < 2676), f'Unexpected native boss slot at {i}')
    require(len(bosses) == int(allocated), f'Boss allocation at {i}')
    if not allocated:
        return
    boss, = bosses
    require(boss['Alive'] and boss['nativeSlot'] == 0x0E68, f'Boss slot at {i}')
    check_boss_update(i, slot, boss)
    for axis, offset in [('x', 4), ('y', 7)]:
        expected = int.from_bytes(slot[offset:offset+3], 'little')
        require(boss[axis] * 256 == expected, f'Boss {axis} at {i}')
    require(boss['health'] == (slot[0x27] & 127), f'Boss HP at {i}')
    return boss


class DefeatEffects:
    """Track each of the two reviewed X1 small effects, including vacant visits."""
    kinds = {(9, 0x80): 'X1BossSmoke', (2, 5): 'X1SmallExplosionEffect'}

    def __init__(self):
        self.active = {}
        self.fractions = {}
        self.samples = 0
        self.exact_positions = 0

    def check(self, i, sample, actors):
        native = {}
        for slot in range(0x1928, 0x1D08, 32):
            record = sample[slot:slot+32]
            kind = self.kinds.get((record[10], record[11]))
            if record[0] and kind:
                native[slot] = kind, record
        effects = [a for a in actors if a['type'] in self.kinds.values() and not a['MarkedToRemove']
                   and (a['Alive'] or a['Spawning'])]
        require(sorted(a['nativeSlot'] for a in effects) == sorted(native), f'Defeat effect slots at {i}')
        active = {}
        for actor in effects:
            slot = actor['nativeSlot']
            kind, record = native[slot]
            label = f'{kind} slot {slot:04X} at {i}'
            require(actor['type'] == kind and actor['Alive'], f'Wrong owner of {label}')
            require(actor['Visible'] == bool(record[14] & 128), f'Submission of {label}')
            source = tuple(int.from_bytes(record[k:k+3], 'little') for k in (4, 7))
            actual = actor['x'] * 256, actor['y'] * 256
            require(all(int(v) == v for v in actual), f'Subpixel precision of {label}')
            if slot not in self.active:
                # $84:AA8F and $84:A4D0 write whole words. Undo the first
                # drift before checking those words. The approach does not
                # yet reproduce all the small-slot owners preceding this fight.
                # Only the first owner's inherited bytes are unknown here.
                motion = (192, -512) if kind == 'X1BossSmoke' else (0, 0)
                retained = self.fractions.setdefault(slot, tuple(
                    (int(v) - d) & 255 for v, d in zip(actual, motion)))
                expected = tuple(((p - d) & ~255) + f + d
                                 for p, d, f in zip(source, motion, retained))
                age = 0
            else:
                previous, position, age = self.active[slot]
                expected = tuple(q + r - p for p, q, r in zip(previous, position, source))
                age += 1
            require(actor['actorFrame'] == age, f'Age of {label}')
            require(actual == expected, f'Emitter or displacement of {label}')
            if kind == 'X1BossSmoke':
                speed = tuple(int.from_bytes(record[k:k+2], 'little', signed=True) for k in (26, 28))
                require((actor['vx'] * 256, -actor['vy'] * 256) == speed, f'Velocity of {label}')
                pose = actor['smoke']
                require((pose['Cursor'], pose['Remaining'], pose['Image']) ==
                        (int.from_bytes(record[20:22], 'little'), record[19], record[23] & 127),
                        f'Pose of {label}')
            # The last smoke step in this capture has zero X speed and
            # moves two whole pixels up. Both fractions survive retirement.
            self.fractions[slot] = tuple(int(v) & 255 for v in actual)
            active[slot] = source, actual, age
            self.samples += 1
            self.exact_positions += actual == source
        self.active = active


def check_reflections(memory, actors, fight):
    for contact, exit_frame in ((749, 783), (942, 978), (1556, 1589)):
        for i in range(contact, exit_frame):
            frame = 3783 + i
            start = frame * 8192 + 0x1228
            slot = memory[start:start + 64]
            require(slot[0] and slot[10] == 6 and slot[1] == (4 if i == contact else 2),
                    f'Unexpected reflected dash shot at {i}')
            snapshot = json.loads((actors / f'{frame}.json').read_bytes())
            shot, = [a for a in snapshot['actors'] if a['type'] == 'BusterLemon' and a['Alive']]
            # Fractional bytes are inherited from the previous occupant of the slot.
            for axis, pos, speed, sign in [('x', 4, 26, 1), ('y', 7, 28, -1)]:
                native = int.from_bytes(slot[pos:pos+3], 'little')
                if i == contact:
                    require(int(shot[axis]) == native // 256, f'Reflection {axis} contact at {i}')
                else:
                    previous = int.from_bytes(memory[start-8192+pos:start-8192+pos+3], 'little')
                    require((shot[axis] - last[axis]) * 256 == native - previous,
                            f'Reflected {axis} motion at {i}')
                velocity = int.from_bytes(slot[speed:speed+2], 'little', signed=True)
                require(shot['v'+axis] * 256 == sign * velocity, f'Reflected {axis} speed at {i}')
            last = shot

    lifetimes = audit_lifetimes(memory, actors, fight, frame_origin=3783)
    for event, counts in lifetimes['events'].items():
        require(counts['sameFrame'] == counts['original'] == counts['xsharp'] == 107,
                f'Fight {event} mismatch: {counts}')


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
        # Check entrance displacement independently of the slot assertion below.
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


def check_reaction(memory, actors):
    # Actor slot fractions are inherited on the console. Compare deltas
    # within each uninterrupted movement and absolute integer landings.
    previous = None
    for i in range(572, 1040):
        frame = 3783 + i
        start = frame * 8192 + 0xE68
        slot = memory[start:start+64]
        snapshot = json.loads((actors / f'{frame}.json').read_bytes())
        boss, = [a for a in snapshot['actors'] if a['type'] == 'ChillPenguin' and a['Alive']]
        require(boss['health'] == (slot[0x27] & 127), f'Boss damage at {i}')
        if i == 676:
            projectile = memory[frame*8192 + 0x1228:frame*8192 + 0x1268]
            require(int.from_bytes(projectile[32:34], 'little') == 0xBE2D and
                    int.from_bytes(projectile[5:7], 'little') + 6 + 19 ==
                    int.from_bytes(slot[5:7], 'little') - 10, 'Expected shared pixel on second hit')
        action = {10: 'TAKING_DAMAGE', 2: 'HANGING', 4: 'SLIDING', 8: 'BLOWING'}[slot[2]]
        require(boss['penguin']['state'] == action, f'Boss state at {i}')
        pose = {0xC43F: 'TakingDamage', 0xC443: 'Jumping', 0xC43B: 'Sliding'}.get(
            int.from_bytes(slot[32:34], 'little'))
        if pose:
            require(boss['penguin']['animation'] == pose, f'Boss pose at {i}')
        if slot[2:4] == b'\x02\x04':
            require(boss['penguin']['animation'] == 'Hanging', f'Lever pose at {i}')
        x = int.from_bytes(slot[4:7], 'little')
        y = int.from_bytes(slot[7:10], 'little')
        if previous:
            last, px, py = previous
            if slot[2:4] == b'\x0a\x06':
                require(int(boss['y']) == y // 256, f'Recoil landing at {i}')
            else:
                require((boss['y'] - last['y']) * 256 == y - py, f'Boss vertical motion at {i}')
            if x // 256 in (7710, 7905):
                require(int(boss['x']) == x // 256, f'Arena clamp at {i}')
            else:
                require((boss['x'] - last['x']) * 256 == x - px, f'Boss horizontal motion at {i}')
        if slot[3] and slot[2:4] != b'\x0a\x06':
            vx = int.from_bytes(slot[26:28], 'little', signed=True)
            vy = int.from_bytes(slot[28:30], 'little', signed=True)
            require((boss['vx'] * 256, -boss['vy'] * 256) == (vx, vy), f'Boss velocity at {i}')
        previous = boss, x, y


def check_breath(memory, actors):
    for i in range(1039, 1235):
        frame = 3783 + i
        sample = memory[frame * 8192:(frame + 1) * 8192]
        snapshot = json.loads((actors / f'{frame}.json').read_bytes())['actors']
        boss, = [a for a in snapshot if a['type'] == 'ChillPenguin' and a['Alive']]
        require(boss['health'] == (sample[0xE8F] & 127), f'Boss damage during breath at {i}')
        require(boss['penguin']['state'] == ('BLOWING' if i < 1234 else 'SHOOTING_ICE'),
                f'Breath state mismatch at {i}')
        if 1204 <= i < 1234:
            require(boss['penguin']['animation'] == 'Idle', f'Breath recovery at {i}')
        for subtype, name in enumerate(('PenguinSnow', 'PenguinSculpture')):
            native = [a for a in range(0x1428, 0x1628, 64) if sample[a] and
                      sample[a+10] == 0x1A and sample[a+11] == subtype]
            spawned = sum(sample[a+1] == 0 for a in native)
            actual = [a for a in snapshot if a['type'] == name and not a['MarkedToRemove']]
            require(sum(a['Spawning'] for a in actual) == spawned, f'{name} spawn at {i}')
            if name == 'PenguinSnow':
                expected = sorted((int.from_bytes(sample[a+5:a+7], 'little'),
                                   int.from_bytes(sample[a+8:a+10], 'little'))
                                  for a in native if sample[a+1])
                seen = sorted((int(a['x']), int(a['y'])) for a in actual if a['Alive'])
                require(expected == seen, f'Snow at {i}: {expected} vs {seen}')


def check_ice(memory, actors):
    for i in range(1235, 1345):
        frame = 3783 + i
        sample = memory[frame * 8192:(frame + 1) * 8192]
        snapshot = json.loads((actors / f'{frame}.json').read_bytes())['actors']
        boss, = [a for a in snapshot if a['type'] == 'ChillPenguin' and a['Alive']]
        require(boss['health'] == (sample[0xE8F] & 127), f'Boss HP in ice attack at {i}')
        action = {0: 'SHOOTING_ICE', 10: 'TAKING_DAMAGE', 2: 'HANGING'}[sample[0xE6A]]
        require(boss['penguin']['state'] == action, f'Ice attack state at {i}')
        native = [a for a in range(0x1428, 0x1628, 64) if sample[a] and sample[a+10] == 6]
        actual = [a for a in snapshot if a['type'] == 'PenguinIce' and not a['MarkedToRemove']]
        require(len(native) == len(actual), f'Ice projectile count at {i}')
        for slot, shot in zip(native, actual):
            require(shot['Spawning'] == (sample[slot+1] == 0), f'Ice projectile spawn at {i}')
            if shot['Alive']:
                require(int(shot['x']) == int.from_bytes(sample[slot+5:slot+7], 'little') and
                        int(shot['y']) == int.from_bytes(sample[slot+8:slot+10], 'little') and
                        shot['vx'] * 256 == int.from_bytes(sample[slot+26:slot+28], 'little', signed=True),
                        f'Ice projectile motion at {i}')


def check_lever(memory, actors):
    for i in range(1345, 1482):
        frame = 3783 + i
        sample = memory[frame * 8192:(frame + 1) * 8192]
        snapshot = json.loads((actors / f'{frame}.json').read_bytes())['actors']
        boss, = [a for a in snapshot if a['type'] == 'ChillPenguin' and a['Alive']]
        require(boss['health'] == (sample[0xE8F] & 127), f'Lever damage at {i}')
        if i < 1481:
            vy = int.from_bytes(sample[0xE84:0xE86], 'little', signed=True)
            require(boss['vy'] * 256 == -vy, f'Lever vertical speed at {i}')
        statues = sorted(int(a['x']) for a in snapshot if a['type'] == 'PenguinSculpture'
                         and a['Alive'] and not a['MarkedToRemove'])
        expected = sorted(int.from_bytes(sample[a+5:a+7], 'little')
                          for a in range(0x1428, 0x1628, 64) if sample[a] and
                          sample[a+10] == 0x1A and sample[a+11] == 1)
        require(statues == expected, f'Sculpture motion at {i}: {statues} vs {expected}')


# Include the teleport exit check, exclude the weapon demonstration.
FIGHT_EXIT = 3147
CHAIN_EXIT = 3783 + FIGHT_EXIT


def verify(reference, engine):
    meta = json.loads((reference / 'metadata.json').read_bytes())
    report = json.loads((engine / 'report.json').read_bytes())
    require([s['offset'] for s in meta['segments']] == [0, 3783] and meta['frames'] == 7036,
            'Expected contiguous approach and fight')
    require(report['nativeCadenceAssistance'] and report['initialCameraBounds'] and report['muted']
            and report['firstComparedFrame'] == 0 and report['lastComparedFrame'] == CHAIN_EXIT
            and report['comparedInputFrames'] == CHAIN_EXIT and report['referenceSceneSha256'] == meta['scene_sha256']
            and report['movieSha256'] == meta['movie_sha256'], 'Wrong replay or source')
    require(sha256(reference / 'scene.bin') == meta['scene_sha256'] and
            sha256(reference / 'frames.csv') == report['referenceTraceSha256'] and
            meta['segments'][1]['capture']['movie_sha256'] ==
            '8781ECC36886D69B4ECE8D429B836584FBBD974598BC0EBDE7D50FE94DA51772',
            'Fight movie or capture changed')
    with (engine / 'comparison.csv').open(newline='') as stream:
        rows = list(csv.DictReader(stream))
    require(len(rows) == CHAIN_EXIT + 1, 'Incomplete trace')
    for i, row in enumerate(rows):
        require(int(row['frame']) == i and all(int(row[k+'_residue']) == 0 for k in ('x', 'y', 'vx', 'vy')),
                f'Frame sequence or motion precision changed at {i}')
    verify_ending_prefix(reference, engine, rows[:3784])
    require(rows[946]['shooting'] == 'True' and
            all(row['shooting'] == 'False' for row in rows[947:1494]),
            'Capsule capture must clear the firing pose through the start of the walk.')
    for start, end, state in ((3672, 3756, 'STAND'), (4038, 4053, 'FALL'), (4053, 4121, 'STAND')):
        require(all(row['xsharp_state'] == state and row['shooting'] == 'False'
                    for row in rows[start:end]), f'Door handoff at {start} must enter {state}.')
    for i, row in enumerate(rows[1:], 1):
        require('render_camera_y' in row, 'Missing world camera after shake')
        dx = int(row['original_camera_x']) - int(row['render_camera_x'])
        dy = int(row['original_camera_y']) - int(row['render_camera_y'])
        require(dx == dy == 0,
                f'Foreground camera differs at {i} by {(dx, dy)}')
    fight = rows[3783:]
    for field in ('x', 'y', 'vx', 'vy', 'camera_x', 'camera_y', 'rng', 'health'):
        bad = [i for i, row in enumerate(fight) if row['original_'+field] != row['xsharp_'+field]]
        print(field, bad[0] if bad else None, len(bad))
    for i, row in enumerate(fight[:2233]):
        fields = ('x', 'y', 'vx', 'vy', 'camera_x', 'camera_y', 'health')
        for field in fields:
            require(row['original_'+field] == row['xsharp_'+field],
                    f'Fight {i}: {field} {row["original_"+field]} vs {row["xsharp_"+field]}')
    for i in range(548, 594):
        snapshot = json.loads((engine / 'actors' / f'{3783+i}.json').read_bytes())
        boss = next(a for a in snapshot['actors'] if a['type'] == 'ChillPenguin')
        require(boss['health'] == (32 if i < 572 else 29), f'First buster contact changed at {i}')
    for i, state in [(84, 24), (136, 28), (254, 30), (547, 0)]:
        require(int(fight[i]['original_state']) == state, f'Unexpected source state at {i}')
    memory = (reference / 'scene.bin').read_bytes()
    for i, state in [(1849, 'PRE_DASH'), (1851, 'DASH'), (1853, 'POST_DASH')]:
        require(fight[i]['xsharp_state'] == state, f'Command dash after landing at {i}')
    for i in range(1855, 1977):
        frame = 3783 + i
        snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())['actors']
        frozen = memory[frame * 8192 + 0xC16] == 30
        require(frozen == (1856 <= i <= 1975), f'Native freeze at {i}')
        blocks = [a for a in snapshot if a['type'] == 'PenguinFrozenBlock' and not a['MarkedToRemove']
                  and (a['Alive'] or a['Spawning'])]
        require(len(blocks) == int(frozen), f'Frozen player at {i}')
    for i in (620, 923, 1801):
        frame = 3783 + i
        sample = memory[frame * 8192:(frame + 1) * 8192]
        snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())['actors']
        shot, = [a for a in snapshot if a['type'] == 'BusterLemon']
        for axis, offset in [('x', 0x122D), ('y', 0x1230)]:
            require(int(shot[axis]) == int.from_bytes(sample[offset:offset+2], 'little'),
                    f'Dash jump muzzle {axis} at {i}')
    # Each actor overwrites the integer coordinates of the same X1 slot.
    for frame, kind in [(0, 'ArmorCapsule'), (1732, 'Jamminger'), (1854, 'Flammingle'),
                        (3783 + 403, 'ChillPenguin')]:
        snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())['actors']
        base = frame * 8192 + 0xE68
        position = tuple(int.from_bytes(memory[base+k:base+k+3], 'little') for k in (4, 7))
        require(any(a['type'] == kind and (a['x'] * 256, a['y'] * 256) == position for a in snapshot),
                f'Enemy slot $0E68 position for {kind} at {frame}')
    check_reflections(memory, engine / 'actors', fight)
    check_introduction(fight, memory, engine / 'actors')
    check_reaction(memory, engine / 'actors')
    check_breath(memory, engine / 'actors')
    check_ice(memory, engine / 'actors')
    check_lever(memory, engine / 'actors')
    for i in (*range(1469, 1475), 1539, *range(2026, 2032)):
        frame = 3783 + i
        snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())['actors']
        kind = 'BusterLemon' if i == 1539 else 'X1FullCharge'
        shot, = [a for a in snapshot if a['type'] == kind and a['Alive']]
        slot = frame * 8192 + 0x1228
        expected = int.from_bytes(memory[slot+5:slot+7], 'little')
        require(int(shot['x']) == expected, f'Blizzard muzzle at {i}')
    for i in range(1975, 2006):
        require(fight[i]['xsharp_state'] == 'TAKING_DAMAGE', f'Recoil state at {i}')
    require(fight[2006]['xsharp_state'] == 'STAND', 'Delayed recoil exit')
    for i in range(2172, 2677):
        row = fight[i]
        require(row['xsharp_state'] == 'STAND' and row['shooting'] == 'False' and
                int(row['physical_vx']) == int(row['physical_vy']) == 0,
                f'Player still firing or moving during boss defeat at {i}')
    for i in range(2233, FIGHT_EXIT + 1):
        for field in ('camera_x', 'camera_y', 'health', 'x', 'y', 'vx', 'vy', 'rng'):
            require(fight[i]['original_'+field] == fight[i]['xsharp_'+field], f'Exit {field} at {i}')
    for i, state in [(2678, 'WALK'), (2681, 'STAND'), (3058, 'VICTORY'),
                     (3116, 'PRE_TELEPORTING'), (3124, 'TELEPORTING')]:
        require(fight[i]['xsharp_state'] == state, f'Victory pose at {i}')
    for i in (2065, 2105):
        frame = 3783 + i
        slot = frame * 8192 + 0x1928
        snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())['actors']
        dust = [a for a in snapshot if a['type'] == 'WallSlideEffect' and not a['MarkedToRemove']]
        require(len(dust) == 1, f'Wall dust emission at {i}')
        for axis, offset in [('x', 5), ('y', 8)]:
            expected = int.from_bytes(memory[slot+offset:slot+offset+2], 'little')
            require(int(dust[0][axis]) == expected, f'Wall dust {axis} at {i}')
    for i in range(2105, 2134):
        frame = 3783 + i
        snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())['actors']
        ice, = [a for a in snapshot if a['type'] == 'PenguinIce']
        slot = frame * 8192 + 0x1428
        for axis, offset in [('x', 5), ('y', 8)]:
            expected = int.from_bytes(memory[slot+offset:slot+offset+2], 'little')
            require(int(ice[axis]) == expected, f'Final straight ice {axis} at {i}')
    for i in (2352, 2353, 2355, 2357, 2359, 2361, 2363, 2365, 2425, 2516, 2546, 2586, 2646):
        frame = 3783 + i
        snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())['actors']
        pose, = [a['penguin'] for a in snapshot if a['type'] == 'ChillPenguin']
        require(bool(pose['flash']) == (memory[frame*8192+0x303] == 255), f'Defeat flash at {i}')
        if i >= 2363:
            fade = (min(31, (i-2363)//2) if i < 2586 else 30 - (i-2586)//2)
            require(round(pose['mapFade'] * 31) == fade, f'Defeat map fade at {i}')
    for i in range(2233):
        require(fight[i]['original_rng'] == fight[i]['xsharp_rng'], f'Fight RNG at {i}')
    effects = DefeatEffects()
    for i in range(403, FIGHT_EXIT + 1):
        frame = 3783 + i
        snapshot = json.loads((engine / 'actors' / f'{frame}.json').read_bytes())['actors']
        slot = frame * 8192 + 0xE68
        boss = check_boss_slot(i, memory[slot:slot+64], snapshot)
        if i >= 2172:
            effects.check(i, memory[frame*8192:(frame+1)*8192], snapshot)
        if 2037 <= i <= 2172:
            state = 'TAKING_DAMAGE' if i < 2059 else 'SHOOTING_ICE' if i < 2172 else 'DYING'
            require(boss['penguin']['state'] == state, f'Final boss controller at {i}')
        if 2006 <= i <= 2036:
            pose = {6: 'Falling', 8: 'Landing', 10: 'Idle'}[memory[slot + 3]]
            require(boss['penguin']['animation'] == pose, f'Lever descent pose at {i}')
    require(effects.samples == 2794, 'Incomplete defeat effect trace')
    print(f'Defeat smoke and bursts with exact absolute position: {effects.exact_positions}/{effects.samples}')
    for i, state in [(903, 'WALL_SLIDE'), (904, 'FALL'), (945, 'GOING_UP'),
                     (946, 'WALL_SLIDE'), (947, 'WALL_SLIDE'),
                     (1102, 'PRE_WALK'), (1103, 'PRE_WALK'), (1104, 'JUMP'),
                     (1123, 'FALL'), (1177, 'PRE_WALK'), (1178, 'JUMP')]:
        require(fight[i]['xsharp_state'] == state, f'Player transition at {i}')
    require(fight[548]['xsharp_state'] == 'STAND', 'Player did not return to idle')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    args = parser.parse_args()
    verify(args.reference, args.engine)
