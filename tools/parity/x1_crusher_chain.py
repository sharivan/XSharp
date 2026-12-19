"""Audit X1 Crusher links and bursts in the shared small-effect pool."""
from collections import Counter


def audit_crusher_chain(entities, frame):
    # $81:F400 selects script 5. +$0B retains the previous owner's byte.
    return _audit(entities, frame, 'CrusherChain', 'crusherChain', 0x11, None)


def audit_crusher_burst(entities, frame):
    # $82:EDA5 dispatches a shared effect. Only selector zero is the Crusher.
    return _audit(entities, frame, 'CrusherBurst', 'crusherBurst', 0x10, 0)


def _audit(entities, frame, name, prefix, kind, selector):
    native = {}
    for slot, address in enumerate(range(0x1928, 0x1D08, 32)):
        z = frame[address:address + 32]
        if z[0] and z[10] == kind and (selector is None or z[11] == selector):
            native[slot] = z
    actual = [e for e in entities if e['type'] == name and not e['MarkedToRemove']]
    if not native and not actual:
        return None

    def same(original, managed):
        return (Counter((slot, original(z)) for slot, z in native.items()) ==
                Counter((e['effectSlot'], managed(e)) for e in actual))

    def animation(e):
        if e['Spawning']:
            return None
        a = e['crusherAnimation']
        return a['ScriptAddress'], a['Remaining'], a['Flags'], a['Frame']

    # The first dispatch selects the script but does not submit an image.
    # Compare initialized hidden actors separately from pending reservations.
    return {
        prefix + 'Allocation': same(lambda z: z[1], lambda e: int(not e['Spawning'])),
        prefix + 'Position': same(
            lambda z: (int.from_bytes(z[4:7], 'little') << 8, int.from_bytes(z[7:10], 'little') << 8),
            lambda e: (e['x'], e['y'])),
        prefix + 'Animation': same(
            lambda z: None if not z[1] else (int.from_bytes(z[20:22], 'little'), z[19], z[15], z[23] & 127),
            animation),
        prefix + 'Visibility': same(
            lambda z: bool(z[14] & 128), lambda e: not e['Spawning'] and e['sprite']['Visible']),
    }
