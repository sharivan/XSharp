"""X2 USA. Follow the live weapon selector after the airborne Speed Burner."""
from hashlib import sha256
import importlib.util
import os
from pathlib import Path
from struct import pack
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_burner_crystal as crystal
import native_x2_burner_recovery as recovery
import native_x2_neons_exit as ex
from native_x2_moth_full import Workers, full, game, start
from test_x2_neons_hop import sprite_lists

MOVIE = Path(os.environ.get("XSHARP_TEST_MOVIES", "")) / "Moth Stage (begin with burner).bk2"
FOLDER = Path(os.environ.get("XSHARP_TEST_X2_TASKS", "")) / MOVIE.stem
FIRST, LAST = 189, 797


def submissions(byte, word):
    """Keep the raw frame, whole X and tile page for the CPU and emulator comparison."""
    row = sprite_lists(byte, word)
    raw = bytearray(row[:7])
    logical = bytearray(row)
    for i in range(7, len(row), 7):
        address = int.from_bytes(row[i:i+2], "little")
        raw += row[i:i+7] + pack("<HB", word(address + 5), byte(address + 24))
        logical[i+3] &= 127
    return raw, logical


class Capture(Workers):
    def append(self, pc):
        cpu = self.p
        if pc in ex.EXTRA:
            self.visits.append(game.ready.state(cpu, pc, self.elapsed))
        if pc == 0xD36D:
            cpu.sprites.append(submissions(cpu.byte, cpu.word))
        if pc in (0x8549, 0x851E) and 368 <= cpu.display <= 797 and self[-1] >> 16 in (1, 2, 5, 8):
            cpu.commands.append((cpu.display, self[-1], cpu.a & 255))
        super().append(pc)


class BurnerSelection(unittest.TestCase):
    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
    def test_idle_fire_and_charge_costs_from_both_arm_configurations(self):
        # Reuse the original call immediately before $CEA4, changing only
        # the upgrade, weapon and manual dash marker.
        empty = recovery.dash.empty_queues
        templates = []

        def save(cpu):
            empty(cpu)
            if not templates:
                templates.append(ex.fork(cpu))

        with patch.object(recovery.dash, "empty_queues", save):
            self.assertEqual(recovery.controls(recovery.asm.load_game("X2")), recovery.read()["controls"])
        self.check_held(templates[0])
        self.check_held(templates[0], startup=True)
        self.check_jump_directions(templates[0])
        for marker in (0, 64):
            for arms, costs in (
                (False, [13676, 13534, 13596, 13580, 13534, 13534, 13580, 13534, 13534, 13534, 13534]),
                (True, [13744, 13744, 13806, 13790, 13744, 13744, 13790, 13744, 13744, 13744, 13744])
            ):
                for n, expected in enumerate(costs):
                    with self.subTest(marker=marker, arms=arms, weapon=n*2):
                        q = ex.fork(templates[0])
                        q.trace = recovery.Trace(q)
                        q.put(0x1FD0, 0x6B if arms else 0x69)
                        q.put(ex.P + 0x33, n*2)
                        q.put(ex.P + 0x7E, marker)
                        q.run(0xCEA4, stop=(0xCEA8,), limit=5000)
                        self.assertEqual(q.trace.elapsed, expected)
                        self.assertEqual([q.byte(ex.P + k) for k in (0x33, 0x57, 0x58, 0x7E)], [n*2, 150, 0, marker])
                        self.assertEqual((q.word(ex.P + 5), q.word(ex.P + 8)), (140, 194))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
    def test_crystal_receiver_edges_and_orientation(self):
        image = recovery.asm.load_game("X2")
        digest = sha256()

        class Facing(crystal.Probe):
            def run(self, *args, **kwargs):
                self.put(self.d + 17, 0x2F | owner)
                self.put(crystal.W + 17, 0x26 | shot)
                return super().run(*args, **kwargs)

        # Include equality on both sides of the fallback and the outer
        # inclusive contact edge. Mirroring changes the calculation at $E191.
        def offsets(radius):
            return (0, radius, -radius, radius+1, -radius-1, radius+8, -radius-8, radius+9)

        with patch.object(crystal, "Probe", Facing):
            for shield, ox, cy, hw, hh in ((True, 15, 897, 5, 13), (False, 1, 898, 9, 16)):
                for owner in (0, 64):
                    cx = 720 + (ox if owner else -ox)
                    for shot in (0, 64):
                        for dx in offsets(hw):
                            for dy in offsets(hh):
                                cpu = crystal.hit(image, wx=cx-dx, wy=cy-dy, shield=shield)
                                hit = cpu.byte(crystal.W+1) != 2
                                self.assertEqual(hit, abs(dx) <= hw+8 and abs(dy) <= hh+8)
                                digest.update(pack("<i?", cpu.trace.elapsed, hit))
        self.assertEqual(digest.hexdigest(), "270c267c4a1e02c4a9726b9c657f98a025e02417f77dea3506724f81dd5bdfa3")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
    def test_magnetic_field_and_child_dispatches(self):
        from native_probe import Probe
        from test_x2_airborne_buster_work import PlayerTrace
        from test_x2_airborne_search import clocks

        image = recovery.asm.load_game("X2")
        owner, start, palette, graphics = 0x1878, 0x1818, 0x1898, 0xDD8

        def visit(cpu, slot=owner, entry=0xF75E):
            cpu.d = slot
            cpu._status(0x36)
            cpu.trace = PlayerTrace(cpu)
            cpu.run(entry, limit=6000)
            return sum(clocks(cpu))

        def enter(small=4, enemies=3):
            cpu = Probe(image, d=owner, db=6)
            for i in range(4):
                cpu.put(start+32*i, 1)
                cpu.put(start+32*i+10, 0x1B if i == 3 else 0x3B)
            cpu.put(owner+12, 0xFA3E, 2)
            cpu.put(0x7EFA3E, 1)
            cpu.put(0x9D6, 0x6515, 2)
            cpu.put(ex.P+5, 781, 2)
            cpu.put(ex.P+8, 928, 2)
            cpu.put(ex.P+30, 64)
            self.assertEqual(visit(cpu), 8864)
            for i in range(4, small):
                cpu.put(start+32*i, 1)
                cpu.put(start+32*i+10, 0x3B)
            for i in range(enemies):
                cpu.put(0xD18+64*i, 1)
                cpu.put(0xD18+64*i+10, 0x11)
            work = visit(cpu)
            self.assertEqual(work, 8672 if small == 40 else 3012+174*small+(2052 if enemies == 15 else 174*enemies))
            self.assertEqual(cpu.word(owner+28), start+32*small if small < 40 else 0)
            self.assertEqual(cpu.word(owner+20), 0xD18+64*enemies if small < 40 and enemies < 15 else 0)
            self.assertEqual((cpu.word(0x9D6), cpu.byte(0x1F53)), (0x6515, 0))
            return cpu

        for small in (4, 5, 7, 8, 12, 39, 40):
            for enemies in (0, 3, 14, 15):
                enter(small, enemies)

        # Each visit below starts at $F75E. Keep the RNG seed fixed so the
        # number of retries at the lower and upper edges stays observable.
        for x, y, emit, hold, gravity, seed in (
            (735, 792, 2402, 0, 64, 0x6515), (736, 792, 17216, 1916, 64, 0xA0EB),
            (927, 956, 17216, 1916, 64, 0xA0EB), (928, 928, 17304, 2004, 32, 0xA0EB),
            (950, 800, 14280, 2004, 32, 0xA97A), (1727, 959, 14280, 2004, 32, 0xA97A),
            (1728, 959, 14248, 1972, 64, 0xA97A), (1919, 844, 21610, 1972, 64, 0xC51F),
            (1920, 840, 2488, 0, 64, 0x6515), (749, 791, 2590, 0, 64, 0x6515),
            (749, 960, 2652, 0, 64, 0x6515)
        ):
            cpu = enter()
            cpu.put(ex.P+5, x, 2)
            cpu.put(ex.P+8, y, 2)
            self.assertEqual(visit(cpu), emit)
            self.assertEqual((cpu.byte(ex.P+30), cpu.word(0x9D6)), (gravity, seed))
            if hold:
                self.assertEqual((cpu.byte(0x1F53), cpu.byte(owner+17)), (1, 5))
                self.assertEqual(visit(cpu), hold)
                self.assertEqual((cpu.byte(owner+17), cpu.word(0x9D6)), (4, seed))
            else:
                self.assertEqual([cpu.word(d) for d in (owner, palette, graphics)], [0, 0, 0])
                self.assertEqual((cpu.byte(0x7EFA3E), cpu.byte(0xA1)), (0, 1))

        for hole, work in ((1, 16392), (5, 17216)):
            cpu = enter()
            self.assertEqual(visit(cpu, palette, 0xF7D6), 8542)
            d = start + 32*hole
            cpu.put(d, 0, 2)
            cpu.put(d+7, 64)
            self.assertEqual(visit(cpu), work)
            self.assertEqual(cpu.word(0x9D6), 0xA0EB)
            cpu.put(0x7F823A, 0x50)
            cpu.put(0x7F833A, 0x28)
            self.assertEqual(visit(cpu, d, 0xF759), 2734)
            self.assertEqual((cpu.word(d+5), cpu.word(d+8), cpu.word(d+28), cpu.word(d+30)), (995, 960, 0, 269))
            self.assertEqual((cpu.byte(d+7), cpu.word(0x9D6)), (64, 0xE2CD))
            cpu.put(ex.P+8, 791, 2)
            self.assertEqual(visit(cpu), 2590)
            cpu.put(0x1E5D, 800, 2)
            cpu.put(0x1E60, 800, 2)
            self.assertEqual(visit(cpu, d, 0xF759), 2494)
            self.assertEqual((cpu.byte(d+7), cpu.word(d+28)), (56, 8))
            self.assertEqual((cpu.byte(d+17), cpu.byte(d+24)), (0x28, 0x50))

        for active in (1, 2, 3, 4, 14, 15):
            cpu = enter()
            for i in range(15):
                if i != 3:
                    cpu.put(0xD18+64*i, int(i < (active if active >= 4 else active-1)), 2)
            self.assertEqual(visit(cpu, graphics, 0xFC70), 4726+210*(active-1))
        cpu.put(0x1E5D, 8190, 2)
        for work, source in ((2696, 0xF300), (3270, 0xF500), (942, 0),
                             (3378, 0xF300), (942, 0), (3270, 0xF500), (942, 0)):
            cpu.put(0xA4, 0)
            self.assertEqual(visit(cpu, graphics, 0xFC70), work)
            self.assertEqual(cpu.byte(0xA4), 8 if source else 0)
            if source:
                self.assertEqual((cpu.byte(0x500), cpu.word(0x501), cpu.word(0x503), cpu.word(0x505),
                                  cpu.byte(0x507)), (128, 0x2800, 512, source, 43))
        cpu.put(0x1E5D, 8191, 2)
        self.assertEqual(visit(cpu, graphics, 0xFC70), 544)
        self.assertEqual(cpu.word(graphics), 0x401)
        cpu.put(0x1E5D, 8190, 2)
        self.assertEqual(visit(cpu, graphics, 0xFC70), 518)
        self.assertEqual((cpu.word(graphics), cpu.word(owner+20)), (0, graphics))
        cpu.put(ex.P+8, 791, 2)
        self.assertEqual(visit(cpu), 2590)
        self.assertEqual(cpu.word(owner+20), 0)

    def check_route(self, sprites, frames):
        # Check the entire independent route and each consecutive interval.
        self.assertEqual(len(sprites), 609)
        self.assertEqual(sum(sum(raw[:7]) for raw, _ in sprites), 3535)
        self.assertEqual(sha256(b"".join(raw for raw, _ in sprites)).hexdigest(),
                         "f6ad3e976692fa1a6c2fa427d43452534e61fbae634201ed339b84e060e0b164")
        index = 0
        for length, count, digest in (
            (69, 255, "8d4c5c1a164b277e69295fc3105b94cc69ca24dbc7798a5c3ad85402d0a76bf2"),
            (110, 716, "0b217693abecfee4bd0d60b2a0de245b1c3c617cad8c444eed94313dae11a531"),
            (33, 257, "5950efae99d161671711cf51efd3b49357cb34e523387fbf2ef2c0f522133464"),
            (19, 150, "124fb58f6a66e3428c3dc6ffc66e499c102d3d3805a0fcf800c77a4e2d56538f"),
            (19, 152, "2fd45da5c054ac1232288afe04cca61e1773a0b8f06caaa2ac08e788c2a53302"),
            (7, 59, "ab625cc8100d1dcb16f3e4f75eda534bb22f8db6e47719b9671442b7de45a7e0"),
            (7, 63, "277185c68b17547685470aeafe7222daa67a6b260eb9eb2d30435e1df9d33624"),
            (30, 266, "edf7fa66252a97ccba41fca5f49dd8ad972273cc1784c6a56697fb109772c6ba"),
            (24, 214, "d07e67810102e304ee7b7de3614c1d7c38cd6f897831ab082969652e257ca89d"),
            (22, 154, "4c37be768ebbe1a3b8415565fa35b34f0f624a8419a96e2a5ee14c8134b62119"),
            (31, 180, "bb9a4dbac11a878e2724238a4c739c432a977d0daa7e03235ea54b58638a518e"),
            (21, 152, "a0832f0d0b2a1cd537c029fc03b042be1d328b389f166f4142a0d82d4402953a"),
            (26, 171, "59459ad0f335c7e46ea9230ae80f255f772665462d3ac4d334a0c3eb13522dff"),
            (4, 20, "86817adedaf3c47cdc4014e280a22d5f96d744ab11e0bfbd80d660573ec2e5d5"),
            (88, 352, "7f929ce8093f919fd5f44673104461c20aa719d66d2a1ece2f348a3ccb93b4b1"),
            (17, 68, "8a63d308282bb7346fa7b87a4daf60fd178edf6069ccd18676f0b74a80fae2ae"),
            (2, 6, "d9e5808dfdec6fc28d5185c77a4f2b48c6845d2bb4451d4d2b27b7a55370bd09"),
            (20, 60, "bb13ebaaf9e3ec3abb8ba77a0cf50d72183590a0669e4a4cadbd7d59a029909c"),
            (34, 136, "8fd5f32e49473aa20128683c3fbe9fd839685d6f6cb6b79ceca2336d8e67ee5b"),
            (26, 104, "3bfef83b577252a1df46d8627085c776ee4ae564e5f8c7e09070475e5bd386da"),
        ):
            section = [record for _, record in sprites[index:index+length]]
            self.assertEqual(sum(sum(row[:7]) for row in section), count)
            self.assertEqual(sha256(b"".join(section)).hexdigest(), digest)
            index += length

        events, states, linked, selected = sha256(), sha256(), sha256(), sha256()
        timing, weapons = sha256(), sha256()
        intervals = (
            (419, "9bfb7f7e37fce624d0635ee1468498ad3050cc8594bc1b79a6447ddf0edb0c65",
             "0935add72058ba925b428a5fcbfc6422ee8892c042df9944b97d233bc5aa9b5e"),
            (438, "5d4ef9d0cfe5da848757cf7b415c82ef7dd1a6750799e0e03b85e8ab2ceefe77",
             "975fb16e88340d005e91624840b72797035b553fbc1f61518711ef4746412b97"),
            (445, "c36f917c328afa5d9657d8a56fab4b71b0ad9e0a22bb76b0db4aff0b28669a61",
             "81f661f15c025e6d1d0dc1a851053ef5e59f9690745f3912e435324df4e1f348"),
            (452, "c4602460208f920fe68c56e0319cb91e5be76985bc1e281265452feec2bf6777",
             "4b0058a1d6b70d03cca2d618a42540ed9e2dfa724cdeb4f71fc22c199d71a6a6"),
            (482, "b6d38c23c15cd8629f8fa1fa8e01a74cb00412a056eab9401d182580748e1f70",
             "1062af6ff83694252610ab2aa1dc186a586c757db28291c8344b2e794eb116c5"),
            (506, "3f42cc9a5e5155b4e95a3d4fa03c8f60029bbdb7d9799d57895aeec3e6a8ea81",
             "7000a27108307630a20f7f63a9f0a083b3b0caef9da726881a51b6e078f7df9d"),
            (528, "86f9edff8679524660c912c4bd26a381a4838a6b6248a202a1d144477b08ffb3",
             "047b0003073935bc210ba14c8790f6327e7dcc784a1aee996b1fcd9a14a2800e"),
            (559, "9526ba9ec738a1a1ed72b8392975e787dbe80a8d86b090f1a695a2260e691e06",
             "610be0a3fdeecde70821724170b3715d1c057649d8d79fd048ab1537ff19ef13"),
            (580, "271c8b44165469c48db519f64d21c69f0337a0679e785441262454967aa6aaa7",
             "11fa15e93cd7614908b9ee9d505f1c471afc6ea10833e90e68b3a12b1f545517"),
            (606, "e4ffd6f7bdec97d00ecd7f423ec126ccd988e83ae044ccdeb7b62f6e1bdd0ab4",
             "b9471b5e14e57a454435be278f9c5df9ccc7df3f9e17ce6eef849846640abc12"),
            (610, "2f2de908d77c074b218e128e61978403964a007c5b4d8d4681280eac8511e29f",
             "bf4ba10d5a0b23002e0fe8c682f6955fad8ab166494496abfa8766d8abf2d349"),
            (698, "3037f91dc290e6e5cc2d2c234c08f8fbcde72e6f67fa0c0dfcac6c0174c4c03e",
             "3e5f3bdd27b676847974f9344399432712690accb66f75149b808ea2f1f63760"),
            (715, "00bd52134fae8766b52bd8287ce2adb54f0b9865c800cabce8975a115109e417",
             "d3752ca35c134fc307561b2bba2ff647a0317c6a1ee62e77a887195ef9662504"),
            (717, "163c0a077470994956b78c874a5574aa9cd25b4d4eec9ff199629a3a575113dd",
             "4738427a18dc83a7d9934e9bca48a6bbc2ce018b8b2210120b583f4fc44a934d"),
            (737, "9cca9d2e4d29cd860377a8042a37f9fcc9c941c4e4714564e5c77b9149e8a7e9",
             "50b71bb2bdf6a7bbeb788a2291ca9bebb197922caf962178be08e1d4e4fa78df"),
            (771, "d12d9338ef57d87862e8bd0657d9e1e53d92bd4db030b14cb10b32d15b577687",
             "dae447991063a5535d47fc1819443e8a107babe6b78fbc48950a2a73a9b7561a"),
            (797, "7c677652a07733f63b5f76a1582052e73ca738d0cb7324f06d11ed50d0fdeb7d",
             "022131552edd6ce75c139008c425fe61d2a1a2ea7f3e116539228ad4d34d364d"),
        )
        interval = visits = 0
        for n, (t, low, schedule) in enumerate(frames, FIRST):
            self.assertEqual(t, n)
            row = ex.state(low) + bytes([low[ex.P + 0x33]])
            states.update(row)
            points = [(pc, tick) for pc, tick, *_ in schedule if pc in ex.POINTS]
            visits += len(points)
            for pc, tick in points:
                events.update(pack("<HQ", pc, tick))
            if 368 <= t <= 400:
                self.assertEqual(tuple(pc for pc, _ in points), ex.POINTS)
                linked.update(b"".join(pack("<Q", tick) for _, tick in points))
                selected.update(row)
            if 401 <= t <= intervals[-1][0]:
                expected = tuple(pc for pc in ex.POINTS if not (low[0x1F28] and pc == 0xCF26))
                self.assertEqual(tuple(pc for pc, _ in points), expected)
                timing.update(b"".join(pack("<Q", tick) for _, tick in points))
                shot = low[crystal.W:crystal.W+64]
                weapons.update(row)
                if t < 607:
                    weapons.update(low[0x1FBA:0x1FBC] + bytes([low[ex.P+0xAA], low[0x1F45]]))
                    if shot[0]:
                        weapons.update(shot[4:10] + shot[26:30] + shot[19:22] + bytes([shot[23], shot[48]]))
                else:
                    timers = (0x2B, 0x2E, 0x8A, 0x7F, 0x80, 0x54, 0x51, 0x53, 0x4E, 0x4F, 0x75)
                    weapons.update(bytes(low[ex.P+k] for k in timers))
                    weapons.update(bytes([low[0x1F4F], low[0x1FC9], low[0x1F28], shot[0]]))
                    if shot[0]:
                        weapons.update(shot[4:10] + bytes([shot[17], shot[19], shot[23] & 127, shot[24],
                                                           bool(shot[48]), bool(shot[14] & 128)]))
                    weapons.update(low[0x153F:0x1541])
                if t >= 439:
                    weapons.update(bytes([low[ex.P+44]]) + (shot[44:45] if t < 607 else b""))
                    weapons.update(bytes([low[ex.P+0x5A], low[ex.P+0x5B], low[ex.P+0x82]]))
                if t >= 453:
                    enemies = sum(bool(low[0xD18+64*i]) << i for i in range(15))
                    delay = low[0x1889] if low[0x1879] else 0
                    weapons.update(bytes([low[0x1F53], low[ex.P+30]]) + (shot[19:20] if t < 607 else b""))
                    weapons.update(pack("<BH", delay, enemies))
                    weapons.update(low[0x1518:0x1526] + low[0x1529:0x1531] + low[0x1532:0x1536])
                    for i, d in enumerate(range(0x1818, 0x1D18, 32)):
                        if low[d] and low[d+10] == 0x1A:
                            weapons.update(bytes([i]) + low[d+5:d+10] + low[d+28:d+32])
                if t >= 529:
                    weapons.update(bytes([low[0x1FB3], low[0x1FD3], low[ex.P+0x8E], low[ex.P+0x27], low[0x1FD1]]))
                    weapons.update(low[ex.P+0x61:ex.P+0x63] + low[0x1E68:0x1E6A] + low[0x1E70:0x1E72])
                end, costs, actors = intervals[interval]
                if t == end:
                    self.assertEqual(timing.hexdigest(), costs, t)
                    self.assertEqual(weapons.hexdigest(), actors, t)
                    timing, weapons = sha256(), sha256()
                    interval += 1
        self.assertEqual(interval, len(intervals))
        self.assertEqual((t, visits), (LAST, 4783))
        self.assertEqual(events.hexdigest(), "bdfefb8b5168f958347d7968968ecdf1893910da6a2edb44ea1c98c86e4a4542")
        self.assertEqual(states.hexdigest(), "3e2668802c6888e630a33525421b929db2ae70e4c63a1a79f6ea5d00296ee9b2")
        self.assertEqual(linked.hexdigest(), "eaf878111d03dbc22a0f7849b3703a6a7fca707d0c55f147e5fc4a21c0008b75")
        self.assertEqual(selected.hexdigest(), "cdf1b47bd39d8ec0b6aa1944becfbaac716aba2499e201e2fa36820de9e5dc40")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and MOVIE.is_file() and
                         importlib.util.find_spec("compression"), "Needs the local X2 USA image, BK2 and Python 3.14")
    def test_original_cpu(self):
        self.assertEqual(full.live.digest(MOVIE).upper(), full.live.reference("MB")["movie_sha256"].upper())
        cpu, phase, pc, offset, pads = start(recovery.asm.load_game("X2"), MOVIE, "MB")
        cpu.sprites, cpu.commands, cpu.trace = [], [], Capture(cpu, None)
        rows = list(game.advance(cpu, phase, pc, offset, pads))
        self.check_route(cpu.sprites, ((r.phase.display, r.low, r.schedule) for r in rows))
        self.assertEqual(cpu.commands, [
            (377, 0x08BD4A, 3), (394, 0x089D12, 10), (395, 0x08BD4A, 3),
            (401, 0x08C518, 0x42), (402, 0x058EEB, 0x3E), (410, 0x08998F, 9),
            (417, 0x089C81, 10), (419, 0x08C518, 0x42), (419, 0x08DB0D, 0x20),
            (421, 0x08983B, 8), (438, 0x018E77, 0x43), (439, 0x08BC4E, 2),
            (440, 0x08998F, 9), (443, 0x089C81, 10), (446, 0x08983B, 8),
            (471, 0x089BB5, 0x12), (475, 0x089AA3, 8), (489, 0x01C003, 8),
            (495, 0x089AA3, 8), (497, 0x01C003, 8), (502, 0x01C02D, 9),
            (510, 0x01C02D, 9), (523, 0x089BB5, 0x12),
            (530, 0x089AA3, 8), (540, 0x08BD4A, 3), (553, 0x01DA7D, 0x1A),
            (558, 0x08998F, 9), (562, 0x089C81, 10), (575, 0x08983B, 8),
            (601, 0x089BB5, 0x12), (602, 0x089AA3, 8),
            (607, 0x08BD4A, 3), (608, 0x08AD0D, 0x3A), (610, 0x01E4B8, 0x19),
            (694, 0x01E4F4, 0x15), (698, 0x01E4F4, 0x15),
            (718, 0x08983B, 8), (738, 0x08BC4E, 2), (772, 0x08998F, 9)
        ])
        self.check_weapon(rows)
        self.check_support(rows)
        self.check_burner(rows)

    def check_burner(self, rows):
        # Re-enter $CE75 with the original memory and no inherited CPU
        # registers. Vary the heading, contact bits and button edges.
        template = recovery.dash.initialize(recovery.asm.load_game("X2"), rows[400-FIRST].low)

        def visit(t, right, contacts, keys, fresh=False, actor=0):
            q = ex.fork(template)
            q._ram.update(enumerate(rows[t-1-FIRST].low, 0x7E0000))
            q.s, q.a, q.x, q.y = 0x136, 0, 0, 0
            q._status(0x36)
            q.put(ex.P+17, 98 if right else 34)
            q.put(ex.P+0x69, 64 if right else 0)
            speed = 376 if t == 608 else 1141
            q.put(ex.P+26, speed if right else -speed & 65535, 2)
            q.put(ex.P+43, contacts)
            q.put(ex.P+44, actor)
            if t == 608:
                for k in (0x7F, 0x80, 0x54, 0x51):
                    q.put(ex.P+k, 0)
            if fresh:
                q.put(ex.P+0x36, 0, 2)
            recovery.dash.dispatch(q, keys)
            return q

        for right, costs in ((True, (17826, 17854, 17742, 17826)), (False, (17884, 17912, 17908, 17766))):
            for contact, cost in zip((0, 4, 1, 2), costs):
                for floor, actor in ((contact, 0), (0, contact)):
                    q = visit(608, right, floor, 512 if right else 256, True, actor)
                    self.assertEqual(q.trace.elapsed, cost)
                    self.assertEqual(q.word(ex.P+2), 0x20 if contact == 4 else 0x56)
                    self.assertEqual(q.word(ex.P+26), 1141 if right else 0xFB8B)
                    self.assertEqual(q.word(ex.P+28), 0xFF13)
                    self.assertEqual(q.word(ex.P+20), 0xA614)
                    self.assertEqual([q.byte(ex.P+k) for k in (19, 23, 0x52, 0x75, 0x8A)], [2, 0x36, 24, 0, 128])

        for right, costs in ((True, (10446, 10338, 10446, 10474, 10366, 10474)),
                             (False, (10486, 10486, 10368, 10514, 10514, 10396))):
            for contacts, base in zip((0, 1, 2, 4, 5, 6), costs):
                for dash in (0, 128):
                    for fresh in (False, True):
                        q = visit(716, right, contacts, (0x4200 if right else 0x4100) | dash, fresh)
                        self.assertEqual(q.trace.elapsed, base + (710 if dash else 0) + 46*fresh)
                        self.assertEqual(q.word(ex.P+2), 0x20 if contacts & 4 else 0x56)
                        self.assertEqual(q.word(ex.P+26), 1141 if right else 0xFB8B)
                        self.assertEqual(q.word(ex.P+28), 0xFF13)
                        self.assertEqual(q.byte(ex.P+0x52), 5)
                        self.assertEqual(q.word(ex.P+20), 0xA61D)
                        self.assertEqual(q.byte(ex.P+0x8A), 128)

        for right, costs in ((True, (16932, 17018, 16932, 16458, 16218, 16304)),
                             (False, (17070, 16984, 16984, 16478, 16324, 16238))):
            for keys, cost in zip((0xC280, 0xC180, 0xC000, 0x4000, 0x4200, 0x4100), costs):
                q = visit(717, right, 4, keys)
                jump, walk = keys & 0x8000, keys in (0x4100, 0x4200)
                self.assertEqual(q.trace.elapsed, cost)
                self.assertEqual(q.word(ex.P+2), 6 if jump else 4 if walk else 0x120)
                self.assertEqual(q.word(ex.P+26), 0 if jump else 1141 if right else 0xFB8B)
                self.assertEqual(q.word(ex.P+28), 0x553 if jump else 0xFF13)
                self.assertEqual(q.word(ex.P+0x5C), 0x375 if jump else 0x178)
                self.assertEqual(q.word(ex.P+0x20), 0xA153)
                self.assertEqual(q.word(ex.P+20), 0xA622)
                self.assertEqual(q.byte(ex.P+0x55), 0 if walk else 16)
                self.assertEqual(q.byte(ex.P+0x8A), 0)

    def check_jump_directions(self, template):
        # +$11 supplies the first terrain query. The arm direction at
        # +$69 can still disagree when the jump dispatch enters $9832.
        for right, arm, costs in (
            (True, 64, (18914, 19384, 19262)),
            (False, 0, (18934, 19318, 19368)),
            (True, 0, (18924, 19308, 19358)),
            (False, 64, (18924, 19394, 19272)),
        ):
            for direction, clocks in zip((0, 0x100, 0x200), costs):
                held = 0xC080 | direction
                q = ex.fork(template)
                q.trace = recovery.Trace(q)
                for offset, value in ((2, 6), (3, 0), (17, 98 if right else 34), (0x69, arm),
                                      (0x4F, 64), (0x51, 11), (0x52, 5), (0x53, 2), (0x54, 2),
                                      (0x57, 187), (0x33, 16), (0x7F, 0), (0x80, 0)):
                    q.put(ex.P + offset, value)
                for offset, value in ((26, 0), (28, 1363), (0x5C, 885), (0x36, held),
                                      (0x38, held), (0x3A, 0)):
                    q.put(ex.P + offset, value, 2)
                q.run(0xCEA4, stop=(0xCEA8,), limit=5000)
                pose = arm if not direction else 64 if direction == 0x100 else 0
                vx = 0 if not direction else 885 if pose else -885
                self.assertEqual((q.byte(ex.P + 17) & 64, q.byte(ex.P + 0x69)), (pose, pose))
                self.assertEqual((q.word(ex.P + 26), q.word(ex.P + 28)), (vx & 65535, 1299))
                self.assertEqual((q.byte(ex.P + 0x57), q.byte(ex.P + 0x58)), (0, 2))
                self.assertEqual(q.trace.elapsed, clocks)

    def check_held(self, template, startup=False):
        import test_x2_bank08_charge_switch as charge

        image = recovery.asm.load_game("X2")
        digest = sha256()
        counters = (-1, 0, 1, 18, 19) if startup else (20, 49, 79, 80, 99, 139, 140, 199, 200)
        for counter in counters:
            warm = charge.arm(image, 0)
            charge.warm(warm, counter)
            offsets = (0x57, 0x58, 0x5B, 0x5A, 0x82, 0x8E, 0x8F)
            for source, held, edge in ((20, 32, 32), (2, 32, 32), (0, 16, 16), (16, 48, 32), (16, 32, 0)):
                for marker in (0, 64):
                    q = ex.fork(template)
                    q.trace = recovery.Trace(q)
                    q.put(ex.P+0x7E, marker)
                    for k in offsets:
                        q.put(ex.P+k, warm.byte(ex.P+k))
                    if counter == -1:
                        q.put(ex.P+0x57, 187)
                    q.put(ex.P+0x33, source)
                    q.put(ex.P+0x36, 0x4100 | held, 2)
                    q.put(ex.P+0x38, 0x4100 | (held & ~edge), 2)
                    q.put(ex.P+0x3A, edge, 2)
                    q.run(0xCEA4, stop=(0xCEA8,), limit=5000)
                    self.assertEqual((q.word(ex.P+5), q.word(ex.P+8)), (140, 194))
                    self.assertEqual(q.byte(ex.P+0x57), min(200, counter+1))
                    if startup:
                        self.assertEqual(q.trace.count(0x08BC54), int(counter == 19))
                    digest.update(pack("<i13B", q.trace.elapsed, q.byte(ex.P+0x33),
                                       *(q.byte(ex.P+k) for k in offsets),
                                       q.byte(0xA4)//8, q.byte(0x1F38), q.byte(0xA2),
                                       q.trace.count(0x08BD4A), q.trace.count(0x08BE56)))
        expected = ("1a557a509bc6f8417c2b04a99106da17b0662f9a9d50027df7604ef26e9c0e91" if startup
                    else "a508e6b704f8ed935f6908a322a4f2317f5825e7add5482035167c64ee8d4deb")
        self.assertEqual(digest.hexdigest(), expected)

    def check_support(self, rows):
        from native_probe import Probe
        from test_x2_airborne_buster_work import PlayerTrace
        from test_x2_airborne_search import clocks

        image = recovery.asm.load_game("X2")
        import test_x2_reploid_entrance_work as entrance

        # A body can cross the margin on the same call as allocation.
        for n in (0, 1, 3, 40):
            for x, offset in ((53, 148), (196, 0)):
                cpu = entrance.spawn(image, n)
                entrance.handler(cpu)
                cpu.put(0x1E5D, x, 2)
                cpu.put(0x1E60, 584, 2)
                expected = 9038 if n == 40 else 4284 + 174*n
                self.assertEqual(entrance.handler(cpu), expected - offset)
                self.assertEqual(cpu.byte(entrance.BODY+1), 4)
                self.assertEqual(cpu.word(entrance.BODY+0x36), 0)
                mask = sum(bool(cpu.byte(entrance.FIRST + 32*i)) << i for i in range(40))
                self.assertEqual(mask, (1 << n) - 1)

        previous, current = (rows[t-FIRST].low for t in (571, 572))
        actor, support = 0xE18, 0x18F8
        self.assertEqual(crystal.word(previous, actor+0x36), support)
        for x, y, cost, retired in ((765, 561, 6012, False), (765, 560, 5992, True),
                                   (609, 560, 5844, True), (610, 560, 5992, True), (610, 561, 5848, False),
                                   (993, 561, 5848, False), (994, 560, 5844, True)):
            for linked in (True, False):
                q = Probe(image, d=actor, db=6)
                q._ram.update(enumerate(previous, 0x7E0000))
                for k in (5, 8):
                    q.put(ex.P+k, crystal.word(current, ex.P+k), 2)
                q.put(0x1E5D, x, 2)
                q.put(0x1E60, y, 2)
                q.put(actor+0x36, support if linked else 0, 2)
                q.trace = PlayerTrace(q)
                q.run(0xFCB3, limit=6000)
                self.assertEqual(sum(clocks(q)), cost - (124 if retired and not linked else 0))
                self.assertEqual(q.byte(actor+1), 4 if retired else 2)
                self.assertEqual(q.byte(support), 0 if retired and linked else 1)

    def check_weapon(self, rows):
        # Vary the free slot on the original weapon release, then clock
        # only actor $09 from consecutive snapshots of the same CPU run.
        image = recovery.asm.load_game("X2")

        def sample(t):
            return rows[t - FIRST].low

        def player(t, initial_speed=None, held=None):
            cpu = recovery.dash.initialize(image, sample(400))
            cpu._ram.update(enumerate(sample(t-1), 0x7E0000))
            cpu.s, cpu.a, cpu.x, cpu.y = 0x136, 0, 0, 0
            cpu._status(0x36)
            if initial_speed is not None:
                cpu.put(ex.P+0x1C, initial_speed & 65535, 2)
            recovery.dash.dispatch(cpu, crystal.word(sample(t), ex.P+0x36) if held is None else held)
            return cpu

        # $9BAF writes the slide speed to both +$1C and +$61. A fresh
        # jump skips the delay path that would otherwise clear +$1C.
        for speed in (-716, 0, 256, -512):
            for jump in (False, True):
                cpu = player(601, speed, 0xC100 if jump else 0x4100)
                self.assertEqual(cpu.word(ex.P+0x61), 0xFE00)
                self.assertEqual(cpu.word(ex.P+0x1C), 0xFE00 if jump else 0)
                self.assertEqual(cpu.byte(ex.P+2), 0x10 if jump else 0x12)

        for count in (0, 1, 2, 3, 10, 39, 40):
            cpu = player(403)
            for j in range(40):
                cpu.put(0x1818+32*j, int(j < count), 2)
            cpu.run(0xCEA8, stop=(0xCEBD,), limit=6000)
            self.assertEqual(cpu.trace.elapsed - 2862, 7910 if count == 40 else 1412 + 174*count)
        for t, expected in enumerate((2966, 1328, 1328, 1328, 1902, 1328, 1980, 740), 403):
            cpu = player(t)
            cpu.run(0xCEA8, stop=(0xCEBD,), limit=6000)
            for d in range(0x1818, 0x1D18, 32):
                if d != 0x1838:
                    cpu.put(d, 0, 2)
            cpu.trace.clear()
            cpu.run(0xCF39, stop=(0xCF3C,), limit=800)
            self.assertEqual(cpu.trace.elapsed - 7910 - 278, expected)
            self.assertEqual(cpu.byte(0x1838), int(t != 410))

        # $8EFC still handles the player and advances the animation on the
        # cleanup visit. $8DE3 clears both owners and the enemy's link.
        for t, plain, reload, contact in ((439, 13658, 14232, 196), (443, 13604, 14178, 196),
                                          (444, 9924, 10498, 0), (506, 9924, 10606, 0)):
            for timer in (1, 2):
                cpu = player(t)
                cpu.put(crystal.W+14, 0)
                cpu.put(crystal.W+19, timer)
                cpu.put(0x7EFA1B, 1)
                cpu.run(0xCEA8, stop=(0xCEBD,), limit=6000)
                self.assertEqual(cpu.trace.elapsed - 2862, reload if timer == 1 else plain)
                self.assertEqual(cpu.byte(crystal.W+19), 3 if timer == 1 else 1)
                self.assertEqual(cpu.byte(ex.P+44), contact)
                for address in (crystal.W, crystal.W+44, ex.P+170, 0x1F45, 0xD18, 0x7EFA1B):
                    self.assertEqual(cpu.byte(address), 0)

        # $08:CD5E runs even when this capture has zero vertical speed.
        formation = player(421)
        for y, expected in ((886, 886), (887, 890), (898, 890), (902, 890), (903, 906)):
            for right in (0, 64):
                cpu = ex.fork(formation)
                cpu.trace = recovery.dash.Trace(cpu)
                cpu.put(crystal.W+8, y, 2)
                cpu.put(crystal.W+17, 38 | right)
                cpu.run(0xCEA8, stop=(0xCEBD,), limit=6000)
                clocks = cpu.trace.start[0x018E9C] - cpu.trace.start[0x08CD5E]
                hit = y != 886
                self.assertEqual(cpu.word(crystal.W+8), expected)
                self.assertEqual(cpu.byte(crystal.W+43), 4 if hit else 0)
                self.assertEqual(clocks, (5752 if right else 5728) if hit else (12772 if right else 12700))

        # Run the complete actor on both sides of the solid. Vary the
        # player posture, both facing bits and the two-pixel correction.
        settled = player(439)
        digest = sha256()
        for descriptor in (0xA153, 0xB045):
            for owner in (0, 64):
                for facing in (0, 64):
                    for dx in (-23, -22, -1, 0, 1, 22, 23):
                        for dy in (-35, -34, -33, -32, -31, -28):
                            cpu = ex.fork(settled)
                            cpu.trace = recovery.dash.Trace(cpu)
                            cpu.put(ex.P+0x20, descriptor, 2)
                            cpu.put(ex.P+5, 720+dx, 2)
                            cpu.put(ex.P+8, 890+dy, 2)
                            cpu.put(ex.P+17, 34 | facing)
                            cpu.put(crystal.W+17, 38 | owner)
                            cpu.run(0xCEA8, stop=(0xCEBD,), limit=6000)
                            digest.update(pack("<iBBHH", cpu.trace.elapsed - 2862, cpu.byte(ex.P+44),
                                               cpu.byte(crystal.W+44), cpu.word(ex.P+5), cpu.word(ex.P+8)))
        self.assertEqual(digest.hexdigest(), "dd137056dab8c2c0313e8641d91333a0ff8923f60ceea4c98435d9c3feb89a3a")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_TASKS") and (FOLDER / "lists.bin").is_file(),
                         "Needs private Burner $D36D snapshots")
    def test_bizhawk(self):
        import x2_stage_task_clock as observer
        self.assertEqual(full.live.digest(FOLDER / "recording.bk2").upper(), full.live.reference("MB")["movie_sha256"].upper())
        memory = (FOLDER / "scene-memory.bin").read_bytes()
        self.assertEqual(len(memory), (LAST + 1) * 8192)
        entries = []
        visits = {t: [] for t in range(FIRST, LAST + 1)}
        with (FOLDER / "lists.bin").open("rb") as source:
            for t, pc, tick, *_ in observer.read_events(FOLDER / "tasks.csv", LAST):
                if t >= FIRST:
                    visits[t].append((pc, tick))
                if pc == 0xD36D:
                    low = source.read(8192)
                    self.assertEqual(len(low), 8192)
                    if t >= FIRST:
                        entries.append(submissions(low.__getitem__, lambda a: int.from_bytes(low[a:a+2], "little")))
            self.assertFalse(source.read(1))
        self.check_route(entries, ((t, memory[t*8192:(t+1)*8192], v) for t, v in visits.items()))


if __name__ == "__main__":
    unittest.main()
