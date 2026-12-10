"""Protect editor previews when a legacy sheet is replaced by native OAM art."""
import importlib.util
import json
from pathlib import Path
import unittest

ROOT=Path(__file__).resolve().parents[2]

spec=importlib.util.spec_from_file_location("editor_sprite_metadata",ROOT/"tools/editor_sprite_metadata.py")
metadata=importlib.util.module_from_spec(spec)
spec.loader.exec_module(metadata)

class EditorNativePreviewTests(unittest.TestCase):
    def test_flammingle_uses_the_body_idle_frame_instead_of_the_first_flame_image(self):
        self.check('Flammingle.Flammingle','flammingle-art.json','Idle',3)
    def test_spiky_preview_uses_its_native_initial_frame(self):
        self.check("Spiky","spiky-art.json","Wheeling")

    def test_jamminger_preview_uses_native_first_idle_image(self):
        self.check("Jamminger","jamminger-art.json","Idle")

    def test_raybit_preview_uses_the_native_idle_frame(self):
        self.check("RayBit.RayBit","raybit-art.json","Idle")

    def test_tombot_preview_uses_the_native_initial_frame_and_origin(self):
        self.check('Tombot.Tombot','tombot-art.json','LiftOff')

    def test_snow_shooter_preview_uses_the_native_idle_crop_and_origin(self):
        self.check('SnowShooter.SnowShooter','snow-shooter-art.json','Idle')

    def test_snowball_preview_uses_the_native_small_crop_and_origin(self):
        self.check('Snowball.Snowball','snowball-art.json','Small')

    def test_native_preview_regenerates_without_rom_or_engine_startup(self):
        result=metadata.native_preview(ROOT,
            'XSharp/Engine/Entities/Enemies/SnowShooter/SnowShooter.cs',
            'docs/enemies/native/snow-shooter-art.json',
            'XSharp/Assets/Sprites/Enemies/X1/Snow Shooter.png',1,'Idle')
        self.assertEqual((0,0,21,44,10,-6),tuple(result[k] for k in ['x','y','width','height','pivotX','pivotY']))
        self.assertEqual('',result['origin'])

    def test_unretained_native_preview_selector_is_rejected(self):
        with self.assertRaisesRegex(ValueError,'selector'):
            metadata.native_preview(ROOT,
                'XSharp/Engine/Entities/Enemies/SnowShooter/SnowShooter.cs',
                'docs/enemies/native/snow-shooter-art.json',
                'XSharp/Assets/Sprites/Enemies/X1/Snow Shooter.png',10,'Idle')

    def test_unmatched_native_atlas_is_rejected(self):
        with self.assertRaisesRegex(ValueError,'atlas'):
            metadata.native_preview(ROOT,
                'XSharp/Engine/Entities/Enemies/SnowShooter/SnowShooter.cs',
                'docs/enemies/native/snow-shooter-art.json',
                'XSharp/Assets/Sprites/Enemies/X1/Snowball.png',1,'Idle')

    def test_refresh_preserves_unrecognized_previews_and_existing_order(self):
        old=[dict(type='player',x=1),dict(type='enemy',x=2)]
        found=[dict(type='enemy',x=3),dict(type='new_enemy',x=4)]
        self.assertEqual([old[0],found[0],found[1]],metadata.merge_previews(old,found))
        self.assertEqual(2,old[1]['x'])

    def check(self,actor,manifest,sequence,index=0):
        frames=json.loads((ROOT/'XSharpLevelEditor/Assets/Entities/LegacySprites.json').read_text(encoding='utf-8-sig'))
        preview=next(r for r in frames if r['type']=='XSharp.Engine.Entities.Enemies.'+actor)
        art=json.loads((ROOT/'docs/enemies/native'/manifest).read_text(encoding='utf-8-sig'))
        frame=art['frames'][index]
        expected=[frame[k] for k in ['Left','Top','Width','Height']]+frame['Origin']+['',sequence]
        actual=[preview[k] for k in ['x','y','width','height','pivotX','pivotY','origin','sequence']]
        self.assertEqual(expected,actual)

if __name__=='__main__':unittest.main()
