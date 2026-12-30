"""P04. Linux callbacks and channel-zero requests for the approach to the Moth capsule."""
from pathlib import Path
import json
import os
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_moth_reaching as live


def packet(kind, length):
    writer, = (pc for pc, label in live.WRITERS.items() if label == kind)
    setup = (*live.SETTINGS[kind], 0, 96, 0, length & 255, length >> 8)
    values = [dict(frame=1, bus=0x064300+i, value=n) for i, n in enumerate(setup)]
    return values + [dict(frame=1, bus=0x06420B, value=1, pc=writer, cycles=2000)]


class CaptureContract(unittest.TestCase):
    def test_public_receipt_and_independent_cpu_totals(self):
        def read():
            return json.loads(live.RECEIPT.read_bytes())

        self.assertEqual(live.render(read()), live.RECEIPT.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("proof", "samples"), ("proof", "images"), ("proof", "callbacks"),
                     ("measurements", "blocked", 1), ("measurements", "fetch", 2),
                     ("measurements", "vector", 3), ("measurements", "transfers", "oam", 1),
                     ("measurements", "ports"), ("proof", "warnings", 1, "x11BadMatch")):
            bad = read()
            target = bad
            for k in path[:-1]:
                target = target[k]
            target[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                live.render(bad)

    def test_window_and_final_read_only_gate(self):
        self.assertEqual(live.live.reference(live.CASE)["inputs"], live.END)
        with TemporaryDirectory() as folder:
            for mode in live.live.MODES:
                lua = live.script(Path(folder), mode)
                self.assertIn("local LAST = 967", lua)
                self.assertIn("client.SetSoundOn(false)", lua)
                self.assertIn("movie.getreadonly()", lua)
                self.assertIn("(extra[site] and (i<630 or i>647))", lua)
                self.assertIn("local last=i==LAST and movie.length()==i", lua)
                self.assertIn("local STEP = "+str(mode == "paused-a").lower(), lua)
                self.assertIn(" or ".join("i=="+str(i) for i in live.SCREENS), lua)
            with self.assertRaises(ValueError):
                live.script(Path(folder), "skip")

    def test_all_seven_transfers_and_length_reset(self):
        for kind, size in (("oam", 544), ("full", 512), ("partial", 96), ("wide", 4096),
                           ("tiles", 32), ("general", 64), ("pair", 2)):
            rows = packet(kind, size)
            self.assertEqual(live.requests(rows)[1], [(kind, size, 2000)])
            with self.assertRaises(ValueError):
                live.requests(rows + rows[-1:])

    def test_incomplete_channel_or_unexpected_writer(self):
        values = packet("oam", 544)
        for rows in (values[1:], values[:-1]+[dict(values[-1], pc=0)],
                     values[:-1]+[dict(values[-1], value=2)],
                     [dict(values[0], value=1)]+values[1:], packet("oam", 0)):
            with self.assertRaises(ValueError):
                live.requests(rows)

    def test_no_extra_sites_outside_the_pointer_window(self):
        for display in (629, 648):
            with self.assertRaisesRegex(ValueError, "outside"):
                live.measure([dict(frame=display, pc=live.EXTRA[0])], [])


@unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_REACH_PAIR") and os.environ.get("XSHARP_TEST_SCENE_DIR"),
                     "Requires both complete private callbacks and the previous low-WRAM observations")
class PairedCapture(unittest.TestCase):
    def test_every_callback_port_write_and_selected_screen(self):
        data = live.paired(Path(os.environ["XSHARP_TEST_X2_REACH_PAIR"]), Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        self.assertEqual(data, json.loads(live.RECEIPT.read_bytes()))


if __name__ == "__main__":
    unittest.main()
