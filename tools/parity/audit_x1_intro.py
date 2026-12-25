"""Reduce consecutive read-only X1 Intro captures to testable actor observations."""
import argparse
import csv
import hashlib
import json
import zipfile
from pathlib import Path

from audit_x1_lifetimes import Lifetimes, native_actors

CLIPS = ('ultil first Bee Blade', 'ultil second Bee Blade', 'falling floor area',
         'Jamminger area', 'TAScar', 'cars before Vile', 'Vile')
SIZE = 8192


def extract(directory, label):
    meta = json.loads((directory / 'metadata.json').read_text())
    if (meta['movie'] != f'X1 Intro Stage ({label}).bk2' or meta['core'] != 'BSNESv115+'
            or meta['rom_sha1'] != 'C65216760BA99178100A10D98457CF11496C2097'
            or meta['scene_bytes_per_frame'] != SIZE):
        raise ValueError(f'Wrong reference for {label}')
    scene = (directory / 'scene.bin').read_bytes()
    trace = (directory / 'frames.csv').read_bytes()
    rows = list(csv.DictReader(trace.decode('utf-8-sig').splitlines()))
    if (len(rows) != meta['frames'] + 1 or len(scene) != SIZE * len(rows)
            or hashlib.sha256(scene).hexdigest().upper() != meta['scene_sha256']
            or hashlib.sha256(trace).hexdigest().upper() != meta['trace_sha256']):
        raise ValueError(f'Incomplete or altered trace for {label}')
    lives = Lifetimes()
    phases = []
    previous = {}
    for i, row in enumerate(rows):
        if int(row['frame']) != i or int(row['stage']) != 0:
            raise ValueError(f'Unexpected stage or frame at {label}/{i}')
        data = scene[i*SIZE:(i+1)*SIZE]
        actors = [a for a in native_actors(data) if 0xE68 <= int(a[0], 16) < 0x1228]
        lives.update(i, actors, (int(row['camera_x']), int(row['camera_y'])), i == 0)
        current = {}
        for slot, kind, active, _, _ in actors:
            start = int(slot, 16)
            body = data[start:start+64]
            state = (kind, body[1], body[2])
            current[slot] = state
            if previous.get(slot) != state:
                phases.append([i, slot, *state, int.from_bytes(body[4:7], 'little'),
                               int.from_bytes(body[7:10], 'little'),
                               int.from_bytes(body[26:28], 'little', signed=True),
                               int.from_bytes(body[28:30], 'little', signed=True)])
        previous = current
    return dict(source=meta, actors=lives.records, transitions=phases)


def jamminger_rows(directory, offset=0):
    scene = (directory / 'scene.bin').read_bytes()
    rows = list(csv.DictReader((directory / 'frames.csv').read_text().splitlines()))
    for frame in range(1, len(scene) // SIZE):
        camera = rows[frame-1]
        data = scene[frame*SIZE:(frame+1)*SIZE]
        for slot in range(0xE68, 0x1228, 64):
            b = data[slot:slot+64]
            if b[0] and b[10] == 0x36:
                yield (frame + offset, slot, int.from_bytes(data[0xBAC:0xBAF], 'little'),
                       int.from_bytes(data[0xBAF:0xBB2], 'little'),
                       b[1], b[2], int.from_bytes(b[4:7], 'little'), int.from_bytes(b[7:10], 'little'),
                       int.from_bytes(b[26:28], 'little', signed=True),
                       int.from_bytes(b[28:30], 'little', signed=True), b[23] & 127, b[53],
                       camera['camera_x'], camera['camera_y'])


def crusher_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    rows = list(csv.DictReader((directory / 'frames.csv').read_text().splitlines()))
    for frame in range(1420, 1672):
        data = scene[frame*SIZE:(frame+1)*SIZE]
        body, head = data[0xE68:0xEA8], data[0x1428:0x1468]
        if body[10] != 15 or head[10] != 9 or not body[0] or not head[0]:
            raise ValueError(f'Crusher pair absent at {frame}')
        yield (frame, rows[frame]['logic_counter'], body[2], body[3] if body[2] == 4 else 0,
               int.from_bytes(body[4:7], 'little'), int.from_bytes(body[7:10], 'little'),
               int.from_bytes(body[26:28], 'little', signed=True),
               int.from_bytes(body[28:30], 'little', signed=True), body[23] & 127, head[2],
               int.from_bytes(head[5:7], 'little'), int.from_bytes(head[8:10], 'little'),
               rows[frame-1]['camera_x'], rows[frame-1]['camera_y'], body[1])


def road_rows(directory, clip, first, last):
    scene = (directory / 'scene.bin').read_bytes()
    with (directory / 'frames.csv').open() as stream:
        rows = list(csv.DictReader(stream))
    for frame in range(first, last + 1):
        start = frame * SIZE + 0xEE8
        body = scene[start:start+64]
        shell = scene[start+64:start+128]
        if body[10] != 17 or shell[10] != 18:
            raise ValueError(f'Road Attacker absent in {clip} at {frame}')
        yield (clip, frame, rows[frame]['logic_counter'], int(rows[frame]['x']) // 256,
               shell[44], body[1], body[2], body[39] & 127,
               int.from_bytes(body[4:7], 'little'), int.from_bytes(body[7:10], 'little'),
               int.from_bytes(body[26:28], 'little', signed=True),
               int.from_bytes(body[28:30], 'little', signed=True),
               body[23] & 127, body[54], shell[23] & 127,
               int.from_bytes(shell[8:10], 'little') - int.from_bytes(body[8:10], 'little'),
               int(rows[frame]['y']) // 256,
               int.from_bytes(shell[5:7], 'little') - int.from_bytes(shell[34:36], 'little'),
               int.from_bytes(shell[8:10], 'little') - int.from_bytes(shell[36:38], 'little'))


def recoil_rows(captures):
    for clip in range(len(CLIPS)):
        scene = (captures / str(clip) / 'scene.bin').read_bytes()
        for frame in range(1, len(scene) // SIZE - 2):
            start = frame * SIZE + 0xBA8
            if scene[start + 2] != 14 or scene[start - SIZE + 2] == 14:
                continue
            for tick in range(3):
                pos = start + tick * SIZE
                actor = scene[pos:pos+64]
                yield (clip, frame, tick, actor[2], actor[3],
                       int.from_bytes(actor[26:28], 'little', signed=True),
                       int.from_bytes(actor[28:30], 'little', signed=True))


def road_shot_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    cameras = list(csv.DictReader((directory / 'frames.csv').read_text(encoding='utf-8-sig').splitlines()))
    for slot in range(0x1428, 0x1628, 64):
        pending = None
        for frame in range(1, len(cameras)):
            start = frame * SIZE
            actor = scene[start + slot:start + slot + 64]
            if pending is None:
                if actor[0] and actor[10] == 10:
                    if actor[1] or scene[start - SIZE + slot]:
                        raise ValueError(f'Unexpected shot start {frame}')
                    pending = frame
                continue
            if scene[start + 0xB9C] == scene[start - SIZE + 0xB9C]:
                continue
            if actor[10] != 10 or not actor[17] & 64:
                raise ValueError(f'Unexpected projectile identity or direction at {frame}')
            camera = cameras[frame - 1]
            yield (pending, slot, frame, int(camera['camera_x']), int(camera['camera_y']),
                   int.from_bytes(actor[4:7], 'little'), int.from_bytes(actor[7:10], 'little'), actor[0])
            if not actor[0]:
                pending = None
        if pending is not None:
            raise ValueError(f'Unfinished shot at {pending}')


def road_rider_rows(directory):
    movie = directory / 'source.bk2'
    meta = json.loads((directory / 'metadata.json').read_text())
    if hashlib.sha256(movie.read_bytes()).hexdigest().upper() != meta['movie_sha256']:
        raise ValueError('Wrong input movie for TAScar')
    with zipfile.ZipFile(movie) as archive:
        lines = archive.read('Input Log.txt').decode('utf-8-sig').splitlines()
    buttons = lines[1].split('#P1 ')[1].split('|')
    right = buttons.index('P1 Right')
    scene = (directory / 'scene.bin').read_bytes()
    for frame in range(604, 686):
        start = frame * SIZE
        player = scene[start + 0xBA8:start + 0xBE8]
        shell = scene[start + 0xF28:start + 0xF68]
        if len(shell) != 64 or shell[10] != 18:
            raise ValueError(f'Road Attacker shell absent in TAScar at {frame}')
        shot = scene[start + 0x1428:start + 0x1468]
        shooter = scene[start + 0xF68:start + 0xFA8]
        if not shooter[0] or shooter[10] != 0x11 or shooter[1:3] != bytes((2, 2)):
            raise ValueError(f'Adjacent Road Attacker not in pursuit at {frame}')
        if shot[0] and shot[10] != 10:
            raise ValueError(f'Unexpected shot at {frame}')
        if frame == 618:
            previous = scene[start - SIZE:start]
            if (previous[0xF68 + 54] != 1 or shooter[54] != 91 or
                    previous[0x1428] or not shot[0] or shot[1]):
                raise ValueError('Unexpected TAScar firing or initialization tick')
            for axis, offset in ((4, 24), (7, -12)):
                source = int.from_bytes(shooter[axis + 1:axis + 3], 'little')
                target = int.from_bytes(shot[axis + 1:axis + 3], 'little')
                if target != source + offset or shot[axis] != previous[0x1428 + axis]:
                    raise ValueError('Unexpected TAScar projectile offset or retained fraction')
        pad = lines[frame + 1].split('|')[2]
        if any(key != '.' for i, key in enumerate(pad) if i != right):
            raise ValueError(f'Unexpected additional input in TAScar at {frame}')
        yield (frame, int.from_bytes(player[4:7], 'little'), int.from_bytes(player[7:10], 'little'),
               int.from_bytes(player[26:28], 'little', signed=True),
               int.from_bytes(player[28:30], 'little', signed=True), shell[44],
               int(pad[right] != '.'), player[2], player[3], player[39] & 127,
               scene[start + 0xC13], shot[0], int.from_bytes(shot[4:7], 'little'),
               int.from_bytes(shot[7:10], 'little'))


def bee_blader_rows(captures):
    # Include allocation, initialization and the final release of the horizontal lock.
    for clip, first, last in ((0, 2031, 2411), (1, 328, 685)):
        directory = captures / str(clip)
        scene = (directory / 'scene.bin').read_bytes()
        trace = list(csv.DictReader((directory / 'frames.csv').read_text(encoding='utf-8-sig').splitlines()))
        previous_hp = 32
        for frame in range(first - 1, last + 1):
            start = frame * SIZE
            data = scene[start:start+SIZE]
            b = data[0xE68:0xEA8]
            if b[10] != 0x22 or b[11] != clip or bool(b[0]) != (frame < last):
                raise ValueError(f'Unexpected Bee Blader lifetime at {clip}/{frame}')
            clock = data[0xB9C]
            pending = frame < first
            rng = int.from_bytes(data[0xBA6:0xBA8], 'little')
            if rng != int(trace[frame]['rng']) or (pending and b[1] != 0):
                raise ValueError(f'Invalid Bee Blader allocation or RNG at {clip}/{frame}')
            if (clock - scene[start-SIZE+0xB9C]) % 256 > 1 or (not pending and b[39] > previous_hp):
                raise ValueError(f'Unexpected Bee Blader update at {clip}/{frame}')
            yield (clip, frame, clock, int.from_bytes(data[0xBAD:0xBAF], 'little'),
                   0 if pending else previous_hp - b[39], b[1], b[2], int.from_bytes(b[4:7], 'little'),
                   int.from_bytes(b[7:10], 'little'), int.from_bytes(b[28:30], 'little', signed=True),
                   b[39], b[62], b[23] & 127, b[52] if b[1] >= 6 else 0,
                   int.from_bytes(data[0x1E5E:0x1E60], 'little'), int.from_bytes(data[0x1E60:0x1E62], 'little'), rng)
            # Before initialization, HP still belongs to the last occupant of this slot.
            if not pending:
                previous_hp = b[39]


def carrier_background_rows(captures):
    # $88:93BA..9438 hides BG2 for two page transfers. $00:B8/BA are
    # the published scroll, independent of the enemy and camera slots.
    for clip, first, last in ((4, 931, 1170), (5, 1, 489), (6, 1, 2693)):
        scene = (captures / str(clip) / 'scene.bin').read_bytes()
        previous = None
        for frame in range(first, last + 1):
            start = frame * SIZE
            def word(address):
                return int.from_bytes(scene[start + address:start + address + 2], 'little')
            camera = word(0x1E4D), word(0x1E50)
            carrier = word(0xE6D), word(0xE70)
            scroll = word(0xB8), word(0xBA)
            visible = int(bool(scene[start + 0xC0] & 2))
            loading = clip == 4 and frame <= 965
            held = clip == 6 and (1549 <= frame <= 1564 or 2146 <= frame <= 2148)
            if scene[start + 0xE72] != 0x1A or visible != int(not loading or frame == 965):
                raise ValueError(f'Unexpected carrier or BG2 visibility at {clip}/{frame}')
            if held:
                if scroll != previous:
                    raise ValueError(f'BG2 advanced during a held update at {clip}/{frame}')
            elif not loading and scroll != (2848 + camera[0] - carrier[0], 336 + camera[1] - carrier[1]):
                raise ValueError(f'Carrier projection diverged at {clip}/{frame}')
            previous = scroll
            # Keep page transfers, held updates and their neighbors, phase
            # changes and periodic checkpoints. All frames are verified above.
            slot = start + 0xE68
            if (loading or held or frame in (first, last) or frame % 60 == 0
                    or clip == 6 and frame in (1548, 1565, 2145, 2149)
                    or scene[slot+2:slot+4] != scene[slot-SIZE+2:slot-SIZE+4]):
                yield (clip, frame, *camera, *carrier, *scroll, visible, int(held))


def carrier_rows(captures):
    # Start after the two graphics transitions, before the first motion update.
    for clip, first, last in ((4, 966, 1170), (5, 1, 476)):
        scene = (captures / str(clip) / 'scene.bin').read_bytes()
        for frame in range(first, last + 1):
            start = frame * SIZE
            a = scene[start + 0xE68:start + 0xEA8]
            if a[10] != 0x1A:
                raise ValueError(f'Carrier missing at {clip}/{frame}')
            def word(offset):
                return int.from_bytes(a[offset:offset + 2], 'little')
            yield (clip, frame, scene[start + 0xB9C],
                   int.from_bytes(scene[start + 0xBAD:start + 0xBAF], 'little'),
                   scene[start - SIZE + 0xE76], a[2], word(51) if (clip == 5 or frame >= 1095) else 0,
                   word(53) if a[2] != 2 else 0,
                   int.from_bytes(a[4:7], 'little'), int.from_bytes(a[7:10], 'little'),
                   int.from_bytes(a[26:28], 'little', signed=True))


def return_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    for frame in range(624, 2694):
        start = frame * SIZE
        carrier = scene[start + 0xE68:start + 0xEA8]
        if carrier[10] != 26 or carrier[2] != 10:
            raise ValueError(f'Unexpected carrier at {frame}')
        # The carrier runs before the encounter actor. Use its previous slot.
        prev = start - SIZE
        target = int.from_bytes(carrier[59:61], 'little')
        if target != 0xEA8:
            raise ValueError(f'Unexpected tracking slot at {frame}')
        actor = scene[prev + target:prev + target + 64]
        # The actor is released after boarding, then the same slot is reused
        # on departure. Stale coordinates are not evidence of a live actor.
        expected_kind = 0x32 if frame <= 2200 else 0x3C
        expected_live = frame <= 2017 or 2201 <= frame <= 2603
        if actor[10] != expected_kind or bool(actor[0]) != expected_live:
            raise ValueError(f'Unexpected carrier anchor lifetime at {frame}')
        yield (frame, scene[start + 0xB9C], int.from_bytes(actor[5:7], 'little'),
               int(bool(actor[16] & 64)), int(bool(actor[16] & 2)),
               int(scene[prev + 0x1F2C] < 128), carrier[3], carrier[51],
               int.from_bytes(carrier[4:7], 'little'), int.from_bytes(carrier[7:10], 'little'),
               int(carrier[1] == 4))


def passenger_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    # $0EA8 is allocated by the carrier. Stop at the first combat decision.
    for frame in range(211, 638):
        start = frame * SIZE
        a = scene[start + 0xEA8:start + 0xEE8]
        if not a[0] or a[10] != 0x32:
            raise ValueError(f'Unexpected encounter actor at {frame}')
        if frame == 211 and (scene[start - SIZE + 0xEA8] or
                             any(a[i] != scene[start - SIZE + 0xEA8 + i] for i in (4, 7))):
            raise ValueError('Unexpected arrival slot reuse')
        yield (frame, scene[start + 0xB9C], a[2], a[3],
               int.from_bytes(a[4:7], 'little'), int.from_bytes(a[7:10], 'little'),
               int.from_bytes(a[28:30], 'little', signed=True), a[23] & 127, a[19],
               int(bool(a[43] & 4)), int(scene[start + 0xBAA] == 0x1E))


def rescue_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    for frame in range(1303, 2017):
        d = scene[frame * SIZE:(frame + 1) * SIZE]
        if len(d) != SIZE or d[0xEB2] != 0x32 or d[0xEF2] != 0x33:
            raise ValueError(f'Unexpected rescue actors at {frame}')

        def xy(slot):
            return tuple(int.from_bytes(d[slot+i:slot+i+3], 'little') for i in (4, 7))

        def speed(offset):
            return int.from_bytes(d[offset:offset+2], 'little', signed=True)

        yield (frame, d[0xB9C], d[0xEAA], d[0xEAB], *xy(0xEA8), speed(0xEC2), speed(0xEC4),
               d[0xEBF] & 127, d[0xEBB], *xy(0xBA8), d[0xBAA], d[0xEEA], d[0xEEB],
               *xy(0xEE8), d[0xE6B], int(bool(d[0x1428])), *xy(0x1228))


def encounter_opening_rows(directory):
    # From input release through the lift before dialogue. Keep repeated clocks.
    scene = (directory / 'scene.bin').read_bytes()
    for frame in range(637, 989):
        d = scene[frame * SIZE:(frame + 1) * SIZE]
        if len(d) != SIZE or not d[0xEA8] or d[0xEB2] != 0x32:
            raise ValueError(f'Unexpected encounter actor at {frame}')

        def position(slot):
            return (int.from_bytes(d[slot + 4:slot + 7], 'little'),
                    int.from_bytes(d[slot + 7:slot + 10], 'little'))

        def velocity(slot):
            return (int.from_bytes(d[slot + 26:slot + 28], 'little', signed=True),
                    int.from_bytes(d[slot + 28:slot + 30], 'little', signed=True))

        def projectile(slot):
            if not d[slot]:
                return (-1, 0, 0, 0, 0)
            if d[slot + 10] != 0x16:
                raise ValueError(f'Unexpected projectile at {frame}/{slot:X}')
            return (d[slot + 2], *position(slot), *velocity(slot))

        a = d[0xEA8:0xEE8]
        yield (frame, d[0xB9C], a[2], a[3], *position(0xEA8), *velocity(0xEA8),
               a[23] & 127, a[19], int(bool(a[43] & 4)), a[39] & 127, a[39] >> 7,
               *position(0xBA8), d[0xBAA], d[0xC2F], d[0xC26],
               *projectile(0x1428), *projectile(0x1468), int.from_bytes(d[0xBA6:0xBA8], 'little'))


def handoff_rows(captures):
    previous = None
    for clip, first, last in ((5, 477, 489), (6, 1, 623)):
        scene = (captures / str(clip) / 'scene.bin').read_bytes()
        if previous is not None and scene[0xE68:0xEA8] != previous:
            raise ValueError('Carrier state differs across the Vile save boundary')
        for frame in range(first, last + 1):
            start = frame * SIZE
            previous = scene[start + 0xE68:start + 0xEA8]
            if previous[2] != 10 or previous[10] != 26:
                raise ValueError(f'Unexpected handoff at {clip}/{frame}')
            def read(address, size=2, signed=False):
                return int.from_bytes(scene[start+address:start+address+size], 'little', signed=signed)
            yield (clip, frame, read(0xB9C, 1), read(0xBAD), previous[3], read(0xE9B),
                   read(0xE6C, 3), read(0xE6F, 3), read(0xE82, signed=True),
                   read(0x1E5E), read(0x1E60), int(read(0xEA8, 1) != 0 and read(0xEB2, 1) == 50))


def encounter_camera_rows(scene):
    # Clip 6. These two writes originate outside the carrier controller.
    def word(frame, address):
        start = frame * SIZE + address
        return int.from_bytes(scene[start:start + 2], 'little')

    def transition(slot, kind, phase, before, after):
        matches = [i // SIZE for i in range(SIZE, len(scene), SIZE)
                   if scene[i+slot] and scene[i+slot+10] == kind and scene[i+slot+2] == phase
                   and scene[i+slot+3] == after and scene[i-SIZE+slot+3] == before]
        if len(matches) != 1:
            raise ValueError(f'Expected one camera event for {kind:02X}: {matches}')
        return matches[0]

    recall = transition(0xE68, 0x1A, 10, 14, 16)
    for first, source, offset in ((transition(0xEA8, 0x32, 26, 0, 2), 0xBAD, 128),
                                  (transition(0xEE8, 0x33, 2, 2, 4), 0xEED, 96)):
        target = word(first, source) - offset
        left = word(first - 1, 0x1E4D)
        last = first + (abs(target - left) + 1) // 2
        elapsed = sum(scene[i*SIZE+0xB9C] != scene[(i-1)*SIZE+0xB9C] for i in range(recall, first))
        for frame in range(first, last + 1):
            effective = left + max(-2, min(2, target - left))
            actual = tuple(word(frame, field) for field in (0x1E4D, 0x1E56, 0x1E58, 0x1E5E, 0x1E60))
            if actual != (left, effective, effective, target, target) or (left == target) != (frame == last):
                raise ValueError(f'Unexpected encounter camera at {frame}: {actual}')
            yield (frame, int(frame == first), word(frame, 0xBAD), word(frame, source), *actual, elapsed if frame == first else 0)
            left = effective


def verify_debris_retirement(scene):
    # Use the simulation clock, not the movie frame index. The final two
    # groups still have fragments in flight at the end of this capture.
    for frame, expected in ((28, 12), (177, 6), (209, 6), (221, 12), (426, 6), (449, 4), (460, 2)):
        retired = 0
        for slot in range(0x1928, 0x1D08, 32):
            start = frame * SIZE + slot
            if not scene[start] or scene[start + 10] != 15 or scene[start - SIZE]:
                continue
            piece = scene[start + 11]
            for offset in range(start + SIZE, len(scene), SIZE):
                if not scene[offset]:
                    clock = scene[offset - slot + 0xB9C]
                    if (clock ^ piece) & 1 == 0:
                        raise ValueError(f'Unexpected fragment retirement parity at {offset // SIZE}')
                    retired += 1
                    break
                if scene[offset + 10] != 15 or scene[offset + 11] != piece:
                    raise ValueError(f'Fragment replaced without release at {offset // SIZE}')
        if retired != expected:
            raise ValueError(f'Unexpected retirement count for group {frame}: {retired}')


def debris_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    verify_debris_retirement(scene)
    for frame in (28, 177, 209, 221, 426, 449, 460):
        car = frame * SIZE + (0xEE8 if frame == 28 else 0xEA8)
        for slot in range(0x1928, 0x1D08, 32):
            address = frame * SIZE + slot
            part = scene[address:address + 32]
            if not part[0] or part[10] != 15 or scene[address - SIZE]:
                continue
            for age in range(len(scene) // SIZE - frame):
                start = (frame + age) * SIZE
                offset = start + slot
                sample = scene[offset:offset + 32]
                clock = scene[start + 0xB9C]
                left = int.from_bytes(scene[start+0x1E4D:start+0x1E4F], 'little')
                top = int.from_bytes(scene[start+0x1E50:start+0x1E52], 'little')
                # $81:F35E returns before display on the initialization tick.
                draw = int(bool(age and sample[0] and (clock ^ part[11]) & 1))
                if draw and not sample[14]:
                    raise ValueError(f'Missing display flag at {frame + age}')
                yield (frame, scene[car + 1], slot, age, part[11],
                       int.from_bytes(sample[4:7], 'little') - 256 * int.from_bytes(scene[car+5:car+7], 'little'),
                       int.from_bytes(sample[7:10], 'little') - 256 * int.from_bytes(scene[car+8:car+10], 'little'),
                       int.from_bytes(sample[26:28], 'little', signed=True),
                       int.from_bytes(sample[28:30], 'little', signed=True),
                       sample[23] & 127, sample[19], clock,
                       left - int.from_bytes(scene[car+5:car+7], 'little'),
                       top - int.from_bytes(scene[car+8:car+10], 'little'), draw, int(bool(sample[0])))
                if not sample[0]:
                    break


def road_drop_rows(captures):
    # Follow the item pool independently of the effect pool. The ammo
    # countdown crosses the clip boundary, whose sample zero is a repeat.
    for clip, first, last in ((4, 966, 1170), (5, 1, 489), (6, 1, 20)):
        path = captures / str(clip)
        scene = (path / 'scene.bin').read_bytes()
        with (path / 'frames.csv').open(encoding='utf-8-sig') as stream:
            trace = list(csv.DictReader(stream))
        for frame in range(first, last + 1):
            if trace[frame]['logic_counter'] == trace[frame - 1]['logic_counter']:
                raise ValueError(f'Repeated drop clock at {clip}/{frame}')
            start = frame * SIZE
            if any(scene[start + i] for i in range(0x1658, 0x1928, 48)):
                raise ValueError(f'Unexpected additional recovery slot at {clip}/{frame}')
            item = scene[start + 0x1628:start + 0x1658]
            row = trace[frame]
            chassis, retired = None, False
            for slot in range(start + 0xE68, start + 0x1228, 64):
                current = scene[slot:slot+14]
                previous = scene[slot-SIZE:slot-SIZE+14]
                if current[0] and current[10] == 17 and current[1:3] == bytes((8, 0)):
                    if chassis is not None:
                        raise ValueError(f'Concurrent vehicle destruction at {clip}/{frame}')
                    chassis = current
                if previous[0] and previous[10] == 17 and previous[1] == 8 and not current[0]:
                    retired = True
            yield (clip, frame, row['camera_x'], row['camera_y'],
                   int.from_bytes(chassis[4:7], 'little') if chassis else 0,
                   int.from_bytes(chassis[7:10], 'little') if chassis else 0,
                   trace[frame - 1]['rng'], row['rng'],
                   item[10] if item[0] else 0, item[1], item[2],
                   int.from_bytes(item[4:7], 'little'), int.from_bytes(item[7:10], 'little'),
                   int.from_bytes(item[28:30], 'little', signed=True),
                   item[38], item[14] >> 7, int(bool(chassis and chassis[11] & 128)), int(retired))


def burst_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    for first, car in ((29, 0xEE8), (222, 0xEA8), (461, 0xEA8)):
        for frame in range(first, first + 15):
            start = frame * SIZE
            body = scene[start + car:start + car + 64]
            if body[10] != 17:
                raise ValueError(f'Unexpected vehicle at {frame}')
            for slot in range(0x1928, 0x1D08, 32):
                address = start + slot
                effect = scene[address:address + 32]
                if effect[0] and effect[10:12] == bytes((2, 5)) and not scene[address - SIZE]:
                    yield (frame, frame - first + 1, car, slot,
                           int.from_bytes(body[5:7], 'little'), int.from_bytes(body[8:10], 'little'),
                           int.from_bytes(effect[5:7], 'little'), int.from_bytes(effect[8:10], 'little'))


def clamp_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    for first in (46, 291):
        for frame in range(first, first + 170):
            start = frame * SIZE
            parent = scene[start + 0xE68:start + 0xEA8]
            clamp = scene[start + 0xF28:start + 0xF68]
            if parent[10] != 26 or clamp[10] != 27 or (clamp[0] and clamp[12:14] != bytes((0x68, 0x0E))):
                raise ValueError(f'Unexpected clamp link at {frame}')
            yield (frame, frame - first, int.from_bytes(parent[5:7], 'little'),
                   int.from_bytes(parent[8:10], 'little'), clamp[0], clamp[1], clamp[2],
                   clamp[53], clamp[23] & 127, int.from_bytes(clamp[5:7], 'little'),
                   int.from_bytes(clamp[8:10], 'little'))


def delivery_impact_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    for frame in range(151, 476):
        start = frame * SIZE
        for slot in range(0x1928, 0x1D08, 32):
            offset = start + slot
            effect = scene[offset:offset + 32]
            if effect[0] and effect[10] == 9 and not scene[offset - SIZE]:
                for tick in range(7):
                    sample = scene[offset + tick * SIZE:offset + tick * SIZE + 32]
                    if (not sample[0] or sample[10] != 9 or sample[5:10] != effect[5:10] or
                            sample[23] & 127 != (0 if tick < 4 else 1 if tick < 6 else 2)):
                        raise ValueError(f'Unexpected impact animation at {frame + tick}')
                if scene[offset + 7 * SIZE]:
                    raise ValueError(f'Unexpected impact lifetime at {frame}')
                yield (frame, int.from_bytes(effect[5:7], 'little'), int.from_bytes(effect[8:10], 'little'))


def delivery_input_rows(directory):
    movie = directory / 'source.bk2'
    meta = json.loads((directory / 'metadata.json').read_text())
    if hashlib.sha256(movie.read_bytes()).hexdigest().upper() != meta['movie_sha256']:
        raise ValueError('Wrong input movie for carrier deliveries')
    with zipfile.ZipFile(movie) as archive:
        lines = archive.read('Input Log.txt').decode('utf-8-sig').splitlines()
    buttons = lines[1].split('#P1 ')[1].split('|')
    fire = buttons.index('P1 Y')
    if len(lines) < 477:
        raise ValueError('Missing delivery inputs')
    held = False
    for frame, line in enumerate(lines[2:477], 1):
        current = line.split('|')[2][fire] != '.'
        if current != held:
            yield (frame, int(current))
            held = current


def delivery_launch_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    for frame in range(1, 476):
        start = frame * SIZE
        for slot in range(0x1228, 0x1428, 64):
            offset = start + slot
            if not scene[offset] or scene[offset - SIZE]:
                continue
            def read(address, size=3, signed=False):
                return int.from_bytes(scene[start + address:start + address + size], 'little', signed=signed)
            end = frame + 1
            while end <= 475 and scene[end * SIZE + slot]:
                end += 1
            # X1 advances the player before foreground and chassis pushout.
            x, y = read(0xBAC), read(0xBAF)
            vx, up = read(0xBC2, 2, True), read(0xBC4, 2, True)
            # A leftward step with net rightward displacement is a shell
            # push in this clip. A stopped step retains its current position.
            previous_x = read(0xBAC - SIZE)
            if vx < 0 and x > previous_x:
                x = previous_x + vx
            if scene[start + 0xBAA] == 8 and up < 0:
                y = read(0xBAF - SIZE) - up
            yield (frame, slot, scene[offset + 10], scene[offset + 60], int(bool(scene[start + 0xBB9] & 64)),
                   x, y, end, scene[offset - SIZE + 4], scene[offset - SIZE + 7])


def delivery_shot_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    for row in delivered_combat_rows(directory):
        frame = row[0]
        for slot in range(0x1228, 0x1428, 64):
            start = frame * SIZE + slot
            shot = scene[start:start + 64]
            if not shot[0] or not shot[14] & 0x80:
                continue
            # Keep the contact tick, exclude later impact animation updates.
            if shot[1] == 8 and scene[start - SIZE + 1] == 8:
                continue
            pointer = int.from_bytes(shot[32:34], 'little')
            shapes = {0: [0xBE1D], 3: [0xBE9C, 0xBEA0, 0xBEA4, 0xBEA8]}
            yield (frame, slot, shot[10], shapes[shot[10]].index(pointer),
                   int.from_bytes(shot[4:7], 'little'), int.from_bytes(shot[7:10], 'little'),
                   int.from_bytes(shot[26:28], 'little', signed=True))


def delivered_combat_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    for index, first in enumerate((46, 291)):
        for frame in range(first, len(scene) // SIZE):
            start = frame * SIZE
            data = scene[start:start + SIZE]
            car, shell = data[0xEA8:0xEE8], data[0xEE8:0xF28]
            if frame == first:
                previous = scene[start - SIZE + 0xEA8:start - SIZE + 0xEE8]
                if previous[0] or previous[4:8:3] != car[4:8:3]:
                    raise ValueError(f'Unexpected chassis slot reuse at {frame}')
            clamp = data[0xF28:0xF68]
            if (shell[4], shell[7]) != (64, 240) or (clamp[4], clamp[7]) != (0, 0):
                raise ValueError(f'Linked part fractions changed at {frame}')
            if bool(clamp[0]) != (frame - first < 169):
                raise ValueError(f'Unexpected clamp lifetime at {frame}')
            if car[0] != shell[0] or car[0] and (car[10], shell[10]) != (17, 18):
                raise ValueError(f'Unexpected delivered pair at {frame}')
            if not car[0]:
                if data[0xE76] != index + 1:
                    raise ValueError(f'Missing destruction credit at {frame}')
                yield (frame, frame - first, data[0xE76], 0, *([0] * 12))
                break
            def read(address, size=2):
                return int.from_bytes(data[address:address + size], 'little')
            if read(0xEE0) != (0xC8DF if frame < (178, 427)[index] else 0xC8E9):
                raise ValueError(f'Unexpected vehicle damage bounds at {frame}')
            damage = (scene[start - SIZE + 0xEA8 + 39] & 127) - (car[39] & 127) if car[39] & 128 else 0
            yield (frame, frame - first, data[0xE76], 1, read(0xE6D), read(0xE70), read(0xBAD),
                   damage, car[39] & 127, car[1], car[2], read(0xEAC, 3), read(0xEAF, 3),
                   car[23] & 127, shell[23] & 127, read(0xEF0) - read(0xEB0))
        else:
            raise ValueError('Delivered vehicle still active at end of clip')


def delivery_rows(directory):
    scene = (directory / 'scene.bin').read_bytes()
    for first in (46, 291):
        for frame in range(first, first + 104):
            start = frame * SIZE + 0xE68
            parent, car, shell, clamp = (scene[start + i:start + i + 64] for i in range(0, 256, 64))
            if [slot[10] for slot in (parent, car, shell, clamp)] != [26, 17, 18, 27]:
                raise ValueError(f'Unexpected delivery slots at {frame}')
            yield (frame, frame - first, int.from_bytes(parent[5:7], 'little'),
                   int.from_bytes(parent[8:10], 'little'), car[1], car[53],
                   int.from_bytes(car[4:7], 'little'), int.from_bytes(car[7:10], 'little'),
                   int.from_bytes(car[26:28], 'little', signed=True),
                   int.from_bytes(car[28:30], 'little', signed=True),
                   car[23] & 127, shell[23] & 127, car[54])


def player_hold(captures):
    """Read player state independently from the carrier phase across the save boundary."""
    samples = []
    for clip, first in [(5, 477), (6, 1)]:
        data = (captures / str(clip) / 'scene.bin').read_bytes()
        for frame in range(first, len(data) // SIZE):
            ram = memoryview(data)[frame * SIZE:(frame + 1) * SIZE]
            samples.append((clip, frame, ram[0xB9C], ram[0xBAA], ram[0xE6B],
                            int.from_bytes(ram[0xBAC:0xBAF], 'little'),
                            int.from_bytes(ram[0xBAF:0xBB2], 'little')))
    start = next(i for i, row in enumerate(samples) if row[3] == 0x1E)
    end = next(i for i in range(start + 1, len(samples)) if samples[i][3] != 0x1E)
    ascent = next(i for i in range(start, end) if samples[i][4] == 14)
    if len({row[5:] for row in samples[start:end]}) != 1:
        raise ValueError('Player moved during carrier handoff')
    return dict(begin=samples[start][:3], ascent_end=samples[ascent][:3], release=samples[end][:3],
                position256=samples[start][5:], held_samples=end - start,
                landing_ticks=sum(samples[i][2] != samples[i-1][2] for i in range(ascent + 1, end + 1)))


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument('captures', type=Path)
    cli.add_argument('output', type=Path)
    args = cli.parse_args()
    results = [extract(args.captures / str(i), name) for i, name in enumerate(CLIPS)]
    last = None
    for i in range(len(CLIPS)):
        scene = (args.captures / str(i) / 'scene.bin').read_bytes()
        if last is not None and scene[:SIZE] != last:
            raise ValueError(f'Non-contiguous low WRAM at clip {i}')
        last = scene[-SIZE:]
    args.output.mkdir(parents=True, exist_ok=True)
    (args.output / 'player-hold.json').write_text(json.dumps(player_hold(args.captures), indent=2) + '\n')
    with (args.output / 'jamminger.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'slot', 'playerX', 'playerY', 'phase', 'subphase', 'x', 'y',
                         'horizontal', 'upward', 'image', 'contact', 'cameraX', 'cameraY'))
        writer.writerows(jamminger_rows(args.captures / '3'))
        writer.writerows(jamminger_rows(args.captures / '4', results[3]['source']['frames']))
    with (args.output / 'crusher.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'clock', 'phase', 'drillStep', 'x', 'y', 'horizontal', 'upward',
                         'image', 'headPhase', 'headX', 'headY', 'cameraX', 'cameraY', 'dispatch'))
        writer.writerows(crusher_rows(args.captures / '0'))
    with (args.output / 'passenger.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'clock', 'phase', 'step', 'x256', 'y256', 'up256',
                         'image', 'imageTime', 'floor', 'held'))
        writer.writerows(passenger_rows(args.captures / '6'))
    with (args.output / 'encounter-opening.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'clock', 'phase', 'step', 'x256', 'y256', 'vx256', 'up256',
                         'image', 'imageTime', 'floor', 'hp', 'hit', 'playerX', 'playerY',
                         'playerPhase', 'stunned', 'capture', 'shot1', 'shot1X', 'shot1Y',
                         'shot1Vx', 'shot1Up', 'shot2', 'shot2X', 'shot2Y', 'shot2Vx', 'shot2Up', 'rng'))
        writer.writerows(encounter_opening_rows(args.captures / '6'))
    with (args.output / 'rescue.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'clock', 'phase', 'step', 'x256', 'y256', 'vx256', 'up256',
                         'image', 'imageTime', 'playerX', 'playerY', 'playerPhase', 'allyPhase',
                         'allyStep', 'allyX', 'allyY', 'carrierStep', 'stun', 'shotX', 'shotY'))
        writer.writerows(rescue_rows(args.captures / '6'))
    with (args.output / 'return.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'clock', 'targetX', 'recall', 'boarded', 'clear', 'step', 'timer',
                         'x256', 'y256', 'finished'))
        writer.writerows(return_rows(args.captures / '6'))
    with (args.output / 'encounter-camera.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'start', 'playerX', 'sourceX', 'left', 'effectiveMin', 'effectiveMax',
                         'requestedMin', 'requestedMax', 'recallTicks'))
        writer.writerows(encounter_camera_rows((args.captures / '6' / 'scene.bin').read_bytes()))
    with (args.output / 'handoff-camera.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('clip', 'frame', 'left', 'effectiveMin', 'effectiveMax', 'requestedMin', 'requestedMax'))
        for clip, frames in ((5, range(479, 490)), (6, range(1, 40))):
            scene = (args.captures / str(clip) / 'scene.bin').read_bytes()
            for frame in frames:
                start = frame * SIZE
                writer.writerow((clip, frame, *(int.from_bytes(scene[start+i:start+i+2], 'little')
                                               for i in (0x1E4D, 0x1E56, 0x1E58, 0x1E5E, 0x1E60))))
    with (args.output / 'handoff.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('clip', 'frame', 'clock', 'playerX', 'step', 'timer', 'x', 'y', 'vx', 'left', 'right', 'boss'))
        writer.writerows(handoff_rows(args.captures))
    with (args.output / 'bee-blader.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('clip', 'frame', 'clock', 'playerX', 'damage', 'phase', 'step', 'x', 'y',
                         'upward', 'hp', 'recoil', 'image', 'timer', 'left', 'right', 'rng'))
        writer.writerows(bee_blader_rows(args.captures))
    with (args.output / 'carrier-background.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('clip', 'frame', 'cameraX', 'cameraY', 'carrierX', 'carrierY',
                         'backgroundX', 'backgroundY', 'visible', 'held'))
        writer.writerows(carrier_background_rows(args.captures))
    with (args.output / 'carrier.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('clip', 'frame', 'clock', 'playerX', 'retired', 'phase', 'turn', 'drop', 'x', 'y', 'vx'))
        writer.writerows(carrier_rows(args.captures))
    with (args.output / 'debris.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'phase', 'slot', 'age', 'piece', 'x256', 'y256', 'vx', 'up', 'image', 'remaining',
                         'clock', 'relativeLeft', 'relativeTop', 'draw', 'active'))
        writer.writerows(debris_rows(args.captures / '5'))
    with (args.output / 'road-drops.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('clip', 'frame', 'cameraX', 'cameraY', 'carX', 'carY', 'previousSeed', 'seed',
                         'kind', 'phase', 'motion', 'x', 'y', 'upward', 'remaining', 'draw', 'delivered', 'retired'))
        writer.writerows(road_drop_rows(args.captures))
    with (args.output / 'bursts.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'tick', 'carSlot', 'effectSlot', 'carX', 'carY', 'effectX', 'effectY'))
        writer.writerows(burst_rows(args.captures / '5'))
    with (args.output / 'clamp.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'tick', 'carrierX', 'carrierY', 'alive', 'phase', 'step',
                         'extension', 'image', 'x', 'y'))
        writer.writerows(clamp_rows(args.captures / '5'))
    with (args.output / 'delivery-impacts.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'x', 'y'))
        writer.writerows(delivery_impact_rows(args.captures / '5'))
    with (args.output / 'delivery-camera.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'left', 'top'))
        previous = None
        # The weapon dispatcher sees the camera before this frame's scroll.
        rows = csv.DictReader((args.captures / '5' / 'frames.csv').read_text().splitlines())
        for frame, row in enumerate(rows, 1):
            if frame > 475:
                break
            camera = row['camera_x'], row['camera_y']
            if camera != previous:
                writer.writerow((frame, *camera))
                previous = camera
    with (args.output / 'delivery-input.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'held'))
        writer.writerows(delivery_input_rows(args.captures / '5'))
    with (args.output / 'delivery-launches.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'slot', 'kind', 'pose', 'right', 'anchorX256', 'anchorY256', 'end', 'fracX', 'fracY'))
        writer.writerows(delivery_launch_rows(args.captures / '5'))
    with (args.output / 'delivery-shots.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'slot', 'kind', 'box', 'x256', 'y256', 'vx256'))
        writer.writerows(delivery_shot_rows(args.captures / '5'))
    with (args.output / 'delivered-combat.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'tick', 'credit', 'active', 'carrierX', 'carrierY', 'playerX', 'damage',
                         'hp', 'phase', 'step', 'x256', 'y256', 'wheels', 'shell', 'offset'))
        writer.writerows(delivered_combat_rows(args.captures / '5'))
    with (args.output / 'delivery.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'tick', 'carrierX', 'carrierY', 'phase', 'counter', 'x', 'y',
                         'horizontal', 'upward', 'image', 'shell', 'cooldown'))
        writer.writerows(delivery_rows(args.captures / '5'))
    with (args.output / 'recoil.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('clip', 'hit', 'tick', 'mode', 'step', 'vx256', 'up256'))
        writer.writerows(recoil_rows(args.captures))
    with (args.output / 'road-shots.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('spawn', 'slot', 'frame', 'cameraX', 'cameraY', 'x256', 'y256', 'live'))
        writer.writerows(road_shot_rows(args.captures / '4'))
    with (args.output / 'road-rider.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('frame', 'x256', 'y256', 'vx256', 'up256', 'riding', 'right', 'mode', 'step', 'hp',
                         'immune', 'shot', 'shotX256', 'shotY256'))
        writer.writerows(road_rider_rows(args.captures / '4'))
    with (args.output / 'road.csv').open('w', newline='') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(('clip', 'frame', 'clock', 'playerX', 'riding', 'phase', 'step', 'hp',
                         'x', 'y', 'horizontal', 'upward', 'image', 'cooldown', 'shell', 'offset',
                         'playerY', 'shellDX', 'shellDY'))
        writer.writerows(road_rows(args.captures / '4', 4, 81, results[4]['source']['frames']))
        writer.writerows(road_rows(args.captures / '5', 5, 1, 42))
    for i, result in enumerate(results):
        (args.output / f'{i}.json').write_text(json.dumps(result, separators=(',', ':')) + '\n', encoding='utf8')


if __name__ == '__main__':
    main()
