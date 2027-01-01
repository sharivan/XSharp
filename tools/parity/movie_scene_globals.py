"""Partial, offline comparison of live movie globals against a checked low-WRAM row."""
from math import gcd

from movie_scene_controller_x3 import capsule_timer
from verified_movies import require
from x1_password_screen import intro_password


FIELDS = ('logicCounter', 'taskCounter', 'brightness', 'readyRemaining', 'invincibilityTimer',
          'chargePhase', 'chargeClock', 'chargePaletteTimer', 'x2BaseCharging', 'resourceKey', 'x1ResourceRequest',
          'healthCapacity', 'lives', 'heartTankCount',
          'armorMask', 'chipMask', 'rideArmorMask', 'subTanks', 'weaponMask', 'weaponEnergy', 'selectedWeaponOffset',
          'x1PreviousScroll', 'x1ChargePaletteLevel', 'x1ChargePaletteIndex', 'x1ChargeCue',
          'x1Facing', 'x1WallSide', 'x1BusterShooting', 'x1BusterTimer', 'x1ChargedBusterActive')

X2_BACKGROUND_FIELDS = ('x2BackgroundMode', 'x2BackgroundScroll', 'x2BackgroundOffset')

# Per-game addresses from the life-cycle and pause-open reviews, BizHawkStart,
# BizHawkImport and the StageOpening tests. The weapon address is the flag
# byte of the first Maverick weapon. Native slot zero is the buster.
#       logic   intensity lives   equipment reserves  weapons  player  READY   first script
_LAYOUT = {
    'x1': (0xB9C, 0xB3, 0x1F80, 0x1F99, 0x1F83, 0x1F88, 0xBA8, 0x1CE8, 0xAF76),
    'x2': (0x9CC, 0xB4, 0x1FB3, 0x1FD0, 0x1FB6, 0x1FBB, 0x9D8, 0x1CF8, 0xC7D1),
    'x3': (0x9CC, 0xB4, 0x1FB4, 0x1FD1, 0x1FB7, 0x1FBC, 0x9D8, 0x1CF8, 0xAAC4),
}


# The shoulder selectors extend past the eight weapon-energy measurements.
# X2 $08:BECC includes Giga Crush and Item Tracer. X3 $04:AFF0 includes Hyper Charge.
_LAST_SELECTION = {'x1': 16, 'x2': 20, 'x3': 18}


def _integer(value, lo=0, hi=255):
    return type(value) is int and lo <= value <= hi


def _charge(game, player):
    state = player['state']['player']
    selected = state.get('x1Charge' if game == 'x1' else 'charge') or {}
    return (selected.get('phase'), selected.get('countdown' if game == 'x1' else 'counter'),
            selected.get('paletteTimer'))


def validate(other, player, frame):
    """Old traces legitimately lack the entire globals section, never synthesize it."""
    message = f'Invalid diagnostic globals at frame {frame}'
    timing = other['timing']
    require(('ready' not in timing or type(timing['ready']) is int) and
            ('paused' not in timing or type(timing['paused']) is bool), message)
    if player and 'timers' in player:
        timers = player['timers']
        require(isinstance(timers, dict) and ('invincibility' not in timers or
                type(timers['invincibility']) is int), message)
    if 'globals' not in other:
        return
    values = other['globals']
    game = other['level']['game'].lower()
    require(isinstance(values, dict) and {'logicCounter', 'taskCounter', 'inventory'} <= values.keys() and
            all(values[k] is None or _integer(values[k]) for k in ('logicCounter', 'taskCounter')) and
            (game in ('x1', 'x3') or values['taskCounter'] is None or
             (game == 'x2' and type(values.get('x2DisplayPost')) is bool)) and
            _integer(values.get('brightness'), 0, 15) and
            type(values.get('healthCapacity')) is int and type(values.get('chargeMapped')) is bool, message)
    resource = values.get('resourceKey')
    require(resource is None or (game == 'x1' and isinstance(resource, list) and len(resource) == 3 and
                                 all(type(n) is int for n in resource)), message)
    direct = values.get('x2DirectBackground')
    if direct is not None:
        require(game == 'x2' and isinstance(direct, dict) and direct.get('mode') == 'Half' and
                _background_vectors(direct), 'Invalid X2 background observation')
    post = values.get('x2DisplayPost')
    require(post is None or (game == 'x2' and type(post) is bool), message)
    x2_request = values.get('x2ResourceRequest')
    require(x2_request is None or (game == 'x2' and isinstance(x2_request, list) and len(x2_request) == 3 and
                                   all(_integer(n) for n in x2_request)), message)
    x3_request = values.get('x3ResourceRequest')
    require(x3_request is None or (game == 'x3' and isinstance(x3_request, list) and len(x3_request) == 3 and
                                   all(_integer(n) for n in x3_request)), message)
    if values['chargeMapped']:
        require(player and all(_integer(n) for n in _charge(game, player)), message)
        if game == 'x1':
            charge = player['state']['player']['x1Charge']
            require(all(k not in charge or _integer(charge[k]) for k in ('paletteLevel', 'paletteIndex')) and
                    ('soundActive' not in charge or type(charge['soundActive']) is bool), message)
    base = values.get('x2BaseCharge')
    if base is not None:
        require(game == 'x2' and player and not values['chargeMapped'] and isinstance(base, dict) and
                type(base.get('active')) is bool and _integer(base.get('elapsed'), 0, 0x7FFFFFFF), message)
    inv = values['inventory']
    if inv is None:
        return
    require(isinstance(inv, dict) and {'selectedWeaponOffset', 'weaponEnergy', 'chipMask', 'rideArmorMask'} <= inv.keys()
            and type(inv.get('lives')) is int and type(inv.get('heartTankCount')) is int and inv['heartTankCount'] >= 0
            and _integer(inv.get('armorMask'), 0, 15) and _integer(inv.get('weaponMask')) and
            all(_integer(inv[k], 0, 15) if game == 'x3' else inv[k] is None for k in ('chipMask', 'rideArmorMask'))
            and isinstance(inv.get('subTanks'), list) and len(inv['subTanks']) == 4 and
            all(_integer(n, -1, 31) for n in inv['subTanks']), message)
    offset = inv['selectedWeaponOffset']
    require(offset is None or (_integer(offset, 0, _LAST_SELECTION[game]) and offset % 2 == 0), message)
    energy = inv['weaponEnergy']
    if game == 'x1' and energy is None:  # Older traces predate the reviewed X1 word layout.
        return
    require(isinstance(energy, list) and len(energy) == 8 and all(
        item is None or (inv['weaponMask'] & (1 << i) and isinstance(item, list) and len(item) == 2 and
                         all(type(v) is int and v >= 0 for v in item) and item[1] > 0)
        for i, item in enumerate(energy)), message)


def _ready_remaining(game, data, slot, first_script):
    """Read a live allocated READY slot. Ignore preallocation and stale bytes after release."""
    if game == 'x1':
        if data[0xD3:0xD5] != bytes((2, 1)) or data[0xBA9] != 0:
            return None
    elif game == 'x2':
        if data[0xD0:0xD4] != bytes((2, 4, 2, 1)) or data[0x9D9] or not 1 <= data[0x1FAD] <= 8 or data[0x1FB2]:
            return None
    elif data[0xD1:0xD4] != bytes((4, 2, 1)) or data[0x9D9] or data[0x1FAE] != 5 or data[0x1FB5]:
        return None
    if not data[slot] or data[slot+10] != 10:
        return None
    if data[slot+1] == 0:
        return 164
    if data[slot+1] != 1 or data[slot+0x16] != 0x19:
        return None
    # StageReadySequence uses 25 three-byte instructions and one terminal revisit.
    step, extra = divmod(int.from_bytes(data[slot+0x14:slot+0x16], 'little') - first_script, 3)
    ticks = data[slot+0x13]
    durations = (2,) * 12 + (10,) + (8,) * 12
    if extra or not 0 <= step <= len(durations):
        return None
    if step == len(durations):
        return 1 if ticks == 8 else None
    delay = data[slot+12] if step == 0 else 0
    if not 1 <= ticks <= durations[step] or delay > 32 or (delay and ticks != 2):
        return None
    return 1 + delay + ticks + sum(durations[step+1:])


def _fraction(value, units):
    common = gcd(value, units)
    return [value // common, units // common]


def _x1_camera(data, camera):
    """X1 scroll work area $1E48. The two limit pairs can move independently."""
    if not camera or data[0x1E49] != 2 or intro_password(data):
        return {}
    state = camera.get('state')
    if (not isinstance(state, dict) or state.get('size') != [256 << 16, 224 << 16] or
            'focus' not in state or state['focus'] is not None):
        return {}
    # A standard forward door takes over the two scroll edges while
    # ordinary tracking is suspended. Never assume this for a free camera.
    door = state.get('x1DoorScroll', False)
    require(type(door) is bool, 'Invalid X1 door scroll flag')
    if state.get('unconstrained') is not door:
        return {}
    if door and ('target' not in camera or camera['target'] is not None):
        return {}

    def word(address):
        return int.from_bytes(data[address:address+2], 'little')

    def limits(key, addresses, actual):
        left, right, top, bottom = map(word, addresses)
        if actual is not None and left <= right and top <= bottom:
            result[key] = ([left << 16, top << 16, (right + 256) << 16, (bottom + 224) << 16], actual)

    result = {}
    previous = state.get('previousScroll')
    if previous is not None:
        require(isinstance(previous, list) and len(previous) == 2 and all(type(v) is int for v in previous),
                'Invalid X1 previous camera scroll')
        result['x1PreviousScroll'] = ([word(0x1E6A) << 16, word(0x1E6C) << 16], previous)

    # An actor can hold a single requested X while it publishes two
    # intermediate edges in CameraConstraintsBox. The player's follow
    # state supplies the vertical edges and any active horizontal release.
    published = camera.get('bounds')
    requested = camera.get('requestedBounds')
    if requested is None:
        requested = published
    limits('requestedBounds', (0x1E5E, 0x1E60, 0x1E68, 0x1E6E), requested)
    follow = camera.get('transition')
    if not isinstance(follow, dict) or not {'left', 'right', 'top', 'bottom'} <= follow.keys():
        return result
    left, right, top, bottom = (follow[k] for k in ('left', 'right', 'top', 'bottom'))
    require(all(v is None or type(v) is int for v in (left, right, top, bottom)),
            'Invalid X1 camera follow limits')
    if top is None or bottom is None:
        return result
    if left is None and right is None and published is not None:
        left, right = published[0], published[2]
    elif left is not None and right is not None:
        # Only the horizontal pair is in origin coordinates.
        right += 256 << 16
    else:
        return result
    limits('bounds', (0x1E56, 0x1E58, 0x1E5A, 0x1E5C), [left, top, right, bottom])
    return result


def _x1_player(data, slot, player, mapped):
    state = player['state']
    controller = state['player']
    require(('direction' not in state or _integer(state['direction'], 0, 15)) and
            all(k not in controller or type(controller[k]) is bool for k in ('shooting', 'chargedBusterActive')),
            'Invalid X1 facing or firing state')
    x1 = controller.get('x1')
    require(x1 is None or isinstance(x1, dict), 'Invalid X1 controller details')
    timer = (x1 or {}).get('busterTimer')
    require(timer is None or (_integer(timer, 0, 16) and controller.get('shooting') is True),
            'Invalid X1 firing timer')
    result = {}
    # $81:890D enters $14/02 immediately. $81:9709 requests $20/00
    # before $81:89A0 initializes $20/01. Both dash rows select the
    # buster set via +$6F. +$11 contains the applied flip, +$69 a request.
    action, phase = data[slot+2], data[slot+3]
    # $18/02 covers several holds. Only the heart acquisition freezes
    # this controller with all six locks set and the old action in +$6A.
    heart = ((action, phase) == (0x18, 2) and data[0x1F13:0x1F19] == bytes([1]) * 6 and
             data[slot+0x6A] in (0, 2, 4, 6, 8))
    recoil = action == 0x0E and phase in (0, 2)
    reviewed = heart or recoil or action in (0, 2, 4, 6, 8) or (action, phase) in (
        (0x0A, 2), (0x10, 0), (0x10, 2), (0x10, 4), (0x12, 0), (0x12, 2),
        (0x14, 2), (0x20, 0), (0x20, 1), (0x26, 0), (0x26, 1), (0x2A, 1))
    direction = state.get('direction')
    if recoil:
        # The initial hit retains the submitted flip. Controller direction
        # already points toward the attacker on that sample.
        direction = (controller.get('x1') or {}).get('recoilFacing')
        require(direction is None or _integer(direction, 0, 15), 'Invalid X1 recoil direction')
    elif controller.get('wall') is not None:
        # X1 USA $81:8887 applies the slide cell flip to the saved wall
        # side. The kick request retains that side in +$4F. +$4E then
        # becomes a countdown, so never use it after the slide.
        wall = controller.get('x1') or {}
        direction = wall.get('wallFacing')
        side = wall.get('wallSide')
        require(all(v is None or _integer(v, 0, 15) for v in (direction, side)), 'Invalid X1 wall direction')
        offset = {(0x12, 2): 0x4E, (0x10, 0): 0x4F}.get((action, phase))
        if offset is not None and side is not None:
            result['x1WallSide'] = (4 if data[slot+offset] & 64 else 1, side)
    if reviewed and direction is not None:
        result['x1Facing'] = (4 if data[slot+0x11] & 64 else 1, direction)
    if mapped and data[slot+0x33] == 0:
        # $81:9536 and $81:9560 switch back to row +$22 on underflow.
        # +$6F selects the controller set even on climbs that use a fixed
        # image. Charge freeze reads a separate ownership count at +$7D.
        selector = data[slot+0x6F]
        if reviewed and selector in (0, 0x22) and 'shooting' in controller:
            result['x1BusterShooting'] = (selector == 0, controller['shooting'])
            # +$50 belongs to the firing controller. Other scripts can
            # leave zero, $FF, or a suspended value in the same byte.
            if selector == 0 and timer is not None:
                result['x1BusterTimer'] = (data[slot+0x50], timer)
        if 'chargedBusterActive' in controller:
            result['x1ChargedBusterActive'] = (data[slot+0x7D] != 0, controller['chargedBusterActive'])
    return result


def _background_vectors(info):
    return all(isinstance(info.get(key), list) and len(info[key]) == 2 and
               all(_integer(value, -2**31, 2**31-1) for value in info[key]) for key in ('scroll', 'offset'))


def _x2_previous_scroll(data, camera):
    """X2 $00:E5F7 and $00:E603 publish the checkpoint before ordinary follow starts."""
    setup = data[0x1E59] == 0 and data[0xD0:0xD3] == bytes((2, 4, 2)) and data[0xD3] <= 1
    if not camera or not (setup or data[0x1E59] == 2):
        return {}
    state = camera.get('state')
    if not isinstance(state, dict) or state.get('size') != [256 << 16, 224 << 16]:
        return {}
    previous = state.get('previousScroll')
    if previous is None:
        return {}
    require(isinstance(previous, list) and len(previous) == 2 and all(type(v) is int for v in previous),
            'Invalid X2 previous camera scroll')
    native = [int.from_bytes(data[i:i+2], 'little') << 16 for i in (0x1E7A, 0x1E7C)]
    return {'x2PreviousScroll': (native, previous)}


def _x2_background(data, row):
    """$00:DEDC. Compare only a selected follower or the direct checkpoint projection."""
    # Stage select reuses the camera direct page, including $1E99.
    if (data[0xD0:0xD2] != bytes((2, 4)) or data[0xD2] not in (2, 4) or
            data[0x1FAD] != row['other'].get('level', {}).get('stage')):
        return {}
    mode = {2: 'Half', 6: 'Rise', 12: 'Hold'}.get(data[0x1E99])
    if not mode:
        return {}

    selected = []
    for actor in row.get('entities', {}).values():
        if actor.get('type') != 'XSharp.Engine.Entities.Logical.BackgroundFollow':
            continue
        info = actor.get('nativeActor')
        if info is None or (isinstance(info, dict) and 'selected' not in info):
            continue  # Older traces cannot prove which source owned the layer.
        message = 'Invalid X2 background observation'
        require(isinstance(info, dict) and type(info['selected']) is bool, message)
        state = actor.get('state', {})
        if (not info['selected'] or state.get('alive') is not True or state.get('removing') or
                state.get('spawning') or info.get('enabled') is not True):
            continue
        require(type(info.get('rising')) is bool and isinstance(info.get('mode'), str) and
                _background_vectors(info), message)
        selected.append(info)
    direct = row['other'].get('globals', {}).get('x2DirectBackground')
    if direct is not None:
        selected.append(dict(direct, rising=False))
    if len(selected) != 1:
        return {}

    def raw(*addresses):
        return [int.from_bytes(data[i:i+2], 'little', signed=True) << 16 for i in addresses]

    info = selected[0]
    observed = {'x2BackgroundMode': (mode, 'Rise' if info['rising'] else info['mode']),
                'x2BackgroundScroll': (raw(0x1E9D, 0x1EA0), info['scroll'])}
    # $00:E07B and $00:E085 consume signed offsets on the tracking path.
    if mode == 'Half' and data[0x1EAA] == 0:
        observed['x2BackgroundOffset'] = raw(0x1EA2, 0x1EA4), info['offset']
    return observed


def measurements(game, data, row):
    logic, intensity, lives, equipment, tanks, flags, slot, ready, cursor = _LAYOUT[game]
    other, player = row['other'], row['player']
    values = other.get('globals', {})
    observed = _x1_camera(data, row.get('camera')) if game == 'x1' else {}
    if game == 'x2':
        observed.update(_x2_previous_scroll(data, row.get('camera')))
        observed.update(_x2_background(data, row))
    remaining = _ready_remaining(game, data, ready, cursor)
    if remaining is not None:
        observed['readyRemaining'] = (remaining, other['timing'].get('ready'))
    live = data[slot+1] == 2 and player and player['state']['alive']
    if live:
        if game == 'x1':
            observed.update(_x1_player(data, slot, player, values.get('chargeMapped')))
        # X1 recoil, X2 intro-door and X3 player-state probes identify +$6B.
        # MakeInvincible(0) has no finite native countdown counterpart.
        timer = player.get('timers', {}).get('invincibility')
        active = player['state'].get('invincible')
        if timer is not None and ((active is False and timer == 0) or (active is True and timer > 0)):
            observed['invincibilityTimer'] = (data[slot+0x6B], timer)
        elif game == 'x3' and active is True:
            remaining = capsule_timer(data, player)
            if remaining is not None:
                observed['invincibilityTimer'] = (data[slot+0x6B], remaining)
        base_x2 = (game == 'x2' and not data[equipment] & 2 and
                   data[slot+0x33] == 0 and data[slot+0x58] in (0, 2, 4, 6))
        if values.get('chargeMapped'):
            phase, clock, palette = _charge(game, player)
            observed['chargePhase'] = (data[slot+0x58], phase)
            observed['chargeClock'] = (data[slot+0x57], clock)
            observed['chargePaletteTimer'] = (data[slot+0x5A], palette)
            if game == 'x1':
                charge = player['state']['player']['x1Charge']
                if 'paletteLevel' in charge:
                    observed['x1ChargePaletteLevel'] = (data[slot+0x5B], charge['paletteLevel'])
                if 'paletteIndex' in charge:
                    observed['x1ChargePaletteIndex'] = (data[slot+0x82], charge['paletteIndex'])
                if 'soundActive' in charge:
                    observed['x1ChargeCue'] = (bool(data[slot+0x87] & 64), charge['soundActive'])
            inventory = values.get('inventory')
            if base_x2 and inventory and not inventory['armorMask'] & 2 and inventory['selectedWeaponOffset'] == 0:
                # Keep the base-buster diagnostic across the move to a
                # native charge clock, including idle and wrapped counters.
                observed['x2BaseCharging'] = (data[slot+0x58] != 0, phase != 0)
        elif base_x2 and values.get('x2BaseCharge') is not None:
            base = values['x2BaseCharge']
            active = data[slot+0x58] != 0
            observed['x2BaseCharging'] = (active, base['active'])
            # +$57 retains the old byte after release. RestoreMovieCharge
            # likewise consumes it only in active unequipped buster phases.
            if active and base['active']:
                observed['chargeClock'] = (data[slot+0x57], base['elapsed'] & 255)
    if not values:
        return observed
    observed['logicCounter'] = (data[logic], values['logicCounter'])
    # $09CE can already be set before any player exists. Keep a nonstandard
    # byte observable instead of reducing every nonzero value to 'pending'.
    if game == 'x2' and values.get('x2DisplayPost') is not None:
        observed['x2DisplayPost'] = (data[0x9CE], 0xFF if values['x2DisplayPost'] else 0)
    if game in ('x1', 'x3') or (game == 'x2' and values['taskCounter'] is not None):
        observed['taskCounter'] = (data[0xB9B if game == 'x1' else 0x9CB], values['taskCounter'])
    if not other['timing'].get('paused'):
        observed['brightness'] = (data[intensity] & 15, values['brightness'])
    # $88:9614 writes $1F08 before the decoder starts. Compare the raw
    # selector during play and the two exit phases while the stage owns X.
    # A requested key says nothing about completed graphics transfers.
    if (game == 'x1' and live and data[0x1F7A] == other['level']['stage'] and
            data[0xD2] == 4 and data[0xD3] in (4, 8, 10)):
        request = list(data[0x1F08:0x1F0B]), values.get('resourceKey')
        observed['x1ResourceRequest'] = request
        # Preserve BizHawkStart.X1Resources' stricter completed-state test.
        if data[0xD3] == 4 and not any(data[a] for a in (0x40, 0x50, 0x90, 0xF4)):
            observed['resourceKey'] = request
    # X2 keeps the requested object set while $40 is active and
    # between decoder jobs. Check idle bindings separately.
    if (game == 'x2' and live and data[0x1FAD] == other['level']['stage'] and
            data[0xD0:0xD4] == bytes((2, 4, 4, 0))):
        request = list(data[0x1F18:0x1F1B]), values.get('x2ResourceRequest')
        observed['x2ResourceRequest'] = request
        if not any(data[a] for a in (0x40, 0x50, 0x90, 0xF4, 0xF5)):
            observed['x2IdleResourceKey'] = request
    # X3 $39:C030 posts before $00:B1FC starts. Descriptor counts can
    # remain nonzero after retirement. Only the status bytes own the slots.
    if (game == 'x3' and live and data[0x1FAE] == other['level']['stage'] and
            data[0xD2] == 4 and data[0xD3] == 0):
        request = list(data[0x1F18:0x1F1B]), values.get('x3ResourceRequest')
        observed['x3ResourceRequest'] = request
        if not any(data[a] for a in (0x40, 0x50, 0x90, 0xF4, 0xF5)):
            observed['x3IdleResourceKey'] = request
    observed['healthCapacity'] = (data[equipment+1] << 16, values['healthCapacity'])
    inv = values['inventory']
    if inv is None:
        return observed
    observed['lives'] = (data[lives], inv['lives'])
    observed['heartTankCount'] = (data[equipment+3].bit_count(), inv['heartTankCount'])
    observed['armorMask'] = (data[equipment] & 15, inv['armorMask'])
    if game == 'x3':
        observed['chipMask'] = (data[0x1FD7] >> 4, inv['chipMask'])
        observed['rideArmorMask'] = (data[0x1FD7] & 15, inv['rideArmorMask'])
    mask = 15 if game == 'x1' else 31
    observed['subTanks'] = ([b & mask if b & 128 else -1 for b in data[tanks:tanks+4]], inv['subTanks'])
    owned = sum(1 << i for i in range(8) if data[flags+2*i] & 64)
    observed['weaponMask'] = (owned, inv['weaponMask'])
    selected = data[slot+0x33]
    # For the additional equipment slots, require the same high-byte bit
    # checked by the native shoulder selectors. flags points to slot one.
    if (live and selected in range(0, _LAST_SELECTION[game]+1, 2) and
            (selected <= 16 or data[flags+selected-2] & 64)):
        observed['selectedWeaponOffset'] = (selected, inv['selectedWeaponOffset'])
    # Compare exact reduced fractions only for the same nonempty set of slots.
    # The high flags are independent of energy. Missing scales are unavailable.
    if inv['weaponEnergy'] is not None and owned and owned == inv['weaponMask']:
        native, managed = [], []
        for index, amount in enumerate(inv['weaponEnergy']):
            if owned & (1 << index):
                if amount is None:
                    break
                high = flags + 2 * index
                native.append(_fraction(((data[high] & 63) << 8) | data[high-1], 256))
                managed.append(_fraction(*amount))
        else:
            observed['weaponEnergy'] = (native, managed)
    return observed
