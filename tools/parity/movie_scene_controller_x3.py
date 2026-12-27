"""X3 action owners beyond the retained movement state. No pose-based inference."""
from verified_movies import require


# X3 USA $04:824B. These air handlers use +03 = 0 on request,
# then 1 for the two dash pairs or 2 for the two stored shots.
DASHES = {
    0x54: 'AIR_DASH', 0x56: 'AIR_DASH_RECOVERY',          # $04:8AB6, $04:8B7A
    0x68: 'UPWARD_DASH', 0x6A: 'UPWARD_DASH_RECOVERY',   # $04:8C05, $04:8BCA
}
SHOTS = {0x4E: 'AIR_ARM_FIRST', 0x50: 'AIR_ARM_SECOND'}  # $04:989B, $04:99F4
DASH_PHASES = {
    ('Dash', False): 'AIR_DASH', ('Recovery', False): 'AIR_DASH_RECOVERY',
    ('Dash', True): 'UPWARD_DASH', ('Recovery', True): 'UPWARD_DASH_RECOVERY',
}


def heart_owner(data):
    """$18 also serves doors and other pickups. Require the actual Heart Tank."""
    if data is None:
        return False
    # $01:E980..E9F9. The acquiring item alone keeps header bit 7
    # through the wait, capacity awards and queued release.
    gates = data[0x1F25:0x1F2C]
    held = (gates == bytes([1]) * 7 and data[0x1F4F] == 6 and data[0x0A46] == 1
            and data[0x0A7B] == 0)
    # $01:E9FA..EA17 and $04:D130. Restoration is pending for one
    # update. The item has released the gates, but X is still in $18.
    saved = data[0x0A42] & 0x7F  # $04:D10A can retain the request bit.
    restoring = (gates == bytes(7) and data[0x1F4F] == data[0x0A46] == 0
                 and saved in range(0, 0x7C, 2) and data[0x0A7B] == (saved | 0x80))
    if not (held or restoring):
        return False
    items = [a for a in range(0x1518, 0x1818, 0x30)
             if data[a] and data[a+10] == 0x0B and data[a+2] == 6]
    if len(items) != 1:
        return False
    base = items[0]
    mask = data[base+11]
    if not mask or data[0x1FD4] & mask != mask:
        return False
    header, routine, step = data[base], data[base+1], data[base+3]
    if held:
        return (header, routine) == (0x81, 2) and step in (2, 4, 6)
    return (header, routine, step) == (1, 4, 6)


def native_family(state, step, data):
    if state in DASHES and step in (0, 1):
        return DASHES[state]
    if state in SHOTS and step in (0, 2):
        return SHOTS[state]
    if (state, step) == (0x18, 0) and heart_owner(data):
        return 'HEART_HOLD'
    return None


def dispatch(state, step, data, controller, movement):
    """Keep the WRAM classification separate from the observed controller."""
    expected = native_family(state, step, data)
    if expected is None and movement is None:
        return None
    observed = controller.get('x3Dispatch')
    if observed is not None:
        require(isinstance(observed, dict) and type(observed.get('heartHold')) is bool
                and type(observed.get('upward')) is bool and isinstance(observed.get('dashGame'), str)
                and observed.get('dashPhase') in ('Inactive', 'Dash', 'Recovery'), 'Invalid X3 dispatcher')
    arm = controller.get('arm')
    if arm is not None:
        require(isinstance(arm, dict) and type(arm.get('active')) is bool
                and (not arm['active'] or all(type(arm.get(k)) is bool for k in ('air', 'second'))),
                'Invalid X3 arm dispatcher')

    # Early traces include the arm snapshot, but not air-dash ownership
    # or the specific freeze callback. A generic freeze cannot prove either.
    if expected is not None:
        signal = arm if expected in SHOTS.values() else observed
        if signal is None:
            return (expected,), None

    # The screen hold suspends actions. Player.OnThink services an arm
    # action before an air dash. An inactive dash can retain its old axis.
    if observed and observed['heartHold']:
        active = 'HEART_HOLD'
    elif arm and arm['active']:
        # Ground shots also take precedence over a retained dash. Their
        # controller families are outside this airborne observation.
        active = ('AIR_ARM_SECOND' if arm['second'] else 'AIR_ARM_FIRST') if arm['air'] else None
    elif observed and observed['dashPhase'] != 'Inactive':
        active = DASH_PHASES[observed['dashPhase'], observed['upward']] if observed['dashGame'] == 'X3' else None
    elif movement is not None:
        return movement
    else:
        active = controller.get('controllerName')
        if active == expected:
            active = None  # A raw state name alone cannot prove a separate action.
    return ((expected,) if expected is not None else movement[0]), active
