import importlib.util
import unittest
from pathlib import Path

spec = importlib.util.spec_from_file_location("sound_audit", Path(__file__).parents[1] / "Build-NativeSoundAudit.py")
audit = importlib.util.module_from_spec(spec)
spec.loader.exec_module(audit)


class QueueCandidateTests(unittest.TestCase):
    def test_scoped_refresh_preserves_unrelated_manual_evidence_and_root_metadata(self):
        kept = dict(game="X2", actor="CannonDriver", sourceSpans=[1], queueCandidates=[2, 3], reviewed="manual")
        old = dict(game="X1", actor="Amenhopper", sourceSpans=[], queueCandidates=[])
        new = dict(game="X1", actor="Amenhopper", sourceSpans=[4], queueCandidates=[5])
        existing = dict(scope="keep", actors=[old, kept], summary={})
        generated = dict(actors=[new, {**kept, "queueCandidates": []}])
        result = audit.update_actor(existing, generated, "X1:Amenhopper")
        self.assertEqual("keep", result["scope"])
        self.assertEqual([new, kept], result["actors"])
        self.assertEqual(dict(entries=2, entriesWithSourceSpans=2, queueCandidateReferences=3), result["summary"])
        self.assertEqual([old, kept], existing["actors"])

    def test_scoped_refresh_rejects_ambiguous_or_absent_actor_names(self):
        for identity in ("Amenhopper", "X4:Amenhopper", "X1:", "X1:Missing"):
            with self.subTest(identity=identity), self.assertRaises(ValueError):
                audit.update_actor(dict(actors=[]), dict(actors=[]), identity)

    def test_scoped_refresh_can_add_an_actor_without_changing_other_rows(self):
        row = dict(game="X1", actor="Amenhopper", sourceSpans=[], queueCandidates=[])
        result = audit.update_actor(dict(actors=[], summary=dict(custom="retained")), dict(actors=[row]), "X1:Amenhopper")
        self.assertEqual([row], result["actors"])
        self.assertEqual("retained", result["summary"]["custom"])
        self.assertEqual(1, result["summary"]["entries"])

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
