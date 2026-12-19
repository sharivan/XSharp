"""X1 Intro movement requests that still display the outgoing cell."""

WALK = (0, 1, 3, 6, 9, 12, 14, 16, 19, 22)
CELLS = {
    0: ('Stand', 0),
    **{3 + i: ('Walking', offset) for i, offset in enumerate(WALK)},
    **{13 + i: ('ShootWalking', offset) for i, offset in enumerate(WALK)},
    0x1D: ('Landing', 2),
    0x1E: ('Tired', 20),
    0x1F: ('Tired', 0),
    0x26: ('ShootLanding', 2),
    0x31: ('Shooting', 0),
    0x32: ('Shooting', 4),
    0x51: ('PreWalking', 0),
}


def expected_request(frame):
    x = frame[0xBA8:0xBC0]
    if x[1] != 2 or x[2] not in (0, 2, 4, 6, 8) or x[3]:
        return None
    image = x[23] & 127
    # The intro's beam end, recoil end and scripted Vile release enter
    # idle independently of the ordinary ground controllers.
    if x[2] == 0 and image in (0, 0x33, 0x3E):
        return None
    if image not in CELLS:
        raise ValueError(f'Unmapped X1 movement request image {image} for state {x[2]}')
    sequence, index = CELLS[image]
    return dict(image=image, sequence=sequence, index=index)


def audit_request(entities, frame):
    expected = expected_request(frame)
    actual = next((e.get('request') for e in entities if e['type'] == 'Player'), None)
    if expected is None:
        return None if actual is None else False
    return actual == expected
