"""Optional consecutive-frame evidence for the supplied X3 USA capture pairs."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_godkarmachine as live


# Consecutive BSNES presentations and complete memory-domain digests.
# The XSharp integration tests separately exercise the corresponding rules.
HANDS = {
    "high": "C481A2C21D09FD7A403EE6C805E949FF4C57A66004C9ACF24588A62AB0472428",
    "miss": "8B0A75B67DEC9E0422CFE0997479B8B3487BBAF4B39EEEBBFF4E4FE760C3CD74",
    "throw": "408A92DC434F0F66154DA8EE7B03199485C5D6B4EB6B1628729A412B650072A4",
    "grab": "713F0896E3E6FE0AE90F0FBF215583593054774B447A55DEA59AC0D37F7FA0FF",
}

RASTER = {
    "raster24": ("5f66eccafd1fdef1ddc62a81ee98b86dc7bb9e02238c6a7d1b8e4c397d81197e",
                 "301faf94f0409d491ad7fca6203de0d89a9ca31f45c115369c90662691567256",
                 "32ae17d853fc4fcecac0e861f6729036afec52c60a346b9d6a2b464e1f02fc48",
                 "5D7A6BFD236A4B72F4279BA04A63317D8B62A8709C84B14A2B1D410760DD3B6F"),
    "raster27": ("732bc15a75c4a46f69b262bc95a246330dda012dec2b43ca2ef04f6a1ced93cb",
                 "84d06d0aa7a9bada1d01553e9257b0241715e3bc0f9dba29ea3989181313c191",
                 "f5f61ee4f83a4732fcbd5e0b966aff2876e571f1394ce774b1a7a62ba9ada599",
                 "D34D63070E70AF639DDF9F36E4794439988C7EE9F0BF02D2231150436250D56E"),
    "raster28": ("e887b5596f916ecfc242dc9aaef01cb72b04b1da747c28f891ad1dfe1a96db72",
                 "b9025337065596591ebbed7b764ba648115e3515388bfb2ec6ea73f6a43134d4",
                 "7b05194c416206295b240dd5fc3066c5ab4daeac0a0461c5ae380cd4be9258b8",
                 "55525627B0A5471591920581BF08DB505DA56969E81BF81F2DC313B757CC4F00"),
    "raster29": ("dad43c7e20368a1d93ce8533689dfcc8ad7dca96c0e1ccdf2d9db90f01cb21bb",
                 "870bfa789d06818fc9cdc7dac249b5734fe0707a685c474a4824f0dddbd10fc6",
                 "5330f9a1e9df0c5cb0bb453dee83545d4be7beac5e0750e0aac656d0f8333a8b",
                 "3A3E53773712329C380E67872928472AD42ABA1C8C7636E248ED9E9017FDB0A1"),
    "raster31": ("b9f0115a8bf5db9631a973c8067d307a3e3bf1237cbb4cf8957ebf38b2dd1348",
                 "5df8aae099098a8d2d1ee749d15988486819b2aeb1bea34954652add98e5ecde",
                 "de1a6841cab0f00c73c320bd1135ba8220749d9832ba0bdea0a02ab35ba44588",
                 "76788ADF297F5178DF7121FBB4B8EFBE368DC808AD3BD91D9F844063D686EFB3"),
    "raster32": ("4001bfa76b272a78f93270382cecbf16909bac4cb96e66e5625ef5465bab9f78",
                 "5b65af8b015156bae678aaddc24942a63d689186c94f1eabb95f25ab0b449d98",
                 "6b010b1e4d1d6713abf276a72ea6d0c4c01a5b9c29b1c284975fa3dee3bcec75",
                 "1A57EA52A60A1E0118076E6A812944D29B0065E1975DB03F379FF9AFAA2403D4"),
}

EXPECTED = {
    "aim": ("1e3e0c4eafbf4a2b6c3b663a98ff05b4865f5f7abb154b1e0a2c1015eab72d2f",
            "d4a8d7dc264fc594d8ef7f89631e582c74343fb26f5503ca7aebc80c0f25ded1"),
    "fusion": ("36a138d55469662f62671625a8acc702662f9f02381daddbae10ef81cd6c3866",
               "49260a7e33a576a7218cb7d3576acec9409e0f0370864cac3b2a4a84df3b38c4"),
    "damage": ("44f5253e98c7bf30cb7b6d35524a3fabf0df8a50cb98a2a730fdf096b0a1ad5c",
               "a870f20c157e9bd3360eabb3d37fd8f12e5c9e45b3c0084a750aa7963e0027e4"),
    "grab": ("2e222c6ac970d228b1c27e9f8e159afcc7c1c79d70830d9ad99c87929821ad29",
              "ecdbca35a94610177de2a4df6142d9c42868f2a03a69822a95a68e76301e5042"),
    "throw": ("c5509c28097e6e28e33b015f226c8eab74dcd0b0802023210092e09e0ae3597a",
               "8819776c82fb62f13753faca80c42620ab57cd860730b852c7b1a2ca89062e8d"),
    "miss": ("e3981d9e5141c1077a83808082a2f927234349d05e5099c7df917fec9a661bc7",
              "58b9d6a4573282ae03fa32b1e5ee04de229b04fde8f59aba6a23f64769875b32"),
    "high": ("0b4dee5f88cfab0bc9ed7cf8cb92e9bb53c62d54f4142f133f09773571f48101",
              "b2a2713cf7c939a7527533c6049a04ec1685df9f5a57c58987dea9531d42c094"),
}


class FusionCapture(unittest.TestCase):
    def test_both_runs_use_the_same_inputs_and_core(self):
        import tempfile
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder)
            for trial in live.TRIALS:
                normal = live.script(path, "normal", trial)
                paused = live.script(path, "paused", trial)
                self.assertEqual(normal, paused.replace("local STEP=true", "local STEP=false"))
                self.assertIn("BSNESv115+", normal)
                self.assertIn("assert(emu.framecount()==n", normal)
                self.assertIn("client.speedmode(100)", normal)
                self.assertIn("client.SetSoundOn(false)", normal)
                self.assertNotIn("@SITES@", normal)
                self.assertNotIn("@VRAM@", normal)
                self.assertEqual('out.."vram.bin"' in normal, trial == "fusion")
                self.assertNotIn("@FIRE@", normal)
                self.assertNotIn("@HEALTH@", normal)
                self.assertNotIn("@RUN@", normal)
                self.assertNotIn("@LEFT@", normal)
                self.assertEqual("memory.write_u8(0x9FF,32" in normal, trial == "throw")
                self.assertEqual("Y=fight and false" in normal, trial in live.HAND_TRIALS or trial == "aim")
                self.assertNotIn("@AIM@", normal)
                self.assertEqual("0x04D38F" in normal, trial == "aim")

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_FUSION_RASTER"), "Requires private window timing pairs")
    def test_delayed_advance_moves_the_window_relative_to_the_player(self):
        from x3_godkarmachine_fusion import raster_window
        base = live.private(Path(os.environ["XSHARP_TEST_X3_FUSION_RASTER"]))
        self.assertEqual(set(RASTER), set(live.RASTER_TRIALS))
        for trial, delay in live.RASTER_TRIALS.items():
            with self.subTest(trial=trial):
                normal, paused = [base / trial / mode for mode in live.MODES]
                first, last = live.TRIALS[trial]
                result = live.compare(normal, paused, first, last)
                pixels, states, calls, scan = RASTER[trial]
                self.assertEqual((pixels, states, calls),
                                 (result["rgba"], result["hashes"]["samples.csv"], result["hashes"]["calls.csv"]))
                for folder in (normal, paused):
                    self.assertEqual((2212 + delay, scan), raster_window(folder, first))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_FUSION_ENTRY"), "Requires the private fusion VRAM capture pair")
    def test_entry_images_and_clocks(self):
        from x3_godkarmachine_fusion import entry_digests
        folder = live.private(Path(os.environ["XSHARP_TEST_X3_FUSION_ENTRY"])) / "fusion"
        normal, paused = [folder / mode for mode in live.MODES]
        first, last = live.TRIALS["fusion"]
        result = live.compare(normal, paused, first, last)
        self.assertEqual(EXPECTED["fusion"], (result["rgba"], result["hashes"]["samples.csv"]))
        self.assertEqual(335, live.check_fusion(normal, first)["reveal"])
        for run in (normal, paused):
            with self.subTest(run=run.name):
                self.assertEqual(dict(
                    player="E18C65ABD507821A12B058706356FC3EE07F198CC1963279FF9B9294F2E1A230",
                    wait="E57651A0F859689F10DBCE9BA0C957C084FB265175EB95F2DB53E20208268AC0", talk=80,
                    officers="CC8264B50B2209A7DBBC45EB17024C23E9FCA3EBBE3C7CA89FC1C97049584F6B",
                    raw="5F6E2F8FACA7C495FA4388D55438B4AE93A0D2B6EF2EE581C935C9F54F6404E6", scanline_pixels=622,
                    room="BE402C4E8655BF3E7482E24CB9DEE8C31F23E02A35F0BDC3894F114B2D5F76D3",
                    door="3A03C7CFC9A0C9582A19C4081574D6A4A0578A0DDB32565B8F085680C4CD8F90", panel_pixels=85920,
                    window="F971E25BBBF249C98B85B486F8253B1991B0B222274D836B7038E350D92ACE3A", glyph_pixels=248370,
                    wait_pixels="CA4019720B172B87DC0BE7AD6762B64C1A6485E15A77EDF0D98B2B708E4C8DF7",
                    pixels=3032694, pages=299), entry_digests(run, first))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_FUSION"), "Requires private BSNESv115+ captures")
    def test_capture_pairs(self):
        self.check_pairs("XSHARP_TEST_X3_FUSION", ("fusion", "damage"))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_HANDS"), "Requires private BSNESv115+ captures")
    def test_hand_pairs(self):
        self.check_pairs("XSHARP_TEST_X3_HANDS", live.HAND_TRIALS)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_AIM"), "Requires private BSNESv115+ captures")
    def test_aim_pair(self):
        self.check_pairs("XSHARP_TEST_X3_AIM", ("aim",))

    def check_pairs(self, variable, trials):
        folder = live.private(Path(os.environ[variable]))
        for trial in trials:
            bounds = live.TRIALS[trial]
            with self.subTest(trial=trial):
                normal, paused = [folder / trial / mode for mode in live.MODES]
                result = live.compare(normal, paused, *bounds)
                self.assertEqual(result["count"], bounds[1]-bounds[0]+1)
                self.assertEqual(EXPECTED[trial], (result["rgba"], result["hashes"]["samples.csv"]))
                if trial == "aim":
                    self.assertEqual([21, 20, 21, 21, 22], live.check_aim(normal, bounds[0]))
                    continue
                if trial in live.HAND_TRIALS:
                    evidence = live.check_hands(normal, bounds[0], trial)
                    for run in (normal, paused):
                        self.assertEqual(HANDS[trial], live.hand_fingerprint(run, bounds[0], trial))
                    if trial == "miss":
                        self.assertEqual([2972, 2972], evidence["dock"])
                    elif trial == "high":
                        self.assertEqual([2975, 2975], evidence["dock"])
                    elif trial == "throw":
                        self.assertEqual([3258, 3259], evidence["dock"])
                    else:
                        self.assertEqual(3149, evidence["punch"])
                    continue
                self.assertEqual(8, len(live.check_audio(paused)["activeCursorUpdates"]))
                if trial == "fusion":
                    self.assertEqual(335, live.check_fusion(normal, bounds[0])["reveal"])
                    self.assertEqual([2782, 3008, 3103], live.check_waves(normal, bounds[0]))
                else:
                    self.assertEqual([2881, 2953], live.check_damage(normal, bounds[0])["hits"])


if __name__ == "__main__":
    unittest.main()
