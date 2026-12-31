"""P01. Check the suspended X2 loads against their first actual Moth CPU visits."""
from hashlib import sha256
import os
from pathlib import Path
from struct import pack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_slope as slope


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 image.")
class StrikeChain(unittest.TestCase):
    def test_b6e7_slot_rejections_costs_and_repeated_request(self):
        from native_probe import Probe
        from native_x2_neons_life import dash

        image = slope.moth.asm.load_game("X2")
        owner = 0x9D8
        # X2MothSlopeStartTests.StrikeRequest includes the caller's JSR.
        cases = (
            (0, 0, 0x5C00, 7, 10, 0, 0, 0, 0, 5416, 0xDBC0, 13, 0),
            (0, 0, 0x5C00, 7, 10, 0, 0, 0, 1, 5510, 0xDBC0, 13, 0),
            (1, 1, 0x5BC0, 7, 10, 1, 0, 0, 1, 5740, 0xDB80, 13, 1),
            (5, 1, 0x5C00, 3, 10, 1, 0, 0, 0, 5590, 0xDB80, 13, 1),
            (7, 0, 0x4100, 5, 10, 0, 0, 0, 0, 5938, 0xC0C0, 13, 3),
            (511, 0, 0x5C00, 7, 0, 0, 0, 0, 1, 2308, 0x5C00, 0, -1),
            (0, 2, 0x5C00, 7, 0, 0, 0, 0, 0, 254, 0x5C00, 0, -1),
            (1, 1, 0x5C00, 7, 0, 1, 0, 5, 0, 302, 0x5C00, 5, -1),
            (0, 0, 0x5C00, 7, 4, 0, 0, 0, 0, 410, 0x5C00, 0, -1),
            (0, 0, 0x5C00, 3, 0, 0, 1, 0, 0, 3010, 0xDB80, 13, -1),
            (0, 0, 0x40FF, 7, 0, 0, 0, 0, 1, 1888, 0x40FF, 0, -1),
        )
        # A charge request in +59 selects $15 and also tests +7D
        # after the allocator has found a vacancy.
        charged_cases = (
            (0, 0, 0x5C00, 7, 11, 0, 0, 0, 0, 6698, 0xDBC0, 22, 0, 0),
            (0, 0, 0x5C00, 7, 11, 0, 0, 0, 1, 6698, 0xDBC0, 22, 0, 0),
            (0, 0, 0x5C00, 3, 11, 0, 0, 0, 1, 6642, 0xDB80, 22, 0, 0),
            (0, 0, 0x5C00, 2, 11, 0, 0, 0, 0, 6586, 0xDB80, 22, 0, 0),
            (0, 0, 0x40FF, 7, 11, 0, 0, 0, 0, 1982, 0x40FF, 0, -1, 0),
            (0, 0, 0x5C00, 3, 11, 0, 1, 0, 0, 4230, 0xDB80, 22, -1, 0),
            (0, 0, 0x5C00, 7, 11, 0, 0, 0, 0, 1200, 0x5C00, 0, -1, 1),
            (1, 1, 0x5C00, 7, 11, 0, 0, 0, 0, 1334, 0x5C00, 0, -1, 0),
            (5, 0, 0x5C00, 7, 11, 1, 0, 0, 0, 6928, 0xDBC0, 22, 1, 0),
            (7, 0, 0x5C00, 7, 11, 0, 0, 0, 0, 7220, 0xDBC0, 22, 3, 0),
            (511, 0, 0x5C00, 7, 11, 0, 0, 0, 0, 2308, 0x5C00, 0, -1, 0),
        )
        for row in cases + charged_cases:
            slots, active, energy, armor, trigger, held, gate, pending, boost, clocks, stock, post, slot, *live = row
            with self.subTest(slots=slots, active=active, energy=energy, gate=gate, boost=boost):
                cpu = Probe(image, d=owner, db=6)
                cpu._status(0x36)
                for index in range(9):
                    if slots & (1 << index):
                        cpu.put(0x10D8 + 64*index, 1)
                for offset, value in ((0x33, 12), (0x35, active), (0x67, 2), (0xA5, trigger),
                                      (0x3D, gate), (0x0F, 0x82), (0x13, 4), (0x55, boost*16)):
                    cpu.put(owner + offset, value)
                if live:
                    cpu.put(owner + 0x59, 4)
                    cpu.put(owner + 0x7D, live[0])
                cpu.put(0x1F1E, pending)
                cpu.put(0x1FD0, armor)
                cpu.put(0x1F35, held*255)
                cpu.put(0x1FC4, energy, 2)
                cpu.a = 1
                cpu.trace = dash.Trace(cpu)
                cpu.run(0x08B6E7)
                claimed = [i for i in range(9) if not slots & (1 << i) and cpu.byte(0x10D8 + 64*i)]
                self.assertEqual(claimed, [slot] if slot >= 0 else [])
                self.assertEqual((cpu.trace.elapsed + 46, cpu.word(0x1FC4), cpu.byte(0x1F1E)),
                                 (clocks, stock, post))
                self.assertEqual(cpu.byte(owner + 0x35), active + len(claimed))

    def test_checkpoint_axis_reverse_crossing_and_early_clear(self):
        from test_x2_disk_boy_guard import pair, PLAYER, reset, clocks

        image = slope.moth.asm.load_game("X2")
        cases = (
            (1, 0, 0, 1, 0, 0, 2570, 300, 1110, -1, 1),
            (1, 0, 0, 1, 1, 0, 2570, 300, 1128, 1, 0),
            (1, 0, 0, 1, -1, 0, 2570, 300, 1110, -1, 1),
            (1, 1, 0, 1, 1, 0, 2570, 300, 676, -1, 0),
            (1, 2, 0, 1, 1, 0, 2570, 300, 686, -1, 0),
            (1, 0, 1, 1, 0, 0, 2570, 300, 880, -1, 1),
            (1, 0, 1, 1, 1, 0, 2570, 300, 898, 1, 0),
            (1, 0, 0, 0, 1, 0, 2570, 300, 980, 1, 0),
            (65, 0, 0, 1, 0, 0, 2570, 300, 1094, -1, 1),
            (65, 0, 0, 1, 0, 1, 2570, 300, 1112, 1, 0),
            (129, 0, 0, 1, 0, 0, 2570, 300, 1128, 1, 0),
            (129, 0, 0, 1, 1, 0, 2570, 300, 1110, -1, 1),
            (193, 0, 0, 1, 0, 1, 2570, 300, 1094, -1, 1),
            (1, 0, 0, 1, 0, 0, 2340, 300, 1398, -1, 0),
            (1, 0, 0, 1, 0, 0, 2570, 0, 1546, -1, 0),
            (67, 1, 1, 1, 0, 1, 2570, 300, 882, 3, 0),
            (67, 1, 1, 1, 0, 0, 2570, 300, 864, -1, 1),
            (67, 4, 1, 1, 0, 1, 2570, 300, 882, 3, 0),
        )
        slot = 0x1D28
        for packed, checkpoint, routine, linked, dx, dy, x, y, cost, write, live in cases:
            with self.subTest(packed=packed, checkpoint=checkpoint, routine=routine, dx=dx, dy=dy):
                cpu = pair(image, player_x=2688+dx, camera=(x, y))
                for i in range(16):
                    cpu.put(slot+i, 0)
                for offset, value, size in (
                    (0, 1, 1), (1, routine, 1), (2, packed & 64 if routine else 0, 1),
                    (5, 2688, 2), (8, 384, 2), (10, 11, 1), (11, packed, 1), (12, 0xFB2E if linked else 0, 2)
                ):
                    cpu.put(slot+offset, value, size)
                cpu.put(PLAYER+8, 384+dy, 2)
                cpu.put(0x1FB4, checkpoint)
                reset(cpu)
                cpu.d = slot
                cpu.run(0x01FC64, limit=5000)
                self.assertEqual(sum(clocks(cpu)), cost)
                self.assertEqual(cpu.byte(0x1FB4), checkpoint if write < 0 else write)
                self.assertEqual(tuple(cpu.byte(slot+i) for i in range(3)), (live, live, packed & 64 if live else 0))


def hook(low):
    tip = 0x10D8
    out = bytearray(low[0x1FC4:0x1FC6])
    out.extend((low[0x1F1E], low[0x1F35], low[0x1F44], low[tip]))
    if low[tip]:
        out.extend(low[tip+i] for i in (1, 2, 4, 5, 6, 7, 8, 9, 15, 17, 19, 20, 21, 22, 23, 24, 26, 27,
                                        43, 45, 55, 57, 58))
    for slot in range(0xB48, 0xCC8, 32):
        out.append(low[slot])
        if low[slot]:
            out.extend(low[slot+i] for i in (5, 6, 8, 9, 17, 19, 20, 21, 22, 23, 24))
    return out


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 image.")
class SlopeSupport(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = slope.moth.asm.load_game("X2")

    def visit(self, cells, x, right, *, edge=False):
        from native_layouts import GAMES
        from native_probe import Probe
        from native_x2_neons_life import dash

        player = 0x9D8
        cpu = Probe(self.image, d=player if edge else 0, db=6)
        cpu._status(0x36)
        cpu.put(0x9C2, 0x7F0000, 3)
        for index, (col, row, material) in enumerate(cells, 1):
            cpu.put(0x7F0000 + index, material)
            cpu.put(GAMES["X2"].map_base + 2*(row*16 + col), index, 2)
        cpu.put(0x1F2E, 128)
        cpu.put(player + 0x11, 0x62 if right else 0x22)
        for offset, value in ((5, x), (8, 144), (0x1C, 0xFFFF), (0x20, 0xA153), (0x22, x), (0x24, 144)):
            cpu.put(player + offset, value, 2)
        cpu.put(player + 0x2F, 8)
        cpu.trace = dash.Trace(cpu)
        cpu.run(0x08D60C if edge else 0x08C314)
        return cpu

    def test_both_sides_of_a_support_under_a_slope(self):
        # $D432 reads one tile above. On the side probe it returns to
        # $D4CD, so the floor is the support edge instead of the slope.
        for x, col, right, clocks in ((128, 7, True, 13436), (128, 7, False, 13388),
                                      (143, 9, True, 17338), (143, 9, False, 17266)):
            for under in (0x39, 0x3A):
                with self.subTest(x=x, right=right, under=under):
                    cpu = self.visit([(col, 10, under), (col, 9, 1)], x, right)
                    self.assertEqual(cpu.trace.elapsed + 62, clocks)
                    self.assertEqual((cpu.word(0x9DD), cpu.word(0x9E0)), (x, 143))
                    self.assertEqual((cpu.byte(0xA03), cpu.byte(0xA06), cpu.byte(0xA07)), (4, 1, 0))

    def test_d60c_checks_the_lower_corner_first(self):
        for right, expected in ((True, (5468, 5474, 2854)), (False, (5556, 5562, 2910))):
            for row, clocks in zip((0, 8, 9), expected):
                with self.subTest(right=right, row=row):
                    cpu = self.visit([(8, row, 0x3B)], 136, right, edge=True)
                    self.assertEqual((cpu.trace.elapsed, cpu.p & 1), (clocks, int(row != 0)))


@unittest.skipUnless(os.getenv("XSHARP_TEST_MOVIES") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Set XSHARP_TEST_MOVIES and XSHARP_TEST_ROM_X2 to the X2 inputs.")
class SavedPlayer(unittest.TestCase):
    def test_first_dispatch_from_each_suspended_read(self):
        image = slope.moth.asm.load_game("X2")
        root = Path(os.environ["XSHARP_TEST_MOVIES"])
        cases = (
            (slope.SLOPE, 3502136336, 26, (120, 15966, 16562, 28520), 0, 0x84D5, (1, 0, 10, 0, 64)),
            (slope.REACH, 2513304612, 20, (114, 15960, 16556, 34434), 0x4000, 0x7177, (80, 6, 1, 16, 0)),
            (slope.CAPSULE, 2892112572, 4, (120, 15952, 16548, 28636), 0, 0xB884, (4, 0, 0, 16, 64)),
        )
        for name, origin, remaining, times, held, seed, arm in cases:
            with self.subTest(name=name):
                movie = slope.references()[name]
                path = root / movie["movie"]
                state = slope.rx.read_verified_state(path, movie["movie_sha256"])
                cpu, phase, pc, offset = slope.restore(image, state, name)
                self.assertEqual(phase.origin, origin)
                self.assertEqual(pc, 0x8103 if remaining > 4 else 0x8100)
                self.assertEqual(offset, remaining + 94 + (22 if pc == 0x8100 else 0))
                pads = slope.pads(path, movie["inputs"])
                first = next(slope.game.advance(cpu, phase, pc, offset, pads[:1]))
                sites = (0x7E2000, 0xCE75, 0xCEA4, 0xCEA8)
                self.assertEqual(tuple((a, t-origin) for a, t, *_ in first.schedule if a in sites),
                                 tuple(zip(sites, times)))
                self.assertEqual(slope.word(first.low, 0xA0E), held)
                self.assertEqual(slope.word(first.low, 0x9D6), seed)
                self.assertEqual(tuple(first.low[0x9D8+i] for i in (0x57, 0x58, 0xA5, 0x33, 0x69)), arm)

    def test_the_same_state_runs_through_strike_chain_and_the_slope_edge(self):
        image = slope.moth.asm.load_game("X2")
        movie = slope.references()[slope.SLOPE]
        path = Path(os.environ["XSHARP_TEST_MOVIES"]) / movie["movie"]
        saved = slope.rx.read_verified_state(path, movie["movie_sha256"])
        start = slope.restore(image, saved)
        inputs = slope.pads(path, movie["inputs"])
        # Same 76-byte projection as X2MothSlopeStartTests.Snapshot.
        player = (
            0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0F, 0x11, 0x13, 0x14, 0x15,
            0x17, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x20, 0x21, 0x2B, 0x2C, 0x2D, 0x2E, 0x33,
            0x35, 0x36, 0x37, 0x3A, 0x3B, 0x4E, 0x4F, 0x50, 0x51, 0x52, 0x53, 0x54, 0x55,
            0x57, 0x58, 0x5A, 0x5B, 0x5C, 0x5D, 0x5F, 0x60, 0x64, 0x69, 0x75, 0x79, 0x7A,
            0x7D, 0x7E, 0x7F, 0x80, 0x82, 0x86, 0x87, 0x8E, 0x8F, 0xA4, 0xA5,
        )
        world = (0xA4, 0x9CC, 0x9D6, 0x9D7, 0x1E5D, 0x1E5E, 0x1E60, 0x1E61,
                 0x1E9D, 0x1E9E, 0x1EA0, 0x1EA1, 0x1F38)
        sites = (0x7E2000, 0xCE75, 0xCEA8, 0xCF49, 0xD25A, 0xD2AA, 0x812B)
        from test_x2_disk_boy_throw import DISK, FLIGHT
        from test_x2_garakuta_work import GARAKUTA

        controls, clocks, chain, flight = sha256(), sha256(), sha256(), sha256()
        robot, checkpoints = sha256(), sha256()
        active_disk = False
        for t, row in enumerate(slope.game.advance(*start, inputs), 1):
            self.assertEqual(t, row.phase.display)
            stamps = [(a, when) for a, when, *_ in row.schedule if a in sites]
            self.assertEqual(tuple(a for a, _ in stamps), sites)
            clocks.update(pack("<7Q", *(when for _, when in stamps)))
            controls.update(bytes(row.low[0x9D8+i] for i in player))
            controls.update(bytes(row.low[i] for i in world))
            checkpoints.update(row.low[0x1FB4:0x1FB5])
            for slot in range(0xD18, 0x10D8, 64):
                if row.low[slot+10] == 0x16 and row.low[slot+1] == 2:
                    robot.update(bytes(row.low[slot+i] for i in GARAKUTA))
            if active_disk:
                flight.update(bytes(row.low[DISK+i] for i in FLIGHT))
            active_disk = row.low[DISK] and row.low[DISK+10] == 0x20
            if t == 38:
                self.assertEqual(controls.hexdigest(), "82b6d7023afe702e226c12ab03c5071ddee44762e3ebd4c935ef9e27c2ad1c2b")
                self.assertEqual(clocks.hexdigest(), "15384832713db375c0df36ce78f5a13c82a52e5b7fcaba3bab9fa10e1280809d")
            if row.low[0x1F1E] in (13, 22):
                chain.update(hook(row.low))
            if t == 56:
                self.assertEqual(controls.hexdigest(), "3f185ecffe530519cec70eb3a58c5e3aee6311db86fc5bb051825974dbd932e9")
                self.assertEqual(clocks.hexdigest(), "d40c1af0b327bac189e781dd3d28e217048a5c60f41fcfa1990d7efd6fc1e236")
                self.assertEqual(chain.hexdigest(), "c4dad1e93c9aba70291c6afd6482fefe10efa486fec6a4f58a87c746b23e2bf9")
            if t == 109:
                self.assertEqual(controls.hexdigest(), "de7c8ffd63bafdd3b12e966cd4acb9b3a5cb3a8cdec639820e42d69b7bc597f7")
                self.assertEqual(clocks.hexdigest(), "685965474757a8a42862d1bc3df9deda58283b8ad9adb6259488ecec26ac35e2")
            if t == 315:
                self.assertEqual(controls.hexdigest(), "edc2cc26c81f53c108dd320730fd12410e991ec732b85516276ddaf28affef5c")
                self.assertEqual(clocks.hexdigest(), "fb816c249c831ddc4a3aab14170da7e7f982652b91e6772dc19613b9fd8e34ab")
            if t == 388:
                self.assertEqual(controls.hexdigest(), "3bba82ad6a07366298924022a53fca6438df3334d43c13c06f445499d0e7e976")
                self.assertEqual(clocks.hexdigest(), "8db7494d128f9a86f0bb47416274aca3f8b1ad798484334847194209ad7a3f5f")
                self.assertEqual(robot.hexdigest(), "de447eccacae2006db1a862287c2723d564610b1f9c16f08fcb9d617f7748f43")
            if t == 428:
                self.assertEqual(controls.hexdigest(), "e1546667302a2f55acdcbed94269769d269ca35351f8d8f22ea67ff4e453cbd5")
                self.assertEqual(clocks.hexdigest(), "459282845eb0852d546094ef10ec205654d326f34c9eab9cb54a19b7f41134c7")
                self.assertEqual(robot.hexdigest(), "97327b176d1d5e9b1559984b3cf3a9bcff8b057e5141b9ee5a5ac315ae60deed")
                self.assertEqual(chain.hexdigest(), "632807c447f0740ace192f7d5bc7f9b9be371eb019e75ccc13a0b224f68c6ce6")
        self.assertEqual(t, 568)
        self.assertEqual(controls.hexdigest(), "58329775b7b95558fe65ba86efd35195ed9c72056f4873508a7559a7664c158f")
        self.assertEqual(clocks.hexdigest(), "97205f39e0f99dd49d3858f18da65f40fc004a78c30d80b959475cb1630f630d")
        self.assertEqual(chain.hexdigest(), "837ec781ed9abe9176624f161c5fd534d331f9636163cffe1e3aa940986d7f15")
        self.assertEqual(checkpoints.hexdigest(), "e2a2b9cf4fdca2997cade313ed44f4f80ef3f3d3fc312126e17a7cc5a0e783b4")
        self.assertEqual(flight.hexdigest(), "2a2999060457888364432de14ad236782ac5e72b37d63e7d80c229e759a9c630")


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 image.")
class RisingLadder(unittest.TestCase):
    def test_9882_probes_the_unmoved_coordinates_even_next_to_the_ladder(self):
        from test_x2_bank08_landing import D, falling, foreground
        from native_x2_neons_life import dash

        base = foreground(slope.moth.asm.load_game("X2"), 2)
        for dx in range(-9, 25):
            cpu = falling(base, (192+dx)*256+11, 355*256+2, held=0x89)
            for offset, value in ((1, 2), (2, 6), (0x27, 28), (0x10, 255), (0x11, 0x62),
                                  (0x6F, 0x49), (0xA4, cpu.byte(D+0x17) & 127)):
                cpu.put(D+offset, value)
            cpu.put(D+28, 979, 2)
            cpu.put(D+0x31, 0x9609, 2)
            cpu.d = 0
            cpu.trace = dash.Trace(cpu)
            cpu.run(0xCEA4, stop=(0xCEA8,), limit=4000)
            mounted = -8 <= dx <= 23
            offset, clocks = ((0, 14596) if 0 <= dx <= 15 else (8, 17244) if -8 <= dx < 0 else
                              (248, 19902) if mounted else (248, 21800))
            self.assertEqual(cpu.trace.elapsed, clocks)
            self.assertEqual(cpu.byte(D+0x86), offset)
            self.assertEqual(cpu.byte(D+0x4E), 42 if mounted else 0)
            self.assertEqual(cpu.byte(D+2), 0x24 if mounted else 6)
            self.assertEqual(cpu.byte(D+3), 0 if mounted else 2)
            self.assertEqual(cpu.byte(D+0x13), 4 if mounted else 3)
            self.assertEqual(cpu.word(D+26), 885)
            self.assertEqual(cpu.word(D+28), 979 if mounted else 915)
            self.assertEqual(cpu.word(D+5)*256 + cpu.byte(D+4), (5536+dx)*256+11 + (0 if mounted else 885))
            self.assertEqual(cpu.word(D+8)*256 + cpu.byte(D+7), 355*256+2 - (0 if mounted else 915))
            self.assertIn(0x089882, cpu.trace)
            self.assertEqual(0x08C61A in cpu.trace, not mounted)
            self.assertEqual(0x08C2D3 in cpu.trace, not mounted)


if __name__ == "__main__":
    unittest.main()
