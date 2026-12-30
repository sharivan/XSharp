"""Optional X1 renderer comparison for ENG-20261229-07. Run with --replay."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_x1_road_order import observations
import native_x1_oam_order as order
import native_x1_stage_composition as stages
from native_x1_road_pair import WHEELS, SHELL, OTHER, UPPER, PLAYER, atlas, fresh, install, scan


REPLAY = __name__ == "__main__" and sys.argv[1:] == ["--replay"]


def command(p, owner, tick):
    """Expected RenderSprite call before the mirror matrix is applied."""
    x = p.word(owner + 5) - p.word(0x1E4D)
    y = p.word(owner + 8) - p.word(0x1E50)
    pose = p.byte(owner + 0x17) & 127
    right = bool(p.byte(owner + 0x11) & 64)
    frame = atlas()[0]["Frames"][pose]
    return (tick, 0, pose, x - frame["OriginX"], y - frame["OriginY"],
            frame["Width"], frame["Height"], -1 if right else 1, 2 * x if right else 0)


@unittest.skipUnless(REPLAY, "Run this file with --replay, X1 USA 1.0 and the field build")
class ManagedOrder(unittest.TestCase):
    def test_live_order_against_cpu(self):
        build = Path(os.environ["XSHARP_TEST_CA_BUILD"]).expanduser().resolve(strict=True)
        image = stages.asm.load_game("X1")
        stream = iter(observations(build))

        def row(name):
            label, *values = next(stream).split()
            self.assertEqual(label, name)
            return values

        def numbers(name):
            return tuple(map(int, row(name)))

        mapping = ((10, 0), (128, 0), (255, 0), (0, 1), (2, 2), (4, 4), (6, 5), (8, 6))
        self.assertEqual(tuple(numbers("QUEUE") for _ in mapping), mapping)
        visits, commands, differing = 0, 0, []
        for right in (True, False):
            for count, front, split in ((1, False, False), (2, False, False),
                                        (2, True, False), (2, True, True)):
                self.assertEqual(row("BEGIN"), list(map(str, (right, count, front, split, 0, 0))))
                p = fresh(image)
                install(p, right=right, front=front)
                ids = (WHEELS, SHELL)
                if count == 2:
                    ids += (OTHER, UPPER)
                    install(p, OTHER, right=not right, shift=16, front=not front)
                enrollment = ids[2:] + ids[:2] if split else ids
                self.assertEqual(numbers("HELPER"), (PLAYER, *enrollment))
                for tick in range(5):
                    if tick:
                        scan(p)
                    else:
                        order.submit(p, ids)
                    packed = order.pack(p)
                    native = tuple(reversed(packed.consumed))
                    self.assertEqual({part.priority for part in packed.accepted}, {2})
                    self.assertCountEqual(native, ids)
                    for position, owner in enumerate(enrollment, 1):
                        direction = "RIGHT" if p.byte(owner + 0x11) & 64 else "LEFT"
                        fields = (tick, owner, 0, position, 0, "none", "none", p.byte(owner + 0x17) & 127,
                                  p.word(owner + 5) - 6912, p.word(owner + 8) - 256, direction, True, 4)
                        self.assertEqual(row("STATUS"), list(map(str, fields)))
                    managed = [numbers("DRAW") for _ in ids]
                    expected = [command(p, d, tick) for d in native]
                    self.assertEqual(managed, [command(p, d, tick) for d in enrollment])
                    self.assertCountEqual(managed, expected)
                    if managed != expected:
                        differing.append((right, count, front, split, tick))
                    visits += 1
                    commands += len(managed)
        self.assertIsNone(next(stream, None))
        self.assertEqual((visits, commands), (40, 140))
        self.assertEqual(differing, [(right, 2, True, False, tick)
                                     for right in (True, False) for tick in range(5)])


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)
