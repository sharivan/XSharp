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
        if pc == 0x8549 and 368 <= cpu.display <= 400 and self[-1] >> 16 == 8:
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
        ):
            section = [record for _, record in sprites[index:index+length]]
            self.assertEqual(sum(sum(row[:7]) for row in section), count)
            self.assertEqual(sha256(b"".join(section)).hexdigest(), digest)
            index += length

        events, states, linked, selected = sha256(), sha256(), sha256(), sha256()
        visits = 0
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
        self.assertEqual(cpu.commands, [(377, 0x08BD4A, 3), (394, 0x089D12, 10), (395, 0x08BD4A, 3)])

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
