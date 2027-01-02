"""B66. Follow the Centipede chute, block field and all three scanners.

The long execution starts from the same checkpoint and controls as
test_x2_scanner_route. Only the explicit controls change the native state during play.
"""
from collections import Counter
import hashlib
import os
import struct
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from test_x2_scanner_route import ACTORS, buttons, play, route, world
from test_x2_slidame_contact import Watch, fork

OWNER = 0x1518
FIRST = 0x0D18
HEIGHT = 0x7FCD90
BUSY = 0x7FCDB6
TOTALS = (0, 1, 2, 1, 3, 4, 4, 4, 1, 4, 2, 5, 3, 3, 1, 1, 1, 1, 3,
          3, 4, 3, 2, 1, 4, 3, 3, 3, 1, 0, 2, 3, 2, 3, 0, 1, 2, 3)
REPLAY = __name__ == "__main__" and sys.argv[1:] == ["--replay"]


def six(seed):
    """$03:E985 calls $08:CB42 until the sixth distinct low nibble."""
    seen = []
    # The first seed below is live WRAM. A degenerate artificial seed can repeat forever.
    for draws in range(1, 65537):
        high = (seed * 3 >> 8) & 255
        seed = high << 8 | (high + seed) & 255
        value = seed & 15
        if value not in seen:
            seen.append(value)
            if len(seen) == 6:
                return tuple(seen), seed, draws
    raise ValueError("No sixth distinct candidate in a full word orbit")


def origin(camera, candidate):
    """Apply the unsigned 32-pixel grid, then the signed horizontal bounds."""
    x, y = camera
    left = ((x + 32 * candidate) & 0xFFE0) - 128
    if 0x1040 <= left < 0x14C1:
        return left + 16, (y - 64) & 0xFFE0
    return None


def block_slots(p):
    return tuple(d for d in ACTORS if p.byte(d) and p.byte(d + 10) == 0x41)


def projection(p):
    return (*world(p), p.byte(0x1F59), p.byte(0x09FF), p.word(0x09D6),
            sum(p.byte(HEIGHT + i) for i in range(38)), len(block_slots(p)))


class ColumnRules(unittest.TestCase):
    def test_bound_draws_for_every_initial_seed(self):
        # An arbitrary saved seed can enter a short cycle before finding
        # six values. The host must never wait forever in that case.
        counts = Counter()
        for seed in range(65536):
            states, picks = set(), set()
            while seed not in states:
                states.add(seed)
                high = (seed * 3 >> 8) & 255
                seed = high << 8 | (high + seed) & 255
                picks.add(seed & 15)
                if len(picks) == 6:
                    counts[len(states)] += 1
                    break
            else:
                counts[0] += 1
        self.assertEqual((counts[0], max(counts), counts[16]), (130, 16, 3))

    def test_first_rejection_and_aligned_bounds(self):
        self.assertEqual(six(35655), ((8, 13, 14, 2, 15, 4), 11444, 7))
        self.assertIsNone(origin((3991, 1536), 8))
        self.assertEqual(origin((3995, 1536), 12), (4240, 1472))
        self.assertEqual(origin((4288, 1536), 0), (4176, 1472))
        self.assertIsNone(origin((4287, 1536), 0))
        self.assertEqual(origin((5471, 1536), 0), (5328, 1472))
        self.assertIsNone(origin((5472, 1536), 0))
        with self.assertRaises(ValueError):
            six(0)


@unittest.skipUnless(REPLAY and os.environ.get("XSHARP_TEST_ROM_X2"), "Use --replay with X2 USA")
class ScannerBlocks(unittest.TestCase):
    def test_block_object_rows(self):
        import native_object_programs as objects
        import native_resource_streams as streams
        image = load_game("X2")
        cpu, _ = streams.probe("X2", image, 0x79)
        rows = objects.catalogue("X2", image)["scatter"][0x79]["rows"]
        self.assertEqual([(r["page"], r["units"]) for r in rows],
                         [(96, 64), (98, 64), (100, 4), (101, 4)])
        pixels = bytearray(82 * 32)
        source = 0x7F0000
        for row in rows:
            size = 16 * row["units"]
            start = 512 * (row["page"] - 96)
            pixels[start:start + size] = bytes(cpu.byte(source + i) for i in range(size))
            source += size
        table = int.from_bytes(read(image, 0x0D8000 + 3 * 0x77, 3), "little")
        coverage = []
        for frame in range(5):
            pose = int.from_bytes(read(image, table + 3 * frame, 3), "little")
            self.assertEqual(read(image, pose, 1)[0], 4)
            count = 0
            for quadrant in range(4):
                tile = read(image, pose + 4 + quadrant * 4, 1)[0]
                for delta in (0, 1, 16, 17):
                    for y in range(8):
                        p = (tile + delta) * 32 + 2 * y
                        count += (pixels[p] | pixels[p+1] | pixels[p+16] | pixels[p+17]).bit_count()
            coverage.append(count)
        self.assertEqual(coverage, [1000, 932, 794, 972, 1020])

    def test_checkpoint_alarms_columns_and_capture_gates(self):
        # Observe the live CPU. No scheduler visit occurs between the sample and the slot attempts.
        totals, writes, transfers, alarms = Counter(), [], [], []
        frames, first, running = {}, [], {}
        batch = []
        start = held = None
        trajectory = hashlib.sha256()
        scanners = hashlib.sha256()
        fractions = hashlib.sha256()
        protection = 0

        def observe(t, p):
            nonlocal start, held, protection
            # Same projection as X2CentipedeBlockStageTests. Skip the two
            # implementations' different READY descent windows.
            if t >= 36:
                if t in (164, 466, 802, 910, 1093, 1193, 2954, 3046):
                    protection = 60
                elif not 513 <= t <= 619:
                    protection = max(0, protection - 1)
                self.assertEqual(p.byte(0x0A43), protection, t)
                for slot, a in enumerate(ACTORS if t <= 1654 else ()):
                    if p.byte(a) and p.byte(a + 10) == 0x3D and p.byte(a + 1) == 2:
                        scanners.update(struct.pack("<H3B2H", t, slot, p.byte(a + 11), p.byte(a + 51),
                                                    p.word(a + 5), p.word(a + 8)))
                fractions.update(bytes((p.byte(0x09DC), p.byte(0x09DF))))
                blocks = sorted((p.word(a+5), p.word(a+8)) for a in block_slots(p))
                trajectory.update(struct.pack("<5H5B", *world(p), p.word(0x09D6), p.byte(0x09FF),
                                              p.byte(0x1F59), p.byte(0x1F57), p.byte(0x09CC), len(blocks)))
                for x, y in blocks:
                    trajectory.update(struct.pack("<HH", x, y))
            if t > 1654:
                return
            if t == 701:
                self.assertEqual(trajectory.hexdigest().upper(), "AC101234F1D683EB63010A8008B33E8364A7C623C34FC72AD96523E953C9E031")
            if t == 1138:
                self.assertEqual(p.byte(0x09D8 + 0x4F), 0)
            if t in (1162, 1163, 1195):
                self.assertEqual(p.word(0x09D8 + 0x1A), {1162: 376, 1163: -138 & 0xFFFF, 1195: 256}[t])
            if t == 0:
                self.assertEqual((p.byte(OWNER), p.word(OWNER + 10), p.byte(OWNER + 1)), (1, 21, 2))
                self.assertIn(0x03E944, p.trace)
            if t == 700:
                self.check_landing_dash(p)
            if t == 470:
                self.check_charge(p)
            if t == 617:
                held = fork(p)
            if t == 400:
                start = fork(p)
            if t == 384:
                self.assertEqual((world(p), p.word(FIRST + 10)), ((4096, 1727, 3968, 1536), 0x3D))
            if t == 1216:
                self.assertEqual((world(p)[0], p.byte(OWNER), block_slots(p)), (5337, 0, ()))
                self.assertEqual(tuple(p.byte(HEIGHT + i) for i in range(38)), TOTALS)
                self.assertFalse(any(p.byte(BUSY + i) for i in range(38)))
            if t <= 1216:
                self.assertEqual(0x03E938 in p.trace, not 512 <= t <= 618, t)
                self.assertEqual(0x03E9A8 in p.trace, 402 <= t < 1216 and not 512 <= t <= 618, t)
                if 411 <= t <= 433 or 510 <= t <= 618:
                    self.assertEqual(0x03CD6F in p.trace, not 511 <= t <= 617, t)
            if 401 <= t <= 652:
                frames[t] = projection(p)
                self.assertEqual(tuple(p.byte(a) for a in range(0x1F25, 0x1F2D)),
                                 (127 if 511 <= t < 618 else 0,) * 8, t)
            if t in (403, 434, 435):
                self.assertEqual((p.word(0x0D5D), p.word(0x0D60), p.byte(0x0D5A)),
                                 (4240, {403: 1484, 434: 1670, 435: 1676}[t], 4 if t == 435 else 0))
            if t in (447, 448, 449):
                slot = FIRST + 128
                self.assertEqual((p.byte(slot), p.byte(slot + 2)), {447: (1, 2), 448: (1, 6), 449: (0, 0)}[t])
                if t < 449:
                    self.assertEqual(tuple(p.byte(slot + i) for i in (17, 22, 23, 24)), (0x2B, 0x77, 0x84, 0x30))
            if t in (602, 953, 1555):
                self.assertEqual(p.byte(0x1F59), 1 if t < 1555 else 2)
            if 402 <= t <= 1216:
                for d in block_slots(p):
                    self.assertEqual((p.word(d+0x33), p.byte(d+0x36), p.word(d+0x1C)),
                                     (OWNER, 4, 0xFA00), (t, d))
            if 0x03E962 in p.trace:
                alarms.append((t, p.byte(OWNER+47)))
            if 0x2999FF in p.trace or 0x299A9B in p.trace:
                writes.append((t, p.byte(0x1F57)))
            for pc in MARKS.intersection(p.trace):
                totals[pc] += p.trace.count(pc)

            def watch(pc):
                if pc not in CHECKS:
                    return
                current = t + 1
                if pc == 0x03E985:
                    if current <= 412:
                        batch.append((p.word(0x1E5D), p.word(0x09D6)))
                        self.assertEqual(p.word(0x1E60), 1536)
                    running["six"] = six(p.word(0x09D6))
                    running["draws"] = 0
                elif pc == 0x03E988:
                    running["draws"] += 1
                elif pc == 0x03E9A8:
                    self.assertEqual((p.d, p.m, p.ix), (OWNER, 8, 8))
                    self.assertEqual((tuple(p.byte(OWNER+i) for i in range(39, 45)),
                                      p.word(0x09D6), running["draws"]), running["six"], current)
                elif pc == 0x03EA34:
                    self.assertEqual((p.d, p.m, p.ix, p.a & 255), (OWNER, 8, 16, 0x41))
                    pick = p.byte(OWNER+39+p.byte(OWNER+38))
                    camera = p.word(0x1E5D), p.word(0x1E60)
                    self.assertEqual((p.word(p.x+5), p.word(p.x+8)), origin(camera, pick), current)
                    if current <= 411:
                        first.append((current, p.word(p.x+5)))
                elif pc == 0x03CF26:
                    running["source"] = (p.x+0x2800, p.word(0x7E2800+p.x))
                elif pc == 0x03CF40:
                    self.assertEqual((p.m, p.ix, p.a), (16, 16, running["source"][1]))
                    transfers.append((current, running["source"][0], p.x+0x2800, p.a))

            if 400 <= t < 1216:
                p.trace = Watch(watch)
            elif t == 1216:
                p.trace = []

        MARKS = {0x03E938, 0x03E988, 0x03E9A8, 0x03EA34, 0x03CD6F, 0x03CF5F, 0x03CE7A,
                 0x03CF10, 0x03CDEC, 0x03E980, 0x03C330, 0x03C52B, 0x03C3CB}
        CHECKS = {0x03E985, 0x03E988, 0x03E9A8, 0x03EA34, 0x03CF26, 0x03CF40}
        _, jobs = route(load_game("X2"), 3065, observe)
        self.assertEqual(trajectory.hexdigest().upper(), "75D7BA915DF85D8363BBD5DE4BB26FCA2A73516F0C49AC02A98607900E5B74AD")
        self.assertEqual(fractions.hexdigest().upper(), "D8C16E46591A66A3410F46BC5D1FA20B5CAB26CD68F079AC7105F369E645104A")
        self.assertEqual(jobs, [(363, 12, 374), (1839, 18, 1856)])
        # Three later recovery stores clear an already zero alarm. They still execute.
        self.assertEqual(writes, [(186, 1), (227, 2), (259, 3), (260, 4),
                                  (315, 0), (356, 0), (388, 0), (389, 0)])
        self.assertEqual(alarms, [(187, 1), (228, 2), (260, 3), (261, 4)])
        self.assertEqual(batch, [(3991, 35655), (3995, 34362), (3998, 12857), (4002, 43624),
                                 (4005, 34609), (4009, 49928), (4012, 28551), (4016, 37429),
                                 (4019, 16566), (4023, 29823), (4026, 25956)])
        self.assertEqual(first, [(403, 4240), (407, 4272), (407, 4304), (408, 4208),
                                 (410, 4336), (411, 4368)])
        self.assertEqual(totals, {0x03E938: 1110, 0x03E988: 5050, 0x03E9A8: 707, 0x03EA34: 108,
                                  0x03CD6F: 3990, 0x03CF5F: 108, 0x03CE7A: 87, 0x03CF10: 418,
                                  0x03CDEC: 4, 0x03E980: 1, 0x03C330: 2, 0x03C52B: 2, 0x03C3CB: 1})
        self.assertEqual(transfers[0], (448, 0x9974, 0x8174, 275))
        self.assertEqual(frames[652], (4364, 1654, 4236, 1526, 1, 14, 59342, 13, 6))
        self.assertEqual([t for t, row in frames.items() if row[5] != frames.get(t-1, row)[5]], [435])
        self.check_release(held, frames)
        self.assertEqual(scanners.hexdigest().upper(), "4412D1656ADA0411615030DA7C60FFB1C84CA1BF0E55F3D869631DA6EBFE60F5")
        self.check_forks(start, frames)

    def check_landing_dash(self, landed):
        # The floor bit is already set, but $08:BB49 sees Fall until
        # the dispatch at $08:99B9. A later dash sees the Land action.
        d = 0x09D8
        self.assertEqual(landed.byte(d + 2), 8)
        for wait in (False, True):
            for keys in (0x100, 0x180, 0x8100, 0x8180):
                with self.subTest(wait=wait, keys=keys):
                    p = fork(landed)
                    if wait:
                        play(p, 0)
                    play(p, keys)
                    dash = wait and keys & 0x80
                    speed = 885 if dash else 376
                    if keys & 0x8000:
                        self.assertEqual((p.byte(d + 2), p.word(d + 26), p.word(d + 28)), (6, 0, 1363))
                        play(p, keys)
                    else:
                        self.assertEqual(p.byte(d + 2), 0x14 if dash else 4)
                    self.assertEqual((p.word(d + 26), p.word(d + 0x5C)), (speed, speed))
                    self.assertEqual(world(p)[0], 4520 if dash else 4518)

    def check_charge(self, before):
        # The first unlocked action updates the charge before restoring
        # the saved pose. It cannot emit a shot from the held action.
        for press, release in ((471, 625), (471, 560), (540, 625), (540, 580)):
            with self.subTest(press=press, release=release):
                p = fork(before)
                for t in range(471, 626):
                    play(p, buttons(t) | (0x4000 if press <= t < release else 0))
                    if t < 511:
                        continue
                    counter, phase = (40, 4) if press == 471 else (0, 0)
                    if t >= 619:
                        if release == 625:
                            counter += min(t, 624) - (618 if press == 471 else 619)
                            if press == 540:
                                phase = 2
                        if t >= release:
                            phase = 0
                    self.assertEqual((p.byte(0xA2F), p.byte(0xA30)), (counter, phase), t)
                    if phase == 4:
                        self.assertEqual(p.byte(0xA32), t % 2 + 1, t)
                    shots = [p.byte(a + 10) for a in range(0x10D8, 0x1318, 64) if p.byte(a)]
                    self.assertEqual(shots, [1] if t == release == 625 and press == 471 else [], t)

    def check_release(self, held, frames):
        for delay in (0, 1):
            p = fork(held)
            events = []

            def observe(pc):
                if pc == 0x03C555 and delay and t == 618:
                    self.assertEqual((p.d, p.byte(0x1F27)), (FIRST, 0))
                    # Restore only the enemy gate until this scan ends.
                    p.put(0x1F27, 127)
                if pc in (0x03CE46, 0x03CED0) and p.d == 0x0D58:
                    events.append((t, pc, p.word(p.d+5), p.word(p.d+8)))

            p.trace = Watch(observe)
            for t in range(618, 621):
                play(p, buttons(t))
                if delay and t == 618:
                    p.put(0x1F27, 0)
                self.assertEqual(projection(p)[:7], frames[t][:7])
                self.assertEqual(len(block_slots(p)), 6 if t <= 618 + delay else 5)
            self.assertEqual(events, [(618+delay, 0x03CE46, 4272, 1622),
                                      (619+delay, 0x03CED0, 4272, 1622)])

    def check_forks(self, start, frames):
        for address, changes, end, divergence in (
            (OWNER, [], (4557, 1685, 4429, 1536, 0, 15, 8353, 0, 0), (436, 436, 402)),
            (OWNER+47, [496, 634], (4529, 1685, 4401, 1536, 0, 13, 65505, 6, 6), (436, 436, 512)),
            (FIRST, [435, 598], (4409, 1693, 4281, 1536, 0, 13, 65505, 32, 6), (450, 501, 512)),
        ):
            with self.subTest(clear=address):
                p = fork(start)
                p.put(address, 0)
                other = {}
                for t in range(401, 653):
                    play(p, buttons(t))
                    other[t] = projection(p)
                self.assertEqual(other[652], end)
                self.assertEqual([t for t, row in other.items() if row[5] != other.get(t-1, row)[5]], changes)
                self.assertEqual(tuple(next(t for t in frames if frames[t][i] != other[t][i])
                                       for i in (0, 1, 6)), divergence)


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)
