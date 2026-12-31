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
        if pc in (0x8549, 0x851E) and 368 <= cpu.display <= 452 and self[-1] >> 16 in (1, 5, 8):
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

    def check_route(self, sprites, frames):
        # Compare the full independent observations, including the unimplemented suffix.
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
                self.assertEqual(tuple(pc for pc, _ in points), ex.POINTS)
                timing.update(b"".join(pack("<Q", tick) for _, tick in points))
                weapons.update(row + low[0x1FBA:0x1FBC] + bytes([low[ex.P+0xAA], low[0x1F45]]))
                shot = low[crystal.W:crystal.W+64]
                if shot[0]:
                    weapons.update(shot[4:10] + shot[26:30] + shot[19:22] + bytes([shot[23], shot[48]]))
                if t >= 439:
                    weapons.update(bytes([low[ex.P+44], shot[44], low[ex.P+0x5A], low[ex.P+0x5B], low[ex.P+0x82]]))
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
            (440, 0x08998F, 9), (443, 0x089C81, 10), (446, 0x08983B, 8)
        ])
        self.check_weapon(rows)

    def check_weapon(self, rows):
        # Vary the free slot on the original weapon release, then clock
        # only actor $09 from consecutive snapshots of the same CPU run.
        image = recovery.asm.load_game("X2")

        def sample(t):
            return rows[t - FIRST].low

        def player(t):
            cpu = recovery.dash.initialize(image, sample(400))
            cpu._ram.update(enumerate(sample(t-1), 0x7E0000))
            cpu.s, cpu.a, cpu.x, cpu.y = 0x136, 0, 0, 0
            cpu._status(0x36)
            recovery.dash.dispatch(cpu, crystal.word(sample(t), ex.P+0x36))
            return cpu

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
