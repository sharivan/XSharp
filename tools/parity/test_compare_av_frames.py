"""Small synthetic checks only. Capturing and comparing actual demos is opt-in."""
from copy import deepcopy
from hashlib import sha256
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest
import wave

sys.path.insert(0, str(Path(__file__).resolve().parent))
import compare_av_frames as av


class PresentationHashes(unittest.TestCase):
    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        root = Path(temp.name)
        self.root = root
        self.video = root / "render.csv"
        self.audio = root / "mixed.wav"
        self.timing = root / "samples.csv"
        self.movie = sha256(b"synthetic inputs").hexdigest()
        self.black = bytes(av.WIDTH * av.HEIGHT * 3)
        self.hash = av.rgb_hash(self.black)
        self.video.write_text(f"frame,sha256\n0,{self.hash}\n1,{self.hash}\n2,{self.hash}\n")
        self.timing.write_text("frame,end\n0,2\n1,2\n2,5\n")
        self.samples = bytes(range(20))
        self.write_samples(self.samples)

    def write_samples(self, samples):
        with wave.open(str(self.audio), "wb") as out:
            out.setparams((2, 2, 32000, 0, "NONE", "not compressed"))
            out.writeframes(samples)

    def reference(self):
        return av.build(self.movie, self.video, self.audio, self.timing)

    def test_one_changed_channel_and_one_changed_sample_have_separate_first_frames(self):
        original = self.reference()
        self.assertTrue(av.compare(original, self.reference())["match"])
        self.write_samples(self.samples[:-1] + b"\0")
        other = self.reference()
        other["rgb24"][1] = av.rgb_hash(self.black[:-1] + b"\1")
        report = av.compare(original, other)
        self.assertFalse(report["match"])
        self.assertEqual(report["rgb24"], {"first": 1, "different": 1})
        self.assertEqual(report["pcm16le"], {"first": 2, "different": 1, "different_ends": 0})
        self.assertEqual(original["pcm16le"]["blocks"][0], [2, sha256(self.samples[:8]).hexdigest()])

    def test_png_encoding_is_not_part_of_the_hash(self):
        try:
            from PIL import Image
        except ImportError:
            self.skipTest("Pillow is only needed to decode PNGs")
        image = Image.frombytes("RGB", (av.WIDTH, av.HEIGHT), self.black)
        for index, compression in enumerate([0, 4, 9]):
            image.save(self.root / f"native-{index}.png", compress_level=compression)
        reference = av.build(self.movie, self.root)
        self.assertTrue(av.compare(reference, av.build(self.movie, self.video))["match"])
        Image.new("RGBA", (32, 32)).save(self.root / "native-1.png")
        with self.assertRaisesRegex(ValueError, "geometry"):
            av.build(self.movie, self.root)

    def test_timing_changes_are_visible_even_with_identical_silent_audio(self):
        self.write_samples(bytes(20))
        baseline = av.build(self.movie, audio=self.audio, timing=self.timing)
        self.timing.write_text("frame,end\n0,1\n1,2\n2,5\n")
        report = av.compare(baseline, av.build(self.movie, audio=self.audio, timing=self.timing))
        self.assertEqual(report["pcm16le"], {"first": 0, "different": 2, "different_ends": 1})
        for row in ["0,4", "0,6", "0,-1", "1,5", "0,3\n1,2\n2,5"]:
            self.timing.write_text("frame,end\n" + row + "\n")
            with self.assertRaises(ValueError):
                av.build(self.movie, audio=self.audio, timing=self.timing)

    def test_streamed_mixer_digests_and_wav_have_the_same_meaning(self):
        manifest = self.reference()
        output = self.root / "blocks.csv"
        header = "frame,end,sha256,rate,channels\n"
        rows = "".join(f"{i},{end},{digest.upper()},32000,2\n" for i, (end, digest)
                       in enumerate(manifest["pcm16le"]["blocks"]))
        output.write_text(header + rows)
        self.assertEqual(av.build(self.movie, self.video, pcm_csv=output), manifest)
        with self.assertRaises(ValueError):
            av.build(self.movie, self.video, self.audio, self.timing, output)
        for data in [rows, header, header + rows.replace(",32000,", ",44100,", 1),
                     header + rows.replace(",2\n", ",1\n", 1), header + rows.replace("1,2,", "2,2,"),
                     header + rows.replace(sha256(b"").hexdigest().upper(), "0" * 64),
                     header + rows.replace("2,5,", "2,1,")]:
            output.write_text(data)
            with self.assertRaises(ValueError):
                av.build(self.movie, pcm_csv=output)

    def test_movie_identity_and_channel_layout_are_required(self):
        original = self.reference()
        other = self.reference()
        other["movie"] = sha256(b"different inputs").hexdigest()
        with self.assertRaisesRegex(ValueError, "identities"):
            av.compare(original, other)
        other = self.reference()
        other["pcm16le"]["channels"] = 1
        with self.assertRaisesRegex(ValueError, "incompatible"):
            av.compare(original, other)

    def test_never_align_or_drop_an_extra_frame_or_track(self):
        base = self.reference()
        for key in ("movie", "pcm16le", "rgb24", "format"):
            short = deepcopy(base)
            del short[key]
            with self.assertRaises((ValueError, KeyError)):
                av.compare(base, short)
        other = self.reference()
        other["pcm16le"]["rate"] = 44100
        with self.assertRaisesRegex(ValueError, "incompatible"):
            av.compare(base, other)
        for line in ["", f"1,{self.hash}\n", f"0,{self.hash}\n0,{self.hash}\n", "0,broken\n"]:
            self.video.write_text("frame,sha256\n" + line)
            with self.assertRaises(ValueError):
                av.build(self.movie, self.video)
        self.video.write_text("frame,sha256\n0," + self.hash + "\n")
        with self.assertRaisesRegex(ValueError, "mismatched"):
            self.reference()
        with self.assertRaisesRegex(ValueError, "different frame counts"):
            av.compare(base, av.build(self.movie, self.video))


if __name__ == "__main__":
    unittest.main()
