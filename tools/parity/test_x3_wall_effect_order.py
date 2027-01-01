"""P04. X3 movement effects on the drill route, including the live OBJ lists."""
import os
import unittest

import annotated_routines as asm
from movie_scene_actors_x3 import dispatch, measurements
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import TORNADO, load_scene
from native_x3_catfish_scheduler import replay_tasks
from test_movie_scene_actors_x3 import EFFECT, managed
from test_x3_drill_submission import DebrisProbe


class MovementEffects(unittest.TestCase):
    def test_shared_dispatchers_keep_the_sheet_and_initialized_subtype_distinct(self):
        for kind, selector, subtype, sheet in (
                ("X3DashDust", 0x31, 0, 0x17),
                ("X3WallSlideDust", 0x10, 0, 0x17),
                ("X3WallKickFlash", 0x10, 0, 0x17),
                ("X3GroundDashSpark", 0x0B, 1, 0x60),
                ("X3AirDashSpark", 0x0B, 2, 0x60),
                ("X3UpwardDashSpark", 0x0B, 3, 0x39),
                ("X3RecoilSpark", 0x0B, 0, 0x60)):
            with self.subTest(kind=kind):
                actor = managed(EFFECT + kind, 0x1858, visible=True)
                self.assertEqual(selector, dispatch("effect", actor))
                self.assertIsNone(dispatch("projectile", actor))
                slot = bytearray(32)
                slot[1], slot[10], slot[11], slot[22] = 1, selector, subtype ^ 1, sheet + 1
                fields = measurements("effect", actor, slot)
                self.assertEqual((sheet + 1, sheet), fields["sheet"])
                self.assertEqual((subtype ^ 1, subtype), fields["subtype"])
                self.assertEqual((False, True), fields["drawRequested"])
                actor["state"]["spawning"] = True
                self.assertEqual(["position"], list(measurements("effect", actor, slot)))

    def test_dust_checks_the_drawn_cell_and_dash_velocity(self):
        slot = bytearray(32)
        slot[1], slot[10], slot[22], slot[23], slot[28] = 1, 0x31, 0x17, 0x84, 16
        actor = managed(EFFECT + "X3DashDust", 0x1858)
        for frame, native in ((0, 3), (4, 4), (9, 5), (14, 6), (17, 7), (20, 31), (22, None)):
            actor["animation"] = dict(sequence="WallSlideEffect", frame=frame)
            fields = measurements("effect", actor, slot)
            self.assertEqual((4, native), fields["animationFrame"])
            self.assertEqual(([0, -4096], [0, 0]), fields["velocity"])
        actor["type"] = EFFECT + "X3WallSlideDust"
        self.assertNotIn("velocity", measurements("effect", actor, slot))

    def test_spark_controls_do_not_borrow_the_scene_timer(self):
        slot = bytearray(32)
        slot[1], slot[10], slot[19], slot[20], slot[21], slot[22], slot[23] = 1, 11, 4, 0x15, 0xDA, 0x60, 0x80
        actor = managed(EFFECT + "X3RecoilSpark", 0x1898)
        actor["timers"] = {"age": 5}
        fields = measurements("effect", actor, slot)
        self.assertEqual((0, None), fields["animationFrame"])
        self.assertEqual((4, None), fields["animationRemaining"])
        actor["nativeActor"].update(animationScript=0xDA18, animationFrame=1, animationRemaining=3)
        fields = measurements("effect", actor, slot)
        self.assertEqual((0, 1), fields["animationFrame"])
        self.assertEqual((4, 3), fields["animationRemaining"])
        self.assertEqual((0xDA15, 0xDA18), fields["animationScript"])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_CAPTURES") and os.getenv("XSHARP_TEST_ROM_X3"),
                         "Requires X3 USA and the private Tornado Fang observations")
    def test_wall_dust_and_flash_share_the_next_list_after_the_charged_drill(self):
        scene = load_scene(os.environ["XSHARP_TEST_X3_CAPTURES"], TORNADO)
        steps = replay_tasks(asm.load_game("X3"), scene, 864, 873, vectors(TORNADO), prepare=DebrisProbe)
        sampled = 0
        for n, p in steps:
            self.assertEqual(1, len(p.lists))
            reserved, first, second, *later = p.lists.pop()
            self.assertEqual([0x10D8], first)
            expected = []
            if n > 864:
                expected.append(0x1858)
            if n > 868:
                expected.append(0x1878)
            if n in (871, 872):
                expected.append(0x1898)
            self.assertEqual(expected, second, n)
            for slot in second:
                self.assertEqual((0x10, 2, 0x17), tuple(p.byte(slot + k) for k in (10, 18, 22)))
                self.assertEqual(2, (p.byte(slot + 17) >> 4) & 3)
            sampled += 1
        self.assertEqual(10, sampled)


if __name__ == "__main__":
    unittest.main()
