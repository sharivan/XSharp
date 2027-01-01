"""X2 USA action owners independent of Player.State and the displayed image."""
from verified_movies import require


AIR_ARM = {0x4E: 'AIR_ARM_FIRST', 0x50: 'AIR_ARM_SECOND'}
AIR_DASH = {0x54: 'AIR_DASH', 0x56: 'AIR_DASH_RECOVERY'}


def heart_hold(data):
    """$08:DC64..DC9C saves the action before the item suspends the pools."""
    if data is None or len(data) < 8192 or data[0x1F4F] != 6:
        return False
    # Require the receiving Heart Tank and its ownership bit. $18 also
    # covers unrelated pauses, and the saved action can remain stale.
    items = [a for a in range(0x1518, 0x1818, 48)
             if data[a] and data[a+10] == 11 and data[a+2] == 6]
    if len(items) != 1:
        return False
    item = items[0]
    mask = data[item+11]
    if not mask or data[0x1FD3] & mask != mask:
        return False
    gates = data[0x1F25:0x1F2C]
    if data[item] == 0x81 and data[item+1] == 2 and data[item+3] in (2, 4, 6):
        return gates == bytes([1]) * 7 and data[0xA46] == 1 and data[0xA7B] == 0
    # The final item pass posts restoration after the held player visit.
    # X2 retains the acquisition code until the next item visit.
    return (data[item:item+4] == bytes((1, 4, 6, 6)) and gates == bytes(7) and data[0xA46] == 0 and
            data[0xA42] < 128 and data[0xA7B] == (data[0xA42] | 128) and bool(data[0xA7D] & 128))


def native_family(state, step, data):
    if state in AIR_ARM and step in (0, 2):
        return AIR_ARM[state]
    if state in AIR_DASH and step in (0, 1):
        return AIR_DASH[state]
    if (state, step) == (0x5E, 1):
        return 'AIR_SPEED_BURNER'
    if (state, step) == (0x18, 0) and heart_hold(data):
        return 'HEART_HOLD'
    return None


def player_action(controller, dispatch, arm):
    # $08:AD01 starts on the player pass after the aura was created.
    if dispatch and dispatch['airBurner']:
        return 'AIR_SPEED_BURNER'
    if arm and arm['active']:
        if arm['air']:
            return 'AIR_ARM_SECOND' if arm['second'] else 'AIR_ARM_FIRST'
        return 'GROUND_ARM_SECOND' if arm['second'] else 'GROUND_ARM_FIRST'
    if dispatch and dispatch['dashPhase'] != 'Inactive':
        if dispatch['dashGame'] != 'X2' or dispatch['upward']:
            return None
        return 'AIR_DASH' if dispatch['dashPhase'] == 'Dash' else 'AIR_DASH_RECOVERY'
    return controller.get('controllerName')


def script_fields(data, controller):
    """Compare the presentation owner's selected $2F entry, independently of the motion observer."""
    cell = controller.get('x2BodyScript')
    if cell is None:
        return {}
    require(isinstance(cell, dict) and type(cell.get('address')) is int and 0x8000 <= cell['address'] <= 0xFFFF
            and type(cell.get('flags')) is int and 0 <= cell['flags'] <= 255
            and type(cell.get('image')) is int and 0 <= cell['image'] < 128, 'Invalid X2 body script')
    if data is None:
        return {}
    slot = 0x9D8
    return dict(x2BodyScriptAddress=(int.from_bytes(data[slot+0x14:slot+0x16], 'little'), cell['address']),
                x2BodyScriptFlags=(data[slot+0x0F], cell['flags']),
                x2BodyScriptImage=(data[slot+0x17] & 127, cell['image']))


def horizontal_fields(data, controller):
    """Read the retained magnitude and terrain response separately from velocity."""
    signal = controller.get('x2Dispatch')
    if signal is None:
        return {}
    require(isinstance(signal, dict), 'Invalid X2 dispatcher')
    control = signal.get('horizontal')
    if control is None:
        return {}
    require(isinstance(control, dict) and type(control.get('magneticResistance')) is int
            and 0 <= control['magneticResistance'] <= 0xFFFF and 'terrainSides' in control
            and (control['terrainSides'] is None or
                 type(control['terrainSides']) is int and control['terrainSides'] in (0, 1, 4, 5)),
            'Invalid X2 horizontal control')
    if data is None:
        return {}
    slot = 0x9D8
    speed = int.from_bytes(data[slot+0x5C:slot+0x5E], 'little')
    fields = dict(x2MagneticResistance=(speed, control['magneticResistance']))
    if control['terrainSides'] is not None:
        # +$2B bit zero is right, bit one is left. Direction uses 4 and 1.
        terrain = data[slot+0x2B]
        sides = (4 if terrain & 1 else 0) | (1 if terrain & 2 else 0)
        fields['x2TerrainSides'] = (sides, control['terrainSides'])
    return fields


def graphics_fields(data, controller):
    """The base player owns the cache even when all three armor slots are empty."""
    signal = controller.get('x2Dispatch')
    if signal is None:
        return {}
    require(isinstance(signal, dict), 'Invalid X2 dispatcher')
    if 'cachedFrame' not in signal and 'framePending' not in signal:
        return {}
    frame, pending = signal.get('cachedFrame'), signal.get('framePending')
    require('cachedFrame' in signal and 'framePending' in signal and
            ((frame is None and pending is None) or
             (type(frame) is int and 0 <= frame <= 255 and (pending is None or type(pending) is bool))),
            'Invalid X2 body cache')
    if frame is None or data is None:
        return {}
    fields = dict(x2BodyCachedFrame=(data[0x9D8 + 0xA4], frame))
    if pending is not None:
        fields['x2BodyFramePending'] = (bool(data[0x9D8 + 23] & 128), pending)
    return fields


def action_fields(state, step, data, controller, movement):
    expected = native_family(state, step, data)
    if not expected and not movement:
        return {}
    signal = controller.get('x2Dispatch')
    if signal is not None:
        require(isinstance(signal, dict) and type(signal.get('heartHold')) is bool
                and type(signal.get('airBurner')) is bool and type(signal.get('upward')) is bool
                and isinstance(signal.get('dashGame'), str)
                and signal.get('dashPhase') in ('Inactive', 'Dash', 'Recovery'), 'Invalid X2 dispatcher')
    arm = controller.get('arm')
    if arm is not None:
        require(isinstance(arm, dict) and type(arm.get('active')) is bool
                and (not arm['active'] or all(type(arm.get(k)) is bool for k in ('air', 'second'))),
                'Invalid X2 arm dispatcher')

    # Older traces include the arm, but cannot identify the specific
    # freeze callback or an airborne dash from a generic pose.
    available = arm is not None if expected in AIR_ARM.values() else signal is not None
    if expected and not available:
        return {}
    retained = player_action(controller, signal, arm)
    held = signal and signal['heartHold']
    active = 'HEART_HOLD' if held else retained
    if expected is None and not held and active == controller.get('controllerName'):
        return {}
    if expected and not held and active == expected == controller.get('controllerName'):
        active = None
    fields = {'controllerFamily': ((expected,) if expected else movement[0], active)}
    if expected == 'HEART_HOLD':
        # Only classify the saved return paths reviewed for X2. A marker,
        # a frozen screen or the retained sprite cannot identify a hold.
        saved = {(8, 2): 'FALL', (0x5E, 1): 'AIR_SPEED_BURNER'}.get((data[0xA42], data[0xA7E]))
        if saved:
            fields['x2SavedControllerFamily'] = ((saved,), retained if held else None)
    return fields
