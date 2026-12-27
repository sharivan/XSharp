"""Inspect X1 low WRAM without consulting a managed trace.

The reviewed dispatch scheduler (docs/parity/native-code/x1/x1-service-80d2c1.md)
also visits the final, auxiliary and fixed vehicle records outside the six
managed pools. All gates below describe the sampled state. Several selectors
can change *during* a pass, so this cannot count CPU calls or visible pixels.
"""
from movie_scene_actors_x1 import POOLS, word
from verified_movies import require


BANKS = (
    ('final', 0x0C38, 0x0C98, 32),
    ('auxiliary', 0x0C98, 0x0E18, 32),
    ('vehicle', 0x0E18, 0x0E68, 80),
    *POOLS
)
GATE = {'shot': 0x1F13, 'auxiliary': 0x1F13, 'child': 0x1F14,
        'enemy': 0x1F15, 'vehicle': 0x1F15, 'item': 0x1F16,
        'effect': 0x1F17, 'event': 0x1F18}
ENEMIES = {0x16: 'HoverPlatform', 0x17: 'TurnCannon', 0x36: 'Jamminger', 0x3D: 'BoomerKuwangerElevator'}
BUSTERS = {0: 'BusterLemon', 1: 'BusterSemiCharged'}
AMMO = ('BigAmmoRecover', 'SmallAmmoRecover')
EFFECTS = {(0x31, 0): 'X1DashDust', (0x0B, 1): 'DashFlash',
           (0x10, 14): 'WallKickFlash', (9, 0): 'SmallSmoke',
           (2, 5): 'X1SmallExplosionEffect', (9, 1): 'X1LemonImpact'}
SPATIAL = {*ENEMIES.values(), *EFFECTS.values(), *BUSTERS.values(), *AMMO, 'HeartTank', 'DiagonalShot'}


def _position(slot):
    return [int.from_bytes(slot[k:k+3], 'little', signed=True) << 8 for k in (4, 7)]


def _velocity(slot):
    return [word(slot, 26, True) << 8, -word(slot, 28, True) << 8]


def _family(pool, code, parameter):
    # These are dispatcher families, not progenitors. $27 shots and $09/00
    # smoke can also be created by other owners, including Lift Cannon.
    if pool == 'enemy':
        return ENEMIES.get(code)
    if pool == 'shot' and parameter == 0:
        return BUSTERS.get(code)
    if pool == 'auxiliary' and code == 1:
        return 'ChargingEffect'
    if pool == 'item' and code == 1:
        return 'SmallAmmoRecover' if parameter & 127 else 'BigAmmoRecover'
    if pool == 'item' and code == 0x0B:
        return 'HeartTank'
    if pool == 'child' and code == 0x27:
        return 'DiagonalShot'
    if pool == 'effect':
        return EFFECTS.get((code, parameter))
    if pool == 'event':
        if code == 0:
            return 'CameraLock'
        if code == 0x11:
            return 'HighwayLight'
        if 0x15 <= code <= 0x1A:
            return 'ResourceSplitter'
    return None


def _placement_index(pointer):
    # X1PlacementState and $80:DDA7. The 8 KiB capture lacks the high
    # placement table itself. This decodes an address, not its admission bit.
    index, extra = divmod(pointer - 0xFA02, 5)
    return index if not extra and index >= 0 and pointer + 5 <= 0x10000 else None


def _vacant(pool, slot):
    # The status and phase word is checked for allocation. Retired entries
    # can retain a placement pointer, both fractions and even both speeds.
    # Preserve these as storage, with no owner, position or live selector.
    if not any(slot):
        return None
    data = dict(phase=slot[1], selector=slot[10], parameter=slot[11], word0C=word(slot, 12))
    if pool == 'event':
        data.update(word04=word(slot, 4), word06=word(slot, 6), word08=word(slot, 8))
    else:
        data.update(fractions=[slot[4], slot[7]], word1A=word(slot, 26), word1C=word(slot, 28))
    return data


def _actor(memory, address, pool, slot):
    status, phase, action, step = slot[:4]
    row = dict(pool=pool, address=address, occupied=bool(status), status=status, phase=phase,
               family=None, pending=None, restricted=None, sleeping=None, drawBit=None,
               placementIndex=None, parentSlot=None, position=None)
    if not status:
        row['retained'] = _vacant(pool, slot)
        return row

    code, parameter = slot[10:12]
    kind = _family(pool, code, parameter)
    if pool == 'event' and code == 0x1B and parameter == 0 and phase in (0, 1) and slot[12] in (1, 2):
        kind = 'X1ForegroundEdit'
    held = pool in GATE and bool(memory[GATE[pool]])
    # $80:D2C1 never admits the vehicle's controller on a restricted pass,
    # even with bit 7 set. $80:D4C0 can revisit the shot bank via $1F14.
    restricted = held and (pool == 'vehicle' or not status & 128)
    row.update(selector=code, parameter=parameter, family=kind, restricted=restricted,
               pending=phase == 0 if kind else None, sleeping=restricted if kind else None)
    if pool == 'shot':
        row['restrictedRevisit'] = bool(memory[0x1F14])
    if pool == 'vehicle':
        row['drawBit'] = bool(slot[14] & 128)
    if pool == 'final' and code == 0:
        # armor_terrain_probe.pose reads the three post-pass records directly.
        # A matching image and integer origin do not identify a managed owner.
        row.update(position=_position(slot), sheet=slot[22], image=slot[23] & 127,
                   attributes=slot[17], tile=slot[24])
    if not kind:
        return row

    if kind == 'HighwayLight':
        # x1-event-11. Phase zero is ordinary play, phase one the death
        # fade. $82:FD4D..FD83 use scratch words in place of coordinates.
        row.update(pending=False, level=slot[4], left=word(slot, 5), gap=word(slot, 7), wait=slot[9])
        return row
    if kind == 'X1ForegroundEdit':
        # $83:FE75 writes one byte at +$0C. The stale high byte can make
        # a patch number resemble an aligned placement pointer at $FA02.
        row.update(position=[word(slot, k, True) << 16 for k in (5, 8)], mode=parameter, patch=slot[12])
        return row
    if kind == 'ChargingEffect':
        # $81:A209 copies the player pixel words before terrain pushout.
        # Preserve the unused fraction bytes as storage, never as position.
        if phase == 1:
            row.update(position=[word(slot, k, True) << 16 for k in (5, 8)],
                       fractions=[slot[4], slot[7]], drawBit=bool(slot[14] & 128),
                       direction=4 if slot[17] & 64 else 1, stage=slot[22]-0x6E if 0x6F <= slot[22] <= 0x71 else None)
        elif phase != 0:
            row.update(pending=None, sleeping=None)
            return row
    if kind in SPATIAL:
        row.update(position=_position(slot), drawBit=bool(slot[14] & 128))
    # $80:DD8F writes a placement pointer only during camera admission.
    # Mounted guns, projectiles and effects reuse slots without that store.
    # x1-pool-f336-01. A dropped item may still contain an aligned
    # placement pointer left over from a previously admitted collectible.
    if (pool in ('item', 'event', 'enemy') and not (kind == 'TurnCannon' and parameter & 128)
            and not (kind in AMMO and not parameter & 128)):
        pointer = word(slot, 12)
        row.update(placementPointer=pointer, placementIndex=_placement_index(pointer))

    if pool == 'event':
        # x1-event-00 and x1-event-15. Activated locks replace the marker
        # coordinates. Splitters keep both integers and use +2 as a latch.
        if kind == 'CameraLock' and phase:
            row.update(regionPointer=word(slot, 4), bandHigh=word(slot, 6), bandLow=word(slot, 8))
        else:
            row['position'] = [word(slot, k, True) << 16 for k in (5, 8)]
        if kind == 'ResourceSplitter':
            row.update(axis='x' if code < 0x18 else 'y',
                       property=('objectTile', 'backgroundTile', 'palette')[(code - 0x15) % 3],
                       values=[parameter & 15, parameter >> 4], side=action if phase == 2 else None)
        return row

    # The platform, projectile and heart admissions retain motion before
    # initialization. See run_x1_validated_replay and x1-actor-16/17.
    if kind in ('HoverPlatform', 'DiagonalShot', 'HeartTank', *AMMO):
        row['velocity'] = _velocity(slot)
    if not phase:
        return row
    if kind == 'Jamminger':
        # x1-actor-36, $83:DD67..DF7E. Slowdown reads the axis bytes in
        # reverse order. The contact latch belongs to the following update.
        row.update(subphase=action, velocity=_velocity(slot), health=(slot[39] & 127) << 16,
                   direction=4 if slot[17] & 64 else 1,
                   counter=slot[52], pendingContact=bool(slot[53]), homeX=word(slot, 55))
        if phase == 4:
            row.update(quadrant=slot[54], slowdownHorizontal=slot[31], slowdownUpward=slot[30])
    elif kind in BUSTERS.values():
        # x1-pool-f6a5-00/01. The +3C offset is already in bytes.
        row.update(velocity=_velocity(slot), direction=4 if slot[17] & 64 else 1,
                   hitboxPointer=word(slot, 0x20), previousPixels=[word(slot, k, True) for k in (0x22, 0x24)],
                   scanExclusion=slot[48], contactWords=[word(slot, k, True) for k in (0x33, 0x35)],
                   gunPose=slot[60])
        if code == 1:
            row.update(action=action, step=step)
    elif kind in AMMO:
        row.update(action=action, step=step, placed=bool(parameter & 128), timer=slot[38], contact=slot[43])
        if action == 6:
            row['remainingPoints'] = slot[39]
        elif action == 4:
            row['blinkCounter'] = slot[39]
    elif kind == 'X1LemonImpact':
        # $84:A53F writes this just before releasing the shot. The old
        # address cannot prove the identity of any current occupant.
        row['sourceShot'] = word(slot, 26)
    elif kind == 'BoomerKuwangerElevator':
        # $87:ADFE -> $82:806E. The gate performs unsigned 16-bit arithmetic.
        # A sleeping elevator keeps its contact scratch and draw history.
        dx = (word(slot, 5) - word(memory, 0x1E4D) + 64) & 65535
        dy = (word(slot, 8) - word(memory, 0x1E50) + 64) & 65535
        row.update(action=action, step=step, velocity=_velocity(slot), contact=slot[44],
                   sleeping=restricted or dx >= 384 or dy >= 352, outsideGate=dx >= 384 or dy >= 352)
        if action == 2:
            row.update(delay=slot[51], motorDelay=slot[52], motorInterval=slot[53])
    elif kind == 'HoverPlatform':
        row.update(rider=slot[44], contact=slot[43], mount=slot[53], pause=slot[54])
        if slot[53] == 1:
            row['childPointer'] = word(slot, 51)
        if phase == 4:
            row['wait'] = slot[57]
    elif kind == 'TurnCannon':
        row.update(action=action, direction=4 if slot[17] & 64 else 1)
        if parameter & 128:
            row['parentPointer'] = word(slot, 51)
        if phase in (4, 6):
            row['health'] = (slot[39] & 127) << 16
        if phase == 4:
            row['rotationCountdown'] = slot[57]
    elif kind == 'DiagonalShot':
        row['remaining'] = slot[56]
    elif kind == 'HeartTank':
        # x1-life-cycle, $81:EAC6..EB82. +27 here never means enemy HP.
        row.update(action=action, step=step, mask=parameter)
        if action == 6 and step == 2:
            row['wait'] = slot[39]
        if action == 6 and step == 4:
            row.update(interval=slot[38], grants=slot[39])
    elif kind == 'X1DashDust':
        row['verticalVelocity'] = _velocity(slot)[1]
    if (kind in EFFECTS.values() or kind in BUSTERS.values()
            or kind in ('HeartTank', 'TurnCannon', 'Jamminger', 'ChargingEffect', *AMMO)):
        row.update(image=slot[23] & 127, imageTimer=slot[19], animationCursor=word(slot, 20),
                   animationTable=slot[22], animationFlags=slot[15])
    return row


def _player(data):
    # $81:8160 dispatches +1, not the actor allocation byte at +0.
    slot = data[0xBA8:0xC38]
    row = dict(address=0xBA8, phase=slot[1])
    if slot[1] == 2:
        row.update(action=slot[2], step=slot[3], position=_position(slot), velocity=_velocity(slot),
                   health=(slot[39] & 127) << 16, direction=4 if slot[17] & 64 else 1,
                   image=slot[23] & 127, imageTimer=slot[19], contact=slot[43] | slot[44],
                   precedingContact=slot[94], actionClock=slot[78], walkResume=slot[79])
        # Iceless wall-source ($81:9687, $81:871B, $81:8745, $81:87FC).
        # The kick request keeps the old clock. Preparation includes zero.
        if slot[2] == 0x10:
            if slot[3] == 0:
                row['kickAge'] = 1
            elif slot[3] == 2 and slot[78] <= 3:
                row['kickAge'] = 5 - slot[78]
            elif slot[3] == 4 and 1 <= slot[78] <= 8:
                row['kickAge'] = 14 - slot[78]
        if slot[2] == 0x18:
            row['savedAction'] = slot[0x6A]
    return row


def _controllers(data):
    # x1-camera-scroll and x1-event-00. Maxima are top-left limits.
    def bounds(*offsets):
        left, right, top, bottom = (word(data, a) for a in offsets)
        return [left << 16, top << 16, (right + 256) << 16, (bottom + 224) << 16]

    return dict(dispatchHolds=list(data[0x1F13:0x1F19]), serviceHold=data[0x1F19],
                heartPhase=data[0x1F3B], healthCapacity=data[0x1F9A] << 16,
                collectedHearts=data[0x1F9C], resources=list(data[0x1F08:0x1F0B]),
                cameraPhase=data[0x1E49], cameraStep=word(data, 0x1E52),
                camera=[word(data, a) << 16 for a in (0x1E4D, 0x1E50)],
                bounds=bounds(0x1E56, 0x1E58, 0x1E5A, 0x1E5C),
                requestedBounds=bounds(0x1E5E, 0x1E60, 0x1E68, 0x1E6E))


def snapshot(data):
    """All scheduler records, including vacant storage. Coordinates use signed 16.16."""
    require(isinstance(data, (bytes, bytearray, memoryview)) and len(data) == 8192,
            'Expected one complete X1 low WRAM frame')
    slots = {a: _actor(data, a, pool, data[a:a+size])
             for pool, begin, end, size in BANKS for a in range(begin, end, size)}
    for slot in slots.values():
        # x1-actor-16/17, $87:98F3..992A. A stale +33 is insufficient.
        if 'parentPointer' in slot:
            owner = slots.get(slot['parentPointer'])
            if owner and owner.get('childPointer') == slot['address']:
                slot['parentSlot'] = owner['address']
    return dict(slots=slots, player=_player(data), controllers=_controllers(data))
