"""Private Linux playback contract and first-difference diagnostics."""
from copy import deepcopy
import json
from hashlib import sha1, sha256
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_movie_audit as audit


HOST = r"""
local files={}
io.open=function(path,mode)
 files[path]=""
 return {write=function(_,...) files[path]=files[path]..table.concat({...}) end,
         flush=function() end,close=function() end}
end
local paused,sound,frame=false,true,0
local trace={}
local at={WRAM=131072,VRAM=65536,CGRAM=512,OAM=544}
local function zero()return 0 end
client={
 SetSoundOn=function(b)sound=b end, GetSoundOn=function()return sound end,
 pause=function()paused=true end,unpause=function()paused=false end,
 speedmode=function(n)assert(n==100)end,setscreenshotosd=function(n)assert(not n)end,
 invisibleemulation=function(b)assert(not b)end,
 getconfig=function()return {PreferredCores={SNES="BSNESv115+"},ClockThrottle=true,SpeedPercent=100,
                             FrameSkip=0,Unthrottled=false,AutoMinimizeSkipping=false}end,
 getversion=function()return "2.11"end,ispaused=function()return paused end,
 isturbo=function()return false end,isseeking=function()return false end,
 screenshot=function(path)trace[#trace+1]={frame,paused,path}end,exit=function()end
}
emu={getsystemid=function()return "SNES"end,framecount=function()return frame end,
     islagged=function()return false end,frameadvance=function()
       assert(not paused)
       frame=frame+(frame==skip and 2 or 1)
     end}
gameinfo={getromhash=function()return revision end}
movie={isloaded=function()return true end,startsfromsavestate=function()return true end,
       getreadonly=function()return true end,mode=function()return "PLAY"end,
       length=function()return 97 end,getheader=function()return {Core="BSNESv115+"}end}
memory={getmemorydomainlist=function()return {"CGRAM","WRAM","VRAM","OAM","CARTROM"}end,
        getmemorydomainsize=function(k)return at[k] or 1572864 end,
        hash_region=function(a,n,k)assert(a==0 and at[k]==n);return string.rep("a",64)end,
        read_u8=zero,read_u16_le=zero,read_u24_le=zero}
function result()return files["/private/result.txt"],trace,files["/private/domains.csv"]end
"""


class LinuxMovieAudit(unittest.TestCase):
    def setUp(self):
        private = TemporaryDirectory()
        self.addCleanup(private.cleanup)
        self.root = Path(private.name)
        self.rom = self.root/"source.sfc"
        self.rom.write_bytes(b"test source")
        self.movie = self.root/"synthetic.bk2"
        self.firmware = self.root/"device"
        self.firmware.write_bytes(b"mock device")
        self.revisions = {k: sha1(k.encode()).hexdigest() for k in audit.CORES}

    def header(self, game, frames=60, state=True, core=None):
        self.rom.write_bytes(game.encode())
        with ZipFile(self.movie, "w") as z:
            z.writestr("Header.txt", "\n".join((
                "Platform SNES", "emuVersion Version 2.11", f"Core {core or audit.CORES[game]}",
                f"SHA1 {self.revisions[game].upper()}", "StartsFromSavestate True",
                "SNES_Firmware_CX4 "+sha1(self.firmware.read_bytes()).hexdigest())))
            z.writestr("Input Log.txt", "[Input]\nLogKey:#P1 B|\n"+"|.|\n"*frames+"[/Input]\n")
            z.writestr("SyncSettings.json", '{"o":{}}')
            if state:
                z.writestr("Core.bin.zst", b"placeholder")

    def test_recording_requires_same_revision_same_core_and_embedded_start(self):
        with patch.dict(audit.REVISIONS, self.revisions):
            self.header("X1")
            self.assertEqual(audit.inspect(self.movie, self.rom, None), ("X1", 60))
            self.rom.write_bytes(b"another revision")
            with self.assertRaisesRegex(ValueError, "revisions"):
                audit.inspect(self.movie, self.rom, None)
            for kwargs in (dict(state=False), dict(core="BSNESv115+"), dict(frames=59)):
                with self.subTest(kwargs=kwargs), self.assertRaises(ValueError):
                    self.header("X1", **kwargs)
                    audit.inspect(self.movie, self.rom, None)

    def test_firmware_must_match_the_header_and_reference(self):
        device = sha1(self.firmware.read_bytes()).hexdigest()
        with patch.dict(audit.REVISIONS, self.revisions), patch.object(audit, "CX4", device):
            for game in ("X2", "X3"):
                self.header(game)
                for file in (None, self.rom):
                    with self.assertRaisesRegex(ValueError, "CX4"):
                        audit.inspect(self.movie, self.rom, file)
                self.assertEqual(audit.inspect(self.movie, self.rom, self.firmware), (game, 60))

    def test_muted_clock_and_no_input_overrides(self):
        for game, core in audit.CORES.items():
            cfg = audit.settings_for(game)
            self.assertEqual(cfg["PreferredCores"]["SNES"], core)
            self.assertEqual((cfg["ClockThrottle"], cfg["StartPaused"], cfg["FrameSkip"],
                              cfg["SpeedPercent"]), (True, True, 0, 100))
            for name in ("SoundEnabled", "SoundThrottle", "AcceptBackgroundInput",
                         "Unthrottled", "SkipLagFrame", "TurboSeek"):
                self.assertFalse(cfg[name])
            for mode in audit.MODES:
                script = audit.render(self.root, game, mode)
                self.assertIn("local STEP = "+("false" if mode == "normal" else "true"), script)
                self.assertIn("local LAST = 60", script)
                self.assertNotRegex(script, r"joypad[.]set|memory[.]write|@[A-Z0-9]+@")
                self.assertLess(script.index("sample(0)"), script.index("emu.frameadvance()"))
                self.assertIn("client.ispaused()==(STEP or i==0)", script)
                self.assertIn("not client.GetSoundOn()", script)

    def test_comparison_includes_both_ends_and_interior(self):
        sample = dict(movie="m", rom="r", emulator="e", core="c", fields=["frame", "WRAM:131072"],
                      rows=[[i, "d"] for i in range(61)], states=[[i]+[0]*10 for i in range(61)],
                      pixels=["p"]*61, images={str(i): "i" for i in range(61)}, dimensions=[(256, 224)]*61)
        audit.compare(sample, deepcopy(sample), "test")
        for key, t, field, error in (("states", 0, 5, "action"), ("rows", 16, 1, "WRAM"),
                                     ("pixels", 60, None, "pixels"), ("images", "33", None, "PNG")):
            other = deepcopy(sample)
            if field is None:
                other[key][t] = "different"
            else:
                other[key][t][field] = "different"
            with self.subTest(key=key), self.assertRaisesRegex(ValueError, f"{error}.*frame {t}"):
                audit.compare(sample, other, "test")

    def test_identical_video_bytes_share_only_the_decode_at_the_same_sample(self):
        from PIL import Image

        roots = [(self.root/m, m) for m in ("normal", "paused-a", "paused-no-wait")]
        image = Image.new("RGBA", (256, 224), (3, 5, 7, 17))
        for root, _ in roots:
            root.mkdir()
            for n in (0, 1, 2):
                image.save(root/f"native-{n}.png", compress_level=1)

        def check():
            runs = [(p, mode, dict(dimensions=[], pixels=[], images={})) for p, mode in roots]
            audit.measure_images(runs, 3)
            return [record for _, _, record in runs]

        with patch.object(Image, "open", wraps=Image.open) as decode:
            a, b, c = check()
            self.assertEqual(3, decode.call_count)
            self.assertEqual(a, b)
            self.assertEqual(a, c)
            self.assertEqual([(256, 224)] * 3, a["dimensions"])
            self.assertEqual([sha256(image.tobytes()).hexdigest()] * 3, a["pixels"])
            self.assertEqual({str(n): audit.digest(roots[0][0]/f"native-{n}.png") for n in range(3)}, a["images"])
            image.save(roots[1][0]/"native-1.png", compress_level=9)
            image.putpixel((255, 223), (3, 5, 7, 18))
            image.save(roots[2][0]/"native-2.png")
            decode.reset_mock()
            a, b, c = check()
            self.assertEqual(5, decode.call_count)
            self.assertEqual(a["pixels"], b["pixels"])
            self.assertNotEqual(a["images"]["1"], b["images"]["1"])
            self.assertNotEqual(a["pixels"][2], c["pixels"][2])
        for root, _ in roots:
            Image.new("RGBA", (256, 100)).save(root/"native-0.png")
        with self.assertRaisesRegex(ValueError, "normal unexpected frame shape at 0"):
            check()

    def test_video_batches_keep_each_receipt_separate_and_reopen_every_file(self):
        from PIL import Image

        def receipt(path, mode, game, count, visits):
            self.assertEqual((path, "X2", 60, 61), (self.root/mode, game, count, visits))
            return dict(images={}, pixels=[], dimensions=[], mode=mode)

        runs = [(self.root/m, m) for m in ("normal", "paused-a")]
        for root, _ in runs:
            root.mkdir()
            for n in range(61):
                Image.new("RGB", (256, 224), (n, 0, 0)).save(root/f"native-{n}.png")
        with patch.object(audit, "_metadata", side_effect=receipt) as metadata:
            with patch.object(Image, "open", wraps=Image.open) as decode:
                a, b = audit.read_runs(runs, "X2", 60)
                self.assertEqual((2, 61), (metadata.call_count, decode.call_count))
                self.assertEqual(("normal", "paused-a"), (a["mode"], b["mode"]))
                self.assertIsNot(a["pixels"], b["pixels"])
                self.assertEqual(61, len(set(a["pixels"])))
                self.assertEqual(a["pixels"], b["pixels"])
            one = audit.read_run(*runs[1], "X2", 60)
            self.assertEqual(b, one)
            (runs[1][0]/"native-60.png").unlink()
            with self.assertRaises(FileNotFoundError):
                audit.read_runs(runs, "X2", 60)

    def test_reordered_or_missing_domains_stop_before_pixel_check(self):
        path = self.root/"domains.csv"
        valid = ["frame,WRAM:131072"]+[f"{i},{sha256(str(i).encode()).hexdigest()}" for i in range(61)]
        for lines in (valid[:-1], valid[:5]+valid[6:7]+valid[5:6]+valid[7:]):
            path.write_text("\n".join(lines)+"\n", encoding="utf-8")
            with self.assertRaises(ValueError):
                audit.read_trace(path, "test", 61)


    def lua(self, mode, skip=-1, *, clock=True):
        from lupa.lua54 import LuaRuntime
        runtime = LuaRuntime(unpack_returned_tuples=True)
        runtime.globals().skip = skip
        runtime.globals().revision = audit.REVISIONS["X2"].upper()
        runtime.execute(HOST if clock else HOST.replace("ClockThrottle=true", "ClockThrottle=false"))
        runtime.execute(audit.render(Path("/private"), "X2", mode))
        return runtime.globals().result()

    def test_lua_pauses_every_sample_and_unpauses_only_for_the_update(self):
        for mode in audit.MODES:
            status, log, domains = self.lua(mode)
            self.assertEqual(status, "OK")
            self.assertEqual(len(log), 61)
            for i in range(61):
                item = log[i+1]
                self.assertEqual((item[1], item[2], item[3]),
                                 (i, mode != "normal" or i == 0, f"/private/native-{i}.png"))
            rows = domains.splitlines()
            self.assertEqual(rows[0], "frame,WRAM:131072,VRAM:65536,CGRAM:512,OAM:544")
            self.assertEqual([r.split(",")[0] for r in rows[1:]], list(map(str, range(61))))

    def test_unpaced_video_requires_rendering_and_the_requested_pause_policy(self):
        for mode, pause in (("paused-no-wait", True), ("normal-no-wait", False)):
            with self.subTest(mode=mode):
                cfg = audit.settings_for("X2", mode=mode)
                for flag in ("ClockThrottle", "Unthrottled", "TurboSeek", "SoundEnabled", "FrameSkip"):
                    self.assertFalse(cfg[flag])
                status, log, _ = self.lua(mode, clock=False)
                self.assertEqual(status, "OK")
                self.assertEqual(len(log), 61)
                for i in range(len(log)):
                    self.assertEqual((log[i+1][1], log[i+1][2]), (i, pause or i == 0))
                self.assertNotEqual(self.lua(mode, clock=True)[0], "OK")
                self.assertNotEqual(self.lua(mode, skip=28, clock=False)[0], "OK")
        self.assertNotEqual(self.lua("normal", clock=False)[0], "OK")

    def test_timed_prefix_keeps_the_first_frame_and_only_permits_an_end_pause(self):
        for mode in ("normal", "paused-a", *audit.NO_WAIT_VIDEO):
            with self.subTest(mode=mode):
                script = audit.render(self.root, "X3", mode, inputs=300)
                self.assertIn("local LAST = 300", script)
                self.assertIn("client.invisibleemulation(false)", script)
                self.assertIn("not cfg.Unthrottled", script)
                self.assertLess(script.index("sample(0)"), script.index("emu.frameadvance()"))
                self.assertIn("movie.length()==i", script)
        for bad in (59, None, False, 60.5):
            with self.assertRaises(ValueError):
                audit.render(self.root, "X2", "paused-no-wait", inputs=bad)

    def test_benchmark_compares_the_full_prefix_to_normal_before_writing_times(self):
        exe = self.root / "EmuHawk.exe"
        exe.write_bytes(b"test emulator")
        output = self.root / "trial"
        args = ["audit", "--movie", str(self.movie), "--rom", str(self.rom), "--cx4", str(self.firmware),
                "--emulator", str(exe), "--output", str(output), "--benchmark-inputs", "80"]
        self.movie.write_bytes(b"trial")
        expected = ("normal", "paused-a", "paused-no-wait", "normal-no-wait")
        with (patch.object(sys, "argv", args), patch.object(sys, "platform", "linux"),
              patch.object(audit, "inspect", return_value=("X3", 80)),
              patch.object(audit, "capture") as launch, patch("builtins.print"),
              patch.object(audit, "summarize", return_value={"movieSha256": audit.digest(self.movie)}) as verify):
            audit.main()
        self.assertEqual(tuple(call.args[6] for call in launch.call_args_list), expected)
        for call in launch.call_args_list:
            script = call.kwargs["script_text"]
            self.assertIn("local LAST = 80", script)
            self.assertIn("local last=i==LAST", script)
        verify.assert_called_once_with(output, "X3", 80, modes=expected, visits=81)
        result = json.loads((output / "receipt.json").read_text())
        self.assertEqual(tuple(result["captureSeconds"]), expected)

    def test_logic_only_never_uses_the_video_sampler(self):
        self.assertRaises(ValueError, audit.render, self.root, "X2", "wram-no-wait")
        cfg = audit.settings_for("X3", mode="wram-no-wait")
        self.assertTrue(cfg["Unthrottled"])
        self.assertFalse(cfg["ClockThrottle"])
        self.assertFalse(cfg["SoundEnabled"])
        for mode in ("normal", "paused-no-wait"):
            with self.assertRaisesRegex(ValueError, "logic"):
                audit.capture(self.root, None, self.movie, self.rom, self.firmware,
                              "X2", "wram-no-wait", 60, script_text=audit.render(self.root, "X2", mode))

    def test_lua_reports_skipped_frame_before_screenshot(self):
        for mode in audit.MODES:
            status, log, _ = self.lua(mode, skip=28)
            self.assertIn("Nonconsecutive", status)
            self.assertEqual(len(log), 29)


    def test_published_receipts_pin_the_recordings_and_frame_zero(self):
        import json

        dest = audit.ROOT/"docs/parity"
        x2 = json.loads((audit.ROOT/"XSharp.Tests/Fixtures/X2/movie-captures.json").read_bytes())
        x3 = json.loads((dest/"x23-movies/movies.json").read_bytes())
        expected = {item["movie_sha256"].upper(): ("X2", item["input_frames"]) for item in x2["captures"]
                    if item["movie"] == "Gap Jumps.bk2"}
        expected.update({item["movie_sha256"].upper(): ("X3", item["inputs"]) for item in x3
                         if item["movie"] in ("Catfish Stage (begin).bk2", "Catfish Stage (heart tank).bk2")})
        rows = json.loads((dest/"cloud-reviews/linux-movies.json").read_bytes())
        self.assertEqual(len(rows), 3)
        self.assertEqual({r["movieSha256"]: (r["game"], r["movieInputs"]) for r in rows}, expected)
        for row in rows:
            self.assertEqual(row["romSha1"], audit.REVISIONS[row["game"]])
            self.assertEqual((row["core"], row["cx4Sha1"]), ("BSNESv115+", audit.CX4))
            self.assertEqual((row["inputs"], row["samplesPerRun"]), (60, 61))
            self.assertEqual(row["runs"], list(audit.MODES))
            self.assertEqual(row["initialFramebuffer"], "match")
            self.assertEqual(row["imageSizes"], [[256, 224]])
            self.assertEqual(set(row["domainDistinctHashes"]),
                             {"WRAM:131072", "VRAM:65536", "OAM:544", "CGRAM:512", "APURAM:65536"})
            self.assertEqual(row["domainDistinctHashes"]["WRAM:131072"], 61)
            for name in ("domainsCsvSha256", "statesCsvSha256", "pngSequenceSha256", "rgbaSequenceSha256"):
                self.assertRegex(row[name], r"^[a-fA-F0-9]{64}$")
            self.assertEqual(set(row["warnings"]), set(audit.MODES))
            self.assertTrue(all(w["waterboxHashMismatch"] == 1 for w in row["warnings"].values()))
        self.assertEqual(sorted(row["distinctImages"] for row in rows), [1, 23, 61])


if __name__ == "__main__":
    unittest.main()
