import importlib.util
import unittest
from pathlib import Path

spec = importlib.util.spec_from_file_location("sound_audit", Path(__file__).parents[1] / "Build-NativeSoundAudit.py")
audit = importlib.util.module_from_spec(spec)
spec.loader.exec_module(audit)


class QueueCandidateTests(unittest.TestCase):
    def test_long_calls_and_mirrors_are_preserved_but_local_calls_are_not_guessed(self):
        data = bytearray(32768)
        data[0x100:0x10F] = bytes.fromhex("A93822A28880A9395CCD880020A28860")
        span, calls = audit.queue_candidates(data, 0x808100, 15, (0x0088A2, 0x0088CD))
        self.assertEqual(15, len(span))
        self.assertEqual(["808102", "808108"], [call["address"] for call in calls])
        self.assertEqual(["8088A2", "0088CD"], [call["target"] for call in calls])

    def test_queue_identity_is_game_specific(self):
        data = bytearray(32768)
        data[0x100:0x104] = bytes.fromhex("221E8500")
        self.assertEqual([], audit.queue_candidates(data, 0x808100, 4, (0x0088A2,))[1])
        self.assertEqual(1, len(audit.queue_candidates(data, 0x808100, 4, (0x00851E,))[1]))

    def test_unmapped_cross_bank_or_truncated_spans_are_rejected(self):
        for address, length in [(0x807FFF, 4), (0x80FFFF, 4), (0x818000, 4), (0x808000, 0)]:
            with self.subTest(address=address, length=length), self.assertRaises(ValueError):
                audit.queue_candidates(bytearray(32768), address, length, (0x0088A2,))


if __name__ == "__main__":
    unittest.main()
