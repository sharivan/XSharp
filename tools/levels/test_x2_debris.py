import json
from pathlib import Path
import unittest
import zipfile

ROOT = Path(__file__).resolve().parents[2]


class DebrisTests(unittest.TestCase):
    def test_hook_reuses_ids_and_indexes_by_checkpoint_not_list_order(self):
        from hooks import x2_debris
        entries = {"level.json": b'{"id":"X2/06"}',
                   "checkpoints/checkpoints.json": b'[{"id":1,"nativeRecord":"00000004"},{"id":0,"nativeRecord":"00000002"}]',
                   "events/native.json": b'[{"type":2,"id":29,"subtype":100,"x":4230,"y":944}]',
                   "entities/entities.json": b'[{"ClassName":"logic_timer","Properties":{"targetname":"keep"}}]'}
        x2_debris.apply(entries, ROOT)
        first = entries.copy()
        x2_debris.apply(entries, ROOT)
        self.assertEqual(first, entries)
        timer, settings, line = json.loads(entries["entities/entities.json"])
        self.assertEqual("keep", timer["Properties"]["targetname"])
        self.assertEqual("2,4", settings["Properties"]["CheckpointMaterials"])
        self.assertEqual(["4", "6"], [o["parameter"] for o in line["Outputs"]])

    def test_crossings_keep_their_slots_among_other_camera_markers(self):
        from hooks import x2_debris

        # Two crossings in one column with an unrelated enemy between them.
        events = [dict(type=kind, id=code, x=64, y=y, subtype=0)
                  for y, (kind, code) in enumerate(((2, 0), (2, 28), (3, 0), (2, 29), (2, 21), (2, 11)))]
        rows = [dict(ClassName=name, Properties={}) for name in
                ("trigger_camera_lock", "trigger_change_dynamic_property", "trigger_checkpoint")]
        entries = {"level.json": b'{"id":"X2/06"}',
                   "checkpoints/checkpoints.json": b'[]',
                   "events/native.json": json.dumps(events).encode(),
                   "entities/entities.json": json.dumps(rows).encode()}
        x2_debris.apply(entries, ROOT)
        first = entries.copy()
        x2_debris.apply(entries, ROOT)
        self.assertEqual(first, entries)
        result = json.loads(entries["entities/entities.json"])
        self.assertEqual(["trigger_camera_lock", "trigger_player_crossing", "trigger_player_crossing",
                          "trigger_change_dynamic_property", "trigger_checkpoint", "env_debris_material"],
                         [r["ClassName"] for r in result])
        self.assertEqual(["Vertical", "Horizontal"], [r["Properties"]["orientation"] for r in result[1:3]])

    def test_debris_checkpoints_and_bidirectional_boundaries(self):
        expected = {0: [(4416, 624, "Vertical", 2, 0)], 3: [(704, 1488, "Vertical", 0, 5)],
                    6: [(4230, 944, "Horizontal", 4, 6)],
                    7: [(1760, 5008, "Vertical", 2, 5), (2304, 5024, "Vertical", 0, 2),
                        (5632, 4768, "Vertical", 2, 0)]}
        seen = set()
        for stage, material in enumerate([0, 2, 3, 0, 0, 2, 4, 2, 2, 2, 2, 2, 2]):
            with zipfile.ZipFile(ROOT / f"XSharp.LevelSandbox/Assets/Levels/X2/{stage:02}.xlevel") as z:
                entities = json.loads(z.read("entities/entities.json"))
                checkpoints = json.loads(z.read("checkpoints/checkpoints.json"))
            settings, = [e["Properties"] for e in entities if e["ClassName"] == "env_debris_material"]
            self.assertEqual([material] * len(checkpoints), list(map(int, settings["CheckpointMaterials"].split(","))))
            actual = []
            for e in entities:
                outputs = [o for o in e.get("Outputs", []) if o["target"] == settings["targetname"]]
                if not outputs:
                    continue
                self.assertEqual("trigger_player_crossing", e["ClassName"])
                p = e["Properties"]
                actions = {o["output"]: int(o["parameter"]) for o in outputs if o["input"] == "SetMaterial"}
                self.assertEqual(2, len(outputs))
                seen.update(o["id"] for o in outputs)
                actual.append((int(p["origin"]["x"]), int(p["origin"]["y"]), p["orientation"],
                               actions["OnForward"], actions["OnBackward"]))
            self.assertCountEqual(expected.get(stage, []), actual)
        self.assertEqual(12, len(seen))
