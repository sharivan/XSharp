import importlib.util
import json
import base64
import hashlib
import runpy
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location("weapon_hud_icons",ROOT/"tools/Export-WeaponHudIcons.py")
icons=importlib.util.module_from_spec(spec)
spec.loader.exec_module(icons)


class WeaponHudIconTests(unittest.TestCase):
    def test_compact_symbols_match_the_original_gameplay_reference_pixels(self):
        read=runpy.run_path(str(ROOT/'tools/Compare-NativeSpritePixels.py'))['read_png']
        for game in icons.WEAPONS:
            packet=json.loads((ROOT/'EnemyExtractor/Data/WeaponHud'/(game+'.json')).read_text())
            entry=next(e for e in packet['entries'] if e['sourceImage']=='meter-01.png')
            image=ROOT/'docs/parity/weapon-hud-icons'/(game.lower()+'-native.png')
            self.assertEqual(entry['sourceImageSha256'],hashlib.sha256(image.read_bytes()).hexdigest().upper())
            width,height,pixels=read(image)
            x,y,w,h=entry['sourceRectangle']
            self.assertEqual((12,11),(w,h))
            expected=b''.join(bytes(pixels[(y+dy)*width+x+dx]) for dy in range(h) for dx in range(w))
            self.assertEqual(expected,base64.b64decode(entry['rgba']))
            self.assertEqual('Snes9x' if game=='X1' else 'BSNESv115+',packet['core'])

    def test_committed_atlases_are_byte_identical_to_native_data_regeneration(self):
        for game,names in icons.WEAPONS.items():
            with self.subTest(game=game):
                root=ROOT/("XSharp.Assets."+game)
                width,pixels,metadata=icons.decode(game,ROOT/"EnemyExtractor/Data/WeaponHud"/(game+".json"))
                self.assertEqual((root/"HUD/WeaponIcons.png").read_bytes(),icons.png(width,pixels))
                actual=json.loads((root/"HUD/WeaponIcons.json").read_text())
                self.assertEqual(metadata["icons"],actual["icons"])
                self.assertEqual(metadata["sourceRomSha1"],actual["sourceRomSha1"])
                self.assertEqual(names,[entry["weapon"] for entry in actual["icons"]])
                images=[]
                for index in range(len(names)):
                    rgba=b"".join(pixels[(y*width+index*12)*4:(y*width+index*12+12)*4] for y in range(11))
                    self.assertGreater(sum(rgba[i]!=0 for i in range(3,len(rgba),4)),8)
                    images.append(rgba)
                self.assertGreaterEqual(len(set(images)),8)

    def test_packet_identity_survives_checkout_line_endings(self):
        with TemporaryDirectory() as directory:
            root = Path(directory)
            packets = Path("EnemyExtractor/Data/WeaponHud")
            (root / packets).mkdir(parents=True)
            for game in icons.WEAPONS:
                (root / ("XSharp.Assets." + game)).mkdir()
            for newline in ("\n", "\r\n"):
                for game in icons.WEAPONS:
                    source = packets / (game + ".json")
                    text = (ROOT / source).read_text(encoding="utf-8")
                    (root / source).write_bytes(text.replace("\n", newline).encode())
                icons.export(root)
                for game in icons.WEAPONS:
                    with self.subTest(game=game, newline=newline):
                        manifest = Path("XSharp.Assets." + game) / "HUD/WeaponIcons.json"
                        self.assertEqual((ROOT / manifest).read_text(encoding="utf-8"),
                                         (root / manifest).read_text(encoding="utf-8"))

    def test_different_game_cannot_be_used_as_the_source(self):
        with self.assertRaisesRegex(ValueError,"game mismatch"):
            icons.decode("X1",ROOT/"EnemyExtractor/Data/WeaponHud/X2.json")


if __name__=="__main__":
    unittest.main()
