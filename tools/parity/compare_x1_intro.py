"""Replay the seven Intro clips and measure frame agreement without realigning after errors."""
import argparse
from collections import Counter, defaultdict
from contextlib import ExitStack
import csv
import gzip
import hashlib
import json
from pathlib import Path
import subprocess

from audit_x1_intro import CLIPS, SIZE, extract
from audit_x1_lifetimes import PLACEMENTS
from x1_intro_air import audit_air
from x1_intro_request import audit_request
from x1_intro_stand import audit_stand
from x1_intro_locks import audit_camera_events, audit_locks, audit_splitter_sides, audit_camera_records
from x1_intro_carrier import audit_carrier, carrier_requests
from x1_intro_stun import audit_stun
from x1_intro_locks import audit_checkpoint
from x1_intro_rescue_shot import audit_rescue_shot
from x1_intro_zero import audit_zero
from x1_intro_road_visibility import audit_road_draws
from x1_highway_cars import audit_cars
from x1_road_chassis import audit_chassis
from x1_vile_poses import audit_vile_poses
from x1_intro_buster import audit_busters
from x1_traffic_presentation import audit_traffic_presentation
from x1_intro_dialogue import audit_dialogue, expected_text, expected_window
from x1_intro_portraits import audit_portraits, expected_portraits
from x1_highway import audit_highway
from x1_spiky import audit_spiky
from x1_intro_ready import check_ready_prefix, audit_highway_light
from x1_health_drops import audit_health_drops
from x1_intro_pulse import audit_hurt_pulses
from x1_bomb_carrier import audit_bomb_carrier
from x1_password_screen import PasswordScreenAudit, post_stage
from x1_lemon_impacts import audit_lemon_impacts
from x1_bee_rotor import audit_bee_rotor
from x1_crusher_debris import audit_crusher_debris
from x1_crusher_chain import audit_crusher_chain, audit_crusher_burst
from x1_highway_effects import (audit_highway_effects, audit_bee_impacts, audit_bee_bursts,
                                audit_impact_debris, ImportedBeeImpactAudit)

ROOT = Path(__file__).resolve().parents[2]
LEVEL = ROOT / 'XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel'
HOST = ROOT / 'tools/XSharp.X1MovieParity/bin/Release/net9.0-windows7.0/XSharp.X1MovieParity.exe'
# Type $1A scrolls a background, $3C is a HUD portrait. Neither is a world sprite.
ACTORS = {**PLACEMENTS, 0x12: 'RoadAttackerBody', 0x1B: 'RoadAttackerClamp',
          0x32: 'RoadAttackerPassenger', 0x33: 'Zero'}
RUNS = [('chain', 0, 6), ('transfers0', 0, 6), ('transfers4', 4, 5), ('transfers1', 1, 1), ('transfers2', 2, 2), ('main0', 0, 0), ('main2', 2, 2), *[(f'local{i}', i, i) for i in range(1, 5)], ('cars', 5, 6), ('local6', 6, 6), ('clock6', 6, 6), ('transfers6', 6, 6),
        *[(f'paced{i}', i, i) for i in (0, 1, 2)], ('paced4', 4, 6), ('clock4', 4, 6)]


def check(ok, message):
    if not ok:
        raise ValueError(message)


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def replay(captures, output):
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = 0
    for name, first, last in [*RUNS, ('snapshots0', 0, 6), ('snapshots6', 6, 6)]:
        mode = '--intro-paced' if name.startswith('paced') else '--intro'
        if name in ('clock4', 'clock6'):
            mode = '--intro-clock'
        if name.startswith('transfers'):
            mode = '--intro-transfers'
        if name in ('main0', 'main2'):
            mode = '--intro-main-clock'
        if name.startswith('snapshots'):
            mode = '--intro-transfer-snapshots'
        subprocess.run([str(HOST), mode, str(captures), str(LEVEL), str(output / name), str(first), str(last)],
                       cwd=ROOT, startupinfo=startup, check=True, timeout=600)


def audit_trace(trace, clip, frame, memory):
    check((trace['clip'], trace['frame']) == (clip, frame), 'Out-of-order scene trace')
    entities = trace['entities']
    # Keep logical entities and hidden sprites in the audit even when no
    # native semantic mapping exists. Counts alone never certify their state.
    logical = sum(e['sprite'] is None for e in entities)
    hidden = sum(e['sprite'] is not None and not e['sprite']['Visible'] for e in entities)
    original, actual = Counter(), Counter()
    for i in range(0xE68, 0x1228, 64):
        data = memory[i:i+64]
        if not data[0] or data[10] != 0x36:
            continue
        # $01/$02 are the native phase and subphase. Before initialization
        # the recycled slot still contains stale motion and animation bytes.
        key = (int.from_bytes(data[4:7], 'little') * 256, int.from_bytes(data[7:10], 'little') * 256, data[1])
        if data[1]:
            key += (data[2], int.from_bytes(data[26:28], 'little', signed=True) * 256,
                    int.from_bytes(data[28:30], 'little', signed=True) * 256, data[23] & 127,
                    (data[0x27] & 127) * 65536, bool(data[14] & 128))
        original[key] += 1
    for e in entities:
        if e['type'] != 'Jamminger' or e['MarkedToRemove']:
            continue
        s = e['sprite']
        key = (e['x'], e['y'], e['phase'])
        if e['phase']:
            key += (e['subphase'], s['vx'], s['vy'], s['frame'], s['hp'], s['Visible'])
        actual[key] += 1
    return logical, hidden, bool(original or actual), original == actual


def audit_road_shells(entities, memory):
    # $81:DCD0 copies the chassis integer coordinates, then adjusts Y.
    # $82:80B4 updates the display flag even for an offscreen, live shell.
    original, actual = Counter(), Counter()
    for i in range(0xE68, 0x1228, 64):
        data = memory[i:i+64]
        if data[0] and data[10] == 0x12:
            key = (int.from_bytes(data[4:7], 'little') * 256, int.from_bytes(data[7:10], 'little') * 256,
                   data[23] & 127, bool(data[14] & 128))
            original[key] += 1
    for e in entities:
        if e['type'] == 'RoadAttackerBody' and not e['MarkedToRemove']:
            actual[e['x'], e['y'], e['sprite']['frame'], e['sprite']['Visible']] += 1
    return bool(original or actual), original == actual


def initialized_carriers(memory):
    # $82:FB58 recycles a slot. Its coordinates only become valid when
    # $88:93BA starts the first page, well before the hull is displayed.
    for i in range(0xE68, 0x1228, 64):
        data = memory[i:i+64]
        if data[0] and data[10] == 0x1A and (data[1] or data[2]):
            yield (int.from_bytes(data[4:7], 'little') * 256, int.from_bytes(data[7:10], 'little') * 256)




# X1 USA Rev 1. Saved return words identify the caller of $80:87A2.
# The cue byte next to $87AC is temporary and may change during the upload.
UPLOAD_CALLS = {
    0x23: bytes.fromhex('ac 87 68 0e 30 ef 95 88'),
    0x24: bytes.fromhex('ac 87 a8 0e 30 d5 d6 83'),
    0x25: bytes.fromhex('ac 87 e8 0e 30 2e a7 88'),
    0x26: bytes.fromhex('ac 87 e8 0e 30 76 a6 88'),
}


def audio_transfers(scene):
    """Measure the recorded calls separately from the replay clock policy."""
    def counter(index):
        return scene[index*SIZE + 0xB9C]

    def stack(index):
        return scene[index*SIZE + 0x100:index*SIZE + 0x140]

    samples = len(scene) // SIZE
    transfers = []
    for i in range(1, samples - 1):
        if counter(i) == counter(i-1) or counter(i) != counter(i+1) or not scene[i*SIZE + 0x1F26]:
            continue
        for cue, signature in UPLOAD_CALLS.items():
            if bytes([cue]) + signature not in stack(i):
                continue
            resumed = i + 1
            while resumed < samples and counter(resumed) == counter(i):
                check((scene[resumed*SIZE + 0xB9E] - scene[(resumed-1)*SIZE + 0xB9E]) % 256 == 1,
                      'Non-consecutive video clock during upload')
                resumed += 1
            check(resumed < samples, 'Incomplete upload interval')
            returned = next((j for j in range(i+1, resumed+1) if signature not in stack(j)), None)
            check(returned is not None, 'Upload stack persisted after logic resumed')
            transfers.append(dict(cue=cue, entry=i, returned=returned, resumed=resumed, repeated=resumed-i-1))
            break
    return transfers


def initialized_passengers(memory):
    # $83:CFC1 saves the previous HP. $84:9B43 can set bit 7 of the new
    # value on the same update. Count hidden armor until it leaves phase 2.
    for i in range(0xE68, 0x1228, 64):
        data = memory[i:i+64]
        if data[0] and data[10] == 0x32 and data[1] == 2:
            yield (int.from_bytes(data[4:7], 'little') * 256, int.from_bytes(data[7:10], 'little') * 256,
                   (data[0x27] & 127) * 65536)


def audit_bomb_motion(entities, memory):
    """Check placement, stored velocity, fuse counters and image through detonation."""
    original, actual = Counter(), Counter()
    for i in range(0x1428, 0x1628, 64):
        data = memory[i:i+64]
        if not data[0] or data[10] != 0x0B:
            continue
        key = (int.from_bytes(data[4:7], 'little') * 256, int.from_bytes(data[7:10], 'little') * 256, data[1])
        key += tuple(int.from_bytes(data[j:j+2], 'little', signed=True) * 256 for j in (26, 28))
        if data[1]:
            key += (data[0x17] & 127, bool(data[0x0E] & 0x80))
        if data[1] in (4, 6, 8):
            key += (data[0x37], data[0x38])
        original[key] += 1
    for entity in entities:
        if entity['type'] != 'BombBeenBomb' or entity['MarkedToRemove']:
            continue
        bomb = entity['bomb']
        phase = bomb['phase']
        if (phase == 0) != entity['Spawning']:
            return sum(original.values()), False
        key = (entity['x'], entity['y'], phase, entity['sprite']['vx'], entity['sprite']['vy'])
        if phase:
            key += (bomb['image'], entity['sprite']['Visible'])
        if phase in (4, 6, 8):
            key += (bomb['stage'], bomb['remaining'])
        actual[key] += 1
    return sum(original.values()), original == actual


def audit_road_shots(entities, memory):
    # $82:8358 allocates separately from the 15 enemy slots. An allocated
    # projectile has coordinates immediately, but only phase 2 has velocity.
    original, actual = Counter(), Counter()
    for i in range(0x1428, 0x1628, 64):
        data = memory[i:i+64]
        if not data[0] or data[10] != 0x0A:
            continue
        key = (int.from_bytes(data[4:7], 'little') * 256, int.from_bytes(data[7:10], 'little') * 256, data[1])
        if data[1]:
            # This horizontal projectile only initializes VX, not the old VY.
            key += (int.from_bytes(data[26:28], 'little', signed=True) * 256,)
        original[key] += 1
    for entity in entities:
        if entity['type'] == 'RoadAttackerShot' and not entity['MarkedToRemove']:
            key = (entity['x'], entity['y'], 0 if entity['Spawning'] else 2)
            if not entity['Spawning']:
                key += (entity['sprite']['vx'],)
            actual[key] += 1
    return bool(original or actual), original == actual


# USA Rev 1 $81:82A6. The engine splits $06 into launch and ascent.
# Compare only reviewed dispatch families. An unmapped phase cannot match.
PLAYER_CONTROLLERS = {
    0x00: ('STAND',), 0x02: ('PRE_WALK',), 0x04: ('WALK',),
    0x06: ('JUMP', 'GOING_UP'), 0x08: ('FALL',), 0x0A: ('LAND',),
    0x0E: ('TAKING_DAMAGE',), 0x1E: ('ENCOUNTER_HOLD',)
}


# $81:82A6 dispatches these instead of normal player locomotion.
RESCUE_MODES = {0x2E: 'Stun', 0x30: 'Grip', 0x32: 'Conversation'}


EXIT_PHASES = {
    (0x1A, 0): ('Initialize',), (0x1A, 4): ('Walk',),
    (0x1A, 6): ('Centered',), (0x1A, 8): ('Wait',),
    (0x1A, 12): ('Depart',), (0x1A, 14): ('Rise',),
    (0x18, 0): ('Gone', 'Fade')
}

# $81:8BB1 and the post-teleport hold. Check the pose separately from
# controller parity because several substates share one visible pose.
EXIT_POSES = {
    (0x1A, 0): ('STAND', True), (0x1A, 4): ('WALK', True),
    (0x1A, 6): ('STAND', True), (0x1A, 8): ('STAND', True),
    (0x1A, 12): ('PRE_TELEPORTING', True), (0x1A, 14): ('TELEPORTING', True),
    (0x18, 0): ('TELEPORTING', False)
}


def audit_arrival(rows, scene, *, reference_clock):
    # $83:D667 consumes floor contact on the next logic update. The same
    # landing occurs earlier in video time when the host runs every input.
    tick = camera_matches = dust_matches = 0
    for frame in range(1, 402):
        data = memoryview(scene)[frame*SIZE:(frame+1)*SIZE]
        if data[0xB9C] != scene[(frame-1)*SIZE+0xB9C]:
            tick += 1
        row = rows[(frame if reference_clock else tick) - 1]
        if frame < 376:
            continue
        camera = tuple(int(row[k]) for k in ('cameraX', 'cameraY'))
        native_view = tuple(int.from_bytes(data[n:n+2], 'little') for n in (0x1E4D, 0x1E50))
        camera_matches += int(camera == native_view)
        dust = Counter()
        for slot in range(0x1928, 0x1D08, 32):
            effect = data[slot:slot+32]
            if effect[0] and effect[10] == 9 and effect[11] == 0:
                dust[int.from_bytes(effect[5:7], 'little'), int.from_bytes(effect[8:10], 'little')] += 1
        observed = Counter()
        for actor in filter(None, row['actors'].split(';')):
            kind, x, y = actor.split(':')
            if kind == 'RideArmorDust':
                observed[int(x), int(y)] += 1
        dust_matches += int(observed == dust)
    return dict(landingCamera=camera_matches, landingDust=dust_matches)


def capture_motion(rows, native, *, reference_clock):
    # Compare from attachment to the pre-rescue dialogue. Count only
    # position and camera here. Stored speed is measured separately.
    tick = matches = 0
    for i in range(1, 1549):
        tick += int(native[i]['logic_counter'] != native[i-1]['logic_counter'])
        if i < 782:
            continue
        row = rows[(i if reference_clock else tick) - 1]
        if (row['alive'] == 'True' and int(row['x65536']) == 256 * native[i]['x']
                and int(row['y65536']) == 256 * native[i]['y']
                and int(row['cameraX']) == native[i]['camera_x'] and int(row['cameraY']) == native[i]['camera_y']):
            matches += 1
    return matches


def audit_effect(entities, frame, name, kind, assembly=None, image=True):
    # $82:80B4 sets bit 7 on submission. The low bit alone can persist
    # through skipped draws. Keep invisible actors and pending births.
    native = Counter()
    for index, address in enumerate(range(0x1928, 0x1D08, 32)):
        z = frame[address:address+32]
        if z[0] and z[10] == kind and (assembly is None or z[22] == assembly):
            native[index, bool(z[14] & 128), int.from_bytes(z[4:7], 'little') * 256,
                   int.from_bytes(z[7:10], 'little') * 256,
                   int.from_bytes(z[26:28], 'little', signed=True) * 256,
                   int.from_bytes(z[28:30], 'little', signed=True) * 256,
                   z[23] & 127 if image else None] += 1
    actual = Counter((e['effectSlot'], e['sprite']['Visible'], e['x'], e['y'],
                      e['sprite']['vx'], e['sprite']['vy'], e['sprite']['frame'] if image else None)
                     for e in entities if e['type'] == name and not e['MarkedToRemove'])
    if native or actual:
        return native == actual


def audit_vile_flash(entities, frame):
    # $83:CD18 allocates $2C/0D for combat hits and the rescue. The first
    # dispatch selects a script but leaves the previous coordinates intact.
    native = {}
    for slot, address in enumerate(range(0x1928, 0x1D08, 32)):
        z = frame[address:address+32]
        if z[0] and z[10] == 0x2C and z[11] == 0x0D:
            native[slot] = z
    actual = [e for e in entities if e['type'] == 'IntroArmorFlash' and not e['MarkedToRemove']]
    if not native and not actual:
        return None

    def same(original, managed):
        return (Counter((slot, original(z)) for slot, z in native.items()) ==
                Counter((e['effectSlot'], managed(e)) for e in actual))

    def animation(e):
        if e['Spawning']:
            return None
        a = e.get('vileFlash')
        if not a or a['Frame'] != e['sprite']['frame']:
            return ()  # Missing trace fields or the wrong displayed image.
        return 0x4F, a['ScriptAddress'], a['Frame'], a['Remaining'], a['Flags']

    return dict(
        vileFlashAllocation=same(lambda z: z[1], lambda e: int(not e['Spawning'])),
        vileFlashPosition=same(
            lambda z: (int.from_bytes(z[4:7], 'little') << 8, int.from_bytes(z[7:10], 'little') << 8),
            lambda e: (e['x'], e['y'])),
        vileFlashAnimation=same(
            lambda z: None if not z[1] else (z[22], int.from_bytes(z[20:22], 'little'), z[23] & 127, z[19], z[15]),
            animation),
        vileFlashVisibility=same(
            lambda z: bool(z[14] & 128), lambda e: not e['Spawning'] and e['sprite']['Visible']))


def audit_crusher(entities, frame, name, kind, first, end):
    # Routine four can retain a last body submission. Check $0E bit 7
    # independently of lifetime, including the undrawn head setup.
    # A new head is visible to the pool one dispatch before $82:85B4
    # initializes HP. Compare its presence and speeds, not stale HP bytes.
    head = name == 'CrusherHead'
    slots = [frame[i:i+64] for i in range(first, end, 64)
             if frame[i] and frame[i+10] == kind and (head or frame[i+1])]
    actors = [e for e in entities if e['type'] == name and not e['Spawning'] and not e['MarkedToRemove']]
    if not slots and not actors:
        return None
    # Bind each draw to its slot's motion. Two overlapping Crushers may
    # have different HP and velocities. Image bytes are stale until drawn.
    expected, actual = [], []
    for z in slots:
        visible = bool(z[14] & 128)
        expected.append((int.from_bytes(z[4:7], 'little') * 256, int.from_bytes(z[7:10], 'little') * 256,
                         int.from_bytes(z[26:28], 'little', signed=True) * 256,
                         int.from_bytes(z[28:30], 'little', signed=True) * 256,
                         (z[39] & 127) * 65536 if z[1] else None, visible, z[23] & 127 if visible else None))
    for e in actors:
        sprite = e['sprite']
        hp = None if head and e['FrameCounter'] == 1 else sprite['hp']
        actual.append((e['x'], e['y'], sprite['vx'], sprite['vy'], hp, sprite['Visible'],
                       sprite['frame'] if sprite['Visible'] else None))
    return {key: Counter(row[:n] for row in expected) == Counter(row[:n] for row in actual)
            for n, key in enumerate(('MotionHP', 'Visibility', 'Image'), start=5)}


def audit_jump_guns(rows, scene):
    # Rev 1 $81:84BE calls $93B2 before $81:8516 advances the animation.
    # Only evaluate observed ground launches. Imported mid-jumps and wall
    # jumps do not establish this origin. Lag does not tick the gun pose.
    poses = shots = 0
    age = None
    for j in range(1, len(rows)):
        old, new = rows[j - 1], rows[j]
        if old['logic_counter'] == new['logic_counter']:
            continue
        if old['state'] != 6:
            age = int(new['substate'] != 0) if new['state'] == 6 and old['state'] not in (0x10, 0x18) else None
            continue
        if age is None:
            continue
        if age > 0:
            flag = min(age // 4, 2)
            start = j * SIZE
            check(scene[start - SIZE + 0xBA8 + 15] & 15 == flag, f'Jump flag mismatch at {j}')
            poses += 1
            for s in range(start + 0x1228, start + 0x1428, 64):
                if scene[s] and not scene[s - SIZE] and scene[s + 10] in (0, 1, 3):
                    check(scene[s + 60] == (1 + flag) * 2, f'Jump shot origin pair mismatch at {j}')
                    shots += 1
        age += 1
    return poses, shots


def audit_ball_de_voux(entities, frame):
    # $82:D232 initializes on its own dispatch. At allocation, only the
    # placement coordinates belong to the new actor.
    slots = [frame[i:i+64] for i in range(0x0E68, 0x1228, 64)
             if frame[i] and frame[i+10] == 0x27]
    actors = [e for e in entities if e['type'] == 'BallDeVoux' and not e['MarkedToRemove']]
    if not slots and not actors:
        return None
    native = Counter((int.from_bytes(z[4:7], 'little') * 256, int.from_bytes(z[7:10], 'little') * 256,
                      (z[1], z[19], z[23] & 127, (z[39] & 127) * 65536,
                       int.from_bytes(z[26:28], 'little', signed=True) * 256,
                       int.from_bytes(z[28:30], 'little', signed=True) * 256) if z[1] else None)
                     for z in slots)
    actual = Counter((e['x'], e['y'], None if e['Spawning'] else
                      (e['ball']['mode'], e['ball']['remaining'], e['sprite']['frame'],
                       e['sprite']['hp'], e['sprite']['vx'], e['sprite']['vy']))
                     for e in actors if e['Spawning'] or e.get('ball'))
    return len(slots) == len(actors) and native == actual


def audit_bee_rounds(entities, frame):
    # $82:B9E0 leaves both speeds and HP intact. $82:8E8C initializes
    # the child, writes one HP and selects the first submitted image.
    slots = [frame[i:i+64] for i in range(0x1428, 0x1628, 64)
             if frame[i] and frame[i+10] == 0x0D]
    shots = [e for e in entities if e['type'] == 'BeeBladerShot' and
             e.get('phase') is not None and not e['MarkedToRemove']]
    if not slots and not shots:
        return None
    native = Counter((int.from_bytes(z[4:7], 'little') * 256, int.from_bytes(z[7:10], 'little') * 256,
                      int.from_bytes(z[26:28], 'little', signed=True) * 256,
                      int.from_bytes(z[28:30], 'little', signed=True) * 256,
                      (z[39] & 127) << 16, bool(z[14] & 128), z[1], z[23] & 127 if z[1] else None)
                     for z in slots)
    actual = Counter((e['x'], e['y'], e['sprite']['vx'], e['sprite']['vy'],
                      e['sprite']['hp'], e['sprite']['Visible'], e['phase'],
                      e['sprite']['frame'] if not e['Spawning'] else None) for e in shots)
    return native == actual


def audit_bee_display(entities, frame, brightness):
    # Waiting is a hidden phase. A pending placement must also match both
    # coordinates with the previous owner's fractions before initialization.
    native = [frame[i:i+64] for i in range(0x0E68, 0x1228, 64)
              if frame[i] and frame[i+10] == 0x22]
    actual = [e for e in entities if e['type'] == 'BeeBlader' and not e['MarkedToRemove']]
    if not native and not actual:
        return None
    def position(z):
        return (int.from_bytes(z[4:7], 'little') << 8, int.from_bytes(z[7:10], 'little') << 8)
    result = dict(beeDisplayAllocation=(
        Counter((not z[1], *position(z), bool(z[14] & 128)) for z in native) ==
        Counter((e['Spawning'], e['x'], e['y'], e['sprite']['Visible']) for e in actual)))
    actors = [e for e in actual if not e['Spawning']]
    slots = [z for z in native if z[1]]
    if slots or actors:
        result['beeDisplayPalette'] = (
            Counter((position(z), (z[17] >> 1) & 7) for z in slots) ==
            Counter(((e['x'], e['y']), {'Bee Blader - Intro': 4, 'flashingPalette': 0}.get(
                e['sprite'].get('beePalette'))) for e in actors))
        result['beeDisplayBrightness'] = brightness == frame[0xB3]
    return result


def audit_bee_blader(entities, frame):
    # $82:B88F, $82:BD58. Timer $34 is not initialized until hover.
    # A pending camera placement still contains the previous actor's data.
    slots = [frame[i:i+64] for i in range(0x0E68, 0x1228, 64)
             if frame[i] and frame[i+10] == 0x22 and frame[i+1]]
    actors = [e for e in entities if e['type'] == 'BeeBlader' and not e['Spawning'] and not e['MarkedToRemove']]
    if not slots and not actors:
        return None
    native = Counter((int.from_bytes(z[4:7], 'little') * 256, int.from_bytes(z[7:10], 'little') * 256,
                      int.from_bytes(z[26:28], 'little', signed=True) * 256,
                      int.from_bytes(z[28:30], 'little', signed=True) * 256,
                      (z[39] & 127) * 65536, z[23] & 127, z[1], z[2], z[62], z[52] if z[1] >= 6 else None)
                     for z in slots)
    actual = Counter((e['x'], e['y'], e['sprite']['vx'], e['sprite']['vy'], e['sprite']['hp'],
                      e['sprite']['frame'], e['bee']['phase'], e['bee']['Step'], e['bee']['Recoil'],
                      e['bee']['Timer'] if e['bee']['phase'] >= 6 else None)
                     for e in actors if e.get('bee'))
    return len(actors) == len(slots) and native == actual


def audit_gunvolt(entities, frame):
    # Pending placements still contain the previous owner's work bytes.
    bodies = [frame[i:i+64] for i in range(0x0E68, 0x1228, 64)
              if frame[i] and frame[i+10] == 0x29 and frame[i+1]]
    actors = [e for e in entities if e['type'] == 'GunVolt' and not e['Spawning'] and not e['MarkedToRemove']]
    if not bodies and not actors:
        return None
    native = Counter((int.from_bytes(z[4:7], 'little') * 256, int.from_bytes(z[7:10], 'little') * 256,
                      (z[39] & 127) * 65536) for z in bodies)
    actual = Counter((e['x'], e['y'], e['sprite']['hp']) for e in actors)
    # The pattern and salvo counter are initialized only on attack selection.
    timers = Counter((z[1], z[52], z[55], z[23] & 127, z[19],
                      (z[53], z[54]) if z[1] != 2 else None) for z in bodies)
    controls = Counter((g['Phase'], g['IdleTicks'], g['History'], g['Image'], g['Remaining'],
                        (g['RemainingMissiles'], g['Pattern']) if g['Phase'] != 2 else None)
                       for e in actors if (g := e.get('gunVolt')))
    return dict(gunVoltPositionHP=native == actual, gunVoltControl=timers == controls)


def audit_traffic(entities, frame):
    slots = {slot: frame[i:i+32] for slot, i in enumerate(range(0x1928, 0x1D08, 32))
             if frame[i] and frame[i+10] == 0x21}
    cars = [e for e in entities if e['type'] == 'HighwayCar' and not e['MarkedToRemove']]
    if not slots and not cars:
        return None
    native = Counter((slot, z[1], int.from_bytes(z[4:7], 'little') * 256,
                      int.from_bytes(z[7:10], 'little') * 256,
                      int.from_bytes(z[26:28], 'little', signed=True) * 256)
                     for slot, z in slots.items())
    actual = Counter((e['effectSlot'], int(not e['Spawning']), e['x'], e['y'], e['sprite']['vx'])
                     for e in cars)
    # A pending record still has its previous owner's animation bytes.
    images = Counter((slot, z[22], z[23] & 127, z[19], z[18]) for slot, z in slots.items() if z[1])
    poses = Counter((e['effectSlot'], e['traffic']['assembly'], e['traffic']['image'],
                     e['traffic']['remaining'], e['traffic']['order'] & 255)
                    for e in cars if not e['Spawning'])
    return dict(trafficMotion=native == actual, trafficAnimation=images == poses)


def audit_smoke(entities, frame):
    # $82:82D3 scans 31 slots. Keep uninitialized allocations during
    # the music upload in the comparison, including their old speed.
    slots = {slot: frame[i:i+32] for slot, i in enumerate(range(0x1928, 0x1D08, 32))
             if frame[i] and frame[i+10] == 9 and frame[i+11] == 0x80}
    native = slots.values()
    actual = [e for e in entities if e['type'] == 'X1BossSmoke' and not e['MarkedToRemove']]
    if not native and not actual:
        return None
    positions = Counter((int.from_bytes(z[4:7], 'little') * 256, int.from_bytes(z[7:10], 'little') * 256)
                        for z in native)
    speeds = Counter((int.from_bytes(z[26:28], 'little', signed=True) * 256,
                      int.from_bytes(z[28:30], 'little', signed=True) * 256) for z in native)
    indexed = Counter((slot, int.from_bytes(z[4:7], 'little') * 256, int.from_bytes(z[7:10], 'little') * 256,
                       int.from_bytes(z[26:28], 'little', signed=True) * 256,
                       int.from_bytes(z[28:30], 'little', signed=True) * 256) for slot, z in slots.items())
    return dict(smokeCount=len(native) == len(actual),
                smokeAllocation=Counter((slot, z[1] == 0) for slot, z in slots.items()) ==
                                Counter((e['effectSlot'], e['Spawning']) for e in actual),
                smokeSlotMotion=indexed == Counter((e['effectSlot'], e['x'], e['y'], e['sprite']['vx'],
                                                     e['sprite']['vy']) for e in actual),
                smokePosition=positions == Counter((e['x'], e['y']) for e in actual),
                smokeVelocity=speeds == Counter((e['sprite']['vx'], e['sprite']['vy']) for e in actual))


def audit_small_explosions(entities, frame, *, visibility=False):
    """Match slot, full position, script age and animation through release."""
    expected = Counter()
    for index, address in enumerate(range(0x1928, 0x1D08, 32)):
        rec = frame[address:address+32]
        if rec[0] and rec[10] == 2 and rec[11] == 5:
            # $AF:A85D. Compare the script age even when two images coincide.
            index3 = int.from_bytes(rec[20:22], 'little') - 0xA85D
            durations = (1, 2, 3, 3, 3, 3, 3, 2, 2)
            check(0 <= index3 < 3 * len(durations) and index3 % 3 == 0, 'Unknown explosion cursor')
            age = sum(durations[:1 + index3 // 3]) - rec[19]
            expected[index, int.from_bytes(rec[4:7], 'little') * 256,
                     int.from_bytes(rec[7:10], 'little') * 256, age, min(age + 1, 21),
                     visibility and bool(rec[14] & 0x80)] += 1
    actual = Counter((e['effectSlot'], e['x'], e['y'], e['FrameCounter'], e['sprite']['frame'],
                      visibility and e['sprite']['Visible'])
                     for e in entities if e['type'] == 'X1SmallExplosionEffect' and not e['MarkedToRemove'])
    return bool(expected or actual), expected == actual


def audit_highway_recovery(entities, frame):
    """Compare the two known $01 pickups and reject any surplus recovery items."""
    expected = Counter()
    for address in range(0x1628, 0x1928, 48):
        rec = frame[address:address+48]
        if not rec[0] or rec[10] != 1:
            continue
        pending = rec[1] == 0
        pose, draws = None, ()
        if not pending:
            offset = int.from_bytes(rec[20:22], 'little') - 0xA819
            check(0 <= offset < 12 and offset % 3 == 0 and rec[19] in (1, 2), 'Unknown ammo cursor')
            pose = offset // 3 * 2 + 2 - rec[19]
            if rec[14] & 0x80:
                # $AF:A819 can select the same image at two different cursors.
                image = rec[23] & 127
                check(1 <= image <= 3, 'Unknown ammo image')
                draws = ((81 + 16 * (image - 1), 148, 14, 14, 7, 14, False),)
        expected['BigAmmoRecover', pending, rec[1] == 4,
                 int.from_bytes(rec[4:7], 'little') << 8, int.from_bytes(rec[7:10], 'little') << 8,
                 int.from_bytes(rec[26:28], 'little', signed=True) << 8,
                 int.from_bytes(rec[28:30], 'little', signed=True) << 8, pose, draws] += 1
    actual = Counter()
    for e in entities:
        if not e['type'].endswith(('HealthRecover', 'AmmoRecover')) or e['MarkedToRemove']:
            continue
        info, sprite = e.get('recovery') or {}, e['sprite']
        draws = tuple(tuple(d[k] for k in ('left', 'top', 'width', 'height', 'pivotX', 'pivotY', 'mirrored'))
                      for d in info.get('draws') or ())
        actual[e['type'], e['Spawning'], info.get('Collected'), e['x'], e['y'],
               sprite['vx'], sprite['vy'], sprite['frame'], draws] += 1
    return bool(expected or actual), expected == actual


def audit_arrival_effects(entities, frame):
    """Imported stationary pickups and ongoing small explosions, including release."""
    pickups = Counter()
    for address in range(0x1628, 0x1928, 48):
        rec = frame[address:address+48]
        # The timer reaches zero one tick before the slot becomes vacant.
        if rec[0] and rec[10] == 1 and rec[1] in (2, 4) and rec[2:4] == bytes((4, 1)):
            cursor = int.from_bytes(rec[20:22], 'little')
            pickups[int.from_bytes(rec[4:7], 'little') * 256, int.from_bytes(rec[7:10], 'little') * 256,
                    (cursor - 0xA819) // 3 * 2 + 2 - rec[19]] += 1
    drops = Counter((e['x'], e['y'], e['sprite']['frame']) for e in entities
                    if e['type'] == 'BigAmmoRecover' and not e['MarkedToRemove'])
    return {'explosion': audit_small_explosions(entities, frame, visibility=True),
            'ammo': (bool(pickups or drops), pickups == drops)}


def audit_charge(entities, frame):
    """The player effect at $0C98 uses a 22-entry particle script, independent of X's pose."""
    native = []
    if frame[0xC98] and frame[0xCA2] == 1:
        native.append((int.from_bytes(frame[0xC9D:0xC9F], 'little'), int.from_bytes(frame[0xCA0:0xCA2], 'little'),
                       frame[0xCAE], frame[0xCAF] & 127))
    actual = [(e['x'] // 65536, e['y'] // 65536, 0x6E + e['charge']['Level'], e['charge']['NativeParticleImage'])
              for e in entities if e.get('charge') is not None and not e['MarkedToRemove']]
    if not (native or actual):
        return None
    return len(native) == len(actual), [p[2:] for p in native] == [p[2:] for p in actual], native == actual


def audit_splitters(entities, frame):
    """All dynamic lines, including a reserved slot before its first controller update."""
    native = sorted((int.from_bytes(frame[i+5:i+7], 'little'), int.from_bytes(frame[i+8:i+10], 'little'),
                     frame[i+1] == 0)
                    for i in range(0x1D08, 0x1E08, 16) if frame[i] and 0x15 <= frame[i+10] <= 0x1A)
    active = sorted((e['x'] // 65536, e['y'] // 65536, e['Spawning'])
                    for e in entities if e['type'] == 'ChangeDynamicPropertyTrigger'
                    and (e['Alive'] or e['Spawning']) and not e['MarkedToRemove'])
    if not (native or active):
        return None
    return ([p[:2] for p in native] == [p[:2] for p in active], native == active)


def audit_graphics(sample, frame):
    """Inspect $10 and $60 after the stage pass. $1F25 includes other tile requests."""
    actual = sample.get('HighwayGraphicsSample', {})
    expected = frame[0x1F08] if frame[0x40] else 0
    if not (actual.get('Group') or expected):
        return None
    key = (actual.get('Group'), actual.get('Key'), actual.get('Busy'))
    correct = bool(expected) and key == (expected, frame[0x98], bool(frame[0xF4]))
    return correct, correct and actual.get('Tiles') == frame[0x1F25]


def audit_walking(entities, frame):
    """Compare the active $04/02 script row, pose and remaining countdown."""
    x = frame[0xBA8:0xBE8]
    actual = next((e.get('walk') for e in entities if e['type'] == 'Player'), None)
    if not x[1] or x[2:4] != b'\x04\x02':
        return None if actual is None else False
    entry = x[15] & 15
    base = (x[23] & 127) - entry
    if base not in (3, 13) or entry >= 10:
        raise ValueError(f'Unexpected walking image {x[23]} at offset {entry}')
    index = (0, 1, 3, 6, 9, 12, 14, 16, 19, 22)[entry]
    return actual == dict(index=index, ticks=x[19], shooting=base == 13)


def compare(rows, native, scene, first, last, trace, clip, *, imported=False, graphics=False):
    # Keep import checks separate from the following controller updates.
    check([int(r['frame']) for r in rows] == list(range(first, last + 1)), 'Missing or reordered input')
    counts, diff = Counter(), {}
    calls = audio_transfers(scene)
    # $83:D6D2 suspends the dispatch after clearing the passenger's
    # draw bit. The displayed OBJ list stays latched until return.
    held_oam = {j: memoryview(scene)[(call['entry'] - 1)*SIZE:call['entry']*SIZE]
                for call in calls if call['cue'] == 0x24
                for j in range(call['entry'], call['returned'])}
    held_zero = {j: memoryview(scene)[(call['entry'] - 1)*SIZE:call['entry']*SIZE]
                 for call in calls if call['cue'] == 0x26
                 for j in range(call['entry'], call['returned'])}
    uploads = {j: call['cue'] for call in calls
               for j in range(call['entry'], call['returned'])}
    password_audit = PasswordScreenAudit()
    warning = {}
    bee_import = ImportedBeeImpactAudit(memoryview(scene)[:SIZE] if imported else None)
    for a in rows:
        j = int(a['frame'])
        b = native[j]
        frame = memoryview(scene)[j*SIZE:(j+1)*SIZE]
        line = next(trace, None)
        check(line is not None, 'Incomplete scene trace')
        sample = json.loads(line)
        check(sample.get('opening') is None, f'Stage load still active at {clip}:{j}')
        for prefix, names, observation in (
                ('charge', ('Occupancy', 'Image', 'Pose'), audit_charge(sample['entities'], frame)),
                ('splitter', ('Occupancy', 'State'), audit_splitters(sample['entities'], frame)),
                ('highwayLight', ('Occupancy', 'State'), audit_highway_light(sample['entities'], frame)),
                ('graphics', ('Queue', 'Tiles'), audit_graphics(sample, frame) if graphics else None)):
            if observation is not None:
                counts[prefix + 'Present'] += 1
                for name, equal in zip(names, observation):
                    counts[prefix + name] += int(equal)
                    if not equal:
                        diff.setdefault(prefix + name, j)
        if j in uploads or sample.get('upload') is not None:
            counts['musicUploadPresent'] += 1
            equal = uploads.get(j) == sample.get('upload')
            counts['musicUploadCue'] += int(equal)
            if not equal:
                diff.setdefault('musicUploadCue', j)
        if clip == 6:
            # $66 is a separate metasprite set, independent of the player's
            # locomotion clock. $1A keeps its last cell through initialization.
            if frame[0xBBE] == 0x66:
                counts['rescueCellPresent'] += 1
                cell = sample.get('rescuePose')
                if cell == dict(sheet='X1IntroPlayer', cell=frame[0xBBF] & 127):
                    counts['rescueCell'] += 1
                else:
                    diff.setdefault('rescueCell', j)
            zero = audit_zero(sample['entities'], frame, held_zero.get(j))
            if zero is not None:
                counts['zeroPresent'] += 1
                for key, equal in zero.items():
                    counts[key] += int(equal)
                    if not equal:
                        diff.setdefault(key, j)
            dialogue = sample.get('dialogue')
            if dialogue and not dialogue['window']['IntroFarewell']:
                warning.setdefault('opened', j)
                text = dialogue['text']
                if text:
                    warning.setdefault('started', j)
                    if text['Phase'] == 4:  # First confirmation wait, before a held Start can dismiss it.
                        warning.setdefault('page', j)
                        warning.setdefault('batch', text['BatchRemaining'])
                    if text['Phase'] == 10:
                        warning.setdefault('finished', j)
                if dialogue['window']['Phase'] == 5:
                    warning.setdefault('cleanup', j)
            occupied, visible = expected_portraits(frame)
            counts['portraitActors'] += occupied
            counts['portraitVisible'] += visible
            counts['dialogueWindows'] += int(expected_window(frame))
            counts['dialoguePrinting'] += int(expected_text(frame))
            for label, errors in (('portraitState', audit_portraits(frame, sample['entities'])),
                                  ('dialogueState', audit_dialogue(frame, sample.get('dialogue')))):
                # Also check the absence of actors before birth and after cleanup.
                if errors:
                    diff.setdefault(label, j)
                else:
                    counts[label] += 1
        logical, hidden, present, matches = audit_trace(sample, clip, j, frame)
        entities = sample['entities']
        for action, pose in (('walk', audit_walking(entities, frame)), ('air', audit_air(entities, frame)),
                             ('stand', audit_stand(entities, frame)), ('request', audit_request(entities, frame))):
            if pose is not None:
                counts[action + 'Present'] += 1
                counts[action + 'Pose'] += int(pose)
                if not pose:
                    diff.setdefault(action + 'Pose', j)
        locks, aligned = audit_locks(entities, frame)
        counts['lockPresent'] += locks
        counts['lockState'] += int(aligned)
        if not aligned:
            diff.setdefault('lockState', j)
        for label, audit in (('cameraEvent', audit_camera_events), ('cameraRecord', audit_camera_records),
                             ('splitterSide', audit_splitter_sides), ('rescueShot', audit_rescue_shot),
                             ('carrierSlot', audit_carrier), ('stunShot', audit_stun),
                             ('checkpointSlot', audit_checkpoint)):
            total, aligned = audit(entities, frame)
            counts[label + 'Present'] += total
            counts[label + 'State'] += int(aligned)
            if not aligned:
                diff.setdefault(label + 'State', j)
        if clip >= 4:
            expected = carrier_requests(scene, j)
            counts['carrierApproach'] += expected.count(0x18)
            counts['carrierPulse'] += expected.count(0x19)
            aligned = sample.get('carrierSounds') == expected
            counts['carrierAudioState'] += int(aligned)
            if not aligned:
                diff.setdefault('carrierAudioState', j)
        cars, car_errors = audit_cars(entities, frame, b)
        chassis, paired = audit_chassis(entities, frame)
        passengers, drawn, pose_errors = audit_vile_poses(entities, frame, held_oam.get(j))
        counts['vilePoseDrawFlag'] += drawn
        for label, total, matches_pose in (('carDraw', cars, not car_errors), ('roadChassis', chassis, paired),
                                           ('vilePose', passengers, not pose_errors)):
            counts[label + 'Present'] += total
            if matches_pose:
                counts[label + 'State'] += total
            else:
                diff.setdefault(label + 'State', j)
        occupied, visible, errors = audit_traffic_presentation(entities, frame)
        counts['trafficEffectPresent'] += occupied
        counts['trafficEffectVisible'] += visible
        if errors:
            diff.setdefault('trafficEffectState', j)
        else:
            counts['trafficEffectState'] += occupied
        occupied, visible, errors = audit_hurt_pulses(entities, frame)
        counts['hurtPulsePresent'] += occupied
        counts['hurtPulseVisible'] += visible
        if errors:
            diff.setdefault('hurtPulseState', j)
        else:
            counts['hurtPulseState'] += occupied
        health = audit_health_drops(entities, frame)
        if health is not None:
            counts['hpDropPresent'] += 1
            for metric, matched in health.items():
                counts[metric] += int(matched)
                if not matched:
                    diff.setdefault(metric, j)
        if clip in (2, 3):
            for label, (active, good) in (
                    ('explosion', audit_small_explosions(sample['entities'], frame, visibility=True)),
                    ('recovery', audit_highway_recovery(sample['entities'], frame))):
                counts[label + 'Present'] += int(active)
                counts[label + 'Match'] += int(active and good)
                if not good:
                    diff.setdefault(label + 'Match', j)
        if imported and clip == 6 and j <= 20:
            for effect, (active, good) in audit_arrival_effects(sample['entities'], frame).items():
                counts[effect + 'Present'] += int(active)
                counts[effect + 'Match'] += int(good)
                if not good:
                    diff.setdefault(effect + 'Match', j)
        # The detached arm uses a single local crop instead of image 41.
        for name, kind, assembly, image, prefix, metric in (
                ('RoadAttackerDebris', 15, None, True, 'debris', 'debrisMotionImage'),
                ('IntroArmorFragment', 0x2B, 0x52, False, 'arm', 'armMotionVisibility'),
                ('IntroBoardingClamp', 0x2D, 0x29, True, 'boardingClamp', 'boardingClampMotionImage')):
            match = audit_effect(sample['entities'], frame, name, kind, assembly, image)
            if match is not None:
                counts[prefix + 'Present'] += 1
                counts[metric] += int(match)
                if not match:
                    diff.setdefault(metric, j)
        for name, kind, start, end, prefix in (('Crusher', 0x0F, 0x0E68, 0x1228, 'crusher'),
                                               ('CrusherHead', 9, 0x1428, 0x1628, 'crusherHead')):
            crusher = audit_crusher(sample['entities'], frame, name, kind, start, end)
            if crusher is not None:
                counts[prefix + 'Present'] += 1
                for field, matched in crusher.items():
                    counts[prefix + field] += int(matched)
                    if not matched:
                        diff.setdefault(prefix + field, j)
        if clip in (0, 1, 2):
            kind, label = (9, 'fallingRoad') if clip == 2 else (8, 'beeDeck')
            occupied, submitted, equal = audit_road_draws(entities, frame, kind)
            counts[label + 'Present'] += occupied
            counts[label + 'Visible'] += submitted
            counts[label + 'DrawState'] += occupied if equal else 0
            if not equal:
                diff.setdefault(label + 'DrawState', j)
        bee = audit_bee_blader(sample['entities'], frame)
        if bee is not None:
            counts['beeBladerPresent'] += 1
            counts['beeBladerMotionControl'] += int(bee)
            if not bee:
                diff.setdefault('beeBladerMotionControl', j)
        for audit, presence in ((audit_highway, 'highwayPresent'), (audit_highway_effects, 'highwayEffectPresent'),
                                (audit_lemon_impacts, 'lemonImpactPresent'),
                                (audit_vile_flash, 'vileFlashPresent'),
                                (lambda es, f: audit_bee_display(es, f, sample.get('GameplayBrightness')), 'beeDisplayPresent'),
                                (audit_bee_rotor, 'beeRotorPresent'),
                                (audit_crusher_debris, 'crusherDebrisPresent'),
                                (audit_crusher_chain, 'crusherChainPresent'),
                                (audit_crusher_burst, 'crusherBurstPresent'),
                                (audit_bee_impacts, 'beeImpactPresent'),
                                (audit_bee_bursts, 'beeBurstPresent'),
                                (lambda es, f: audit_impact_debris(sample, f, memoryview(scene)[(j-1)*SIZE:j*SIZE]
                                                                 if j else None), 'impactDebrisPresent'),
                                (bee_import, 'importedBeeImpactPresent')):
            measurements = audit(sample['entities'], frame)
            if measurements is not None:
                counts[presence] += 1
                for metric, equal in measurements.items():
                    counts[metric] += int(equal)
                    if not equal:
                        diff.setdefault(metric, j)
        ball = audit_ball_de_voux(sample['entities'], frame)
        if ball is not None:
            counts['ballPresent'] += 1
            counts['ballMotionControl'] += int(ball)
            if not ball:
                diff.setdefault('ballMotionControl', j)
        rounds = audit_bee_rounds(sample['entities'], frame)
        if rounds is not None:
            counts['beeRoundsPresent'] += 1
            counts['beeRoundsMotionControl'] += int(rounds)
            if not rounds:
                diff.setdefault('beeRoundsMotionControl', j)
        gun = audit_gunvolt(sample['entities'], frame)
        if gun:
            counts['gunVoltPresent'] += 1
            for metric, equal in gun.items():
                counts[metric] += int(equal)
                if not equal:
                    diff.setdefault(metric, j)
        traffic = audit_traffic(sample['entities'], frame)
        if traffic:
            counts['trafficPresent'] += 1
            for metric, equal in traffic.items():
                counts[metric] += int(equal)
                if not equal:
                    diff.setdefault(metric, j)
        smoke = audit_smoke(sample['entities'], frame)
        if smoke:
            counts['smokePresent'] += 1
            for metric, equal in smoke.items():
                counts[metric] += int(equal)
                if not equal:
                    diff.setdefault(metric, j)
        busters, positions, motion, slots, matched, semis, draws = audit_busters(entities, frame, b)
        counts['busterSlots'] += slots
        counts['busterSlotState'] += slots if matched else 0
        counts['semiPresent'] += semis
        counts['semiDraw'] += draws
        if not matched:
            diff.setdefault('busterSlotState', j)
        if draws != semis:
            diff.setdefault('semiDraw', j)
        if busters:
            counts['busterPresent'] += 1
            for metric, equal in [('busterPositions', positions), ('busterMotion', motion)]:
                counts[metric] += int(equal)
                if not equal:
                    diff.setdefault(metric, j)
        passengers = Counter(initialized_passengers(frame))
        if passengers:
            observed = Counter((e['x'], e['y'], e['sprite']['hp']) for e in sample['entities']
                               if e['type'] == 'RoadAttackerPassenger' and not e['MarkedToRemove'])
            counts['passengerPresent'] += 1
            counts['passengerPositionHP'] += int(passengers == observed)
            if passengers != observed:
                diff.setdefault('passengerPositionHP', j)
        carriers = Counter(initialized_carriers(frame))
        if carriers:
            positions = Counter((e['x'], e['y']) for e in sample['entities']
                                if e['type'] == 'RoadAttackerCarrier' and not e['MarkedToRemove'])
            counts['carrierPresent'] += 1
            counts['carrierPosition'] += int(carriers == positions)
            if carriers != positions:
                diff.setdefault('carrierPosition', j)
        shells, equal = audit_road_shells(sample['entities'], frame)
        if shells:
            counts['roadShellsPresent'] += 1
            counts['roadShellsSample'] += int(equal)
            if not equal:
                diff.setdefault('roadShellsSample', j)
        wheels, equal = audit_spiky(sample['entities'], frame)
        if wheels or not equal:
            counts['spikyPresent'] += wheels
            counts['spikyState'] += wheels if equal else 0
            if not equal:
                diff.setdefault('spikyState', j)
        if clip == 2:
            carrier = audit_bomb_carrier(sample['entities'], frame)
            if carrier is not None:
                counts['bombCarrierPresent'] += 1
                for key, equal in carrier.items():
                    counts[key] += int(equal)
                    if not equal:
                        diff.setdefault(key, j)
            bombs, equal = audit_bomb_motion(sample['entities'], frame)
            counts['bombsPresent'] += bombs
            counts['bombMotion'] += bombs if equal else 0
            if not equal:
                diff.setdefault('bombMotion', j)
        shots, equal = audit_road_shots(sample['entities'], frame)
        if shots:
            counts['roadShotsPresent'] += 1
            counts['roadShotsSample'] += int(equal)
            if not equal:
                diff.setdefault('roadShotsSample', j)
        counts['logicalObservations'] += logical
        counts['hiddenObservations'] += hidden
        if present:
            counts['jammingerPresent'] += 1
            counts['jammingerSample'] += int(matches)
            if not matches:
                diff.setdefault('jammingerSample', j)
        valid = a['alive'] == 'True' and a['state'] not in ('DYING', 'NONE')
        def exact(keys, tolerance=0):
            return valid and all(abs(int(a[k + '65536']) - 256 * b[k]) <= tolerance for k in keys)

        position = exact(('x', 'y'))
        velocity = exact(('vx', 'vy'))
        hp = valid and int(a['hp']) == (b['health'] & 127)
        camera = int(a['cameraX']) == b['camera_x'] and int(a['cameraY']) == b['camera_y']
        controller = valid and a['state'] in PLAYER_CONTROLLERS.get(b['state'], ())
        if b['state'] == 0x22:
            # $81:89FF dispatches startup, descent and touchdown separately.
            controller = valid and a['state'] == {0: 'SPAWN', 2: 'SPAWN', 4: 'SPAWN_END'}.get(b['substate'])
        scene_player = sample.get('rescuePlayer')
        if b['state'] in RESCUE_MODES or scene_player is not None:
            mode = RESCUE_MODES.get(b['state'])
            controller = (valid and scene_player is not None and mode is not None and
                          scene_player['mode'] == mode and scene_player['step'] == b['substate'] and
                          scene_player['captured'] == (mode != 'Conversation') and
                          scene_player['held'] == (mode == 'Conversation'))
            counts['rescuePresent'] += 1
            counts['rescueController'] += int(controller)
            if not controller:
                diff.setdefault('rescueController', j)
            # $84:A052 initially leaves the previous locomotion image in place.
            if frame[0xBBE] == 0x66 or (frame[0xBBE] == 0 and b['substate'] == 2 and mode == 'Stun'):
                counts['rescueAnimationPresent'] += 1
                animated = controller and (scene_player['assembly'], scene_player['image'],
                    scene_player['remaining'], scene_player['flags']) == (
                    frame[0xBBE], frame[0xBBF], frame[0xBBB], frame[0xBB7])
                counts['rescueAnimation'] += int(animated)
                if not animated:
                    diff.setdefault('rescueAnimation', j)
        if frame[0x1F9B] == 4 and b['state'] in (0x1A, 0x18):
            counts['exitPresent'] += 1
            players = [e['sprite']['Visible'] for e in sample['entities']
                       if e['type'] == 'Player' and not e['MarkedToRemove']]
            expected = EXIT_POSES.get((b['state'], b['substate']))
            match = valid and len(players) == 1 and (a['state'], players[0]) == expected
            phase = sample.get('exitPhase')
            controller = match and phase in EXIT_PHASES.get((b['state'], b['substate']), ())
            if controller and phase in ('Centered', 'Wait'):
                controller = sample.get('exitWait') == int.from_bytes(frame[0xC33:0xC35], 'little')
            counts['exitController'] += int(controller)
            if not controller:
                diff.setdefault('exitController', j)
            counts['exitPose'] += int(match)
            if not match:
                diff.setdefault('exitPose', j)
        # WRAM $0BA8..$1F49 is cleared on teardown. In particular, $1E48
        # becomes menu state. Never treat the zeroed player slot as a pose.
        present, menu_matches = password_audit(frame, sample, a) if clip == 6 else (False, False)
        if present:
            counts['passwordPresent'] += 1
            counts['passwordState'] += int(menu_matches)
            if not menu_matches:
                diff.setdefault('passwordState', j)
        checks = [('camera', camera), ('rng', int(a['rng']) == b['rng'])]
        if clip != 6 or not post_stage(frame):
            checks.extend([('playerController', controller), ('position', position), ('velocity', velocity),
                           ('motion', position and velocity), ('within2px', exact(('x', 'y'), 2*65536)),
                           ('hp', hp), ('motionCameraHP', position and velocity and hp and camera)])
            if not valid:
                diff.setdefault('playerUnavailable', j)
        for key, ok in checks:
            counts[key] += int(ok)
            if not ok:
                diff.setdefault(key, j)

        # Compare multisets of (type, integer X, integer Y), independent of slot order.
        original = Counter()
        for i in range(0xE68, 0x1228, 64):
            kind = ACTORS.get(frame[i+10])
            if frame[i] and kind:
                original[kind, int.from_bytes(frame[i+5:i+7], 'little'), int.from_bytes(frame[i+8:i+10], 'little')] += 1
        actual = Counter()
        for item in filter(None, a['actors'].split(';')):
            kind, x, y = item.split(':')
            if kind in ACTORS.values():
                actual[kind, int(x), int(y)] += 1
        if original or actual:
            counts['actorsPresent'] += 1
            counts['actorPositions'] += int(original == actual)
            counts['actorRoster'] += int(Counter(k for k, _, _ in original.elements()) ==
                                         Counter(k for k, _, _ in actual.elements()))
            if original != actual:
                diff.setdefault('actorPositions', j)
    result = dict(first=first, last=last, frames=len(rows), exact=dict(counts), firstMismatch=diff)
    if warning:
        result['warning'] = warning
    return result


def audit_video_holds(scene, rows, first, last):
    """Explain repeated gameplay clocks from previous WRAM, never pace the engine here."""
    data = memoryview(scene)
    pending = tails = 0
    for j in range(first, last + 1):
        before = data[(j - 1) * SIZE:j * SIZE]
        after = data[j * SIZE:(j + 1) * SIZE]
        check(rows[j]['frame'] == j and rows[j]['lag'] == 0 and (after[0xB9E] - before[0xB9E]) % 256 == 1,
              f'Unexpected input or video clock at {j}')
        busy = before[0xB9D] == 0xFF
        tail = before[0x90] == 3 and 0 < int.from_bytes(before[0xFA:0xFC], 'little') < 32
        held = before[0xB9C] == after[0xB9C]
        check(held == (busy or tail), f'Unexplained logic clock at {j}')
        pending += int(busy)
        tails += int(tail and not busy)
    return dict(first=first, last=last, pending=pending, decompressionTail=tails)


def check_continuation(continuous, standalone):
    """Compare import and continuation with identical clocks and inputs."""
    if standalone and int(standalone[0]['frame']) == 0:
        standalone = standalone[1:]
    check(len(continuous) == len(standalone) > 0, 'Incomplete arrival comparison')
    for a, b in zip(continuous, standalone):
        for field in a:
            if field == 'actors':
                # Allocation indices can differ. Preserve multiplicity at each position.
                equal = sorted(a[field].split(';')) == sorted(b[field].split(';'))
            else:
                equal = a[field] == b[field]
            check(equal, f"Arrival import changed {field} at {a['clip']}/{a['frame']}")
    return len(continuous)


def check_highway_prefix(run):
    """Check the first movie after READY without externally imposed cadence."""
    for field in ('position', 'velocity', 'playerController', 'camera', 'hp', 'rng', 'trafficMotion',
                  'trafficAnimation', 'smokeSlotMotion', 'actorPositions', 'busterMotion', 'gunVoltControl',
                  'splitterState', 'graphicsQueue', 'graphicsTiles', 'chargeOccupancy', 'chargeImage', 'chargePose'):
        check(run['exact'].get(field, 0) and field not in run['firstMismatch'],
              f"Intro highway transfer changed {field} at {run['firstMismatch'].get(field)}")

    # Keep the unassisted run accountable for hidden and submitted work,
    # including controllers whose lifetime ends before the first Bee.
    for count, fields in (
            (628, ('crusherMotionHP',)), (640, ('crusherHeadMotionHP',)),
            (225, ('gunVoltPositionHP', 'gunVoltControl')),
            (451, ('crusherDebrisAllocation', 'crusherDebrisPosition', 'crusherDebrisVelocity',
                   'crusherDebrisAnimation', 'crusherDebrisTimer', 'crusherDebrisVisibility')),
            (249, ('crusherChainAllocation', 'crusherChainPosition', 'crusherChainAnimation',
                   'crusherChainVisibility')),
            (46, ('crusherBurstAllocation', 'crusherBurstPosition', 'crusherBurstAnimation',
                  'crusherBurstVisibility'))):
        for field in fields:
            check(run['exact'].get(field) == count and field not in run['firstMismatch'],
                  f'Autonomous Crusher encounter regression: {field}')


def check_highway_ticks(traces, restored, scenes):
    """Check continuous dispatches across the movie boundary and real save restores."""
    prior = None
    timing = []
    for clip, scene in enumerate(scenes):
        first = dispatch = 1
        if clip == 0:
            prefix = check_ready_prefix(scene, traces)
            check(prefix == check_ready_prefix(scene, restored), 'Inconsistent stage load')
            first = prefix['samples']
            dispatch = first + 2
        count = true_holds = 0
        # Vile stops the ordinary stage clock during the final transition.
        last_dispatch = 2719 if clip == 6 else len(scene) // SIZE - 1
        for frame in range(first, len(scene) // SIZE):
            sample = next(traces, None)
            check(sample is not None and sample == next(restored, None),
                  f'Highway save/restore changed the scene at {clip}:{frame}')
            count += 1
            obj = json.loads(sample)
            check(obj['frame'] == frame and obj['clip'] == clip, f'Highway sample missing at {clip}:{frame}')
            if clip == 0 and frame == 867:
                # The pickup masks the last column of the exploding body.
                orders = [e['sprite'].get('crusherOrder') for e in obj['entities']
                          if e['type'] == 'Crusher' and e['sprite'].get('crusherOrder') is not None]
                hp = [d['order'] for e in obj['entities'] if e['type'] == 'BigHealthRecover'
                      for d in e['recovery'].get('draws') or ()]
                check(len(orders) == len(hp) == 1 and orders[0] < hp[0],
                      'Health pickup must cover the exploding Crusher')
            tick = obj['gameplayTick']
            # The two READY handoff samples use their own teleport clock.
            if dispatch <= frame <= last_dispatch:
                expected = (scene[frame * SIZE + 0xB9C] - scene[(frame-1) * SIZE + 0xB9C]) % 256
                check(expected in (0, 1) and tick - prior == expected, f'Highway dispatch mismatch at {clip}:{frame}')
                true_holds += int(expected == 0)
            prior = tick
        timing.append(dict(firstDispatch=dispatch, lastDispatch=last_dispatch,
                           holds=true_holds, snapshotSamples=count))
    check(next(traces, None) is None and next(restored, None) is None, 'Extra highway sample')
    return timing


def check_transfer_ticks(traces, restored, native, last_gameplay):
    """Validate autonomous gameplay admissions and the independent snapshot continuation."""
    prior = None
    holds = 0
    for i, row in enumerate(native):
        sample = next(traces, None)
        check(sample is not None and sample == next(restored, None),
              f'Intro transfer snapshot changed the scene at {i}')
        data = json.loads(sample)
        check(data['frame'] == i and data['clip'] == 6, f'Missing transfer sample {i}')
        tick = data['gameplayTick']
        if 0 < i <= last_gameplay:
            expected = (row['logic_counter'] - native[i - 1]['logic_counter']) % 256
            check(expected in (0, 1) and tick - prior == expected, f'Intro transfer dispatch mismatch at {i}')
            holds += int(expected == 0)
        prior = tick
    check(next(traces, None) is None and next(restored, None) is None, 'Extra transfer sample')
    return dict(dispatches=last_gameplay - holds, holds=holds, snapshotSamples=len(native))


def report(captures, output):
    groups = defaultdict(dict)
    for name, first, last in RUNS:
        with (output / name / 'engine.csv').open(encoding='utf-8-sig') as stream:
            current = first
            for row in csv.DictReader(stream):
                clip = int(row['clip'])
                check(first <= clip <= last and clip in (current, current + 1), 'Invalid clip order')
                current = clip
                groups[name].setdefault(clip, []).append(row)
        check(set(groups[name]) == set(range(first, last + 1)), 'Missing clip')
    with ExitStack() as stack:
        traces = {name: stack.enter_context(gzip.open(output / name / 'scene.jsonl.gz')) for name in groups}
        results = score(captures, groups, traces)
        for trace in traces.values():
            check(next(trace, None) is None, 'Extra scene records')
    live, saved = output / 'transfers0', output / 'snapshots0'
    check(sha(live / 'engine.csv') == sha(saved / 'engine.csv'), 'Snapshot altered the highway replay')
    with gzip.open(live / 'scene.jsonl.gz') as trace, gzip.open(saved / 'scene.jsonl.gz') as restored:
        scenes = [(captures / f'{clip}/scene.bin').read_bytes() for clip in range(7)]
        for clip, timing in enumerate(check_highway_ticks(trace, restored, scenes)):
            results[clip]['runs']['transfers0']['timing'] = timing
    live, saved = output / 'transfers6', output / 'snapshots6'
    check(sha(live / 'engine.csv') == sha(saved / 'engine.csv'), 'Snapshot altered the transfer replay')
    with (captures / '6/frames.csv').open(encoding='utf-8-sig') as stream:
        native = [dict(logic_counter=int(row['logic_counter'])) for row in csv.DictReader(stream)]
    with gzip.open(live / 'scene.jsonl.gz') as trace, gzip.open(saved / 'scene.jsonl.gz') as restored:
        results[6]['runs']['transfers6']['timing'] = check_transfer_ticks(trace, restored, native, 2719)
    return dict(level=sha(LEVEL), wholeSceneParity=False, clips=results)


def score(captures, groups, traces):
    results = []
    previous = None
    jump_counts = []
    for i, label in enumerate(CLIPS):
        folder = captures / str(i)
        source = extract(folder, label)['source']
        check(sha(folder / 'source.bk2') == source['movie_sha256'], 'Unexpected movie')
        check(source == json.loads((ROOT / f'docs/parity/x1-intro/{i}.json').read_text())['source'],
              'Capture differs from reviewed reference')
        scene = (folder / 'scene.bin').read_bytes()
        check(previous is None or scene[:SIZE] == previous, 'Discontinuous scene')
        previous = scene[-SIZE:]
        with (folder / 'frames.csv').open(encoding='utf-8-sig') as stream:
            native = [dict((k, int(v)) for k, v in row.items()) for row in csv.DictReader(stream)]
        jump_counts.append(audit_jump_guns(native, scene))
        first, last = (234 if i == 0 else 1), source['frames']
        runs = {}
        for name, by_clip in groups.items():
            if i not in by_clip:
                continue
            imported = i != 0 and i == min(by_clip)
            rows = by_clip[i]
            initial = None
            if i == 0:
                opening = check_ready_prefix(scene, traces[name], rows)
                check(opening['samples'] == first, 'Unexpected stage dispatch')
                rows = rows[first:]
            if imported:
                initial = compare(rows[:1], native, scene, 0, 0, traces[name], i, imported=True)
                rows = rows[1:]
            runs[name] = compare(rows, native, scene, first, last, traces[name], i, imported=imported,
                                 graphics=i != 6 and name in ('main0', 'main2', 'transfers0', 'transfers2', 'transfers4'))
            if i == 0:
                runs[name]['opening'] = opening
            if initial is not None:
                runs[name]['initial'] = initial
            if label == 'Vile' and name in ('clock4', 'paced4'):
                runs[name]['arrivalByLogicTick'] = audit_arrival(by_clip[i], scene, reference_clock=name == 'clock4')
                runs[name]['capturePositionAndCameraByLogicTick'] = capture_motion(
                    by_clip[i], native, reference_clock=name == 'clock4')
        if i in (1, 2, 3, 4):
            standalone = 'local3' if i == 3 else f'transfers{i}'
            runs[standalone]['continuationUpdates'] = check_continuation(
                groups['transfers0'][i], groups[standalone][i])
        if i == 5:
            runs['transfers4']['continuationUpdates'] = check_continuation(
                groups['transfers0'][i], groups['transfers4'][i])
            check_continuation(groups['transfers0'][i], groups['cars'][i])
        if i in (5, 6):
            pairs = [('paced4', 'cars')]
            if i == 6:
                runs['transfers6']['continuationUpdates'] = check_continuation(
                    groups['transfers0'][i], groups['transfers6'][i])
                pairs.extend([('paced4', 'local6'), ('clock4', 'clock6')])
            for carried, restored in pairs:
                runs[restored]['continuationUpdates'] = check_continuation(groups[carried][i], groups[restored][i])
        # The opening before dispatch and the stage exit run different schedulers.
        holds = audit_video_holds(scene, native, first, 2719 if label == 'Vile' else last)
        clip = dict(clip=i, movie=source['movie'], videoHolds=holds, runs=runs)
        if label == 'Vile':
            clip['audioTransfers'] = audio_transfers(scene)
        results.append(clip)
    check(tuple(map(sum, zip(*jump_counts))) == (738, 12), 'Incomplete Intro jump and shot coverage')
    return results


def check_vile_flashes(clock):
    # Two overlapping 21-tick flashes cover 32 combat frames. The rescue
    # contributes 37 more samples, including its inherited dust coordinates.
    check(clock['exact'].get('vileFlashPresent', 0) >= 69, 'Incomplete Vile flash observations')
    for metric in ('vileFlashAllocation', 'vileFlashPosition', 'vileFlashAnimation', 'vileFlashVisibility'):
        first = clock['firstMismatch'].get(metric)
        check(clock['exact'].get(metric, 0) == clock['exact']['vileFlashPresent'] and first is None,
              f'Combat or rescue flash regression: {metric} at {first}')


def check_regressions(result):
    # Enforce only demonstrated equalities. Never bless a specific mismatch.
    intro = result['clips'][0]['runs']['paced0']
    for name in ('paced0', 'chain', 'main0', 'transfers0'):
        check(result['clips'][0]['runs'][name].get('opening') ==
              dict(samples=234, ready=164, initialized=163, enabled=130, forcedBlank=69,
                   highwayMarker=25, highwayLight=164),
              f'Incomplete stage load in {name}')
    for run_name, last in [('chain', 493), ('paced0', 1395)]:
        run = result['clips'][0]['runs'][run_name]
        for metric in ('playerController', 'motionCameraHP'):
            check(run['first'] == 234 and run['exact'].get(metric, 0) >= last - 233 and
                  run['firstMismatch'].get(metric, run['last'] + 1) > last,
                  f'Teleport or opening regression in {run_name}: {metric}')
    for metric in ('trafficPresent', 'trafficMotion', 'trafficAnimation'):
        check(intro['exact'].get(metric) == 220, f'Highway traffic regression: {metric}')
    for metric in ('smokePresent', 'smokeCount', 'smokeAllocation', 'smokeSlotMotion'):
        check(intro['exact'].get(metric) == 105, f'Highway exhaust regression: {metric}')
    check(intro['last'] == 2415 and intro['frames'] == 2182,
          'Expected the entire reference-paced gameplay interval of the first movie')
    for metric in ('position', 'velocity', 'playerController', 'hp', 'camera', 'motionCameraHP', 'rng'):
        check(intro['exact'].get(metric) == intro['frames'] and metric not in intro['firstMismatch'],
              f'Opening gameplay regression: {metric} at {intro["firstMismatch"].get(metric)}')
    for count, metrics in (
            (225, ('gunVoltPresent', 'gunVoltPositionHP', 'gunVoltControl')),
            (628, ('crusherPresent', 'crusherMotionHP', 'crusherVisibility', 'crusherImage')),
            (640, ('crusherHeadPresent', 'crusherHeadMotionHP', 'crusherHeadVisibility', 'crusherHeadImage')),
            (380, ('beeBladerPresent', 'beeBladerMotionControl', 'beeDisplayPalette', 'beeDisplayBrightness')),
            (381, ('beeDisplayPresent', 'beeDisplayAllocation')),
            (307, ('beeRotorPresent', 'beeRotorAllocation', 'beeRotorPosition', 'beeRotorAnimation', 'beeRotorSoundClock')),
            (40, ('beeRotorReleaseMotion',)),
            (249, ('crusherChainPresent', 'crusherChainAllocation', 'crusherChainPosition',
                   'crusherChainAnimation', 'crusherChainVisibility')),
            (46, ('crusherBurstPresent', 'crusherBurstAllocation', 'crusherBurstPosition',
                  'crusherBurstAnimation', 'crusherBurstVisibility')),
            (451, ('crusherDebrisPresent', 'crusherDebrisAllocation', 'crusherDebrisPosition', 'crusherDebrisVelocity',
                   'crusherDebrisAnimation', 'crusherDebrisTimer', 'crusherDebrisVisibility')),
            (304, ('lemonImpactPresent', 'lemonImpactAllocation', 'lemonImpactPosition',
                   'lemonImpactSource', 'lemonImpactAnimation')),
            (242, ('beeRoundsPresent', 'beeRoundsMotionControl')),
            (656, ('busterPresent', 'busterPositions', 'busterMotion')),
            (1146, ('actorsPresent', 'actorRoster', 'actorPositions'))):
        for metric in metrics:
            check(intro['exact'].get(metric) == count and metric not in intro['firstMismatch'],
                  f'Opening actor regression: {metric} at {intro["firstMismatch"].get(metric)}')
    # At video sample 494 the original holds $0B9C at 65. The ordinary
    # replay consumes that input as a gameplay update. Gate the common prefix.
    chain = result['clips'][0]['runs']['chain']
    for metric, minimum in [('trafficMotion', 210), ('trafficAnimation', 210), ('smokeSlotMotion', 74),
                            ('smokeAllocation', 74), ('rng', 260)]:
        check(chain['exact'].get(metric, 0) >= minimum and
              chain['firstMismatch'].get(metric, chain['frames'] + 1) > 493, f'Opening regression: {metric}')
    section = result['clips'][3]['runs']['local3']
    check(section['frames'] == 349, 'Expected the complete Jamminger segment')
    for metric in ('motionCameraHP', 'rng', 'actorRoster', 'playerController'):
        expected = section['exact']['actorsPresent'] if metric == 'actorRoster' else section['frames']
        check(expected > 0 and section['exact'][metric] == expected, f'Jamminger regression: {metric}')
    check(section['exact'].get('jammingerPresent') == 142 and section['exact'].get('jammingerSample') == 142,
          f"Jamminger motion, state or image mismatch at {section['firstMismatch'].get('jammingerSample')}")
    check(section['exact'].get('busterPresent') == section['exact'].get('busterMotion') == 123,
          'Jamminger buster regression')
    for index, name, prefix in [(0, 'paced0', 1571), (2, 'local2', 417),
                                (2, 'paced2', 467), (5, 'cars', 159)]:
        run = result['clips'][index]['runs'][name]
        check(run['exact'].get('busterMotion', 0) > 0 and
              run['firstMismatch'].get('busterMotion', run['frames'] + 1) > prefix,
              f'Buster regression in {name}')
    for i, frames, holds, actors, shots, debris in ((4, 1170, 6, 1170, 118, 211), (5, 489, 0, 416, 179, 162)):
        runs = result['clips'][i]['runs']
        check(runs['transfers0']['timing'] == dict(firstDispatch=1, lastDispatch=frames, holds=holds,
                                                   snapshotSamples=frames), f'Car timing regression in {i}')
        check(runs['transfers4']['continuationUpdates'] == frames, f'Incomplete car continuation in {i}')
        for name in ('transfers0', 'transfers4'):
            run = runs[name]
            check(not run['firstMismatch'], f"Car regression in {i}/{name}: {run['firstMismatch']}")
            for count, metrics in (
                    (frames, ('playerController', 'motionCameraHP', 'rng')),
                    (actors, ('actorPositions', 'actorRoster')), (shots, ('busterMotion',)),
                    (debris, ('debrisMotionImage', 'debrisPresent'))):
                for metric in metrics:
                    check(run['exact'].get(metric) == count, f'Car coverage changed in {i}/{name}: {metric}')
            if i == 4:
                check(run['exact']['roadShotsPresent'] == run['exact']['roadShotsSample'] == 429,
                      f'Lost inherited child slot fractions in {name}')
                check(run['exact']['graphicsQueue'] == run['exact']['graphicsTiles'] == 28,
                      f'Incomplete group 7 in {name}')
    for name in ('local4', 'transfers4', 'paced4', 'clock4'):
        initial = result['clips'][4]['runs'][name]['initial']
        check(initial['frames'] == initial['exact']['motionCameraHP'] == initial['exact']['rng'] == 1 and
              not initial['firstMismatch'], f'Initial TAScar import regression in {name}')
    tascar = result['clips'][4]['runs']['local4']
    check(tascar['exact'].get('jammingerPresent') == 221 and tascar['exact'].get('jammingerSample') == 221,
          f"TAScar Jamminger mismatch at {tascar['firstMismatch'].get('jammingerSample')}")
    check(tascar['frames'] == 1170, 'Incomplete TAScar segment')
    check(tascar['exact']['actorRoster'] == 1170, 'TAScar mapped actor roster regression')
    check(tascar['exact'].get('roadShotsPresent', 0) > 0, 'Missing TAScar shot observations')
    for metric, first_allowed in [('actorPositions', 582), ('roadShotsSample', 582),
                                  ('roadShellsSample', 582), ('playerController', 582),
                                  ('motionCameraHP', 582), ('rng', 582), ('hp', 635)]:
        check(tascar['firstMismatch'].get(metric, 1171) >= first_allowed, f'TAScar regression: {metric}')
    check(tascar['exact'].get('busterMotion', 0) >= 92 and
          tascar['firstMismatch'].get('busterMotion', 1171) >= 716,
          'Autonomous TAScar buster regression')
    paced = result['clips'][4]['runs']['paced4']
    check(paced['frames'] == 1170 and paced['exact']['actorRoster'] == 1170,
          'Incomplete paced TAScar actor roster')
    for metric in ('lemonImpactPresent', 'lemonImpactAllocation', 'lemonImpactPosition',
                   'lemonImpactSource', 'lemonImpactAnimation'):
        check(paced['exact'].get(metric) == 37 and metric not in paced['firstMismatch'],
              f'TAScar buster impact regression: {metric} at {paced["firstMismatch"].get(metric)}')
    check(paced['exact'].get('roadShellsPresent') == paced['exact'].get('roadShellsSample') == 1090,
          f"Shell position, image or visibility mismatch at {paced['firstMismatch'].get('roadShellsSample')}")
    check(paced['exact'].get('roadShotsPresent') == paced['exact'].get('roadShotsSample') == 429,
          'Paced TAScar shot lifecycle or motion differs')
    for metric in ('hp', 'rng', 'motionCameraHP', 'position', 'velocity', 'camera',
                   'actorPositions', 'playerController'):
        check(paced['exact'].get(metric) == paced['frames'],
              f"Paced TAScar regression: {metric} at {paced['firstMismatch'].get(metric)}")
    handoff = result['clips'][5]['runs']['paced4']
    check(handoff['frames'] == handoff['exact'].get('hp') == 489, 'Carrier handoff health regression')
    check(paced['exact'].get('carrierPresent') == paced['exact'].get('carrierPosition') == 240,
          'TAScar carrier position regression during transfer or flight')
    for segment, occupied in [(4, 211), (5, 162), (6, 20)]:
        for mode in ('paced4', 'clock4'):
            exact = result['clips'][segment]['runs'][mode]['exact']
            check(exact.get('debrisPresent') == exact.get('debrisMotionImage') == occupied,
                  f'Fragment slot, motion or image regression: clip {segment} ({mode})')
    for run, expected in [(paced, 118), (handoff, 179)]:
        check(run['exact'].get('busterPresent') == run['exact'].get('busterPositions') == expected,
              f"X1 buster position regression at {run['firstMismatch'].get('busterPositions')}")
        check(run['exact'].get('busterMotion') == expected,
              f"X1 buster speed regression at {run['firstMismatch'].get('busterMotion')}")
    for metric in ('carrierPresent', 'carrierPosition', 'motionCameraHP', 'playerController', 'rng'):
        check(handoff['exact'].get(metric) == 489, f'Carrier handoff regression: {metric}')
    for metric in ('actorsPresent', 'actorRoster', 'actorPositions', 'roadShellsPresent', 'roadShellsSample'):
        check(handoff['exact'].get(metric) == 416, f'Delivered cars regression: {metric}')
    # Start from the savestate itself, without carrying the TAScar run forward.
    cars = result['clips'][5]['runs']['cars']
    for count, metrics in [
            (489, ('carrierPosition', 'playerController', 'motionCameraHP', 'rng')),
            (416, ('roadShellsSample', 'actorPositions', 'actorRoster')),
            (162, ('debrisMotionImage',)), (179, ('busterMotion',))]:
        for metric in metrics:
            check(cars['exact'].get(metric) == count and metric not in cars['firstMismatch'],
                  f"Independent carrier import regression: {metric} at {cars['firstMismatch'].get(metric)}")
    for segment, name in ((5, 'cars'), (6, 'cars'), (6, 'local6'), (6, 'clock6')):
        run = result['clips'][segment]['runs'][name]
        check(run['continuationUpdates'] == run['frames'] == (489 if segment == 5 else 3107),
              f'Incomplete continuation check: {segment} {name}')
    for name, segment in (('cars', 5), ('local6', 6), ('clock6', 6), ('transfers6', 6)):
        run = result['clips'][segment]['runs'][name]
        initial = run['initial']
        check(initial['first'] == initial['last'] == 0 and initial['frames'] == 1 and
              not initial['firstMismatch'], f"Initial {name} import regression: {initial['firstMismatch']}")
        for metric in ('playerController', 'motionCameraHP', 'rng', 'debrisMotionImage', 'carrierPosition'):
            check(initial['exact'].get(metric) == 1, f'Missing initial {name} observation: {metric}')
        if segment == 5:
            check(initial['exact'].get('roadShellsSample') == initial['exact'].get('actorPositions') == 1,
                  'The stopped pair must be active before the first input')
            continue
        for effect, present in (('ammo', 19), ('explosion', 7)):
            check(initial['exact'].get(effect + 'Present') == 1 and run['exact'].get(effect + 'Present') == present
                  and run['exact'].get(effect + 'Match') == 20, f'{name} {effect} import or release regression')
        check(run['exact'].get('debrisPresent') == run['exact'].get('debrisMotionImage') == 20,
              f'{name} debris lifetime or motion changed')
        # Unpaced replay advances through the first audio transfer. Check
        # progress up to that boundary without requiring a future mismatch.
        prefix = 48 if name == 'local6' else 2921
        for metric in ('motionCameraHP', 'rng', 'carrierPosition', 'playerController', 'musicUploadCue'):
            check(run['firstMismatch'].get(metric, 3108) > prefix, f'{name} arrival regression: {metric}')
    check([(clip['videoHolds']['pending'], clip['videoHolds']['decompressionTail']) for clip in result['clips']] ==
          [(51, 2), (7, 0), (4, 0), (0, 0), (4, 2), (0, 0), (39, 1)], 'Unexpected Intro scheduler boundaries')
    calls = result['clips'][6]['audioTransfers']
    check([(c['cue'], c['entry'], c['returned'], c['resumed']) for c in calls] == [
        (0x23, 49, 58, 60), (0x24, 628, 637, 639),
        (0x25, 1549, 1565, 1566), (0x26, 2146, 2149, 2150)
    ], 'Vile audio upload observations changed')
    encounter = result['clips'][6]['runs']['paced4']
    for metric, prefix in [('carrierPosition', 49), ('rng', 49), ('actorPositions', 199),
                           ('camera', 366), ('playerController', 616), ('motion', 617), ('position', 761)]:
        check(encounter['exact'].get(metric, 0) > 0 and encounter['firstMismatch'].get(metric, 3108) > prefix,
              f'Encounter regression: {metric}')
    clock = result['clips'][6]['runs']['clock4']
    highway = result['clips'][0]['runs']['transfers0']
    for key, expected in [('crusherVisibility', 628), ('crusherHeadVisibility', 640),
                          ('crusherImage', 628), ('crusherHeadImage', 640)]:
        check(highway['exact'].get(key) == expected and key not in highway['firstMismatch'],
              f'Crusher draw timing regression in {key} at {highway["firstMismatch"].get(key)}')
    second_highway = result['clips'][1]['runs']['transfers0']
    check_highway_prefix(highway)
    for clip, live in enumerate((2182, 703, 1108, 349, 1170, 489, 2921)):
        continuous_run = result['clips'][clip]['runs']['transfers0']
        exact = continuous_run['exact']
        for name, run in result['clips'][clip]['runs'].items():
            if 'initial' not in run:
                continue
            observed = run['initial']['exact']
            for metric, expected in (
                    ('lockState', 1), ('cameraEventState', 1), ('cameraRecordState', 1),
                    ('splitterSideState', 1), ('splitterSidePresent', int(clip == 3)),
                    ('lockPresent', 2 if clip in (1, 2) else 0),
                    ('cameraEventPresent', (0, 2, 2, 1, 0, 0, 0)[clip]),
                    ('rescueShotState', 1), ('rescueShotPresent', 0),
                    ('stunShotState', 1), ('stunShotPresent', 0),
                    ('checkpointSlotState', 1), ('checkpointSlotPresent', 0),
                    ('carrierSlotState', 1), ('carrierSlotPresent', int(clip in (5, 6))),
                    ('standPresent', int(clip in (5, 6))), ('standPose', int(clip in (5, 6)))):
                check(observed.get(metric, 0) == expected, f'Initial {metric} changed in {clip}/{name}')
        check(exact.get('highwayLightPresent') == exact.get('highwayLightOccupancy') ==
              exact.get('highwayLightState') == live,
              f'Highway light record changed at segment {clip}')
        for expected, fields in (
                ((136, 114, 0, 6, 332, 223, 754)[clip], ('standPresent', 'standPose')),
                ((1078, 804, 230, 0, 0, 0, 0)[clip], ('lockPresent',)),
                ((2209, 804, 988, 80, 413, 0, 0)[clip], ('cameraEventPresent', 'cameraRecordPresent')),
                ((1131, 0, 758, 80, 413, 0, 0)[clip], ('splitterSidePresent',)),
                ((0, 0, 0, 0, 241, 489, 2921)[clip], ('carrierSlotPresent',)),
                (116 if clip == 6 else 0, ('rescueShotPresent',)),
                (1010 if clip == 6 else 0, ('stunShotPresent',)),
                (80 if clip == 2 else 0, ('checkpointSlotPresent',)),
                ((0, 0, 0, 0, 6, 17, 31)[clip], ('carrierPulse',)),
                (int(clip in (4, 6)), ('carrierApproach',)),
                (continuous_run['frames'] if clip >= 4 else 0, ('carrierAudioState',)),
                (continuous_run['frames'], ('lockState', 'cameraEventState', 'cameraRecordState', 'splitterSideState',
                                            'carrierSlotState', 'rescueShotState', 'stunShotState', 'checkpointSlotState')),
                ((366, 175, 588, 156, 267, 67, 0)[clip], ('airPresent', 'airPose')),
                ((14, 8, 0, 2, 18, 19, 3)[clip], ('requestPresent', 'requestPose')),
                (408 if clip == 0 else 0, ('carDrawPresent', 'carDrawState')),
                ({4: 4116, 5: 832}.get(clip, 0), ('roadChassisPresent', 'roadChassisState')),
                (1806 if clip == 6 else 0, ('vilePosePresent', 'vilePoseState')),
                (1796 if clip == 6 else 0, ('vilePoseDrawFlag',)),
                ((1322, 439, 387, 183, 201, 304, 73)[clip], ('busterSlots', 'busterSlotState')),
                ((110, 40, 40, 80, 61, 0, 0)[clip], ('semiPresent', 'semiDraw')),
                ({0: 324, 6: 2114}.get(clip, 0), ('trafficEffectPresent', 'trafficEffectState')),
                ({0: 264, 6: 1895}.get(clip, 0), ('trafficEffectVisible',)),
                ((1558, 333, 520, 185, 445, 156, 17)[clip], ('walkPresent', 'walkPose')),
                ((34, 34, 0, 0, 51, 0, 2)[clip], ('hurtPulsePresent', 'hurtPulseState')),
                ((32, 32, 0, 0, 48, 0, 0)[clip], ('hurtPulseVisible',)),
                ({0: 244, 5: 3}.get(clip, 0), ('hpDropPresent', 'hpDropMotion', 'hpDropPose', 'hpDropDraw'))):
            for field in fields:
                check(exact.get(field, 0) == expected and field not in continuous_run['firstMismatch'],
                      f'Intro presentation regression in {clip}: {field}')
        wheels = {0: 115, 2: 7}.get(clip, 0)
        check(exact.get('spikyPresent', 0) == exact.get('spikyState', 0) == wheels and
              'spikyState' not in continuous_run['firstMismatch'],
              f'Spiky controller or animation changed at segment {clip}')
    for run in (highway, second_highway):
        check(not run['firstMismatch'], f"Autonomous highway regression: {run['firstMismatch']}")
    arrivals = result['clips'][1]['runs']
    check(arrivals['transfers1']['continuationUpdates'] == 703, 'Second highway continuation incomplete')
    for name in ('transfers1', 'local1', 'paced1'):
        initial = arrivals[name]['initial']
        check(initial['first'] == initial['last'] == 0 and initial['frames'] == 1 and
              not initial['firstMismatch'], f"Initial {name} import regression: {initial['firstMismatch']}")
        for metric in ('motionCameraHP', 'rng', 'importedBeeImpactLifetime', 'importedBeeImpactMotion',
                       'importedBeeImpactAnimation', 'importedBeeImpactRetention'):
            check(initial['exact'].get(metric) == 1, f'Missing initial {name} observation: {metric}')
    check(highway['timing'] == dict(firstDispatch=236, lastDispatch=2415, holds=53, snapshotSamples=2182),
          'Incomplete autonomous highway timing check')
    check(second_highway['timing'] == dict(firstDispatch=1, lastDispatch=703, holds=7, snapshotSamples=703),
          'Second deck timing changed')
    for i, standalone, frames, holds, actors, shots, explosions, pickups in (
            (2, 'transfers2', 1108, 4, 236, 267, 117, 68),
            (3, 'local3', 349, 0, 142, 123, 57, 39)):
        runs = result['clips'][i]['runs']
        check(runs['transfers0']['timing'] == dict(firstDispatch=1, lastDispatch=frames, holds=holds,
                                                   snapshotSamples=frames), f'Changed highway timing in clip {i}')
        check(runs[standalone]['continuationUpdates'] == frames, f'Incomplete continuation in clip {i}')
        for name in (('transfers0', standalone, 'main2', 'paced2') if i == 2 else ('transfers0', standalone)):
            run = runs[name]
            check(not run['firstMismatch'], f"Highway regression in {i}/{name}: {run['firstMismatch']}")
            if name != 'transfers0':
                initial = run['initial']
                check(initial['first'] == initial['last'] == 0 and initial['frames'] == 1 and
                      not initial['firstMismatch'] and initial['exact']['motionCameraHP'] == 1 and
                      initial['exact']['rng'] == 1, f'Highway import regression in {name}')
            for count, metrics in (
                    (frames, ('playerController', 'motionCameraHP', 'rng')),
                    (actors, ('actorPositions',)), (shots, ('busterMotion',)),
                    (explosions, ('explosionPresent', 'explosionMatch')),
                    (pickups, ('recoveryPresent', 'recoveryMatch'))):
                for metric in metrics:
                    check(run['exact'].get(metric) == count, f'Highway coverage changed in {name}: {metric}')
            if i == 2:
                for key in ('bombCarrierPresent', 'bombCarrierMotion', 'bombCarrierState', 'bombCarrierImage'):
                    check(run['exact'].get(key) == 224 and key not in run['firstMismatch'],
                          f'Bomb Been carrier regression in {key} at {run["firstMismatch"].get(key)}')
                check(run['exact']['bombsPresent'] == run['exact']['bombMotion'] == 287,
                      f'Bomb Been child motion changed in {name}')
                check(run['exact']['highwayState'] == 736 and run['exact']['highwayEffectMotion'] == 490,
                      f'Falling road coverage changed in {name}')
                if name != 'paced2':
                    check(run['exact']['graphicsQueue'] == run['exact']['graphicsTiles'] == 42,
                          f'Missing road transfers in {name}')
    for clip, runs, frames, impacts, debris in [(0, ('transfers0', 'paced0'), 2182, 30, 22),
                                               (1, ('transfers0', 'transfers1', 'paced1'), 703, 75, 23)]:
        for name in runs:
            run = result['clips'][clip]['runs'][name]
            for count, metrics in (
                    (frames, ('position', 'velocity', 'hp', 'motionCameraHP', 'rng', 'camera', 'playerController')),
                    (91, ('beeBurstPresent', 'beeBurstSlotMotion')),
                    (impacts, ('beeImpactPresent', 'beeImpactLifetime', 'beeImpactMotion', 'beeImpactAnimation',
                               'beeImpactRetention')),
                    (debris + 2, ('impactDebrisPresent',)),
                    (debris, ('impactDebrisState',)),
                    (4, ('impactDebrisRetirement',))):
                for metric in metrics:
                    check(run['exact'].get(metric) == count and metric not in run['firstMismatch'],
                          f'Intro deck regression in {clip} {name}: {metric}')
    for clip, expected, splitters in [(0, 60, 1119), (2, 42, 697)]:
        main = result['clips'][clip]['runs'][f'main{clip}']
        for field in ('graphicsPresent', 'graphicsQueue', 'graphicsTiles'):
            check(main['exact'].get(field) == expected and field not in main['firstMismatch'],
                  f'Graphics queue regression in clip {clip}: {field}')
        check(main['exact']['motionCameraHP'] == main['exact']['rng'] == main['frames'],
              f'Unexpected stage dispatch in clip {clip}')
        for run_name in (f'paced{clip}', f'main{clip}'):
            run = result['clips'][clip]['runs'][run_name]
            check(run['exact']['splitterPresent'] == run['exact']['splitterState'] == splitters,
                  f'Splitter lifetime regression in {run_name}')
    # Include reserved splitter slots and particle coordinates before terrain pushout.
    for clip, names, count in [(0, ('main0', 'paced0'), 1130),
                               (1, ('local1', 'paced1'), 193),
                               (2, ('main2', 'paced2'), 557),
                               (3, ('local3',), 75),
                               (4, ('paced4', 'clock4'), 418),
                               (5, ('paced4', 'clock4'), 255)]:
        for name in names:
            run = result['clips'][clip]['runs'][name]
            for field in ('chargePresent', 'chargeOccupancy', 'chargeImage', 'chargePose'):
                check(run['exact'].get(field) == count and field not in run['firstMismatch'],
                      f'Charge particle regression in clip {clip} ({name}): {field}')
    for clip, name, count in [(3, 'local3', 80), (4, 'paced4', 413), (4, 'clock4', 413)]:
        run = result['clips'][clip]['runs'][name]
        check(run['exact'].get('splitterPresent') == run['exact'].get('splitterState') == count,
              f'Splitter lifetime regression in {name}')
    autonomous = result['clips'][6]['runs']['transfers6']
    check(autonomous['timing'] == dict(dispatches=2679, holds=40, snapshotSamples=3108),
          'Missing autonomous X1 clock or save/restore observations')
    continuous = result['clips'][6]['runs']['transfers0']
    check(continuous['timing'] == dict(firstDispatch=1, lastDispatch=2719, holds=40, snapshotSamples=3107),
          'Continuous transfer timing regression on the last segment')
    check(autonomous['continuationUpdates'] == 3107, 'Incomplete Vile continuation')
    check_vile_flashes(autonomous)
    check_vile_flashes(continuous)
    for playback in (continuous, autonomous):
        check(playback.get('warning') == dict(opened=988, started=1079, page=1174, batch=3,
                                               finished=1212, cleanup=1302),
              'Native dialogue scheduler or warning glyph batch changed')
        for field, count in (('portraitActors', 760), ('portraitVisible', 443), ('portraitState', 3107),
                             ('dialogueWindows', 808), ('dialoguePrinting', 445), ('dialogueState', 3107)):
            check(playback['exact'].get(field) == count and field not in playback['firstMismatch'],
                  f"Intro dialogue regression: {field} at {playback['firstMismatch'].get(field)}")
        check(playback['exact'].get('passwordPresent') == playback['exact'].get('passwordState') == 186,
              'Missing X1 password scene after the exit teleport')
        check(playback['exact'].get('camera') == playback['exact'].get('rng') == 3107,
              'Camera or RNG diverged across the scene boundary')
        check(playback['exact'].get('motionCameraHP') == playback['exact'].get('playerController') == 2921,
              'Player comparison must end at teardown')
    for count, metrics in [
            (37, ('musicUploadPresent', 'musicUploadCue')),
            (47, ('busterPresent', 'busterMotion')),
            (104, ('armPresent', 'armMotionVisibility')),
            (202, ('exitPresent', 'exitController', 'exitPose')),
            (413, ('boardingClampPresent', 'boardingClampMotionImage')),
            (495, ('smokePresent', 'smokeCount', 'smokeVelocity', 'smokePosition', 'smokeSlotMotion', 'smokeAllocation')),
            (1805, ('passengerPresent', 'passengerPositionHP')),
            (1417, ('zeroPresent', 'zeroPresentation')),
            (1863, ('rescueCellPresent', 'rescueCell')),
            (1938, ('rescueAnimationPresent', 'rescueAnimation')),
            (1939, ('rescuePresent', 'rescueController')),
            (2509, ('actorsPresent', 'actorPositions', 'actorRoster'))]:
        for metric in metrics:
            check(autonomous['exact'].get(metric) == count and metric not in autonomous['firstMismatch'],
                  f'Autonomous carrier transfer regression: {metric}')
            check(continuous['exact'].get(metric) == count and metric not in continuous['firstMismatch'],
                  f'Continuous carrier transfer regression: {metric}')
    check_vile_flashes(clock)
    for run in (clock, encounter):
        check(run['arrivalByLogicTick'] == dict(landingCamera=26, landingDust=26),
              'Landing camera or dust regression on the original logic clock')
        check(run['capturePositionAndCameraByLogicTick'] == 767,
              'Capture movement or camera drift after attachment')
    check(clock['exact'].get('rescuePresent') == clock['exact'].get('rescueController') == 1939,
          'Player capture ownership, grip or farewell step regressed')
    check(clock['exact'].get('rescueAnimationPresent') == clock['exact'].get('rescueAnimation') == 1938,
          'Player stun, grip or conversation animation regressed')
    check(clock['exact'].get('musicUploadPresent') == clock['exact'].get('musicUploadCue') == 37,
          'Missing, misplaced or incorrect Intro music request during a recorded transfer')
    check(clock['exact'].get('smokePresent') == clock['exact'].get('smokeCount') == 495,
          'Damaged armor smoke lifetime regressed')
    for metric in ('smokeVelocity', 'smokePosition', 'smokeSlotMotion', 'smokeAllocation'):
        check(clock['exact'].get(metric, 0) == 495, f'Damaged armor smoke regressed: {metric}')
    check(clock['exact'].get('armPresent') == 104 and clock['exact'].get('armMotionVisibility', 0) == 104,
          'Detached armor trajectory, bounce or display parity regressed')
    check(clock['exact'].get('boardingClampPresent') == clock['exact'].get('boardingClampMotionImage') == 413,
          'Passenger transfer clamp regressed')
    check(clock['exact'].get('exitController') == 202, 'Intro exit controller or wait timer regressed')
    check(clock['exact'].get('exitPresent') == clock['exact'].get('exitPose') == 202,
          'Intro exit walk, teleport or visibility regressed')
    check(clock['exact'].get('actorsPresent') == clock['exact'].get('actorPositions') == 2509,
          'Mapped encounter actors diverged during rescue or departure')
    for metric, prefix in [('camera', 2921), ('rng', 2921), ('playerController', 2921), ('position', 2921),
                           ('motionCameraHP', 2921), ('carrierPosition', 2921)]:
        check(clock['exact'].get(metric, 0) > 0 and clock['firstMismatch'].get(metric, 3108) > prefix,
              f'Clock-paced encounter regression: {metric}')
    check(clock['exact'].get('busterPresent') == clock['exact'].get('busterMotion') == 47,
          'Clock-paced armor impact or player shot retirement changed')
    check(clock['exact'].get('passengerPresent') == clock['exact'].get('passengerPositionHP') == 1805,
          'Clock-paced armor position or HP differs from allocation through escape')
    # Negative controls omit the music holds. Start now meets a different
    # character batch. 28 glyphs at normal speed and 4 batches of 8 leave
    # 7 glyphs on update 1176, entering PageWait with one slot unused.
    # Do not realign the remainder of these deliberately off-clock runs.
    for name in ('paced4', 'local6', 'cars'):
        unpaced = result['clips'][6]['runs'][name]
        check(unpaced.get('warning') == dict(opened=967, started=1058, page=1176, batch=1,
                                              finished=1214, cleanup=1304),
              f'Unexpected unpaced text schedule in {name}')
        for metric, expected in [('motionCameraHP', 2572), ('playerController', 2642),
                                 ('rescueController', 1794), ('rescueAnimation', 1370), ('exitController', 109)]:
            check(unpaced['exact'].get(metric) == expected, f'Unpaced encounter changed in {name}: {metric}')
    second = result['clips'][1]['runs']['paced1']
    check(second['first'] == 1 and second['last'] == second['frames'] == 703, 'Missing second Bee Blader updates')
    for expected, metrics in [
            (703, ('position', 'velocity', 'playerController', 'camera', 'hp', 'motionCameraHP', 'rng')),
            (31, ('importedBeeImpactPresent', 'importedBeeImpactLifetime')),
            (30, ('importedBeeImpactMotion', 'importedBeeImpactAnimation', 'importedBeeImpactRetention')),
            (258, ('busterPresent', 'busterMotion')),
            (33, ('ballPresent', 'ballMotionControl')),
            (357, ('beeBladerPresent', 'beeBladerMotionControl', 'beeDisplayPalette', 'beeDisplayBrightness')),
            (358, ('beeDisplayPresent', 'beeDisplayAllocation')),
            (298, ('beeRotorPresent', 'beeRotorAllocation', 'beeRotorPosition', 'beeRotorAnimation', 'beeRotorSoundClock')),
            (46, ('beeRotorReleaseMotion',)),
            (146, ('lemonImpactPresent', 'lemonImpactAllocation', 'lemonImpactPosition',
                   'lemonImpactSource', 'lemonImpactAnimation')),
            (218, ('beeRoundsPresent', 'beeRoundsMotionControl')),
            (391, ('actorsPresent', 'actorRoster', 'actorPositions'))]:
        for metric in metrics:
            check(second['exact'].get(metric) == expected, f'Second Bee Blader regression: {metric}')
    floor = result['clips'][2]['runs']['paced2']
    check(floor['first'] == 1 and floor['last'] == floor['frames'] == 1108, 'Incomplete falling road clip')
    for expected, metrics in [
            (1108, ('position', 'velocity', 'playerController', 'camera', 'hp', 'motionCameraHP', 'rng')),
            (17, ('importedBeeImpactPresent', 'importedBeeImpactLifetime')),
            (16, ('importedBeeImpactMotion', 'importedBeeImpactAnimation', 'importedBeeImpactRetention')),
            (267, ('busterPresent', 'busterPositions', 'busterMotion')),
            (236, ('actorsPresent', 'actorPositions', 'actorRoster')),
            (736, ('highwayPresent', 'highwayCount', 'highwayAllocation', 'highwayPosition',
                   'highwayControl', 'highwayVelocity', 'highwayState')),
            (490, ('highwayEffectPresent', 'highwayEffectMotion', 'highwayDebrisVelocity', 'highwayEffectAnimation'))]:
        for metric in metrics:
            check(floor['exact'].get(metric) == expected and metric not in floor['firstMismatch'],
                  f'Falling road regression: {metric} at {floor["firstMismatch"].get(metric)}')


def check_road_draws(result):
    """Each encounter has its own offscreen tail and held display updates."""
    for clip, label, occupied, visible in [(0, 'beeDeck', 64, 51), (1, 'beeDeck', 57, 44),
                                           (2, 'fallingRoad', 262, 223)]:
        run = result['clips'][clip]['runs']['transfers0']
        first = run['firstMismatch'].get(label + 'DrawState')
        check(first is None, f'{label} submission diverged at {clip}/{first}')
        for suffix, total in [('Present', occupied), ('Visible', visible), ('DrawState', occupied)]:
            check(run['exact'].get(label + suffix) == total, f'Incomplete {label} {suffix} coverage in clip {clip}')


def check_zero_motion(result):
    """Require the newer motion fields on fresh comparisons, including the import."""
    runs = result['clips'][6]['runs']
    for name in ('transfers0', 'transfers6'):
        run = runs[name]
        for metric in ('zeroOccupancy', 'zeroPosition', 'zeroVelocity', 'zeroVisibility'):
            check(run['exact'].get(metric) == 1417 and metric not in run['firstMismatch'],
                  f"Rescue NPC regression in {name}: {metric} at {run['firstMismatch'].get(metric)}")
    check('zeroPresent' not in runs['transfers6']['initial']['exact'],
          'Unexpected rescue NPC in the initial Vile state')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('captures', type=Path)
    parser.add_argument('output', type=Path)
    parser.add_argument('--analyze-only', action='store_true')
    parser.add_argument('--check', action='store_true')
    args = parser.parse_args()
    if not args.analyze_only:
        replay(args.captures.resolve(), args.output.resolve())
    result = report(args.captures, args.output)
    (args.output / 'results.json').write_text(json.dumps(result, indent=2) + '\n', encoding='utf8')
    if args.check:
        check_regressions(result)
        check_road_draws(result)
        check_zero_motion(result)
    for clip in result['clips']:
        for name, r in clip['runs'].items():
            print(clip['clip'], name, r['frames'], r['exact'], r['firstMismatch'])


if __name__ == '__main__':
    main()
