"""Frame-zero controls for the optional X2 Waterbox display pages."""
from hashlib import sha256
import os
from pathlib import Path
import unittest

import linux_x2_initial_video as initial


class InitialVideo(unittest.TestCase):
    def test_reader_cannot_advance_the_recording(self):
        text = initial.script(Path("/tmp/x2-state"))
        self.assertIn("local LAST = 0", text)
        self.assertIn("local STEP = true", text)
        self.assertIn("sample(0)", text)
        self.assertNotIn("frameadvance", text)
        self.assertNotIn("unpause", text)
        self.assertNotIn("memory.write", text)
        self.assertIn("client.SetSoundOn(false)", text)

    def test_digest_uses_domain_names_and_binary_hashes_in_video_order(self):
        fields = ["frame", "OAM:544", "WRAM:131072", "VRAM:65536", "CGRAM:512"]
        row = ["0", "33"*32, "44"*32, "11"*32, "22"*32]
        expected = sha256(bytes.fromhex("11"*32+"22"*32+"33"*32)).hexdigest().upper()
        self.assertEqual(expected, initial.video_digest(fields, row))
        for invalid, values in ((fields, ["1", *row[1:]]), (fields[:-1], row[:-1]),
                                (fields, [*row[:-1], "invalid"]), (fields + [fields[1]], row + [row[1]])):
            with self.assertRaises(ValueError):
                initial.video_digest(invalid, values)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_INITIAL_VIDEO"), "Set a private X2 frame-zero directory")
    def test_private_frame_zero(self):
        folder = initial.private(Path(os.environ["XSHARP_TEST_X2_INITIAL_VIDEO"]))
        receipt = initial.verify(folder)
        self.assertEqual(64, len(receipt["video"]))
        self.assertTrue(receipt["movie"].endswith(".bk2"))
        cases = (initial.audit.ROOT / "XSharp.Tests/X2TeleportPlayerTests.Video.cs").read_text(encoding="utf-8")
        self.assertIn(f'[InlineData("{receipt["movie"][:-4]}", "{receipt["video"]}")]', cases)


if __name__ == "__main__":
    unittest.main()
