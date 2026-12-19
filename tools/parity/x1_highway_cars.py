"""Check X1 type 1/$21 traffic against its three stage assemblies, including the right edge."""
from functools import lru_cache
import json
from pathlib import Path


ASSETS = Path(__file__).resolve().parents[2] / 'XSharp.Enemies.X1/Assets/Enemies'


@lru_cache(maxsize=1)
def traffic_models():
    return json.loads((ASSETS / 'HighwayCars.json').read_bytes())['Models']


def expected_draws(cell, x, y):
    left, top = cell['Left'], cell['Top']
    ox, oy = cell['Origin']
    parts = cell['Pieces']
    if not any(x + dx == 255 for dx in parts[::3]):
        return [(left, top, cell['Width'], cell['Height'], ox, oy, False)]
    # $80:D76A tests each OBJ anchor. Draw back to front when the
    # optimized full assembly would otherwise leak column 255.
    draws = []
    for i in range(len(parts) - 3, -1, -3):
        dx, dy, size = parts[i:i + 3]
        if -16 <= x + dx < 255 and -15 <= y + dy < 224:
            draws.append((left + ox + dx, top + oy + dy, size, size, -dx, -dy, False))
    return draws


def audit_cars(entities, frame, camera):
    slots = {slot: frame[a:a + 32] for slot, a in enumerate(range(0x1928, 0x1D08, 32))
             if frame[a] and frame[a + 1] and frame[a + 10] == 0x21}
    cars = [e for e in entities if e['type'] == 'HighwayCar' and not e['MarkedToRemove'] and not e['Spawning']]
    errors = []
    keys = ('left', 'top', 'width', 'height', 'pivotX', 'pivotY', 'mirrored')
    seen = set()
    for car in cars:
        slot = car['effectSlot']
        if slot not in slots or slot in seen:
            errors.append(f'Unexpected highway car in slot {slot}')
            continue
        seen.add(slot)
        r = slots[slot]
        if r[22] not in (0x3A, 0x3B, 0x3C):
            raise ValueError(f'Unexpected highway car assembly {r[22]:02X}')
        model = traffic_models()[r[22] - 0x3A]
        index = r[23] & 127
        x = int.from_bytes(r[5:7], 'little') - int(camera['camera_x'])
        y = int.from_bytes(r[8:10], 'little') - int(camera['camera_y'])
        draws = expected_draws(model['Frames'][index], x, y) if r[14] else []
        state = car.get('traffic') or {}
        actual = [tuple(draw[k] for k in keys) for draw in state.get('draws') or ()]
        if (state.get('model') != model['Name'] or state.get('palette') != 'HighwayCar' + model['Name']
                or car['sprite']['frame'] != index or car['sprite']['Visible'] != bool(r[14])
                or actual != draws):
            errors.append(f'Car {slot} expected {model["Name"]} frame {index} at {x},{y}')
    if slots.keys() - seen:
        errors.append('Missing initialized highway cars')
    return len(slots), errors
