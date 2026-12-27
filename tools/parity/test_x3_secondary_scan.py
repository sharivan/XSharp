"""X3 USA weapon and auxiliary ordering under the two reads of $1F35.

The supplied hurt reaction uses a flat X3/01 foreground. Count admitted player
updates through the actor passes, ending before $00:DA08. No emulated NMI, PPU
or scene clock. A short branch supplies a release. The longer branch charges
by held controller bits and releases through X's own weapon logic.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe
from test_x3_frost_scan import ARM, D, SLOTS, charged, tick

AUX = range(0x0B48, 0x0CC8, 32)
BODY = AUX[0]
MODES = {"idle": (0, False), "launch": (0, True), "last": (8, True), "full": (9, True)}
FIRST = 21
ORDER = (0x00DB9F, 0x00DC06, 0x00DBC1, 0x00DC23, 0x00DC59, 0x00DAA0, 0x00DCC0, 0x00D9D8,
         0x01BAEA, 0x018671)


def _recover(image, enhanced):
    """Supply a raw damage unit count and action $0E/00. Leave the recovery to X."""
    p = charged(image)
    p.put(D + 0x59, 0)
    p.put(0x1FD1, 6)  # body and arms
    p.put(0x1FD7, 0x40 if enhanced else 0)
    p.put(0, 8)
    p.run(0x04CE3C)
    if (p.byte(0), p.byte(0x1FFF)) != (4, 0x20 if enhanced else 0x80):
        raise AssertionError("Expected a pending request from the real damage helper")
    p.put(D + 2, 0x0E, 2)
    p.put(D + 0x69, 0x40)
    for t in range(FIRST + 1):
        tick(p, t)
        if t < FIRST and (p.word(BODY) or 0x0487FA in p.trace):
            raise AssertionError("Barrier allocated before recovery")
    expected = [0x048691, 0x0487FA, 0x02D873, 0x00DC06, 0x00DC4C, 0x00F8C9, 0x018671]
    if [pc for pc in p.trace if pc in expected] != expected:
        raise AssertionError("Missing or reordered hurt recovery and barrier dispatch")
    if (p.word(BODY), p.byte(BODY + 10), p.word(D + 5), p.word(D + 8)) != (0x01FF, 4, 2484, 1439):
        raise AssertionError("Unexpected barrier or post-recovery position")
    return p


def _row(p, t):
    """Post-pass barrier state. Visible means eligibility for submission, bit 7."""
    active = [slot for slot in SLOTS if p.byte(slot)]
    if active and (len(active) != 1 or p.word(active[0] + 10) != 22):
        raise AssertionError("A weapon other than the charged shield is active")
    return [t, len(active), p.byte(0x1FFF), p.byte(BODY + 2), p.word(BODY + 26),
            p.byte(BODY + 28), p.byte(BODY + 14) >> 7, p.word(BODY + 20),
            p.byte(BODY + 19), sum(not p.word(s) for s in SLOTS)]


def _finish(p, rows, release, slot):
    """Check first/last admission, the exact order on release and the next two visits."""
    for t in range(release, release + 3):
        tick(p, FIRST + t)
        active = slot is not None
        if p.byte(0x1F35) != int(active) or p.word(0x1FC7) != (0xD900 if active else 0x5C00):
            raise AssertionError("Unexpected ordering byte or Frost Shield energy")
        if active and p.word(slot) != 0x0201:
            raise AssertionError("The weapon did not occupy the predicted slot")
        before = [0x00DB9F, 0x00DC06, 0x018671]
        middle = [0x00DC59, 0x00DAA0, 0x00DCC0, 0x00D9D8]
        if not active:
            expected = before + middle
        elif t == release:
            expected = [0x00DB9F, 0x01BAEA, 0x00DC06, 0x018671] + middle + before
        else:
            expected = middle + before
        if [pc for pc in p.trace if pc in ORDER] != expected:
            raise AssertionError("Weapon, auxiliary or intervening walker out of order")
        writes = [v for a, v in p.writes if a & 65535 == BODY + 26]
        life = rows[-1][4]
        visits = 2 if active and t == release else 1
        if writes != [(life - i) & 255 for i in range(1, visits + 1)]:
            raise AssertionError("Unexpected low byte writes to the lifetime")
        rows.append(_row(p, t))
    return rows


def barrier_runs(image):
    """Ten windows. t0 is the recovery update. Release on t10 or t148.

    The short controls reserve synthetic high bytes at t10, enough to occupy
    the word allocator without admitting actors. The long runs start with
    Shot already held and no fresh edge. The selector and energy are supplied.
    """
    windows = {}
    for kind, enhanced in (("normal", False), ("enhanced", True)):
        base = _recover(image, enhanced)
        p = deepcopy(base)
        prefix = [_row(p, 0)]
        for t in range(1, 10):
            tick(p, FIRST + t)
            prefix.append(_row(p, t))
        for case, (busy, request) in MODES.items():
            q = deepcopy(p)
            for slot in SLOTS[:busy]:
                q.put(slot + 1, 1)
            if request:
                q.put(D + 0x59, 4)
            accepted = SLOTS[busy] if request and busy < len(SLOTS) else None
            windows[kind + "_" + case] = _finish(q, prefix.copy(), 10, accepted)

        rows = [_row(base, 0)]
        base.put(D + 0x3B, 0)
        for t in range(1, 148):
            base.put(D + 0x37, 0x40)
            tick(base, FIRST + t)
            rows.append(_row(base, t))
        if (base.byte(D + 0x57), base.byte(D + 0x58), base.byte(D + 0x59)) != (146, 8, 0):
            raise AssertionError("Charge did not reach the final phase")
        base.put(D + 0x37, 0)
        windows[kind + "_held"] = _finish(base, rows, 148, ARM)
    return windows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3SecondaryScanTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_hurt_recovery_charge_release_and_weapon_pool_capacity(self):
        for key, rows in barrier_runs(self.image).items():
            with self.subTest(key=key):
                enhanced = key.startswith("enhanced")
                active = not key.endswith(("_idle", "_full"))
                release = 148 if key.endswith("_held") else 10
                self.assertEqual(len(rows), release + 3)
                for t, count, flags, phase, life, flicker, visible, script, delay, free in rows:
                    extra = int(t >= release and active)
                    age = max(0, t - 8) + extra
                    self.assertEqual((flags, phase), (0x30 if enhanced else 0xC0,
                                                      (4 if enhanced else 2) if t >= 8 else 0))
                    self.assertEqual((count, life, flicker, visible),
                                     (extra, 300 - age, 3 - age % 3, int(age % 3 == 0)))
                    if t == release:
                        self.assertEqual(free, 0 if key.endswith(("_last", "_full")) else 9 - extra)
                        expected = (0xD875 if enhanced else 0xD867) if t == 10 else (
                            0xD87B if enhanced else 0xD86D)
                        self.assertEqual((script, delay), (expected, 3 - extra))

    def test_remaining_life_of_two_expires_inside_the_second_scan(self):
        # Shorten only the lifetime. The phase and all animation fields are real.
        p = _recover(self.image, False)
        for t in range(1, 10):
            tick(p, FIRST + t)
        p.put(BODY + 26, 2, 2)
        for requested in (False, True):
            q = deepcopy(p)
            q.put(D + 0x59, 4 if requested else 0)
            tick(q, FIRST + 10)
            self.assertEqual(q.trace.count(0x0186FA), 1 + requested)
            self.assertEqual([v for a, v in q.writes if a & 65535 == BODY + 26],
                             [1, 0] if requested else [1])
            self.assertEqual((q.word(BODY), q.word(BODY + 26), q.byte(0x1FFF)),
                             (0, 0, 0) if requested else (0x01FF, 1, 0xC0))
            self.assertEqual(0x018725 in q.trace, requested)
            self.assertEqual(0x02D928 in q.trace, requested)

    def test_orders_for_both_scan_modes_and_each_static_ordering_value(self):
        for mode in (0, 1, 128):
            for late in (0, 1, 255):
                for status in (0, 1, 0x80, 0xFF):
                    with self.subTest(mode=mode, late=late, status=status):
                        p = Probe(self.image, d=0x1234, db=6)
                        for address, value in ((0x09FF, 16), (0x1FFF, 0xC0), (0x1F25, mode),
                                               (0x1F35, late), (BODY, status), (BODY + 10, 4)):
                            p.put(address, value)
                        p.run(0x00D98F, stop=(0x00D9F7,), limit=1600)
                        call = bool(status and (not mode or status >= 128))
                        pair = [0x00DBC1, 0x00DC23] if mode else [0x00DB9F, 0x00DC06]
                        if call:
                            pair.append(0x018671)
                        others = [0x00DC59, 0x00DAA0, 0x00DCC0, 0x00D9D8]
                        self.assertEqual([pc for pc in p.trace if pc in ORDER],
                                         others + pair if late else pair + others)
                        self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, 0x0CA8 if late else 0x1098))
                        self.assertEqual(p.trace.count(0x00DC2B if mode else 0x00DC0E), 12)
                        self.assertEqual(p.byte(BODY + 1), int(call))

    def test_final_retirement_cannot_cancel_the_already_selected_late_pair(self):
        # Supply the final Frost retirement state and one live auxiliary record.
        p = Probe(self.image, db=6)
        for address, value in ((0x09FF, 16), (0x1FFF, 0xC0), (BODY, 255), (BODY + 10, 4),
                               (ARM, 1), (ARM + 1, 10), (ARM + 2, 1), (ARM + 10, 22),
                               (0x0A0D, 1), (0x0A55, 1), (0x1F35, 1)):
            p.put(address, value)
        p.run(0x00D98F, stop=(0x00D9F7,), limit=1600)
        expected = [0x00D9D8, 0x00DB9F, 0x01BD3C, 0x00DC06, 0x018671]
        self.assertEqual([pc for pc in p.trace if pc in expected], expected)
        self.assertEqual((p.word(ARM), p.byte(0x1F35), p.word(BODY)), (0, 0, 0x01FF))
        p.run(0x00D98F, stop=(0x00D9F7,), limit=1600)
        self.assertEqual([pc for pc in p.trace if pc in expected], [0x00DB9F, 0x00DC06, 0x018671, 0x00D9D8])

    def test_gated_scan_uses_prior_submission_without_a_positive_controller_call(self):
        # Synthetic records straddling both inclusive edges of the camera margin.
        p = Probe(self.image, db=6, p=V)
        records = [(0, 0xFE, 0, 0), (1, 0x7F, 0, 0), (2, 0x80, -33, 0), (2, 0x80, -32, 0),
                   (1, 0x80, 287, 0), (1, 0x80, 288, 0), (1, 0x80, 0, -32), (1, 0x80, 0, -33),
                   (1, 0x80, 0, 255), (1, 0x80, 0, 256), (1, 0x80, 0, 0), (0x80, 0x81, 0, 0)]
        for slot, (status, prior, x, y) in zip(AUX, records, strict=True):
            p.put(slot, status)
            p.put(slot + 5, x & 65535, 2)
            p.put(slot + 8, y & 65535, 2)
            p.put(slot + 10, 4)
            p.put(slot + 14, prior)
        p.put(0x09FF, 16)
        p.put(0x1FFF, 0xC0)
        p.run(0x00DC23)
        self.assertEqual((p.pc, p.m, p.ix, p.db, p.a, p.d), (0x00DC4B, 8, 8, 6, 0x0CC8, 0x0CA8))
        self.assertEqual(p.p & (C | Z | V | N), C | Z)
        self.assertEqual((p.trace.count(0x00DC4C), p.trace.count(0x02D636)), (1, 10))
        self.assertEqual([p.byte(s + 1) for s in AUX], [0] * 11 + [1])
        self.assertEqual([p.byte(s + 14) for s in AUX],
                         [254, 127, 0, 129, 129, 0, 129, 0, 129, 0, 129, 129])

    def test_all_eleven_directory_indices_stop_at_long_callees(self):
        # This is a selector test, independent of which IDs have live producers.
        bridges = [0xF8BA, 0xF8BF, 0xF8C4, 0xF8C4, 0xF8C9] + [0xF8CE] * 3 + [0xF8D3] * 3
        targets = [0x0183A0, 0x0184C1, 0x0185FC, 0x0185FC, 0x018671] + [0x018851] * 3 + [0x02F263] * 3
        for i, bridge in enumerate(bridges):
            for bank in (0, 0x800000):
                p = Probe(self.image, db=6, d=BODY, p=C | V)
                p.put(BODY + 10, i)
                p.put(BODY + 14, 0x9F)
                p.run(bank + 0xDC4C, stop=targets)
                self.assertEqual((p.trace[-1], p.pc, p.d, p.db), (bank + bridge, targets[i], BODY, 6))
                self.assertEqual((p.m, p.ix, p.a, p.x, p.byte(BODY + 14)), (8, 8, 2 * i, 2 * i, 0x1F))
                self.assertEqual(p.p & (N | Z | C | V), V | (Z if i == 0 else 0))


if __name__ == "__main__":
    unittest.main()
