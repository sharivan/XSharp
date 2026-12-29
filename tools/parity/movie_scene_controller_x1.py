"""Compare X1 script dispatch separately from the retained movement row."""

from verified_movies import require


# $81:8B57 and $81:8BB1. Only supported action and step pairs can
# identify a controller. In particular, $18/02 has several other owners.
SCRIPT = {
    (0x1C, 2): 'DOOR_SCROLL',
    (0x1E, 0): 'WAIT_REQUEST', (0x1E, 2): 'WAIT_AIR', (0x1E, 4): 'WAIT_GROUND',
    (0x1A, 0): 'EXIT_REQUEST', (0x1A, 2): 'EXIT_FALL', (0x1A, 4): 'EXIT_WALK',
    (0x1A, 6): 'EXIT_CENTERED', (0x1A, 8): 'EXIT_WAIT', (0x1A, 10): 'EXIT_POSE',
    (0x1A, 12): 'EXIT_DEPART', (0x1A, 14): 'EXIT_RISE', (0x18, 0): 'EXIT_GONE',
}


def dispatch(state, substate, scripted, family):
    if scripted is None:
        return None
    require(isinstance(scripted, dict), 'Invalid X1 scripted action')
    action = scripted.get('action')
    step = scripted.get('step')
    if action is None or step is None:
        return None
    require(all(type(value) is int and 0 <= value <= 255 for value in (action, step)),
            'Invalid X1 scripted action or step')
    expected = SCRIPT.get((state, substate))
    actual = SCRIPT.get((action, step))
    if actual is not None and (expected or family):
        return (family or (expected,)), actual
    return None
