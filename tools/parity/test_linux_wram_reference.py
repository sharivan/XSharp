"""Offline checks for Linux low WRAM evidence. No private recordings required."""
from hashlib import sha256
import json
from pathlib import Path
from tempfile import TemporaryDirectory
from types import SimpleNamespace
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_wram_reference as check


def windows_hash(lines):
    return sha256(("\r\n".join(lines)+"\r\n").encode("ascii")).hexdigest().upper()


class LowWramTests(unittest.TestCase):
    def setUp(self):
        tmp = TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.folder = Path(tmp.name)
        self.ram = self.folder / "scene-memory.bin"
        self.csv = self.folder / "frames.csv"
        self.lines = [",".join(check.FIELDS)]
        data = bytearray()
        for frame in range(3):
            buf = bytearray(8192)
            buf[0x1FAD:0x1FAF] = bytes((2, 5))
            buf[0xD1:0xD3] = bytes((4, frame))
            buf[0x9DC:0x9E2] = bytes((1, 2, 3, 3, 2, 1))
            buf[0x9F2:0x9F7] = bytes((255, 255, 0, 128, 64))
            buf[0x9DA:0x9DC] = bytes((2, 8))
            buf[0x9FF] = 27
            buf[0x1E5D:0x1E62] = bytes((4, 2, 1, 5, 3))
            data.extend(buf)
            self.lines.append(f"{frame},{frame%2},5,4,{frame},197121,66051,-1,-32768,64,2,8,27,516,773")
        self.ram.write_bytes(data)
        self.write(self.lines)
        self.ref = dict(inputs=2, movie_sha256="1"*64, game="x3", stage=5, lag_flags=1,
                        scene_sha256=check.digest(self.ram), trace_sha256=windows_hash(self.lines),
                        from_one=windows_hash(self.lines[:1]+self.lines[2:]))

    def write(self, lines):
        self.csv.write_bytes(("\n".join(lines)+"\n").encode("ascii"))

    def test_words_subpixels_and_two_start_frames(self):
        result = check.check_samples(self.folder, self.ref)
        self.assertEqual(result["samples"], 3)
        self.assertEqual(result["lagAfterInput"], 1)
        self.assertEqual(result["matchedTraceCrlfByFirstFrame"],
                         {"0": self.ref["trace_sha256"], "1": self.ref["from_one"]})
        self.assertNotEqual(result["traceLfSha256"], self.ref["trace_sha256"])
        self.assertEqual(check.memory_fields("X2", self.ram.read_bytes())[0], 2)
        del self.ref["scene_sha256"]
        self.assertFalse(check.check_samples(self.folder, self.ref)["lowWramReference"])
        del self.ref["trace_sha256"], self.ref["from_one"]
        with self.assertRaisesRegex(ValueError, "Missing comparison"):
            check.check_samples(self.folder, self.ref)

    def test_uncopied_byte_and_incomplete_final_state(self):
        data = bytearray(self.ram.read_bytes())
        for offset in (0, 8192, len(data)-1):
            with self.subTest(offset=offset):
                data[offset] ^= 1
                self.ram.write_bytes(data)
                with self.assertRaisesRegex(ValueError, "WRAM reference"):
                    check.check_samples(self.folder, self.ref)
                data[offset] ^= 1
        self.ram.write_bytes(data[:-1])
        with self.assertRaisesRegex(ValueError, "Incomplete WRAM"):
            check.check_samples(self.folder, self.ref)

    def test_inconsistent_stage_velocity_frame_lag_and_columns(self):
        for before, after in (("1,1,5,", "1,1,2,"), ("-32768", "32768"), ("1,1,5,", "0,1,5,"),
                              ("1,1,5,", "1,0,5,"), ("1,1,5,", "1,2,5,"), ("1,1,5,", "1,1,5,0,")):
            with self.subTest(after=after):
                self.write([s.replace(before, after) for s in self.lines])
                with self.assertRaises(ValueError):
                    check.check_samples(self.folder, self.ref)
        self.write(self.lines[:-1])
        with self.assertRaisesRegex(ValueError, "expected 3"):
            check.check_samples(self.folder, self.ref)

    def test_only_exact_crlf_conversion(self):
        for name in ("from_one", "trace_sha256"):
            with self.subTest(name=name), self.assertRaisesRegex(ValueError, "Windows trace"):
                check.check_samples(self.folder, dict(self.ref, **{name: "F"*64}))
        self.csv.write_bytes(self.csv.read_bytes().replace(b"\n", b"\r\n"))
        with self.assertRaisesRegex(ValueError, "Expected LF"):
            check.check_samples(self.folder, self.ref)

    def test_private_paths_and_pinned_core(self):
        (self.folder / ".git").touch()
        with self.assertRaisesRegex(ValueError, "non-Git"):
            check.run(SimpleNamespace(output=self.folder/"test", capture=True))
        for game, offset in (("X2", "0x1FAD,"), ("X3", "0x1FAE,")):
            lua = check.script(self.folder, game, 66)
            for item in (offset, "first == 0", 'memory.read_bytes_as_array(0, 0x2000, "WRAM")',
                         "client.SetSoundOn(false)", "client.speedmode(100)", "movie.getreadonly()",
                         '=="BSNESv115+"', check.REVISIONS[game].upper(), "result.txt", "first + 1, 66 do"):
                self.assertIn(item, lua)
            self.assertNotIn("joypad.set", lua)
            self.assertNotIn("memory.write", lua)
        with self.assertRaises(ValueError):
            check.script(self.folder / "bad]]", "X3", 66)


    def test_fast_low_memory_keeps_every_input_and_excludes_video(self):
        for game in ("X2", "X3"):
            fast = check.script(self.folder, game, 66, fast=True)
            self.assertIn("client.invisibleemulation(true)", fast)
            self.assertIn("not cfg.ClockThrottle and cfg.Unthrottled", fast)
            self.assertIn("emu.framecount() == frame", fast)
            self.assertNotIn("screenshot", fast)
            self.assertIn("first == 0", fast)
            self.assertIn("client.SetSoundOn(false)", fast)
            self.assertIn("cfg.ClockThrottle and not cfg.Unthrottled", check.script(self.folder, game, 66))

    def test_offline_adapter_creates_only_expected_files_and_rejects_divergence(self):
        row = check.check_samples(self.folder, self.ref)
        private = self.folder / "recording.bk2"
        private.write_bytes(b"isolated test double")
        row["movieSha256"] = check.digest(private)
        source = self.folder / "source.bk2"
        ref = dict(self.ref, movie="case.bk2")
        for _ in range(2):
            check.write_adapter(self.folder, ref, row, "0"*64)
        data = json.loads((self.folder/"metadata.json").read_bytes())
        self.assertEqual(data["scene_memory"]["sha256"], self.ref["scene_sha256"])
        self.assertEqual(data["scene_memory"]["frame_count"], 3)
        self.assertEqual(data["trace_sha256"], check.digest(self.csv))
        source.write_bytes(b"another input")
        with self.assertRaisesRegex(ValueError, "Different movie"):
            check.write_adapter(self.folder, ref, row, "0"*64)
        self.assertEqual(source.read_bytes(), b"another input")

    def test_sea_audit_wraps_the_versioned_observer_and_checks_frame_zero(self):
        lua = check.sea_script(self.folder, check.sea_reference(), 6086)
        for term in ("client.speedmode(100)", "emu.framecount()==0", "client.SetSoundOn(false)",
                     "event.on_bus_exec", "movie.getreadonly()", "0x07DA54", '"/result.txt"', "6086)"):
            self.assertIn(term, lua)
        self.assertEqual(lua.count("client.exit()"), 1)
        with self.assertRaisesRegex(ValueError, "Changed audit"):
            check.sea_script(self.folder, dict(check.sea_reference(), captureScriptSha256Lf="1"*64), 6086)

    def test_expanded_sea_audit_uses_one_clock_and_separate_outputs(self):
        ref = check.sea_reference()
        original = check.sea_script(self.folder, ref, 6086)
        lua = check.sea_script(self.folder, ref, 6086, scene_memory=True)
        self.assertEqual(original.count("emu.frameadvance()"), lua.count("emu.frameadvance()"))
        self.assertEqual(lua.count("emu.frameadvance()"), 1)
        for term in ('client.bufferwidth()==256 and client.bufferheight()==224',
                     'local low = assert(', 'low:write(', 'out:close() low:close()',
                     'local function sample_scene()', 'local function sample()', 'csv(scene, frame,'):
            self.assertIn(term, lua)
        self.assertNotIn("scene-memory.bin", original)

    def test_expanded_sea_observer_checks_signed_storage_and_unoccupied_body(self):
        data = bytearray(8192)
        fields = self.lines[1].split(",")
        row = fields[:5] + ["0"] + fields[5:7] + fields[12:15] + ["cgram", "0"] + ["0"]*12
        check.check_sea_row(0, fields, row, data)
        row[12] = str(0xD18)
        data[0xD18 + 0x1A:0xD18 + 0x1C] = b"\xff\xff"
        with self.assertRaisesRegex(ValueError, "body mismatch"):
            check.check_sea_row(0, fields, row, data)
        row[15] = "65535"
        check.check_sea_row(0, fields, row, data)
        data[0x9CC] = 1
        with self.assertRaisesRegex(ValueError, "clock mismatch"):
            check.check_sea_row(0, fields, row, data)

    def test_only_json_line_endings_are_normalized_in_fixture_set(self):
        data = b'{}\r\n'
        for name in ("movies.json", "capture.csv", "scene.bin"):
            path = self.folder / name
            path.write_bytes(data)
            expected = b'{}\n' if name == "movies.json" else data
            self.assertEqual(check.fixture_digest(path), sha256(expected).hexdigest().upper())

    def test_checked_in_receipt_agrees_with_each_reference(self):
        base = check.ROOT / "docs/parity"
        doc = json.loads((base/"cloud-reviews/linux-wram.json").read_bytes())
        self.assertEqual((doc["firstFrame"], doc["bytesPerSample"]), (0, 8192))
        self.assertEqual(doc["romSha1"], {g: check.REVISIONS[g] for g in ("X2", "X3")})
        self.assertEqual(doc["cx4Sha1"], check.audit.CX4)
        for prior in json.loads((base/"cloud-reviews/linux-movies.json").read_bytes()):
            if prior["game"] in ("X2", "X3"):
                for field in ("core", "cx4Sha1", "emuhawkSha256", "waterboxFileSha256"):
                    self.assertEqual(doc[field], prior[field])
        n = 0
        for row, ref in zip(doc["recordings"], check.references(), strict=True):
            self.assertEqual(row["game"], ref["game"].upper())
            self.assertEqual(row["movieSha256"], ref["movie_sha256"])
            self.assertEqual(row["samples"], ref["inputs"]+1)
            self.assertEqual(row["inputs"], ref["inputs"])
            self.assertEqual(row["lowWramReference"], "scene_sha256" in ref)
            if row["lowWramReference"]:
                self.assertEqual(row["lowWramSha256"], ref["scene_sha256"])
                n += row["samples"]
            if "lag_flags" in ref:
                self.assertEqual(row["lagAfterInput"], ref["lag_flags"])
            self.assertEqual(row["matchedTraceCrlfByFirstFrame"],
                             {str(i): ref[k] for i, k in enumerate(("trace_sha256", "from_one")) if k in ref})
            for key in ("lowWramSha256", "traceLfSha256"):
                self.assertRegex(row[key], r"^[A-F0-9]{64}$")
        self.assertEqual(doc["lowWramReferenceStates"], n)
        self.assertEqual(n, 31248)
        sea, reference = doc["seaCanthller"], check.sea_reference()
        self.assertEqual(sea["movieSha256"], reference["movieSha256"])
        self.assertEqual(sea["captureScriptSha256Lf"], reference["captureScriptSha256Lf"])
        self.assertEqual(sea["samples"], sea["matches"]["scene.csv"]["rows"])
        self.assertEqual(sea["exitSha256Lf"], reference["fixtureSha256Lf"])
        self.assertEqual(sea["exitVisits"], 242)
        self.assertEqual({k: v["referenceCrlfSha256"] for k, v in sea["matches"].items()},
                         reference["captureFiles"])
        self.assertEqual(len(doc["fixtureHashes"]), 18)
        for name, value in doc["fixtureHashes"].items():
            self.assertEqual(Path(name).name, name)
            self.assertEqual(check.fixture_digest(base / "x23-movies" / name), value)


if __name__ == "__main__":
    unittest.main()
