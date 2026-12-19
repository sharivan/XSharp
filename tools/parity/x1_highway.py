"""Action and motion checks for X1 Intro event 00/09, including hidden road sections."""

from collections import Counter
from typing import NamedTuple


class _Plate(NamedTuple):
    x: int
    y: int
    pending: bool
    mode: int | None
    delay: int | None
    upward: int | None


def _native(z):
    # $80:D2DE dispatches 16 records of 48 bytes. A camera reservation has
    # coordinates (including the reused slot's fractions), but $82:E73E has
    # not set the routine, cleared $2F or zeroed the previous speed yet.
    pending = z[1] == 0
    return _Plate(int.from_bytes(z[4:7], 'little') << 8,
                  int.from_bytes(z[7:10], 'little') << 8,
                  pending, None if pending else z[1], None if pending else z[47],
                  None if pending else int.from_bytes(z[28:30], 'little', signed=True) << 8)


def _managed(e):
    pending = e['Spawning']
    control = e.get('highway') or {}
    sprite = e.get('sprite') or {}
    # IntroSeries already logs -Velocity.Y, so both values point upward.
    return _Plate(e['x'], e['y'], pending, None if pending else control.get('Mode'),
                  None if pending else control.get('Delay'), None if pending else sprite.get('vy'))


def audit_highway(entities, frame):
    """Compare every occupied plate on both sides, without depending on enumeration order.

    The trace has no native item-slot index. Use each plate's fixed X as the
    anchor for per-field checks, and compare complete records as a multiset
    so even coincident placements cannot exchange control and motion.
    """
    native = [_native(frame[i:i+48]) for i in range(0x1628, 0x1928, 48)
              if frame[i] and frame[i+10] == 9]
    # A queued removal has already retired its corresponding native slot.
    actual = [_managed(e) for e in entities if e['type'] == 'HighwayCollapse' and not e['MarkedToRemove']]
    if not native and not actual:
        return None

    def same(key):
        return Counter(map(key, native)) == Counter(map(key, actual))

    return dict(highwayCount=len(native) == len(actual),
                highwayAllocation=same(lambda p: (p.x, p.pending)),
                highwayPosition=same(lambda p: (p.x, p.y)),
                highwayControl=same(lambda p: (p.x, p.mode, p.delay)),
                highwayVelocity=same(lambda p: (p.x, p.upward)),
                highwayState=Counter(native) == Counter(actual))
