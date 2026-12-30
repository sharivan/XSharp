"""P01. Synthetic descriptor and flag tests, plus optional private two-route replay."""
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_nmi as nmi
from native_x3_poll_clock import NTSC


def setup():
    low = bytearray(8192)
    v = dict(frame=1, cycles=NTSC+225*1364+114, a=0x100, x=0xFF, y=0, p=0x37, d=0, db=6,
             sp=0x2FB, a1=0, a2=0, a3=0, a4=0, a5=0, a6=0, lengths="-", descriptors="-", post=0)
    return v, low


def receipt():
    return json.loads(nmi.DEST.with_suffix(".json").read_bytes())


class MothNmiTests(unittest.TestCase):
    def test_public_receipt_distinguishes_delayed_and_consumed_uploads(self):
        self.assertEqual(nmi.render(receipt()), nmi.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for key in ("MN", "MB"):
            for outer, inner in (("paths", "full"), ("totals", "cpu"), ("totals", "transfers"),
                                 ("gaps", "4910"), ("errors", "-1108"), ("first", 1)):
                data = receipt()
                data["cases"][key][outer][inner] += 1
                with self.subTest(key=key, field=inner), self.assertRaises(ValueError):
                    nmi.verify(data)
        data = receipt()
        data["cases"]["MN"]["near"][4][-1] = -1104
        with self.assertRaises(ValueError):
            nmi.verify(data)

    def test_general_descriptor_word_and_tile_overhead(self):
        v, low = setup()
        v["a4"] = low[0xA4] = 16
        low[0x503:0x505] = bytes([16, 1])
        low[0x50B] = 64
        v["descriptors"] = sha256(low[0x500:0x510]).hexdigest().upper()
        v["a6"] = low[0xA6] = 120
        v["lengths"] = "56/56"
        self.assertEqual(nmi.requests(low, v), ("ordinary", [272, 64], [56, 56], False))
        for address in (0xA4, 0xA6, 0x500, 0x503, 0x50F):
            other = low.copy()
            other[address] += 1
            with self.subTest(address=address), self.assertRaises(ValueError):
                nmi.requests(other, v)
        for bad in ("56/55", "56/56/0", "-", "256"):
            with self.assertRaises(ValueError):
                nmi.requests(low, dict(v, lengths=bad))

    def test_gate_precedes_both_flags_and_pending_work(self):
        v, low = setup()
        low[0x9D3] = 2
        low[0xA2] = v["a2"] = 2
        self.assertEqual(nmi.requests(low, v), ("partial", [], [], True))
        low[0xA1] = v["a1"] = 1
        self.assertEqual(nmi.requests(low, v), ("full", [], [], True))
        low[0x9A2] = 0xF0
        with self.assertRaises(ValueError):
            nmi.requests(low, v)
        low[0x9CE] = v["post"] = 255
        self.assertEqual(nmi.requests(low, v), ("held", [], [], False))

    def test_unknown_mode_or_secondary_queue_cannot_be_silently_charged(self):
        for address in (0x9D0, 0x9D1, 0x1F63, 0xA3, 0xA4, 0xA5):
            v, low = setup()
            low[address] = 1
            if 0xA3 <= address <= 0xA5:
                v[f"a{address-0xA0}"] = 1
            with self.subTest(address=address), self.assertRaises(ValueError):
                nmi.requests(low, v)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class NativeServiceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = nmi.asm.load_game("X2")

    def test_both_flags_take_one_full_transfer_and_a_post_preserves_both(self):
        v, low = setup()
        for post, a1, a2, cpu, lengths in ((0, 0, 0, 7392, [544]), (0, 1, 0, 7676, [544, 512]),
                                          (0, 1, 2, 7676, [544, 512]), (255, 1, 2, 5350, []),
                                          (0, 0, 1, 7668, [544, 96]), (0, 0, 2, 7668, [544, 96])):
            low[0x9CE], low[0xA1], low[0xA2] = post, a1, a2
            p, r = nmi.service(self.image, v, low, 0x400, [])
            self.assertEqual([n for _, _, n in r.schedule], lengths)
            self.assertEqual(r.cpu, cpu)
            self.assertEqual((p.byte(0xA1), p.byte(0xA2)), (a1, a2) if post else (0, 0))
            self.assertEqual((p.word(0xA8), p.word(0xAC)), (0x400, 0x400))

    def test_partial_offsets_rephase_later_dma(self):
        v, low = setup()
        low[0xA2], low[0xA4], low[0xA6], low[0x503] = 2, 8, 120, 16
        _, r = nmi.service(self.image, v, low, 0, [56, 56])
        other = nmi.control(self.image, v, low, 0, [56, 56], r)
        self.assertEqual(r.schedule, ((1530, 8, 544), (1904, 8, 96), (6192, 6, 16),
                                      (7256, 8, 56), (8068, 8, 56)))
        self.assertEqual(r.strobes[1][-1]-r.strobes[0][-1], 4910)
        self.assertEqual((r.dma-other.dma, r.end-other.end), (814, 1130))


@unittest.skipUnless(all(os.getenv("XSHARP_TEST_"+k) for k in ("MOTH_PAIRS", "SCENE_DIR", "CLOCK_BUILD")),
                     "Optional paired Moth capture, reference directories and XSharp assemblies")
class PrivateMothTests(unittest.TestCase):
    def test_original_instructions_ports_and_compiled_handlers(self):
        roots = [Path(os.environ["XSHARP_TEST_"+k]) for k in ("MOTH_PAIRS", "SCENE_DIR", "CLOCK_BUILD")]
        self.assertEqual(nmi.evidence(*roots), receipt())


if __name__ == "__main__":
    unittest.main()
