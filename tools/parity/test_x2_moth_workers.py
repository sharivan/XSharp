"""P01. Task lifetimes, gate interactions and negative evidence controls for the two entries."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_workers as worker


def data():
    return json.loads(worker.DEST.with_suffix(".json").read_bytes())


def suspended(ret, x=0, p=0x25):
    low = bytearray(8192)
    s = 0x174 if ret < 0xAE00 else 0x16C
    low[0x40:0x42] = bytes((2, 1))
    for addr, value in ((0x44, s), (s+2, 0xFCAA), (s+4, x), (s+6, 0xADD0),
                        (0x17D, 0xAD85), (s+9, ret)):
        low[addr:addr+2] = value.to_bytes(2, "little")
    low[s+1], low[s+8] = p, 0x2A
    return low


class WorkerTests(unittest.TestCase):
    def test_regenerated_receipt_and_counters(self):
        rows = data()
        self.assertEqual(worker.render(rows), worker.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        cases = list(rows["cases"].values())
        self.assertEqual(sum(r["callbacks"] for r in cases), 55753)
        self.assertEqual(sum(r["ports"] for r in cases), 45995)
        self.assertEqual(sum(r["retained"] for r in cases), 95)
        self.assertEqual(sum(len(r["worker"]["deep"]) for r in cases), 13)
        self.assertEqual(sum(r["dma"] for r in cases), 4442)
        self.assertEqual(sum(r["payload"] for r in cases), 1356928)
        self.assertEqual([r["late"]["holds"] for r in cases], [[], []])

    def test_blocked_action_is_still_a_player_visit_and_corrects_after_the_return(self):
        cases = data()["cases"]
        for row in cases.values():
            pickup = row["heart"]
            self.assertFalse(set(row["holds"]) & set(range(pickup["start"], pickup["move"]+1)))
            self.assertEqual(pickup["heldCalls"], pickup["clear"]-pickup["start"])
            self.assertEqual(pickup["move"]-pickup["grants"][1], 2)
        step = cases["MN"]["heart"]["release"]
        self.assertEqual([b[1]-a[1] for a, b in zip(step, step[1:])], [640, -512])
        for case in ("MN", "MB"):
            for field in ("start", "heldCalls", "move", "clear"):
                rows = data()
                rows["cases"][case]["heart"][field] += 1
                with self.subTest(case=case, field=field), self.assertRaisesRegex(ValueError, "pickup"):
                    worker.verify(rows)

    def test_saved_return_and_flags_after_word_plx(self):
        for ret, reason in worker.REASONS.items():
            for x, status in ((0, 0x27), (8, 0x25), (0x8000, 0xA5)):
                low = suspended(ret, x)
                s = 0x174 if ret in (0xAD74, 0xADB9) else 0x16C
                self.assertEqual(worker.saved(low), (reason, s, status, x, 0xFCAA))
                registers = dict(sp=s+5, p=status, x=x, y=0xFCAA, post=255, db=6, d=0)
                self.assertEqual(worker.resume(low, registers), (reason, int(status != 0x25)))
                for bad in (dict(sp=s+3), dict(p=status ^ 2), dict(y=0), dict(post=0)):
                    with self.assertRaisesRegex(ValueError, "register or stack"):
                        worker.resume(low, {**registers, **bad})

    def test_fresh_start_is_not_a_return_and_malformed_stack_is_rejected(self):
        for pos in (0x40, 0x41, 0x44, 0x16D, 0x172, 0x174, 0x175, 0x17D):
            low = suspended(0xAE5A)
            low[pos] ^= 0x10 if pos == 0x16D else 3
            with self.subTest(pos=pos), self.assertRaises(ValueError):
                worker.saved(low)
        with self.assertRaisesRegex(ValueError, "caller"):
            worker.saved(suspended(0xAE6D))

    def test_retained_post_consumed_only_after_the_player(self):
        def hook(pc, t, **fields):
            return dict(frame=500, pc=pc, cycles=t, **fields)
        v = hook(worker.entry.VECTOR, 0, current=96, post=0)
        events = [v, hook(worker.entry.RTI, 1), hook(worker.POLL, 2, post=255),
                  hook(worker.RETAIN, 3, current=96, sp=0x2B5, post=255, p=16),
                  hook(worker.entry.ADMIT, 4), hook(worker.entry.PLAYER, 5),
                  hook(0x812B, 6), hook(worker.RESUME, 7, current=96, sp=0x2BA, post=0, p=32)]
        worker.check_decoder(events, v)
        for at, edit in ((2, dict(post=0)), (3, dict(current=16)), (3, dict(p=32)),
                         (5, dict(cycles=6)), (7, dict(sp=0x2B9)), (7, dict(post=255))):
            changed = events.copy()
            changed[at] = {**events[at], **edit}
            with self.assertRaises(ValueError):
                worker.check_decoder(changed, v)

    def test_detect_wrong_idle_or_task_totals_and_swapped_wait_causes(self):
        for path in (("late", "callbacks"), ("late", "idle"), ("play", "retained"), ("play", "payload"),
                     ("worker", "flags", 0), ("worker", "excess", 0, 0), ("worker", "exits", 2, 0),
                     ("worker", "suspensions", "decoder", 1), ("worker", "deep", 0, 2)):
            case = data()
            field = case["cases"]["MN"]
            for key in path[:-1]:
                field = field[key]
            field[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                worker.verify(case)
        case = data()
        case["cases"]["MB"]["worker"]["deep"][0][1] = "capacity"
        with self.assertRaisesRegex(ValueError, "descriptor"):
            worker.verify(case)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Private original X2 ROM")
    def test_actual_gate_at_equality_and_the_mandatory_marker_wait(self):
        image = worker.entry.asm.load_game("X2")
        self.assertEqual(worker.controls(image), data()["controls"])
        self.assertEqual(worker.gate(image, 0xFCA8, [63]), [[], 24, 0xFCA8, 95])
        self.assertEqual(worker.gate(image, 0xFCAA, [0, 0]), [["marker"], 32, 0xFCAB, 32])
        self.assertEqual(worker.gate(image, 0xFCAA, [64, 0, 64, 63]),
                         [["capacity", "marker", "marker"], 48, 0xFCAB, 95])
        for y, levels in ((0xFCA8, [64]), (0xFCAA, [63]), (0xFCAA, [255, 63]), (0xFCA8, [256])):
            with self.assertRaises(ValueError):
                worker.gate(image, y, levels)


@unittest.skipUnless(all(os.getenv(k) for k in ("XSHARP_TEST_MOTH_FULL", "XSHARP_TEST_SCENE_DIR", "XSHARP_TEST_ROM_X2")),
                     "Private paired X2 recordings and ROM")
class PairedWorkers(unittest.TestCase):
    def test_complete_capture_regeneration(self):
        actual = worker.evidence(*(Path(os.environ[k]) for k in ("XSHARP_TEST_MOTH_FULL", "XSHARP_TEST_SCENE_DIR")))
        self.assertEqual(actual, data())

    def test_final_floor_writer_on_the_first_free_player_call(self):
        from zipfile import ZipFile
        import native_x2_moth_hold as hold

        class Writes(hold.MothTask):
            where = None

            def _write(self, addr, value, bits):
                if self.where is not None and self.trace[-1] == 0x08D261:
                    self.where.append((self.d, self.x, self.m, self.ix, addr, bits, self.word(8) & 127,
                                       self.word(0), self.word(0x9E0), value & 65535, self.byte(0x9DF)))
                super()._write(addr, value, bits)

        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        base = Path(os.environ["XSHARP_TEST_MOTH_FULL"])
        image = worker.entry.asm.load_game("X2")
        for key, case in data()["cases"].items():
            i = case["heart"]["move"]
            normal = base/key/"normal"
            movie = normal/"recording.bk2"
            self.assertEqual(worker.live.digest(movie).upper(), worker.live.reference(key)["movie_sha256"].upper())
            with ZipFile(movie) as z:
                lines = z.read("Input Log.txt").decode("utf-8-sig").splitlines()
            pad = hold.nmi.buttons(lines[i+1])
            path = root/Path(worker.live.MOVIES[key][1]).stem/"scene-memory.bin"
            low = path.read_bytes()[(i-1)*8192:i*8192]
            rows = [r for r in worker.live.events(normal/"beam.csv", key+"ALL") if r["frame"] == i]
            vector = worker.live.single(rows, i, worker.entry.VECTOR)
            p = Writes(image, low)
            times = hold.from_vector(p, vector, low, pad)
            p.where = []
            times[0xCEA8] = times[0xCEA4]+p.part(0xCEA4, 0xCEA8)
            self.assertFalse(p.where)
            times[0xCF49] = times[0xCEA8]+p.part(0xCEA8, 0xCF49)
            hold.compare(rows, hold.moth.vblank_phase(i, vector["cycles"]), times)
            _, after, final = case["heart"]["release"]
            self.assertEqual(len(p.where), 1)
            d, x, m, ix, addr, bits, height, foot, old, new, fraction = p.where[0]
            self.assertEqual((d, x, m, ix, addr, bits), (0, 0x9D8, 16, 16, 0x9E0, 16))
            self.assertEqual((old*256+fraction, new*256+fraction), (after[1], final[1]))
            self.assertEqual((height-foot, new-old), (-2, -2) if key == "MN" else (0, 0))
            self.assertEqual((height, foot, old, new, fraction),
                             (0, 2, 593, 591, 0xCC) if key == "MN" else (6, 6, 591, 591, 0xCB))
            self.assertEqual(p.byte(0x9DF), fraction)
            self.assertEqual(p.byte(0xA07), 0)


if __name__ == "__main__":
    unittest.main()
