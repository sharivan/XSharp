"""Audit X1 small records across the continuous Penguin approach and ride."""
import argparse
from collections import Counter
import json
from pathlib import Path

from audit_movie_motion import require
from audit_x1_penguin_capsule import (hologram_scripts, require_scene_coverage,
                                      verify_holograms, verify_window)


SLOTS = range(0x1928, 0x1D08, 32)
EFFECTS = {(2, 5): 'X1SmallExplosionEffect', (9, 0): 'RideArmorDust', (9, 1): 'X1LemonImpact',
           (11, 1): 'X1MovementFlash', (16, 14): 'X1MovementFlash', (16, 45): 'X1CapsuleCrystalEffect',
           (16, 11): 'RideArmorEffect', (44, 12): 'RideArmorEffect', (44, 13): 'RideArmorEffect'}
EXPECTED = {'X1ArmorCapsuleParticleEffect': 2778, 'X1CapsuleCrystalEffect': 9, 'X1DashDust': 1577,
            'X1MovementFlash': 158, 'X1SmallExplosionEffect': 155, 'X1LemonImpact': 21,
            'RideArmorEffect': 70, 'RideArmorDust': 240, 'TombotTakeoffDust': 80, 'TombotLoad': 28}
MOVING = {'X1DashDust', 'TombotTakeoffDust', 'TombotLoad', 'X1ArmorCapsuleParticleEffect'}


def effect_kind(slot):
    # $30 reuses +0B as its display toggle. $31 copies the source
    # priority, distinguishing the stage Tombot from the player here.
    kind, selector = slot[10:12]
    if kind == 0x30:
        return 'TombotLoad'
    if kind == 0x31 and selector == 0:
        return 'TombotTakeoffDust' if slot[17] & 16 else 'X1DashDust'
    if kind == 0x37:
        return 'X1ArmorCapsuleParticleEffect'
    return EFFECTS.get((kind, selector))


def verify_script(slot, actor, label):
    image, ticks, cursor, flags = slot[23] & 127, slot[19], int.from_bytes(slot[20:22], 'little'), slot[15]
    kind = actor['type']
    if kind == 'X1ArmorCapsuleParticleEffect':
        expected = dict(GrowthStage=slot[11], Phase=slot[1] // 2, TargetY=int.from_bytes(slot[12:14], 'little'),
                        image=image)
        require(slot[1] in (2, 4) and actor.get('capsuleParticle') == expected, label + 'beam state differs')
        return
    if kind == 'X1CapsuleCrystalEffect':
        glint = actor.get('crystal')
        require(glint and (0xE738 + 3 * glint['Entry'], glint['Remaining'], glint['image']) == (cursor, ticks, image),
                label + 'crystal script differs')
        return
    if kind in ('X1SmallExplosionEffect', 'X1LemonImpact'):
        # These renderers submit by age. Compare that age with the selected
        # native cell and timer, including the terminal impact's single visit.
        if kind == 'X1SmallExplosionEffect':
            start, durations, images = 0xA85D, (1, 2, 3, 3, 3, 3, 3, 2, 2), (5, 6, 5, 7, 8, 9, 10, 11, 13)
        else:
            start, durations, images = 0xAE57, (4, 2, 2), (0, 1, 2)
        cell, extra = divmod(cursor - start, 3)
        require(extra == 0 and 0 <= cell < len(images) and image == images[cell] and 0 < ticks <= durations[cell],
                label + 'unknown native cell')
        require(actor['actorFrame'] == sum(durations[:cell + 1]) - ticks, label + 'render age differs')
        return
    if kind in ('TombotTakeoffDust', 'TombotLoad'):
        clock = actor.get('tombotEffect')
        require(clock and (clock['Frame'], clock['Remaining'], clock['ScriptAddress'], clock['Flags']) ==
                (image, ticks, cursor, flags), label + 'Tombot script differs')
        if kind == 'TombotLoad':
            require(clock['Parity'] == bool(slot[11]) and clock['image'] == image and
                    clock['Kind'] == {22: 0, 21: 1}.get(image), label + 'fragment image or toggle differs')
        else:
            require(clock['Kind'] == 2 and clock['image'] == (5 if image == 31 else image - 3),
                    label + 'takeoff dust atlas cell differs')
        return
    field = {'RideArmorEffect': 'armorEffect', 'X1MovementFlash': 'movementEffect'}.get(kind, 'smoke')
    clock = actor.get(field)
    require(clock and (clock['Image'], clock['Remaining'], clock['Cursor']) == (image, ticks, cursor),
            label + f'{field} script differs')
    if field != 'smoke':
        require(clock['Flags'] == flags, label + f'{field} flags differ')
    if field == 'armorEffect':
        require(clock['Selector'] == slot[11] and clock['frame'] == image, label + 'armor selector or image differs')
    elif field == 'movementEffect':
        require(clock['WallKick'] == (slot[10] == 16), label + 'wrong movement effect')


def verify_effects(memory, frame, sample, counts):
    prefix = f'Frame {frame}: '
    require(sample['frame'] == frame, prefix + 'wrong actor sample')
    owners = {}
    for actor in sample['actors']:
        if actor['MarkedToRemove'] or not (actor['Alive'] or actor['Spawning']):
            continue
        address = actor['nativeSlot']
        if actor['type'] not in EXPECTED and not 0x1928 <= address < 0x1D08:
            continue
        require(address in SLOTS and address not in owners, prefix + f'invalid or duplicate slot {address}')
        owners[address] = actor
    base = frame * 8192
    require(len(memory) >= base + 8192, prefix + 'incomplete native sample')
    for address in SLOTS:
        slot = memory[base + address:base + address + 32]
        actor = owners.get(address)
        label = prefix + f'${address:04X} '
        if not slot[0] or slot[10] == 0x2A:
            # verify_window checks the non-sprite owner of a $2A record.
            require(actor is None, label + 'unexpected effect')
            continue
        kind = effect_kind(slot)
        require(kind, label + f'unknown effect ${slot[10]:02X}/${slot[11]:02X}')
        require(actor and actor['type'] == kind, label + f'missing {kind}')
        label += kind + ' '
        expected = dict(Alive=bool(slot[1]), Spawning=not slot[1], Visible=bool(slot[14] & 128),
                        direction='RIGHT' if slot[17] & 64 else 'LEFT',
                        x=int.from_bytes(slot[4:7], 'little') / 256, y=int.from_bytes(slot[7:10], 'little') / 256)
        if kind in MOVING:
            expected.update(vx=int.from_bytes(slot[26:28], 'little', signed=True) / 256,
                            vy=-int.from_bytes(slot[28:30], 'little', signed=True) / 256)
        for key, value in expected.items():
            require(actor.get(key) == value, label + f'{key} = {actor.get(key)}, expected {value}')
        verify_script(slot, actor, label)
        counts[kind] += 1


def verify_small_slots(memory, actors):
    """Read WRAM only after the independent engine replay has finished."""
    counts, scene = Counter(), Counter()
    scripts = hologram_scripts()
    require(len(memory) >= 2946 * 8192, 'Incomplete Penguin capsule, approach or ride')
    for frame in range(2946):
        sample = json.loads((actors / f'{frame}.json').read_bytes())
        verify_holograms(memory, frame, sample, scripts, scene)
        verify_window(memory, frame, sample, scene)
        verify_effects(memory, frame, sample, counts)
    require_scene_coverage(scene)
    require(counts == EXPECTED, f'Unexpected small effect coverage {counts}')
    print('Small-pool effects', dict(counts), 'capsule scene', dict(scene))


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('reference', type=Path)
    parser.add_argument('engine', type=Path)
    args = parser.parse_args()
    verify_small_slots((args.reference / 'scene.bin').read_bytes(), args.engine / 'actors')
