"""X3 USA Doppler III pad, transition and short-reload controls.

Supply a type 0 marker and a nearby player. Dispatch just that record once per
sample. The player consumes only the two posted commands and floor is supplied.
These samples do not time NMI, controller input or the full room simulation.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import C, Z, Probe
from test_x3_bank01_pickups import ITEM, place
from test_x3_boss_defeat import player_visit


# Subtype -> marker index, center, checkpoint and room selector.
PADS = {
    1: (15, 584, 1186, 3, 4), 2: (18, 744, 1138, 4, 5),
    3: (26, 1032, 1138, 6, 7), 4: (28, 1192, 1186, 6, 11),
    5: (17, 664, 1298, 5, 8), 6: (20, 808, 1330, 6, 6),
    7: (25, 968, 1330, 8, 10), 8: (27, 1112, 1298, 6, 9),
}
SAVED = (0x09FF, 0x0A0B, 0x0A66, 0x0A67, 0x0A8F, 0x0A96)


def pads(image):
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[12][2]
    markers = [e for e in events if e.kind == 0 and e.selector == 13]
    if len(events) != 84 or len(markers) != 8 or set(e.parameter for e in markers) != set(PADS):
        raise ValueError("Unexpected Doppler III pad directory")
    return {e.parameter: e for e in markers}


def prepare_pad(p, event, *, x=2, y=-1, done=0):
    """Supply a standing player, room camera, progression bytes and the first item slot."""
    place(p, event)
    for addr, val in ((0x09D8, 0x0201), (0x09DD, event.x + x), (0x09E0, event.y + y),
                      (0x09F8, 0xB404), (0xD0, 0x0402), (0xD2, 4), (0x09D6, 0x8A95)):
        p.put(addr, val, 2)
    for addr, val in ((0x1FAE, 12), (0x1FB5, 1), (0x1FB2, 1), (0x09FF, 16),
                      (0x0A03, 4), (0x09F6, 64), (0x1FDA, done), (0xB4, 15), (0x1FD2, 32)):
        p.put(addr, val)
    for a in range(0x1FBC, 0x1FCC, 2):
        p.put(a, 0x5C)
    return p


def pad_step(p, clock):
    p.d = ITEM
    p.put(0x09CC, clock)
    p.run(0x00DAF0, limit=2500)
    return (p.byte(ITEM + 2), p.byte(ITEM + 38), p.byte(ITEM + 16), p.byte(0x0A7B),
            p.word(0x09DD), p.word(0x09E0), p.byte(0x1F36), p.byte(0x1FB5), p.byte(0x1FE0))


def transfer(p, event, *, start=0):
    """Dispatch through the sign test. Retain the state before consuming each command."""
    prepare_pad(p, event)
    samples, commands = [], []
    for t in range(51):
        samples.append(pad_step(p, start + t))
        if p.byte(0x0A7B):
            commands.append((t, p.byte(0x0A7B), player_visit(p)))
    p.d = 0
    p.run(0x009C5D)
    if p.word(0xD2) != 14 or p.byte(0x1F24):
        raise ValueError("Expected reload after the last pad dispatch")
    return samples, commands


class WeaponRequests:
    """Observe calls without replacing the palette producer or staging list."""

    def __init__(self, cpu):
        self.p = cpu
        self.visits = []

    def __contains__(self, pc):
        if pc in (0x01804A, 0x00872F):
            p = self.p
            self.visits.append((pc, p.d, p.db, p.m, p.ix, p.x, p.y))
        return pc == 0x009FE5


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA image")
class X3GauntletTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.events = pads(cls.image)

    def test_all_eight_routes_and_the_two_signs_of_each_displacement(self):
        for slot, (index, x, y, cp, selector) in PADS.items():
            event = self.events[slot]
            self.assertEqual((event.index, event.x, event.y, event.match, event.flags), (index, x, y, 0, 4))
            for start in (0, 255):
                p = Probe(self.image, db=6)
                samples, commands = transfer(p, event, start=start)
                self.assertEqual(commands, [(1, 0x9E, 0x041E), (26, 0x9C, 0x001C)])
                for t, state in enumerate(samples):
                    phase = 0 if t == 0 else 2 if t == 1 else 4 if t < 26 else 6
                    size = max(0, min(24, t - 2))
                    countdown = 50 - t if t >= 26 else 0
                    command = {1: 0x9E, 26: 0x9C}.get(t, 0)
                    # On the handoff to 6 and again at zero the previous write stands.
                    last = t - int(t in (26, 50))
                    distance = min(max(0, last - 2), 24)
                    dx = 2 if not t else -distance if (start + last) & 1 else distance
                    route = (128, cp, selector) if t == 50 else (0, 1, 0)
                    self.assertEqual(state, (phase, size, countdown, command, x + dx, y - int(not t), *route),
                                     (slot, start, t))
                self.assertEqual((p.word(ITEM), p.word(ITEM + 32), p.word(0x1E6E), p.word(0x1E70)),
                                 (0x0101, 0xD846, x - 128, x - 128))
                self.assertEqual((p.m, p.ix, p.db, p.d, p.byte(0x1FAE)), (8, 8, 6, 0, 12))

    def test_completion_before_initialization_or_after_and_player_lock(self):
        for slot, event in self.events.items():
            bit = 1 << (slot - 1)
            p = prepare_pad(Probe(self.image, db=6), event, done=bit)
            pad_step(p, 0)
            self.assertIn(0x02D928, p.trace)
            self.assertEqual((p.word(ITEM), p.byte(0x1FDA)), (0, bit))
            p = prepare_pad(Probe(self.image, db=6), event, done=bit ^ 255)
            pad_step(p, 0)
            self.assertEqual(p.word(ITEM), 0x0101)
            for mask, lock in ((255, 0), (bit ^ 255, 1), (bit ^ 255, 128)):
                p.put(0x1FDA, mask)
                p.put(0x0A60, lock)
                self.assertEqual(pad_step(p, 1)[0], 0)
                self.assertEqual(p.word(ITEM), 0x0101)
                self.assertNotIn(0x04CC5C, p.trace)
            p.put(0x0A60, 0)
            self.assertEqual(pad_step(p, 2)[:4], (2, 0, 0, 0x9E))
            self.assertIn(0x04CC5C, p.trace)

    def test_contact_boundaries_and_floor_delay_after_centering(self):
        event = self.events[3]
        for x in (-9, -8, 0, 8, 9):
            for y in (-34, -33, 0, 35, 36):
                p = prepare_pad(Probe(self.image, db=6), event, x=x, y=y)
                p.put(0x0A03, 0)
                pad_step(p, 0)
                p.put(0x09DC, 0x35)
                p.put(0x09DF, 0xEA)
                result = pad_step(p, 1)
                hit = -8 <= x <= 8 and -33 <= y <= 35
                self.assertEqual(0x04D1CA in p.trace, hit)
                self.assertEqual(result[0], 2 if hit else 0)
                self.assertEqual(result[4:6], (event.x, event.y) if hit else (event.x + x, event.y + y))
                self.assertEqual((p.byte(0x09DC), p.byte(0x09DF)), (0x35, 0xEA))
                if not hit:
                    self.assertFalse(p.p & C)
                    continue
                widths = {i.bus: (i.m, i.x) for i in p.executed.values()}
                self.assertEqual((widths[0x04CC5C], widths[0x01EC23]), ((8, 16), (8, 16)))
                self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, ITEM))
                p.put(0x1FDA, 255)
                p.put(0x0A60, 128)
                for floor in (0, 1, 2, 251, 4):
                    p.put(0x0A03, floor)
                    self.assertEqual(pad_step(p, 2)[0], 4 if floor == 4 else 2)
                    self.assertNotIn(0x04CC5C, p.trace)
                p.put(0x0A07, 255)
                p.put(0x09E6, 123)
                for t in range(3, 27):
                    pad_step(p, t)
                self.assertEqual((p.byte(0x0A07), p.byte(0x09E6)), (0, 0))

    def test_hp_preempts_short_reload_and_transition_sign_selects_countdown(self):
        for hp, route, expected in ((0, 128, 6), (16, 0, 4), (16, 127, 8), (16, 128, 14), (16, 255, 14)):
            p = prepare_pad(Probe(self.image, db=6), self.events[4])
            p.put(0x09FF, hp)
            p.put(0x1F36, route)
            p.put(0xD3, 4)
            p.run(0x009C5D)
            self.assertEqual((p.byte(0xD2), p.byte(0xD3)), (expected, 4))
            self.assertEqual(p.word(0xD6), {6: 0xF0, 8: 0x01E0}.get(expected, 0))
            self.assertEqual(0x009C7B in p.trace, bool(hp))

    def test_weapon_restore_two_keys_and_nonzero_transfer_lists(self):
        for weapon, count in enumerate((0, 6, 2, 4, 2, 3, 3, 2, 5, 2)):
            offset = weapon * 2
            for flag in ((0, 1, 255) if offset == 0x12 else (1,)):
                p = Probe(self.image, db=6)
                saved = (20, offset, 3, 2, 4, flag)
                for a, v in zip(SAVED, saved, strict=True):
                    p.put(a, v)
                p.put(0x7FBE06, 0xA5)
                p.run(0x009F41, stop=(0x009F6B,))
                self.assertEqual(tuple(p.byte(0x7FBE00 + j) for j in range(7)), (*saved, 0xA5))
                p.run(0x008841, limit=15000)
                self.assertFalse(any(p.byte(a) for a in SAVED))
                # Supply the post-loader $1F23 and empty output queues.
                p.put(0x1F23, 4)
                requests = WeaponRequests(p)
                p.run(0x009F96, stop=requests, limit=3000)
                self.assertEqual(p.pc, 0x009FE5)
                restore = offset == 0x12 and bool(flag)
                self.assertEqual(0x009FB1 in p.trace, restore)
                extra = (3, 2, 4, 6) if restore else (0, 0, 0, 0)
                self.assertEqual(tuple(p.byte(a) for a in SAVED), (20, offset, *extra))
                self.assertEqual(requests.visits, [(0x01804A, 0, 6, 8, 8, 0x30, offset + 0x40),
                                                   (0x00872F, 0, 6, 8, 8, 0x80, offset + 0x3E)] if offset else [])
                self.assertEqual((p.byte(0x1F23), p.byte(0xA1), p.byte(0xA4), p.byte(0x1F38)),
                                 (0 if offset else 4, int(bool(offset)), count * 8, 0))
                self.assertTrue(p.p & Z)


if __name__ == "__main__":
    unittest.main()
