"""B197. Recompute opening scene order and indexed loadouts with the local X2 release."""
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_intro_first as n
from annotated_routines import load_game
from test_x2_intro_first import wanted

PILOT = {
    104: "5626B4FF4A04F4152872EDD862B1C7DE28173917EDC015D1E1CEA6A50562A5C1",
    106: "507868B1638F8C77D70BB1FEBCDC75F0FA7CC81AF4014B41D00889A9D6D73E75",
    105: "4AB811F29C5B8325C797320DD8B0909222717354FAEFDFAF6206C1BA8AAB4D7E",
    23: "B482996C2EF842D7457F9C747D1A3C55BE1BDD4758B2E4F3DF90049A35AEE774",
    24: "AAE491E1BFF509DC872C94EC316C746A9F75D5F109133A7ECA060A77F069F94F",
    25: "D7667EDEB5CB1B75A6E9C4378AAB121820723894F8FB37FF5ADCDE08CFD2C6BF",
    0: "4D39D283AEE78364FBC8A37179650DA1DB52B525AB15370C561BFD2551E745F0",
}


def layer(image, vram, group, pose):
    actor = n.obj.Submission(0, 0, 128, 112, 0x62, group, pose, 0)
    pixels = {}
    for part in n.obj.project("X2", image, [actor], (0, 0), 0):
        e = part.entry
        for y in range(e.y, e.y + e.side):
            for x in range(e.x, e.x + e.side):
                index = n.obj.ink(e, vram, x, y) & 15
                if index:
                    pixels.setdefault((x - 128, y - 112), index)
    return pixels


def strip_digest(image, pose):
    memory = n.load_tiles(image, pose)
    dots = {group: layer(image, memory, group, pose) for group in (0, 24, 93, 94, 95)}
    strip = bytearray(16 * 64 * 80)
    for bits in range(16):
        # ArmorParts swaps body and arm bits with respect to $1FD0.
        raw = (bits & 9) | ((bits & 2) << 1) | ((bits & 4) >> 1)
        for _, group in wanted(raw):
            for (x, y), ink in dots[group].items():
                assert -32 <= x < 32 and -48 <= y < 32
                i = (bits * 80 + 48 + y) * 64 + 32 + x
                if not strip[i]:
                    strip[i] = ink
    return sha256(strip).hexdigest().upper()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the local X2 USA revision")
class IntroComposition(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_full_ride_and_jump_images_for_each_loadout(self):
        for pose, digest in PILOT.items():
            with self.subTest(pose=pose):
                self.assertEqual(strip_digest(self.image, pose), digest)

    def test_both_crossings_and_the_armor_slots_through_handoff(self):
        p = n.entry(self.image)
        list(n.opening(p))
        p.put(0x1FD0, 15)
        crossings = dict(zip(
            (225, 233, 241, 249, 313, 321, 329, 337, 345, 353),
            (2012, 2060, 2108, 2156, 2540, 2588, 2636, 2684, 2732, 2780)))
        exit_poses = {527: 105, 528: 23, 531: 23, 532: 24, 535: 24,
                      536: 25, 570: 25, 571: 0, 690: 0, 691: 0, 692: 0}
        for t in range(693):
            if t not in crossings and t not in exit_poses:
                n.play(p)
                continue
            with self.subTest(visit=t):
                state = n.observe(p)
                riders = [(s.owner, s.group) for s in state.slots
                          if s.owner in n.LAYERS or s.owner in (n.BIKE, n.PARTNER)]
                slots = [s for s in state.slots if s.owner in n.LAYERS]
                self.assertEqual([(s.owner, s.group) for s in slots], wanted(15))
                x, y = n.world(p)[:2]
                self.assertEqual([(s.x, s.y, s.pose & 127) for s in slots],
                                 [(x, y, exit_poses.get(t, 104))] * 4)
                self.assertEqual(0x8A89D in p.trace, t < 692)
                if t in crossings:
                    self.assertEqual(x, crossings[t])
                    self.assertEqual(riders, [*wanted(15), (n.BIKE, 34), (n.PARTNER, 39)])


if __name__ == "__main__":
    unittest.main()
