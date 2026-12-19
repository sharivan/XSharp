"""Audit X1's active jumping and falling scripts against a player trace."""


def expected_air(frame):
    x = frame[0xBA8:0xBC0]
    if not x[1] or x[2] not in (6, 8) or x[3] != 2:
        return None
    # $AF:A3BE, $AF:A3D1, $AF:A46F and $AF:A47A. The final jump
    # cell is also the starting pose of the fall script.
    entry = x[15] & 15
    pose = (2 if x[2] == 8 else 0) + entry
    image = x[23] & 127
    if entry >= 3 or image - pose not in (0x17, 0x20) or not 1 <= x[19] <= 4:
        raise ValueError(f'Invalid X1 air script at state {x[2]}, image {image}, entry {entry}, ticks {x[19]}')
    sequence, index = (('Jumping', 0), ('Jumping', 3), ('GoingUp', 0),
                       ('Falling', 0), ('Falling', 4))[pose]
    if image >= 0x20:
        sequence = 'Shoot' + sequence
    return dict(image=image, ticks=x[19], sequence=sequence, index=index)


def audit_air(entities, frame):
    expected = expected_air(frame)
    actual = next((e.get('air') for e in entities if e['type'] == 'Player'), None)
    if expected is None:
        return None if actual is None else False
    return actual == expected
