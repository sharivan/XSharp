import hashlib
from itertools import product
import json
import os
from pathlib import Path
import unittest
import zipfile

import regenerate_levels as tool


ROOT = tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3"
GAMES = json.loads(tool.CONFIG.read_text())["games"]
PROFILE = GAMES["X3"]
ROM = Path(os.environ.get("XSHARP_TEST_ROM_X3", tool.ROOT / "XSharp/Assets/ROMs" / PROFILE["rom"]))


def stage_entries(path):
    with zipfile.ZipFile(path) as archive:
        entries = {key: archive.read(key) for key in archive.namelist()
                   if key.startswith("scripts/") or key in ("level.json", "entities/entities.json", "checkpoints/checkpoints.json",
                              "layouts/variants.json", "events/native.json", "events/vile-alive.json", "resources/index.json")}
        # Identity checks only need the names of referenced programs.
        entries.update((key, b"") for key in archive.namelist() if key.startswith("animations/"))
        return entries


def changed_route(entries, stage, edit):
    if stage == 11:
        rows = json.loads(entries["entities/entities.json"])
        edit(rows)
        return {**entries, "entities/entities.json": json.dumps(rows).encode()}
    route = json.loads(entries["events/vile-alive.json"])
    edit(route["entities"])
    return {**entries, "events/vile-alive.json": json.dumps(route).encode()}


class GeneratedResourceTests(unittest.TestCase):
    def test_all_published_routes_cover_their_generated_resource_states(self):
        paths = [ROOT.parent / game / f"{stage:02}.xlevel"
                 for game, profile in GAMES.items() for stage in range(profile["stages"])]
        routes = {}
        for path in paths:
            with self.subTest(package=str(path.relative_to(ROOT.parent))):
                entries = stage_entries(path)
                tool.validate_identity(entries, path.parent.name, int(path.stem), require_resource_index=True)
                identity = json.loads(entries["level.json"])["id"]
                routes[identity] = len(json.loads(entries["resources/index.json"]))
                if identity == "X3/11":
                    routes["X3/14"] = len(json.loads(entries["events/vile-alive.json"])["resources"])
        self.assertEqual((40, 41, 1768), (len(paths), len(routes), sum(routes.values())))

    def test_fortress_encounter_bank_is_available_without_changing_startup(self):
        entries = stage_entries(ROOT.parent / "X1/09.xlevel")
        level = json.loads(entries["level.json"])
        self.assertEqual((0, 0, 0), tuple(level[k] for k in tool.RESOURCE_AXES))
        native = json.loads(entries["events/native.json"])
        self.assertEqual([(2688, 1392)], [(e["x"], e["y"]) for e in native if e["type"] == 2 and e["id"] == 12])
        states = json.loads(entries["resources/index.json"])
        self.assertEqual(list(product(range(11), [0], range(6))),
                         sorted(tuple(s[k] for k in tool.RESOURCE_AXES) for s in states))
        states = [s for s in states if s["objectTile"] != 10]
        entries["resources/index.json"] = json.dumps(states).encode()
        with self.assertRaisesRegex(ValueError, "missing state .*10, 0, 0"):
            tool.validate_identity(entries, "X1", 9, require_resource_index=True)

    def test_buffalo_snow_precedes_the_locks_in_its_entry_column(self):
        entries = stage_entries(ROOT / "02.xlevel")
        native = json.loads(entries["events/native.json"])
        rows = json.loads(entries["entities/entities.json"])
        tool.validate_marker_order(native, rows, "X3", 2)
        snow = next(r for r in rows if r["ClassName"] == "env_scrolling_overlay")
        rows.remove(snow)
        rows.append(snow)
        with self.assertRaisesRegex(ValueError, "camera marker order"):
            tool.validate_marker_order(native, rows, "X3", 2)

    def test_full_regeneration_requires_an_index_even_when_legacy_subsets_omit_it(self):
        entries = {"level.json": b'{"game":"X3","stageId":12,"id":"X3/12"}',
                   "entities/entities.json": b"[]"}
        tool.validate_identity(entries, "X3", 12)
        with self.assertRaisesRegex(ValueError, "X3/12.*resource"):
            tool.validate_identity(entries, "X3", 12, require_resource_index=True)

    def test_default_shared_snapshots_and_both_directions_contribute_to_the_index(self):
        selectors = [(" object_tile ", 2, 3), ("BACKGROUND_TILE", 7, 0), (" Palette ", 4, 0)]
        rows = [dict(ClassName="trigger_change_dynamic_property", Properties=dict(
            origin=dict(x=16, y=32), prop=key, orientation="vertical", forward=fwd, backward=back))
                for key, fwd, back in selectors]
        native = [dict(type=2, id=21 + i, subtype=fwd | (back << 4), x=16, y=32)
                  for i, (_, fwd, back) in enumerate(selectors)]
        entries = {"level.json": b'{"game":"X3","stageId":12,"id":"X3/12","objectTile":2}',
                   "events/native.json": json.dumps(native).encode(),
                   "entities/entities.json": json.dumps(rows).encode(),
                   "checkpoints/checkpoints.json": b'[{"palette":5}]'}
        # The implicit default is available without an index row. Multiple
        # selectors may resolve to the same snapshot, including the base one.
        states = [dict(objectTile=obj, backgroundTile=bg, palette=pal,
                       path="resources/snapshots/shared.xlevel" if pal else None)
                  for obj, bg, pal in product((0, 2, 3), (0, 7), (0, 4, 5)) if (obj, bg, pal) != (2, 0, 0)]

        def validate(index):
            tool.validate_identity({**entries, "resources/index.json": json.dumps(index).encode()}, "X3", 12)

        validate(states)
        for key, value in (("objectTile", 3), ("backgroundTile", 7), ("palette", 4), ("palette", 5)):
            with self.subTest(key=key, value=value), self.assertRaisesRegex(ValueError, "X3/12.*resource"):
                validate([s for s in states if s[key] != value])
        for invalid in (states + states[:1], [{**states[0], "objectTile": False}] + states[1:]):
            with self.assertRaisesRegex(ValueError, "X3/12.*resource"):
                validate(invalid)

    def test_indirect_dependencies_cannot_disappear_from_an_otherwise_complete_index(self):
        for stage, actor, axis, value in ((0, None, "backgroundTile", 2), (7, 0x30, "objectTile", 9)):
            with self.subTest(stage=stage):
                metadata = dict(game="X3", stageId=stage, id=f"X3/{stage:02}")
                native = [] if actor is None else [dict(type=3, id=actor, subtype=0, x=16, y=32)]
                entities = [dict(ClassName="env_parallax_plane", Properties=dict(BackgroundTileBank=2))] if stage == 0 else []
                entries = {"level.json": json.dumps(metadata).encode(), "events/native.json": json.dumps(native).encode(),
                           "entities/entities.json": json.dumps(entities).encode(),
                           "resources/index.json": json.dumps([{axis: value, "path": None}]).encode()}
                tool.validate_identity(entries, "X3", stage)
                with self.assertRaisesRegex(ValueError, f"X3/{stage:02}.*resource"):
                    tool.validate_identity({**entries, "resources/index.json": b"[]"}, "X3", stage)

        spawner = dict(ClassName="logic_sea_attacker_spawner", Properties={})
        tool.validate_resource_index("X1/01", {}, [dict(palette=1, path=None)], [], [spawner], [])
        with self.assertRaisesRegex(ValueError, "X1/01.*resource"):
            tool.validate_resource_index("X1/01", {}, [], [], [spawner], [])


class EventSourceTriggerTests(unittest.TestCase):
    def setUp(self):
        self.entries = stage_entries(ROOT / "11.xlevel")

    def test_doppler_ii_accepts_both_intact_palette_streams(self):
        alternate = json.loads(self.entries["events/vile-alive.json"])
        self.assertEqual(14, alternate["stageId"])
        primary = json.loads(self.entries["entities/entities.json"])
        for rows, count in ((primary, 10), (alternate["entities"], 12)):
            self.assertEqual(count, sum(row["ClassName"] == "env_palette_animation" for row in rows))
        tool.validate_identity(self.entries, "X3", 11)

    def test_doppler_ii_requires_palette_program_in_the_selected_stream(self):
        damaged = self.entries.copy()
        alternate = json.loads(damaged["events/vile-alive.json"])
        program = "animations/palette-42.json"
        self.assertIn(program, damaged)
        del alternate["animations"][program]
        damaged["events/vile-alive.json"] = json.dumps(alternate).encode()
        with self.assertRaisesRegex(ValueError, "Missing extracted palette animation program"):
            tool.validate_identity(damaged, "X3", 11)

    def test_doppler_ii_rejects_missing_or_shifted_palette_activations(self):
        # Each stream uses program 42 at three locations. Removing one actor
        # leaves its program referenced, so a file inventory cannot catch it.
        for stage in (11, 14):
            for change in ("remove", "shift"):
                def edit(rows):
                    actors = [row for row in rows if row["ClassName"] == "env_palette_animation"
                              and row["Properties"]["Program"] == "animations/palette-42.json"]
                    self.assertEqual(3, len(actors))
                    if change == "remove":
                        rows.remove(actors[1])
                    else:
                        origin = actors[1]["Properties"]["origin"]
                        origin["x"] = float(origin["x"]) + 0.5

                with self.subTest(stage=stage, change=change):
                    damaged = changed_route(self.entries, stage, edit)
                    with self.assertRaisesRegex(ValueError, "Palette animation placements"):
                        tool.validate_identity(damaged, "X3", 11)

    def test_generated_splitters_keep_the_full_resource_state_in_each_route(self):
        # Both X3 streams have an object change at (1536,1120). X1/06 has
        # a palette change at (416,800). Neither target state is a checkpoint.
        for game, stage, target in (("X1", 6, (0, 0, 4)), ("X3", 11, (1, 0, 0)), ("X3", 14, (1, 0, 0))):
            with self.subTest(game=game, stage=stage):
                entries = self.entries if game == "X3" else stage_entries(ROOT.parent / "X1/06.xlevel")
                package_stage = 11 if game == "X3" else stage
                tool.validate_identity(entries, game, package_stage)
                path = "events/vile-alive.json" if stage == 14 else "resources/index.json"
                source = json.loads(entries[path])
                states = source["resources"] if stage == 14 else source
                row, = [s for s in states if (s["objectTile"], s["backgroundTile"], s["palette"]) == target]
                states.remove(row)
                damaged = {**entries, path: json.dumps(source).encode()}
                with self.assertRaisesRegex(ValueError, f"{game}/{stage:02}.*resource"):
                    tool.validate_identity(damaged, game, package_stage)

    def test_each_route_needs_one_background_driver_and_its_checkpoint_modes(self):
        tool.validate_identity(self.entries, "X3", 11)
        for stage in (11, 14):
            for change in ("remove", "duplicate", "wrong mode"):
                def edit(rows):
                    driver, = [row for row in rows if row["ClassName"] == "env_background_follow"]
                    if change == "remove":
                        rows.remove(driver)
                    elif change == "duplicate":
                        rows.append(driver)
                    else:
                        props = driver["Properties"]
                        modes = props["CheckpointModes"].split(",")
                        modes[-1] = "Full" if modes[-1] != "Full" else "Half"
                        props["CheckpointModes"] = ",".join(modes)

                with self.subTest(stage=stage, change=change):
                    damaged = changed_route(self.entries, stage, edit)
                    with self.assertRaisesRegex(ValueError, f"X3/{stage}.*background"):
                        tool.validate_identity(damaged, "X3", 11)

    @unittest.skipUnless(ROM.is_file(), "Provide the X3 ROM.")
    def test_directional_actions_are_validated_before_both_products_can_inherit_a_mistake(self):
        raw = ROM.read_bytes()
        image = raw[len(raw) % 32768:]
        self.assertEqual(PROFILE["sha1"], hashlib.sha1(image).hexdigest().upper())
        for path in sorted(ROOT.glob("*.xlevel")):
            with self.subTest(package=path.name):
                tool.validate_identity(stage_entries(path), "X3", int(path.stem), image)

        for stage in (11, 14):
            for key in ("Orientation", "BackwardOffset", "ForwardOffset", "BackwardMode", "ForwardMode"):
                def edit(rows):
                    # The second crossing is specific to the Vile-alive stream.
                    props = [row["Properties"] for row in rows if row["ClassName"] == "trigger_background_scroll"][-1]
                    if key == "Orientation":
                        props[key] = "Vertical" if props[key] == "Horizontal" else "Horizontal"
                    elif key.endswith("Mode"):
                        props[key] = "Full" if props[key] != "Full" else "Half"
                    else:
                        axis = "x" if key == "ForwardOffset" else "y"
                        props[key][axis] = float(props[key][axis]) + 0.5

                with self.subTest(stage=stage, key=key):
                    damaged = changed_route(self.entries, stage, edit)
                    with self.assertRaisesRegex(ValueError, f"X3/{stage}.*background"):
                        tool.validate_identity(damaged, "X3", 11, image)


if __name__ == "__main__":
    unittest.main()
