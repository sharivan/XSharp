import json
import unittest
from unittest.mock import patch

import regenerate_levels as tool


TARGET = "greenhouse_background"
SETTINGS = dict(MinimumX=1728, FirstX=2128, SecondX=2704, MaximumX=3008,
                MaximumY=1024, HiddenTicks=20, RisePixels=256, RiseStep=16)
PAGES = dict(FirstPage=(0, 1280), SecondPage=(256, 1280))


def point(value):
    return tuple(float(value[k]) for k in "xy")


class WireSpongeTransitionTests(unittest.TestCase):
    def setUp(self):
        package = tool.stage_events(tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel")
        self.native = json.loads(package["events/native.json"])
        self.rows = json.loads(package["entities/entities.json"])
        self.markers = [r for r in self.rows if r["ClassName"] == "env_background_transition"]
        self.assertEqual(2, len(self.markers))
        self.validate()

    def validate(self):
        tool.validate_marker_order(self.native, self.rows, "X2", 2)

    def test_both_entrances_drive_one_background(self):
        driver, = [r for r in self.rows if r["ClassName"] == "env_background_follow"]
        self.assertEqual(TARGET, driver["Properties"]["targetname"])
        self.assertEqual([(1920, 640), (1920, 896)], [point(r["Properties"]["origin"]) for r in self.markers])
        for row in self.markers:
            props = row["Properties"]
            self.assertEqual(TARGET, props["Target"])
            self.assertEqual(SETTINGS, {k: props[k] for k in SETTINGS})
            self.assertEqual(PAGES, {k: point(props[k]) for k in PAGES})

    def test_rejects_changed_transition_settings_on_either_entrance(self):
        changes = {key: value + 1 for key, value in SETTINGS.items()}
        changes.update(Target="other", FirstPage=dict(x=1, y=1280), SecondPage=dict(x=256, y=1279))
        for row in self.markers:
            props = row["Properties"]
            for key, value in changes.items():
                with self.subTest(origin=props["origin"], key=key), patch.dict(props, {key: value}):
                    with self.assertRaises(ValueError):
                        self.validate()

    def test_rejects_reversed_entrances(self):
        a, b = (self.rows.index(row) for row in self.markers)
        self.rows[a], self.rows[b] = self.rows[b], self.rows[a]
        with self.assertRaises(ValueError):
            self.validate()

    def test_rejects_missing_entrance_even_when_native_row_is_also_missing(self):
        self.rows.remove(self.markers[1])
        self.native.remove(next(e for e in self.native if e["type"] == 2 and e["id"] == 0x0C and e["y"] == 896))
        with self.assertRaises(ValueError):
            self.validate()

    def test_rejects_renamed_or_duplicate_receiver(self):
        driver, = [r for r in self.rows if r["ClassName"] == "env_background_follow"]
        with patch.dict(driver["Properties"], targetname="other"), self.assertRaises(ValueError):
            self.validate()
        self.rows.append(driver)
        with self.assertRaises(ValueError):
            self.validate()


class OverdriveTransitionTests(unittest.TestCase):
    def setUp(self):
        package = tool.stage_events(tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel")
        self.programs = package
        self.native = json.loads(package["events/native.json"])
        self.rows = json.loads(package["entities/entities.json"])
        self.markers = [r for r in self.rows if r["ClassName"] == "env_background_transition"]
        self.assertEqual(3, len(self.markers))
        self.validate()

    def validate(self):
        tool.validate_marker_order(self.native, self.rows, "X2", 7)

    def test_arena_checkpoint_needs_its_own_held_background(self):
        driver, = [r for r in self.rows if r["ClassName"] == "env_background_follow"]
        points = [{"id": i} for i in range(3)]
        arena = dict(id=3, scroll=0x10)

        def check(records):
            tool.validate_event_placements("X2", 7, self.native, self.rows, records, None, self.programs)

        check(points)
        with patch.dict(driver["Properties"], CheckpointModes="Half,Half,Hold,Hold"):
            check(points + [arena])
            with self.assertRaisesRegex(ValueError, "checkpoint mode"):
                check(points)
            with self.assertRaisesRegex(ValueError, "checkpoint"):
                check(points + [dict(id=3, scroll=0)])
        with self.assertRaisesRegex(ValueError, "checkpoint mode"):
            check(points + [arena])

    def test_both_axes_share_one_background_and_keep_their_admission_order(self):
        driver, = [r for r in self.rows if r["ClassName"] == "env_background_follow"]
        self.assertEqual("Half,Half,Hold", driver["Properties"]["CheckpointModes"])
        props = [r["Properties"] for r in self.markers]
        self.assertEqual([(1536, 4784), (1696, 5312), (6112, 384)], [point(p["origin"]) for p in props])
        for i, p in enumerate(props):
            self.assertEqual(driver["Properties"]["targetname"], p["Target"])
            self.assertEqual("Vertical" if i == 2 else "Horizontal", p["BandMode"])
            self.assertEqual(256 if i == 2 else 1152, p["MinimumY"])
            if i != 2:
                self.assertEqual((1600, 5936), (p["FirstX"], p["SecondX"]))
            self.assertEqual((0, 256), point(p["FirstPage"]))
            self.assertEqual((256, 256), point(p["SecondPage"]))
            self.assertEqual((20, 256, 16), (p["HiddenTicks"], p["RisePixels"], p["RiseStep"]))

    def test_rejects_wrong_axis_even_with_matching_coordinates_and_identical_pages(self):
        for i, entry in enumerate(self.markers):
            p = entry["Properties"]
            changes = dict(BandMode="Horizontal" if i == 2 else "Vertical", Target="missing",
                           MinimumY=p["MinimumY"] + 1, HiddenTicks=19, RisePixels=128,
                           RiseStep=0, FirstPage=dict(x=0, y=1280), SecondPage=dict(x=128, y=256))
            if i != 2:
                changes.update(FirstX=1601, SecondX=5937)
            for key, value in changes.items():
                with self.subTest(i=i, key=key), patch.dict(p, {key: value}), self.assertRaises(ValueError):
                    self.validate()

    def test_missing_or_reordered_entrances_are_rejected(self):
        a, b = (self.rows.index(entry) for entry in self.markers[:2])
        self.rows[a], self.rows[b] = self.rows[b], self.rows[a]
        with self.assertRaises(ValueError):
            self.validate()
        self.rows[a], self.rows[b] = self.rows[b], self.rows[a]
        self.rows.remove(self.markers[2])
        self.native.remove(next(e for e in self.native if e["type"] == 2 and e["id"] == 15))
        with self.assertRaises(ValueError):
            self.validate()
