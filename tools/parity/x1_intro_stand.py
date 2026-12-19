"""Stationary image and active script state in the X1 player slot."""

CELLS = {
    0: ('Stand', 0), 1: ('Stand', 80), 2: ('Stand', 84),
    0x1E: ('Tired', 20), 0x1F: ('Tired', 0),
    0x31: ('Shooting', 0), 0x32: ('Shooting', 4),
}


def expected_stand(frame):
    x = frame[0xBA8:0xBC0]
    if x[1] != 2 or (x[2], x[3]) not in ((0, 2), (0x1E, 4)):
        return None
    image = x[0x17] & 127
    if image not in CELLS:
        raise ValueError(f'Unmapped X1 standing image {image}')
    sequence, index = CELLS[image]
    return dict(image=image, ticks=x[0x13], sequence=sequence, index=index,
                cursor=int.from_bytes(x[0x14:0x16], 'little'))


def audit_stand(entities, frame):
    expected = expected_stand(frame)
    actual = next((e.get('stand') for e in entities if e['type'] == 'Player'), None)
    if expected is None:
        return None if actual is None else False
    return actual == expected
