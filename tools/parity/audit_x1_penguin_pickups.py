"""Check X1 capsule overlay visits and the stage pickup bank after a joined replay."""
import argparse
from collections import Counter
import json
from pathlib import Path

from audit_movie_motion import require


STAGE = range(0x1628, 0x1928, 48)
PICKUPS = {(0, 0): 'X1StageSlotMarker', (2, 0): 'BigHealthRecover',
           (11, 1): 'HeartTank', (1, 128): 'BigAmmoRecover'}


def word(slot, offset):
    return int.from_bytes(slot[offset:offset + 2], 'little')


def position(slot):
    return {axis: int.from_bytes(slot[start:start + 3], 'little') / 256
            for axis, start in (('x', 4), ('y', 7))}


def check_fields(actor, expected, label):
    for key, value in expected.items():
        require(actor.get(key) == value, label + f'{key} = {actor.get(key)}, expected {value}')


def overlay_scripts():
    source = Path(__file__).resolve().parents[2] / 'docs/parity/x1-capsule-overlay-source.json'
    return json.loads(source.read_bytes())['scripts']


def verify_overlays(memory, frame, sample, scripts, counts):
    base = frame * 8192
    prefix = f'Frame {frame}: '
    require(sample['frame'] == frame and len(memory) >= base + 8192, prefix + 'missing overlay sample')
    slots = {p for p in range(0x0E68, 0x1228, 64) if memory[base + p] and memory[base + p + 10] == 0x4E}
    for actor in sample['actors']:
        if actor['type'] != 'X1ArmorCapsuleOverlayEffect' or actor['MarkedToRemove']:
            continue
        address = actor['nativeSlot']
        label = prefix + f'overlay ${address:04X} '
        require(address in slots, label + 'unexpected owner')
        slots.remove(address)
        slot = memory[base + address:base + address + 64]
        check_fields(actor, dict(**position(slot), Alive=True, Spawning=False, Visible=bool(slot[14] & 128),
                                 direction='RIGHT' if slot[17] & 64 else 'LEFT'), label)
        state = actor.get('capsuleOverlay')
        outbound = bool(slot[3])
        phase = {(2, 0): 1, (2, 1): 2, (4, 1): 3}.get(tuple(slot[1:3]))
        require(phase and slot[3] in (0, 1) and state, label + 'unrecognized dispatch state')
        check_fields(state, dict(Reward=slot[11], Outbound=outbound, Phase=phase), label)
        counts['outgoing' if outbound else 'incoming'] += 1
        if phase == 1:
            check_fields(state, dict(Entry=-1, Remaining=0), label)
            continue
        entries = scripts[slot[3]]['entries']
        entry = state['Entry']
        require(0 <= entry < len(entries), label + 'invalid entry')
        cell = entries[entry]
        image = cell['image']
        require((int(cell['address'], 16) & 65535, cell['flags'], image) == (word(slot, 20), slot[15], slot[23]),
                label + 'cursor or cell differs')
        atlas = {0: 28, 9: 29, 10: 30}.get(image) if outbound else image - 2 if image >= 11 else image
        check_fields(state, dict(Remaining=slot[19], image=atlas), label)
    require(not slots, prefix + f'missing overlay owners {slots}')


def verify_pickup_script(actor, slot, label):
    kind = actor['type']
    if kind == 'BigHealthRecover':
        # This drop is collected before it lands, still on the flight cell.
        require((word(slot, 20), slot[19], slot[23]) == (0xAC9A, 8, 0x82), label + 'unexpected health cell')
        expected = 0
    else:
        if kind == 'HeartTank':
            start, duration, images = 0xBEB6, 11, (0, 1, 2, 3)
        else:
            start, duration, images = 0xA819, 2, (1, 2, 3, 2)
        cell, offset = divmod(word(slot, 20) - start, 3)
        require(0 <= cell < 4 and not offset and images[cell] == (slot[23] & 127) and 0 < slot[19] <= duration,
                label + 'unrecognized script cell')
        expected = (cell + 1) * duration - slot[19]
    check_fields(actor, dict(frame=expected), label)


def verify_stage(memory, frame, sample, counts):
    base = frame * 8192
    prefix = f'Frame {frame}: '
    require(sample['frame'] == frame and len(memory) >= base + 8192, prefix + 'missing stage sample')
    owners = {}
    for actor in sample['stageSlots']:
        address = actor['nativeSlot']
        require(address in STAGE and address not in owners, prefix + f'invalid stage slot ${address:04X}')
        owners[address] = actor
    for address in STAGE:
        label = prefix + f'stage ${address:04X} '
        slot = memory[base + address:base + address + 48]
        actor = owners.get(address)
        require(bool(actor) == bool(slot[0]), label + 'occupancy differs')
        if not actor:
            continue
        kind = PICKUPS.get(tuple(slot[10:12]))
        require(kind, label + 'unexpected record')
        marker = kind == 'X1StageSlotMarker'
        # $80:F34E is RTS. Its reserved marker never advances +01, even
        # after the common slot dispatcher has started visiting it.
        running = bool(memory[base - 8192 + address]) if marker and frame else bool(slot[1])
        check_fields(actor, dict(**position(slot), type=kind, Alive=running, Spawning=not running), label)
        counts[kind] += 1
        if not running:
            continue
        if marker:
            check_fields(actor, dict(link=word(slot, 12)), label)
            continue
        check_fields(actor, dict(vx=int.from_bytes(slot[26:28], 'little', signed=True) / 256,
                                 vy=-int.from_bytes(slot[28:30], 'little', signed=True) / 256,
                                 submitted=bool(slot[14] & 128), collected=slot[2] == 6), label)
        verify_pickup_script(actor, slot, label)


def verify_pickups(memory, actors):
    counts = Counter()
    scripts = overlay_scripts()
    require(len(memory) >= 2946 * 8192, 'Expected the joined Penguin capsule, approach and ride')
    for frame in range(2946):
        sample = json.loads((actors / f'{frame}.json').read_bytes())
        verify_overlays(memory, frame, sample, scripts, counts)
        verify_stage(memory, frame, sample, counts)
    require(counts == dict(incoming=69, outgoing=14, X1StageSlotMarker=1255,
                           BigHealthRecover=4, HeartTank=105, BigAmmoRecover=110),
            f'Unexpected overlay or stage coverage {counts}')
    print('Capsule overlay and stage pickups', dict(counts))


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    args = parser.parse_args()
    verify_pickups((args.reference / 'scene.bin').read_bytes(), args.engine / 'actors')
