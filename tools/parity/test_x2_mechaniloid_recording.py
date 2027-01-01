"""X2 opening stage. Keep hardware order separate from the X3 cave room."""

from hashlib import sha256
from io import BytesIO
import json
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))

import linux_x2_mechaniloid as live
import linux_x2_mechaniloid_clock as timing
import linux_x3_tunnel as ppu


class InterleavedPlanes(unittest.TestCase):
    def test_mode_two_orders_each_object_priority_between_the_two_maps(self):
        clear, low, high = (False, 0), (False, 1), (True, 2)

        def source(first, second, priority):
            return ppu.visible_source(first, second, (priority, 3), mode=2)[0]

        self.assertEqual("OBJ3", source(high, high, 3))
        self.assertEqual("BG1H", source(high, high, 2))
        self.assertEqual("OBJ2", source(low, high, 2))
        self.assertEqual("BG2H", source(low, high, 1))
        self.assertEqual("OBJ1", source(low, low, 1))
        self.assertEqual("BG1L", source(low, low, 0))
        self.assertEqual("OBJ0", source(clear, low, 0))
        self.assertEqual(("BG2L", 1), ppu.visible_source(clear, low, None, mode=2))
        with self.assertRaises(ValueError):
            ppu.visible_source(clear, clear, None, mode=7)


class ControllerReference(unittest.TestCase):
    def test_paired_observer_is_input_only_and_starts_at_power_on(self):
        with TemporaryDirectory() as directory:
            normal, paused = (live.script(Path(directory), m) for m in ppu.MODES)
        self.assertIn("local paused = false", normal)
        self.assertEqual(normal.replace("local paused = false", "local paused = true"), paused)
        for token in ("memory.write", "savestate.", "movie.load", "memory.usememorydomain"):
            self.assertNotIn(token, normal)
        for token in ("not movie.isloaded() and emu.framecount()==0", "emu.framecount()==n",
                      "client.ispaused()==paused", "client.speedmode(100)", "not client.GetSoundOn()",
                      "joypad.set(keys,1)", "client.screenshot(", "emu.frameadvance()", live.read_pad()):
            self.assertIn(token, normal)
        self.assertEqual(10350, sum(1 for _ in live.pad_lines(live.read_pad())))
        self.assertEqual(live.CONTROLLER, sha256(live.read_pad().encode("ascii")).hexdigest())

    def test_hatch_observer_preserves_the_controller_and_keeps_site_samples_separate(self):
        with TemporaryDirectory() as directory:
            folder = Path(directory)
            ports = timing.script(folder, ports=True)
            hatch = timing.script(folder, hatch=True)
            self.assertEqual(hatch, timing.script(folder, ports=True, hatch=True))
            self.assertNotIn("hatch.csv", ports)
            self.assertIn("hatch.csv", hatch)
            for token in ("memory.write", "savestate.", "movie.load", "client.screenshot("):
                self.assertNotIn(token, hatch)
            for token in ("emu.framecount()==0", "emu.framecount()==n", "not client.GetSoundOn()",
                          "0x01DDBB,0x01DDC8,0x01DDCB,0x01DDCF", "if hatch(pc,r) then return end"):
                self.assertIn(token, hatch)
            self.assertEqual(hatch[hatch.index(" local handles={}"):].replace(" door:close()\n", ""),
                             ports[ports.index(" local handles={}"):])
            base = folder / "7-11-WRAM.bin"
            extra = folder / "hatch_7_11-WRAM.bin"
            base.write_bytes(b"original")
            first = timing.snapshots(folder, "*-*-WRAM.bin")
            extra.write_bytes(b"earlier")
            self.assertEqual(first, timing.snapshots(folder, "*-*-WRAM.bin"))
            second = timing.snapshots(folder, "hatch_*-WRAM.bin")
            extra.write_bytes(b"Earlier")
            self.assertNotEqual(second, timing.snapshots(folder, "hatch_*-WRAM.bin"))
            extra.write_bytes(b"earlier")
            extra.rename(folder / "hatch_7_10-WRAM.bin")
            self.assertNotEqual(second, timing.snapshots(folder, "hatch_*-WRAM.bin"))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CF0_PORTS"), "Requires a private X2 control trace")
    def test_control_visits_match_the_pinned_memory_and_clocks(self):
        folder = Path(os.environ["XSHARP_TEST_X2_CF0_PORTS"])
        result = timing.verify(folder, ports=True, hatch=(folder / "hatch.csv").is_file())
        self.assertEqual((6870, 66), (result["fields"], result["samples"]))

    def test_missing_or_mismatched_inputs_domains_and_pixels_fail(self):
        with TemporaryDirectory() as directory, patch.object(ppu, "pixels", BytesIO.read):
            roots = [Path(directory)/mode for mode in ppu.MODES]
            runs = "1- 1RY"
            pad = "1\t\n2\tRY\n"
            domains = "frame," + ",".join(ppu.DOMAINS) + "\n"
            for n in (1, 2):
                domains += str(n) + ("," + "AB"*32)*len(ppu.DOMAINS) + "\n"
            for folder in roots:
                folder.mkdir()
                (folder/"1.png").write_bytes(b"first")
                (folder/"2.png").write_bytes(b"last")
                (folder/"domains.csv").write_text(domains)
                (folder/"pad.tsv").write_text(pad)
            summary = live.compare_frames(*roots, 2, runs)
            self.assertEqual(summary["rgba"], sha256(b"firstlast").hexdigest())
            self.assertEqual(summary["pad"], sha256(pad.encode()).hexdigest())
            with self.assertRaisesRegex(ValueError, "Controller mismatch at 2"):
                live.compare_frames(*roots, 2, "1- 1R")
            for file, modified, reason in (
                ("2.png", b"changed", "RGBA mismatch at 2"),
                ("pad.tsv", pad.replace("RY", "Y").encode(), "Controller mismatch at 2"),
                ("domains.csv", domains.replace("AB", "19", 1).encode(), "WRAM:131072 mismatch at 1"),
                ("domains.csv", domains.replace("\n2,", "\n3,").encode(), "Missing or extra frame"),
            ):
                target = roots[1]/file
                target.write_bytes(modified)
                with self.assertRaisesRegex(ValueError, reason):
                    live.compare_frames(*roots, 2, runs)
                target.write_bytes((roots[0]/file).read_bytes())
            (roots[1]/"extra.png").touch()
            with self.assertRaisesRegex(ValueError, "Unexpected image count"):
                live.compare_frames(*roots, 2, runs)

    def test_reference_confirms_touchdown_and_embedded_order_in_both_entrances(self):
        data = json.loads((live.ROOT/"paired.json").read_text(encoding="utf-8"))
        self.assertEqual((live.CONTROLLER, live.LENGTH, "BSNESv115+", [256, 224], 100),
                         (data["controller"], data["paired"]["frames"], data["core"], data["size"], data["speed"]))
        self.assertEqual(set(ppu.DOMAINS), data["paired"]["domains"].keys())
        self.assertEqual("53f6df09eb873126f322f00b3281627717b091f3a377a47d77c41fd4ac6fd004", data["paired"]["rgba"])
        self.assertEqual(sha256("".join(live.pad_lines(live.read_pad())).encode()).hexdigest(), data["paired"]["pad"])
        self.assertEqual(set(map(str, live.COMPOSITES)), data["planes"].keys())
        self.assertEqual(data["planes"].keys(), data["paired"]["samples"].keys())
        for frame, entry in data["planes"].items():
            self.assertEqual(256*224, sum(entry["pixels"].values()))
            self.assertLess(entry["scrollFrom"], int(frame))
        for path, sequence in (("first", (5419, 5464, 5465, 5496, 5500, 5741, 5806, 5851, 5852)),
                               ("retry", (6865, 6911, 6912, 6941, 6947, 7188, 7253, 7298, 7299))):
            gate = data[path]
            self.assertEqual(sequence, tuple(gate[k] for k in ("fall", "ready", "wait", "land", "assembled",
                                                               "headFront", "meter", "walk", "input")))
            before = data["submission"][str(gate["walk"])]
            after = data["submission"][str(gate["input"])]
            self.assertEqual(21, len(after))
            self.assertEqual([0xED8, 0, 0x2B], before[1])
            self.assertEqual([0xED8, 4, 0x1B], after[1])
            self.assertEqual([0xF18, 0, 0x2B], after[2])
            self.assertTrue(all(row[1:] == [4, 0x1B] for row in after[8:10]))
        first = data["submission"]["5501"]
        self.assertEqual(22, len(first))
        self.assertEqual([0xD98, 6, 0x28], first[0])
        self.assertEqual([0x1858, 4, 0x28], first[7])
        self.assertEqual([0xD98, 4, 0x28], data["submission"]["5741"][0])
        self.assertEqual(21, len(data["submission"]["5741"]))
        self.assertNotIn("OBJ2", data["planes"]["5528"]["pixels"])
        self.assertEqual(166, data["planes"]["5529"]["pixels"]["OBJ2"])
        self.assertNotIn("OBJ1", data["planes"]["5852"]["pixels"])
        self.assertEqual(3672, data["planes"]["5853"]["pixels"]["OBJ1"])
        self.assertEqual(dict(handWrist=703, pinShoulder=60, wristJoint=36),
                         {key: value["visible"] for key, value in data["order"].items()})

    def test_defeat_changes_the_planes_and_the_exit_starts_before_the_last_fragment_retires(self):
        data = json.loads((live.ROOT/"paired.json").read_text(encoding="utf-8"))
        self.assertEqual([32, 29, 26, 23, 20, 17, 14, 11, 8, 5, 2, 0], [hp for _, hp in data["defeat"]["hp"]])
        self.assertEqual([[9332, 0], [9333, 2], [9393, 6], [9622, 16], [9682, 8], [9697, 10],
                          [9817, 12], [9847, 14]], data["defeat"]["phases"])
        before, after = (data["submission"][str(n)] for n in (9696, 9697))
        self.assertEqual([v[:2] for v in before], [v[:2] for v in after])
        self.assertEqual([0xA8, 0xBB, 0xBB, 0x39, 0x79], [v[2] for v in after[:5]])
        self.assertEqual([3, 7, 4, 3, 4, 7, 4, 6, 4, 7, 7, 3, 5, 4, 4, 4],
                         [v["pose"] for v in data["fragments"][4:]])
        self.assertEqual([80, 80, 128, 128] + [64]*16, [v["gravity"] for v in data["fragments"]])
        self.assertEqual([[64, 1792], [64, 2304], [128, 2048], [128, 4608]],
                         [v["speed"] for v in data["fragments"][:4]])
        self.assertEqual([[10102, 30, 4], [10103, 26, 0], [10104, 26, 4], [10105, 26, 6], [10106, 26, 8],
                          [10138, 26, 12], [10146, 26, 14], [10162, 24, 0]], data["defeat"]["exit"])
        self.assertEqual([[10084, 4], [10112, 1], [10127, 0]], data["defeat"]["remaining"][-3:])
        for frame, count in ((10104, 111), (10108, 80), (10110, 0)):
            plane = data["planes"][str(frame)]["pixels"]
            self.assertFalse({"BG2L", "BG2H"} & plane.keys())
            self.assertEqual(count, plane.get("OBJ2", 0))

    def check_loader(self, folder, gates):
        # Field-end observations can be between decoder polls. The clock starts
        # at X's first falling visit, not at the beginning of the request.
        for path, ticks, last, flags, digest in (
            ("first", 46, (278,), (3, 0), "fee6a8a96d253c9bbb711c3dca8442d0a79798c6ac478662d66167ec7da3a884"),
            ("retry", 47, (582, 315), (4, 5), "44c66245c96be458f90f1d09d0b864d23c4d0c0a3381e38f70ac0297a1889326"),
        ):
            gate = gates[path]
            ram = {n - gate["fall"]: live.read(folder, n) for n in range(gate["load"], gate["wait"] + 1)}
            self.assertEqual(list(range(-28, ticks + 1)), list(ram))
            self.assertEqual([1] * 27 + [2] * ticks + [0, 0], [r[0x40] for r in ram.values()])
            self.assertEqual([0xFF] * 27 + [0] * (ticks + 2), [r[0x9CE] for r in ram.values()])
            # $08:BE18 consumes X's display timer only on gameplay visits.
            # Its copy clears both request bytes, then reasserts $A2. A
            # later stage palette command can still raise $A1 before NMI.
            timer, level, selector = (0, 0, 0) if path == "first" else (1, 2, 0)
            for t, r in ram.items():
                copy = False
                if t >= 0 and level:
                    timer -= 1
                    if timer == 0:
                        copy = True
                        timer = 2
                        selector ^= 2
                self.assertEqual((timer, level, selector, int(copy)), (r[0xA32], r[0xA33], r[0xA5A], r[0xA2]),
                                 (path, t))
            running = [(t, r[0x98]) for t, r in ram.items() if r[0xF5]]
            self.assertEqual([(t, 6) for t in range(-1, 19)] + [(t, 5) for t in range(21, ticks - 9)], running)
            self.assertEqual(last, tuple(live.u16(ram[t], 0xFB) for t in range(36, ticks - 9)))
            key5 = [ram[t] for t, key in running if key == 5]
            self.assertEqual(flags, (sum(bool(r[0xA1]) for r in key5),
                                     sum(not r[0xA1] and bool(r[0xA2]) for r in key5)))
            self.assertEqual([32] * 6 + [16], [ram[t][0x1F38] for t in range(ticks - 8, ticks - 1)])
            self.assertEqual(2, ram[ticks - 1][0xD19])
            self.assertEqual((4, 33), (ram[ticks][0xD19], ram[ticks][0xD4B]))
            fields = (0x40, 0x90, 0x98, 0xF5, 0xFB, 0xFC, 0xA1, 0xA2, 0xA4, 0x1F38,
                      0x9CB, 0x9CC, 0x9CE, 0xD19, 0xD4B, 0x9DA, 0x9DB)
            self.assertEqual(digest, sha256(bytes(r[i] for r in ram.values() for i in fields)).hexdigest())

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and os.environ.get("XSHARP_TEST_X2_CF0"),
                         "Requires the X2 US image and the private CF-0 runs")
    def test_stationary_beam_admits_the_held_button_before_the_first_displacement(self):
        from annotated_routines import load_game
        from native_probe import Probe

        image = load_game("X2")
        player = 0x09D8
        # One initial snapshot per run. Only the input history changes outside
        # the original player dispatch. The door script runs after this pass.
        for mode in ppu.MODES:
            folder = Path(os.environ["XSHARP_TEST_X2_CF0"]) / mode
            cpu = Probe(image, db=6)
            for address, value in enumerate(live.read(folder, 6508)):
                cpu.put(address, value)
            for frame in range(6509, 6603):
                if frame > 6509:
                    old = cpu.word(player + 0x36)
                    cpu.put(player + 0x38, old, 2)
                    cpu.put(player + 0x36, 0x4000, 2)
                    cpu.put(player + 0x3A, 0x4000 & ~old, 2)
                cpu.trace.clear()
                cpu.run(0x089428, limit=6000)
                self.assertEqual(int(frame >= 6510), cpu.trace.count(0x08BBD1), (mode, frame))
                self.assertEqual(int(frame == 6510), cpu.trace.count(0x08BC1F), (mode, frame))
                self.assertEqual(int(frame >= 6511), cpu.trace.count(0x08A60A), (mode, frame))
                expected = live.read(folder, frame)
                fields = (2, 3, 7, 8, 9, 0x1C, 0x1D, 0x57, 0x58, 0x5B)
                self.assertEqual(bytes(expected[player + i] for i in fields),
                                 bytes(cpu.byte(player + i) for i in fields), (mode, frame))

    def check_hatch(self, folder):
        # The retry holds Y throughout the beam, scroll and landing. The
        # ordinary entrance uses a fall pose instead of the beam.
        def sample(frame):
            ram = live.read(folder, frame)
            player = ram[0x9D8:0xA98]
            return (player[2], player[3], player[0x17] & 127, player[0x6E],
                    live.u16(ram, 0x9E0), player[7], live.u16(ram, 0x9F4),
                    player[0x57], player[0x58], ram[0x1F27])

        self.assertEqual((0x22, 2, 60, 1, 736, 0, 0xF800, 92, 6, 1), sample(6602))
        for f in range(6603, 6865):
            mode, sub, pose, lock, y, fraction, speed, counter, charge, gate = sample(f)
            self.assertEqual((0x18, 0, 60, 92, 6), (mode, sub, pose, counter, charge), f)
            self.assertEqual((1, 1) if f < 6837 else (0x80, 0), (lock, gate))
        self.assertEqual((0x1E, 2, 27, 0x80, 811, 192, 0, 92, 6, 0), sample(6865))
        self.assertEqual((0x1E, 2, 27, 0x80, 812, 0, 0xFFC0, 92, 6, 0), sample(6866))
        self.assertEqual((0x1E, 4, 0, 0x80, 1183, 128, 0xFA80, 92, 6, 0), sample(6942))
        self.assertEqual((0, 2, 0, 0, 1183, 128, 0, 93, 6, 0), sample(7299))
        self.assertEqual((0x1E, 2, 27, 0x80, 809, 231, 0, 69, 0, 0), sample(5419))

    def test_private_replay_when_available(self):
        directory = os.environ.get("XSHARP_TEST_X2_CF0")
        if not directory:
            self.skipTest("Requires both private X2 CF-0 BizHawk runs")
        actual = live.compare(*((Path(directory)/mode).resolve(strict=True) for mode in ppu.MODES))
        reviewed = json.loads((live.ROOT/"paired.json").read_text(encoding="utf-8"))
        self.assertEqual(reviewed.keys(), actual.keys())
        for key in actual.keys() - {"warnings"}:
            self.assertEqual(reviewed[key], actual[key])
        for mode in ppu.MODES:
            self.check_loader(Path(directory)/mode, reviewed)
            self.check_hatch(Path(directory)/mode)


if __name__ == "__main__":
    unittest.main()
