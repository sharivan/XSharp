"""X3 action owners beyond the retained movement state. No pose-based inference."""
from verified_movies import require


# X3 USA $04:824B. These handlers use +03 = 0 on request,
# then 1 for the dash pairs or 2 for the arm actions.
DASHES = {
    0x54: 'AIR_DASH', 0x56: 'AIR_DASH_RECOVERY',          # $04:8AB6, $04:8B7A
    0x68: 'UPWARD_DASH', 0x6A: 'UPWARD_DASH_RECOVERY',   # $04:8C05, $04:8BCA
}
SHOTS = {
    0x4A: 'GROUND_ARM_FIRST', 0x4C: 'GROUND_ARM_SECOND',  # $04:93FC, $04:9481
    0x4E: 'AIR_ARM_FIRST', 0x50: 'AIR_ARM_SECOND',        # $04:989B, $04:99F4
}
DASH_PHASES = {
    ('Dash', False): 'AIR_DASH', ('Recovery', False): 'AIR_DASH_RECOVERY',
    ('Dash', True): 'UPWARD_DASH', ('Recovery', True): 'UPWARD_DASH_RECOVERY',
}


def pickup_owner(data):
    """$18 also serves doors. Require one item in the corresponding hold or release phase."""
    if data is None:
        return None
    # $01:D88B..D920 (HP) and $01:E980..EA17 (Heart Tank) call the same
    # player helpers. Contact queues $98 after dispatch. The first held
    # player update consumes that request and the last queues restoration.
    gates = data[0x1F25:0x1F2C]
    held = (gates == bytes([1]) * 7 and data[0x1F4F] in (6, 0x7F) and data[0x0A46] == 1
            and data[0x0A7B] == 0)
    saved = data[0x0A42] & 0x7F  # $04:D10A can retain the request bit.
    restoring = (gates == bytes(7) and data[0x1F4F] == data[0x0A46] == 0
                 and saved in range(0, 0x7C, 2) and data[0x0A7B] == (saved | 0x80))
    if not (held or restoring):
        return None
    # Ammo also uses $7F. A second possible owner leaves the sample unclassified.
    items = [a for a in range(0x1518, 0x1818, 0x30)
             if data[a] and data[a+10] in (1, 2, 0x0B) and data[a+2] == 6]
    if len(items) != 1:
        return None
    base = items[0]
    if (data[base], data[base+1]) != ((0x81, 2) if held else (1, 4)):
        return None
    kind, parameter, step = data[base+10], data[base+11], data[base+3]
    if kind == 0x0B and parameter and data[0x1FD4] & parameter == parameter:
        if (held and data[0x1F4F] == 6 and step in (2, 4, 6)) or (restoring and step == 6):
            return 'HEART_HOLD'
    if kind == 2 and (not held or data[0x1F4F] == 0x7F):
        # $01:D8B2..D8F9. HP uses four visits per point. At the cap
        # (or on death) step 4 can still carry an unspent item budget.
        ticks, remaining = data[base+0x26], data[base+0x27]
        hp, capacity = data[0x09FF] & 0x7F, data[0x1FD2]
        budget = 2 if parameter & 0x7F else 8
        if not 1 <= ticks <= 4 or remaining > budget:
            return None
        if held and step == 2 and remaining and hp:
            return 'HEALTH_HOLD'
        if step == 4:
            aborted = not hp and remaining
            awarded = ticks == 4 and remaining < budget and 0 < hp <= capacity and (not remaining or hp == capacity)
            if aborted or awarded:
                return 'HEALTH_HOLD'
    return None


def capsule_owner(data):
    """Recognize the grounded $1E route, its request and its release independently."""
    if data is None or len(data) < 0x10D8:
        return None
    bodies = range(0xD18, 0x10D8, 64)
    capsules = [a for a in bodies if data[a] and data[a+1] == 2 and data[a+10] == 0x4D]
    if len(capsules) != 1:
        return None
    body = capsules[0]
    phase, step = data[body+2], data[body+3]
    # $04:D1DA posts the request after movement. $04:823A consumes it
    # before dispatch. $04:D200 posts idle at the end of the last wait.
    gates = data[0xA46], data[0xA54], data[0xA7B]
    if (phase, step) == (4, 0) and gates == (128, 0, 0x9E):
        return 'Pending'
    if (data[0x9DA], data[0x9DB]) != (0x1E, 4):
        return None
    if phase == 4 and step in (2, 4) and gates == (128, 0, 0):
        return 'Grounded'
    if phase != 6 or step not in (0, 1):
        return None
    speakers = [data[a+1] for a in bodies if data[a] and data[a+10] == 0x5C]
    if speakers == [2] and gates == (128, 1, 0):
        return 'Grounded'
    if speakers == [4] and gates == (0, 0, 128):
        return 'Releasing'
    return None


def capsule_signal(observed):
    require(observed is None or isinstance(observed, dict), 'Invalid X3 dispatcher')
    signal = observed.get('capsule') if observed else None
    if signal is not None:
        require(isinstance(signal, dict) and signal.get('phase') in
                ('Pending', 'Air', 'Grounded', 'Reinitialize', 'Releasing')
                and (signal.get('timer') is None or type(signal['timer']) is int and signal['timer'] >= 0),
                'Invalid X3 capsule dispatcher')
    return signal


def capsule_timer(data, player):
    # An indefinite lock has no finite timer by itself. The capsule
    # records the independent +6B countdown on each wait visit.
    observed = (player['state'].get('player') or {}).get('x3Dispatch')
    signal = capsule_signal(observed)
    if signal and signal['phase'] in ('Pending', 'Grounded') and signal['phase'] == capsule_owner(data):
        return signal.get('timer')
    return None


def native_family(state, step, data):
    if state in DASHES and step in (0, 1):
        return DASHES[state]
    if state in SHOTS and step in (0, 2):
        return SHOTS[state]
    if (state, step) == (0x18, 0):
        return pickup_owner(data)
    if (state, step) == (0x1E, 4) and capsule_owner(data) in ('Grounded', 'Releasing'):
        return 'CAPSULE_WAIT'
    return None


def dispatch(state, step, data, controller, movement):
    """Keep the WRAM classification separate from the observed controller."""
    expected = native_family(state, step, data)
    if expected is None and movement is None:
        return None
    observed = controller.get('x3Dispatch')
    if observed is not None:
        require(isinstance(observed, dict) and type(observed.get('heartHold')) is bool
                and type(observed.get('healthHold', False)) is bool
                and not (observed['heartHold'] and observed.get('healthHold'))
                and type(observed.get('upward')) is bool and isinstance(observed.get('dashGame'), str)
                and observed.get('dashPhase') in ('Inactive', 'Dash', 'Recovery'), 'Invalid X3 dispatcher')
    capsule = capsule_signal(observed)
    arm = controller.get('arm')
    if arm is not None:
        require(isinstance(arm, dict) and type(arm.get('active')) is bool
                and (not arm['active'] or all(type(arm.get(k)) is bool for k in ('air', 'second'))),
                'Invalid X3 arm dispatcher')

    # Early traces include the arm snapshot, but not air-dash ownership
    # or the specific freeze callback. A generic freeze cannot prove either.
    if expected is not None:
        signal = arm if expected in SHOTS.values() else observed
        if (signal is None or (expected == 'HEALTH_HOLD' and 'healthHold' not in signal)
                or (expected == 'CAPSULE_WAIT' and 'capsule' not in signal)):
            return (expected,), None

    # The screen hold suspends actions. Player.OnThink services an arm
    # action before an air dash. An inactive dash can retain its old axis.
    if observed and observed['heartHold']:
        active = 'HEART_HOLD'
    elif observed and observed.get('healthHold'):
        active = 'HEALTH_HOLD'
    elif capsule and capsule['phase'] in ('Grounded', 'Releasing'):
        active = 'CAPSULE_WAIT'
    elif arm and arm['active']:
        # The final marker survives the return to idle. Only an active
        # controller owns the action, regardless of the submitted pose.
        if arm['air']:
            active = 'AIR_ARM_SECOND' if arm['second'] else 'AIR_ARM_FIRST'
        else:
            active = 'GROUND_ARM_SECOND' if arm['second'] else 'GROUND_ARM_FIRST'
    elif observed and observed['dashPhase'] != 'Inactive':
        active = DASH_PHASES[observed['dashPhase'], observed['upward']] if observed['dashGame'] == 'X3' else None
    elif movement is not None:
        return movement
    else:
        active = controller.get('controllerName')
        if active == expected:
            active = None  # A raw state name alone cannot prove a separate action.
    return ((expected,) if expected is not None else movement[0]), active
