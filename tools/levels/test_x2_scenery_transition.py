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
