import importlib.util
import json
from pathlib import Path
import unittest

ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location("weapon_hud_icons",ROOT/"tools/Export-WeaponHudIcons.py")
icons=importlib.util.module_from_spec(spec)
spec.loader.exec_module(icons)


class WeaponHudIconTests(unittest.TestCase):
    def test_committed_atlases_are_byte_identical_to_native_data_regeneration(self):
        for game,names in icons.WEAPONS.items():
            with self.subTest(game=game):
                root=ROOT/("XSharp.Assets."+game)
                width,pixels,metadata=icons.decode(game,root/"Menus/equipment.xmenu")
                self.assertEqual((root/"HUD/WeaponIcons.png").read_bytes(),icons.png(width,pixels))
                actual=json.loads((root/"HUD/WeaponIcons.json").read_text())
                self.assertEqual(metadata["icons"],actual["icons"])
                self.assertEqual(metadata["sourceRomSha1"],actual["sourceRomSha1"])
                self.assertEqual(names,[entry["weapon"] for entry in actual["icons"]])
                images=[]
                for index in range(len(names)):
                    rgba=b"".join(pixels[(y*width+index*16)*4:(y*width+index*16+16)*4] for y in range(16))
                    self.assertGreater(sum(rgba[i]!=0 for i in range(3,len(rgba),4)),8)
                    images.append(rgba)
                self.assertGreaterEqual(len(set(images)),8)

    def test_different_game_cannot_be_used_as_the_source(self):
        with self.assertRaisesRegex(ValueError,"game mismatch"):
            icons.decode("X1",ROOT/"XSharp.Assets.X2/Menus/equipment.xmenu")


if __name__=="__main__":
    unittest.main()
