import copy
import json
from pathlib import Path
import tempfile
import unittest
import sys

sys.path.insert(0, str(Path(__file__).resolve().parent))
from audit_native_music import audit_game


class NativeMusicAuditTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory(prefix="xsharp-music-audit-test-")
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.directory = self.root / "X1/Music"
        self.directory.mkdir(parents=True)
        (self.directory / "song.flac").write_bytes(b"placeholder: decoding is verified separately")
        sequence = dict(sequence=17, silent=False, introTicks=12, periodTicks=48,
                        endTicks=60, firstNoteTick=0, status="looping", voices=[],
                        tempos=[dict(tick=0, value=256, voice=0)])
        self.analysis = dict(game="x1", romSha1="source", entries=[dict(id=17, sequence=sequence)])
        self.manifest = dict(romSha1="source", entries=[dict(id=17, file="song.flac", sequence=copy.deepcopy(sequence),
            end="native-sequence-loop", audioFrames=30720, sampleRate=32040,
            loop=dict(startFrame=6144, endFrameExclusive=30720, introTicks=12, periodTicks=48))])

    def audit(self):
        (self.directory / "manifest.json").write_text(json.dumps(self.manifest), encoding="utf-8")
        return audit_game(self.root, self.analysis)

    def test_matching_native_timing_and_single_cycle_are_recorded(self):
        report = self.audit()
        self.assertTrue(report["nativeTimingMatches"])
        self.assertEqual(0, report["storedFramesAfterLoop"])
        self.assertEqual(1, report["loopedPresets"])

    def test_mp3_rounds_intro_but_retains_the_last_resampled_frame(self):
        entry = self.manifest["entries"][0]
        for sequence in (entry["sequence"], self.analysis["entries"][0]["sequence"]):
            sequence.update(introTicks=2, periodTicks=58)
        (self.directory / "song.mp3").write_bytes(b"placeholder")
        entry.update(file="song.mp3", sampleRate=44100, audioFrames=42284, sourceAudioFrames=30720)
        # 1024 native frames -> 1409.438... and 30720 -> 42283.146...
        entry["loop"].update(startFrame=1409, endFrameExclusive=42284, introTicks=2, periodTicks=58)
        self.assertEqual(1, self.audit()["singleCycleBoundariesChecked"])
        entry["loop"]["startFrame"] += 1
        with self.assertRaisesRegex(ValueError, "PCM boundaries"):
            self.audit()
        entry["loop"]["startFrame"] -= 1
        entry["audioFrames"] = entry["loop"]["endFrameExclusive"] = 42283
        with self.assertRaisesRegex(ValueError, "PCM boundaries"):
            self.audit()
        entry["audioFrames"] = entry["loop"]["endFrameExclusive"] = 42284
        entry["sourceAudioFrames"] += 1
        with self.assertRaisesRegex(ValueError, "source frame"):
            self.audit()

    def test_missing_file_cannot_turn_a_loop_into_a_silent_preset(self):
        self.manifest["entries"][0]["file"] = None
        with self.assertRaisesRegex(ValueError, "Missing audio"):
            self.audit()

    def test_duplicate_preset_cannot_hide_in_coverage_counts(self):
        for report in (self.analysis, self.manifest):
            report["entries"].append(copy.deepcopy(report["entries"][0]))
            with self.assertRaisesRegex(ValueError, "Duplicate"):
                self.audit()
            report["entries"].pop()

    def test_extra_encoded_tail_and_shortened_native_loop_are_rejected(self):
        self.manifest["entries"][0]["audioFrames"] += 1
        with self.assertRaisesRegex(ValueError, "Extra tail"):
            self.audit()
        self.manifest["entries"][0]["audioFrames"] -= 1
        self.manifest["entries"][0]["loop"]["periodTicks"] = 24
        with self.assertRaisesRegex(ValueError, "loop differs"):
            self.audit()

    def test_second_cycle_inside_declared_loop_and_wrong_intro_are_rejected(self):
        entry = self.manifest["entries"][0]
        entry["audioFrames"] = entry["loop"]["endFrameExclusive"] = (12 + 48 * 2) * 512
        with self.assertRaisesRegex(ValueError, "PCM boundaries"):
            self.audit()
        entry["audioFrames"] = entry["loop"]["endFrameExclusive"] = 60 * 512
        entry["loop"]["startFrame"] += 1
        with self.assertRaisesRegex(ValueError, "PCM boundaries"):
            self.audit()

    def test_native_voice_tempo_revision_and_preset_drift_are_rejected(self):
        original = copy.deepcopy(self.manifest)
        for field, value in (("romSha1", "other"), ("voices", [1]), ("tempo", 101), ("id", 18)):
            with self.subTest(field=field):
                self.manifest = copy.deepcopy(original)
                if field == "romSha1":
                    self.manifest[field] = value
                elif field == "voices":
                    self.manifest["entries"][0]["sequence"][field] = value
                elif field == "tempo":
                    self.manifest["entries"][0]["sequence"]["tempos"][0]["value"] = value
                else:
                    self.manifest["entries"][0][field] = value
                with self.assertRaises(ValueError):
                    self.audit()

    def test_tempo_source_annotation_does_not_change_actual_timing(self):
        self.manifest["entries"][0]["sequence"]["tempos"][0]["voice"] = 7
        self.assertTrue(self.audit()["nativeTimingMatches"])
