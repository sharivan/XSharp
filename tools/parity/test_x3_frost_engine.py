"""Public controls for the X3 sprite-list comparison, plus optional private assembly replay."""
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_frost_engine as study
from native_x3_catfish_scenes import Scene, buttons


# CF records five windows. The full FZ run used by origin/carry has
# a different stop point and hook list. Keep the legacy CF-only setup.
CLOCK_PAIR = os.getenv("XSHARP_TEST_X3_FROST_CF") or os.getenv("XSHARP_TEST_X3_FROST_PAIR")


def receipt():
    return json.loads(study.DEST.with_suffix(".json").read_bytes())


class FrostEngineTests(unittest.TestCase):
    def test_checked_in_aggregate_and_boundaries(self):
        data = receipt()
        self.assertEqual(study.render(data), study.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for parent, key in (("warm", "reads"), ("cold", "post"), ("reads", "nextTask")):
            obj = receipt()
            obj["matches"][parent][key] -= 1
            with self.assertRaises(ValueError):
                study.verify(obj)
        for parent, key in (("733", "pc"), ("787", "index"), ("827", "coldDelay"), ("828", "payloadBytes")):
            obj = receipt()
            obj["examples"][parent][key] += 1
            with self.assertRaises(ValueError):
                study.verify(obj)
        for key in ("submissions", "transfers", "held", "pageReads", "payloadBytes"):
            obj = receipt()
            obj["totals"][key] += 1
            with self.assertRaises(ValueError):
                study.verify(obj)
        obj = receipt()
        obj["censored"].pop()
        with self.assertRaises(ValueError):
            study.verify(obj)

    def test_capture_layout_and_movie_origin(self):
        first = buttons("|..|U......B...R|")
        second = buttons("|..|...R.S......|")
        self.assertEqual(first, 0x8810)
        self.assertEqual(second, 0x1100)
        for bad in ("|.P|............|", "|..|..|", "|..|.............|"):
            with self.assertRaises(ValueError):
                buttons(bad)
        scene = Scene("control", bytes(8192*3), (first, second))
        self.assertEqual((scene.pad(1), scene.pad(2)), (first, second))
        self.assertEqual(len(scene.sample(0)), 8192)
        for index in (0, 3, -1):
            with self.assertRaises(IndexError):
                scene.pad(index)
        with self.assertRaises(IndexError):
            scene.sample(3)

    def test_a_held_post_can_split_an_active_record(self):
        def event(frame, pc, clock, post=0):
            return dict(frame=frame, pc=pc, cycles=clock, post=post)
        a, b, c = study.cat.VECTOR, study.cat.MAIN, study.LIST
        rows = [event(1, a, 0), event(1, b, 1), event(1, c, 2), event(1, 0x038FA7, 3),
                event(2, a, 4, 255), event(2, 0x038FDF, 5), event(2, study.PAGE, 6),
                event(2, study.POLL, 7), event(2, study.POLL, 8), event(2, study.RETURN, 9)]
        tail = [event(3, pc, 10+j) for j, pc in enumerate((a, b, c, 0x038FA7, 0x038FDF,
                                                          study.PAGE, study.POLL, study.RETURN))]
        vectors, cases, cut = study.windows(rows+tail)
        self.assertEqual((len(vectors), list(cases), cut), (3, [1], [3]))
        self.assertEqual(cases[1][4], (1, 2, 1))
        self.assertEqual([e["frame"] for e in cases[1][:4]], [1, 2, 3, 3])
        for bad in (rows, rows[:-1]+tail, rows[1:]+tail, rows[:5]+rows[6:]+tail, rows+tail+tail):
            with self.assertRaises(ValueError):
                study.windows(bad)

    def test_only_payload_bytes_transfer_and_the_first_palette_wins(self):
        block = bytearray(8192)
        block[0x503:0x505] = bytes([64, 1])
        req = dict(post=0, a1=1, a2=1, a3=0, a4=8, a5=0, a6=80, lengths="64/8",
                   descriptors=sha256(block[0x500:0x508]).hexdigest())
        self.assertEqual(study.requests(req, block), (5, 544+512+320+72))
        self.assertEqual(study.requests(dict(req, a1=0), block), (5, 544+96+320+72))
        self.assertEqual(study.requests(dict(req, a1=0, a2=0), block), (4, 544+320+72))
        for key, value in (("post", 255), ("a3", 1), ("a5", 8), ("a6", 72), ("a4", 7),
                           ("lengths", "64/0"), ("descriptors", "-")):
            with self.assertRaises(ValueError):
                study.requests(dict(req, **{key: value}), block)
        block[0x505] = 1
        with self.assertRaises(ValueError):
            study.requests(req, block)

    def test_native_stack_and_beam_units(self):
        irq = dict(ResumePc=0x8131, AcceptedAt=1000, StackPointer=0x138)
        vector = dict(stacked=0x8131, cycles=1094, sp=0x134)
        self.assertEqual(study.matches(irq, vector), (True, True, True))
        self.assertEqual(study.matches(irq, dict(vector, cycles=1000, sp=0x138)), (True, False, False))
        anchor = study.cat.Phase(1, 0, True)
        self.assertEqual(study.beam(anchor, dict(frame=1, cycles=0, h=0, v=225)), (0, 225, True))
        self.assertEqual(study.beam(anchor, dict(frame=1, cycles=37*1364-4, h=0, v=0)), (0, 0, False))

    @unittest.skipUnless(CLOCK_PAIR and all(os.environ.get(k) for k in
                         ("XSHARP_TEST_ROM_X3", "XSHARP_TEST_X3_CAPTURES", "XSHARP_TEST_ASSEMBLIES")),
                         "Requires private paired BSNES runs, X3 references and a compatible .NET build")
    def test_managed_clock(self):
        self.assertEqual(study.evidence(Path(CLOCK_PAIR), Path(os.environ["XSHARP_TEST_X3_CAPTURES"]),
                                        Path(os.environ["XSHARP_TEST_ASSEMBLIES"])), receipt())


if __name__ == "__main__":
    unittest.main()
