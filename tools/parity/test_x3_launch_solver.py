"""Execute the shared launch search with explicit Mode 7 and divider results.

X3 has the service and the 65 pairs, with no exact 24-bit operand found.
X1 and X2 controls exercise listed allocation and launch sites independently.
The fixtures supply completed arithmetic, not peripheral timing or a game loop.
"""
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe, C, N, V

# (entry, coefficients, first instruction that forms the row index)
SERVICES = {
    "X1": (0x84ACB4, 0x86BBD7, 0x84ADEB),
    "X2": (0x0481C1, 0x06B332, 0x0482E0),
    "X3": (0x04DE22, 0x06B55E, 0x04DF41),
}
ACTOR, SHOT = 0x0D18, 0x1318
ACL = "XSharp.Tests/Fixtures/X2/aclanda-aim.csv"
# Inputs from the X2WireSpongeProjectileTests and X2ScramblerReviewTests theories.
SEEDS = ((0, 0), (48, 0), (-48, 0), (-19, -60), (100, 90), (160, 0),
         (10, -300), (50, 256))
DIVES = ((0, 0, 0), (64, 64, 0), (-64, 64, 0), (384, 64, 383),
         (384, 64, 384), (-384, 64, -384), (-384, 64, -385))


def signed(value, width=16):
    sign = 1 << (width - 1)
    return (value ^ sign) - sign


class LaunchProbe(Probe):
    """Return arithmetic results only after the solver's exact port sequences."""
    def __init__(self, image, game, **kwargs):
        entry, data, helper = SERVICES[game]
        super().__init__(image, db=data >> 16, **kwargs)
        self.entry, self.data, self.helper = entry, data, helper
        self.products, self.quotients, self.rows = [], [], []

    def byte(self, addr):
        if addr == (self.db << 16 | 0x2134):
            ports, values = zip(*self.writes[-4:])
            if tuple(a & 65535 for a in ports) != (0x211B, 0x211B, 0x211C, 0x211C):
                raise AssertionError("Unexpected Mode 7 multiplication request")
            lo, hi, zero, scale = values
            if zero or any(a >> 16 != self.db for a in ports):
                raise AssertionError("Unexpected latch order or DBR")
            factor = signed(lo | hi << 8)
            result = factor * signed(scale, 8)
            self.products.append((factor, signed(scale, 8), result >> 8))
            self.put(0x2134, result, 3)
            if self.trace[-1] == self.helper + 0x21:
                if self.x % 4 or self.x > 256:
                    raise AssertionError("Direction index outside the 65 launch pairs")
                self.rows.append(self.x // 4)
        if addr == (self.db << 16 | 0x4214):
            ports, values = zip(*self.writes[-3:])
            if tuple(a - (self.db << 16) for a in ports) != (0x4204, 0x4205, 0x4206):
                raise AssertionError("Unexpected division request")
            lo, hi, divisor = values
            if divisor != 64 or any(self.image[asm.offset(t)] != 0xEA for t in self.trace[-9:-1]):
                raise AssertionError("Expected division by 64 and eight NOPs")
            speed = lo | hi << 8
            self.quotients.append((speed, speed // divisor))
            self.put(0x4214, speed // divisor, 2)
        return super().byte(addr)

    def pair(self, addr):
        return signed(self.word(addr)), signed(self.word(addr + 2))


def solve(image, dx, dy, speed, game="X3", *, m=16, ix=16, x=0x1400, y=0x0600):
    """Integer deltas are target minus launch, positive Y down. Return the full probe."""
    p = LaunchProbe(image, game, d=ACTOR, m=m, ix=ix, x=0xBADC, y=0xABEF, p=C | N | V)
    for i, value in enumerate((x + dx, y + dy, x, y, speed)):
        p.put(2 * i, value, 2)
    p.run(p.entry, limit=6000)
    return p


def on_actor(image, dx, dy, *, offset=None):
    """X2 seed launch through velocity installation, or Scrambler through tether."""
    d = SHOT if offset is None else ACTOR
    p = LaunchProbe(image, "X2", d=d)
    for a, v in ((d + 5, 1024), (d + 8, 512), (0x09DD, 1024 + dx), (0x09E0, 512 + dy)):
        p.put(a, v, 2)
    if offset is None:
        p.run(0x03DA5F, stop=(0x03DAA2,), limit=5000)
    else:
        p.put(d + 0x31, 1024 - offset, 2)
        p.run(0x02B2FC, limit=5000)
    return p


def head_shots(image):
    """X2 marker to successful Aclanda installation, before the $13 request."""
    with (asm.ROOT / ACL).open(encoding="utf-8-sig", newline="") as f:
        records = list(csv.reader(f))[1:]
    for record in records:
        row = tuple(map(int, record))
        case, facing, x, y, sx, sy, speed, vx, vy = row
        p = LaunchProbe(image, "X2", d=ACTOR)
        for a, value in ((ACTOR + 5, 5784), (ACTOR + 8, 120), (0x09DD, x), (0x09E0, y)):
            p.put(a, value, 2)
        p.put(ACTOR + 15, 0x80)
        p.put(ACTOR + 17, facing * 64)
        p.run(0x29B29D, stop=(0x29B303,), limit=5000)
        yield row, p


def launch_controls(image):
    """X2 actors. Return output pairs in each caller's units, before motion."""
    for label, requests, speed in (("seed", SEEDS, 0x600), ("dive", DIVES, 0x680)):
        for i, request in enumerate(requests, 1):
            dx, dy = request[:2]
            offset = request[2] if label == "dive" else None
            p = on_actor(image, dx, dy, offset=offset)
            vx, up = p.pair(p.d + 26)
            yield dict(family=label, case=i, target_x=1024 + dx, target_y=512 + dy,
                       source_x=1024, source_y=512, offset=offset or 0, speed=speed,
                       vx=vx, vy=-up if label == "dive" else up,
                       row=p.rows[-1], path=tuple(p.rows))
    for record, p in head_shots(image):
        case, _, x, y, sx, sy, speed, _, _ = record
        vx, vy = p.pair(SHOT + 26)
        yield dict(family="head", case=case, target_x=x, target_y=y,
                   source_x=sx, source_y=sy, offset=0, speed=speed,
                   vx=vx, vy=vy, row=p.rows[-1], path=tuple(p.rows))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class LaunchSearch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def assert_service_layout(self, image, game):
        entry, data, helper = SERVICES[game]
        self.assertEqual(asm.read(image, data, 260), asm.read(self.image, 0x06B55E, 260))
        # X1 interposes another entry before the direction reader. Compare the
        # two reviewed spans, checking each relocation operand independently.
        lhs = asm.read(image, entry, 0x11F) + asm.read(image, helper, 82)
        rhs = asm.read(self.image, 0x04DE22, 369)
        operands = {0xDE6A: helper, 0xDE6D: entry + 0xB7, 0xDE74: entry + 0x96,
                    0xDE81: helper, 0xDE84: entry + 0xB7, 0xDE8B: entry + 0x96,
                    0xDEA4: helper, 0xDF4E: data, 0xDF54: data + 1,
                    0xDF6F: data + 2, 0xDF75: data + 3}
        begin = 0
        for pc, address in operands.items():
            at = pc + 1 - 0xDE22
            self.assertEqual(lhs[begin:at], rhs[begin:at])
            self.assertEqual(int.from_bytes(lhs[at:at+2], "little"), address & 65535)
            begin = at + 2
        self.assertEqual(lhs[begin:], rhs[begin:])

    def test_no_exact_long_operand_or_banked_call_to_x3_entry(self):
        for bank in (4, 0x84):
            self.assertNotIn(bytes((0x22, 0xDE, bank)), self.image)
        bank4 = asm.read(self.image, 0x048000, 0x8000)
        for opcode in (0x20, 0x4C):
            self.assertNotIn(bytes((opcode, 0x22, 0xDE)), bank4)
        # All three local $DE22 byte pairs instead span JSL $02D8DE.
        self.assertEqual(bank4.count(b"\x22\xDE"), 3)
        self.assertEqual(bank4.count(b"\x22\xDE\xD8\x02"), 3)

    def test_all_search_rows_and_no_recheck_of_the_even_output(self):
        # Artificial speed $0CC0 separates every horizontal threshold at dy=0.
        base = SERVICES["X3"][1]

        def velocity(i):
            return tuple(int.from_bytes(asm.read(self.image, base + 4 * i + k, 2),
                                        "little") * 102 >> 8 for k in (0, 2))

        def threshold(i):
            x, y = velocity(i)
            return x * (2 * (y // 64)) >> 8

        dxs = [0] + [threshold(i) + 1 for i in range(63, 1, -2)] + [threshold(0) + 1]
        self.assertEqual((len(dxs), dxs[-4:]), (33, [641, 642, 643, 649]))
        visited = set()
        for dx, final in zip(dxs, range(64, -1, -2)):
            p = solve(self.image, dx, 0, 0xCC0)
            visited.update(p.rows)
            self.assertEqual(p.pair(0), velocity(final), dx)
            self.assertEqual((p.rows[0], p.rows[-1]), (0, final))
            self.assertEqual(len(p.quotients), 6 if final else 1)
            self.assertEqual(len(p.products), 20 if final else 3)
            self.assertEqual([v for v, q in p.quotients],
                             [velocity(i)[1] for i in (p.rows[:-1] or p.rows)])
            self.assertEqual(p.x, 4 * final & 255)
        self.assertEqual(visited, set(range(65)) - {1})

    def test_pair_zero_fallback_boundary_and_restoration_at_all_widths(self):
        for m, ix in ((8, 8), (16, 8), (16, 16), (8, 16)):
            for dx, path, result in (
                (135, [0, 33, 17, 9, 5, 7, 8], (974, 1187)),
                (136, [0], (1086, 1086)),
                (-136, [0], (-1086, 1086)),
                (0, [0, 33, 49, 57, 61, 63, 64], (0, 1536)),
            ):
                p = solve(self.image, dx, 0, 0x61F, m=m, ix=ix)
                self.assertEqual((p.rows, p.pair(0)), (path, result))
                self.assertEqual(p.products[:3], [(5792, 48, 1086)] * 2 + [(1086, 32, 135)])
                self.assertEqual((p.d, p.db, p.s, p.pc), (ACTOR, 6, 0x1FF, 0x04DEB7))
                self.assertEqual((p.m, p.ix, p.p & 0xCF, p.y), (m, ix, C | N | V, 0xEF))
                self.assertEqual(p.word(0x10), 0xFF00 | ((path[-1] - 1) & 255))
                self.assertEqual((p.word(8), p.word(10), p.word(18)), (48, abs(dx), int(dx < 0)))

    def test_height_clamp_swap_overflow_and_signed_time(self):
        p = solve(self.image, -19, -60, 1536, x=5, y=10)
        self.assertEqual((p.word(10), p.word(12), p.word(14), p.word(18)), (19, 60, 0x3C00, 1))
        self.assertEqual(p.pair(0), (-150, 1528))
        for dy in (-255, -256, -300, -32768, 32767):
            p = solve(self.image, -32768, dy, 1536)
            self.assertEqual((p.word(10), p.word(12), p.word(14), p.word(18)), (32768, 255, 0xFF00, 1))
            self.assertEqual((p.word(26), p.pair(0)), (1, (0, 1536)))
            self.assertIn(0x04DF16, p.trace)
            self.assertNotIn(0x04DEB8, p.trace)
        p = solve(self.image, 50, 256, 1536)
        self.assertEqual((p.word(12), p.word(14), p.word(18), p.pair(0)), (256, 1, 256, (262, 1513)))
        p = solve(self.image, 1, 255, 0xFE0)
        self.assertEqual(p.branch_results[0x04DEEC], 3)  # both ordinary and 16-bit carry exits
        self.assertEqual((p.word(20), p.products[-3]), (140, (49, -116, -23)))
        self.assertEqual((p.rows[-1], p.pair(0)), (64, (0, 4064)))
        # Outside the normal magnitude domain. The scale byte is signed.
        p = solve(self.image, 0, 255, 0x1000)
        self.assertEqual(p.branch_results[0x04DF02], 2)
        self.assertEqual((p.word(20), p.pair(0)), (1921, (0, -4096)))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA")
    def test_x1_dig_labour_pickaxe_allocation_and_both_origins(self):
        image = asm.load_game("X1")
        self.assert_service_layout(image, "X1")
        for facing, origin, velocity in ((0, 280, (262, 1513)), (64, 320, (37, 1535))):
            p = LaunchProbe(image, "X1", d=0x0E68)
            for a, v in ((p.d + 5, 300), (p.d + 8, 256), (0x0BAD, 328), (0x0BB0, 244)):
                p.put(a, v, 2)
            p.put(p.d + 17, facing)
            p.run(0x83CEE4, limit=5000)
            direct = solve(self.image, 328 - origin, 0, 1536, m=8, ix=8)
            self.assertIn(0x84ACB4, p.trace)
            self.assertEqual((p.word(0x142D), p.word(0x1430)), (origin, 244))
            self.assertEqual((p.word(0x1434), p.byte(p.d + 51)), (0x0E68, 40))
            self.assertEqual(p.pair(0x1442), velocity)
            self.assertEqual((p.rows, p.products, velocity), (direct.rows, direct.products, direct.pair(0)))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_x2_seed_launch_and_first_motion(self):
        image = asm.load_game("X2")
        self.assert_service_layout(image, "X2")
        expected = [(0, 1536), (262, 1513), (-262, 1513), (-150, 1528),
                    (445, 1469), (1086, 1086), (0, 1536), (262, 1513)]
        for (dx, dy), (vx, vy) in zip(SEEDS, expected):
            p = on_actor(image, dx, dy)
            direct = solve(self.image, dx, dy, 1536, ix=8)
            self.assertEqual((p.pc, p.a & 255), (0x03DAA2, 0x73))
            self.assertEqual(p.pair(SHOT + 26), (vx, vy))
            self.assertEqual((p.rows, p.products, p.pair(SHOT + 26)),
                             (direct.rows, direct.products, direct.pair(0)))
            # Separate motion slice, excluding the request service.
            p.run(0x03DAA6, stop=(0x03DAAE,))
            self.assertEqual(p.pair(SHOT + 26), (vx, vy - 64))
            self.assertEqual((p.word(SHOT + 5) << 8) | p.byte(SHOT + 4), 1024 * 256 + vx)
            self.assertEqual((p.word(SHOT + 8) << 8) | p.byte(SHOT + 7), 512 * 256 - vy + 64)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_x2_scrambler_negation_and_asymmetric_tether(self):
        image = asm.load_game("X2")
        expected = [(0, -1664), (284, -1639), (-284, -1639), (1176, -1176),
                    (-1176, -1176), (-1176, -1176), (1176, -1176)]
        for (dx, dy, offset), velocity in zip(DIVES, expected):
            p = on_actor(image, dx, dy, offset=offset)
            direct = solve(self.image, dx, dy, 1664, ix=8)
            self.assertEqual((p.rows, p.pair(0)), (direct.rows, direct.pair(0)))
            self.assertEqual(p.pair(ACTOR + 26), velocity)
            self.assertEqual((p.byte(ACTOR + 3), p.word(ACTOR + 30)), (4, 64))
            self.assertEqual((p.word(ACTOR + 5), p.word(ACTOR + 8)), (1024, 512))
            p.run(0x02B33E, stop=(0x02B344,))
            self.assertEqual(p.pair(ACTOR + 26), (velocity[0], velocity[1] + 64))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_x2_aclanda_head_real_allocator_and_fifty_native_launches(self):
        image = asm.load_game("X2")
        cases = []
        for row, p in head_shots(image):
            case, facing, x, y, sx, sy, speed, vx, vy = row
            cases.append(case)
            self.assertEqual((p.pc, p.x, p.ix, p.m), (0x29B303, SHOT, 16, 8))
            self.assertEqual((p.byte(SHOT), p.word(SHOT + 10), p.byte(SHOT + 17)), (1, 0x0429, facing * 64))
            self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8), p.word(8)), (sx, sy, speed >> 5))
            self.assertEqual((speed, p.pair(SHOT + 26)), (0x580, (vx, vy)), case)
            self.assertIn(0x0481C1, p.trace)
            self.assertEqual(p.trace.count(0x00DB1C), 1)
        self.assertEqual(cases, list(range(1, 51)))


if __name__ == "__main__":
    unittest.main()
