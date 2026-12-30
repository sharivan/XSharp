"""B62 and B63. Check desktop pass boundaries against the pinned rendering code."""
from hashlib import sha256
import os
import unittest

import native_x2_alarm_pass as alarm
from managed_field_symbols import DEC29, source_bytes


class PassCount(unittest.TestCase):
    def test_adjacent_banks_coalesce_only_within_one_plane(self):
        empty = ((), (), (), ())
        aisle = ((), (), (6, 5, 7, 4), ())
        self.assertEqual(alarm.passes(empty), (2, 0))
        self.assertEqual(alarm.passes(aisle), (2, 1))
        self.assertEqual(alarm.passes(((), (), (6, 5, None, 7, 4), (6,))), (2, 3))
        self.assertEqual(alarm.passes(((), (), (6, 3, 4, 8, 7), (2,))), (2, 3))
        self.assertEqual(alarm.passes(aisle, interleaved=True), (2, 1))
        self.assertEqual(alarm.passes(aisle, active=False), (0, 0))

    def test_rear_planes_can_split_the_map_pass(self):
        planes = ((4, 7), (3, None), (5, 0, 7), (6,))
        self.assertEqual(alarm.passes(planes, rear=True), (2, 4))
        self.assertEqual(alarm.passes(planes, rear=True, interleaved=True), (4, 4))
        for invalid in (planes, planes[2:]):
            with self.assertRaises(ValueError):
                alarm.passes(invalid)

    def test_two_copies_per_finished_32_bit_pass(self):
        self.assertEqual(alarm.extent(1, 1), (57344, 458752))
        self.assertEqual(alarm.extent(4, 1), (917504, 7*1024**2))
        self.assertEqual(alarm.extent(4, 3), (2752512, 21*1024**2))
        self.assertEqual(alarm.extent(4, 3*124), (341311488, 2604*1024**2))
        self.assertEqual(alarm.extent(1, 0), (0, 0))
        for args in ((1, -1), (0, 2), (0.5, 2)):
            with self.assertRaises(ValueError):
                alarm.extent(*args)

    def test_component_range_and_saturation(self):
        self.assertEqual([alarm.expand(i) for i in (0, 1, 3, 4, 16, 31)], [0, 8, 24, 33, 132, 255])
        self.assertEqual(alarm.rgb_reference(31), sha256(bytes(
            n for b in range(32) for g in range(32) for _ in range(32)
            for n in (b*8+(b >> 2), g*8+(g >> 2), 255, 255))).hexdigest())
        self.assertNotEqual(alarm.rgb_reference(14), alarm.rgb_reference(18))
        for red in (-1, 32):
            with self.assertRaises(ValueError):
                alarm.rgb_reference(red)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_FIELD_SOURCE") == "1", "Requires the pinned desktop source tree")
class HostCode(unittest.TestCase):
    def check_order(self, path, *parts):
        source = source_bytes(path, revision=DEC29).decode("utf-8-sig")
        pos = 0
        for part in parts:
            j = source.find(part, pos)
            self.assertGreaterEqual(j, 0, (path, part))
            pos = j+len(part)

    def test_default_target_and_backend_calls(self):
        self.check_order("XSharpShared/Engine/Consts.cs", "SCREEN_WIDTH = 256", "SCREEN_HEIGHT = 224",
                         "DEFAULT_DRAW_SCALE = 4", "DEFAULT_DRAW_SCALE * SCREEN_WIDTH",
                         "DEFAULT_DRAW_SCALE * SCREEN_HEIGHT")
        self.check_order("XSharp/Engine/BaseEngine.cs", "public Vector StageSize", "= DEFAULT_CLIENT_SIZE;")
        self.check_order("XSharp.LevelSandbox/XSharp.LevelSandbox.csproj", "XSharpDX9.csproj")
        self.check_order("XSharpDX9/Engine/DX9Engine.cs", "void ReadSnesColorPixels(",
                         "Device.GetRenderTargetData(source, readback)", "readback.LockRectangle(",
                         "Marshal.Copy(", "readback.UnlockRectangle()")
        self.check_order("XSharpSDL/SdlEngine.cs", "void ReadSnesColorPixels(", "CopyRenderPixels(pixels)")
        self.check_order("XSharpSDL/SdlTexture.cs", "void CopyRenderPixels(", "SDL_RenderReadPixels(",
                         "CopyTo(destination)")

    def test_color_pass_includes_both_traversals(self):
        self.check_order("XSharp/Engine/CentipedeAlarmColor.cs", "if (red == 0) return false;",
                         "snesColor.Configure(0x13", "RenderLowerWorld(", "RenderSnesSprites(0,",
                         "FinishSnesPass(SnesColorLayer.Bg1)", "RenderSnesSprites(1,")
        self.check_order("XSharp/Engine/SnesColorComposition.cs", "private void UploadSnesPass(",
                         "snesColor.Apply(", "UploadSnesPixels(snesUpload", "private void UploadSnesPixels(",
                         "Marshal.Copy(", "upload.UnlockRectangle()", "DrawSnesComposedTexture(upload)",
                         "private void FinishSnesPass(", "ReadSnesColorPixels(", "UploadSnesPass(layer)",
                         "if (!actors || !HasRearSprites())", "foreach (var pass in LowerPasses(",
                         "private void RenderSnesSprites(", "OriginalObjectPalette is >= 4 and <= 7",
                         "if (pending && !math)", "if (math && !pending)", "sprite.Render(this)",
                         "if (pending)", "FinishSnesPass(SnesColorLayer.ObjectHigh)")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_DEC29_BUILD"), "Requires ec8ed7b1 assemblies and .NET 9")
class CompiledColor(unittest.TestCase):
    def test_every_opaque_five_bit_color_in_each_selected_and_excluded_layer(self):
        hashes, times = alarm.compiled(os.environ["XSHARP_TEST_DEC29_BUILD"], DEC29)
        self.assertFalse(times)
        alarm.verify(hashes)
        hashes["Bg1", 17] = hashes["Bg1", 18]
        with self.assertRaisesRegex(ValueError, "RGB mismatch"):
            alarm.verify(hashes)


if __name__ == "__main__":
    unittest.main()
