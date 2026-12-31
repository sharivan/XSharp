"""R48. Verify separate clocks for the Kaiser transition and agree with the paired full output."""
from hashlib import sha256
import os
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

import linux_x3_kaiser_live as live
import linux_x3_kaiser_display as display
from native_x3_object_order import execute

BASE = os.environ.get("XSHARP_TEST_KAISER_LIVE")


class Observer(unittest.TestCase):
    def test_observer_identity_controls_and_order(self):
        expected = ("8aff217a3ec4a16f4ba7a39f786ab309db5b9d2c80b59e3e69f7ad231ade891a",
                    "4c72a54223b17d9807742d577f86e5c97abf4098214ab936af775078dd614e41")
        with TemporaryDirectory() as work:
            root = Path(work).resolve()
            for mode, digest in zip(live.MODES, expected, strict=True):
                lua = live.script(root, mode).replace(root.as_posix(), "/PLACE")
                self.assertEqual(sha256(lua.encode()).hexdigest(), digest)
                self.assertEqual(lua.count("memory.write_u8("), 4)
                self.assertLess(lua.index("emu.frameadvance()"), lua.index("if STEP then client.pause() end"))
                self.assertLess(lua.index("if STEP then client.pause() end"), lua.index("  display(n)"))
            with self.assertRaises(ValueError):
                live.script(root, "turbo")
        with self.assertRaises(ValueError):
            live.script(display.asm.ROOT, "normal")

    def test_latch_order_and_noncontiguous_buffers(self):
        self.assertEqual(display.scroll((204, 2)), 716)
        for writes in ((), (0,), (0, 255, 0), (0, 256)):
            with self.assertRaises(ValueError):
                display.scroll(writes)
        raw = bytearray(live.SIZE * 2)
        raw[live.SIZE+25:live.SIZE+29] = bytes((204, 2, 0, 254))
        low, oam, cgram = live.state(raw, live.FIRST+1)
        self.assertEqual((len(oam), len(cgram)), (544, 512))
        self.assertEqual(live.read(low, 0xB9, 2), 716)
        self.assertEqual(live.read(low, 0xBB, 2, signed=True), -512)
        for n in (live.FIRST-1, live.FIRST+2):
            with self.assertRaises(ValueError):
                live.state(raw, n)
        for a in (0xFF, 0x39F, 0x3BF, 0xD57, 0x1C9FF, 0x1CBFF):
            with self.assertRaises(ValueError):
                live.read(low, a, 2)

    def test_incomplete_and_reordered_device_rows(self):
        header = "frame,at,tick,v,h,pc,logic,value,x,caller,id,px,py,attr,group,pose,bias,camx,camy,held\n"
        one = f"{live.FIRST},{0x062108},100,230,42,{0x059A71},178,88\n"
        with TemporaryDirectory() as work:
            path = Path(work)
            for rows in (one+one, one.replace("100,", "0,"), one.replace(",88", ""),
                         one.replace(str(0x062108), str(0x038F70))):
                (path/"events.csv").write_text(header+rows, encoding="ascii")
                with self.assertRaises(ValueError):
                    list(live.events(path))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3") and BASE, "Requires private X3 and two full openings")
class PhysicalKaiser(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene, cls.pixels, cls.warnings = display.evidence(Path(BASE))
        cls.colors, cls.frames = display.measure(cls.scene)

    def test_pair_and_capture_identity(self):
        self.assertEqual(self.scene.last, 7500)
        self.assertEqual(len(self.scene.visits), 375)
        self.assertEqual(sum(1 for _ in live.events(self.scene.folder)), 89123)
        self.assertEqual(len(list(self.scene.folder.glob("vram-*.bin"))), 63)
        self.assertEqual([w["waterboxHashMismatch"] for w in self.warnings], [0, 0])
        self.assertEqual(self.pixels, "a06060b63c4717d9cb6047af31636bec3e1d36b1add476bb6b1de4f8d895591f")

    def test_no_advance_on_the_49_held_displays(self):
        states = [self.scene.active(n) for n in range(6349, 6399)]
        self.assertEqual({(c.start, dma) for c, dma in states}, {(6348, 6349)})
        self.assertEqual(self.scene.active(6399)[0].start, 6398)
        self.assertEqual([self.scene.field(n, 0x09CC) for n in (6348, 6349, 6398, 6399)], [161, 162, 162, 163])
        self.assertEqual([self.scene.field(n, 0x0D5B) for n in (6398, 6399)], [0, 2])
        domains = live.ascent.domain_history(self.scene.folder/"domains.csv", live.LAST)
        self.assertEqual(len({tuple(row[2:5]) for row in domains[6349:6400]}), 1)

    def test_compare_software_worker_to_physical_coordinates(self):
        for n in (6028, 6035, 6347, 6543):
            command, _ = self.scene.active(n)
            self.assertEqual(execute(self.scene.image, command), command.project(self.scene.image))
        self.assertEqual(display.owner(self.scene.active(6028)[0]),
                         ((0x0D58, 0x085F, 57, 40), (0x0D98, 0x0444, 57, 0),
                          (0x0DD8, 0x0044, 57, 11), (0x0E18, 0x0244, 41, 14)))

    def test_scroll_color_and_first_object_selection(self):
        self.assertEqual(self.colors, ((5485, 5486, 6034, 6035, 6266, 6267),
                                       (5636, 5637, 6034, 6035, 6266, 6267)))
        self.assertEqual(sum(d.accepted for d in self.frames.values()), 279456)
        self.assertEqual(sum(d.skipped for d in self.frames.values()), 0)
        self.assertEqual([self.frames[n].h for n in range(5597, 5602)], [768, 752, 736, 720, 716])
        self.assertEqual([self.frames[n].colored for n in range(6027, 6036)], [0]*8+[4406])
        reveal = self.frames[6035]
        self.assertEqual((reveal.shared, reveal.hidden, reveal.other, reveal.distinct),
                         ((124, 504, 747, 145), 145, 41, 0))
        self.assertEqual(reveal.earlier, (((0x1898, 0x0E18), 10),))
        ready = self.frames[6347]
        self.assertEqual((ready.shared, ready.hidden, ready.distinct), ((124, 504, 747, 155), 155, 132))
        self.assertEqual(ready.witnesses[0], (0x0D58, 163, 93, 32, 207, 90, "OBJ3"))
        self.assertEqual(ready.witnesses[-1], (0x0E18, 140, 96, 84, 207, 90, "BG2H"))
        self.assertEqual(self.frames[6543].earlier, (((0x10D8, 0x0E18), 5),))

    def test_checked_in_report(self):
        self.assertEqual(display.DEST.read_text(encoding="utf-8"),
                         display.render(self.pixels, self.colors, self.frames))


if __name__ == "__main__":
    unittest.main()
