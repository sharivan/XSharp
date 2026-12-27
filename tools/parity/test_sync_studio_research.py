import hashlib
import json
import os
from pathlib import Path
import tempfile
import unittest

import sync_studio_research as mirror


class StudioResearch(unittest.TestCase):
    def test_cross_cutting_native_notes_join_the_studio_mirror(self):
        entries = dict(mirror.research_files())
        for name in ("physics.md", "reverse-engineering-coverage.md", "demos.md",
                     "player-weapon-energy.md", "development/player-armors.md",
                     "development/player-weapons.md", "development/weapon-gameplay-regressions.md",
                     "editor-native-keyvalues.md", "scriver-port.md", "level-assets.md",
                     "stage-layouts.md", "tile-definitions.md", "session-player-inventory.md",
                     "profile-asset-assemblies.md", "development/goal-status-2026-12-11.md",
                     "development/goal-status-2026-12-19.md", "development/goal-status-2026-12-24.md",
                     "development/goal-status-2026-12-27.md", "development/cloud-resume.md",
                     "development/aseprite-import.md", "scripting.md", "packaged-level-scripting-validation.json",
                     "parity/handoff-2026-12-27/movies.md", "parity/handoff-2026-12-27/metrics.csv",
                     "parity/handoff-2026-12-27/actors.csv", "parity/handoff-2026-12-27/history.csv",
                     "development/armor-parity-coverage.md", "bosses/coverage-evidence.md",
                     "levels/x1-09-event-writer.md", "levels/x2-open-event-audit.md", "levels/x3-open-event-audit.md",
                     "development/encounter-validation-2026-12-19.json",
                     "development/configurable-capsules-and-dialogues.md", "entities/math-counter.md",
                     "entities/logic-case.md", "entities/logic-comparisons.md",
                     "levels/native-boss-doors.md", "entity-io-runtime.md", "source-entity-io-runtime-reference.json",
                     "entity-io-fault-isolation.md", "entity-io-procedural-names.md", "developer-console.md",
                     "entity-picker.md", "entity-io-runtime-validation.json"):
            self.assertEqual(mirror.MIRROR / name, entries.get(Path("docs") / name), name)
        self.assertNotIn(Path("docs/development/commit-attribution.md"), entries)
        self.assertNotIn(Path("docs/development/ci-release-v1.0.4.md"), entries)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_STUDIO"), "Optional HunterBaseStudio checkout")
    def test_studio_checkout_is_current(self):
        # Verification must have no side effects on the companion repository.
        mirror.sync(Path(os.environ["XSHARP_TEST_STUDIO"]))

    def test_sync_is_checked_and_preserves_studio_edits(self):
        with tempfile.TemporaryDirectory() as name:
            target = Path(name)
            (target / "HunterBaseStudio.sln").touch()
            (target / ".git").mkdir()
            catalog = Path("MegaEDXCore/Research/mmx2-intro-hatch.json")
            dest = Path("src/HunterBaseStudio.Games.Mmx2/Research") / catalog.name
            files = [(catalog, dest)]
            with self.assertRaises(ValueError):
                mirror.sync(target, files=files)
            self.assertFalse((target / dest).exists())
            mirror.sync(target, apply=True, files=files)
            mirror.sync(target, files=files)
            self.assertEqual((mirror.ROOT / catalog).read_bytes(), (target / dest).read_bytes())
            (target / dest).write_bytes(b"edited locally")
            with self.assertRaisesRegex(ValueError, "modified"):
                mirror.sync(target, apply=True, files=files)
            self.assertEqual((target / dest).read_bytes(), b"edited locally")

    def test_symbol_spans_for_supplied_revisions(self):
        for game, name, expected in [
            ("X1", "mmx1-boomer-kuwanger", 238),
            ("X1", "mmx1-spark-mandrill", 88),
            ("X1", "mmx1-armored-armadillo", 131),
            ("X1", "mmx1-flame-mammoth", 148),
            ("X1", "mmx1-launch-octopus", 181),
            ("X1", "mmx1-sting-chameleon", 106),
            ("X1", "mmx1-storm-eagle", 114),
            ("X1", "mmx1-penguin-rematch", 21),
            ("X1", "mmx1-rangda-bangda", 37),
            ("X2", "mmx2-intro-hatch", 22),
            ("X2", "mmx2-flame-stag", 80),
            ("X2", "mmx2-wire-sponge", 95),
            ("X2", "mmx2-morph-moth", 155),
            ("X2", "mmx2-bubble-crab", 136),
            ("X2", "mmx2-crystal-snail", 187),
            ("X2", "mmx2-magna-centipede", 244),
            ("X2", "mmx2-wheel-gator", 255),
            ("X3", "mmx3-room-doors", 27),
            ("X3", "mmx3-neon-tiger", 106),
            ("X3", "mmx3-weapon-scan", 197),
        ]:
            catalog = json.loads((mirror.ROOT / f"MegaEDXCore/Research/{name}.json").read_bytes())
            self.assertEqual(expected, len(catalog["symbols"]))
            self.assertEqual(expected, len({s["name"] for s in catalog["symbols"]}))
            image = Path(os.environ.get("XSHARP_TEST_ROM_" + game, "") or ".")
            if not image.is_file():
                continue
            data = image.read_bytes()
            if len(data) % 0x8000 == 512:
                data = data[512:]
            self.assertEqual(catalog["rom_sha256"].upper(), hashlib.sha256(data).hexdigest().upper())
            for entry in catalog["symbols"]:
                bank, address = [int(v, 16) for v in entry["address"].split(":")]
                start = (bank & 127) * 32768 + (address & 32767)
                span = data[start:start + entry["bytes"]]
                self.assertEqual(entry["bytes"], len(span))
                if name == "mmx3-weapon-scan":
                    if entry["name"] == "WeaponScan.Atareeter.EmptySelectors":
                        self.assertEqual(bytes.fromhex("ff ff ff ff"), span)
                    elif entry["name"] == "WeaponScan.Atareeter.Selectors":
                        self.assertEqual(bytes.fromhex("06 07 08 05"), span)
                    elif entry["bytes"] == 4:
                        self.assertEqual(bytes.fromhex("22 74 cb 04"), span, entry["name"])
                    elif entry["name"].startswith("WeaponScan.GravityWell."):
                        op = {
                            "Inhibit": "85 30", "Enable": "64 30", "End": "e6 30",
                            "ChargedInhibit": "e6 30", "ChargedEnable": "64 30",
                        }[entry["name"].split(".")[-1]]
                        self.assertEqual(bytes.fromhex(op), span, entry["name"])
                    elif entry["name"] == "WeaponScan.BossFieldGate.Floor":
                        self.assertEqual(bytes.fromhex("74 2f"), span)
                    elif entry["name"] == "WeaponScan.BossFieldGate.SeahorseFalling":
                        self.assertEqual(bytes.fromhex("e6 2f"), span)
                    elif entry["bytes"] == 2:
                        self.assertIn(span, (bytes.fromhex("85 2f"), bytes.fromhex("64 2f")), entry["name"])
                    elif entry["name"] == "WeaponScan.FieldGate":
                        self.assertEqual(bytes.fromhex("c9 12 d0 06 a5 2f d0 13 80 08"), span)
                self.assertEqual(entry["sha256"].upper(), hashlib.sha256(span).hexdigest().upper(), entry["name"])


if __name__ == "__main__":
    unittest.main()
